Role: auditor
Commit: d5d0dfd
Verdict: #1552: pass; #2059: findings (whole run: findings)

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I set nothing aside.

State verified: the checkout is d5d0dfd0b286f7306025a25115063a37f2d6c481. `git ls-remote origin refs/heads/main` gives 42be21379268ba5f995a65504f63407942e1c3a2, as the prompt says, and it is an ancestor of HEAD. The diff against it is what 01–08 describe: 5 production files, 11 test files, 4 specs, 1 rule page, the change doc, and `sdd/work/`. `scripts/lane-check.sh behavior-change` says `confirmed`.

Method: I traced the code statically. Then I ran `scripts/format.sh` twice on fixtures under `/tmp/aud/` (now deleted), using the HEAD tree and a temporary worktree of 42be213 for the *before*, under LF and CRLF. I ran `scripts/apply-fix.sh RH5530` and `RH5531` on one fixture. I ran no `build.sh` and no `test.sh`, so the timing log has no line from me.

## thoenissen/Reihitsu#1552

### Scope
Full audit. Head d5d0dfd, base 42be213.

### Findings
_None_ for this issue. Finding #2 under *Whole run* concerns the shared Core helper's formatter caller.

The checks against the specs all hold:

**FMT-BREAK-024, *The initializer does not count*.** `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists` now ends at `AccessorList.Span.End`. The layout (`AccessorListLayout.ApplyToAttributedAccessorList`) and the placement (`StandsInOneLineProperty`) read it, and so do the analyzers through `AttributeTargetUtilities`.

I checked these value kinds and gaps against main, two passes each, and all were stable:
- object creation, with a member access behind it (`new X { A = 1 }.A`);
- array creation `new int[] { 1,⏎2 }`;
- chain;
- ternary;
- switch expression;
- a property-level attribute on its own line;
- `required` and `init` in a record;
- a `static` interface property;
- a `/* c⏎d */` comment between `}` and `=`;
- a `// r` comment between the name and `{`, which stays laid out (kept side).

Outside the list, every output equals main's output for the same property without the attribute.

**FMT-BREAK-032.** The merge happens on the kept line (test `T`, and my `P14` with `[A] [return: B]`, which keeps two lists of different targets).

**SHARED-ATTR-006/-014, RH5530-001, RH5531-001/-002.** These hold through the one helper. Analyzer tests cover them.

### Guard scope
See *Whole run*.

