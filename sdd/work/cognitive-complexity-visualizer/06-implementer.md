Role: implementer
Commit: 571178b (base of this stage; the production changes and this handover are the commit on top of it)
Verdict: test disputed

The feature is complete and checked on the published page in Chromium. 294 of the 302 Playground tests pass. The other 8 read the page before the count behind "Format" is done; with a wait in the test helper alone, all 302 pass (*Disputed tests or scope*, 1). No intended fix or suspected cause was handed to me.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs` | returns every increment with its token and nesting level instead of a sum; recursion is the call whose name comes first; can count named operators and calls as if they bound | PLAY-018, PLAY-024; RH2009-003 unchanged |
| `CognitiveComplexity`, `CognitiveComplexityIncrement`, `CognitiveComplexityJudgment` (new) | the result, one increment, and what RH2009 decides about a judged member (limit, above it, reported) | PLAY-018 to PLAY-020 |
| `RH2009…Analyzer.cs`, `AssemblyInfo.cs` | an internal constructor hands over every judged member; `HasJudgedPart` tells whether a node can be judged | PLAY-019 to PLAY-021 |
| `PlaygroundComplexityCounter`, `PlaygroundComplexity`, `PlaygroundComplexityNote` (new) | runs the RH2009 analyzer over the output in the page's compilation and writes the notes | PLAY-018 to PLAY-022 |
| `PlaygroundUnknownNames` (new) | decides whether an unknown name can change a total | PLAY-024 |
| `PlaygroundTypeInformation` (new), `Program.cs`, `Reihitsu.Playground.csproj` | the build packs the reference assemblies of the project's own targeting pack into `dotnet-types.zip`, a static file; the page downloads and unpacks it | PLAY-023 |
| `PlaygroundComplexityMargin` (new), `Home`, `app.css` | checkbox, margin, status line, download and count | PLAY-016, PLAY-017, PLAY-021, PLAY-023, PLAY-025 |
| `playground.md`, `RH2009.md`, `sdd/specs/README.md` | `Code owners` rows only | – |

Decision 5: one packed file. It is one request, needs no file list, and fails or succeeds as a whole.

## Policy owners

- `rg "CognitiveComplexityWalker.Compute|MemberKinds|TryGetInitializer|DefaultLimit = 15" src`: judged members, initializers, recursion, limit, and report have the one owner `RH2009…Analyzer` with `MemberBodyUtilities`, `ConfiguredLimitUtilities`, and the walker. The page runs that analyzer, so the compiler also decides about `[GeneratedCode]`; the page holds no copy.
- `rg "GetDocumentSkipReason|GetSyntaxErrors" src/Reihitsu.Playground`: whether the output is scored follows `PlaygroundFormatResult`, as the message box does.
- `rg "MemberBindingExpressionSyntax" src`: RH2006 and RH2007 have a name check of their own for one method name each; neither returns the token of any invocation, so `GetInvokedName` is new in the walker.

## Production diff size

`src`: 18 files changed, 1685 insertions(+), 110 deletions(-); without this stage, the run changed nothing there. Nine new types, three in `Reihitsu.Analyzer`, six in `Reihitsu.Playground`; `PlaygroundUnknownNames` is the largest file (546 lines with comments).

## Deleted special cases

_N/A._

## Tests run

| Command | Result |
|---|---|
| `--project playground --filter "FullyQualifiedName~Complexity"`, before the change | 123 failed of 123, as handed over |
| the same, Release, final code | 115 passed, 8 failed (below) |
| `--project playground`, Release, with a temporary wait in `ComplexityPage.Format`, reverted | 302 passed of 302; in Debug on earlier states also 302, three times in a row |
| `--project analyzer --filter "FullyQualifiedName~RH2009|FullyQualifiedName~RH2008"`, Release | 343 passed of 343 |
| `--project architecture`, Debug | 368 passed of 368 |

The Release builds of the Analyzer and the Playground have no warning.

## Checked in the browser

Published as `deploy-pages.yml` does, served statically with gzip under `/Reihitsu/`, headless Chromium through Playwright, 1280 x 900 unless stated.

| Point | Measured | Result |
|---|---|---|
| Margin width | pane 568 px: `Sum` 219 px (38 %), nothing cut; `GetCustomerOrdersByRegion: total 17, …` 226 px (39.9 %), cut with `…`. Phone, 390 px wide: 136 of 342 px (39.8 %) | holds |
| Each note beside its line | largest offset between a row and its line: 0 px in 5 codes, among them the 712 lines of the walker scrolled to the end, and a code with tabs, CJK characters, and emoji | holds |
| Cut note in full | pointed at, focused with Tab, and tapped (phone, touch): every character on top and inside the pane, on two lines; margin width unchanged | holds |
| Sideways scroll | code moved by 500 px (phone 778), the margin by 0; the arrow keys scroll the focused pane | holds |
| Clipboard | copy of the whole pane is exactly the code; Ctrl+A copies the page with the code and no note; a drag over the code that ends in the margin copies code only | holds |
| Production `HttpClient`, download under `/Reihitsu/`, trimmed page | works; 0 requests for the file before the tick, 1 after it, none later | holds |
| Loading line before the first count | visible in animation frames from about 60 ms on until the notes appear at about 1.3 s, without a frame between them; the same when the box is unticked during the download and ticked again later | holds |
| "Format" with the box ticked | output and notes change in the same frame | holds |
| Failed download (503, 404, connection cut in the middle, an HTML page instead of the file) | the line about the failure; the next tick loads it and shows the notes | holds |
| Page during the download | "Format" answers in about 0.2 s | holds |

**Sizes.** Published page, all `.gz` files: 12 640 629 bytes before, 12 876 965 after, so 236 KB more (0.2 MB was told). First tick: one request, 2 976 442 bytes (2.98 MB; 2.9 MB was told, 2.96 MB measured by the skeptic). A visit that never ticks the box downloads 10.84 MB (the skeptic measured 10.6 to 10.8 MB).

**Time.** The 712-line walker: "Format" 1.4 s unticked, 1.5 to 2.0 s ticked.

**Not checked:** Firefox and Safari (the stylesheet uses container query units and sets `-webkit-user-select`), a real phone, a real screen reader (the accessibility tree in Chromium holds every note in full, and the status element is always present), and the real GitHub Pages host.

## Disputed tests or scope

1. **Eight tests read the notes before they are counted.** `ComplexityCheckboxTests.NotesFollowTheOutputAndNotTheInput`, `ComplexityCompilationTests.OtherNamespacesNeedTheirDirective` (4), and `ComplexityJudgedCodeTests.SpecExampleCodeWithoutAJudgedMemberShowsTheLine` (3) press "Format" with the type information loaded and assert the new notes directly after `PlaygroundMarkup.Settle`, which waits only for work queued on the renderer's dispatcher. PLAY-021 and decision 3 make RH2009 and the compiler decide what is judged, and Roslyn runs an analyzer only asynchronously, on the thread pool (measured: the task is never complete when the call returns, also with `concurrentAnalysis: false`). The page therefore shows the old output and notes until the new ones are there, then both at once, as PLAY-017 asks.
   - No asserted output is wrong; only the wait is missing. Such a race can also hide in the other tests that press "Format" or tick after the download, such as `TypeInformationIsDownloadedOnceAtTheFirstTick`.
   - The wait I used to check, at the end of `ComplexityPage.Format`: `Page.WaitForState(() => Output == PlaygroundFormatter.Format(source).Text && (Line != LoadingLine || Site.IsIdle == false), _patience)`.
   - Passing them without it needs either a copy of the compiler's rule for generated code in the page (FC-044) or a blocking wait that never runs in a browser. I built neither.
2. **The line about unknown types shows for flags of an undeclared enum**, `(kind & Kind.A) != 0` with `Kind` in another file. PLAY-024 read literally asks for it: a declaration of `Kind` could convert to `bool`. The shape is common, and in practice the total never differs, which is what the requirement's reason wants to avoid. `(order.Flags & 4) != 0` shows no line, as answered. The lead decides whether this goes to the maintainer.
3. An operator on an unknown type is assumed to be the one of `bool`, never a user-defined one, as the `Same` example of PLAY-024 does.
4. Not decided by the spec: a static member cannot be reached through a value of an unknown type, so no line; inside a `struct`, the line shows.
5. Every line with notes is a stop in the tab order, because only the browser knows which notes are cut off: 87 stops for the 712-line walker.
6. Scope: `Reihitsu.Analyzer` exposes its internals to `Reihitsu.Playground`; no new package, no new public member of a shipped package. The Playground gained the public types `PlaygroundComplexityMargin` (a component has to be public) and `PlaygroundComplexityNote`.

## Architecture findings

_None_ in the code; item 1 names the copy that the eight tests would otherwise ask for.

## Follow-up candidates

_None._
