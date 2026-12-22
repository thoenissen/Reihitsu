Role: auditor
Commit: 78457df3f4c4ada3e77b38f0ea78a91ba077968f
Verdict: findings

The launch prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `78457df3f4c4ada3e77b38f0ea78a91ba077968f` against `origin/main` at `709b14e076960f998dba7cad44cf76334c65a308`: `git ls-remote` gives that SHA, it is an ancestor of the head, and the checkout is the head. The diff is what the handovers describe. `scripts/lane-check.sh bug-fix`: confirmed.

The production change is clean; both findings are in the new test code.

Probes were run in a throwaway worktree outside the repository, since removed. They added rows to the two data-driven tests:

- Live side, 15 rows, none reported: `init` accessor, generic call in a lambda, in a local function, and in an iterator of a generic method, `in`/`ref`/`out` parameters (also generic), nested generic arguments with a tuple and a delegate, nested type, async method, nullable generic parameter, event, operators with an indexer, local functions of one name, query clause, delegate creation.
- Dead side, 5 rows, exactly the dead members reported: chains through a generic lambda, an async method, a local function, and a nested type, and a member only `nameof` names.
- Fields, 2 rows: finding #2.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.ArchitectureTests/General/UnusedCoreMembersTests.cs`, `Compile`, lines 212-214 | FC-015 | – | PR-introduced | The method builds its own host reference set from `TRUSTED_PLATFORM_ASSEMBLIES`. `Reihitsu.Formatter.Test.Helpers.HostMetadataReferences` is public, its documentation says ad-hoc compilations use it, this project references it, and `Analyzer/CodeFixMaximumLineLengthTests.cs` (line 357) of the same project already calls it. The copy differs without a stated reason: it keeps only `System.*` files, and it reads every file again for each of the 60 compilations of the class, where the helper reads them once per test host. The deferred register already tracks this duplication as a cleanup with three places; this is a fourth. The difference is not needed: with the copy replaced by `HostMetadataReferences.Create()`, all 32 tests of the class passed | Use `HostMetadataReferences.Create()` and delete the local set |
| 2 | low | `tests/Reihitsu.ArchitectureTests/Helpers/UnusedMemberScan.cs`, class summary (lines 14-30) and summary of `IsOwnInitialization` | FC-002 | – | PR-introduced | The summary lists what is reported although a caller may exist, and leaves out one case; it does not list what is missed. (a) A non-private field that only a constructor, a static constructor, or a field initializer of its own type reads is reported: with `public static readonly int A = 1; public static readonly int B = A + 1;` and a caller of `B`, `A` is reported although `B` needs it, and the failure message says to remove it. (b) A non-private field that other code only writes counts as used: `public static int A;` with the caller `Library.A = 1` is not reported. `Reihitsu.Core` has neither case today, so no result is wrong; only the statement is incomplete. Members that hold: a field read by a method, a field only its own initializer or constructor sets, and every property case, because accessors tell a read from a write | State both cases in the class summary. For (a), the remedy is to make the field private |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which nodes form links (`FluentChain.Collect`) | Every spine node; an attached part adds nothing | `ContinuesChain`, `IsChainNode`, `GetLinkOperatorTokens` | Same node kinds as before. The removed `ElementBindingExpressionSyntax` case only added an attached part. Walking a `!` receiver itself reaches the same operand through the null-forgiving case, with the same `pendingConditional`; the `!` of `!.` and `!?.` still comes from `GetLinkOperatorTokens` | ok |
| Whether a reorder changes behavior (`ChangesMemberOrder`) | Unchanged | `RegionBlockLayout`, `TypeMemberOrderingCodeFixProviderBase` | Both callers pass a non-null symbol. The two symbol checks have no side effect and now run only when a layout field changes its order; the disjunction is the same | ok |
| Member kinds the check reports | Methods, constructors, accessors, non-literal fields that are not private | `Assemblies.Implementation`, pinned by `AssembliesTests` | Constants and enum members excluded with a reason | ok, except the statement in finding #2 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Links of a chain | `FluentChain.Collect`, the only `new FluentChainLink(` in `src/` | one owner |
| Tokens of a link operator | `FluentChain.GetLinkOperatorTokens` | one owner |
| Member order as behavior | `OrderingDeclarationUtilities.ChangesMemberOrder` | one owner; two private overloads fewer |
| Gaps of attached parts | `AttachedPartGapUtilities` | unchanged; the removed model owned no decision |
| Host reference set in tests | `HostMetadataReferences`, `RewriteBindingUtilitiesTests`, `FixtureRunner`, and now `UnusedCoreMembersTests` | finding #1 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EveryCoreMemberHasAProductionCaller` | No non-private Core member without a live production caller | A name in the list; it was red with seven names before the removal | `UnusedMemberScan` | ok |
| `CoreMembersAreReportedWithoutTheirCallers` | The scan sees Core, and callers keep members alive | A live Core member missing from the list when the callers are absent | same | ok; closes the vacuous pass |
| `MemberWithoutLiveCallerIsReported` | Exactly the dead members are reported | Any missing or extra name | exact ordered list | ok |
| `UsedMemberIsNotReported` | Nothing live is reported | Any name | empty list | ok; the probes above found no further failing reference kind |
| Four `FluentChainTests` | Links and their operators | A link for an attached part, or another operator text | exact name and token lists | ok; the dropped assertions read only removed data |
| Four `ChangesMemberOrderReturns...` | SHARED-ORDER-007 | The opposite result | `GetTypeSymbol`, a class without layout, so only the initializer decision answers | ok; same inputs and results through the method the code fixes call |
| `DiagnosticLookupFindsContainingTypeAndMember` | The live lookup finds type and member | Another node | `AreSame` | ok |

No test of a visible surface changes its expected value (check 10).

## Failure classes dismissed

- FC-001, FC-003, FC-016, FC-044: no predicate is narrowed (*Guard scope*); no other dead member is left, as the check itself shows; no guard models a computed result.
- FC-004, FC-005, FC-019 to FC-021: no rewrite, gap, or trivia handling changes; link tokens are the same.
- FC-006, FC-018, FC-022 to FC-030, FC-036, FC-045: no rewrite, code fix, literal handling, or type reading changes.
- FC-007 to FC-009: fix availability depends on `ChangesMemberOrder`, whose result is the same.
- FC-010 to FC-014: chain anchors and prefixes are computed from the same links, so formatter and analyzer output stay the same.
- FC-017: *Assertion adequacy*.
- FC-031: the summaries of `Collect`, `GetConditionalTokens`, both `ChangesMemberOrder` overloads, and the renamed tests describe the new code. Finding #2 is an incomplete statement, not an outdated one.
- FC-032: the build and focused results in the handovers were taken after the production change; the merge of `main` brought only Markdown.
- FC-033 to FC-035: the reproduction runs on the repository itself, and its expected value is an empty list.
- FC-037: the diff is not text only and does not claim to be.
- FC-038 to FC-043: no unsupported shape is declared or checked differently.
- FC-046: no new walk. `Collect` needs the same two frames per `!.` link as before, one frame less per plain member access, and at most one frame more for a `!?.` receiver at the end of a spine; a run of `!?.` links nests on the right side, so this does not add up. The stack check runs on every level.

## Architecture findings

_None._ Finding #1 is a private copy of a shared helper with a local remedy: delete the copy.

## Hints

_None._

## Follow-up candidates

_None._
