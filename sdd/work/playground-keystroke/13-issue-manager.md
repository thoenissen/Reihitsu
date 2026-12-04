Role: issue manager
Commit: d9463f63
Verdict: nothing to file

GitHub was not reachable: no `mcp__github__*` tool was available to this agent, and `gh` fails with an invalid `GH_TOKEN`. No duplicate search was possible and no issue was created or changed. Candidates 1 and 3 name one concern (the cost of a single key at 1000 lines, profile first) and are merged into one draft; the lead files drafts A and B once the tool is reachable.

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| 1 + 3: single-key cost stays linear; browser layout/paint share | not filed: GitHub unreachable; draft A, duplicate search still due | none | agent-filed, maintenance | #1950 (sub-issue) |
| 2: Format blocks the page for 2.5-2.8 s at 1000 lines | not filed: GitHub unreachable; draft B, duplicate search still due | none | agent-filed, maintenance | #1950 (sub-issue) |

Reachability: both cases occur through the Playground page itself (paste about 1000 lines, type, press Format), which is the repository's own caller.

## Draft A

Title: Playground: a keystroke in a 1000-line input costs time that does not grow with the text
Lane: bug-fix

## What and why
Every `input` event in the Playground runs work proportional to the whole input text. Measured with a Release publish in headless Chrome (synthetic `input` event, one character inserted in a line comment, timed to the next frame): median about 19, 37, and 115 ms per key at 300, 1000, and 3000 lines. A CPU profile of 20 keys at 3000 lines showed about 75% WebAssembly (.NET), about 4% `blazor.js`, under 1% GC. Whole-text steps visible in the code per key: the scalar common-suffix scan in `GetChange`, the full copy of the category list (`ClassifyChanged` / `AddPreviousCategories`), the two `Sum` passes and list rebuild in `RenderChangedLines`, one keyed element per line emitted by `CreateContent`, and the whole bound value marshalled both ways. A second measurement suggests browser layout and paint of the line-per-element copy may be a large share of the 37 ms at 1000 lines; the .NET-only cost of a key in a back-to-back burst was about 10-35 ms. Profile first (.NET steps against browser layout/paint) and change only the step that dominates. No output may change.

## Files or areas
- `src/Reihitsu.Playground/` highlighting (`PlaygroundHighlighter`) and the input copy render (`Pages/Home.razor`)

## Done when
A recorded before/after browser measurement at 1000 and 3000 lines shows a lower per-key time with identical page output for the same inputs, and the profile that chose the step is stated in the pull request.

Labels: agent-filed, maintenance. Parent: #1950.

## Draft B

Title: Playground: Format keeps the page responsive on a 1000-line input
Lane: bug-fix

## What and why
Pressing Format on a 1000-line input blocks the page for 2.5-2.8 s, and for 7.3 s at 3000 lines (Release publish, headless Chrome, one sandbox; absolute numbers vary by machine). The page does not respond meanwhile. No requirement covers latency. Measure where the time goes (formatter, analysis, render) before choosing a change.

## Files or areas
- `src/Reihitsu.Playground/Pages/Home.razor.cs` (`FormatInput`)

## Done when
A recorded before/after measurement shows a shorter blocked time at 1000 lines, with identical output for the same inputs.

Labels: agent-filed, maintenance. Parent: #1950.
