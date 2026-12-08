#!/usr/bin/env bash
# Trivia-free formatter measurement.
# Usage: run.sh <reihitsu-checkout> <corpus-name>=<dir> [<corpus-name>=<dir> ...]
# Builds the harness against <reihitsu-checkout>/src/Reihitsu.Formatter, runs it per corpus into ./out (JSONL, one record per
# file) and ./dump (F/M/A/B of every differing file), then prints the classified summary.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$1" && pwd)"; shift
export PATH="$HOME/.dotnet:$PATH" DOTNET_ROOT="$HOME/.dotnet"
dotnet build "$here/harness/TriviaFree.csproj" -c Release -o "$here/harness-bin" -p:ReihitsuRoot="$root" >/dev/null
mkdir -p "$here/out" "$here/dump"
for spec in "$@"; do
  name="${spec%%=*}"; dir="${spec#*=}"
  dotnet "$here/harness-bin/TriviaFree.dll" "$name" "$dir" "$here/out/$name.jsonl" --dump "$here/dump"
done
python3 -I "$here/classify.py" "$here/out"
python3 -I "$here/cumulative.py" "$here/out"
