# Run graph additions: 1.12.0 (milestone 21)

Read-only plan, written 2026-12-30 against `origin/main` at `b6708279` (RH5305, RH5306, #2540). No open PR. It extends `plan-1.12.0.md` (against `c2cfb76f`) with the eight issues the maintainer moved into 1.12.0 and the four Backlog candidates. Every body and comment of the twelve was read.

Registry = `AnalyzerResources.resx`, `CodeFixResources.resx` + `CodeFixResources.cs`, `.editorconfig`, `sdd/specs/README.md`, package `README.MD`, `Reihitsu.sln`. "OQ" = output question; `cond.` = only on one reading.

**Unplanned:** milestone 21 also holds **#2544** (new Design rule: unit tests should not use the system temporary directory; filed 2026-12-30 10:21, not in the maintainer's list). It is a registry run (new rule, no fix). This repository's own tests call `Path.GetTempPath` in 8 files (`TemporaryDirectoryFixture` ×2, `FixtureDirectory`, SelfHosting/Tooling tests), so the own-code trial reports them. It is placed at the end of the chain below as a tentative slot; the coordinator decides whether it stays.

## 1. Issues

| Issue | Lane | File set (short, on `b6708279`) | Registries? | OQ? |
|---|---|---|---|---|
| #2541 | behavior-change (new rule) | new RH5xxx analyzer+fix+spec+page+tests (extern alias directive on a line of its own); `RH5114.md` non-goal ("the line start of an extern alias directive … another construct (P11)"); `documentation/rules/RH5114.md` cond.; FMT-BREAK-064 *Why* in `formatter/line-breaks-declarations.md` cond. | **yes** | **yes** (2: brace boundary, comment) |
| #2542 | behavior-change | `TargetAttributePlacementAnalyzerBase`, `TargetAttributePlacementCodeFixProviderBase` (shared by RH5501–RH5530); specs+pages+tests of RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, RH5530; `shared/attribute-targets.md` (next to SHARED-ATTR-031, which #2251 added); FMT-BREAK-027 *Why* in `formatter/line-breaks-attributes-accessors.md` ("they compare each list's closing bracket with …") cond.; `BlankLineCodeFixUtilities` / `AttributeTargetUtilities` cond. | no (titles are generic) | **yes** (1, plus the token set and RH5527) |
| #2543 | behavior-change (formatter + new rules) | `formatter/blank-lines.md` FMT-BLANK-021 (leaves extern alias and file attribute list gaps undecided), FMT-BLANK-023/024 + new requirement(s); `BlankLineMemberSpacingRewriter.cs`, `BlankLineEditor.cs`; formatter tests (`HeaderBlankLineTests`, `HeaderGapDirectiveBlankLineTests`, `MemberBlankLineTests`); new RH50xx rule(s)+fixes+specs+pages; OQ3: `RH5501.md`/`RH5503.md`, `shared/attribute-targets.md` SHARED-ATTR-031 fix text (premise of closed #726) cond.; change doc | **yes** | **yes** (3) |
| #2484 | behavior-change | `Core/CognitiveComplexityWalker.cs`, `CognitiveComplexityJudgment.cs`, `RH2009…Analyzer.cs`; `analyzer/RH2009.md` + change doc; `documentation/cognitive-complexity.md`, `documentation/rules/RH2009.md`; `Reihitsu.Playground/PlaygroundUnknownNames.cs`, `PlaygroundTypeInformation.cs` (cond.: `[GeneratedCode]`), `PlaygroundComplexityCounter.cs`, `Reihitsu.Playground.csproj`; `playground/playground.md` PLAY-022–024; `shared/configured-limits.md` cond. (names RH2009 once). Its blocker PR #2481 is merged. | no | **yes** (2 counting questions + `[GeneratedCode]` in the Playground) |
| #2446 | behavior-change (new rule) | new RH2xxx analyzer (no fix), spec, page, tests; `Data/ConfigurationCategoryDesign.cs`, `ConfigurationManager.cs` (new `design` setting); `shared/configured-limits.md`; `shared/line-count.md` SHARED-LINES-003 cond. (test detection) | **yes** | **yes** (default limit, setting name — triage comment) |
| #2412 | behavior-change (formatter) | `StructuralTransformPhase` brace rewriter (today if/else only, FMT-STRUCT-001); `formatter/structural-transforms.md` FMT-STRUCT-001–003 (+ new requirement); `formatter/line-breaks-statements.md` FMT-BREAK-073/074 (layout stays for bodies left unbraced); `formatter-architecture.md` StructuralTransformPhase row cond.; OQ2: `shared/statement-braces.md` SHARED-BRACE-001, `analyzer/RH5405.md` (+RH5406/RH5407) cond.; formatter tests; analyzer tests whose expected output is formatter output and holds an unbraced loop/`using`/`lock`/`fixed`/`do` body (scan of `tests/Reihitsu.Analyzer.Test`): `RH5403…AnalyzerTests` (3), `RH5403…HeaderTests` (1), `RH5205…AnalyzerTests` (2), and the formatter-silence tests `RH5204…FormatterTests` (5), `RH5027…FormatterTests` (4), `RH5004/RH5011/RH5026/RH5030…FormatterTests` (2 each) | cond. (only if OQ2 picks a new rule) | **yes** (3 open points) |
| #2362 | behavior-change (formatter) | `formatter/blank-lines.md` FMT-BLANK-022 + change doc; `BlankLineMemberSpacingRewriter.cs`; `FieldGroupBlankLineTests`, `MemberBlankLineTests`; cond. `RH5020…FormatterTests`, `RH8303…FormatterTests` (they cite FMT-BLANK-022) | no | **yes** (the whole change is an idea to evaluate; may end with "keep") |
| #2026 | behavior-change (new rule) | new RH2xxx analyzer (no fix), spec, page, tests (extension blocks exclusive). Maintainer decided option A (new rule, every other member reported, no fix); the spec settles location and exemptions | **yes** | cond. (exemptions, if any, are output) |
| #2493 *(Backlog candidate)* | tooling | `scripts/apply-fix.sh`, `scripts/apply-fix/apply-fix.cs`; `src/Reihitsu.Tooling` `CodeFixRunCommand`, `FixtureRunner`; `scripts/README.md` cond. | no | no |
| #2254 *(Backlog candidate)* | bug-fix (stated) | `shared/code-fixes.md` (new requirement); the code-fix test bases (`AnalyzerTestsBase{…}`, `BatchCodeFixTestsBase`, `SingleCodeFixTestsBase`) with a by-cause elastic-trivia check over **every** fix's output; `AttributeTargetUtilities.MergeAttributeListGroup`, `AttributeListMergeSeparators` (RH5502–RH5531 merge fixes); RH3005 fix. Fixes the check fails: unknowable before it runs | no | no (outputs stay) |
| #2074 *(Backlog candidate)* | bug-fix | formatter part **settled by #2506** (merged 2026-12-27; FMT-UNSUP-026 refuses code on a multi-line comment's closing line; PR review notes: "settles #1864 and the formatter part of #2074 … the question how the member code fixes treat a sibling behind such a comment remains"). Remaining: `BlankLineCodeFixUtilities` (`SharesLineWithSiblingMember`), `GetOnlyMemberExpressionBodyCodeFixProviderBase` (`SharesLineWithSiblingMemberAcrossComment`, SHARED-GETONLY-008 in `shared/get-only-expression-bodies.md`), RH3209/RH3210 fixes, RH7101-004, `shared/comment-placement.md` SHARED-COMMENT-012 cond. — for the fix paths that do not go through the formatter (formatter-delegating fixes are no longer offered on the shape) | no | **yes** (readings (i)/(ii) for the fix side) |
| #1864 *(Backlog candidate)* | bug-fix | **premise gone**: its required output is a formatter line break behind `*/`; since #2506 the formatter refuses every such input (FMT-UNSUP-026, SHARED-COMMENT-012 now: "no requirement of the formatter decides where such a token goes"), and the formatter-delegating RH5302/RH5308 fixes are withheld there. Remaining at most: RH5302/RH5308/RH5203 analyzer behavior on that shape (SHARED-COMMENT-012 second bullet already decides it) | no | its FMT-BREAK-037 question is moot (formatter refuses) |

### Shared links between the new issues

- **#2541 ↔ #2543:** both are about header elements. #2543 OQ2 decides whether an extern alias directive forms its own block (blank line behind it); its new gap rules judge directives that start their own line, which #2541 decides for extern aliases. Shared registries. #2541 goes first.
- **#2542 ↔ #2543:** `shared/attribute-targets.md` (SHARED-ATTR-031 fix text; #2543 OQ3 changes the premise of #726 that RH5501/RH5503 fixes write no blank line) cond.; the #2542 fix output (`using System;⏎[Obsolete]⏎class C`) is the input #2543's blank-line rules judge. #2542 goes first.
- **#2362 ↔ #2543:** `formatter/blank-lines.md` and `BlankLineMemberSpacingRewriter.cs` (FMT-BLANK-021/022/023/024 all live there). Serialized; #2362 (non-registry) first.
- **#2542 ↔ #2254:** `AttributeTargetUtilities` (used by `TargetAttributePlacementAnalyzerBase`; #2254 edits its merge path) cond.
- **#2542 ↔ #2074:** `BlankLineCodeFixUtilities` (used by `TargetAttributePlacementCodeFixProviderBase`) cond.
- **#2446 ↔ #2544:** test-code detection (SHARED-LINES-003, `shared/line-count.md`) cond.; both registry, so serial anyway.
- **#2484 ↔ #2446:** `shared/configured-limits.md` only cond.; no concrete shared file.

### #2412 and the code fixes that follow it

The node-level entry points (`FormatNode`, `FormatNodeInDocumentAsync`) run the whole pipeline, structural transforms included, so every code fix that delegates layout to the formatter braces an unbraced loop body inside the node it formats once #2412 lands. Formatter-delegating fixes on `b6708279`: RH2001, RH3004, RH3202, RH3203, RH3208, RH5110, RH5111, RH5113, RH5205, RH5206, RH5207, RH5301, RH5302, RH5401, RH5403 (via `ConstructPartsCodeFixUtilities`), RH5404, RH5408, RH5417, RH5419, RH7101, and the bases `ExpressionBodyToBlock…`, `GetOnlyMemberExpressionBody…`, `EmptyTypeDeclaration…`, `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync`. Of their tests, only RH5403's and RH5205's expected outputs hold an unbraced loop body today (scan above). Of the open runs, those fixes belong to #2233 (RH5403 widening; its new rule's fix targets the FMT-BREAK-073 layout), #1930 (RH5302), #1271 (RH5301), #2064 (RH5404, RH5110), #1637 (RH5110).

**Logical link #2412 → #2233:** #2233's new rule reports an embedded statement on its owner's header line, with the FMT-BREAK-073 layout as the fix target, and its issue states "the rule still has to work for a body that is not braced"; once #2412 braces those bodies, the formatter output the rule must not report (and a formatter-delegating fix's result) becomes a block. #2412 OQ2 (should a rule report the bodies the formatter now braces: RH5405's scope, SHARED-BRACE-001) overlaps #2233's open point (does the rule also cover `if`/`else` bodies, which RH5405–RH5407 report) and #2233 item 3 (RH5405–RH5407). Shared files: `line-breaks-statements.md` FMT-BREAK-073, `shared/statement-braces.md` cond., RH5405 spec/tests cond., RH5403 tests. So #2412 precedes #2233, and through `line-breaks-statements.md` also #1560; `structural-transforms.md` (FMT-STRUCT-031, cond.) makes it a predecessor of #2064 too.

## 2. Runs (all open 1.12.0 runs)

Registry runs are marked **R**; their chain order is a priority, not an edge: when a registry run merges, start the first later one whose other predecessors have merged. Candidates are marked *(cand.)*.

| Run | Issues | R | Predecessors (reason) |
|---|---|---|---|
| A1 | #2145 #2144 | R1 | — (#2252/#2251, #2449, #1272 merged) |
| A2 | #2412 | cond. | — |
| A3 | #2542 | | — |
| A4 | #2362 | | — |
| A5 | #2484 | | — |
| A6 | #2541 | R2 | A1 (registries) |
| A7 | #2446 | R3 | A6 (registries) |
| A8 | #2543 | R4 | A7 (registries); A6 (extern alias line start, OQ2 boundary); A3 (`shared/attribute-targets.md` cond., the input its rules judge); A4 (`blank-lines.md`, `BlankLineMemberSpacingRewriter.cs`) |
| A9 | #1827 #1739 | R5 | A8 (registries); A1 (`RH5102.md`, `line-breaks-joins.md`, `line-breaks-lists-expressions.md`) |
| A10 | #2001 | R6 | A9 (registries, `line-breaks-lists-expressions.md`) |
| A11 | #1271 #2052 | R7 | A10 (registries cond., `RH5303.md`, `line-breaks-lists-expressions.md` FMT-BREAK-021) |
| A12 | #1930 | R8 | A11 (registries, `line-breaks-lists-expressions.md` FMT-BREAK-017) |
| A13 | #2233 | R9 | A12 (registries); A2 (logical link above; `line-breaks-statements.md`, `statement-braces.md`/RH5405 cond., RH5403 tests) |
| A14 | #1560 | R10 | A13 (registries, `RH5103.md`, `line-breaks-statements.md`); A2 (`line-breaks-statements.md`) |
| A15 | #2359 | R11 | A14 (registries) |
| A16 | #1159 | R12 | A15 (registries); A9/A12 (`line-breaks-lists-expressions.md` FMT-BREAK-012, `RH5102.md`) |
| A17 | #2064 | R13 | A16 (registries); A2 (`structural-transforms.md` FMT-STRUCT-031 cond.) |
| A18 | #1637 #1638 | R14 | A17 (registries, `RH5110.md`); A15 (`horizontal-spacing.md`) |
| A19 | #2026 | R15 | A18 (registries) |
| A20 | #2544 *(not in the maintainer's list)* | R16 | A19 (registries); A7 (SHARED-LINES-003 cond.) |
| B1 | #2493 *(cand.)* | | — |
| B2 | #2074 #1864 *(cand.)* | | A3 (`BlankLineCodeFixUtilities` cond.); not open together with A8, A14, A17 (`BlankLineCodeFixUtilities` cond. through their fixes). #1864 likely ends at the skeptic (premise gone) |
| B3 | #2254 *(cand.)* | | every run that adds or changes a code fix — in practice all of A1–A20 and B2; alone, last (file set over every fix). Its own triage named #2253 (closed) and the `code-fixes.md` runs |

Grouping: #2074 #1864 stay one run (the old plan's P33, same SHARED-COMMENT-012 question; #1572 is closed by #2506). All other new issues are singletons: no two share a mechanism (header line start, attribute placement base, header blank lines, field groups, bracing, complexity count, data-row limit, extension blocks).

## 3. Start-now set

- `/squad #2145 #2144` (the only registry run)
- `/squad #2412`
- `/squad #2542`
- `/squad #2362`
- `/squad #2484`
- *(cand.)* `/squad #2493`

Pairwise check (no shared file except `sdd/specs/requirement-ids.txt`): A1 = new rules, `RH5206.md`/`RH5106.md`/`RH5102.md`, `line-breaks-lists-expressions.md` FMT-BREAK-060, `line-breaks-joins.md` FMT-BREAK-059, registries. A2 = structural phase, `structural-transforms.md`, `line-breaks-statements.md`, `statement-braces.md`/RH5405 cond., RH5403/RH5205/blank-line FormatterTests. A3 = placement bases, RH5505–RH5530, `attribute-targets.md`, `line-breaks-attributes-accessors.md` cond. A4 = `blank-lines.md` FMT-BLANK-022, `BlankLineMemberSpacingRewriter.cs`, field-group tests. A5 = RH2009 / Playground. B1 = `scripts/`, `Reihitsu.Tooling`. Disjoint. Checks at the claim: A2 and A4 are both formatter runs; A4 must not need `formatter-architecture.md` (its BlankLinePhase row names no field group today), and A2 must not need a new registry entry (OQ2 → new rule) while A1 is open — if it does, its rule part waits for the registry slot.

## 4. Size estimate

- Runs: 15 registry runs (11 old + #2541, #2446, #2543, #2026) + 4 non-registry (#2412, #2542, #2362, #2484) = **19 runs** committed; **20** with #2544; **23** with the three Backlog runs.
- Longest serial path: the registry chain, **15 runs** (16 with #2544); with #2254 behind it, **16** (17). #2412, #2542, #2362, #2484, #2493 and #2074 #1864 run beside the chain and add nothing unless one outlasts the chain runs before its successor (#2412 has eight chain runs before #2233; #2542/#2362 three before #2543).
- Not counted, possible at the release check (`coordinator.md` §6: a rule with a default limit is tried on this repository's own code): #2446 with limit 10 hits about 140 test methods here (issue's own count) — split them or set a repository limit in `reihitsu.json`; #2484 can raise or lower RH2009 totals of the repository's members; #2544 hits 8 test files. A split of 140 test methods is a repository-wide run whose file set is unknowable — alone, +1 on the serial path.

## 5. Backlog candidates — facts

**#2493 (apply-fix memory)**
- For: tooling — *Follow-up filter* exempts "process, tooling, and script follow-ups", so it is no rare case; triage 2026-12-25: "a maintenance run of its own; it can start any time". No shared file with any run, no OQ: start-now, off the critical path. The agents' own sweeps (one OOM-killed run observed) are what every squad run does.
- Against: no user-visible change in the release; cause not looked for, so the size is open; *Done when* allows a doc-only outcome (`scripts/README.md` states the memory).

**#2254 (no elastic trivia in fix output)**
- For: not a rare shape (a cross-fix check, cause-based); no OQ, outputs stay; 1.12.0 adds about 15 new rules with fixes, each a chance to build tokens with `SyntaxFactory`; its own prerequisite #2253 is closed.
- Against: maintainer's triage (2026-12-12): "a new general check over all code fixes that may fail other fixes and trigger follow-ups" — the placement rule takes an issue into the active milestone only when it "will not trigger further follow-ups"; its file set is every code fix and unknowable until the check runs → alone and last, **+1 on the serial path**, behind all 20 runs; findings it raises in new fixes land in the release window.

**#2074 + #1864 (code behind a multi-line comment's closing line)**
- For: both were parked by the maintainer as rare cases (2026-12-08); since then #2506 (FMT-UNSUP-026) settled #1864 and the formatter part of #2074 (stated in PR #2506's review notes), so #1864 needs at most a premise check and close, and #2074 shrinks to the non-formatter member-fix paths (`BlankLineCodeFixUtilities`, SHARED-GETONLY-008, RH3209/RH3210, RH7101-004). Shares no file with the start-now set; runs beside the chain.
- Against: rare by *Follow-up filter*: no corpus file named, and PR #2506 states neither `src/` nor `thoenissen/Scruffy` holds the shape; no damage (code stays where it is); `squad/deferred/README.md`: rare shapes belong in the deferred register, and the milestone Backlog "takes no new rare case" (they are old, not new). #2074 still carries an OQ (readings (i)/(ii)); both issue texts are stale since #2506 (no comment records it), so the run starts with a premise correction; conditional overlap with #2542/#2543/#1560/#2064 through `BlankLineCodeFixUtilities`.
