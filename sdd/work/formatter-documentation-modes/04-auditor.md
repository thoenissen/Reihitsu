Role: auditor
Commit: ff20f0f2f704cfd980e761119b6fbb218932dac0
Verdict: pass, text cleanup

## Scope
Full audit of thoenissen/Reihitsu#2436. Head `ff20f0f2f704cfd980e761119b6fbb218932dac0`, base `origin/main` `709b14e076960f998dba7cad44cf76334c65a308` (confirmed with `git ls-remote`, merged). The diff is what the handovers describe: `sdd/policy.md`, two `squad/` files, six formatter specs, and this run's folder.

`TEXT-ONLY PROOF: PASS — base=709b14e head=ff20f0f — 13 changed file(s) (13 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Check 1, the issue's requirements:

- One place states the modes: holds, `sdd/policy.md`, *Supported inputs*. `rg` over the process text, the specs, and `.claude` finds no second statement; the two `squad/` places point there.
- FC-040, the matrix axis, and the test implementer's instruction: hold, except the wording in finding 1.
- Formatter specs: hold. Every changed clause was read against its old text; each removed part decided or qualified only `None`. No heading or ID changed. `rg` finds no formatter clause left that treats `None` or an unparsed documentation comment as an input.
- A clause resting on a shared requirement: FMT-STRUCT-030 and FMT-PIPE-031 rest on SHARED-DOC-004, whose definition is unchanged. The analyzer and shared specs are unchanged, as the issue asks.

The new bullet's claims, checked:

- CLI, Playground, `Reihitsu.Tooling`: every parse of code they format or measure starts from default options and changes at most the language version (`FormatCommandHandler.cs:152`, `PipelineTraceCommand.cs:174`, `PlaygroundFormatter.cs:76`, `FixtureRunner.cs:208` and `:638`, `TriviaFreeCommand.cs:175`).
- `dotnet format` and `dotnet build`: run here with SDK 11.0.101 and a scratch analyzer that logs the mode. Without `GenerateDocumentationFile`: `dotnet format` `Parse`, `dotnet build` `None`. With it: `Diagnose` in both. This matches the bullet.
- `MSBuildWorkspace` and the IDE project system: not checked; the bullet itself says "read, not run".

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `squad/failure-classes.md`, FC-040 | – | – | PR-introduced | The retired row concludes "so both get the same syntax tree". That is not true: the CLI parses with no preprocessor symbols and its own language version (`FormatCommandHandler.cs:152`), a code fix with the project's options. For `#if X` in a project that defines `X`, the CLI's tree holds disabled text and the code fix's tree holds tokens; `DeclarationClosingBraceSemicolonAnotherBuildTests` and `EmptyTypeDeclarationAnotherBuildTests` test this case. Only the documentation mode makes no difference. A reader of the catalog could dismiss a real difference between the CLI and a code fix with this sentence | Limit the conclusion to the mode, for example "so the documentation mode makes no difference between them" |
| 2 | low | Comments that cite a removed clause (list below) | FC-031 | – | PR-introduced | The diff removes the `None` examples and sentences these comments cite, and one comment says a code fix can see that mode, which the new bullet denies | Correct the comments only: call each test a characterization of the mode `None`, which no known caller passes, and drop the spec citation. The tests and their names can stay |

Members of finding 2, under `tests/Reihitsu.Formatter.Test/` unless noted:

- `Regression/Structural/FieldDeclarationSplitTests.cs:698` — "the specification example: in the documentation mode None" (FMT-STRUCT-030); the example is gone.
- `Unit/ReihitsuFormatterSplitsFieldDeclarationTests.cs:276` — "the spec example in the documentation mode None" (FMT-PIPE-031); its result is gone.
- `Regression/LineBreaks/LeadingCommaDocumentationCommentTests.cs:320` — "the example of FMT-BREAK-038 for the documentation mode `None`"; gone.
- `Regression/LineBreaks/EmbeddedStatementLineBreakTests.cs:881` — "the FMT-BREAK-073 sentence ... with documentation comments not parsed"; gone.
- `Regression/LineBreaks/EmbeddedStatementLineBreakTests.cs:20` — parse options without documentation parsing, "as a code fix can see it"; contradicts `sdd/policy.md`, *Supported inputs*.
- `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/FieldDeclarationSplitTransform.cs:62-64` — cites FMT-STRUCT-030 for what happens in the mode `None`. It describes the code correctly; only the citation is stale.

Members that hold: `OrderByClauseLayoutTests.cs:520` (says the spec example does not show the mode), `TrailingCommaDocumentationCommentTests.cs:21` (its example is still in FMT-STRUCT-019), `TrailingCommaRemovalUtilities.cs:18`, and the tests that say "in every documentation mode" without citing a clause.

The lead's Decision 7 covers two of these tests and argues about renaming them. It names neither the other four places nor a correction of the comments alone.

Why text cleanup: finding 1 is Markdown, finding 2 is XML documentation comments on tests and one private method. Neither reaches compiled behavior, diagnostics, or rule metadata.

## Guard scope
_N/A — the diff changes no predicate, guard, or exemption in code (text-only proof above)._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which documentation modes the formatter's callers pass | `sdd/policy.md`, *Supported inputs*. Pointers: `squad/failure-classes.md` (FC-040), `squad/roles/test-implementer.md`. `scripts/README.md:139` states only what the fixture runner's project sets, and agrees | one owner |

## Assertion adequacy
_N/A — the diff adds or changes no test._

## Failure classes dismissed
- All classes of compiled behavior, every class matrix included — the diff changes no compiled file: `TEXT-ONLY PROOF: PASS — base=709b14e head=ff20f0f — 13 changed file(s) (13 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`.
- FC-031 — reached; finding 2.
- FC-037 — the shape is proven by the script, not by a `grep`.
- FC-040 — retired by the diff. What it covered in the modes that remain, a `/** */` comment on another token than a `/* */` comment, stays covered by the `/** */` member of *Trivia in a gap* and by the test implementer's instruction.
- FC-042 (spec clauses that only serve a refused shape) — the diff only removes clauses and adds none.

Other checks: scope holds (`scripts/lane-check.sh tooling`: confirmed; the spec files the issue does not name fall under its goal). No visible output is in question: no test's expected value and no rule page changes. No special case is added.

## Architecture findings
_None._

## Hints
- RH7101-006 (unchanged, kept by the issue) still requires the fix to split a declaration with a `///` or `/** */` comment in the mode `None`, and points to FMT-STRUCT-030 and FMT-PIPE-031, which no longer name the mode. The texts agree only when "documentation comment" excludes such a comment in that mode, as RH7101-006 itself says. No known caller reaches the case.

## Follow-up candidates
_None._
