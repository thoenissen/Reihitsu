Role: auditor
Commit: 13c34be6daffbc95d1e8b102d0b493fb383cc0cd
Verdict: findings

My prompt named the issue, the slug, the lane, the SHAs, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Scope

Full audit. Head `13c34be6daffbc95d1e8b102d0b493fb383cc0cd`, the checked-out commit, with a clean working tree. Base `origin/main` at `42be21379268ba5f995a65504f63407942e1c3a2`: a fresh fetch gives the same SHA, and it is an ancestor of the head. The diff matches handovers 01 to 07: specs, a change doc, the RH7101 code-fix registration, `ReihitsuFormatter` (now partial, plus `ReihitsuFormatter.SplitField.cs`), one cref in `PrecheckPhase`, new and rewritten tests, and cref disambiguation in 24 formatter test files. `scripts/lane-check.sh behavior-change`: confirmed.

Evidence I ran myself: `scripts/apply-fix.sh RH7101` on 8 constructed fixtures, each under LF and CRLF (`/tmp/aud1835/a`, outside the repository), and on the same fixtures with the refused comment removed (`/tmp/aud1835/b`). The fixtures were: a refused shape in a nested enum; a type closed by `};`; a record with a primary constructor; a `#if !RELEASE` around a method in front, with `#endif` in the target's leading trivia; a `#region` inside a method, with `#endregion` in the target's leading trivia; a same-line member behind followed by a left-out method; a target with a multi-line initializer as the first member, with a blank line after `{`; and a generic type with a constraint clause. Result: 16 of 16 `fixed`, 0 `no-fix-offered`. With the comment text removed, the output is byte-identical to the shape-free run. I trusted the cleaner's build and the roles' focused test runs.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/shared/code-fixes.md` SHARED-FIX-010, second bullet; `ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)` summary (`src/Reihitsu.Formatter/ReihitsuFormatter.cs`, about line 458); callers `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs:180`, `ExpressionBodyToBlockCodeFixProviderBase{TNode}.cs:142` (RH3208 through `GetFormattingInput`, which returns the line-starting label), `FluentChainCodeFixHelper.IsFormattingRefused` (`Core/FluentChainCodeFixHelper.cs:47`) | FC-015, FC-031 (spec/doc against code) | – | PR-introduced | The run rewrote the bullet from "a fix that formats its target in a context with `FormatNodeInDocumentWithContextAsync` — the context" to "— the target in the context, which the fix passes to the query together (FMT-UNSUP-007) …". The new `FindUnsupportedSyntax(SyntaxNode)` summary says the same: "a fix that formats a target in a context asks `FindUnsupportedSyntax(SyntaxNode, SyntaxNode)`". Only RH7101 does this. The other three fixes that call `FormatNodeInDocumentWithContextAsync` (RH5111, RH3208, and the fluent-chain fixes) still ask the single-node form with the context, so the MUST the run wrote does not hold for them, and the doc comment misdescribes them. Their answers are the same today, because the pair form falls back to `PrecheckPhase.FindUnsupportedSyntax(context)` for every target that is not a split field. So nothing visible is wrong. Still, there are now two ways to ask about one entry point, and the spec names only one of them. Members that hold: RH7101 (pair form). Members that fail the letter: RH5111, RH3208, fluent chains. | Make the spec and the code agree. Either (a) have the three callers pass target and context to the pair form: one line each in RH5111 and `FluentChainCodeFixHelper` (`FindUnsupportedSyntax(chainNode, GetContextNode(chainNode) ?? chainNode)`), and for RH3208 a change to the base's single-node `GetFormattingInput` hook. That gives one way to ask. Or (b) reword the SHARED-FIX-010 bullet and the summary, so that a context fix asks about the context, and asks about the target and the context together where the field split splits the target. (b) is text only; (a) keeps a single question form. The owner decides. |
| 2 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.SplitField.cs` | FC-031 | – | PR-introduced | The cleaner's split created the new part with these problems: (1) Its type doc comment holds two `<summary>Reihitsu code formatter</summary>` elements, lines 22–27. The other partial parts in the formatter, such as `PrecheckPhase.*.cs`, carry one summary that names what the part holds. (2) The usings were copied from the main part, and several are unused: `System.Threading.Tasks`, `Pipeline.DocumentationComments`, `Pipeline.Precheck`, and `Pipeline.UsingDirectives` appear only on their `using` lines, and `Data` / `Data.Enumerations` / `Pipeline` look unused too. (3) `FindCorrespondingNode` serves only the non-split path of `FormatNodeInDocumentWithContextAsync` (`ReihitsuFormatter.cs:308`), yet sits in the split-field part. (4) In `FormatSplitFieldInContext`'s remarks, line 149 is about 200 characters long: the new sentence was not rewrapped. None of these reaches compiled behavior. | Give the part one summary that names its responsibility (the split-field path of the context entry point), and drop the unused usings. Move `FindCorrespondingNode` back to the main part if RH2111 allows it; if not, name it in the part's summary. Rewrap the remark. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the target a split field, so the phases get the reduced input (`IsSplitFieldInContext`) | target ≠ context; target is a `FieldDeclarationSyntax`; `FieldDeclarationSplitTransform.Splits` on the target in the document | The entry point's dispatch: `targetNode == contextNode` returns first, then `targetNode is FieldDeclarationSyntax && SplitsFieldDeclaration(...)` (`ReihitsuFormatter.cs:274`) | Agree. Both end in `FieldDeclarationSplitTransform.Splits`, and the ≠ condition is the earlier return. `Splits` evaluated on the copy's field gives the same answer: same parent kind, same leading trivia, no kept-part annotations on the context path | holds (second statement noted as a hint) |
| A member in front shares the target's line (`MayShareLineWithPrecedingMember`) | `targetIndex > 0`; trailing trivia of the previous token plus leading trivia of the target's first token, line ends counted by `SyntaxTriviaUtilities.EndsLine` (EOL, directive, disabled text, `///`; not a line break inside `/* */`) | FMT-PIPE-029's write-back decision `mayShareLineWithPrecedingMember` in `FormatSplitFieldInContext` | Identical: both call the same method, and the inline copy is gone | holds |
| A member behind shares the target's line (`MayShareLineWithFollowingMember`) | `targetIndex < Count - 1`; the target's last token's trailing trivia plus the next token's leading trivia | `mayShareLineWithFollowingMember` in `FormatSplitFieldInContext` | Identical (same method) | holds |
| Which members the copy keeps (`CreatePhaseInput`) | indices `[first kept, last kept]` around the target in `declaringType.Members`; type tokens kept whole | FMT-PIPE-039 ("directly in front or behind … nothing in the gap starts a line"); the query builds its input through the same method | Agree. The query and `FormatContext` call `CreatePhaseInput`; only the replacement target differs (plain vs. annotated) | holds |
| Pair query rejects the call (`FindUnsupportedSyntax(target, context)`) | same tree; context full span contains the target's | The entry point: same checks, plus `HasSyntaxErrors` | Differ on a tree with a syntax error. No caller reaches that: SHARED-FIX-011 withholds every fix there, and the decision is recorded as lead decision 5 | holds (no caller) |
| Location mapped past the members left out (`MapPastLeftOutSpans`) | a start that falls where a left-out member stood maps behind it; an end there maps in front of it; spans in ascending order | `MapToCallerTree`'s constant offset for the copy's start | Consistent. Traced for a shape behind one or more left-out members and for a context above the type. Pinned by the `…IsReportedWhereItStands` tests and the pair-query rows | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Another member shares the target's line" | `rg -n "MayShareLine\|AreSeparatedByEndOfLine\(SyntaxTokenNavigationUtilities.GetPreviousToken" src`: only `ReihitsuFormatter.MayShareLineWithPrecedingMember` / `MayShareLineWithFollowingMember`, called by `CreatePhaseInput` and `FormatSplitFieldInContext` | one owner |
| Which members reach the phases for a split target | `ReihitsuFormatter.CreatePhaseInput`, called by `FormatContext` and `FindUnsupportedSyntax(SyntaxNode, SyntaxNode)` | one owner |
| Unsupported-shape predicate | `PrecheckPhase.FindUnsupportedSyntax`, called by the phase and by both query overloads | one owner |
| Mapping a refusal location to the caller's tree | `ReihitsuFormatter.MapToCallerTree` (+ `MapPastLeftOutSpans`); no other `Location.Create` mapper in `src/Reihitsu.Formatter` | one owner |
| Is this the split path of the context entry point | `IsSplitFieldInContext`, and the entry point's inline `targetNode is FieldDeclarationSyntax && SplitsFieldDeclaration` | two statements of one condition, parity by construction (both end in `FieldDeclarationSplitTransform.Splits`); a hint, not a finding |
| What a context fix asks the query about (SHARED-FIX-010) | `rg -n "FindUnsupportedSyntax\(" src/Reihitsu.Analyzer.CodeFixes`: RH7101 pair form; RH5111, RH3208 (base `GetFormattingInput`), `FluentChainCodeFixHelper` single form with the context | finding #1 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH7101DoNotCombineFieldsTypeShapeTests` offered cells (spec examples, member kinds, type kinds, extension block, directives, comments next to `{`/`}`, chain, Fix All) | Fix offered; output equals the shape-free output | No fix, or any byte different, under LF or CRLF | `VerifyCodeFixWithEndOfLine` / `Verify` (full text, iterations, Fix All), `VerifyFixAllInOneIterationWithEndOfLine` | adequate. The type-kind and extension rows are LF only, a minor FC-017 gap; the matching LF/CRLF spec examples cover the mechanism |
| Same file, withheld cells (same-line in front and behind, type's own tokens, one-line type, mode `None`) | Diagnostic reported, no fix | A fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| `SingleLineDocumentationStyleCommentBehindTheDeclarationEndsItsLine`, `DocumentationCommentOfAMemberWithARefusedCommentBehindTheDeclarationStaysWithItsMember` | Exactly one action; its exact text under both line endings and both documentation modes | Zero or two actions, or different text | `GetCodeFixActionsAsync` + `Assert.HasCount(1)` + `AreEqual` | adequate |
| Rewritten tests in `RH7101DoNotCombineFieldsCommentAndDirectiveTests` (partial withholding) | The withheld declaration keeps its diagnostic; the others are split | Withheld one fixed, or its diagnostic gone, or others unsplit | `Verify` with `MarkupMode.Allow` on fixed and batch-fixed states, plus a raw single fix | adequate |
| `ReihitsuFormatterFieldSplitTests` FMT-PIPE-039 tests | Not refused + exact split; refused + unchanged document + exact span in the caller's tree | A non-null `Unsupported`; a shifted span; a location in the copy's tree | `AssertNotRefused` + `AssertSplitsTarget`; `AssertRefused` (text equality of `SourceTree`, exact `TextSpan`) | adequate |
| `FieldsWrittenBackDoNotDependOnWhatAMemberLeftOutHolds` | Output with the shape equals output without it, apart from the shape | Any other difference | direct string comparison, plus a guard that the split happened | adequate |
| `FindUnsupportedSyntaxForATargetInItsContextGivesTheAnswerOfTheContextEntryPoint` | Query = entry point (reason and span) on 8 cells, both sides of every boundary; span in the caller's tree | Any disagreement | Paired call against `FormatNodeInDocumentWithContextAsync` | adequate (FC-043) |

## Failure classes dismissed
- FC-001, FC-002 — the guards inspect exactly the gap FMT-PIPE-029 and FMT-PIPE-039 name; see the guard-scope table.
- FC-003 — both sides are tested: same-line versus own line, in front and behind; split versus unsplit target; the shape in the target, in a neighbour, and in the type's tokens.
- FC-004, FC-020, FC-021 — only the fields are written back. Left-out members, including any directive partners they hold, stay untouched in the document. Constructed: `#endif` in the target's leading trivia with its `#if` in front of a left-out member, and `#endregion` in the target's leading trivia with its `#region` inside a left-out method. Both are offered, and only the fields change. No formatter phase pairs directives across members (`rg GetRelatedDirectives` finds nothing).
- FC-005, FC-019 — directive cells are tested next to the comment cells.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036, FC-045 — the change rewrites no tokens and resolves no symbol. Expression-bodied members appear only as holders of a shape.
- FC-007, FC-008 — Fix All is sequential on the updated document. An earlier fix only inserts line breaks, so a later declaration's same-line neighbours can only shrink, and an eligible declaration stays eligible. Tested in one iteration.
- FC-009, FC-043 — the query and the entry point build the same input through one method, and a paired test checks this. The syntax-error difference has no caller (lead decision 5).
- FC-010, FC-011, FC-012 — no phase changed.
- FC-013, FC-014 — the analyzer is unchanged.
- FC-015 — see policy ownership; finding #1 is the one divergence.
- FC-016 — the sibling context fixes are covered by finding #1. They pass no split target, so their behavior is unchanged.
- FC-017 — LF and CRLF are covered for every spec example and most offered cells.
- FC-018 — no rename.
- FC-027 — member kinds, type kinds, nesting, extension block, record with a parameter list, `};`, constraint clause: tested or constructed.
- FC-028 — `FormatNode` and `FormatNodeInDocumentAsync` are unchanged.
- FC-030 — this run removes an FC-030 instance.
- FC-031 — finding #2. The other changed summaries (`FormatContext`, `MapToCallerTree`, `FormatSplitFieldInContext`, the code-fix registration) describe the new code.
- FC-032, FC-035 — the expected values come from the spec, and from `main`'s shape-free output via `apply-fix.sh`, not from the patched code.
- FC-033, FC-034 — the tests use the issue's own shape and the code-fix path.
- FC-037 — not a text-only claim.
- FC-038, FC-039, FC-042 — no shape is declared (maintainer Q2: B).
- FC-040 — the shared-line decision counts the line break ending a `///` in parse mode and an EOL in mode `None` alike. Both modes are tested in front of and behind the declaration.
- FC-041 — the precheck runs on a detached copy and reads nothing outside it. The new adjacency to `{`/`}` is tested with comments.
- FC-044 — the change models no compiler result. Line sharing is read from trivia, and the phases' layout of a kept neighbour is still read from their result.
- FC-046 — registration is now O(members) plus a precheck of the reduced type. Before, it was a precheck of the whole type. Fix All costs O(members) per declaration. Neither grows.

## Architecture findings
_None._ Finding #1 is a spec and doc statement that disagrees with three callers, and their answers agree today. It shows two ways of asking one question, but no defect.

## Hints
- `FormatNodeInDocumentWithContextAsync` dispatches to the split path with its own inline condition, while `CreatePhaseInput` and the query use `IsSplitFieldInContext`. Parity holds by construction. Calling `IsSplitFieldInContext` there too would leave one statement.
- `MapPastLeftOutSpans` produces a location that no caller reads today: the RH7101 fix tests the pair query for null, and it reads only `Output` from the entry point. It is kept on purpose (skeptic option 1, FMT-UNSUP-007's caller-tree clause), so it is not a finding.
- FMT-PIPE-031's Why (`sdd/specs/formatter/pipeline.md`, about line 3226) still says SHARED-FIX-010 decides "through the type it formats". That stays true of the reduced type, but it could name FMT-PIPE-039.
- No dedicated test covers `#endif` in the target's leading trivia with its `#if` in front of a left-out member; the `#region` row covers the same direction. I constructed the case (`/tmp/aud1835/a/04-endif-front.cs`), and it is fixed correctly under LF and CRLF.

## Follow-up candidates
_None._

Memory: I used none and wrote none.
