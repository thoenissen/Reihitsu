Role: spec author
Commit: 9a5e0d3
Verdict: #2117: change doc written; #2118: spec written (no change)

This pass carries out the spec-author part of `00-lead.md`, *Decisions taken*, row 16, which decides item 1 of `06-implementer.md`, *Disputed tests or scope*. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Only `sdd/` files are touched.

## thoenissen/Reihitsu#2117

### Changed requirements

_None._ No spec text claims that RH5110's result changes: `rg RH5110` over this run's diff of `sdd/specs/`, `sdd/formatter-architecture.md`, and `documentation/` finds nothing. The RH5110 mentions in `sdd/specs/formatter/pipeline.md` and `line-breaks-declarations.md` are on `main` and state RH5110-003's kept header, which agrees with row 16.

Change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`:
- *Code-fix results*: the RH5110 bullet (`class⏎    C<T>` before, `class C<T>` after) is removed.
- *What*: the sentence "A code fix that formats one of these declarations … now joins the gap" was too broad for the RH5110 fix. It now adds that a fix that keeps the line breaks of the code it does not lay out keeps them in these gaps too, naming the RH5110 fix and RH5110-003, so its result does not change.

### Examples for the tests

_None new._ The RH5110 case is pinned by `VerifyFixKeepsTheLineBreakBehindTheClassKeyword` (LF, CRLF), tagged RH5110-003 (`07-test-implementer.md`).

### Examples checked

No new example. The statement that RH5110's result is unchanged rests on `06-implementer.md` item 1 (measured `class⏎    C<T>⏎    where T : class` on the built change) and on the passing test of `07-test-implementer.md`; I did not run it again, since production code is being edited in parallel.

### Output questions

_None._

### Internal choices

- The *What* gains one sentence naming RH5110 as unchanged, outside *Code-fix results*. The alternative, removing the bullet alone, would leave *What* claiming every formatting fix joins the gap.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

No change: row 16 concerns only #2117's type keyword gap.
