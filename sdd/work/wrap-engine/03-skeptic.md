Role: skeptic
Commit: 41a0af4d3aa67648c8ad230f6f46f16f365da853
Verdict: output question

The change should be made, and its contract holds. One output question is missing from the draft (question 1 below), one of the draft's four is already decided, and one "Done when" item cannot hold as written. The prompt carried no intended fix or hoped-for verdict.

**How the draft was measured.** Nothing in the repository wraps yet, so I built the draft's rules (FMT-BREAK-077 to FMT-BREAK-087, FMT-PIPE-042) as a throwaway step behind the pipeline, in a worktree outside the repository. It was never committed and is deleted. Everything marked *(prototype)* is that build's result, not the product's: counts can move slightly with the real implementation, and its own speed is not tuned.

## Premise

Real. `reihitsu-format` and the Playground reach the case through `ReihitsuFormatter.FormatSyntaxTree`; no other production code formats a whole document except the trivia-free measurement. On `main`, `scripts/format.sh --check --max-line-length 80` leaves lines of 93 to 103 characters as they are (input of question 1).

The purpose is served *(prototype)*: `trivia-free.sh` over `src/` and Scruffy (ff4b126) goes from 1,119 to 1,316 of 1,898 files passed (59.0 % to 69.3 %).

## Mechanism and candidates

_N/A._ (behavior change)

## The re-layout contract

