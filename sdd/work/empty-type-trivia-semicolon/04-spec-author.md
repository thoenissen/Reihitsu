Role: spec author
Commit: cc49630271b870cd678ac05639bbcd1bb755e21f
Verdict: spec written

Amendment on the maintainer's batch-2 answers 1B, 2A, 3A and lead decision 4 (`00-lead.md`). My prompt carried those answers and decisions and no intended fix or suspected cause. Change doc `sdd/changes/2026-12/empty-type-trivia-semicolon.md` set to `Status: Accepted` on the lead's instruction (`sdd/README.md` gives that step to the lead; the lead delegated it); every answer is recorded under `Decisions`, the rejected options under `Alternatives considered`.

## Changed requirements

Against `main` (this run, cumulative):

- SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon — changed (gap now points to SHARED-EMPTY-006, -007, -008).
- SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration — added. This round: the documentation-comment sentence and example are gone (1B); the coverage sentence "does not specify where that code starts …" is replaced by a new bullet *Behind the semicolon* (3A): what the semicolon's text removal puts at the start of a line starts with the indentation of the converted declaration's line; otherwise it stays behind what precedes it, and SHARED-FIX-007 separates a shared line. Example Q moved to SHARED-EMPTY-007; the directive example gained `#pragma` (class S); a new namespace example shows 3A (classes B, C, D, H).
- SHARED-EMPTY-007 — retitled *No fix where a build can read the gap differently* — added; widened by cause (decision 4): withheld when the gap holds disabled text, or a conditional directive whose group's `#if` or `#endif` stands outside the gap. A group that opens and closes in the gap without disabled text (P) and a directive of no group (`#pragma`) do not withhold it.
- SHARED-EMPTY-008 — No fix for a documentation comment between the closing brace and the semicolon — added (1B). Recognized by text: `///` with exactly three slashes, `/**` other than `/**/`; every documentation mode.
- SHARED-FIX-003 — reverted to `main` (1B removes the exception); `shared/code-fixes.md` no longer differs from `main`.
- FMT-STRUCT-018 — Why names the exceptions (SHARED-EMPTY-007, -008); FMT-STRUCT-031 — "where they convert it". `Uses` of `formatter/structural-transforms.md` gains SHARED-EMPTY-007, SHARED-EMPTY-008. Formatter unchanged.
- RH5412, RH5413, RH5414, RH5415, RH5416, RH5418 — intro names SHARED-EMPTY-008; `Uses` gains it. RH5404-004, RH5110-005 unchanged since 02.
- Ledger: SHARED-EMPTY-008 inserted. No rule page changes (corner case of the fix).

## Examples for the tests

All RH5412 unless noted; RH5413–RH5416, RH5418 one cell each (`} // note⏎;`); LF and CRLF (SHARED-FIX-008).

- SHARED-EMPTY-006 — the comment example (A, B, C), `// tail` (I), directives (P, S), blank lines, column in a namespace, declaration behind the semicolon on its line (`} /* note */; class E;`), and the new *Behind the semicolon* example (namespace N: B `// note`, C `/* note */` ending its line, D `#if X⏎#endif`, each with `; class X;` behind; H `; // tail` → `    // tail`, no blank line).
- SHARED-EMPTY-007 — one negative block: A (`#if !X⏎;⏎#endif`), B (`#if X⏎#else⏎;⏎#endif`), Q (disabled `class R;` in a group in the gap), H (`#if X⏎class D⏎#else⏎class H{}⏎#endif⏎;`). Skeptic's h02, h03, h05 are further members of the same cause (03-skeptic.md, *Breaking inputs*). Other side: P and S of SHARED-EMPTY-006.
- SHARED-EMPTY-008 — negative block: M (`} /** d */;⏎class O;`), K (`} /// d⏎;`), L (own-line `/// d` with a documented `class P` behind). Test it in documentation modes None, Parse, Diagnose (FC-040): withheld in all three. Other side: K `} //// note⏎;` → `class K; //// note`, L `} /**/;` → `class L; /**/`.
- Stale tests to update, not duplicate (`rg -n 'SHARED-EMPTY-005' tests`): RH5412 analyzer tests (11 tags), RH5413–RH5416 (1 each), RH5418 (2), and the RH5412 formatter test's summary. `VerifyDocumentationCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` keeps its no-fix assertion, retagged SHARED-EMPTY-008; `VerifyDisabledTextBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` keeps its assertion, retagged SHARED-EMPTY-007.

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, for SHARED-EMPTY-006, -007, -008 only (no test yet).

## Examples checked

Fixtures in `/tmp/sa2066c` (outside the repository); the unchanged examples were checked in 02 (`/tmp/sa2066b`).

- New/changed inputs `in/dir.cs` (P, S), `in/behind.cs`, `in/notdoc.cs`; outputs `out/…`; negatives `neg/n7.cs` (SHARED-EMPTY-007), `neg/n8.cs` (SHARED-EMPTY-008); change doc's negative block `cd/neg.cs`. `scripts/compile-fixture.sh --lang-version 12` on each directory: all compile (3 + 3 + 2 + 1).
- `scripts/apply-fix.sh --diagnostics-only RH5412 … --lang-version 12`: every `{|RH5412:…|}` reported at its name, LF and CRLF (in: 16, neg: 14, cd: 6); outputs: no diagnostic (6 arms).
- `scripts/apply-fix.sh RH5412` on `main`'s code: `no-fix-offered` for every input and negative (10 arms) — the "Before" of each change.
- `scripts/format.sh` twice on a copy of `in/` (`fmt/`): `dir.cs` and `notdoc.cs` equal the spec outputs; `behind.cs` equals it except the blank line formatting writes above `    // tail` (answer 2A: the fix writes none). Formatting writes no final line break (noted at intake). The outputs for B, C, D equal `/tmp/lead2066q/d0–d2.cs`, the outputs shown for 3A.
- Outputs are not produced by any code yet; they follow the requirement text.

## Output questions

_None._ See *Internal choices* 1 and 2 for two readings of answers the lead may want to confirm.

## Internal choices

1. **A comment behind the semicolon follows 3A's column too.** Answer 3A names code behind the semicolon; the *Behind the semicolon* bullet applies the same column to a comment there (namespace `    } // note⏎    ; // tail` → `    class H; // note⏎    // tail`), as formatting the document indents it (checked: `scripts/format.sh` on `/tmp/sa2066c/t/t1.cs`, also behind a directive). Alternative: leave it in column 0, where the text removal alone puts it. This is visible output; I read it as decided by 3A's principle ("as formatting the document starts it") — the lead decides whether it needs asking. At top level both readings agree (example I).
2. **SHARED-EMPTY-008 is decided by text, in every documentation mode.** Answer 1B names `///` and `/** */`; in mode `None` the parser reads both as ordinary comments, and the requirement still withholds. Alternative: decide by trivia kind, so mode `None` gets the fix. I followed the answer's wording and the precedent of deciding independently of the documentation mode (SHARED-DOC-019, SHARED-GETONLY-008); visible only in mode `None`.
3. The doc-comment withholding is its own requirement (SHARED-EMPTY-008), not a clause of SHARED-EMPTY-007: a different cause. Alternative: one requirement for every withheld gap.
4. SHARED-EMPTY-007 is retitled to name its cause, not its old member.

## Follow-up candidates

- RH5404-004 and RH5110-005 (unchanged; recorded in `00-lead.md`).
- Formatter: removing the semicolon behind a conditional boundary breaks another build (02-spec-author.md, extended by 03-skeptic.md h01–h05). The condition SHARED-EMPTY-007 now states for the fix is the one the formatter would need (architecture finding, decision 5).
