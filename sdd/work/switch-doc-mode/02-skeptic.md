Role: skeptic
Commit: 23f1283
Verdict: do not make the change — no caller of the repository reaches the issue's case

`lead.md`, section 4, *Not reachable*, applies; it is not an escalation (`agent-filed`, no visible output in question). The spec text of 28d27b7 describes an input nobody passes and should be reverted.

## Premise

The behavior is real, the case is not reachable. With `DocumentationMode.None`, the formatter keeps `/** d */` on the label's line, as the issue and the spec diff say. But the issue leaves open "which parse options a code fix in the IDE or `dotnet format` gets", and the spec author did not check it. It decides the issue: `sdd/policy.md`, *Supported inputs*, treats "a caller reaches it" as a claim like any other.

| Caller | Mode it parses with | Evidence |
|---|---|---|
| CLI (`reihitsu-format`) | `Parse` | `FormatCommandHandler.cs:152`, `CSharpParseOptions.Default` |
| Playground | `Parse` | `PlaygroundFormatter.cs:76`, `ParseText(source)` |
| `scripts/apply-fix.sh`, trace, trivia-free measurement | `Parse` | `FixtureRunner.cs:208`, `PipelineTraceCommand.cs:174`, `TriviaFreeCommand.cs:175` |
| Code fix through `dotnet format` | `Parse` without `GenerateDocumentationFile`, `Diagnose` with it | run, below |
| Code fix through any `MSBuildWorkspace` host | never `None` | dotnet/roslyn `src/Workspaces/MSBuild/Core/MSBuild/MSBuildProjectLoader.Worker.cs`: `// Ensure that doc-comments are parsed`, `if (parseOptions.DocumentationMode == DocumentationMode.None) parseOptions = parseOptions.WithDocumentationMode(DocumentationMode.Parse)` |
| Code fix in an IDE on Roslyn's project system | never `None` | dotnet/roslyn `src/Workspaces/Core/Portable/Workspace/ProjectSystem/ProjectSystemProjectOptionsProcessor.cs`: `// Override the default documentation mode.`, `DocumentationPath != null ? DocumentationMode.Diagnose : DocumentationMode.Parse`; the legacy shim `CSharpProjectShim.OptionsProcessor.cs` does the same |
| `csc` (command-line build) | `None` without `/doc` | runs analyzers only; it applies no code fix and calls no formatter |

Run (SDK 11.0.101): a scratch analyzer that writes `Tree.Options.DocumentationMode` to a file, referenced as `<Analyzer>` by two projects that differ only in `GenerateDocumentationFile`:

| Command | property not set | `true` |
|---|---|---|
| `dotnet build` | `None` | `Diagnose` |
| `dotnet format analyzers --no-restore --severity info --diagnostics ZZ001 --verify-no-changes` | `Parse` | `Diagnose` |

Limits: the two Roslyn IDE files were read on `main` of dotnet/roslyn, not run; a closed host (Rider) could not be checked. No host that passes `None` to a code fix is known. The spec author's caller, the RH5205 fix "in a document parsed with `None`", is a document the scratch program built with that mode; only a direct construction produces it.

The `Why:` sentence added to FMT-BREAK-033 ("a code fix formats a document of the user's project as its host parsed it, and the C# command-line compiler parses with `None`") suggests a path that does not exist: the compiler that uses `None` never formats, and the hosts that format replace `None`.

`squad/deferred/foreign-line-break-inside-delimited-doc-comment.md` says the same: `None` reaches the analyzers in a build; the IDE parses documentation.

## Mechanism and candidates

_N/A._ (not a bug)

## Breaking inputs

None to cover: a case no caller reaches needs no test (`sdd/policy.md`, *Supported inputs*), and no test was written yet. Classes looked at: FC-040, FC-003, FC-004, FC-010.

`Parse` and `Diagnose`, the reachable modes, are already pinned in `SwitchSectionLineStartTests`: `CommentRunFromFirstDelimitedDocumentationCommentMovesWithLabel`, `CommentRunFromFirstDelimitedDocumentationCommentMovesWithFirstStatement`, `OrdinaryCommentStaysOnLabelLineWhileCommentsFromDocumentationCommentMove`; the multi-line comment in `SwitchSectionBehindMultiLineCommentTests`; the comment that ends the label's line in `InlineDocumentationCommentIndentationTests.KeepsCaseLabelColumnWithDelimitedDocumentationBehindIt`.

Check of the diff's statements all the same, 35 fixtures through `ReihitsuFormatter.FormatSyntaxTree` in a scratch program (no script formats with `None`), each in three modes, LF and CRLF, two passes: `Parse` equals `Diagnose` everywhere, every output is stable, no comment is lost. The outputs match the diff except for the points under *Internal choices*.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, code fixes, Fix All, `Reihitsu.Core`, analyzers, CLI, Playground, rule pages | not involved |
| `sdd/specs/formatter/line-breaks-statements.md` | must stay as on `main`: revert the spec part of 28d27b7 |
| Tests | not involved; none is written |

