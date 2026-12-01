Role: spec author
Commit: 9482f87 (97a070f plus lead-file commits)
Verdict: spec written

The prompt held no intended fix, suspected cause, or hoped-for verdict; it named the two changes to make, which rest on `00-lead.md` (answer 11, decision 7). Everything below is derived from `00-lead.md`, `03-spec-author.md`, `05-implementer.md` (D3, architecture finding), and the specs.

Files:
- `sdd/specs/analyzer/RH5110.md`: RH5110-005 added; `Uses` + FMT-STRUCT-031, SHARED-EMPTY-005.
- `sdd/specs/analyzer/RH5404.md`: RH5404-004 added; `Uses` + FMT-STRUCT-031, SHARED-EMPTY-005.
- `sdd/specs/formatter/structural-transforms.md`: FMT-STRUCT-031 gains the condition *Inside the formatted node* (the statement of the gap); `Uses` + RH5110-005, RH5404-004.
- `sdd/specs/requirement-ids.txt`: RH5110-005, RH5404-004.
- `sdd/changes/2026-12/type-semicolon-removal.md`: affected requirements, a *What* bullet, the code-fix section (RH5110 trivia case "After" = no fix offered; new RH5404 enum withheld case; the other side of the condition), *Decisions* (answer 11; the withheld fixes as a non-maintainer decision), one rejected alternative.

## Changed requirements

- RH5110-005 — No fix where a comment, a directive, or disabled text stands in front of the declaration's own semicolon — added. Cause: the formatted declaration owns a `;` behind its `}`, and the `}`'s trailing trivia or the `;`'s leading trivia holds anything but whitespace and line breaks. Trivia behind the `;`, or in the gap of a type nested inside the formatted declaration, does not withhold.
- RH5404-004 — same, for RH5404 — added. Notes that the analyzer reports no class/struct/interface/record/union that has a `;`, so in practice it is an enum.
- FMT-STRUCT-031 — clarified: at a node-level entry point, a target whose last token is its own `;` with such trivia in the gap is not passed by any caller (RH5110-005, RH5404-004, SHARED-EMPTY-005), so the requirement does not decide it; whitespace-only gaps and whole-document formatting are decided as before. FMT-STRUCT-031 had no node-level wording saying otherwise. FMT-STRUCT-016 ("every other requirement applies through every entry point") left as is: the new bullet scopes FMT-STRUCT-031 itself, as FMT-PIPE-010 scopes an unreached case.
- No shared requirement added: only RH5110 and RH5404 format a type declaration through the formatter (checked: callers of `FormatMemberOnLinesOfItsOwnAsync`/`FormatNodeInDocumentAsync` in `Reihitsu.Analyzer.CodeFixes`; RH5113 formats fields/events/delegates/properties only); the empty-type fixes already withhold the same gap (SHARED-EMPTY-005).

## Examples for the tests

- RH5110-005: four withheld inputs (`C` in namespace with own-line `// c`; `D` `} // c⏎;`; `E` `} /* c */;`; `F` `#if X⏎#endif⏎;`) and two offered (`}; // c`; nested `I` with own-line `// c` inside `O<T>`), LF and CRLF.
- RH5404-004: two withheld (`enum E { A, B } /* c */;`; enum in class with own-line `// c⏎;`) and two offered (`enum E { A, B }; // note` in class; `class H { class I { int _x; } /* c */; }`).
- Existing tests to change (D3 in `05-implementer.md`): `RH5110…VerifyFixOfOneClassRemovesTheSemicolonBehindAnOwnLineComment` and `RH5110…VerifyFixRemovesTheSemicolonBehindACommentAndKeepsTheComment` now expect no fix offered (both classes of the latter are withheld). `ReihitsuFormatterNodeClosingBraceSemicolonTests.OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes` tests a node-level case FMT-STRUCT-031 no longer decides: drop it, or keep it only as a characterization test of what the code does (it must not pin a blank line).

## Examples checked

Fixtures in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/r6/`.
- `scripts/compile-fixture.sh` on the directory: 13/13 compile (all inputs and the offered-side outputs).
- RH5110-005 withheld inputs, `scripts/apply-fix.sh RH5110` on head: all parse and are reported; today they are fixed (the withholding is not built yet).
- RH5110-005 offered side: `apply-fix.sh RH5110` gives exactly the shown outputs (LF and CRLF); `scripts/format.sh` on the inputs gives the same outputs.
- RH5404-004 withheld: `enum E { A, B } /* c */;` reported (fixed today); the enum-in-class own-line case reported (fixed today). On `origin/main` (temporary worktree, removed) the fix gave `} /* c */;` — the change doc's "Before". Whole-document formatting on head gives `enum E⏎{⏎    A, B⏎} /* c */`, as the change doc says.
- RH5404-004 offered side: `apply-fix.sh RH5404` gives the shown outputs for both; `class H { … /* c */; }` matches `format.sh`.
- `scripts/test.sh --project architecture`: 281/282; the one failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, naming RH5110-005 and RH5404-004 only (no tests yet).

## Output questions

_None._ Decision 7 withholds a fix for a rare input class; nothing visible is in question (`squad/maintainer.md`).

## Internal choices

- New requirements RH5110-005 and RH5404-004 rather than a sentence inside RH5110-003/RH5404-003: the withholding gets its own covering tests and the rule specs record the gap as a decision (`sdd/policy.md`, *Code-fix coverage*). Alternative: extend -003 of each rule.
- The withheld condition covers every comment, directive, and disabled text in the gap, including `} // c⏎;` and `} /* c */;`, whose node-level result would be correct, because decision 7 names the class by its cause and the same gap already withholds the empty-type fixes (SHARED-EMPTY-005). Alternative: withhold only for trivia that ends up on a line of its own behind the brace — narrower, but a second condition next to SHARED-EMPTY-005's.
- The spec does not prescribe where the cheap check lives (fix or a formatter query); it states the cause in tree terms. Whether the check reuses `DeclarationClosingBraceSemicolonRemovalTransform.IsSemicolonBehindClosingBrace` or the SHARED-EMPTY-005 gap predicate is the implementer's; one predicate for both is preferable.
- No rule page changes: a withheld fix for a rare class (`general-notes.md` covers it).

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
