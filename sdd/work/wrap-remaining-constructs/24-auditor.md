Role: auditor
Commit: cee1aa1878620ecf3470b9ea0bba67f9f9a4303e
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The one finding lies in the `for` header rule and the rule for constructs that can be broken in part, which both issues share; it is described once, under *Whole run*.

## thoenissen/Reihitsu#2229

Operators, conditional expressions, patterns, collections, arrays, and base lists over the limit break as specified, outside a `for` header. Every requirement of the issue is addressed. Finding 1 also applies.

## thoenissen/Reihitsu#2230

Tuples and `for` headers follow the maintainer's answers, which replace the issue's goal for tuples (decision 7). Finding 1 breaks the `for` header rule for the shapes it lists.

## Whole run

### Scope

Full audit of cee1aa1 against `origin/main` 1787428 (also the merge base; the tree was clean). 940 changed files outside `sdd/work`.

- **19ae016** is pure formatter output: `scripts/format.sh --no-install --force src tests scripts` in a clone at `19ae016^` gives the same tree hash (`cad2254e05dd38d53df3e51d2dd2357f2039297d`). `verify-text-only.sh`: `TEXT-ONLY PROOF: FAIL — base=c5ced94 head=19ae016 — 4 of 872 changed file(s) carry compiled behavior; xml-doc impact: none`. The four (RH5301 and RH5303 analyzers, `PipelineTraceCommand`, `SpecCatalog`) differ only in whitespace and `{` `}`, compared character by character.
- **34d98c5** is layout only: `TEXT-ONLY PROOF: PASS — base=562469f head=34d98c5 — 2 changed file(s) (0 non-compiled, 2 C# comment/layout-only); xml-doc impact: none`.
- **Rest of the diff:** the production code and the formatter's spec diffs were read. The test diff was read for the most part; long data rows were cut in my output, and `WrapByWidthPatternTests`, `WrapByWidthOperatorTests`, `WrapByWidthOuterConstructTests`, and `WrapByWidthIndexTests` were not read row by row. Their behavior is covered by the runs below.
- **Not run:** the test projects, the cost tests included. No finding turns on them.

Runs with a harness outside the repository on Release builds of `main`, 1d3427c, and the head:

| Run | Result |
|---|---|
| About 22,000 generated files at 30 to 100 characters, LF and CRLF, with authored breaks and partly with comments | No exception, no lost token or comment, no mixed line ending, no line over the limit with a break point left, no mixed header or tuple. Second pass: 26 files change again, every one with a `for` header; the 15 whose difference I read are in finding 1's class. In the first 1,500 files the token comparison was blurred by re-indented raw strings; it was corrected for the rest |
| The same against 1d3427c (one break per line and run), 8,000 files (some skipped for a syntax error) without an operator in an index or size | No output differs, so the lower bound of FMT-PIPE-042 changes no output |
| 500 generated files through `FormatNodeInDocumentAsync`, without a maximum length | 451 formatted, 49 skipped (syntax error or refused): a method alone gives the document's layout, and a target inside a formatted document changes nothing |
| 1,020 files of `src/` at 150, 100, and 70 | Stable, no token or comment lost, no break point left. Total time at 70: `main` 41 s, head 45 s; at 150 and 100 equal or faster |
| `#if` and `#pragma` in every new construct at 50 and 30, LF and CRLF | Stable, both endings alike |
| All 354 analyzers on 400 generated outputs at 70 | No RH5 diagnostic, and none that `main`'s output lacks |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `JoinedConstructJoinRewriter` with `JoinedConstructUtilities.GetJoinedGaps`, against `OverlongLine` and `WidthConstruct` (constructs that can be broken in part); FMT-BREAK-099 against FMT-BREAK-077 | FC-010 | – | PR-introduced; the repair needs an output nothing decides yet | Formatting a `for` header a second time changes it, so `--check` fails right after `reihitsu-format`. `main` is stable on the 20 generated and 7 hand-written failing inputs I ran there. Reproduced with the built CLI at the default 150. Details below | Decide the layout first (details below), state it in FMT-BREAK-099 and FMT-BREAK-077, and add the matrix below as tests with a second pass |

**Finding 1, counterexample A** (braces, default length 150). Input:

```csharp
for (var index = 0; index < limit && orders.Skip(index).Any(order => { return registry.IsOrderPermitted(order.Customer.Region, customer.Region, order.Total, customer.MinimumTotal, customer.Owner); }); index++)
```

First run:

