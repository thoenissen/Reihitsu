Role: auditor
Commit: bdec9aaa894612885db43c5838740744900eb86a
Verdict: #973: pass, text cleanup; #1298: pass (no change in this round); #1300: pass (no change in this round); #1350: pass (no change in this round); #1452: pass (no change in this round)

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#973

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | The head is now `HasChainHeadType`: own type `string`, or the converted type of the outermost parenthesized form is `string`. Every member that #1 listed holds on this head (harness, `scratchpad/aud14/a.cs`, and the new tests). A `dynamic` chain converted to `string` by an assignment, a property assignment, a `return`, an expression body, a field initializer, `yield return`, a lambda body, an array initializer, or parentheses is reported whole. A `dynamic` chain with a leading `string` sub-chain (`t`, `u`) is reported once, on the whole chain. Both sides of the head condition are now tested (FC-003). The user-defined member falls under decision 4 and is recorded in the change doc's Decisions. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `sdd/changes/2026-11/rh1003-non-string-addition-one-part.md`: line 1 (title), line 11 (What, bullet 1), line 12 (What, bullet 2), and line 239 (*A requirement of its own*). `sdd/specs/analyzer/RH1003.md` line 148 (the RH1003-005 heading) | FC-031 (stale text, documentation) | – | PR-introduced | The repair amended RH1003-001 and RH1003-005 so that a nested `dynamic` addition is flattened like a `string` addition, and only an addition that is "neither `string` nor `dynamic`" is one part. Five places still state the pre-repair rule, which now contradicts the requirement body and the change doc's own bullet at line 14. Line 11 says RH1003-001 "now flattens only the nested additions whose type is `string`". Line 12 says RH1003-005 makes any nested addition "whose own type is not `string`" one part. Line 239 says RH1003-001 "only narrows its flattening to `string` additions". The change-doc title and the RH1003-005 heading say "an addition whose type is not `string`" is one part. A reader who goes by these lines would count `x + d` in `string v = x + d + "b"` as one part, but the spec example reports `v`. Text only: this cannot reach compiled behavior, diagnostics, or rule metadata (the rule page and the resx are untouched, and `requirement-ids.txt` holds only IDs). | Restate the five places as "an addition whose type is neither `string` nor `dynamic`" and "flattens the nested `string` and `dynamic` additions", or point them to RH1003-005 for the `dynamic` exception. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Chain head (`HasChainHeadType`) | The own type of the addition, then `ConvertedType` of `GetOutermostParenthesizedExpression(addition)` | `main`'s head check (`ConvertedType ?? Type` of the addition itself) for the non-`string` side, and the 2A own-type side | For a non-`string` own type, the condition is `main`'s, read through the parentheses. On every context I constructed (assignment, property assignment, `return`, expression body, conditional branch, `switch` arm, `??` operand, interpolation hole, dynamically bound call argument, `checked(...)`, cast, subtraction in the chain), this head and `main` agree, apart from the classes decided by answer 4 and decision 8. An `int` or `char` addition never has the converted type `string`, so the second branch admits no new built-in member. Only a user type with an implicit conversion reaches it (decision 4). | ok |
| Addition flattened into an enclosing chain (`IsFlattenedIntoEnclosingChain`: the direct enclosing `AddExpression` through parentheses, the child flattenable, the encloser `IsPartOfChain`) | The direct parent addition, and recursively upward while each step is flattenable | `EnumerateChainSegments` / `EnumerateOperandSegments`: from the head, split its own operands, then flatten parentheses and `IsFlattenableAddition` below | Agree, by induction in both directions. A suppressed addition lies on a path of flattenable additions up to a non-flattened `HasChainHeadType` addition, and the segment walk from that head reaches it. A descendant the walk flattens has an encloser that is the head or is itself flattened, so it is suppressed. Confirmed on fixtures: `p`, `o1`, `o2` (sub-chains under a non-head `dynamic` stay heads of their own); `u`, `a6`, `a11` (one diagnostic each); `a14` (`checked(...)` breaks the chain on both sides) | ok |
| Nested addition is one part (`IsFlattenableAddition`) | `AddExpression` kind, own type `string` or `TypeKind.Dynamic` | RH1003-005 ("neither `string` nor `dynamic`"). Both forms are taken through the same operand walk: `d + (x + y)` (tested) and `x + y + d` (constructed: not reported, while `main` reports it) | agree | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Chain head type; flattenable addition | `rg -n "TypeKind.Dynamic\|SpecialType.System_String" src/Reihitsu.Analyzer`, scoped to RH1003: `HasChainHeadType` and `IsFlattenableAddition` only. The old `IsStringExpression` and `IsNestedInsideLargerStringConcatenationChain` are gone (`rg` finds no hit) | single owner per decision. The two are different decisions (head vs flatten), and they share the own-type read |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecExampleOfDynamicChainConvertedToStringIsReported` | Own type not `string`, converted to `string`: the whole chain is reported once | Missing diagnostic, a sub-chain span, or an extra diagnostic | `Verify` + `Diagnostics(id, message, 6)`, positional `{\|#n:…\|}` (exact span and count) | adequate |
| `VerifySpecExampleOfDynamicChainNotConvertedToStringIsNotReported` | Converted to `dynamic`/`object`, or under a cast: not a head; `p`'s sub-chain is its own head | Any diagnostic on `q`/`o`/`c`, or none on `p`'s sub-chain | same | adequate (the other side of the head condition, FC-003) |
| `VerifyStringSubChainOfDynamicChainUsedAsStringIsReportedOnce` | RH1003-003 under a `dynamic` addition (decision 8) | A second diagnostic on `"a" + name + "b"` | same | adequate |
| `VerifyDynamicChainConvertedToStringIsReportedInEveryParent` | The parent axis of the second head condition (FC-027) | A missing diagnostic in one parent | same | adequate |
| `VerifyTwoPartDynamicConcatenationConvertedToStringIsIgnored` | The three-part threshold under the new head condition | Any diagnostic | `Verify`, no diagnostics | adequate |
| `VerifySpecExampleOfIntegerAdditionInDynamicChainIsOnePart` | An `int` addition stays one part inside a `dynamic` chain (answer 4) | A diagnostic on `w`, or none on `z` | positional | adequate. The unparenthesized `x + y + d` is not pinned for the `dynamic` chain, but it takes the same operand walk as the pinned `x + y + "a"` (see Hints) |

### Failure classes dismissed
Same surface as the first audit: one analyzer, no code fix, no formatter. The dismissals of `08-auditor.md` for #973 hold byte for byte for FC-004 to FC-014, FC-018 to FC-026, FC-028 to FC-030, FC-032 to FC-043. Re-checked for the repair:
- FC-001 / FC-002: see Guard scope. "Implicitly" is an explicit condition, because an explicit cast is its own node.
- FC-003: both sides of the head condition and of the flattening are tested.
- FC-015: single owner per decision.
- FC-016: the sibling shapes of #1 (every parent, the leading `string` sub-chain, nested `dynamic` additions) are covered.
- FC-027: the parent axis is covered by `VerifyDynamicChainConvertedToStringIsReportedInEveryParent` and the fixtures.
- FC-031: every changed method summary describes the new code (`EnumerateChainSegments`, `EnumerateOperandSegments`, `GetOutermostParenthesizedExpression`, `GetEnclosingAddition`, `IsFlattenedIntoEnclosingChain`, `IsPartOfChain`, `HasChainHeadType`, `IsFlattenableAddition`). The stale text is in documentation only (#2).
- FC-035: the expected values come from the spec and answers 3 and 4, and the test implementer checked them against `main` (10-test-implementer).
- FC-044: types and conversions are read from the semantic model, not modelled.

### Architecture findings
_None._

### Hints
- **Evaluation order in `IsPartOfChain`.** `IsPartOfChain` evaluates `IsFlattenedIntoEnclosingChain` before `HasChainHeadType`, so every addition of a `string` chain walks the chain up to its top before the first `HasChainHeadType` check. That is O(n²) `GetTypeInfo` calls for a chain of n parts, where 7d61cac made one parent check per node. Both predicates are pure, so swapping the operands gives the same result and stops at the first `string`-typed encloser. The cost is the same order as the existing nested-iterator segment walk, so this is not a finding.
- **Unparenthesized `int` addition in a `dynamic` chain.** `string a1 = x + y + d;` (`x`, `y` `int`) is not reported on this head, while `main` reports it. RH1003-005 ("with or without parentheses") decides it under answer 4, and the change doc shows only the parenthesized `w`. The analyzer behaves correctly here: this is a coverage note, not a defect.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1298

No change in this round. The repair diff touches none of its files. `08-auditor.md` stands.

## thoenissen/Reihitsu#1300

No change in this round. The repair diff touches none of its files. `08-auditor.md` stands.

## thoenissen/Reihitsu#1350

No change in this round. The repair diff touches none of its files. `08-auditor.md` stands.

## thoenissen/Reihitsu#1452

No change in this round. The repair diff touches none of its files. `08-auditor.md` stands.

## Whole run

### Scope
- Head `bdec9aaa894612885db43c5838740744900eb86a` is checked out, and the tree is clean. `origin/main` is `af11578c40985d76222a1bfc99dedb4eb8c5c6b7`, as in the prompt, and it is an ancestor of the head.
- This is a repair delta against `7d61cacff4da82fc6d9f84f9553cd46a1a159c99`: `git diff 7d61cac HEAD -- . ':(exclude)sdd/work'`. It has four files: the RH1003 change doc, the RH1003 spec, the RH1003 analyzer (+118/-36), and the RH1003 tests (+169). This matches 09 to 13. The scope did not grow beyond RH1003, so it gets no full audit.
- `scripts/lane-check.sh behavior-change`: confirmed.

### Checks
- Check 9, scope: no edit outside RH1003.
- Check 10, visible output: every expected value added in the round is covered. Answer 3 (B) covers `s`, `t`, `v`, `return`, `N`, the every-parent cells, the two-part side, `p`/`q`/`o`. Decision 8 covers `u` (one diagnostic). Decision 9 covers the cast. Answer 4 (A) covers `w`/`z`.
- Check 11: the second head branch serves `dynamic`, which answer 3 decides. Its reach to user types is a side effect, not a special case.
- Check 8: no `TODO` and no tracker reference in the added source or test lines (`git diff 7d61cac HEAD -- src tests | grep -nE '^\+.*(TODO|#[0-9]{2,})'`: no hit).

### How the evidence was gathered
- I statically traced the changed analyzer in full.
- I ran the fixture `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/aud14/a.cs` (23 constructed shapes; no compiler error reported) through the run's harness. `scratchpad/harness` ran it on this head, and `scratchpad/harness-main` on the `main` worktree at af11578.
- The two outputs differ only on `x + y + d` (answer 4 class) and on the second diagnostic on `"c" + name + "e"` in `a11` (decision 8 class).
- I re-ran no repository test. I relied on the implementer's run (RH1003: 27 passed) and the cleaner's run (Release build with 0 warnings, RH1003: 27 passed).
