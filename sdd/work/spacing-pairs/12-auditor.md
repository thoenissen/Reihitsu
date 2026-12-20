Role: auditor
Commit: c2a030ba46895e924d07d6a3bd29f9d9becf7350
Verdict: #1440: findings; #2179: findings; #2153: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `c2a030ba46895e924d07d6a3bd29f9d9becf7350`. The working tree is clean at that commit.
- Base `origin/main` `681eb32c2a25c6f0650c016882e94a6d05779b12`. `git fetch` gives the same SHA, and it is an ancestor of HEAD, so it is merged.
- Full audit of `git diff 681eb32…HEAD`. The diff matches the handovers:
  - 8 new rule types, plus `NoSpaceSpacingRule`, `WhenSpacingRule` (summary only), and `SpacingPolicy`;
  - the spec, the ledger, `sdd/specs/README.md`, and the change doc;
  - the new and changed formatter tests and one RH3202 test.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.
- I ran no build or test script, because no finding depended on one. Every fixture below ran through `scripts/format.sh` (the CLI, built from HEAD) in `/tmp/aud/`, outside the repository.

## thoenissen/Reihitsu#1440

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/ArgumentListSpacingRule.cs:22-31` | FC-015 | – | PR-introduced | The rule makes its own copy of the attached-part decision. Its list of argument-list parents (invocation, `BaseObjectCreationExpressionSyntax`, constructor initializer, primary-constructor base type) and its element-access `[` duplicate `AttachedPartGapUtilities.StartsAttachedPart` in `src/Reihitsu.Core/AttachedPartGapUtilities.cs:42-58`. That shared owner already decides the same gap for the line-break join (FMT-BREAK-039/040, `AttachedPartLineStartRewriter`, `ListElementInteriorJoinRewriter`), for the precheck (FMT-UNSUP-014, `PrecheckPhase.cs:648`), and for the attached-part code fixes. FMT-SPACE-034's own *Why* and its "Written on one line or joined" condition rest on the two staying equal: the output must not depend on where the author broke the line. Today the two agree. The shared owner's extra parents are `WithElementSyntax`, which FMT-SPACE-028 decides first with 0, and implicit object creation, which FMT-SPACE-012 decides first with 0. The diff neither justifies the copy nor states that parity, and the implementer's owner search (06, *Policy owners*) did not look for argument-list parents. | Decide the `(` and `[` cases through the shared owner (`right` is `(` or `[` and `AttachedPartGapUtilities.StartsAttachedPart(right)`), so the joined gap and the one-line gap have one predicate. The same reason led the run to reuse `JoinedGapUtilities.IsModifier` for FMT-SPACE-038. |
| 3 | low | `sdd/specs/formatter/horizontal-spacing.md` lines 1372, 1906, 2045, 2063 | FC-031 (spec text) | – | PR-introduced | Four unchanged statements still say gaps that FMT-SPACE-034 and FMT-SPACE-035 now decide "keep their gap". Line 1372 (FMT-SPACE-024) says "`: this(a)`, `: base(a)` … keep their gap", but FMT-SPACE-034 now turns `: this (a)` into `: this(a)`. Line 1906 (FMT-SPACE-031) says "A keyword followed by its own parenthesis … keeps its gap", but FMT-SPACE-035 turns `typeof (@T)` into `typeof(@T)`. The caption at line 2045 says "keeps its gap" too. Line 2063 (FMT-SPACE-032) says "`checked(a + 1)` keeps its gap". Each example is written tight, so no test fails. Read as conditions, though, these sentences contradict FMT-SPACE-034 and 035 for spaced input. The spec author's sweep (04) looked for spaced examples only. This is confined to spec text and cannot reach compiled behavior. | Reword each sentence to say which rule decides the gap, as line 1448 already does ("stay tight: FMT-SPACE-035 and FMT-SPACE-034 decide their gaps, not this rule"). The test summaries that use the same words (`VerbatimIdentifierKeywordSpacingTests` class summary and `SpecExampleKeywordFollowedByItsOwnParenthesisKeepsItsGap`, `CheckedOperatorSpacingTests.CheckedOutsideAnOperatorHeadKeepsItsGap`) pin tight input and stay true, so rewording them is optional. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-034: `(` or `[` attached to the token in front | `right`: `(` whose parent is an `ArgumentListSyntax` of an invocation, a `BaseObjectCreationExpressionSyntax`, a constructor initializer, or a primary-constructor base type; `[` of a `BracketedArgumentListSyntax` of an element access | `AttachedPartGapUtilities.StartsAttachedPart` (join, precheck FMT-UNSUP-014, code fixes) | Same set. The extra `WithElementSyntax` (FMT-SPACE-028) and the implicit `new()` (FMT-SPACE-012) are decided earlier, with the same 0 | agree, but there are two owners (finding #2) |
| FMT-SPACE-035: keyword and its own `(` | `right` `(`, `left.Parent == right.Parent`, parent among 7 expression kinds | `CheckedOperatorSpacingRule` (operator head, earlier), `VerbatimIdentifierKeywordSpacingRule` | Operator-head `checked (int, int)`: the `(` belongs to `TupleType`, so the parents differ and FMT-SPACE-032 decides first. Checked by CLI: `explicit operator checked (int, int)(C c)` keeps its space | agree |
| FMT-SPACE-036: `::` | `left` or `right` is a `::` whose parent is `AliasQualifiedNameSyntax` | `JoinedGapUtilities.GetNameSeparatorGap` (FMT-BREAK-052) | Same node kind | agree |
| FMT-SPACE-006 extension: explicit-interface dot | dot whose parent is `ExplicitInterfaceSpecifierSyntax` | `JoinedGapUtilities.GetNameSeparatorGap` | Same node kind | agree |
| FMT-SPACE-005 extension: function-pointer `<` `>` | `<` and `>` whose parent is `FunctionPointerParameterListSyntax` | `ListElementInteriorJoinRewriter.cs:243` | Same node kind | agree |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `(` and `[` belong tight to the token in front | `rg PrimaryConstructorBaseTypeSyntax src`, `rg StartsAttachedPart src`: `Reihitsu.Core/AttachedPartGapUtilities.StartsAttachedPart` (used by `AttachedPartLineStartRewriter`, `ListElementInteriorJoinRewriter`, `PrecheckPhase`, `AttachedPartLineBreakCodeFixProviderBase`) and the new `ArgumentListSpacingRule.DesiredSpacesAfter` | two owners (finding #2) |
| Name separator (`.` of a name or an explicit interface specifier, `::`) | `JoinedGapUtilities.GetNameSeparatorGap`; `NoSpaceSpacingRule.IsMemberAccessDotToken`; `AliasQualifierSpacingRule.IsAliasQualifier` | These decide different gaps (join versus one-line spacing) by the same node kinds. Each is a one-line kind test, not a copied list. Accepted |
| Keyword owns its parenthesis | `KeywordParenthesisSpacingRule` only (`rg "TypeOfExpressionSyntax\|SizeOfExpressionSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing`) | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ArgumentListSpacingTests.*` (8 methods) | Exact output; stable on a second pass; each phase alone a no-op; LF and CRLF | Any space left in front of `(`/`[`, or a boundary construct tightened | `AssertRuleResult` (exact, two passes, `PhaseStabilityCheck`) | adequate |
| `KeywordParenthesisSpacingTests.*` | As above, plus a directive keeps its line break | A spaced `(`, or a `checked {` changed; for the directive, the line break joined | `AssertRuleResult`, `AssertLineBreakIsKept` (+ second-pass stability) | adequate |
| `AliasQualifierSpacingTests.*`, `FunctionPointerParameterListSpacingTests.*`, `ExplicitInterfaceDotSpacingTests.*` | Exact output per place | A gap left beside `::`, `<`, `>`, or the dot; `> >` not joined | `AssertRuleResult` | adequate |
| `TokenPairSpacingAlignmentTests.ChangeExample…`, `ChainLinkAndRawString…` | An aligned line follows the moved token | Wrong column after one pass, or drift on the second | `AssertRuleResult` | adequate |
| `TokenPairSpacingAlignmentTests.FormatNodeOnADetachedMethodWritesTheSpacing` | `FormatNode` writes the same spacing as the document path, LF and CRLF | Any pair left spaced on a detached node | Exact `Assert.AreEqual`, one pass. Stability of the same pairs is covered by the document tests | adequate |
| `RH3202…VerifyFixWritesTheSpacingOfTokenPairsInTheConvertedMethod` | The fix output carries the new spacing; the fix converges | A spaced pair in the fix result, or a re-reported diagnostic | `Verify` (iterative fix with re-analysis), LF and CRLF rows | adequate |
| Changed: `PrefixKeywordSpacingTests` (4), `HorizontalSpacingRequirementTests` (3), `AccessorListSpacingTests`, `QueryKeywordSpacingTests`, `UsingDirectiveNameValueTests` | Updated to the decided outputs | An old output kept | `AssertRuleResult` | adequate |

## thoenissen/Reihitsu#2179

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/RangeOperatorSpacingRule.cs:47-55` | FC-006, FC-016 | – | PR-introduced | **Counterexample.** FMT-SPACE-040 removes the whitespace between a range's `..` and a neighbour whose text starts or ends with a dot. The lexer then reads `...`, so the CLI writes a file that no longer parses, which FMT-PIPE-021 forbids. Each input below is syntactically valid, passes the precheck, and is left unchanged on `main`; at HEAD the CLI rewrites it:<br>• `var p = a[.. ..];` → `a[....];`, the inner range behind the outer range's `..`<br>• `var q = a[1 .. ..2];` → `a[1....2];`<br>• `var r = a[.. .. 2];` → `a[....2];`<br>• `var r = a[1 .. .5];` → `a[1...5];`, a real literal that starts with `.`<br>Each output lexes to CS8635, `...`. The inputs fail only semantically (CS0029, checked with `scripts/compile-fixture.sh`). The formatter refuses syntax errors only (`sdd/formatter-architecture.md`, *Code fixes, the CLI, and the formatter*), so the CLI reaches these files (`sdd/policy.md`, *Supported inputs*: the CLI is the caller, the whole document is the path). 07-spec-author.md dropped `arr[.. ..]` because it "does not compile". That treats *Supported inputs* as a compile requirement, which the section does not state.<br>**The class.** Axes: which side of the range's `..` (left or right) and which neighbour touches it with a dot.<br>• Fails: an inner range's `..` on the right; an outer range's `..` on the left (same pair); a real literal `.5`, `.5f`, `.5m` on the right.<br>• Holds: a spread's `..` on the left, by decision 7's guard. A slice pattern's `..` cannot neighbour a range (FMT-SPACE-040). No left operand can end with `.`, since C# has no `5.` literal.<br>Decision 7 refused one cell, the spread, instead of the cause (`squad/findings.md`, *Refuse by the cause, not by the cells*). Every remaining failing member is a rare, non-compiling input. | Refuse the class by its cause. Leave the gap undecided (return `null`, collapse by FMT-SPACE-002) when the token on the other side of the range's `..` touches it with a dot: the left token's text ends with `.`, or the right token's text starts with `.`. This cheap check replaces `IsSpreadOperator`, keeps every decided output (`[.. ..5]` stays, `[..  .. n]` → `[.. ..n]`, `[.. 1 .. n]` → `[.. 1..n]`), and leaves the members above as written. Add a test for the inner-range cell and for the `.5` cell. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-040: no space beside a range's `..` | `left` is a range `..` (any `right`), or `right` is a range `..` and `left` is not a spread's `..` | The C# lexer: `..` adjacent to `.` or `..` lexes as `...` | The guard checks one neighbour kind, the spread's `..`. The lexer's condition is any adjacent dot: an inner or outer range `..`, a `.5` literal | **disagree** (finding #1) |
| FMT-SPACE-037: one space behind an initializer's or a property pattern's `{` | `left` `{` whose parent is `InitializerExpressionSyntax` or `PropertyPatternClauseSyntax` | `SingleSpaceSpacingRule` (FMT-SPACE-009, the `}` side and the empty pair, earlier); `ArrayInitializerBraceLineBreakRewriter` | Both sides get one space on one line. An anonymous object's `{` is not covered, but it is always broken onto lines: the CLI broke `new {x}` even inside a `join … on` clause | agree |
| FMT-SPACE-038: modifier in front of a tuple type | `right` `(` whose parent is `TupleTypeSyntax`, and `left` passes `JoinedGapUtilities.IsModifier` | `JoinedGapUtilities.IsModifier` (FMT-BREAK-041 join), `PrefixKeywordSpacingRule` (lambda and parameter, earlier) | One predicate, reused. CLI: `public static (int, int) operator +`, `public (int, int)? this[string s]`, `extern static (int, int) Ext()`; `public ref(int, int)` and `delegate(int, int)` keep their gap | agree |
| FMT-SPACE-039: one space in front of a switch expression's `switch` | `right` `switch` whose parent is `SwitchExpressionSyntax` | `KeywordSpacingRule` (the gap behind `switch`), `RangeOperatorSpacingRule` (later) | `r.End.. switch` keeps the space; tested | agree |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Declaration modifier | `rg "static bool IsModifier" src`: `JoinedGapUtilities.IsModifier` only, reused by `ModifierTupleTypeSpacingRule` | one owner |
| Spread and range `..` | `rg "SpreadElementSyntax\|RangeExpressionSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing`: `RangeOperatorSpacingRule` only | one owner |
| Initializer or property-pattern brace | `InitializerBraceSpacingRule` (`{` side); `SingleSpaceSpacingRule` (`}` side) | split by side, as FMT-SPACE-037 states |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `InitializerBraceSpacingTests.*` (6) | Exact output per parent and per neighbour; a multi-line brace and `#pragma` keep their line break | One-sided braces, or a joined line | `AssertRuleResult` | adequate |
| `ModifierTupleTypeSpacingTests.*` (5) | Every modifier and declaration kind; the boundaries `ref`, `ref readonly`, `List<(…)>`, `delegate`; the joined side | A tight modifier, or a spaced boundary | `AssertRuleResult` | adequate |
| `SwitchExpressionKeywordSpacingTests.*` (7) | Every token that ends the governing expression; parents; comment; directive | A glued `switch`, or a lost line break | `AssertRuleResult`, `AssertLineBreakIsKept` | adequate |
| `RangeOperatorSpacingTests.*` (8) | Operands, parents, spread and slice boundaries, the spread-range cells, comment, line break | A spaced range, a tightened spread, `....` | `AssertRuleResult` | adequate for the cells written. The inner-range and `.5` cells of finding #1 are missing |

## thoenissen/Reihitsu#2153

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-041: one space behind `when` | `left` `when` whose parent is `WhenClauseSyntax` or `CatchFilterClauseSyntax` | `WhenSpacingRule` (FMT-SPACE-020): `right` `when` with the same two parents | Same parents. An identifier named `when` that is invoked is an `IdentifierToken`, not `WhenKeyword`; tested | agree |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Owner nodes of `when` | `rg CatchFilterClauseSyntax src/Reihitsu.Formatter/Pipeline/HorizontalSpacing`: `WhenSpacingRule` (front), `WhenConditionSpacingRule` (behind) | split by side, same parents |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `WhenSpacingTests.SpecExample…`, `TokenBehindWhenGetsOneSpace`, `InvokedIdentifierNamedWhenStaysTight`, `CommentBehindWhenKeepsItsPlace`, `SpaceBehindWhenIsOneSpace` | Exact output for all three owners and their boundaries | `when(`, `when!`, or `when (1)` spaced | `AssertRuleResult` | adequate |
| `WhenSpacingTests.LineBreakBehindWhenIsKept` | The line break, and a directive, behind `when` are kept | A join | `AssertLineBreakIsKept` + stability | adequate |
| `VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindWhenGetsOneSpace` | `when @"y"` | No space | `AssertRuleResult` | adequate for FMT-SPACE-041 (see *Hints*) |

## Whole run

### Checks
- **Check 1, against the specs and the issues.** I formatted `sdd/work/spacing-pairs/intake-input.cs.txt` with the CLI at HEAD, and every goal of the three issues holds:
  - `arr[0]`, `typeof(C)`, `new List<int>()`, and `global::System`;
  - `{ 1, 2 }`, both one-sided forms;
  - `public (int, int) G;`, `static (int A, int B) M()`, and the local `static (int, int) K()`;
  - `o is string { Length: 1 }` and `N(a) switch`;
  - `s[..1]`, `text[from..to]`, and `[.. items]`;
  - `when !b`, `when -a > 0`, and both `when (b)`.

  Also: `void I.M()`, `int I.this[int i]`, `$"{r.End..} {1..2}"`, `int when @i > 0`, and `return ..5;`, which keeps its space by FMT-SPACE-012. The remaining items of #1440's body (`?:`, name colons, `where T : class`, `x is > 5`, `let w = v`) were already on `main`, as 01 states. The RH6021 goal was dropped by decision 3 (an `agent-filed` issue; no output changes).
- **FC-013.** `scripts/apply-fix.sh --diagnostics-only` for RH6001, RH6006, RH6007, RH6009, RH6011, RH6016, RH6018, RH6021, and RH6024 over the formatted intake output gives 0 diagnostics under LF and CRLF.
- **Check 8.** No `TODO` and no tracker number in the added source or test lines. Every changed summary describes the new code: `NoSpaceSpacingRule`, `WhenSpacingRule`, `SpacingPolicy`, and the 8 new rules. The stale spec statements are finding #3.
- **Check 9.** Production edits are confined to `Pipeline/HorizontalSpacing`, and the tests to spacing and the one using-directive test.
- **Check 10.** Every added or changed expected value is decided:
  - by a statement or example of FMT-SPACE-034 to 041, 005, or 006;
  - by the batch answers 1A, 2A, 3A, or by decisions 2, 5, 6, and 7 (each recorded in `00-lead.md`; decisions 2 and 7 also in the change doc);
  - or it is `main`'s unchanged layout around a changed gap. Example: the line layout in `LineBreakBetweenASpreadAndARangeIsKept`, which the run does not change.

  The fixes suggested for findings #1 and #2 change no decided output. Finding #1 leaves the failing members as written, which is the refusal of a rare input class (`sdd/policy.md`, *Code-fix coverage*), not an output question.
- **Check 11.** `IsSpreadOperator` is a cheap node-kind guard for a rare class and keeps a parseable output. Finding #1 asks to replace it with the cause-based check of the same size. No guard serves a declared unsupported shape (FC-042).

### Failure classes dismissed
- FC-001, FC-002, FC-003: every new guard is a node-kind test whose span matches its counterpart (guard-scope tables). Both sides of each boundary are tested: `ref` and `List<(…)>` against the modifier; spread and slice against the range; an invoked `when` identifier against the `when` keyword; `checked {`, the `default` literal, and the operator head against the keyword's parenthesis.
- FC-004, FC-005, FC-019, FC-020, FC-021: the rules set whitespace between two tokens on one line and never join, move, or drop trivia. A comment in a gap goes through the existing `TrailingWhitespaceWriter` path (tested per rule). A directive or `//` comment puts a line break in the gap, which FMT-SPACE-001 leaves alone (tested for `switch`, `when`, `..`, `{`, and `typeof`). The precheck refuses comments in the attached-part, modifier, name-separator, and type gaps (FMT-UNSUP-014, 017, 024), as before.
- FC-006: reaches the change only in the range rule (finding #1). `(`, `[`, `::`, `<`, `>`, the dot, and the inserted spaces fuse with no neighbour. `> >` → `>>` in a function-pointer type parses as two closers (tested, with the parse-back check of `AssertRuleResult`).
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix changed. RH3202's new test pins the formatter output the fix writes, and `Verify` checks convergence.
- FC-010, FC-011, FC-012, FC-017: no loop; the formatter has no width limit (`rg -i "maxline|linelength|LineWidth"` finds none), so a spacing change cannot flip a line-break decision on the next pass. `AssertRuleResult` checks a second pass and per-phase stability under LF and CRLF.
- FC-014: the formatter owns every new pair.
- FC-015, FC-016: finding #2 for FC-015 (`ArgumentListSpacingRule`); finding #1 for FC-016 (range).
- FC-022: literal contents are untouched. The raw-string alignment cell is tested.
- FC-023, FC-036, FC-045: no identifier handling, rename, or type reading. `@x` behind `when` and behind a modifier is decided first by FMT-SPACE-031.
- FC-024, FC-025: explicit interface implementations of every member kind are tested; expression bodies only through RH3202.
- FC-026, *Picking the last element*: nothing picked by position.
- FC-027: parents are tested per rule: argument, attribute argument, interpolation hole, lambda, expression body, `yield return`, initializer, switch arm.
- FC-028: `FormatNode` is tested on a detached method; `FormatNodeInDocumentAsync` through RH3202.
- FC-029: no key/value layout.
- FC-031: finding #3.
- FC-032: no result was reused across the compiled change. The validator's default run covers the analyzer code-fix tests.
- FC-033, FC-034, FC-035: the tests use the issues' own shapes (`is{…}`, `static(int A,int B)M()`, `N(x)switch`, `new byte[]{1,2}`, `s[ .. 1]`, `when!b`). Expected values come from the spec, not from patched code; the one layout taken from a CLI build is the unchanged line layout.
- FC-037: not a text-only change.
- FC-038 to FC-042: no shape is declared unsupported.
- FC-044: the rules read syntax only.
- FC-046: each rule is O(1) per token pair. `IsModifier` scans one modifier list, and only when the right token is a tuple type's `(`.

### Architecture findings
_None._ Finding #2 is a second owner of a shared decision, but no defect follows from it today, so it is not an architecture finding (`squad/findings.md`, *Architecture findings*). Finding #1 is a guard that misses its cause, not a structural cause.

### Hints
- `SwitchExpressionKeywordSpacingRule`'s summary and FMT-SPACE-039's second bullet say "the keyword of a `switch` statement is `KeywordSpacingRule`'s / FMT-SPACE-012's". FMT-SPACE-012 decides the gap behind a keyword, not the gap in front of it. The gap in front of a statement's `switch`, such as `else switch (x)` on one line, is decided by no rule. The wording is imprecise, and no output differs.
- `VerbatimStringLiteralBehindWhenGetsOneSpace` was FMT-SPACE-031's only boundary test for a verbatim string literal behind a keyword. Now FMT-SPACE-041 and a mistaken FMT-SPACE-031 would both write one space, so the test no longer distinguishes FMT-SPACE-031's literal condition. I found no other keyword that can stand directly in front of an expression and that no rule spaces. If none exists, the condition decides no output, and nothing is lost.

### Follow-up candidates
_None new._ F1 to F5 of `00-lead.md` stand.