### Policy ownership
See *Whole run*.

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributedAccessorListInitializerTests` (21 tests) | List on the property's line; initializer as without the attribute; boundary sides laid out | List laid out, or initializer at another column, under LF or CRLF, or a second pass or a lone phase changes it | `AssertRuleResult`: exact output, LF+CRLF, second pass, `PhaseStabilityCheck` | adequate |
| `AutoAccessorListLayoutTests.AttributedAutoPropertyWithMultiLineInitializerKeepsTheAccessorListOnItsLine` | Rewritten old pin | Old laid-out output | `AssertRuleResult` | adequate |
| `AttributeListStructuralFinalOutputTests.AccessorExampleOfTheRequirement` (`T`) | `[A] [B]` merges on the kept line | Split or laid out | `AssertRuleResult` | adequate |
| RH5527/RH5528/RH5530/RH5531 analyzer tests (initializer cells, CRLF variants, FC-003 sides) | Exact diagnostic set as written | Any extra or missing diagnostic | `Verify` with markup | adequate |
| `RH5531…VerifyCodeFixMergesListsOfAccessorsOfPropertiesWithInitializersOverSeveralLines` | Merge is offered, converges, and Fix All works on two diagnostics | Not offered, or a second iteration needed | `Verify(source, fixed)` (batch base) | adequate |
| `RH5530/RH5531…FormatterTests` additions | Formatter output is analyzer-clean (FC-013) | A diagnostic on the output, or a changed output | `VerifyFormatter`, LF+CRLF | adequate |
| `RH5111…VerifyFixKeepsAnAttributedAccessorListOnThePropertyLineBehindAMultiLineObjectCreation` | Fix result as the formatter gives it | Laid-out list | `VerifyCodeFixWithEndOfLine`, LF and CRLF rows | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None_ new. The blank line in front of a comment line before `=` is already in `00-lead.md` as `register`.

## thoenissen/Reihitsu#2059

### Scope
Full audit. Head d5d0dfd, base 42be213.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `sdd/specs/formatter/line-breaks-attributes-accessors.md` FMT-BREAK-024, bullet *A line break the phase keeps counts*; `sdd/changes/2026-12/attributed-accessor-list.md` *What* (*What stays*) and *Decisions* (2A paragraph); `AccessorListLayout.ApplyToAttributedAccessorList`; tests | FC-002, FC-003, FC-016 | – | same requirement | The spec and the change doc both claim that a line break *inside the list* is one "the phase does not join for an attributed list", so it keeps the list laid out "as [it counts] today". That claim is false: the phase joins line breaks inside an accessor attribute's argument. The code judges the list on the lines after every join, so the list stays on the line. For the joins `ChainLineBreakRewriter` makes (FMT-BREAK-019/-061), this changes visible output against main. Nothing in the change doc records that change, no test pins it, and the recorded decision text says the opposite. Counterexample, `class C { int P1 { [A(int.⏎MaxValue)] get; set; } }`. On main: `int P1`, `{`, `[A(int.MaxValue)]`, `get;`, `set;`, `}` on separate lines. On HEAD: `int P1 { [A(int.MaxValue)] get; set; }`. The members are listed below. | The lead decides the class. 2A's reason ("a line break the phase joins no longer shows") gives one output, on the line, for a rare shape with no corpus hit. If the lead records it as an answered pattern of 2A: reword the FMT-BREAK-024 bullet and the change doc's *What stays* and 2A paragraph so that only a line break the phase keeps inside the list counts; add the chain-joined member to *Visible output changes*; and add tests for the changed members (property and indexer, at least one chain-joined cell) next to one before-layout cell. The alternative, making a joined line break inside the list count, would need a mixed "as written inside, as joined in front" rule and is not suggested. |

Members of finding #1. The class is a line break inside the attributed accessor list that a rewriter of the line-break phase joins. I traced or formatted every member below, on main and on HEAD, two passes each, and all were stable.

- **Changed from laid out to on the line.** The join comes from `ChainLineBreakRewriter`, which runs after the old layout point:
  - `int P1 { [A(int.⏎MaxValue)] get; set; }`
  - `int P2 { [A(int⏎.MaxValue)] get; set; } = 1;`
  - `int Q9 { [A(nameof(C.⏎Q9))] get; set; }`
  - indexer `int this[int a] { [A(int.⏎MaxValue)] get; }`
  - `return:` target `int Q14 { [return: A(int.⏎MaxValue)] get; set; }`
  - on the second accessor, with an initializer: `int Q16 { [A] get; [A(int.⏎MaxValue)] set; } = new[] { 1 }.Length;`
  - with `init` and a multi-line initializer, CRLF: `public int R4 { [A(int.⏎MaxValue)] get; init; } = 1⏎+ 2;`
- **On the line on main and on HEAD, so the output is unchanged but the spec text is false for them.** The join comes from rewriters that run before the old layout point:
  - `ContinuationJoinRewriter`: `{ [A] get; private⏎set; }` and `[A(typeof(System.⏎String))]`;
  - `AttachedPartLineStartRewriter` / list-element joins: `[A⏎(1)]`, `[A(⏎1)]`, `[A(nameof⏎(P3))]`.
- **Hold, laid out on main and HEAD, as the text says.** These line breaks are kept:
  - `{ [A]⏎get; set; }`;
  - a line break between accessors (pinned by `LineBreakInsideTheAttributedAccessorListLaysTheListOut`);
  - `[A(1⏎+ 2)]`, `[A(true ?⏎1 : 2)]`, `[A("a" +⏎"b")]`.
- **Consequence for the code fix, for the lead's decision.** On P1 as written, RH5530 still reports, because it judges as written (SHARED-ATTR-006). Its fix converges (`apply-fix.sh RH5530`: fixed, 2 iterations, LF and CRLF) by moving `get` down. Formatting that result lays the list out, while formatting the input directly keeps it on the line. Both results are analyzer-clean, so this is not FC-013, but the end state now depends on the order in which the fix and the formatter run. On main, both orders gave the laid-out list. This is the same "judged as written" split that SHARED-ATTR-006 already accepts for head wraps.

### Guard scope
See *Whole run*.

### Policy ownership
See *Whole run*.

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributedAccessorListJoinedDeclarationTests` (12 tests: joined-before-layout, joined-after-layout FMT-BREAK-027/-019/-061, kept by `//`, `/* */`, `#if`, `[A(1,⏎2)]`, line break between accessors, `{` on its own line) | One-pass layout; placement agrees with the layout (no list that is "neither single-line nor laid out", FC-012) | List laid out on a joined head, `[B]` moved on a second pass, or a lone phase changes the output | `AssertRuleResult` | adequate for what it covers. Missing the inside-list joined member (#1) |
| RH5530/RH5531 as-written tests (wrapped parameter attribute list, `int⏎W`) | Analyzers judge code as written | No diagnostic | `Verify` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ Decision 8 is met: the attributed-list decision is taken once, in the last rewriter of the phase, on that rewriter's input tree. That is after every join of the phase, so it reads the joined result instead of modelling it (FC-044). The accessor placement then reads the same helper on the layout's own output.

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttributeTargetFormattingRewriter.cs:78-83` (`StandsInOneLineProperty` summary) | FC-031 | – | PR-introduced | The summary still says the declaration "stands on one line apart from its attribute lists". The helper it calls now also excludes what follows the accessor list. 03-skeptic.md row 8 named this summary; 06 updated the Core summaries but not this one. Comment only, so it cannot reach compiled behavior. | Add "and from what follows its accessor list, such as an initializer". |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Attributed list on one line (formatter layout) | `ApplyToAttributedAccessorList` → `IsSingleLineExcludingAttributeLists`: from the first token behind the declaration's own attribute lists through `AccessorList.Span.End` (the `}` token's end, without trivia), on the last rewriter's input tree | FMT-BREAK-024 text: "from its first token behind its own attribute lists through the list's closing brace, on the lines this phase gives it" | Spans agree; trailing trivia of `}` is outside in both | holds. The bullet text about inside-list line breaks disagrees with both (#1) |
| Accessor attribute placement and shape | `StandsInOneLineProperty` → same helper, on the layout's output (same pass, same tree) | Layout decision above | Same predicate on the same tree, so they agree by construction (no list that is "neither single-line nor laid out") | holds |
| Analyzer exemption | `IsAttributeListOnSingleLinePropertyAccessor` → same helper, on code as written | SHARED-ATTR-006/-014, RH5530-001, RH5531-001: "apart from its own attribute lists and from what follows its accessor list"; as written | agree | holds |
| Partition `Apply` vs `ApplyToAttributedAccessorList` | `Apply` leaves `!ShouldNormalizeAccessorListBraces && HasAttributedAccessor`; `ApplyToAttributedAccessorList` takes exactly that set (plus `OpenBraceToken.IsMissing`, which `Apply` leaves too) | Each other; both called only on properties and indexers | Complementary, nothing handled twice or dropped. Events never reach either (event accessors have bodies) | holds |
| Pass partition in `FormatAttributeLists` | `(owner is AccessorDeclarationSyntax) != (_accessorListLayout != null)` | The `LineBreakListRewriter` prediction instance (non-accessor constructor) | Every owner is handled by exactly one pass. A list element cannot hold an accessor, so the prediction is unchanged | holds |
| Precheck FMT-UNSUP-025 | `HasAttributedAccessor` exempts attributed lists | `Apply`'s collapse branch (unattributed only) | Unchanged | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Does an accessor's declaration span lines, for attributed accessor lists | `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists` (only computation). Callers: `AttributeTargetUtilities.IsAttributeListOnSingleLinePropertyAccessor`, `.IsAttributeListOnInlineAutoPropertyAccessor` → RH5530/RH5531 analyzers and fixes, `TargetAttributePlacementAnalyzerBase:65`, `TargetAttributeListShapeAnalyzerBase:92`, `TargetAttributePlacementCodeFixProviderBase:293`, `TargetAttributeListShapeCodeFixProviderBase:244`; `AccessorListLayout.ApplyToAttributedAccessorList`; `AttributeTargetFormattingRewriter.StandsInOneLineProperty` → `ShouldKeepAccessorListsSingleLine`, `ReihitsuFormatterHelpers.CaptureRootConstruct` | one owner |
| Attributed auto-accessor list layout | `AccessorListLayout.ApplyToAttributedAccessorList`, called only from the accessor pass (`AttributeTargetFormattingRewriter.VisitPropertyDeclaration`/`VisitIndexerDeclaration`) | one owner. The old branch in `Apply` is removed |
| Node-level fallback for an accessor or accessor-list root | `ShouldKeepAccessorListsSingleLine` (`RootConstruct.OneLineProperty` plus `IsMultiLine`) | Unchanged, and no caller passes such a root (03 row 7). Not a second owner for reachable inputs |

### Failure classes dismissed
- **FC-001, FC-002:** checked under *Guard scope*. The only disagreement is the textual qualifier "inside the list" (#1).
- **FC-003:** both sides are pinned for the initializer (one-line value / multi-line value; list on one line / written over lines; `{` on its own line) and for the head (joined before the layout / joined after it / kept by `//`, `/* */`, `#if`). The inside-list joined side is missing (#1).
- **FC-004, FC-005, FC-019, FC-020, FC-021:** the change removes or moves no token across trivia. The layout uses the existing `BracePlacer`. The `}`→`=` gap is tested with `//`, `/* */` (on its own line, and on the line), `/** */`, `#pragma`, and `#if/#else` with disabled text. I added a `/* c⏎d */` gap, which was stable. The head gaps are tested with `//`, `/* */`, and `#if`.
- **FC-006, FC-022, FC-023, FC-026, FC-029, FC-045:**
  - no syntax rewrite and no type reading;
  - the raw and verbatim strings are tested;
  - the decision is line-based, so identifier shapes do not reach it;
  - no token is re-resolved by position;
  - there is no key/value layout.
- **FC-007, FC-008, FC-009:**
  - the newly offered RH5531 merge is tested through the batch base (convergence and Fix All);
  - `apply-fix.sh RH5530` on the #1 shapes: fixed in 2 iterations, LF and CRLF;
  - `apply-fix.sh RH5531` on the same shapes: `no-fix-offered`, LF and CRLF.
- **FC-010, FC-017:** `AssertRuleResult` checks the second pass and phase stability under LF and CRLF. All my fixtures were stable in a second pass under LF, and one under CRLF.
- **FC-011:** no loop is added. The `ApplyPlacement` loop is unchanged.
- **FC-012:** the layout and the accessor placement now run after `BinaryOperator`, `Chain`, `Ternary`, `SwitchCaseWhen`, and `ArrayInitializerBrace`. I compared main and HEAD on attributed accessors with bodies and expression bodies holding chains, ternaries, switch expressions, and array initializers (properties and an event): the output was identical.
- **FC-013:** covered by the new `…FormatterTests`. The #1 output is analyzer-clean too.
- **FC-014:** no new rule.
- **FC-015:** one owner (table above).
- **FC-016:** the sibling owners, property and indexer, are both handled. Events cannot have an auto-accessor list.
- **FC-018, FC-036:** no rename.
- **FC-024:** a partial property cannot carry an initializer and takes the same visit. The joined explicit-interface dot holds (03).
- **FC-025:** expression-bodied accessors take the FMT-BREAK-025 path. Compared with main: identical.
- **FC-027:** parents covered:
  - class, nested record with `required` and `init`, `static` interface member, abstract indexer;
  - a property cannot nest inside a property.
- **FC-028:** RH5111 reaches `FormatNodeInDocumentAsync` with the property (tested LF and CRLF). A detached property is measured on its own tree by the same helper.
- **FC-030:** RH5111 formats the property by its existing design. Decision 5 covers it.
- **FC-032:** 06 ran the full analyzer, formatter, core, cli, and architecture projects after the compiled change.
- **FC-033, FC-034:** the issues' own shapes are the spec examples under test, LF and CRLF.
- **FC-035:** the expected values came from the padding method on the unpatched tree (05).
- **FC-037:** no text-only claim.
- **FC-038 to FC-043:** no unsupported shape is declared or changed. The FMT-UNSUP-025 exemption for attributed lists is unchanged.
- **FC-044:** closed by the structure (decision 8). The decision reads the joined tree and recognizes no wrap.
- **FC-046:** one more `CSharpSyntaxRewriter` visit per line-break run.
  - Per node, the cost is constant (an `is` test and an early return). There is one line-span lookup per property or indexer with an attributed auto-accessor list.
  - The recursion depth equals that of the existing passes. No pairwise comparison and no `ReplaceNodes` per node.
  - Linear in the input, so no deep-end fixture is needed.

Check 11 (cost of special cases), considered and not a finding:
- The accessor pass serves only attributed accessor lists, a rare class with no corpus hit.
- Leaving the construct as written would contradict the maintainer's answers 1A and 2A, which decide this class's output. Refusing is not available without asking again (03, *Refuse option*; decision 8).
- The change adds no type and removes the old attributed branch from `Apply`.

### Architecture findings
_None._

### Hints
- `AttributeTargetFormattingRewriter` encodes its two modes as the nullness of a constructor argument (`_accessorListLayout`), and the pass guard `(owner is AccessorDeclarationSyntax) != (_accessorListLayout != null)` is hard to read.
  - A named mode, or a comment at the guard, would make the partition explicit.
  - In the non-accessor pass, `Visit` still computes `ShouldKeepAccessorListsSingleLine` (one line-span lookup) for every accessor whose result that pass discards. The cost is negligible.
  - Code quality only, with no behavior at stake.

### Follow-up candidates
_None._

### Checks run
- `scripts/format.sh` (two passes each) on HEAD and on a temporary 42be213 worktree, over three fixtures:
  - inside-list joins and initializer kinds;
  - bodies, events, indexers, and `return:`;
  - record and interface shapes under CRLF.
- `scripts/apply-fix.sh RH5530` and `RH5531` on the #1 shapes.
- `scripts/lane-check.sh behavior-change`: confirmed.
- No `build.sh` or `test.sh` runs. The worktree and the fixtures are deleted.
