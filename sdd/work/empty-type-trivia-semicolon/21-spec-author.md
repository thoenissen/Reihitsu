Role: spec author
Commit: 7cfe535a012c35d03452ce938734ae5560cc6604
Verdict: spec written

This round carries out decision 23 in `00-lead.md` (architecture finding #5 of `20-auditor.md`, which repeats the class of #1): the fix is withheld, by its cause, wherever a documentation comment behind the semicolon would be moved to the start of a line. It is not a repair round. I worked from `00-lead.md`, `20-auditor.md`, `13-spec-author.md`, the SHARED-EMPTY spec, and the accepted change doc. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 23. `⏎` is a line break below.

## Changed requirements

- SHARED-EMPTY-012 — No fix where the removal puts a documentation comment behind the semicolon at the start of a line — **added**. The cause, stated in syntax-tree terms: a documentation comment (recognized by text, as in SHARED-EMPTY-008: exactly `///`, or `/**` that is not `/**/`) stands between the semicolon and the next token on the semicolon's line, either in the semicolon's trailing trivia or in the next token's leading trivia, and the semicolon's text removal puts what stood behind the semicolon at the start of a line. It holds in every documentation mode and whatever the next token is: a member, the containing `}`, or end-of-file. The other side keeps the fix: an ordinary comment there (`//`, `////`, `/* */`, `/**/`), and a documentation comment that the removal leaves on the semicolon's line.
- SHARED-EMPTY-009 — clarified. Cells O (`; /** x */ }`) and P (`; /// x⏎}`) are removed from its positive example, which now shows only cell N (`; /* x */ }`). The sentence about a comment between the `;` and the `}` now hands an ordinary comment to SHARED-EMPTY-006 and a documentation comment to SHARED-EMPTY-012. The "decided from the text, the same in every documentation mode" sentence stays.
- SHARED-EMPTY-005 and SHARED-EMPTY-006 — clarified. The withholding range now reads SHARED-EMPTY-007 to -012. In -006, *Behind the semicolon* now names SHARED-EMPTY-012 next to -009 and -011.
- Bookkeeping:
  - `sdd/specs/requirement-ids.txt`: SHARED-EMPTY-012 added.
  - RH5412–RH5416 and RH5418 specs: the *Uses* row and the opening sentence gain SHARED-EMPTY-012.
  - `formatter/structural-transforms.md`: the *Uses* row and the FMT-STRUCT-031 `Why:` list gain SHARED-EMPTY-012.
- Change doc `sdd/changes/2026-12/empty-type-trivia-semicolon.md`:
  - *Affected requirements* and *What* name SHARED-EMPTY-012.
  - The "stay without a fix" block gains `namespace X { class Y ⏎ … } // note⏎    ; /// x⏎}`.
  - The SHARED-EMPTY-009 decision now speaks of an "ordinary comment" and points a documentation comment to -012.
  - New decision: *No fix where the removal puts a documentation comment behind the semicolon at the start of a line*. It is marked as not a maintainer answer, and records that it replaces the run's earlier reading (decision 18) for O and P.
  - New rejected alternative: reading the comment from both trivia lists, one position at a time.

Rule pages: unchanged. The change withholds a fix for a rare class (role step 4).

## Examples for the tests

The requirement ID is **SHARED-EMPTY-012**. All of these are in RH5412. Pin every cell in **None, Parse, and Diagnose**, LF and CRLF, with the existing `VerifyCodeFixWithEndOfLineAndDocumentationMode` helper, or a no-fix counterpart that takes the documentation mode.

Tests to change:

- `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell O): it becomes **no fix offered**. Retag it from SHARED-EMPTY-006/-009 to SHARED-EMPTY-012, and rename it, for example `…WithholdsTheFixInEveryDocumentationMode`.
- `VerifySingleLineDocumentationCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode` (cell P): same change, no fix offered, retag to SHARED-EMPTY-012, rename.
- `VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell N): unchanged output. Add `[Requirement("SHARED-EMPTY-012")]`, since it is the other side of the requirement.

Tests to add, from the SHARED-EMPTY-012 examples:

