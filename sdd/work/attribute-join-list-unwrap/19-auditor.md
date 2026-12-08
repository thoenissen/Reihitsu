Role: auditor
Commit: 95002260c8500c718202de0b80397377f33cec5c
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. `00-lead.md` asks the auditor to confirm one change-doc *before*. I treated that as a check to run, not as an expected result.

## Scope

This is the repair delta against 186f055 (repair round 2, decision 21, answer 3A), not a full audit.

- Head is 95002260c8500c718202de0b80397377f33cec5c on `claude/dreamy-knuth-bztiej`, and the working tree is clean.
- `origin/main` is f487f27d9a2684c3c4de9d737c994c40810cfc2e (`git ls-remote`) and is an ancestor of head.
- `git diff 186f055 95002260` matches handovers 15–18. It changes FMT-BREAK-012, FMT-BREAK-027, and FMT-BREAK-062, plus the change doc. It adds 8 tests to `ParameterAttributeJoinInsideListTests` and changes one comment in `AttributeTargetUtilities.cs`.
- `scripts/verify-text-only.sh --base 186f055 --head 95002260`: `AttributeTargetUtilities.cs` is text-only (only comments changed). The only file with compiled behavior is the test file. Production behavior is therefore byte-identical to the previous audit, and the scope did not grow.
- `scripts/lane-check.sh behavior-change --base f487f27 --head 95002260` reports "confirmed".

Evidence, all outside the repository under `/tmp/aud2`:

- I ran `scripts/format.sh` twice on head and once more on a `main` worktree at f487f27, which I created and then removed. Each run used 23 fixtures, under LF and under CRLF.
- I ran the FMT-BREAK-062 third example (spec input) on head and on `main`.
- I ran `scripts/apply-fix.sh` for RH5523 and RH5101 on head and on `main`.
- For every fixture, the CRLF output with CRs removed equals the LF output, and the second pass on head changed nothing ("Formatted 0 of 46").

Previous findings:

- **#1 — closed.** FMT-BREAK-012 and FMT-BREAK-062 now name the join by its cause: a line break behind a list that FMT-BREAK-027 keeps on its owner's line, including a lambda's own `param:`/`typevar:` list. FMT-BREAK-027 states that placement. The change doc's *Unchanged* bullet, *Visible output changes*, and *Decisions* record 3A. Every member #1 listed holds against the new text:
  - One line on head: `param:`, `typevar:`, an explicit return type, and a later argument.
  - Wrapped on head and on `main`: no target, `return:`, `method:`, and an unknown specifier. The spec now names the unknown specifier as "a specifier the compiler does not know".
  - Already one line on `main`: the index list.
