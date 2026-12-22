"""Tests of the two project reference hooks, run through the shell scripts the settings name.

python3 -m unittest discover -s .claude/hooks
"""
import json
import os
import subprocess
import tempfile
import unittest
from pathlib import Path

HOOKS = Path(__file__).resolve().parent
OWN = r"..\Alpha.Application\Alpha.Application.csproj"
COMMON = r"..\..\..\Common\Common.Domain\Common.Domain.csproj"
OTHER = r"..\..\Beta\Beta.Domain\Beta.Domain.csproj"


def git(directory, *arguments):
    subprocess.run(
        ["git", "-c", "user.name=t", "-c", "user.email=t@example.com", "-C", str(directory), *arguments],
        check=True, capture_output=True,
    )


class HookTest(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name).resolve()
        self.main = self.repository("main")

    def repository(self, name, prefix=""):
        repository = self.root / name
        repository.mkdir()
        git(repository, "init", "-q")
        self.reference(repository / prefix, OWN, COMMON)
        git(repository, "add", ".")
        git(repository, "commit", "-q", "-m", "first")
        return repository

    def reference(self, root, *includes):
        project = root / "src/Modules/Alpha/Alpha.Domain/Alpha.Domain.csproj"
        project.parent.mkdir(parents=True, exist_ok=True)
        items = "".join(f'<ProjectReference Include="{include}" />' for include in includes)
        project.write_text(f"<Project><ItemGroup>{items}</ItemGroup></Project>", encoding="utf-8")
        return project

    def worktree(self):
        worktree = self.root / "worktree"
        git(self.main, "worktree", "add", "-q", str(worktree))
        return worktree

    def run_hook(self, script, cwd, tool_input):
        return subprocess.run(
            ["bash", str(HOOKS / script)],
            input=json.dumps({"cwd": str(cwd), "tool_input": tool_input}),
            cwd=self.root, env={**os.environ, "CLAUDE_PROJECT_DIR": str(self.main)},
            capture_output=True, text=True,
        )

    def commit(self, cwd, command="git commit -m x"):
        return self.run_hook("pre-commit-guard.sh", cwd, {"command": command})

    def edit(self, project):
        return self.run_hook("check-csproj-refs.sh", self.main, {"file_path": str(project)})

    def assert_blocked(self, result):
        self.assertEqual(2, result.returncode, result.stderr)
        # Claude reads only the error stream of a hook that blocks.
        self.assertIn("Beta.Domain.csproj", result.stderr)

    def assert_passed(self, result):
        self.assertEqual(0, result.returncode, result.stderr)

    def test_references_to_the_own_module_and_to_common_pass(self):
        self.assert_passed(self.commit(self.main))
        self.assert_passed(self.edit(self.reference(self.main, OWN, COMMON)))

    def test_a_reference_to_another_module_is_blocked_however_its_path_is_written(self):
        for include in (OTHER, OTHER.replace("\\", "/"), r"..\..\..\Modules\Beta\Beta.Domain\Beta.Domain.csproj",
                        "$(MSBuildThisFileDirectory)" + OTHER):
            with self.subTest(include):
                project = self.reference(self.main, include)
                self.assert_blocked(self.commit(self.main))
                self.assert_blocked(self.edit(project))

    def test_a_reference_in_a_comment_passes(self):
        project = self.reference(self.main, OWN)
        project.write_text(f'<Project><!-- <ProjectReference Include="{OTHER}" /> --></Project>', encoding="utf-8")
        self.assert_passed(self.commit(self.main))

    def test_a_commit_in_a_worktree_is_checked_in_that_worktree(self):
        worktree = self.worktree()
        self.reference(worktree, OTHER)
        self.assert_blocked(self.commit(worktree))
        self.assert_blocked(self.commit(worktree / "src"))
        self.assert_passed(self.commit(self.main))

    def test_the_command_can_name_the_checkout_it_commits_in(self):
        worktree = self.worktree()
        self.reference(worktree, OTHER)
        for command in (f"git -C {worktree} commit -m x", f"cd {worktree} && git add . && git commit -m x",
                        f"cd {worktree}\ngit commit -m x", f"cd ..; cd worktree; git -c a.b=c commit"):
            with self.subTest(command):
                self.assert_blocked(self.commit(self.main, command))

    def test_a_command_the_shell_parser_cannot_read_is_checked_where_it_runs(self):
        self.reference(self.main, OTHER)
        self.assert_blocked(self.commit(self.main, "git commit -F - <<E\ndon't\nE"))

    def test_a_command_that_does_not_commit_passes(self):
        self.reference(self.main, OTHER)
        for command in ("git status", "git log --grep commit", "echo 'git commit'"):
            with self.subTest(command):
                self.assert_passed(self.commit(self.main, command))

    def test_a_repository_that_holds_the_template_in_a_folder_is_checked(self):
        repository = self.repository("fork", prefix="backend")
        self.reference(repository / "backend", OTHER)
        self.assert_blocked(self.commit(repository))
        self.assert_blocked(self.commit(repository / "backend"))


if __name__ == "__main__":
    unittest.main()
