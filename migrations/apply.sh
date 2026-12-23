#!/bin/sh
# Applies the scripts of every module folder beside this file, in the order of their migrations. A script skips what the
# database already has, so every release runs the whole set.
#
# Connection: the libpq variables PGHOST, PGUSER, PGPASSWORD, PGDATABASE and, when it is not 5432, PGPORT. They come from
# the environment or from the shell file that DB_ENV_FILE names.
set -eu

if [ -n "${DB_ENV_FILE:-}" ]; then
  # shellcheck disable=SC1090
  . "$DB_ENV_FILE"
fi
: "${PGHOST:?is not set}" "${PGUSER:?is not set}" "${PGPASSWORD:?is not set}" "${PGDATABASE:?is not set}"
export PGHOST PGPORT="${PGPORT:-5432}" PGUSER PGPASSWORD PGDATABASE

root=$(dirname "$0")

# The name of a file says nothing about its place, the first migration inside it does. A script of several migrations starts
# with the oldest one.
in_order() {
  for script in "$1"*.sql; do
    migration=$(grep -oE '[0-9]{14}_[A-Za-z0-9_]+' "$script" | head -n 1)
    if [ -z "$migration" ]; then
      echo "$script names no migration" >&2
      return 1
    fi
    echo "$migration $script"
  done
}

until pg_isready -q; do
  echo "waiting for $PGHOST:$PGPORT"
  sleep 2
done

for module in "$root"/*/; do
  echo "== $(basename "$module")"
  scripts=$(in_order "$module")
  echo "$scripts" | sort | while read -r _ script; do
    echo "-- $(basename "$script")"
    psql -q -v ON_ERROR_STOP=1 -f "$script"
  done
done
echo "every migration is applied"
