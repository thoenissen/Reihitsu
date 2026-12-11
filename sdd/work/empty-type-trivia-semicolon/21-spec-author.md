Role: spec author
Commit: 7cfe535a012c35d03452ce938734ae5560cc6604
Verdict: spec written

This round carries out decision 23 in `00-lead.md` (architecture finding #5 of `20-auditor.md`, which repeats the class of #1): the fix is withheld, by its cause, wherever a documentation comment behind the semicolon would be moved to the start of a line. It is not a repair round. I worked from `00-lead.md`, `20-auditor.md`, `13-spec-author.md`, the SHARED-EMPTY spec, and the accepted change doc. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 23. `⏎` is a line break below.

## Changed requirements

Revised on decision 24 (refuse by the cause alone), which the lead sent mid-task. The condition "the removal puts what stood behind it at a line start" is dropped.

- SHARED-EMPTY-012 — No fix for a documentation comment behind the semicolon — **added**. The cause, stated in syntax-tree terms:
  - the gap between `}` and `;` holds a comment, a directive, or disabled text (the SHARED-EMPTY-006 situation);
  - and a documentation comment stands between the semicolon and the next token on the semicolon's line, in the semicolon's trailing trivia or in the next token's leading trivia. It is recognized by its text, as in SHARED-EMPTY-008: exactly `///`, or `/**` that is not `/**/`.

  This holds in every documentation mode and wherever the removal puts the comment, whether at a line start or on the declaration's line. It also holds whatever the next token is: a member, the containing `}`, or end-of-file. An ordinary comment there keeps the fix. A documentation comment behind the semicolon with a whitespace-only gap stays SHARED-EMPTY-005's, so `main`'s behavior there is unchanged.
- SHARED-EMPTY-009 — clarified. Cells O and P are removed from its positive example, which now shows only cell N. Its comment sentence hands an ordinary comment to -006 and a documentation comment to -012.
- SHARED-EMPTY-005 and SHARED-EMPTY-006 — clarified. The withholding range now reads -007 to -012. In -006, *Behind the semicolon* states that a documentation comment behind the semicolon is withheld by -012.
- Bookkeeping:
  - `requirement-ids.txt`: SHARED-EMPTY-012 added.
  - RH5412–RH5416 and RH5418 specs: the *Uses* row and the opening sentence gain -012.
  - `formatter/structural-transforms.md`: the *Uses* row and the FMT-STRUCT-031 `Why:` list gain -012.
- Change doc:
  - *Affected requirements*, *What*, and the "stay without a fix" block gain -012, the block with a `; /// x` cell.
  - The -009 decision now says "ordinary comment".
  - New decision, *No fix for a documentation comment behind the semicolon*. It is not a maintainer answer, and it replaces decision 18's reading for O and P.
  - Two new rejected alternatives: per-position repair, and the narrower line-start condition.

Rule pages: unchanged. The change withholds a fix for a rare class (role step 4).

## Examples for the tests

The requirement ID is **SHARED-EMPTY-012**. All of these are in RH5412. Pin every cell in **None, Parse, and Diagnose**, LF and CRLF, with `VerifyCodeFixWithEndOfLineAndDocumentationMode`, or a no-fix counterpart that takes the documentation mode.

Tests to change:

- `VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell O): it becomes **no fix offered**. Retag it to SHARED-EMPTY-012 and rename it, for example `…WithholdsTheFixInEveryDocumentationMode`.
- `VerifySingleLineDocumentationCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode` (cell P): same change, no fix offered, retag to SHARED-EMPTY-012, rename.
- `VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode` (cell N): unchanged output. Add `[Requirement("SHARED-EMPTY-012")]`, since it is the other side of the requirement.

Tests to add, from the SHARED-EMPTY-012 examples:

1. Negative, `namespace R … } // note⏎    ; /** x */ class E;`: no fix offered.
2. Negative, `namespace S … } /* note */; /// x` (K): no fix offered. The documentation comment stays on the declaration's line.
3. Negative, `namespace S … } /* note */; /** x */ class E;` (L): no fix offered. This is the SHARED-FIX-007 separation path.
4. Negative, end of file, `    class D⏎    {⏎    } // note⏎    ; /// x` with nothing after it: no fix offered. This is the auditor's `e1`.
5. Negative, end of file, `    class F⏎    {⏎    } // note⏎    ; /** x */` with nothing after it: no fix offered. This is the auditor's `e2`.
6. Positive, `namespace T` with H (`; // tail`): gives `    class H; // note⏎    // tail`.
7. Positive, end of file, `    class D⏎    {⏎    } // note⏎    ; // x`: gives `    class D; // note⏎    // x`. This is the auditor's `e3`.

One test per cell is fine. The end-of-file inputs must end without a line break after the comment, as the spec blocks show; a raw string literal ends that way. In Diagnose mode, cells P and K and the end-of-file cells may raise compiler warning CS1587 (an XML comment not placed on a valid element). It is a warning, and the input carries it.

`scripts/test.sh --project architecture`, on the first draft: 281 pass, and 1 fails as expected. `EveryRequirementOfAnEnforcedSpecIsCovered` reports `SHARED-EMPTY-012: no test covers it` until the tests above are tagged.

## Examples checked

The fixtures are in `/tmp/sa21` and `/tmp/sa21/ex2`, outside the repository. Each spec block was extracted verbatim, with the markup removed. Commands: `scripts/compile-fixture.sh <dir> --lang-version 12`, `scripts/apply-fix.sh RH5412 <dir> --lang-version 12` (Parse mode only, because apply-fix has no documentation-mode option), and `--diagnostics-only`.

- SHARED-EMPTY-012, negative example (O, P, R, K, L): compiles, with 5 diagnostics. The head still offers all of them, as expected before the guard exists.
- SHARED-EMPTY-012, the two end-of-file negative files: each compiles with 1 diagnostic. The head offers both, and `e1` and `e2` put the comment in column 0 in Parse mode, which is finding #5.
- SHARED-EMPTY-012, positive `namespace T` (H) and end-of-file `; // x`: inputs and outputs compile, and the outputs match the head under LF and CRLF. None and Diagnose are not run by any script; the tests pin them.
- SHARED-EMPTY-009, changed positive example (N only): input and output compile, and the output matches. Its other examples are unchanged.
- Change doc, "stay without a fix" block: compiles, with 7 diagnostics. Formatting does convert the -012 cells (`scripts/format.sh` on copies), so the `Why:` sentence "Formatting the document still converts the declaration" holds.

## Output questions

_None._ SHARED-EMPTY-012 withholds the fix for a rare class, and its output equals `main`, where every non-whitespace gap was withheld. Cells O and P were offered only under decision 18, which was the lead's reading of a pattern and not a maintainer answer. The PR Review notes that list them as answered patterns need to drop them.

## Internal choices

- **A new requirement rather than widening SHARED-EMPTY-008 or -009.** Each existing requirement has its own cause. -008 is a documentation comment in the gap. -009 is the containing `}`. -012 is a documentation comment behind the `;` whose place in the tree depends on the mode.
- **-012 applies only when the gap holds a comment, a directive, or disabled text**, the situation this change opened. A whitespace-only gap with a documentation comment behind the `;` stays SHARED-EMPTY-005's, so `main`'s output for it does not change. Widening -012 to that case would be a visible change that no answer covers.
- **The line-start condition is dropped, on decision 24.** It was my first draft's choice, and the lead decided against it. This also closes the SHARED-FIX-007 separation input `} /* note */; /** x */ class E;`, whose None-mode output I could not verify. It is now cell L of the negative example.

## Follow-up candidates

_None._
