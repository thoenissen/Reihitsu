Role: auditor
Commit: e8608472f6a409dde0b32e986c90cdbf8e4e1606
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It gave the SHAs, the slug, and the handover list.

## Scope

- Head: e8608472f6a409dde0b32e986c90cdbf8e4e1606. The checkout is at this SHA, and the tree is clean.
- Base: `origin/main` = 4350724c2c38b1da0919bfed41857d9707d8f57e. I re-read it with `git ls-remote`, and `git merge-base --is-ancestor` confirms it is merged.
- This is a full audit of `git diff origin/main...HEAD`: 7 production files, 14 test files, specs, and the change doc. The diff matches 06-implementer.md, 08-test-implementer.md, and 11-spec-author.md.
- `scripts/lane-check.sh behavior-change` says: confirmed.
- All fixtures are in `/tmp/aud/` (outside the repository). "Other build" means the fixture with its `#if X` and `#if !X` swapped, checked with `scripts/compile-fixture.sh`.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace` / `IsGapReadByAnotherBuild` (used by `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon`); FMT-STRUCT-031 *Another build* | FC-001, FC-044, FC-016 | – | same requirement | See *Finding 1* below. The guard reads only the gap between the brace and the semicolon. A conditional group that ends **inside the declaration** — after its first token, up to the closing brace's leading trivia — can make another build read that `}` as a different brace, which then needs the `;`. The semicolon is removed, and that build no longer compiles (FMT-PIPE-003). Issue thoenissen/Reihitsu#2239 states the requirement as "changes nothing the code compiles to in any build configuration" for an empty type, and member `a2` (an empty type) fails it. The change doc's *Why* says the new condition "states that precondition", but it does not. This is pre-existing on `main`: the removal path is unchanged for these inputs. | Refuse the class by its cause (FC-044, `findings.md`, *Refuse by the cause*). Keep the semicolon also when a conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands in the trivia of a token of the declaration after its first token, the closing brace's leading trivia included. That is a cheap trivia-kind check over the declaration's span. An empty type then keeps its braces through FMT-STRUCT-018's *A kept semicolon* bullet. State the cause in FMT-STRUCT-031 *Another build*, and correct the change doc's *Why*. |
| 2 | low | `EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsBracesForAnotherBuild`, `if (ContainsDisabledText(closeBrace.TrailingTrivia))` | – | – | PR-introduced | Dead branch. Roslyn never puts disabled text in trailing trivia: it always follows a directive, in leading trivia. In the formatter path, the removal transform's split (`CountTrailingTrivia`) stops at disabled text, so the brace never gets any either. The branch cannot be true for any tree a caller passes. | Drop the branch. FMT-STRUCT-018's "in the brace's trailing trivia" wording is harmless and can stay or go. |

### Finding 1 — the counterexamples

Every input below compiles in both builds, and every output fails in the build that defines `X` with CS1002 (`; expected`). `scripts/format.sh` removes the semicolon in each case.

`a1.cs`, a type with members. The `#endif` sits in the closing brace's leading trivia, and the disabled branch opens an initializer:

```csharp
class A
{
    int _x;
#if X
    int[] _a =
    {
#endif
}
;
#if X
}
#endif
```

The output is the same text without line 9 (`;`). The `X` build then reads `int[] _a = { } }`.

### Finding 1 — the class enumerated

Axis A is where the conditional boundary stands that changes what the `}` closes in the other build:
- A1: in the closing brace's leading trivia;
- A2: in front of a member that parses in both contexts, such as `int _y;`, which is a field in one build and a local in a lambda body in the other;
- A3: between the header and the opening brace;
- A4: in the gap.

Axis B is what the analyzed parse holds in the other branch:
- B1: disabled text;
- B2: nothing, because the other build only excludes active code (`#if !X`).

Axis C is the declaration:
- C1: with members;
- C2: empty;
- C3: nested.

| Member | Fixture | Result |
|---|---|---|
| A1, B1, C1 | `/tmp/aud/in/a1.cs` | **fails** |
| A1, B1, C2 | `/tmp/aud/in/a2.cs` | **fails**. The braces are kept by `HasMeaningfulBodyTrivia`, but the semicolon goes. |
| A2, B1, C1 | `/tmp/aud/in2/c1.cs` | **fails** |
| A1, B2, C3 | `/tmp/aud/in2/c2.cs` | **fails**. There is no disabled text at all, so a "disabled text" refusal would not cover it. |
| A3, B1, C1 | `/tmp/aud/in2/c3.cs` | **fails** |
| A4 | the run's tests | holds; this is what the run implements |
| boundary only in front of the declaration's first token | argued, not run | holds. With no conditional directive after the first token, the declaration and its semicolon lie in one conditional region. Every build that compiles them reads the same tokens, and a type declaration parses only as a type declaration, so the `;` is its own. |