| Question | Result | Evidence |
|---|---|---|
| Idempotency (FMT-PIPE-004) | holds | *(prototype)* a second run changed nothing: 3,287 files (this repository's `src/` and `tests/`, Scruffy) at 150, 80, 40, and 20; the 33,300 snippets extracted from the specs and tests (3,023 with syntax errors and 1,981 refused among them are skipped) at 60, 30, and 10 |
| Termination | holds in every input tried | same corpora: no run repeated a state. It rests on something the spec does not state as a rule, see below |
| A later run refuses what the wrap wrote | never seen | same corpora: no refusal behind the first run |
| FMT-PIPE-001, 015, 025, 026, 027 | consistent | the wrap is no phase, and each states its rule within a run; `FormattingPipelineTests` and the phase-stability checks pass *(prototype)* |
| Number of layout runs in real code | 1 to 3 | *(prototype)* at 150, of 941 files that change: 770 need one wrap, 165 two, 6 three; at 20, at most 4 |
| Time for `src/` and `tests/` | 27 s without a limit, 43 s at 150 | *(prototype)*, one run each |
| Cost linear in the line length | **only for flat lists and chains** | next section |

**The cost goal cannot hold for nested or adjacent break points.** The contract breaks one break point per long line and lays the document out again, so the number of runs is the nesting depth. The output also grows with the square of the depth, because every level is indented further, so no implementation is linear there. *(prototype, whole process, limit 150)*

| Input | Runs | Time | Input to output, characters |
|---|---|---|---|
| one list with 500 / 4,000 arguments | 1 / 1 | 0.6 s / 2.3 s | 12,069 to 88,049 |
| one chain with 125 / 1,000 calls | 1 / 1 | 0.6 s / 2.3 s | 5,067 to 22,049 |
| `x.M(1, x.M(1, …))`, depth 50 / 100 / 200 | 50 / 100 / 200 | 1.9 s / 5.9 s / 43 s | 1,667 to 85,066 |
| `x.M(0, 1).V = x.M(1, 1).V = …`, 50 / 100 / 200 | 41 / 91 / 191 | 1.9 s / 3.9 s / 11 s | 3,153 to 230,442 |

It reaches the existing cost tests: some of the nested inputs in `LongExpressionCostTests` (`LambdaNestingDepth` 200) are formatted at the default 150 and get about 203 runs. All 30 cost tests of `Reihitsu.Formatter.Test` still pass, but take 9 min 5 s instead of 1 min 16 s *(prototype against `main`)*.

**Gaps in the contract's wording**, none of which changes an output I found:

- **Termination has no stated reason.** The repetition ends only because no phase joins a break the wrap wrote. FMT-BREAK-083 secures that with a list (index, type argument, type parameter, function-pointer lists, an indexer's parameters) and gives the cause only under `Why:`. State the cause as the rule: a gap whose line break the phases remove is no break point (FC-011).
- **"Phase" requirements do not bind the wrap.** FMT-PIPE-021 (the tree equals its text parsed again), FMT-PIPE-022 (annotations), FMT-PIPE-034 (no elastic trivia), FMT-PIPE-007 (the file's line ending), and FMT-UNSUP-005 (no phase produces an unsupported shape) speak of phases, and FMT-PIPE-042 says the wrap is none. FMT-PIPE-042 should name them for the wrap.
- **"MUST NOT compute a length ahead of the phases"** also forbids breaking, in one step, a point that is certain to break at any column. See `Internal choices`, 2.

## This repository's own sources

*(prototype, limit 150)*

| Directories | Files changed | Lines replaced | Lines written instead |
|---|---|---|---|
| The nine directories the self-hosting rows read (`FormatterSourceCatalog.SourceDirectories`: `src/` Core, Analyzer, Analyzer.CodeFixes, Cli, Formatter; `tests/` Analyzer.Test, Cli.Test, Formatter.Test, SelfHosting.Test) | 743 | 2,993 | 9,505 |
| The rest of `src/` and `tests/` (Playground, Tooling, ArchitectureTests, Core.Test, Tooling.Test, Playground.Test), read by no formatter row | 85 | 339 | 1,065 |

`02-spec-author.md` counts 5,325 lines over 150; about 3,300 of them have a break point. After the wrap 3,704 non-comment lines over 150 remain in `src/` and `tests/` (6,428 before): attributes, literals, raw strings, operators.

- **`FormatterProducesNoChangesOnSourceFile`** fails for the 743 files, since it formats at the default 150. The idempotency row and the phase row format first and do not need rewritten files.
- **The Release build fails after the rewrite.** The line limits are warnings, and Release treats warnings as errors. Ten members go over, all in production code; both the build and the self-hosting rows for RH2008 and RH2111 report them. No other analyzer row reports a rewritten file.

| Rule (limit) | Over the limit after the rewrite |
|---|---|
| RH2111 (500) | `CasingCodeFixProviderBase{T}` 503, `ConfigurationManager` 527, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer` 517, `FormatCommandHandler` 521 |
| RH2008 (60) | `CasingCodeFixProviderBase{T}.cs:406` 69, `ArgumentAlignmentContributor.cs:134` 66, `KeptPartLayout.cs:108` 61, `PrecheckPhase.cs:379` 61, `PrecheckPhase.cs:807` 64, `UsingDirectiveOrderingRewriter.cs:62` 65 |

- **Architecture tests:** nothing about the source layout; only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for the 12 new requirements.
- **Existing tests with a changed value** *(prototype, on the rewritten tree)*: `WholeDocumentOutputIsTheSameForEveryMaximumLineLength` (1 and 40) and `WriteModeFormatsLongLineExampleToTheSameOutputForEveryLength ("--max-line-length 40")`. Analyzer.Test, Core.Test, and the rest of Cli.Test pass.
- **The formatter test helper does not call the entry point.** `FormatterPass.Format` runs `FormattingPipeline` itself, so a wrap placed in `FormatSyntaxTree` is invisible to `AssertRuleResult`. When the helper wraps too, three more tests change: `SpecExampleTheLengthOfTheJoinedLineDoesNotMatter`, `CallingConventionGetsOneSpaceBehindTheAsterisk`, `NestedAsyncLambdaInObjectInitializerIndentsCorrectly`. `ObservedPipeline`, `PhaseTreeRoundTrip`, and `scripts/trace/trace.cs` run the pipeline themselves as well.

## Breaking inputs

Failure classes that reach the change: FC-003 (limit and limit + 1), FC-004/019/021 (comments in a split gap), FC-010, FC-011, FC-012, FC-013, FC-017, FC-022 (a line that ends inside a raw or verbatim string), FC-026 (two equal lists on one line), FC-027 (parents), FC-046 (cost, by analogy: no code fix wraps).

The failing class is question 1: a break point **in front of** a construct that is not wrapped yet, on the same line. FMT-BREAK-086 covers only a break point **inside** one.

| In front | Behind it on the line | Draft's output |
|---|---|---|
| a lambda's parameter list; an argument list on the left of `=`; the call an `is` tests; the first section of a `for` header | binary operator; `? :`; collection expression; tuple; `or` / `and` pattern; property pattern | the list in front is broken |

All shapes I ran of this table behave alike *(prototype)*. In this repository and Scruffy it happens 9 times at 150 and 41 times at 80, for example in `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider.cs`, `src/Reihitsu.Playground/PlaygroundHighlighter.cs`, and `src/Reihitsu.Analyzer/Base/CasingAnalyzerBase.cs`.

Candidates for the test implementer; existing test: none found, unless named.

- Length: the limit and limit + 1; a comment behind the code; a comment in front of it; a line whose first or last token spans lines (raw and verbatim string).
- Gap trivia: `/* */` in front of and behind a comma, and in front of a link operator; `/** */` behind a comma. A comment behind a comma stays on the comma's line: `Register(a, /* owner */ b, c)` gives `Register(a, /* owner */` and then `b,`. Today's formatter gives an authored wrap the same (run).
- Parents of a list or chain: expression statement, initializer of a variable, a property, and a field, `return`, arrow expression of a property and an indexer, argument, index, lambda body, switch-expression arm, object-initializer member, `for` header, `while` and `if` conditions, one-line query, constructor initializer, base list, attribute, interpolation.
- `_values[Compute(a, b, c)]` wraps, and RH5307 does not report it; RH5102, RH5110, RH5201, RH5203, RH5401, RH5406, RH5408, and RH5419 report nothing on wrapped output either (`apply-fix.sh --diagnostics-only`, LF and CRLF). No conflict with SHARED-DIAG-010.
- Idempotency and phase stability under LF and CRLF for each.
- Cost: flat list and chain. Nested only as the lead decides below.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `FormatDocumentAsync`, `FormatSyntaxTree` | must change |
| Line-break and indentation phases | must change, for FMT-BREAK-087 only |
| Precheck | must stay (FMT-UNSUP-017) |
| Node-level entry points, `OrganizeUsingDirectivesInDocumentAsync`, `FormatDocumentationElementInDocumentAsync`, code fixes | must stay without a wrap; RH5412, RH5413, RH5415, RH5416, and RH5404 change through FMT-BREAK-087 |
| Analyzers, resource texts, rule pages | not involved |
| `Reihitsu.Core` | must stay; `FluentChain` already answers which links a chain has and where its first call is |
| CLI | code stays; output, `--check`, and the README change |
| Playground | code stays; output changes at 150 |
| `scripts/trace/trace.cs` | must change: it runs the pipeline with its own context |
| Trivia-free measurement | code stays; results change |
| Formatter test helpers, self-hosting rows | must change (above) |

## Refuse option

Refusing the feature is not an option: the maintainer decided it, and long lines are common. The local refusal that matters is option A of question 1: it leaves a rare line long until the operator work, for one more condition on a check FMT-BREAK-086 already needs. No shape is worth declaring unsupported, so there is no escalation 10.

A narrower change exists for the repository's own files: `Internal choices`, 1.

## Output questions

### 1 · Formatter · a call or a parameter list in front of an operator, `? :`, pattern, or collection that wraps only with the later work

Input (maximum line length 80):
```csharp
        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);
        registry.Find(module, section).IsActive = module.IsActive && section.IsActive && user.IsActive;

        if (registry.GetKind(module, section) is ModuleKind.Published or ModuleKind.Internal)
        {
            registry.Clear();
        }

        values[index + 1] = registry.Load(module.Name, section.Name, user.Name, index, names);
```

Before (`main`): unchanged.

After, A (recommended): the line stays long until the construct behind the call or the parameter list is a break point too. In this work, only the last statement changes, where the operator stands in front of the call:
```csharp
        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);
        registry.Find(module, section).IsActive = module.IsActive && section.IsActive && user.IsActive;

        if (registry.GetKind(module, section) is ModuleKind.Published or ModuleKind.Internal)
        {
            registry.Clear();
        }

        values[index + 1] = registry.Load(module.Name,
                                          section.Name,
                                          user.Name,
                                          index,
                                          names);
```

With the later work, the last one on the line then breaks first, as question 1 of the first batch decided:
```csharp
        Subscribe((sender, message) => sender.IsActive
                                       && message.IsActive
                                       && user.IsActive);
        registry.Find(module, section).IsActive = module.IsActive
                                                  && section.IsActive
                                                  && user.IsActive;

        if (registry.GetKind(module, section) is ModuleKind.Published
                                              or ModuleKind.Internal)
        {
            registry.Clear();
        }
```

After, B: the call or the parameter list in front is wrapped now. The later work keeps this layout, because an authored wrap is kept where it fits.
```csharp
        Subscribe((sender,
                   message) => sender.IsActive && message.IsActive && user.IsActive);
        registry.Find(module,
                      section).IsActive = module.IsActive && section.IsActive && user.IsActive;

        if (registry.GetKind(module,
                             section) is ModuleKind.Published or ModuleKind.Internal)
        {
            registry.Clear();
        }

        values[index + 1] = registry.Load(module.Name,
                                          section.Name,
                                          user.Name,
                                          index,
                                          names);
```

The constructs behind it are the ones of question 3 of the first batch: operators, `? :`, `or` / `and`, collections, initializers, property patterns, tuples, and base lists. The list is complete, except that a primary constructor's parameter list in front of its base list keeps the rule already answered.

Why A: B splits a lambda's short parameter list, which the first batch wanted kept together, and here the lines stay longer than 80 all the same.

(For the lead: this is what the draft leaves out. The first batch points both ways. 1A and the reason of 3A, not to write a layout the finished feature would never choose, give A. The text of 3A, "a call without one around it on its line is wrapped in this work already", gives B, and so does the draft: FMT-BREAK-086 says a construct "that stands beside the break point" holds nothing back. Both outputs and the later one come back unchanged from today's formatter at 80, and all compile. Under A, `registry.Load(module, section)[index + 1]` also stays long, because the `+` stands behind the list.)

### The four questions of `02-spec-author.md`

- **Its 1, property reads behind a single call** — open; ask it as written.
- **Its 2, a call in front of `is` or `as`** — open; ask it next to question 1 above, whose third statement is its other side. "The list is complete: `is` with a pattern" must then except a pattern with `or`, `and`, or several properties, which question 1 decides.
- **Its 3, `orderby`** — option A is what the recorded answers already give: neither the maintainer's list of break points nor the complete list of answer 3A names `orderby`. Asking is right only as a proposal to extend that list, so I would recommend A, not B. Show the neighbour, a query on one line, which no option of it changes *(prototype; compiles)*:

```csharp
        var names = from name in Find(module, section, 1, index) where name.IsActive select name.Id;
```
```csharp
        var names = from name in Find(module,
                                      section,
                                      1,
                                      index) where name.IsActive select name.Id;
```

- **Its 4, a union's base list** — decided, no question. The confirmed rule says that a type without a primary constructor must get no such layout, and a union has none. That is option A.

### The cases `02-spec-author.md` lists as decided

I agree with all eight. Checked by running today's formatter: a blank line in front of a constructor initializer's colon stays. Not run: the five code fixes. Three more cases follow from the answers and look odd enough to know before the review:

- Both calls of a long `for` header are wrapped, the last first (1A): `for (var i = registry.First(module,` / `section); i < 10; i = registry.Next(module,` …
- `registry.Values[Load(a, 1), Load(b, 2)]`: the calls inside a long index with several arguments wrap although the index list never does (complete list of 3A), which gives a staircase.
- A one-line query with calls in several clauses gives the same staircase.

## Internal choices

1. **This repository's own files.** A: rewrite the 743 files (or all 828) in this run and split the ten members over the line limits. B: `FormatterProducesNoChangesOnSourceFile` passes the largest length, the other two rows stay at 150, and the files are rewritten once, after thoenissen/Reihitsu#2230, as a follow-up. I recommend B: it keeps the feature reviewable, avoids three rewrites of the same files for three issues, and needs no refactoring of unrelated classes. It is sound because the unlimited formatter leaves both forms alone (the 3,287 wrapped files came back unchanged at 2147483647). Its cost: until then no row compares the repository's files with the default output. The squad also has to run `scripts/format.sh` with `--max-line-length 2147483647`, or every touched file is wrapped piecemeal and can hit the limits above. A `formatting` section in `reihitsu.json` is still not possible.
2. **Cost of nested break points.** A: keep the contract, state the linear cost for flat lists and chains only, and pass a length to the nested inputs of the existing cost tests that are not about the wrap. B: also allow breaking, in one step, a point that breaks at any column because its own text is longer than the maximum, which would bound the runs by the limit instead of the depth; I did not run that. I recommend A: real code needs at most three runs, and depth 100 is a rare input that does not justify machinery (`sdd/policy.md`, *Special cases do not grow the source*).
3. **What a character is** (FMT-BREAK-078). Recommend the UTF-16 length, which `trivia-free.sh` counts too, and say so.
4. **Boundaries stated as lists.** FMT-BREAK-083's kept-on-one-line lists: state the cause (above). FMT-BREAK-086's list: its cause is "a construct the formatter lays out over several lines but does not wrap by length yet"; the list leaves out `or` / `and` patterns and property patterns, which matter once question 1 is answered with A. FMT-BREAK-084 and FMT-BREAK-085 are stated by their cause.

## Issue goals

- **"The cost stays linear in the line length"** — change to: linear for a list or a chain of any length, and one layout run per nesting level otherwise. The output of nested lists is itself quadratic. No visible output changes.
- **"The trivia-free measurement shows no … line over the limit where one of these break points exists"** — the report lists differing gaps, not long lines, so it cannot show this. Use the gap classes instead *(prototype)*: the failing `break-missing` gaps over both corpora go from 530 to 0 in `ParameterList`, from 1,862 to 272 in `ArgumentList`, and from 2,508 to 391 in `SimpleMemberAccessExpression`. The rest includes lines the maintainer's answers keep long. No visible output changes.
- **"Three break points"** — keep. Option B of the `orderby` question would add a fourth.
- Every other goal serves the purpose.

## Architecture findings

_None._ The wrap reads the phases' result and predicts nothing. FMT-BREAK-087 is decided where the line-break phase leaves the parameter list, and FMT-UNSUP-017 states why the precheck does not follow it.

## Follow-up candidates

- Only if the lead takes 1B: rewrite `src/` and `tests/` with the finished wrap after thoenissen/Reihitsu#2230, let the self-hosting row format at 150 again, and split the members that then exceed RH2008 and RH2111. Repository upkeep, so the filter does not apply.
