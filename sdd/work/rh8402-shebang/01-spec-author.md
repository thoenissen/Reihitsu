Role: spec author
Commit: 09c8a40 (spec statements about today's output: Release build of e77f2b8e; no production code changed since)
Verdict: change doc written

The shape question is answered: option A with every neighbouring case (`Maintainer answers` in `00-lead.md`). The draft is written on it.

- Change doc: `sdd/changes/2026-12/rh8402-shebang-line.md`, `Status: Accepted` (lead's decision 4). Changes 1 to 5 and the unchanged case are the ones shown in the answered question. Change 6 (an old header on the line of the code behind `#!`: the fix is offered today and withheld afterwards) was found by the skeptic and is covered by the same answer (lead's decision 1).
- Spec: `sdd/specs/analyzer/RH8402.md`; ledger entry RH8402-008.

## Changed requirements

- RH8402-008 — In a file that starts with `#!`, the header stands on the line behind it — added
- RH8402-002 — which line break the comparison uses in such a file: pointer to RH8402-008 — changed
- RH8402-003, RH8402-005, RH8402-006 — pointer to RH8402-008 — changed
- RH8402-004 (diagnostic at the start of the file) and RH8402-007 — unchanged; RH8402-008 names both

## Examples for the tests

RH8402-008, every example, the mixed line endings and the file that is only a `#!` line included. The mixed-line-ending case needs a header of several lines: it guards against a corrected file that is reported again, because the `#!` line keeps its own line break. Worth a test besides: `#!` behind a blank line, which is not the start of the file.

A test document must be parsed with the feature `FileBasedProgram`; without it the input has CS9314. `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, and `scripts/format.sh` do not set it and treat such a file as one with syntax errors.

## Examples checked

RH8402-008 is not built yet, and the fixture scripts cannot read a `#!` file, so the examples were extracted from the two documents and checked by a program outside the repository. It parses with `FileBasedProgram` and runs the existing analyzer and fix.

- **RH8402-008, the old header on the line of the code, and change 6:** the input compiles; the fix on `main` gives the shown "before" with CS9378; on the line alone, without `#!`, the diagnostic is reported and the existing provider offers no fix.
- **RH8402-008, all six before/after pairs:** input and output compile without errors. The existing fix, run on only the text behind the `#!` line, gives exactly the example's output behind that line, and the existing analyzer does not report that text. This shows the examples agree with the unchanged requirements; it does not show the new behavior.
- **RH8402-008, the file that is only a `#!` line:** prose only. As a program it has CS5001 (no `Main`), before and after any fix, so a test compiles it as a library or expects CS5001.
- **Change doc, changes 1 to 5:** the shown "before" of the fix matches the real output for 1, 3, 4, and 5, with CS9378 in each result; for 2, the real fix writes the second header the text describes. The "after" blocks passed the same check as the spec's pairs.
- **What counts as `#!`:** the parser ends the directive at `\r`, U+0085, U+2028, and U+2029 as well. It also reads `# !a` as the same directive, but that is CS9378 even on line 1, so the two characters `#!` decide.
- **Formatter:** `scripts/format.sh` skips a file with `#!` as one with syntax errors, so the CLI does not move the header.
- **Architecture tests:** 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers RH8402-008 yet. Expected until the test implementer tags one.

From the shape question:

The issue says its fix output was derived and never run. It has now been run, on a Release build of `e77f2b8e`, outside the repository, with `copyrightText` set to `// Copyright (c) Example.`:

- **Diagnostics are reachable.** `dotnet build <file>.cs` on a real file-based program, with the analyzer and `reihitsu.json` added by a `Directory.Build.props` and the compiler toolset 5.13.0, reports RH8402 at (1,1) for every file that starts with `#!`, also when the configured header stands directly behind `#!`. (The compiler of SDK 11.0.101 alone is 5.12 and refuses the locally built analyzer with CS9057.)
- **The fix breaks the code.** The analyzer and the code-fix provider were run in a workspace with the `FileBasedProgram` feature. The fix is offered and writes the header in front of `#!`; the input has no compile error, the result has CS9378. The same holds with a blank line, an old header, the correct header, or a note and `#:property` behind `#!`.
- **`#:` is not affected.** For a file that starts with `#:property`, the fix writes the header in front of it and the result compiles.
- **`#!` that is not at the start of the file** (a blank line above it) is CS9378 before any fix, so the input is already broken.
- **Without the `FileBasedProgram` feature**, a `#!` that starts the file is still parsed as the shebang directive and is CS9314 in the input already.
- The order `#!`, header, `#:property`, code was compiled with `dotnet build` and has no error.
- Not verified: `dotnet format` applying the fix to a file-based program. It accepts such a file, but its run changed nothing, and the analyzer had not loaded in it (compiler version above).

## Output questions

_None open._ The one question (a file that starts with `#!`) is answered with A.

## Internal choices

- The first two characters of the file decide, not whether the project is a file-based program. Alternative: ask the parse options for the feature, which adds a condition and changes no result that compiles.
- One new requirement states the principle, and the others point to it. Alternative: repeat the condition in each.
- The comparison uses the first line break behind the `#!` line, not the file's first. Alternative: the file's first, under which the fix does not converge in a file with mixed line endings.
- A file that ends on its `#!` line gets a line break in front of the header. It follows from the answer, since the header cannot stand on the `#!` line.
- `documentation/rules/RH8402.md` is not changed: the page describes the normal case, and this is an exception to it. Alternative: one sentence under *How to fix it*.

## Follow-up candidates

_None._
