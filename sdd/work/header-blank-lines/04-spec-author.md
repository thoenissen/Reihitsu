Role: spec author
Commit: 2a25c44 (code as on `main` at 27e63c0)
Verdict: change doc written

The draft is amended with answers 10 to 19 and decision 3 of `00-lead.md`, and the change doc `sdd/changes/2026-12/header-blank-lines.md` is `Accepted`. One new output question, 20, is open: a case between answers 10 and 16. The spec decides nothing about it, and every other test can be written without it. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- SHARED-HEADER-001 — A header element needs a blank line behind it — changed: the places are stated by the lines of the gap (answers 10, 11, 14, 16); the exemption "when the formatter inserts no blank line" is gone
- SHARED-HEADER-002 — Code on the element's line is not reported — changed: code behind a comment that spans several lines is reported (12)
- SHARED-HEADER-004 — The fix inserts the missing blank lines — changed: offered with a syntax error elsewhere (15); examples of 11 and 14
- SHARED-HEADER-006 — An element at a syntax error is not reported — added (13, 15)
- SHARED-HEADER-007 — Code behind a comment that spans several lines gets no fix — added (12)
- RH5050-001, RH5051-001, RH5052-001, RH5053-001 — clarified: refer to SHARED-HEADER-006 too
- RH5050-002, RH5051-002, RH5052-002, RH5053-002 — clarified: refer to SHARED-HEADER-007 too

Pages of RH5502, RH5504, RH6011, and RH6012: the blank line in both example blocks (17). Everything else stands as `02-spec-author.md` lists it.

## Examples for the tests

Those `02-spec-author.md` names, with SHARED-HEADER-001 to SHARED-HEADER-007 as they stand now.

## Examples checked

Every C# block of `shared/header-blank-lines.md` and of sections 9 to 14 of the change doc, 95 in all, was written to a fixture directory outside the repository, without markup.

- `scripts/compile-fixture.sh`: 71 compile. Parsed only: the blocks of SHARED-HEADER-006, change-doc section 12, and the last-but-one pair of SHARED-HEADER-004, which show a syntax error on purpose (CS1001, CS1002, CS1003, CS0439, CS1022, CS1028, CS1029); the block with `extern alias` (CS0430); the RH5502 page example (CS0246 for `First` and `Second`).
- Every fix pair (SHARED-HEADER-004, SHARED-HEADER-007, sections 9, 10, and 12): input and output differ only in blank lines.
- `scripts/format.sh --force`, today's code: every fix result stays unchanged, except the one that keeps the RH5032 gap (answer 11), where the formatter adds the line below `#region R`; formatting input and fix result gives the same text. The pairs with a syntax error, and those with code behind a comment that spans lines, are left unchanged by the formatter, as the spec says.
- `scripts/apply-fix.sh --diagnostics-only` for RH5020, RH5031, RH5032, RH5104, RH8303, and RH5501: each reports where sections 9 to 13 and SHARED-HEADER-002 name it.
- Not run, because it is not built: what RH5050 to RH5053 report, and their fixes.
- `scripts/test.sh --project architecture`: 365 of 368 pass; `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, and `EveryRequirementOfAnEnforcedSpecIsCovered` fail only because the rules and tests do not exist yet.
- The rule-page tests (`RuleDocumentation*`, analyzer project): one failure, naming only RH5050 to RH5053, which no analyzer reports yet; the four edited pages pass.

## Output questions

**20 · RH5050 to RH5053 · documentation of the next declaration on the element's line, with a blank line that stands lower in the gap**

Input 1:
```csharp
using System; /// <summary>C</summary>
#pragma warning disable CS0169

class C;
```
Input 2:
```csharp
using System; /// <summary>C</summary>
// note

class C;
```
Input 3:
```csharp
using System; /// <summary>C</summary>
#region R

class C;

#endregion // R
```

Before (`main`): RH8303 (Element documentation header must be preceded by blank line) reports the documentation comment in all three; in input 3, RH5031 (Region directives should be preceded by a blank line) reports the `#region` as well. The formatter and the RH8303 fix move the comment below a blank line; for input 1, the fix gives:
```csharp
using System;

/// <summary>C</summary>
#pragma warning disable CS0169

class C;
```

After, A (recommended): the new rule reports none of the three. Any blank line in the gap counts when such documentation stands on the element's line.

After, B: `using System;` is reported in all three as well, and no fix is offered.

The neighbours are decided: with the blank line directly below the element's line, or below `#pragma warning restore`, only RH8303 reports; without any blank line in the gap, both report, without a fix; and without the documentation comment, `using System;` is reported in all three.

Why A: once the comment is moved, the blank line behind the element is there, so the place of the comment is the only thing wrong with this gap for the new rule.

Why it is open: the reason of answer 16 gives A, but answers 6, 7, and 10 report the same gaps without the documentation comment. It touches SHARED-HEADER-001 and SHARED-HEADER-005.

## Internal choices

Cases I read as covered, for the lead to confirm:

- A region directive below a whole conditional group behind the head of a file-scoped namespace is not reported by RH5053. Answer 14 is about a group that stays with the element; behind the head, FMT-BLANK-026 puts the group with the code behind it. Stated in SHARED-HEADER-001 with an example, and in the change doc's decision.
- A region directive below a restoring directive or a group is also reported when a blank line stands higher in the gap, such as directly below the element. Answer 14 names no exception, and for code in the same place answer 7 reports it. Follows from the text of SHARED-HEADER-001; no example.
- A comment that spans lines on a line of its own, with the code behind its closing `*/`: reported, and the fix is offered. Answers 6 and 10 report a comment directly below the element, and SHARED-DIAG-010 reports a shape the formatter refuses. Example in SHARED-HEADER-007.

Choices of wording:

- The syntax-error exemption and the withheld fix for code behind a comment are requirements of their own, because each has its own reason; the alternative was to extend SHARED-HEADER-001 and SHARED-HEADER-005.
- The region clause and the exemption are stated by the cause, as decision 3 asks. A "syntax error" is an error the compiler finds while parsing, so an unresolved alias or type exempts nothing.
- Answer 19 is a decision in the change doc only. `Code owners` of the shared spec stays `—`; the implementer names the shared type there, in `sdd/specs/README.md`, and in the blank-line row of `sdd/formatter-architecture.md`.

## Follow-up candidates

_None._
