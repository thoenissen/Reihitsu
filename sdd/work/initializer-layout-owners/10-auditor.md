Role: auditor
Commit: 010742e1d5e34cc0cdbcf814771965455e978483
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

Evidence below comes from static tracing and from fixtures in the session scratchpad, outside the repository. Each fixture was formatted with a CLI built from the head and a CLI built from a temporary worktree of `origin/main` (removed afterwards), under LF and CRLF, with a second pass on the head output. `scripts/apply-fix.sh` ran the code-fix surface and `scripts/compile-fixture.sh` the compile checks. No file of the repository other than this handover was changed.

## thoenissen/Reihitsu#2023

### Scope

- Head `010742e1d5e34cc0cdbcf814771965455e978483` on `claude/dazzling-knuth-27moin`; base `origin/main` = `2857c2008c8e34ed450bd5358e9509e772325873`. Both were confirmed with `git fetch` and `git rev-parse`, and the base is an ancestor of the head, so it is merged.
- Full audit.
- The diff matches the handovers:
  - production: `LineBreakAssignmentRewriter`, `LineBreakInitializerRewriter`, `ObjectInitializerContributor`, and the RH5111 analyzer;
  - specs: FMT-BREAK-016/021, FMT-INDENT-023, RH5111, RH5304;
  - the RH5111 rule page and the change doc;
  - the tests that `06-test-implementer.md` lists.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs:281-287` (the closing-brace step of the `isAssignedInitializer` branch of `VisitInitializerExpression`) | FC-015, FC-016, FC-021, FC-004, FC-040 | – | PR-introduced | See *Finding 1* below. | See *Finding 1* below. |

#### Finding 1

**What goes wrong.** The assigned branch places the closing brace with a private step: `PrependEndOfLine` when `}` has no leading end-of-line. Every other initializer and every delimited list place theirs with `TokenGapNormalizer.NormalizeGapBeforeOwnedToken`, through the close part of `EnsureBraceOnOwnLine` or through `LayOutDelimiters`.

A `/** */` comment that stands on the line of the token in front of `}` is parsed as leading trivia of `}`. The private step inserts the line break in front of that comment, not in front of `}`, so:
- the comment moves off its line;
- FMT-BLANK-011 then puts a blank line above it;
- `}` stays behind the comment, not on a line of its own.

This breaks FMT-BREAK-001 ("insert the line break in front of the moved token, so a comment that trailed the previous token stays at the end of the previous line"), FMT-BREAK-003 (a comment behind an opening brace stays on the brace's line), and FMT-BREAK-021 (the closing brace starts its own line).

The output is stable on a second pass, so the helpers' idempotency checks do not catch it.

The run routes the empty initializer, the member-setting initializer, the dictionary initializer, and the index-target initializer through this branch. On `main` these went through `EnsureBraceOnOwnLine` and were laid out correctly, so for these kinds the defect is new.

**Counterexample** (CLI, LF and CRLF alike):

`var o = new D { Inner = { X = 1 /** d */ } };`

`main`:
```
Inner =
{
    X = 1 /** d */
}
```

Head:
```
Inner = {
            X = 1

        /** d */ }
```

**Failing members:**
- **member-setting:** `Inner = { X = 1 /** d */ }`, also with the brace written below the `=`, and behind a trailing comma (`X = 1, /** d */ }`);
- **empty:** `Items = { /** d */ }` gives `Items = {` ⏎ `/** d */ }`; `main` gave `{ /** d */` ⏎ `}`;
- **dictionary initializer:** `Headers = { ["a"] = "b" /** d */ }`;
- **index target:** `Map = { [0] = { X = 1 /** d */ } }`;
- **code-fix surface:** the same layout comes out of the RH5301 fix (`apply-fix.sh RH5301` on `new D⏎{⏎Inner = { X = 1 /** d */ }⏎}`), and so out of every fix that formats an enclosing node;
- **collection initializer, pre-existing:** `Items = { 1 /** d */ }` and `Items = { 1, /** d */ }` fail identically on `main` and on head. They are the same private step.

**Members that hold:**
- a `/* */` comment in the same place: it is trailing trivia of the token in front of `}`, so `X = 1 /* c */` ⏎ `}`;
- a `//` comment;
- a comment that starts the line of `}` (`X = 1⏎/* c */ }`): head and `main` agree, as for every initializer kind;
- the non-assigned paths with `/** d */` before `}`: `new List<int> { 1 /** d */ }` and a multi-line complex element `{ 1,⏎2 /** d */ }` give `… /** d */` ⏎ `}`.

