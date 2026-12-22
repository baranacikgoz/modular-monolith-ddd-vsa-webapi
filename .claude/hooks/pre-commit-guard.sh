#!/usr/bin/env bash
# PreToolUse hook for Bash: blocks a git commit while a module project references another module's project.
exec python3 -I "$(dirname "${BASH_SOURCE[0]}")/module_references.py" commit
