Role: auditor
Commit: 59d5656c65253f73a491695b90c84a590548f846
Verdict: findings

## Scope

Full audit of `origin/main...59d5656c`; base `487bdf74d1a9c8d5ae7716af2b7ea3f3f0f7954c`, read with `git ls-remote`, is merged. The checkout moved to `31eb67c5` during the audit; that commit adds only `09-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Method: static tracing, plus a throwaway runner outside the repository that loaded the Release code-fix assemblies of `origin/main` and of the head and, for a fixture, ran the analyzer, every single fix, one Fix All (document scope), and the single fixes one after another from the top. LF and CRLF, C# preview.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs`, `SplitReportedLists` | FC-009, FC-007 | – | PR-introduced | The split fix is offered for a list on a statement and changes nothing (details below). SHARED-FIX-005 and SHARED-FIX-002 are broken; `origin/main` split these lists. | Replace the reported list nodes of the owner, as `main` did with `ReplaceNode(list, createdLists)`, instead of going through `GetAttributeLists`/`WithAttributeLists`; or withhold the fix when `GetAttributeLists(owner)` does not hold the list. Add a test. |
| 2 | medium | same file, `CreateSplitSeparator`; summary of `ApplyCodeFixesAsync` | FC-008, FC-031 | – | same requirement | Fix All of the split rules gives another result than the single fixes when a reported list starts on a line that begins inside an earlier split list (details below). The new summary states the opposite: "a list behind a split list on its line gets the same indentation in front of it as that line had". The text equals that of `origin/main`, so the PR does not worsen it, but it rewrote this Fix All to meet SHARED-FIX-002 (decision 5) and newly reaches the shape with `param:` and `typevar:` lists. | Take the indentation from the line on which the earlier split list starts when the reported list's line begins inside that list; correct the summary; add a test. |
| 3 | medium | same file, `GetFixAllProvider` | none in the catalog; a changed visible output | – | undecided output | The 16 shape rules lose the Fix All scopes *containing member* and *containing type*. Measured with `GetSupportedFixAllScopes()`: `WellKnownFixAllProviders.BatchFixer` gives Document, Project, Solution, ContainingMember, ContainingType; `FixAllProvider.Create(fixAllAsync)`, which `CreateFixAllProvider` calls, gives Document, Project, Solution. Neither the change doc nor `00-lead.md` (decisions 5 and 12) names it, and SHARED-FIX-002 decides only document, project, and solution. | Keep the scopes: Roslyn has an overload `FixAllProvider.Create(fixAllAsync, ImmutableArray<FixAllScope>)`. That leaves the output as on `main`, so there is nothing to ask. Dropping them is an output question. |

**Finding 1.** The diagnostic comes from the specifier alone, so a list on any statement is in scope. `AttributeTargetUtilities.GetAttributeLists` returns no list for a statement other than a local function, and `WithAttributeLists` returns the owner unchanged.

```csharp
class C
{
    void M()
    {
        [field: A, B]
        int x = 1;
    }
}
```

`scripts/apply-fix.sh RH5518`: `0 fixed, 2 no-progress`, exit code 1 (LF and CRLF). `origin/main` writes `[field: A]` and `[field: B]` on two lines. The input parses without a syntax error and does not compile (CS7014), so it reaches the fix in an editor, for example while a member is typed or moved into a method body.

| Axis | Members that fail | Members that hold |
|---|---|---|
| Rule and specifier, one single fix and Fix All each | RH5502 `assembly:`, RH5514 `method:`, RH5516 `property:`, RH5518 `field:`, RH5520 `event:`, RH5528 `return:` (run); RH5504 `module:` (same path, not run) | the merge rules RH5524 and RH5529: no list on a statement resolves to their target; `param:`, `typevar:`, and no specifier on a statement: no rule reports them |
| Owner | local declaration, expression statement, `if`, block, `return`, also as a top-level statement (run); every other `StatementSyntax` by the same path | type, member, enum member, accessor, local function, parameter, type parameter, compilation unit: `GetAttributeLists` covers them |

**Finding 2.** Compiles; RH5531, one Fix All:

```csharp
    int P
    {
        [A,
            B] [param: A, B] get => _v;
    }
```

```csharp
// Fix All                          // the single fixes, one after another
        [A]                                 [A]
        [B] [param: A]                      [B] [param: A]
            [param: B] get => _v;           [param: B] get => _v;
```

| Members that fail | Members that hold |
|---|---|
| second list on the same owner (RH5514, RH5528, RH5531); on the next member of the line, `[A,⏎     B] void M1() { } [D, A] void M2() { }` (RH5514), and on the next type (RH5506); a chain of three lists (RH5514); an earlier list that is multi-line through an attribute argument, `[A(⏎       ), B] [A, D]` (RH5514). The other split rules share the code | the earlier list on one line; the earlier list multi-line with one attribute, so not reported; the earlier list withheld for a comment; the merge rules, all tried shapes |