1. Negative, `namespace R … ; /** x */ class E;`: no fix offered. The previous head offered it, as `    /** x */ class E;`, which the auditor named as a member that holds. It is now inside the refused class, and its output equals `main`. The negative example block also holds O and P; one test per cell is fine.
2. Negative, end of file, `    class D⏎    {⏎    } // note⏎    ; /// x` with nothing after it: no fix offered. This is the auditor's `e1`.
3. Negative, end of file, `    class F⏎    {⏎    } // note⏎    ; /** x */` with nothing after it: no fix offered. This is the auditor's `e2`.
4. Positive, `namespace T` with H (`; // tail`) and K (`} /* note */; /// x`): gives `    class H; // note⏎    // tail⏎⏎    class K; /* note */ /// x`. Two diagnostics.
5. Positive, end of file, `    class D⏎    {⏎    } // note⏎    ; // x`: gives `    class D; // note⏎    // x`. This is the auditor's `e3`.

The end-of-file inputs must end without a line break after the comment, as the spec blocks show; a raw string literal ends that way. In Diagnose mode, cell K and the end-of-file cells may raise compiler warning CS1587 (an XML comment not placed on a valid element). It is a warning, and the input and the output both carry it.

`scripts/test.sh --project architecture`: 281 pass, and 1 fails as expected. `EveryRequirementOfAnEnforcedSpecIsCovered` reports `SHARED-EMPTY-012: no test covers it` until the tests above are tagged.

## Examples checked

The fixtures are in `/tmp/sa21`, outside the repository. Each spec block was extracted verbatim, with the markup removed. Commands: `scripts/compile-fixture.sh <dir> --lang-version 12`, `scripts/apply-fix.sh RH5412 <dir> --lang-version 12` (Parse mode only, because apply-fix has no documentation-mode option), and `--diagnostics-only`.

- SHARED-EMPTY-012, negative example (O, P, R): compiles, with 3 diagnostics. The head still offers all three, as expected before the guard exists.
- SHARED-EMPTY-012, the two end-of-file negative files: each compiles with 1 diagnostic. The head offers both. `e1` and `e2` put the comment in column 0 in Parse mode, which is finding #5.
- SHARED-EMPTY-012, positive `namespace T` (H, K): input and output compile, and the output matches on the head under LF (patch-compared) and CRLF (status fixed). The None and Diagnose modes are not run by any script; the tests pin them.
- SHARED-EMPTY-012, positive end-of-file `; // x`: input and output compile, and the output matches on the head.
- SHARED-EMPTY-009, changed positive example (N only): input and output compile, and the output matches. The negative example and the line-of-its-own example are unchanged: no-fix-offered, and a match.
- Change doc, extended "stay without a fix" block: compiles, with 7 diagnostics. Formatting does convert the -012 cells (`scripts/format.sh` on copies), so the `Why:` sentence "Formatting the document still converts the declaration" holds.

## Output questions

_None._ SHARED-EMPTY-012 withholds the fix for a rare class, and its output equals `main`, where every gap was withheld. Cells O and P were offered only under decision 18, which was the lead's reading of a pattern and not a maintainer answer. The PR Review notes that list them as answered patterns need to drop them.

## Internal choices

- **A new requirement rather than widening SHARED-EMPTY-008 or -009.** Each existing requirement has its own cause. -008 is a documentation comment in the gap. -009 is the containing `}`. -012 is a documentation comment behind the `;` whose place in the tree depends on the mode. The alternative was to widen -008's title and scope to "between the brace and the semicolon, or behind it".
- **The condition is "a documentation comment anywhere between the `;` and the next token on its line", plus "the removal puts what stood behind the `;` at a line start".** It is not "the documentation comment itself lands at a line start". This also withholds `; /* a */ /// x` behind a line-ending gap comment. It is one cheap check over the two trivia lists, and it needs no reasoning about which comment comes first. The alternative was the narrower reading, which needs an order check.
- **The other side of "at a line start" is shown with `} /* note */; /// x` → `class K; /* note */ /// x`.** That is the current output; it follows SHARED-EMPTY-005, a comment behind the semicolon follows it, and 2A. RH8303 does not report it before or after (`--diagnostics-only`).
- **Note for the test implementer and the lead (not a finding):** `} /* note */; /** x */ class E;` reaches the SHARED-FIX-007 separation path, not the semicolon's text removal, so -012 does not cover it. In Parse mode it gives `    class C; /* note */⏎    /** x */ class E;`. I could not run None mode, where `/** x */` is the `;`'s trailing trivia, so I have not shown that its output is mode-independent. A None-mode run of that input would settle it. The same mechanism exists without a gap on `main` (`}; /** x */ class E;`, SHARED-EMPTY-005).

## Follow-up candidates

_None._