```csharp
for (var index = 0;
     index < limit
     && orders.Skip(index)
              .Any(order =>
                   {
                       return registry.IsOrderPermitted(order.Customer.Region,
                                                        customer.Region,
                                                        order.Total,
                                                        customer.MinimumTotal,
                                                        customer.Owner);
                   });
     index++)
```

Second run, stable from there on:

```csharp
for (var index = 0;
     index < limit && orders.Skip(index).Any(order =>
                                             {
                                                 return registry.IsOrderPermitted(order.Customer.Region,
                                                                                  customer.Region,
                                                                                  order.Total,
                                                                                  customer.MinimumTotal,
                                                                                  customer.Owner);
                                             });
     index++)
```

**Counterexample B** (comment, length 80). Input, and the condition after the first and the second run:

```csharp
for (var index = module.First; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++) { }

     module.IsActive /* c */
     && access.Permits(module.Name)
     && module.IsKnown;

     module.IsActive /* c */
     && access.Permits(module.Name) && module.IsKnown;
```

**Cause.** The first run breaks a construct fully because one of its lines is too long (FMT-BREAK-077). The next run joins the header (FMT-BREAK-099), but something the first run wrote stays, and with it the long line is gone, so the construct is not broken again:

- A: the wrap between the braces stays, since code between braces keeps its wraps. The line that made the outer construct break now fits.
- B: the line break the wrap wrote behind a comment stays, since a gap with a comment is not joined (FMT-BREAK-001). The rest of the line now fits.

For A, the two requirements contradict each other: FMT-BREAK-077 breaks the construct around the braces first, and FMT-BREAK-099 derives the layout "never from the line breaks the author wrote in it", while the code between the braces keeps them. B also breaks that sentence: the same header with an authored line break behind the comment gets the second layout in one run.

**Class.** Constructs × what stays × part of the header, at 50 to 100 characters:

| Construct in the header | Code between braces (lambda, object initializer, switch expression, anonymous object) | `/* */` in a gap the wrap breaks |
|---|---|---|
| Operator chain (arithmetic, logical, comparison) | fails in all three parts | fails with two or more operators; one operator holds |
| Member-access chain | fails in all three parts | holds |
| Array initializer | fails in all three parts | fails |
| Argument list, collection expression, conditional expression, pattern chain, property and list pattern, tuple | holds | holds |

The failing rows are the constructs FMT-BREAK-077 names as breakable in part, apart from the base list, which cannot stand in a header. These hold as well: a header without either cause, a `//` comment, a directive, a tuple outside a header, and an `orderby` clause, whose elements are not joined.

**Layout to decide.** No recorded answer covers it: 8B and 11A were given for constructs that keep their line breaks, and the `for` rule (7.1 A, batch 4) does not name this case.

- A: inside a header, a line between braces does not count for the construct around it, which gives the second output. The alternative, the first output, needs an authored line break around the braces to stay, against 2.2 B.
- B: either a construct whose gap with a comment holds a line break is broken fully in a header, the first output, or only the line itself counts, the second output. The second needs the wrap not to break, or to join again, what fits once the comment's gap is broken.