No comment, directive, or code is lost, and nothing stays reported.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Accessor list stays on the declaration's line | `IsAttributeListOnInlineAutoPropertyAccessor`: the declaration without its lists and what follows the accessor list; every accessor's body; comments and directives in the accessor list | formatter: `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective`, the same helper | agrees; a declaration wrapped in front of its accessor list differs as SHARED-ATTR-006 states | ok |
| RH5530/RH5531 scope, analyzer against code fix | `IsAttributeListInScope`, called by both | – | one method | ok |
| Split or merge | `ResolveListShapeMode`, called by both | formatter: `AttributeTargetFormattingShared.ResolveListShapeMode` and the accessor-list layout | formatter output of all fixtures is stable and clean, except a list with a comment between its attributes on a multi-line accessor, as for every declaration (SHARED-ATTR-019) | ok |
| Lists of one merge | `GetMergeGroup`: every list with the same named target | formatter: `AttributeListShapeUtilities`, `HaveSameTarget` | agrees; dropping the scope filter changes nothing, because the same named target on one owner means the same scope | ok |
| `param:`/`typevar:` resolution | `TryResolveLayoutTarget`: node kind of the parent | formatter `UsesParameterLayout`; RH5523, RH5524, RH5529 | declarations still give the declaration layout; lambdas are excluded by `IsLambdaAttributeList` on both sides | ok |
| Which owners the split rewrites | `GetAttributeLists(owner)`: seven owner kinds | `IsAttributeListInScope`: any parent, by the specifier | **does not agree for statements** | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Lists a rule checks; required shape; placement; merge group | `AttributeTargetRuleAnalyzerBase`, `TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase`, with overrides in RH5513, RH5514, RH5530, RH5531; the code-fix bases only call them | one owner each |
| Layout target of a list | `AttributeTargetUtilities.TryResolveLayoutTarget`, read by the analyzer base and the formatter | one owner |
| Inline auto-property exemption | `IsAttributeListOnInlineAutoPropertyAccessor`; `IsAttributeListOnSingleLinePropertyAccessor` has no reference left | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule`, 22 classes | SHARED-ATTR-028 for every owner kind, and silence elsewhere | a missing or an extra diagnostic | `Verify`; `MarkedFor` fails when the rule marks nothing | adequate |
| RH5530 Fix All, exemption, both-accessor, `param:` setter, and bodyless-event tests | RH5530-001, -004, SHARED-ATTR-006 on both sides of the boundary | verdict or text differs, under LF or CRLF | one Fix All iteration; exact text | adequate |
| RH5531 without-code-fix, every-target, no-common-target, outside-inline, `param:` setter, and bodyless-event tests | RH5531-001, -002, -005, -006 | verdict, offered fix, or text differs | `VerifyNoCodeFixIsOffered`; one Fix All iteration | adequate |
| RH5524, RH5529, RH5531 Fix All merges with alternating targets | SHARED-FIX-002, SHARED-ATTR-018 | a second iteration, or another text | one Fix All iteration, LF and CRLF | adequate |
| RH5505, RH5517, RH5513, RH5514 `param:` tests; three formatter tests | FC-026, SHARED-ATTR-005, -019, -029, SHARED-DIAG-010 | text or verdict differs | one-iteration helper; `VerifyFormatter` | adequate |
| Fix All of the split, rewritten by this change | equals the single fixes; an offered fix changes the document | findings 1 and 2 | none on a statement or behind a multi-line list | missing, part of findings 1 and 2 |

Every changed expected value is decided: SHARED-ATTR-028, RH5530, and RH5531 by answers 2A, 3A, and 4A and the recorded answered patterns (decisions 2, 3, 6), the alternating merges by the unchanged SHARED-FIX-002. The RH5530 and RH5531 pages follow 2A and 3A.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016 — tables above; the boundary is pinned on both sides for a body, a comment, and the wrapped declaration.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the guards are unchanged and read before the pass; probed with comments between, inside, and behind lists, `#if` in an accessor list, documentation comments, and two groups of which one is withheld. Nothing lost.
- FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 — no expression, literal, name, or type is read or rewritten.
- FC-010, FC-011, FC-012, FC-028, FC-030 — the formatter changes one comment; both fix bases still edit only the lists and their gaps.
- FC-013, FC-014 — formatter output of four fixtures over all owner kinds and accessor forms, analyzed by RH5501 to RH5531: only the list with a comment inside stays reported, as for methods.
- FC-017, FC-032 to FC-035 — outputs derive from the specs; the Release build is of the audited code.
- FC-026, FC-027 — identical lists, nested local functions, and members sharing a line: Fix All equals the single fixes apart from finding 2. RH5530 leaves the list of a second property on the same line reported; RH5527 does the same (answer 2A).
- FC-037 — no text-only claim. FC-038 to FC-043 — no unsupported shape is touched.
- FC-044 — no guard models a computed result.
- FC-046 — the pass itself took 0.72 s for 4,000 merges and 1.25 s for 4,000 splits. The merge total grows about fourfold for a doubled document before and after (2,000 to 4,000 merges: 24 to 89 s and 14 to 55 s on `main`, 27 to 112 s on the head, on a loaded machine), nearly all of it in Roslyn's formatting of the elastic trivia the merge writes. RH5531 merges and many lists on one parameter are faster than on `main`.

Matrices: *Trivia in a gap*, *Parents of the handled node* (finding 1), *Documentation-comment ownership*, and *Cost on the analyzer path* were walked; *Both sides of a removed token* holds, because `MergeAttributeListGroup` is unchanged; the others do not apply.

## Architecture findings

_None._ Finding 1 is one wrong use of a helper, not a decision with two owners. The scope check that stood in three copies has one owner now.

## Hints

- The merge writes elastic commas, whose formatting by Roslyn is nearly the whole cost of a Fix All on thousands of merges. The merge already has a mode without elastic trivia (`AttributeListMergeSeparators.SpacedBehindList`). Confirmed as the cost; whether switching keeps the output was not tried.

## Follow-up candidates

_None._
