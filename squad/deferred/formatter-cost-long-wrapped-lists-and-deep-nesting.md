# Formatter: whole-document cost grows faster than linearly with wrapped-list length and nesting depth

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, whole-document formatting (line-break phase and the phases around it) |

## Input

Generated files, one shape each; the issue's sizes are 500 against 4000 elements and depth 50 against 400:

- an index list written one element per line: `var x = this[0,` + line break + `1,` + line break + … (with `int this[params int[] a] => 0;`);
- a type parameter list written one parameter per line: `class G<T0,` + line break + `T1,` …;
- nested wrapped argument lists: `var x = N(1,` + line break + `N(1,` + line break + … `1)))` (with `static int N(int a, int b) => 0;`).

The issue also names an index list of `int.MaxValue` and a nested one-line type argument list.

## Output today

Each input is formatted (the index list is joined onto one line, the others are laid out). Wall time, start-up of about 0.25 s included, lowest of three runs:

| Input | Small | Large | Wall time |
|---|---|---|---|
| index list | 500 | 4000 | 0.41 s → 2.08 s |
| index list | 4000 | 8000 | 2.08 s → 8.69 s |
| type parameter list | 500 | 4000 | 0.35 s → 2.04 s |
| nested argument lists | depth 50 | depth 400 | 0.29 s → 1.28 s |

Net of start-up, doubling the index list from 4000 to 8000 elements takes 4.6 times as long, and eight times the nesting depth takes about 20 times as long. Depth 800 is not formatted: the file is skipped as having syntax errors. Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`.

`deep-lambda-argument-list-nesting-cost.md` holds the related cost of argument lists nested in lambda bodies.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2235 | #2226 |