- **#2 — closed.** The comment in `BuildMergedList` now names `MergeAttributeListGroup`, which holds that allowlist (`AttributeTargetUtilities.cs:262`). The change is text-only, as above.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `sdd/specs/formatter/line-breaks.md:3041`, FMT-BREAK-062, first bullet of the lambda own-list paragraph | FC-002 (spec text) | – | PR-introduced | The parenthetical "— in front of the lambda's parameter list, or in front of its return type —" reads as a complete list of where the removed line break can stand, and it is not. On head, the same join also removes the line break when a modifier follows the list, or another own list of a `param:`/`typevar:` target follows it. In every such case the list around the lambda returns to one line, stable under LF and CRLF, and wrapped on `main`. The cases: `M([param: A]⏎static (int a) => a, y)`, `async`, and `static int` → `M([param: A] static (int a) => a, y)`; `[param: A]⏎[param: B]⏎(int a)` → `[param: A, B] (int a) => a, y`; `[param: A]⏎[typevar: B]⏎(int a)` → one line. FMT-BREAK-012's cause wording and answer 3A ("own `param:`/`typevar:` list followed by a line break") decide these outputs, so the output is decided and nothing in the code changes. The finding touches the same decision as #1 but does not repeat its class: the member holds against the governing requirement, and only the parenthetical leaves it out. **Text cleanup:** spec prose only. It cannot reach compiled behavior, diagnostics, or rule metadata. | State the position by the cause, for example "behind it, whatever follows — a modifier, a return type, another such list, or the parameter list —", or drop the parenthetical. |
| 4 | low | `sdd/changes/2026-12/attribute-join-list-unwrap.md:379`, *Visible output changes*, the lambda's own `param:` list, "Before" line | – | – | PR-introduced | The note says the fourth *before* (a later argument) "is derived from FMT-BREAK-012 and was not run on `main` in this round". It has been run. Handover 16 ran the same shape on `main`, and I ran the change doc's exact input on f487f27, which gives `N(y,⏎  [param: A] (int a) => a);`, exactly the stated *before*. The first three lines also match `main`. The provenance note is now stale. **Text cleanup:** change-doc prose only. | Drop the hedge: all four *before* lines were run on `main` at f487f27. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A list element spans lines after this pass (FMT-BREAK-012/062), `HasElementSplitSignal`. Unchanged since 186f055 | As in 14-auditor.md: the element after a trial `AttributeTargetFormattingRewriter.Visit` plus the chain layout | (a) The real rewriter, whose `SingleLine` placement covers every `UsesParameterLayout` list (`AttributeTargetFormattingShared.cs:47`). (b) The spec qualifier, which is now "behind an attribute list that FMT-BREAK-027 keeps on its owner's line — a parameter's list, or a lambda's own `param:`/`typevar:` list" | (a) Agrees: same rewriter, same modes. Constructed cells — a `//`, `/* */`, or `/** */` comment, `#pragma`, `#if false`, or a trailing `/* */` in the gap — stay wrapped, as on `main`. (b) Agrees: `UsesParameterLayout` resolves exactly the parameter, the type parameter, and the `param:`/`typevar:` targets. On a lambda, an unknown specifier falls to `SeparateLine`, which matches the second bullet. Mixed own lists also agree: `[param: A]⏎[B]⏎(…)` and `[B]⏎[param: A]⏎(…)` keep `[B]`'s line break and stay wrapped, as on `main`, which the second bullet gives | ok. The text enumeration is finding #3 |
| RH5523 placement of a lambda's own `param:` list (analyzer counterpart, `TargetAttributePlacementAnalyzerBase.OnAttributeList`, `IsAttributeListInScope` → target `Parameter`, `SingleLine`) | The gap from the list's `]` to the next token | FMT-BREAK-027's new clause | Agrees: both want the list on the lambda's line. The RH5523 fix results for 5 fixtures (modifier, merged, `typevar` neighbour, blank line, `static int`) are identical on head and `main`, LF and CRLF, all "fixed" | ok |
| RH5101 code-fix result around such a lambda (document-scoped formatting path, FC-028) | The fixed argument list | Whole-document formatting | Agrees: `M(⏎[param: A]⏎(int a) => a, y)` and `M(⏎[typevar: A]⏎static (int a) => a, y)` fix to one line on head (wrapped on `main`). `[A]` stays wrapped on both. This matches the change doc's claim that a code fix gives the same layout | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which attribute lists stay on their owner's line (parameter layout) | `rg -n "UsesParameterLayout" src`: one private owner, `AttributeTargetFormattingShared.UsesParameterLayout`, read by `ResolvePlacementMode` and `ResolveListShapeMode`. The analyzer side reads `AttributeTargetUtilities.TryResolveLayoutTarget` through RH5523 | Unchanged by the repair. The spec now states this owner's existing behavior for lambdas, in FMT-BREAK-027. No second owner |
| "Element spans lines after this pass" | Unchanged since 14-auditor.md (`IsMultiLineAfterLaterJoins`, `IsMultiLineAfterAttributeFormatting`) | Evidence byte-identical to the previous audit; the split predates the run and is filed as thoenissen/Reihitsu#2149 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParamTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine`, `TypevarTargeted…`, `ParamTargetedAttributeListOfALambdaWithAnExplicitReturnType…`, `ParamTargetedAttributeListOfALambdaInALaterArgument…` (middle and last) | A lambda's own `param:`/`typevar:` list joined, and the argument list on one line (3A, FMT-BREAK-012/062) | The wrapped list (`main`'s output), under LF or CRLF, a second pass that changes the output, or an unstable phase | `AssertRuleResult` (exact first pass, second pass, phase stability, both line endings) | Adequate. All four failed on `main` with only the wrap (16) |
| `UntargetedLambdaAttributeList…`, `ReturnTargeted…`, `MethodTargeted…KeepsTheLineBreakAndTheArgumentListWrapped` | The other targets keep the line break and one argument per line (3A, the second bullet of FMT-BREAK-062) | A join or a one-line list | `AssertRuleResult` | Adequate: boundary side of the target predicate (FC-003) |
| `ParamTargetedAttributeListOfALambdaInAnIndexList…` | The index list stays on one line | A wrapped index list | `AssertRuleResult` | Adequate. Characterization; unchanged from `main` |

