Role: spec author
Commit: 355a51e (statements derived from it; the spec diff is committed on top)
Verdict: spec written

This pass applies the batch-2 answers recorded in `00-lead.md`: 1A, 2B, and 3A. Answer 4 is moot. The prompt carried no intended fix or verdict; it only named the answers to apply, which are the maintainer's.

Files:
- `sdd/changes/2026-12/parameter-list-fixes-lay-out-list.md`: now `Status: Accepted`.
  - *What* and *Visible output changes* were rewritten. The old sections 4 and 5 (a comment that ends its line; unchanged comments) became one section 4, *Withheld — a comment, a directive, or disabled text in the list*.
  - The rare classes are now section 5, and the rule pages section 6 (it was 7). Its text is unchanged and is what batch-2 answer 3 adopted.
  - *Decisions*: the 3C decision and the `( // all` decision were replaced by *withholds the fix (maintainer, A, re-asked)*. It records that batch-1 answer 3C rested on the premise "common code", that RH5035 (and RH5104 for an end-of-line comment) reports every such comment, and that batch 2 asked again and got A.
  - *Alternatives considered*: option C, option B, and declaring the shape unsupported (batch-2 answer 2B) are listed as alternatives.
  - The *Why* no longer says the user "had to apply a second fix". The skeptic found that only formatting moves the other parameters.
- `sdd/specs/analyzer/RH5105.md`, `RH5106.md`, `RH5108.md`: header `Uses`, non-goals, and the requirements below.
- `sdd/specs/shared/whitespace-removal-fixes.md`: SHARED-WS-003's *Why* and example (`Uses` drops SHARED-JOIN-001). `sdd/specs/shared/token-gap-fixes.md`: one non-goal.
- `sdd/specs/analyzer/RH5115.md`, `RH5116.md`: one *Why* sentence each.
- Not changed: the ledger (no new or removed IDs), the rule pages (they already carry the adopted section-6 sentences), and `sdd/specs/README.md`.

## Changed requirements

- RH5108-003 — The fix lays out the parameter list — changed again. The comment paragraph and its example are gone. The FMT-UNSUP-009 example is gone, because that shape holds a comment and is now withheld by RH5108-004; the general SHARED-FIX-010 sentence stays. A new example shows that a comment behind `)` or behind the token in front of `(` keeps the fix.
- RH5108-004 — A comment or directive in the parameter list withholds the fix — rewritten (was: "…keeps the fix to the first parameter"). The ID is new in this run and was never on `main`, so it is reused within the run, not renumbered. Its trivia span is RH5107-004's, documentation comments are included in every documentation mode, and comments behind `)` or on the line of the token in front of `(` lie outside it. Its example has eight withheld shapes: an end-of-line `//`, a comment in front of `)`, an own-line comment, a comment between two parameters, `/** */`, a comment inside a parameter, a multi-line `/* */`, and `#if`.
- RH5108-005 — No fix in a document with a syntax error — clarified. The two-path rationale was dropped.
- RH5105-003, RH5106-003 — changed. The comment sentences, and the comment examples (RH5105 `N`, RH5106 `O` and `P`), were removed.
- RH5105-004, RH5106-004 — rewritten to "A comment or directive in the parameter list withholds the fix". Both refer to RH5108-004 for the span.
- SHARED-WS-003 — clarified. Its *Why* and example named RH5105, which no longer uses it. They now name RH5115 (`return arr⏎[0];`). The normative sentence is unchanged.
- RH5115-004, RH5116-004 — clarified. Each *Why* dropped "as the RH5105 fix leaves the later parameters of a list it joins", which is no longer true.
- `scripts/test.sh --project architecture`: only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for RH5105-004, RH5106-004, RH5108-004, and RH5108-005. They have no test yet; writing them is the test implementer's job. Everything else passes.

## Examples for the tests

- Layout: RH5108-003 (four examples), RH5105-003, RH5106-003.
- Withheld: RH5108-004 (eight shapes, in every documentation mode), RH5105-004 (two), RH5106-004 (three), RH5108-005.
- Kept, outside the list: the last example of RH5108-003.
- Also from change doc section 5: the SHARED-FIX-013 tab, and a list the formatter refuses. Every FMT-UNSUP shape of a parameter list I know of holds a comment, and RH5108-004 now withholds those first. So SHARED-FIX-010 may have no reachable cell of its own here; the test implementer should check that before writing a test for it.
- Existing tests that pin today's single-gap result on a list with a comment, for example around `VerifyNoDiagnosticWhenCommentPrecedesTheFirstParameter`'s neighbours, turn into "no fix offered" tests.

## Examples checked

Fixtures are in `/tmp/sa04`, run on 355a51e, where the code equals `main`.
- `scripts/compile-fixture.sh /tmp/sa04`: all 11 fixtures compile, inputs and outputs alike.
- RH5108-003, new example (behind `)` and `/* note */ (`):
  - `apply-fix.sh --diagnostics-only RH5108` reports the 2 marked spans.
  - `scripts/format.sh` run twice is idempotent and equals the example's output, apart from the file's final newline.
- RH5108-004: `--diagnostics-only RH5108` reports all 8 marked spans under LF and CRLF.
- RH5105-004: `--diagnostics-only RH5105` reports both marked spans.
- RH5106-004: `--diagnostics-only RH5106` reports all 3 marked spans. "No fix" is the change, which is not built yet.
- RH5105-003 and RH5106-003, after the comment cases were removed: `format.sh` run twice is idempotent and equals the example outputs, apart from the final newline.
- SHARED-WS-003 new example: `apply-fix.sh RH5115` gives exactly the example's output under LF and CRLF.
- Change doc 4, *before*: `apply-fix.sh RH5108` on today's code gives the shown single-gap output for `M`, `N`, and `P`.
- RH5108-003 examples 1–3 and RH5108-005 are unchanged since 02 and were checked there.

## Output questions

_None._

## Internal choices

- **SHARED-WS-003's example moved to RH5115.** The alternative was to keep RH5105 there. I rejected it: RH5105 now changes other text than the gap, against that requirement's "MUST NOT change any other text". RH5115-004 and RH5116-004 still use SHARED-WS-003.
- **RH5105-003 still deletes the gap in front of `(` before laying out the list, but no longer cites SHARED-WS-003.** That requirement's "no other text" clause no longer holds on that path.
- **The shared spec's code owner `CollapseTokenGapCodeFixProviderBase` stays listed.** The three fixes of this run were its only users, and under 1A they need it no longer. If the implementer deletes the class, the code owner of `sdd/specs/shared/whitespace-removal-fixes.md` has to be removed in the same change, or the architecture tests fail. I did not pre-empt that. Alternative: remove it now, which would break the architecture tests until the code follows.
- **RH5108-005 stays as its own requirement.** It still holds: RH5108, unlike RH5105 and RH5106, reports in a document with a syntax error.
- **The change doc's visible-change sections were renumbered** (rule pages 7 → 6). `00-lead.md` cites "change doc section 7"; the text it means is unchanged.

## Follow-up candidates

_None._ Under answer 1A, the skeptic's 3C-only candidate (the RH5107/RH5109/RH5101/RH5102 fixes refusing an end-of-line comment) no longer arises.