The same cause reaches the RH5110 and RH5404 fixes for a nested type, because they format through the formatter and RH5110-005 and RH5404-004 withhold only for the formatted declaration's own semicolon. Every caller reaches it: the CLI and whole-document formatting.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Keep the semicolon behind a closing brace (FMT-STRUCT-031 *Another build*) | Brace trailing trivia plus semicolon leading trivia, and the related directives of each conditional directive there (`GetRelatedDirectives`) | The compiler's parse in the other build: which tokens precede the `;` | Disagrees: conditional groups that end inside the declaration (finding 1) are outside the span | finding 1 |
| Withhold the empty-type fixes (SHARED-EMPTY-007), `HasConditionalBoundaryInFrontOfSemicolon` | The same gap, through the same walk with `groupOfOneBranchCounts: true` | The former `ContainsUnbalancedConditionalDirectives` reading of the same span | Agrees. I traced every case: `#if` without `#endif` in the gap; `#elif`/`#else` at nesting 0; an `#endif` whose `#if` is in front of the gap or outside the tree; nested groups; a group with an `#else` closed in the gap. The old and new results are equal. | ok |
| Keep an empty type's braces (FMT-STRUCT-018), `KeepsBracesForAnotherBuild` | A kept own semicolon. Otherwise: the brace's trailing trivia (dead, finding 2), the removed semicolon's leading trivia (code-fix path), the next token's leading trivia, or the `IsRootFollowedByDisabledText` fact at `None` | The FMT-STRUCT-031 removal, which runs first in the structural phase and moves the removed semicolon's disabled text into the next token's leading trivia | Agrees. The removal runs before `EmptyTypeDeclarationSemicolonTransform` (`StructuralTransformPhase.CreateRewriters`). The code-fix path reads the document, with the semicolon still present. | ok |
| Root followed by disabled text (FMT-PIPE-024 row), `ComputeFollowedByDisabledText` | The leading trivia of the document token behind the root's last token (EOF included) | `KeepsBracesForAnotherBuild` at `nextToken.IsKind(None)` | Agrees. It is read only where the next token lies outside the root. `FormatNode` and every whole-document context leave it `false`, and a whole-document root always has an EOF token. | ok |
| A kept semicolon is no continuation line (FMT-INDENT-040), `ContinuationLineContributor.IsScopeToken` | Any `;` for which `IsSemicolonBehindClosingBrace` holds | `IsRemovedSemicolon`: after the structural phase, only kept ones remain | Agrees. The removal transform always runs; no `ConfigurableStructuralTransforms` flag gates it. I checked a node-level depth > 0 with `apply-fix.sh RH5110` on a namespace-nested fixture (`/tmp/aud/fix5110`): `;` lands in column 8, under the nested brace, LF and CRLF. | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The gap reading for FMT-STRUCT-031 and SHARED-EMPTY-007 | `rg "HasConditionalBoundaryInFrontOfSemicolon\|KeepsSemicolonBehindClosingBrace\|IsGapReadByAnotherBuild"`: the one walk is `EmptyTypeDeclarationSemicolonAnalysisUtilities.IsGapReadByAnotherBuild`, with one flag. The consumers are `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (line 267), and `KeepsBracesForAnotherBuild`. `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives` is still used only by `ControlFlowBraceTransform`, which is a different decision. | one owner |
| Braces kept for another build (FMT-STRUCT-018) | `CanConvertSafely` (5-arg) → `KeepsBracesForAnotherBuild`. The callers are `EmptyTypeDeclarationSemicolonTransform.CanConvert` and the fix base (3-arg → 4-arg → 5-arg). | one owner |
| A type semicolon behind its brace | `rg "BaseTypeDeclarationSyntax.*SemicolonToken"`: only `IsSemicolonBehindClosingBrace` | one owner |
| Column of the kept semicolon (FMT-INDENT-040) | `ContinuationLineContributor.IsScopeToken` only. Block indentation places the token by its depth. | one owner |
| Node-level fact | `FormattingContext.IsRootFollowedByDisabledText`, set in `ReihitsuFormatter` (2 call sites). `rg "new FormattingContext("` found 6 more constructions, which leave it `false`: whole-document roots, `FormatNode`, the using-organizer, and the CLI trace. | one owner; matches the FMT-PIPE-024 row |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationClosingBraceSemicolonAnotherBuildTests` (all) | Kept or removed semicolon, exact text, every declaration kind | Any changed character, under LF or CRLF; a second pass that changes the output; a phase that changes the output when run alone | `AssertRuleResult` | adequate |
| `EmptyTypeDeclarationAnotherBuildTests` (all) | Braces kept or converted, exact text | same | `AssertRuleResult` | adequate |
| `KeptDeclarationSemicolonColumnTests` (all) | The `;` column equals the column where the brace's line begins | same | `AssertRuleResult` with explicit expected text, so the column is pinned | adequate |
| `DeclarationClosingBraceSemicolonRemovalTests`, `EmptyTypeDeclarationTrailingSemicolonTests` (changed rows) | The moved rows' new outputs; the removed side stays | same | `AssertRuleResult` | adequate |
| `ReihitsuFormatterNodeClosingBraceSemicolonTests`, 4 new tests | Node-level result per entry point, including the `FormatNode` counter-example | Text mismatch, a second pass changing it, LF/CRLF drift | `AssertFormatsTarget` (two passes), `AssertFormatsNode` | adequate |
| RH5110 and RH5404 `…AnotherBuildTests` | The fix result equals whole-document formatting; Fix All | Fix output mismatch; non-convergence | `VerifyCodeFixWithEndOfLine`, `BatchCodeFixTestsBase` | adequate |
| RH5412 to RH5416 and RH5418, `…ReportedWithoutCodeFix` / `…KeepsTheFix` | Fix withheld or offered; diagnostic kept | A fix being offered; a missing diagnostic | `VerifyNoCodeFixIsOffered`, `VerifyCodeFixWithEndOfLine` | adequate |
| Missing | Finding 1's class: a conditional boundary inside the declaration | — | — | no test exists. It is part of finding 1's repair. |