## Failure classes dismissed

The repair adds no production code, so classes that need a changed code path are dismissed for that reason. I re-traced the ones that can reach the new spec text and tests:

- FC-001, FC-002: see *Guard scope* and finding #3. The predicate's span equals the spec's cause wording. Only an illustrative enumeration is narrower.
- FC-003: both sides of the target predicate are tested: `param:`/`typevar:` joined; none, `return:`, and `method:` kept.
- FC-004, FC-005, FC-019–FC-021: I constructed `//`, `/* */`, `/** */`, `#pragma` pair, `#if false` with disabled text, and `#if true` in the gap behind an own `param:`/`typevar:` list. Each keeps its line break and its trivia, and stays wrapped, as on `main`. The tests do not repeat these cells, and 16 gives the reason: they use the same placement guard the run's parameter gap tests already cover.
- FC-006, FC-022–FC-026, FC-036, FC-045: no rewrite, rename, or type read was added.
- FC-007–FC-009, FC-018, FC-030: no code fix changed. The RH5523 results are identical on head and `main`. The RH5101 result follows whole-document formatting.
- FC-010–FC-012: every probe is stable on its second pass, under LF and CRLF.
- FC-013, FC-014: RH5523 wants the same placement as FMT-BREAK-027's new clause (*Guard scope*), and no rule reports the one-line argument list.
- FC-015, FC-016: see *Policy ownership*. I traced sibling parents: a variable initializer (`Func<int, int> f = [param: A]⏎(int a) => a;` joins, unchanged from `main`), the lambda body of another lambda in an argument list, a nested argument list, an index list, and a chained `Select` argument. All give the decided output.
- FC-017: see *Assertion adequacy*.
- FC-027: the parents above. Nesting: `M([param: A]⏎(…) => a, y, M([param: A]⏎(…) => b, y))` is one line at both levels. A multi-line attribute argument list in the own list stays wrapped, as on `main`.
- FC-028: the RH5101 fix through `FormatNodeInDocumentAsync` agrees with whole-document formatting.
- FC-031: finding #2 is closed. No other comment changed.
- FC-032: no compiled production change since the analyzer and formatter runs of 09 and 13.
- FC-033–FC-035: expected values come from answer 3A, and 16 shows the four positive tests failing on `main`.
- FC-037: the cleaner's claim is backed by `verify-text-only.sh` (17), and I re-ran it.
- FC-038–FC-044: no shape is declared, the precheck is untouched, and nothing is modelled.
- FC-046: no production change. The cost evidence of 14-auditor.md stands.

## Architecture findings

_None._ The repair changes no structure. The split judgments of "element spans lines" predate the run and are filed as thoenissen/Reihitsu#2149 and thoenissen/Reihitsu#2146.

## Hints

- FMT-BREAK-027's new lambda clause and its inline example (`Func<int, int> f = [param: A]⏎(int a) => a;`) carry no `[Requirement("FMT-BREAK-027")]` test. The four 3A join tests show the join but tag only FMT-BREAK-012 and FMT-BREAK-062. ID-level coverage holds, because other tests cover FMT-BREAK-027, and the behavior is unchanged from `main`. Tagging the four join tests with FMT-BREAK-027 as well would trace the clause. This is not a finding: the clause writes down existing behavior (`sdd/README.md`, clarification).
- The modifier cells of finding #3 (`static`, `async`, `static int`) hold but no test pins them. They take the same placement path as the tested return-type cell.
- Pre-existing, same on `main`, stable, outside the run: a `/** */` comment in the gap behind an own list gets a blank line inserted in front of it (`M([param: A]⏎⏎          /** c */ (int a) => a,`). I did not trace which requirement decides it.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