**Documentation mode (FC-040).** The cell fails only where `/** */` is parsed as structured trivia, as the CLI parses it.

**Missing test.** No test covers this cell: the *Trivia in a gap* member `/** */` at the closing brace.

**Suggested change.**
- Place the assigned initializer's closing brace through the shared closing-delimiter step, `_gapNormalizer.NormalizeGapBeforeOwnedToken`, which `EnsureBraceOnOwnLine` and `LayOutDelimiters` already use, instead of the private `PrependEndOfLine`. This removes a second implementation of one decision and fixes the collection-kind members toward unchanged requirements.
- If that is not cheap, leave the construct as written for the class: a comment that the parser attaches to `}` on the line of the token in front of it.
- Either way, add a test for the `/** */` cell under LF and CRLF.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The `=`–`{` gap of an assigned initializer is joined (`NormalizeDelimitedValueAssignment`) | `node.Right is CollectionExpressionSyntax or InitializerExpressionSyntax`; the operator's trailing trivia (`HasTrailingEndOfLine`); it edits that trivia and the brace's leading trivia | RH5111's `equalsLine != valueStartLine`; `NormalizeAssignmentValuePlacement` excludes both kinds | Agree on parsed input: Roslyn puts the first end-of-line behind `=` into the operator's trailing trivia, so a brace on a later line implies `HasTrailingEndOfLine`. A comment, directive, or disabled text in the gap is refused before the phase runs (FMT-UNSUP-020) | ok |
| The brace stays where the assignment rewriter puts it (`IsAssignedInitializer`) | `node.Parent is AssignmentExpressionSyntax`, any kind; at the root, the kind-gated root fact | `NormalizeDelimitedValueAssignment` (`Right is InitializerExpressionSyntax`); `ObjectInitializerContributor` (`Parent: AssignmentExpressionSyntax`) | Agree inside the tree. At the root, only a collection initializer is recognized, but no caller passes an assigned initializer as root (skeptic 04; *Supported inputs*) | ok |
| The closing brace of an assigned initializer starts its line | the leading trivia of `}` (`HasLeadingEndOfLine`) | `NormalizeGapBeforeOwnedToken` for every other initializer and delimited list | Disagree when the parser attaches a `/** */` comment on the previous token's line to `}` | finding #1 |
| RH5111 reports a value below `=` (exemption removed) | `=` line against the line of the value's first token, every value kind | The formatter's join for every initializer kind | Agree: all 157 RH5xxx and RH6xxx rules swept over the head output; only RH5104 reports (the `{ // c` comment, also on `main`'s output) | ok |
| RH5111 fix withholding (`ContainsJoinBlockingTrivia`, unchanged) | any comment or directive inside the reported assignment | the join span of RH5111-005 | Wider than the join, as RH5111-005 states. Newly reached by member-setting initializers that hold a comment (hint 1) | ok per spec |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Join of the `=`–`{` gap of an assigned initializer | `rg "RemoveLeadingEndOfLineAndWhitespace\("` in `src/Reihitsu.Formatter`: `LineBreakAssignmentRewriter.NormalizeDelimitedValueAssignment` only for this gap. `NormalizeAssignmentValuePlacement` excludes initializers; the initializer rewriter's removal is deleted | one owner |
| "Initializer assigned inside an object initializer" | `LineBreakInitializerRewriter.IsAssignedInitializer`; `LineBreakAssignmentRewriter.NormalizeDelimitedValueAssignment`; `ObjectInitializerContributor.Contribute` (merged case); RH5111 analyzer (no exemption); `rg "CollectionInitializerExpression"` finds only the root-fact check `IsAssignedCollectionInitializer` and `ReihitsuFormatterHelpers:142` | consistent, all kind-independent except the root fact (no caller) |
| Closing brace of a multi-line initializer on its own line | `TokenGapNormalizer.NormalizeGapBeforeOwnedToken` (via `BracePlacer.EnsureBraceOnOwnLine`, `LayOutDelimiters`); `LineBreakTriviaUtilities.PrependEndOfLine` in the assigned branch of `VisitInitializerExpression` | two owners that disagree: finding #1 |
| Column of an assigned initializer's brace | `ObjectInitializerContributor`: the brace-anchored case only; the "brace starts its line → member column" branch is deleted (decision 11) | one owner; the deleted branch is unreachable (FMT-UNSUP-020, join) |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AssignedInitializerBraceJoinTests` (16 tests) | Exact output of the join for each kind, target, and parent, with brace on the line and below it, and across a blank line | Any column or line differing; a second pass changing it; a phase alone changing it; CRLF drift | `AssertRuleResult`: exact, second pass, phase stability, LF and CRLF | ok. The blank-line test is the one that tells the two former halves apart (skeptic 02). The three-level nesting test pins the one-pass convergence. Missing: the `/** */`-before-`}` cell (finding #1) |
| `…DirectiveInFrontOfTheBraceOfAMemberSettingInitializerIsUnsupported` | FMT-UNSUP-020 refuses a directive in the gap for an object initializer | The output changes, or the input is not refused | `AssertUnsupportedFor`: unchanged output, reason, location | ok |
| `AttachedPartLineStartTests.ElementAccessJoinsInEveryPosition` (changed) | `A = {` for an entry-setting initializer | old layout | `AssertRuleResult` | ok, covered by answer 1A |
| `RH5111…AssignedInitializerTests` (9 tests and the Fix All scenario) and `RH5111…AnalyzerTests.VerifyMemberSettingInitializerBelowTheEqualsSignIsReportedAndFixed` | Diagnostic locations for every kind and target; no diagnostic with the brace on the `=` line; fixed text; overlapping declarator and nested spans; no fix with a comment or `#pragma` in the gap | missing or extra diagnostic; different fixed text; a fix offered | `Verify` with markup; `VerifyCodeFixWithEndOfLine`; `VerifyNoCodeFixIsOffered`; `BatchCodeFixTestsBase` scenario | ok |
| `RH5111…FormatterTests.VerifyFormatterJoinsTheBraceOfAMemberSettingInitializerBelowTheEqualsSign` | Formatter output clears RH5111 | diagnostic after formatting | `VerifyFormatter` | ok |
| RH5301, RH5303, RH5304 `VerifyFixKeeps…OnItsEqualsLine` | The fix writes the new layout, node-level (RH5304 root = assignment) | `Inner =⏎{` in the fixed text | `Verify(source, fixed, …)` | ok |

### Failure classes dismissed

- **FC-001, FC-002:** each changed guard is in *Guard scope*; the only disagreement is finding #1, which is FC-015/FC-021.
- **FC-003:** both sides of each boundary are tested:
  - brace on the `=` line and below it, and behind a blank line;
  - an object creation behind the `=` (`Next = new D { … }`, not joined);
  - one element, several elements, and none.
- **FC-005, FC-019, FC-020:** a comment, directive, or disabled text in the `=`–`{` gap is refused by FMT-UNSUP-020. The precheck is unchanged, a directive test was added, and comment tests already existed. A `#pragma` and `#if` inside the initializer (not in the gap) were checked: the brace joins, and the output is stable.
- **FC-006, FC-018, FC-022 to FC-025, FC-036:** no token, literal, name, or syntax kind is rewritten.
- **FC-007, FC-008:** `apply-fix.sh RH5111` on `main`'s output of a 30-shape fixture (comment-holding shapes removed) converges under LF and CRLF (29 iterations, one diagnostic each). Its result equals the head CLI's output apart from the final newline. The overlapping-span and Fix All tests exist.
- **FC-009:** the RH5111 fix is withheld for comment-holding assignments by the unchanged `ContainsJoinBlockingTrivia`, so it never offers a no-op.
- **FC-010, FC-017:**
  - The CRLF output equals the LF output for every fixture.
  - A second head pass changes nothing.
  - On head, the three-level nesting converges in one pass; `main` needed three passes.
- **FC-011:** no loop was added.
- **FC-012:** the initializer rewriter no longer edits the brace's leading trivia, and the assignment rewriter is the only writer of the gap. No later rewriter splits it: `ArrayInitializerBraceLineBreakRewriter` is gated to array initializers, and the chain, ternary, list, and continuation rewriters left every fixture stable.
- **FC-013:** all 157 RH5xxx and RH6xxx rules were swept over the head-formatted 30-shape fixture. Only RH5104 reports, on `{ // c`, and it reports the same on `main`'s output.
- **FC-014:** no new rule.
- **FC-026:** tokens are re-selected from the current node by getters.
- **FC-027:** parents checked (`A2023` fixture, all stable):
  - field initializer, expression body, lambda body, argument;
  - collection-expression element, ternary branch, switch-expression arm;
  - anonymous-object member, `return`, a chain behind the creation;
  - a multi-line interpolation, `new()`;
  - nesting to three levels, and index targets nested in a dictionary.
- **FC-028:** the RH5111 fix (node-level, assignment or declarator) and whole-document formatting agree on the fixture. The RH5304 test covers the assignment root.
- **FC-029:** not applicable.
- **FC-030:** SHARED-FIX-006 is pinned by the RH5111-004 example test.
- **FC-031:** the summaries and comments match the code (see hint 2 for one imprecision).
- **FC-032:** the implementer's full analyzer run postdates the production change.
- **FC-033 to FC-035:** expected values come from the spec and change doc, and the tests were written before production changed.
- **FC-037:** not applicable.
- **FC-038 to FC-043:** no shape is declared, and the precheck is unchanged.
  - The deleted `ContainsUnjoinableTrivia` guard served only FMT-UNSUP-020's shape. A node-level input that holds part of the shape would be an initializer root, which no caller passes.
  - RH5111's `FindUnsupportedSyntax` is still asked about the context it formats.
- **FC-044:** nothing computed by the compiler is modelled.
- **Matrices:**
  - *Trivia in a gap*: the `=`–`{` gap is refused; at the closing brace see finding #1.
  - *Parents of the handled node*: as for FC-027 above.
  - *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*: no token is removed, no declaration is moved, and no node is built or picked.
  - *Tab width*: no column computation changed. The deleted contributor branch is unreachable.

### Architecture findings

`LineBreakInitializerRewriter.VisitInitializerExpression` owns "the closing brace of an initializer starts its own line" twice:
- in the assigned branch, through `LineBreakTriviaUtilities.PrependEndOfLine`;
- for every other initializer, through `TokenGapNormalizer.NormalizeGapBeforeOwnedToken` (`BracePlacer.EnsureBraceOnOwnLine`'s close part), which `LayOutDelimiters` also uses for every FMT-BREAK-022 construct.

The two disagree on `X = 1 /** d */ }` (finding #1). The run moved object-kind initializers from the second owner to the first. This is the class of both issues ("one owner per formatter decision"), in the component the run changes.

### Hints

1. **RH5111 now reports, without a fix, assignments that hold a comment.** A member-setting or empty initializer below its `=` that holds a comment anywhere inside is now reported by RH5111. The fix is withheld, because RH5111-005 withholds it for a comment anywhere inside the assignment, and the unchanged `ContainsJoinBlockingTrivia` implements that.
   - Reproduction: `main`'s CLI output of `Inner = { // c⏎X = 1 }` is `Inner =⏎{ // c⏎X = 1⏎}`. On it, `apply-fix.sh RH5111` gives `no-fix-offered`, while the head CLI joins it.
   - This is decided output (answer 2B plus unchanged RH5111-005), not a finding.
   - Previously formatted code with comments inside nested object initializers will show RH5111 in the IDE without a fix.
2. **`IsAssignedInitializer`'s summary overstates the root case.** Its summary says "whatever it holds", but for the formatting root it defers to the kind-gated root fact, so it holds only for a collection initializer there. No caller reaches the root case.
3. **Uncertain, pre-existing, on `main` and head alike:** a comment that starts the line of a closing brace keeps the brace behind it (`X = 1⏎/* c */ }`, also for a non-assigned `new D { X = 1⏎/* c */ }`). Whether FMT-BREAK-021 or a gluing rule decides this was not established.

### Follow-up candidates

- **RH5111 fix withholding is wider than the join it protects.** RH5111-005 and `ContainsJoinBlockingTrivia` withhold the fix for a comment or directive anywhere inside the reported assignment, although the fix joins only the target–`=`–value span. Structural cause: the guard inspects a wider span than the decision it protects. Changing it changes whether a fix is offered, so it would be an output question.

## thoenissen/Reihitsu#2025

### Scope

As for #2023; one shared diff in `LineBreakInitializerRewriter`.

### Findings

_None._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The property clause's opening brace goes on its own line | `keepOpenBraceInline == false`, and `SpansMultipleLines(clause braces)` evaluated after `LayOutDelimitedList` | `LayOutDelimitedList`'s own `SpansMultipleLines` check, after the separator collapse and before any line break is added | Agree: both run after the collapse, and the layout adds only line breaks, so the answer cannot flip | ok |
| A complex element initializer is laid out | `LayOutDelimitedList`: collapse, then multi-line check, then `Count > 1`, then first content and close | The old branch: the same checks, plus `EnsureBraceOnOwnLine` (open and close) before first content | Same output: `main` and head CLI agree on the 2025 fixture below. That fixture includes complex elements behind `/* c */`, `/** d */`, `// c`, a leading comma, a blank line, and `new()`, an empty complex element (`{⏎}`, CS1920), and the empty property clause behind `is`, `case`, and a switch-expression arm | ok |
| The parenthesized pattern is laid out | unchanged multi-line check; `LayOutDelimiters` | `LayOutDelimitedList` | same steps | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| First content and closing delimiter of an FMT-BREAK-022 construct | `rg "EnsureFirstContentOnNewLine\("` in `LineBreakInitializerRewriter`: `LayOutDelimiters` (all six constructs), plus the FMT-BREAK-021 paths (initializer, object creations, `with`, anonymous object), which are outside FMT-BREAK-022 | one owner for FMT-BREAK-022 |
| Line of a complex element's opening brace | the enclosing collection initializer's `EnsureElementsOnSeparateLines` and `EnsureFirstContentOnNewLine`; the inner `EnsureBraceOnOwnLine` is removed | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `PatternAndComplexElementLayoutTests` (9 tests) | Today's exact layout for: the one-subpattern and empty multi-line property clause behind `is`, `or`, and `case`; the nested parenthesized pattern; complex elements (close brace on the next line, one element, inside an assigned initializer, behind `/** d */`) | Any reordered step changing a line or column, under LF or CRLF, on either pass | `AssertRuleResult` | ok. The empty-clause tests pin the order change of decision 7 |

### Failure classes dismissed

- **FC-012:** the reorder of first content and close for an empty list was checked on the empty property clause (tests) and the empty complex element (fixture): the output is identical to `main`.
- **FC-015, FC-016:** the shared helpers are the subject of the change, and *Policy ownership* shows one owner.
- **FC-027:** nesting covered (nested parenthesized patterns, nested property clause, complex element in an assigned initializer).
- **FC-010, FC-017:** the 2025 fixture gives the same output under LF and CRLF, and `main` and head agree. A second head pass changes nothing.
- **FC-021:** complex elements led by `/* c */`, `/** d */`, and `// c`, a comment behind `{` in a property clause, and a comment between a type and `{` all give the same output as `main`.
- **FC-026:** tokens are re-selected from the current node.
- **FC-031:** the `LayOutDelimitedList` and `LayOutDelimiters` summaries and the `VisitInitializerExpression` remarks match.
- **Every other class:** as for #2023, since no syntax, trivia gap, precheck, or code fix is touched by this issue's part.

### Architecture findings

_None._ Decisions 5 and 6 remove the complex element's second owner and share the delimiter steps. See #2023 for the closing-brace owner of the assigned branch, which sits next to this helper.

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- Lane: `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`. Scope: no path outside the run's components, specs, rule page, change doc, and tests.
- Visible output (check 10):
  - Every changed or added expected value of the formatter, diagnostic, and code-fix tests is covered by the maintainer's answers B, 1A, 2B, 3A, and 4A (`00-lead.md`, *Maintainer answers*; change doc *Decisions*) or by unchanged requirements: FMT-BREAK-021, FMT-INDENT-023, FMT-UNSUP-020, RH5111-005.
  - The removed rule-page section is answer 2B.
- Source: no `TODO`, and no tracker number in an added line of `src/` or `tests/`.
- Special cases (check 11): the diff deletes the FC-042 guard and the unreachable contributor branch, and adds no special case. Nothing to report.