## Refuse option

Not implementing the issue: no production line, no test, and the spec diff (about 150 lines) is reverted. The alternative keeps four changed requirements and adds tests for a mode no caller uses.

Smaller option, if the lead wants a trace of the dependency: one sentence in FMT-BREAK-033 — "The formatter's callers parse documentation comments (`Parse` or `Diagnose`)" — without a MUST for `None`, examples, or tests. Not recommended; FMT-BREAK-033 already states the parser's behavior its callers get.

No unsupported shape: nothing is refused, no special case would be deleted.

## Output questions

_None._

## Internal choices

1. Revert the spec part of 28d27b7, or keep it as a description. Recommendation: revert; it states MUSTs for an unreachable input and a `Why:` that is misleading.
2. Only if the lead keeps the diff, these amendments:
   - FMT-BREAK-006: "behind the previous statement or an opening brace, FMT-DOC-001 puts it on a line of its own before this phase runs" is wrong for the opening brace (the clause is older than the diff). FMT-DOC-001 excludes that position, `IsMovableDelimitedDocumentation` returns `false` for it, and `scripts/trace.sh` on `{ /** x⏎y */ A(); }` shows the documentation phase changing nothing: the line-break phase moves the comment with the statement.
   - FMT-BREAK-033, bullet `None`: "trails the previous token when it starts on that token's line" is narrower than the cause. In `case 1: /** a⏎b */ /** c */ A();`, `/** c */` starts on another line and still trails the label. The cause: no line break outside a comment's text stands between the token and the comment.
   - FMT-BREAK-033 and FMT-BREAK-035: the new text says that a `/** */` comment moves with the token in `Parse`. That does not hold for a block that forms the section's body (first follow-up candidate).
   - `Why:` of FMT-BREAK-033: drop the sentence on the compiler, or say that hosts replace `None`.

## Issue goals

- "FMT-BREAK-033 states the dependency on the documentation mode": drop. The formatter's callers pass only `Parse` and `Diagnose`, which give the same output. No visible output changes.
- "the covering tests carry its tag" (one test with `None`, one with `Parse`): drop. `None` needs no test, `Parse` is pinned. No visible output changes.
- Purpose not met, so `Refs #1564`, with the callers above under `Review notes`.

## Architecture findings

_None._

## Follow-up candidates

1. **Formatter · line breaks - a `/** */` comment between a label and the block that forms the section's body.** Reached by the CLI. Damages no code; no hit in `src/`, Scruffy not searched; a rare shape, so for the deferred register. FMT-BREAK-035 says the comments in front of the first statement move with it and "this holds for every kind of statement", then leaves the block's braces to FMT-BREAK-008, which names no comment. The change doc *Every switch section, label, and first statement starts its own line* rejected leaving the comment on the label's line for a first statement, without showing a block. No test found.

   Input:

   ```csharp
   switch (x) { case 1: /** a */ { A(); } break; }
   ```

   Before (`main`), stable:

   ```csharp
   switch (x)
   {
       case 1: /** a */
           {
               A();
           }
           break;
   }
   ```

   After, A (recommended): unchanged. The braces stand on their own lines, as FMT-BREAK-008 demands, and the comment stays where it does for `switch (v) /** Doc */ {` (`MovesSwitchOpeningBraceBehindGluedDocumentationOntoOwnLine`).

   After, B (written from the requirement, not run): the comment moves with the block.

   ```csharp
   switch (x)
   {
       case 1:
           /** a */ {
               A();
           }
           break;
   }
   ```

2. **Sighting for `squad/deferred/line-start-token-behind-multi-line-comment-tail.md`**: the opening brace of a section's block. `case 5: /* a⏎b */ { A(); } break;` keeps `b */ {` on one line, against FMT-BREAK-006 (first statement of a switch section) and FMT-BREAK-008. Reached by the CLI; damages no code; no hit in `src/`, Scruffy not searched.
3. **Process/spec cleanup**: other formatter requirements also carry clauses for `None` (for example FMT-STRUCT-030 and `line-breaks-lists-expressions.md`), 45 formatter test files use `DocumentationMode.None`, and FC-040 says the CLI and a code fix can parse with different modes. By the evidence above, the formatter never gets `None`. Stating once, in `sdd/policy.md` under *Supported inputs* or in FMT-PIPE, which modes the formatter's callers pass would keep further issues of this kind from being filed. Analyzers do get `None`, in builds; their clauses stay.