## Failure classes dismissed

- **FC-002:** "whose `#if` stands in front of the gap" and "of one branch" are explicit conditions (`group[0].SpanStart < gapStart`, `group.Any(elif/else)`), with tests on both sides. The FC-002 gap that remains is the scope of the decision itself, which is finding 1.
- **FC-003:** both sides of every condition are tested (R1 to R4 removed; K1 to K9 kept; the "next token that stays" pair; `FormatNode` / `FormatNodeInDocumentAsync`).
- **FC-004, FC-005, FC-019, FC-020, FC-021:** the kept semicolon leaves every gap as written. On the removed side, the trivia split is unchanged code. `/tmp/aud/in/b1`, `b4`, `b6`, and `b7` show comments, `#elif`, `#pragma`, and end-of-line comments around a kept semicolon kept in place.
- **FC-006, FC-022 to FC-026, FC-029, FC-036, FC-045:** no rewrite of expressions, literals, identifiers, members, or types. A kept semicolon is the input as written.
- **FC-007, FC-008, FC-009:** the fix tests check convergence and Fix All. No action is offered that cannot change the document: the empty-type fixes are withheld through `CanConvertSafely`.
- **FC-010, FC-011, FC-012:** I ran a second `scripts/format.sh` pass over all 13 audit fixtures (`/tmp/aud/fmt_b` → `fmt_c`), and nothing changed. There is no loop. The removal and the conversion only drop tokens.
- **FC-013:**
  - RH5113 and RH5204 give no diagnostic on any kept-semicolon output (`apply-fix.sh --diagnostics-only`, `/tmp/aud/diag`, LF and CRLF).
  - RH6003 reports the `/* c */ ;` line of the FMT-INDENT-040 example. That output is decided by unchanged FMT-SPACE-001: the `;`'s leading trivia holds line breaks, so the gap is left as written.
  - The same disagreement exists on `main` for any declaration semicolon that a comment starts the line in front of, for example `delegate void D()⏎    /* c */ ;`: the formatter keeps it and RH6003 reports it (`/tmp/aud/sp`). So this is not a defect of the run; see *Follow-up candidates*.