A small check on the shared cause is enough for either; a model of the later lines is not (FC-044).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which line breaks of a header are joined (`GetJoinedGaps`) | Every gap of the header outside braces, without a comment or directive | Which lines make a construct break (`OverlongLine`): all its lines, between braces included | No: the joined span is smaller than the span that decides the break | finding 1 |
| Code between braces (`IsBetweenBraces`, `HoldsCodeBetweenBraces`) | Block, switch arms, object, collection, and `with` initializers, anonymous objects | `WidthConstructSurroundings`, `WidthWrapper`, and `LiesInJoinedConstruct` use the same helper | Yes | ok |
| Operator directly in an index or size (`IsDirectlyInIndexOrSize`) | The path to the innermost list, clause, or braces | None; one owner | – | ok |
| Header the wrap broke (`WidthWrapMarks.IsMarked`) | The statement node | Join and line-break rewriters, `UpdateMark` | Yes; all marks are removed from the result | ok |
| Node-level fact `JoinedConstruct` | From the target up to the header or tuple, stopping at braces, a statement, or a member | `GetJoinedGaps` on the whole document | Yes (500 files) | ok |
| Lower bound (`MinimumColumn`) | Brace depth × 4 | Measured columns of the next run | Yes (8,000 files); verbatim strings that end mid-line constructed as well | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a tuple is, and what stands between braces | `JoinedConstructUtilities`; the test helper `LengthWrappedForHeaders` states the brace list again, which keeps the check independent | ok |
| Break points, ranks, short literals | `WidthConstruct` | ok |
| Marks of `orderby` and `for` | `WidthWrapMarks`; `WrappedOrderByClauses` is gone, with no reference left | ok |
| Which construct lays out a line | `SyntaxIndentationUtilities.IsOwningConstruct`, read by `ListElementInteriorUtilities.FindOwningConstruct` and `LineStartOwners.FindOwner`; the second is a walk that remembers its answers, with one predicate for both | ok |
| When a construct in a header breaks | FMT-BREAK-077 and FMT-BREAK-099 | contradict each other: finding 1 |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ForHeaderLayoutTests` | Layout and stability of a header | Another text, or a second pass that changes it | `AssertRuleResult` (LF, CRLF, second pass, every phase alone) | Strong helper, but no row holds a construct that can be broken in part around braces whose line is too long, or around a `/* */` in a gap the wrap breaks: finding 1 |
| `SpecExampleAPartWithSeveralLinesGivesEveryPartItsLine` | As above, with a long line in a lambda | As above | As above | Its lambda stands in a single argument, a row that holds: finding 1 |
| `TupleLayoutTests`, `WrapByWidthListTests`, `WrapByWidthPartlyBrokenConstructTests` | Layout on both sides of the limit | As above | As above | ok |
| `ReihitsuFormatterNodeJoinedConstructTests` | A target is laid out as in its document | Another document text | Exact text, LF and CRLF | ok |
| `WrapByWidthNestingCostTests` | Number of runs does not grow with the nesting | More phases at twice the depth | Counts phases, so independent of the machine | ok; the cost of one run is not covered, as `00-lead.md` records |
| `NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` (depth 400 to 100) | Bounds unchanged | A layout of every element once more per list | Same control | ok by handovers 11 and 12: the control became cheaper, the input did too; not run again |
| `PhaseStabilityCheckTests` | Only the join of a header over the limit is accepted | An accepted change beside it | Exact texts, both sides | ok |

### Failure classes dismissed

- FC-001, FC-002, FC-003: boundaries tested at the limit and one over; the one span mismatch is finding 1.
- FC-004, FC-005, FC-019, FC-020, FC-021: tokens and comments compared on generated files; directives in the gaps of each new construct.
- FC-006, FC-022, FC-023: the wrap changes whitespace only; verbatim, raw, and interpolated strings were generated.
- FC-007 to FC-009, FC-018, FC-030, FC-036, FC-043, FC-045: no rule, diagnostic, or offer of a fix changes. The moved code of 7f76f4f was compared by its lines and keeps its checks and their order.
- FC-011: no run hung; every changed second pass was stable in the third (20 files checked).
- FC-012: no phase pair undoes another outside finding 1.
- FC-013, FC-014: analyzer run above; no new rule.
- FC-015, FC-016: *Policy ownership*; the class of finding 1 is enumerated.
- FC-017, FC-033, FC-034, FC-035: *Assertion adequacy*; expected values come from the answers.
- FC-024, FC-025, FC-026, FC-027, FC-029: no member kind, token search, or key/value layout changes; nested constructs were generated.
- FC-028: node-level run above.
- FC-031, FC-037: summaries of the changed methods read; text claims proven by the script.
- FC-032: the Release build and the analyzer run used the head.
- FC-038 to FC-042: the change declares no unsupported shape and produced none.
- FC-044: the lower bound never concludes that a line fits and matches the measurement.
- FC-046: one walk per file and run; corpus times above. The recorded cost candidates stay as they are.

### Architecture findings

- FMT-BREAK-099 (which line breaks of a header stay) and FMT-BREAK-077 (which lines make a construct break) decide one layout from different spans. The join drops the state the wrap derived its decision from, and the two inputs of finding 1 show them disagreeing.

### Hints

- FMT-PIPE-042's *Why* says that formatting the output again finds the same layout; that holds only once finding 1 is closed.
- `({ A: 1 })` in a pattern: RH6009 reports the `{` behind the `(`, which the formatter leaves. `main` gives the same.

### Follow-up candidates

- RH6009 against the formatter for `({ … })` in a pattern (hint above): on `main` as well, damages no user code, no corpus hit.

### Processes

I stopped the one compiler server my builds left (pid 7058). The other running or defunct build servers are not mine. My clones and logs remain under `/tmp/aud`; a removal of my generated files there was denied by the permission check, so I left them.
