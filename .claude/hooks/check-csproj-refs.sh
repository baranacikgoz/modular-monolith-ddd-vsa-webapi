#!/usr/bin/env bash
# PostToolUse hook for Edit and Write: reports a module project file that references another module's project.
exec python3 -I "$(dirname "${BASH_SOURCE[0]}")/module_references.py" edit