- **FC-014:** no new rule.
- **FC-015, FC-016:** see *Policy ownership*. For FC-016 on the sibling declaration kinds: the removal path covers every kind through one switch, and each empty kind has a test row. Finding 1 is the FC-016 sibling that is not covered.
- **FC-017:** see *Assertion adequacy*.
- **FC-018:** no rename.
- **FC-027:** top level, nested, block-scoped and file-scoped namespace, and extension container are tested. A node-level depth > 0 holds (`/tmp/aud/fix5110`).
- **FC-028, FC-041:** `FormatNode` and the node-in-document entry points differ only where FMT-STRUCT-018 and FMT-PIPE-024 now say they differ, and the tests pin it. Condition 3 read through `GetRelatedDirectives` in a detached root is in *Hints*.
- **FC-030:** the RH5110 and RH5404 fixes format only their node. The new fact is about the token behind it, read, not written.
- **FC-031:**
  - Every changed summary and remark describes the new code: `CanConvertSafely` (both), `HasConditionalBoundaryInFrontOfSemicolon`, the removal transform's summary and remarks, `IsScopeToken`, `FormattingContext`, and the two `ReihitsuFormatter` summaries.
  - `StructuralTransformPhase.CreateRewriters` remarks (unchanged) still hold.
  - There is no `TODO` and no tracker number in `src` or `tests` (`git diff … | grep`).
- **FC-032:** I re-ran nothing that depends on stale results. My fixtures ran on the head build that `scripts/format.sh` and `apply-fix.sh` built.
- **FC-033, FC-034, FC-035:** the issue's six inputs are tested as written (K1, K2). Expected values come from the spec examples and the maintainer answers, not from a patched copy (05 and 08 state it, and I checked the FMT-INDENT-040 and FMT-STRUCT-018 examples against the tests).
- **FC-037:** no text-only claim.
- **FC-038 to FC-043:** nothing is declared unsupported (answer 3B), and no guard serves a declared shape.
- **FC-040:** the guard reads directives and disabled text, not comments. The documentation mode does not change where a directive or disabled text is attached.
- **FC-044:** reached; it is finding 1.
- **FC-046:** each check is constant per closing brace, apart from `GetRelatedDirectives`, which is linear in one group's size. `ComputeFollowedByDisabledText` is O(1). No recursion and no per-node `ReplaceNodes`.

## Architecture findings

_None._

Finding 1 is a guard that models what another build configuration compiles (FC-044). It is not two components owning one decision. `findings.md` handles such a guard as a refusal from the first finding, by a cheap check on the cause. That is the suggested change; it needs no structure.

## Hints

- **Condition 3 in a detached node-level root (FC-041), uncertain and not run.** `IsGroupReadByAnotherBuild` reads `GetRelatedDirectives`. In a node-level root formatted as a tree of its own, an `#if` in a nested type's gap whose `#else` and `#endif` lie behind the target sees a group of one branch. So the nested semicolon would be removed, while whole-document formatting keeps it.
  - It needs the target's closing brace inside a conditional branch, for example the RH5110 fix on `O` parsed with `X` in `class O<T> where T : class { class A {…}⏎#if X⏎    ;⏎}⏎#else⏎    ;⏎}⏎#endif`.
  - Only condition 3 can differ, and 02-spec-author.md shows that condition 3 is not needed for safety, so the result still compiles.
  - It is rare and contrived. I report it only as a possible FC-028 difference.
- **Pre-existing formatter output outside the run.** `/tmp/aud/in2/c2.cs` shows the lambda block in a field initializer laid out at column 22 (`System.Action a = () =>⏎                      {`). This is unrelated to the run.

## Follow-up candidates

- **RH6003 reports a formatter output: whitespace between a comment that starts the line and a declaration's semicolon.** Input `class C⏎{⏎    delegate void D()⏎        /* c */ ;⏎}`.
  - On `main` and on this head, `scripts/format.sh` keeps it unchanged (FMT-SPACE-001: the `;`'s leading trivia holds a line break), and `apply-fix.sh --diagnostics-only RH6003` reports `(4,16)`.
  - The run adds one more producer of the shape: the FMT-INDENT-040 example `/* c */ ;` behind a kept type semicolon.
  - Structural cause: the horizontal-spacing phase (FMT-SPACE-001) and RH6003-001 decide the same gap, between a line-starting comment and the `;` it leads, with different scopes. RH6003-001's Why claims that "formatted code raises no RH6003".
  - It is rare (a comment in front of a semicolon on its own line) and belongs in `Backlog` (`sdd/policy.md`, *Formatter completeness*).
- The RH5404-003 wording candidate from 02-spec-author.md is still open; it is not re-checked here.
