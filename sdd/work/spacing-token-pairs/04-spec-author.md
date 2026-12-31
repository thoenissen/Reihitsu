Role: spec author
Commit: b41f75a
Verdict: change doc written

The answers to the 5 questions of `03-skeptic.md` and the lead's list are written into the change doc, the specs, and the rule pages. No visible output is undecided, so `sdd/changes/2026-12/spacing-rules-cover-token-pairs.md` is `Status: Accepted`. It lies under `2026-12`; a merge in January moves it to `sdd/changes/2027-01/`, and its two links to `2026-12/` docs change with it.

RH6026 and RH6027 are final (message of the lead). No new `FMT-*` or `SHARED-*` number is needed: FMT-SPACE-037 is widened in place.

This handover and the specs are complete for the test implementer; `02-spec-author.md` is not needed. `03-skeptic.md`, *Breaking inputs*, holds further candidate inputs.

## Changed requirements

Whole change; **bold** is new or changed again in this amendment.

- RH6001-001, RH6001-002 — `when` in front of a `(` — changed; RH6001-004 — example only
- RH6006-002, RH6006-003 — both sides of the parenthesis — changed
- **RH6006-004** — Whitespace in front of an argument list or a parameter list is reported — added; now with the anonymous method and the `new()` constraint, and a complete list
- RH6006-005 — Whitespace between a keyword and the parenthesis it owns is reported — added
- **RH6006-006** — Whitespace in front of another parenthesis is not reported — added; now stated as every parenthesis -004 and -005 do not name
- RH6007-002, RH6007-003 — changed; RH6007-004 — added; **RH6007-005** — added; now stated as every bracket -004 does not name
- RH6009-001, RH6009-002 — wording or examples; RH6009-003 — changed
- **RH6009-004** — The fix inserts the missing spaces — changed; the fix writes no space in front of a `;`
- **RH6009-005** — An opening brace glued to the character behind it is reported — added; `}` and `;` behind the brace are the complete exception; the same in every language version
- RH6009-006 — Each side of the brace is decided on its own — added
- RH6016-001 — `::` — changed; RH6016-002, RH6016-004 — examples only
- RH6026-001 to RH6026-004 — added; **title and message are now "Keywords must be preceded by exactly one space"**
- RH6027-001 to RH6027-004 — added; **RH6027-002** has an example of a side without a bound
- **FMT-SPACE-037** — One space behind an opening brace — changed (title too): every opening brace, not only that of an initializer or a property pattern
- **FMT-BREAK-044** — three expected lines of its C# 10 examples (`{ return 1; }`), and a reference; **FMT-SPACE-002, FMT-SPACE-009, FMT-SPACE-022** — references only

Non-goals: **RH6010** (names RH6026), **RH6027**; earlier RH5602, RH6015, RH6024, RH6025, `shared/comment-spacing.md`, `shared/operator-spacing.md`.

Rule pages: RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, RH6027. In this amendment: RH6006 (local function, anonymous method) and RH6026 (title). The `;` exception and the side without a bound are corner cases and are not on the pages.

### Texts

No `<value>` of an existing entry changes. The entries of the new rules, for the implementer:

| Rule | Title and message | Code-fix title |
|---|---|---|
| RH6026 | Keywords must be preceded by exactly one space | Fix space in front of keyword |
| RH6027 | Range operators must be spaced correctly | Fix range operator spacing |

## Examples for the tests

Every example block of these requirements, for the whole change:

| Requirement | Beyond its example blocks |
|---|---|
| RH6001-001, -002, -004 | `when(b)` in all three places (`case` guard, arm, `catch` filter); `when!b` and a method named `when` unreported |
| RH6006-002, -003, -004, -005, -006 | each list of -004 and each keyword of -005 on its own; both sides spaced; a tab; a comment on either side of the gap; the parenthesis on its own line; `return (a)`, `await (t)`, `case (3)`, `__makeref (a)` unreported |
| RH6007-002, -003, -004, -005 | each list of -004 on its own; `j[0] [1]`; both sides spaced; a comment; the bracket on its own line |
| RH6009-001 to -006 | `{{1, 2 }` with the outer brace fixed first, the inner first, and one Fix All; three braces in a row; `{}`, `{; }`, `{;;}` unreported behind the brace; `() =>{; }` reported once and fixed to `() => {; }`; C# 10: a brace in a one-line interpolation |
| RH6016-001, -002, -004 | `::` spaced on one side and on both |
| RH6026-001 to -004 | `when` glued on both sides with RH6001; `r.End..switch`; form feed, no-break space, space and tab in front of the keyword (the fix waits for the tab) |
| RH6027-001 to -004 | the block with `c` to `i` of -002, which runs RH6027 with RH6002, RH6006, RH6007, and RH6008; a comment on one side; a wrapped side; `$"{s[1 .. 2]}"` |
| FMT-SPACE-037 | both example pairs, each formatted twice; the second pair under C# 10, and under C# 11 once to show that the blocks break; a brace the formatter writes itself for `while`, `foreach`, `do`, `lock`, `using`, `else`, a local function; `{/* c */i++; }`; `{ /** d */   i++; }` becomes `{ /** d */ i++; }` |
| FMT-BREAK-044 | the changed example lines |
| Formatter with RH6009 | formatted C# 10 output raises no RH6009 for the side behind the brace |
| RH3202 (code fix) | the pair of the change doc, *Code fixes that format such an interpolation* |

RH6003 stays: `{ ; }` is reported by RH6003 and fixed to `{; }`, which RH6009 does not report.

### Expected values that become stale

Found by running the test projects on a throwaway copy with FMT-SPACE-037 as specified (formatter 16 failures, CLI 0, analyzer only `EveryNonOptedOutDocumentPassesVerification`, which waits for the RH6009 fix):

- `NonVerbatimInterpolationLineBreakTests.cs`, `{return ...; }` becomes `{ return ...; }` (or the same for another first token) in: `DoBodyInInterpolationGetsBracesOnItsLineInCSharp10`, `DocumentationCommentInFrontOfLocalFunctionInInterpolationKeepsItsLineInCSharp10`, `IfBodyBehindOrdinaryCommentInInterpolationGetsBracesOnItsLineInCSharp10`, `IfBodyFollowedByOrdinaryCommentInInterpolationGetsBracesOnItsLineInCSharp10`, `IfStatementInInterpolationGetsBracesOnItsLineInCSharp10`, `IfStatementInInterpolationGetsBracesWhenAnotherInterpolationOfTheStringHoldsDocumentationCommentInCSharp10`, `IfStatementInInterpolationGetsBracesWhenAnotherStringHoldsDocumentationCommentInCSharp10`, `IfStatementInNonVerbatimStringNestedInVerbatimInterpolationGetsBracesWhenOnlyTheVerbatimInterpolationHoldsDocumentationCommentInCSharp10`, `LocalFunctionAttributeInInterpolationKeepsItsLineInCSharp10`, `LocalFunctionConstraintInInterpolationKeepsItsLineInCSharp10`, `LocalFunctionInInterpolationGetsBlockBodyOnItsLineInCSharp10`, `NestedIfBodiesFollowedByOrdinaryCommentInInterpolationGetBracesOnTheirLineInCSharp10`, `NestedIfBodiesInInterpolationGetBracesOnTheirLineInCSharp10`, `NestedLoopBodiesInInterpolationGetBracesOnTheirLineInCSharp10`, `SpecExampleBracesALoopBodyOnlyInAnInterpolationWithoutDocumentationCommentInCSharp10`, `UsingStatementInInterpolationGetsBracesOnItsLineInCSharp10`.
- `RH6009...AnalyzerTests.cs`, lines 115, 217, 218, 246, 271, 335, 366: `{1 }` becomes `{ 1 }`.
- Inputs of the test classes of RH6001, RH6006, RH6007, RH6009, and RH6016 that hold an unmarked gap which is reported now; the copy did not contain the analyzer changes, so it does not name them.

## Examples checked

All fixtures lay outside the repository and are deleted; one file per code block, marks removed. "Copy" is a throwaway copy of the repository whose only change is the condition of `InitializerBraceSpacingRule`.

