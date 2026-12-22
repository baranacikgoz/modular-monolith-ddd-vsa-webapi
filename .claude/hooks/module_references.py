"""The one place that knows what a forbidden project reference is, for the hooks in this folder.

A project under src/Modules/<module>/ may not reference a project of another module. The reference is resolved the way
MSBuild does it, so the way its path is written does not matter.

module_references.py edit      the project file an Edit or Write call changed
module_references.py commit    every module project of the checkout a git commit command commits in

Reads the hook input on stdin. Exit 2 with the violations on stderr, which is the stream Claude reads.
"""
import json
import os
import shlex
import subprocess
import sys
import xml.etree.ElementTree as xml
from pathlib import Path

GIT_OPTIONS_WITH_VALUE = {"-C", "-c", "--git-dir", "--work-tree", "--namespace", "--config-env", "--exec-path"}
SEPARATORS = set(";&|()")


def checkout_of(directory):
    result = subprocess.run(
        ["git", "-C", str(directory), "rev-parse", "--show-toplevel"], capture_output=True, text=True,
    )
    return Path(result.stdout.strip()) if result.returncode == 0 else None


def module_of(path):
    """The folder below src/Modules, or None for a path outside the modules."""
    parts = Path(path).parts
    for index in range(len(parts) - 3, -1, -1):
        if parts[index:index + 2] == ("src", "Modules"):
            return parts[index + 2]
    return None


def violations(project):
    """The references of a project file that lead into another module."""
    own = module_of(project)
    if own is None or not project.is_file():
        return []
    try:
        elements = xml.parse(project).iter()
    except xml.ParseError as error:
        return [f"cannot be read: {error}"]
    found = []
    for element in elements:
        if not isinstance(element.tag, str) or element.tag.rpartition("}")[2] != "ProjectReference":
            continue
        for include in element.get("Include", "").split(";"):
            relative = include.strip().replace("$(MSBuildThisFileDirectory)", "./").replace("\\", "/")
            other = module_of(os.path.normpath(project.parent / relative))
            if other not in (None, own):
                found.append(include.strip())
    return found


def module_projects(checkout):
    listed = subprocess.run(
        ["git", "-C", str(checkout), "ls-files", "-z", "--cached", "--others", "--exclude-standard", "--", "*.csproj"],
        capture_output=True, text=True, check=True,
    ).stdout
    return [checkout / name for name in sorted(set(listed.split("\0"))) if name and module_of(checkout / name)]


def simple_commands(command):
    """The words of each simple command. What follows text the lexer cannot read, such as a here-document, is left out."""
    lexer = shlex.shlex(command.replace("\\\n", " ").replace("\n", " ; "), posix=True, punctuation_chars=";&|()")
    lexer.whitespace_split = True
    lexer.commenters = ""
    words = []
    try:
        for word in lexer:
            if set(word) <= SEPARATORS:
                yield words
                words = []
            else:
                words.append(word)
    except ValueError:
        pass
    yield words


def moved(directory, target):
    """The directory after a cd. A target only the shell can work out leaves it where it was."""
    path = directory / os.path.expanduser(target)
    return path if path.is_dir() else directory


def commit_directories(command, directory):
    """Every directory the command runs git commit in."""
    for words in simple_commands(command):
        if words[:1] == ["cd"] and len(words) > 1:
            directory = moved(directory, words[-1])
        if "git" not in words:
            continue
        arguments = iter(words[words.index("git") + 1:])
        target = directory
        for argument in arguments:
            if argument in GIT_OPTIONS_WITH_VALUE:
                value = next(arguments, "")
                target = moved(target, value) if argument == "-C" else target
            elif not argument.startswith("-"):
                if argument == "commit":
                    yield target
                break


def edited_projects(payload):
    path = payload.get("tool_input", {}).get("file_path", "")
    return [Path(path)] if path.endswith(".csproj") else []


def committed_projects(payload):
    directory = Path(payload.get("cwd") or os.environ.get("CLAUDE_PROJECT_DIR") or ".")
    checkouts = {checkout_of(target) for target in commit_directories(payload["tool_input"]["command"], directory)}
    return [project for checkout in sorted(checkouts - {None}) for project in module_projects(checkout)]


OCCASIONS = {
    "edit": (edited_projects, "⚠️ CROSS-MODULE REFERENCE, fix it before committing:"),
    "commit": (committed_projects, "⛔ COMMIT BLOCKED: cross-module references detected:"),
}


def main(occasion):
    projects, headline = OCCASIONS[occasion]
    lines = [f"{project}: {found}" for project in projects(json.load(sys.stdin)) for found in violations(project)]
    if not lines:
        return 0
    print(headline, *lines, "Modules meet only in Common.IntegrationEvents and Common.InterModuleRequests.",
          sep="\n", file=sys.stderr)
    return 2


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