- **Compile** — `scripts/compile-fixture.sh` on every block of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, RH6027, FMT-SPACE-037, FMT-BREAK-044, the change doc, and the four pages RH6006, RH6009, RH6026, RH6027: 95 blocks, 16 of them with `--lang-version 10`; 90 compile. Parsed only: RH6007-004, RH6016-001, RH6016-004 (both blocks) with `CS9401` alone (unsafe modifiers without `/unsafe`); RH6027-002, last block, with `CS0029` twice, as the spec says.
- **Fix results** — for all 18 pairs of a marked input and its result (11 in the specs, 7 in the change doc), a throwaway script that inserts or deletes the whitespace each requirement names gives the result block exactly. This checks the documents, not a code fix.
- **Today's diagnostics** — `scripts/apply-fix.sh --diagnostics-only` for RH6001, RH6002, RH6003, RH6006 to RH6009, and RH6016 on the blocks: every span reported today is marked, except those of a rule the block is not about; every mark of RH6002, RH6003, and RH6008 is reported today.
- **FMT-SPACE-037, FMT-BREAK-044** — `scripts/format.sh --force --lang-version 10` in the copy, twice: the results are the spec's and the change doc's *After* blocks, and the second pass changes nothing. The *Before* block of the change doc is the output of the unchanged formatter.
- **Extent of the formatter change** — two fixtures with about 80 constructs, the unchanged formatter against the copy: with C# 10, every `{` behind which a block, anonymous object, switch expression, or `switch` statement stays on its line in a one-line interpolation changes, and otherwise only the gap behind a documentation comment behind the brace (*Internal choices*); with the newest C# version, no output changes.
- **Code fixes** — `scripts/apply-fix.sh --lang-version 10`, unchanged tree against the copy, for 51 rule IDs, chosen from the fixes that use the formatter and the attribute and brace rules, with a one-line interpolation in the changed node: exactly the 21 rules the change doc lists change their result. No fix was offered or no diagnostic arose for RH5107, RH5108, RH5412, so those three say nothing; attribute rules were run with RH5513, RH5514, and RH5517 as representatives.
- **RH3202 pair of the change doc** — `scripts/apply-fix.sh RH3202 --lang-version 10`: before and after as shown.
- **Change doc, RH6006 result** — the formatter changes none of its gaps between two tokens on one line; it only rewrites empty types to a semicolon.
- **Architecture tests** — the full run fails in three tests, all for the unbuilt rules and missing tests: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType` (RH6026, RH6027), `EveryRequirementOfAnEnforcedSpecIsCovered` (the 15 new requirements).

## Output questions

_None._

## Internal choices

- **FMT-SPACE-037 is widened** instead of adding a requirement for the other braces: one decision, one reason. `InitializerBraceSpacingRule` stays its code owner; when the implementer renames it, the `Code owners` row of `horizontal-spacing.md` and its row in `sdd/specs/README.md` change with it.
- **A documentation comment behind the brace** (`{ /** d */   i++; }`, C# 10): the gap behind the comment becomes one space. FMT-BREAK-044 lets the spacing rule of the two tokens decide there, and answer 4 makes every such pair a decided one. Recorded in the change doc under *Cases that follow these answers*; please record it as well.
- **`{` + `;` with a missing space in front** (`() =>{; }`): reported for the front side, and the fix writes only that space. It follows from answer 3 and RH6009-001.
- **The type names of RH6026** keep `...MustBePrecededBySpace...`, as RH6005, whose title also says "exactly one space", has `...MustBeFollowedBySpace...`. Alternative: `ByExactlyOneSpace`.
- **RH6010's non-goal** names RH6026 and, for any other token behind the brace, that token's own rule.
- Kept from the first draft: RH6009-006 as its own requirement; both adjacent braces reported for their one gap; "anything but exactly one space" for RH6026 includes form feeds and no-break spaces, while RH6027 follows RH6016 and looks at spaces and tabs; no shared spec for the two new rules.

## Deferred register

Settled by the answers, to be deleted with the run's note: `space-in-front-of-declaration-bracket-not-reported.md`, `tight-spread-operator-not-reported.md`, and `one-line-interpolation-block-brace-spacing.md`, whose output is now `{ return true; }` (run in the copy).

## Follow-up candidates

_None._
