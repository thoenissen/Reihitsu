Role: skeptic
Commit: e3d7cd4
Verdict: #2077: proceed (goals changed: two probes are stale, the class is wider); #2092: proceed (the prescribed narrow fix leaves a failing cell); #2093: proceed (code part only if it deletes code)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issues carry prescribed directions ("Possible directions" in #2077, "Exact narrow fix" in #2092, the code deletion in #2093). All three issues are `agent-filed`, so I treated those directions as proposals. The triage comments say "decided by the maintainer", but they carry the agent footer, so they are agent text (`sdd/policy.md`, *Issue intake*).

**How I measured.** Every timing below is the wall-clock time of `scripts/apply-fix.sh --diagnostics-only RH3002 <dir>`, run from the repository at e3d7cd4 over one generated fixture `f.cs`. Each figure covers both line endings, so the analyzer runs twice, and it includes about 3.0–3.5 s of tool start-up: a 10-statement fixture took 3.5 s, and fixtures without pairs took 3.2–4.1 s. "Net" means the total minus the matching no-pair control, or minus about 3.4 s where no control was run. The diagnostic counts are totals over both endings. The fixtures were generated in `/tmp` and are deleted. Each shape is quoted below as a template with its repeat count `N`. Only the repeated part varies, and the rest of the file is exactly as shown.

## thoenissen/Reihitsu#2077

### Premise

Real. The caller is the analyzer itself: every compilation that references the package runs it, in the IDE and in the build. `DiagnosticAnalyzerBase.cs:118` sets `GeneratedCodeAnalysisFlags.None`, so files recognized as generated are skipped. That weakens the issue's "generated code" severity argument. The results are correct, and only time is at issue.

Mechanism A, the parse check, reproduces on every axis I tried:

| Fixture (template) | N | Total (s) | Diagnostics |
|---|---|---|---|
| `stmts`: `class C { void M(int a) { int s;` + N × `s = (a);` + `} }` | 500 / 1000 / 2000 | 5.1 / 9.7 / 21.6 | 1000 / 2000 / 4000 |
| `members`: `class C {` + N lines `int M<i>(int a) { return (a) + 1; }` + `}` | 1000 / 2000 / 4000 | 5.9 / 10.1 / 32.6 | 2000 / 4000 / 8000 |
| `classes`: the same members, 10 per class, N/10 classes | 2000 / 4000 | 5.3 / 6.8 | 4000 / 8000 |
| `types`: N lines `class C<i> { int M(int a) { return (a) + 1; } }` | 2000 / 4000 | 7.4 / 21.9 | 4000 / 8000 |
| `args`: `void F(params int[] x) { }  void M(int a) { F(` N × `(a)` comma-separated `); }` | 500 / 1000 / 2000 | 5.9 / 14.4 / 43.5 | 1000 / 2000 / 4000 |
| `argsnt`: as `args` with `(a + 1)` | 1000 / 2000 | 14.0 / 41.8 | 2000 / 4000 |
| `pluspairs`: `void M(int a) { var s = ` N × `(a)` joined by ` + ` `; }` | 500 / 1000 / 2000 | 5.5 / 11.0 / 30.6 | 1000 / 2000 / 4000 |
| `ltparse`: `dynamic M(dynamic a) { var s = ` N × `a` joined by ` < ` `; return s; }` | 5000 / 10000 | 4.4 / 6.8 | 0 |
| `ltparsepair`: the same with `return (s);` | 5000 / 10000 | 12.4 / 43.0 | 2 / 2 |

The cost grows with the list that holds the pairs: statements in the block, members in the type, types in the compilation unit, and arguments in the list. It also grows with expression depth. `classes` grows linearly, which separates "the file" from "the lists on the path": the issue comment's claim "cost grows with the file" is not exact. `ltparsepair` refutes the issue's claim that one pair "costs as much as Roslyn's parse of the rewritten text". Parsing and analyzing the same member without the pair takes 0.9 / 3.3 s net, while the single pair adds 8 / 36 s and grows quadratically with the size of the member.

Mechanism B, the operand-span scan, reproduces, **but not on the issue's probes**. Commit f96d023 (#2084, 2026-12-05) came after the issue was filed on 2026-12-04. Since then, the between-operators check decides every pair between a `<` and a later joining `>` before the guards run, so those pairs never reach `GetJoiningOperatorPositions`:

| Fixture (template) | N | Total (s) | Diagnostics |
|---|---|---|---|
| `ltchain` (issue probe): `void M(dynamic a, dynamic b) { var s = ` N × `(a)` joined by ` < ` ` > (b); }` | 1500 / 3000 / 6000 | 3.5 / 4.1 / 4.1 | 2 (`(b)`) |
| `newarr` (issue probe): `var s = new[] { ` N × `(a) < b` `, a > (b) };` (dynamic `a`, `b`) | 3000 / 6000 | 3.6 / 3.9 | 2 |
| `ltkept`: `void M(dynamic a) { var s = a < ` N × `(a + 1)` joined by ` < ` `; }` | 2000 / 4000 / 8000 | 8.4 / 26.4 / 88.7 | 0 |
| `ltafter`: `var s = a < a > (a) < ` N × `(a + 1)` joined by ` < ` `;` | 2000 / 4000 | 8.4 / 24.9 | 0 |
| `widelt`: `void M(int a) { var s = new[] { ` N × `a < (a + 1)` `}; }` | 2000 / 4000 / 8000 | 10.2 / 30.7 / 113.3 | 0 |
| `wideltmid`: the same with elements `a < (a + 1) + 0` | 4000 / 8000 | 34.0 / 133.1 | 0 |
| `wideplusmid` (control): elements `a + (a + 1) + 0` | 8000 | 3.9 | 0 |

No diagnostic is reported, so the parse check is not involved. `wideltmid` against `wideplusmid` isolates the `<`: the same tree with `+` stays linear.

The issue comment's untraced case is a third cause (C). It shares neither mechanism A nor B:

| Fixture (template) | N | Total (s) |
|---|---|---|
| `table`: `class C { const int i = 1; static readonly int[] Table = { ` N × `(i << 3) \| 4` ` }; }` | 2000 / 4000 / 8000 / 16000 | 3.7 / 4.2 / 6.4 / 21.5 |
| `tablenp`: elements `i << 3 \| 4` | 16000 | 4.1 |
| `tablerev`: elements `4 \| (i << 3)` | 8000 / 16000 | 7.2 / 17.7 |
| `tablemid`: elements `4 \| (i << 3) \| 4` | 8000 / 16000 | 4.2 / 4.1 |
| `tablemidnp`: elements `4 \| i << 3 \| 4` | 16000 | 3.4 |

No fixture in this table reports a diagnostic, and none holds a `<` or `>`. The time grows faster than linearly only when the pair's `(` begins an element or its `)` ends one, so that a token next to the pair is a `,` or a brace of the long initializer (`table`, `tablerev`). It stays flat when both neighbouring tokens lie inside the element (`tablemid`). The per-pair guards fetch exactly those tokens:

- `GetPreviousToken` of the `(`, in `OpensDeclarationPosition`, `WouldJoinTypeArgumentListAcrossOperands`, and `CreateReplacement`;
- `GetNextToken` of the `)`, in `IsFollowedByCastOperand`, `WouldDetachTypeArgumentList`, and `IsFollowedByAssignmentOperator`.

I did not confirm by reading Roslyn which call costs what. The measured fact is the boundary-versus-interior difference.

D is a fourth member I found while separating the causes. Kept pairs along one deep expression grow faster than linearly, with a small constant:

| Fixture (template) | N | Total (s) |
|---|---|---|
| `pluskept`: `void M(int a) { var s = a + ` N × `(a * 2)` joined by ` + ` `; }` | 2000 / 4000 / 8000 / 16000 / 32000 | 3.1 / 3.4 / 3.9 / 6.2 / 10.8 |
| `plainchain`: the same without the pairs | 8000 / 32000 | 3.2 / 4.1 |

From reading the code, the only per-pair walk in this shape whose length grows with depth is `WouldLeaveCast`. Its loop runs over `node is ExpressionSyntax or ArgumentSyntax` and so climbs every binary ancestor up to the `EqualsValueClause`. This also refutes #2092's statement that "deep plain expressions are linear".

### Mechanism and candidates

- **A:** for every pair the guards report, `ParsesAsWrittenWithoutParentheses` rebuilds the root with `ReplaceNodes`, and `RewriteParseUtilities.ParsesAsWritten` re-parses the changed text and compares the innermost member. Each pair therefore costs work proportional to what encloses it: the widths of the lists on its path from the root, its expression depth, and the content of its member, not the pair itself.
- **B:** for every pair that is an operand of a `<`, or the left operand of a `>` followed by `(`, `[`, `&`, or `^`, and that the between-operators check has not already decided, `GetJoiningOperatorPositions` scans the operator's whole span again. Each such pair therefore costs work proportional to its span.
- **C:** a pair whose `(` begins or whose `)` ends an element of a long list costs work that grows with the list's length (measured; the exact call is not traced).
- **D:** `WouldLeaveCast` walks every expression ancestor of every pair that reaches `IsUnnecessary`, so a pair's cost grows with the expression depth above it.

Dispatch: `OnSyntaxTree` visits every `ParenthesizedExpressionSyntax` of the tree (`descendIntoTrivia: true`). It seeds the decisions from `GetPairsBetweenJoiningOperators`, then runs `ShouldReport` → `IsUnnecessary`, a guard chain in source order, and then the parse check for reported pairs. These are the per-pair cost sites and what each grows with:

- `StandsBetweenJoiningOperators`: the brackets and holders around the pair. This is #2092's walk.
- `WouldLeaveCast`: expression depth (D).
- `OpensDeclarationPosition`: the left spine the pair starts. Each ancestor is walked by at most one pair, so the total is linear. The token read behind it is lazy.
- `WouldStartMemberInitializer`: constant.
- `WouldDetachTypeArgumentList`: the reported pairs at the end of the expression.
- `WouldJoinTypeArgumentListAcrossArguments`: the arguments in front of the pair while they are type-shaped, through `ClosesPrecedingTypeArgumentList` and `IsPrecededByOpeningArgument`. That is quadratic over a run of type-shaped arguments, but it is not observable: `args` and `argsnt` cost the same.
- `WouldJoinTypeArgumentListAcrossOperands`: the span (B).
- The neighbour-token calls listed under C.
- The parse check (A).

### Breaking inputs

Failure classes: FC-046 (central), FC-015, FC-016, FC-031, FC-017, FC-035.

The matrix *Cost on the analyzer path* applies. Each candidate below is a cell, with "deep end" meaning the size at which the growth shows and the parser still accepts the input. Every fixture parsed: no `parse-error` appeared in any run.

| Cell (size axis) | Deep-end candidate | Fails today | Existing test that pins it |
|---|---|---|---|
| Statements in a block, A | `stmts` | yes | none found |
| Members in a type, A | `members` | yes | none found |
| Types in a compilation unit, A | `types` | yes | none found |
| Arguments in a list, A (and C) | `args` | yes | none found |
| Expression depth over reported pairs, A | `pluspairs` | yes | none found |
| One reported pair in a large member, A | `ltparsepair` | yes | none found |
| Pair depth beyond the stack | the existing `ParenthesesAtDeepEndOfLongerBinaryChainAreReported` (`AmbiguousShapeTests`) | no (stack guard) | pinned |
| Operand pairs of `<` in one span, deep, B | `ltkept`, `ltafter` | yes | none found |
| Operand pairs of `<` in one span, wide, B | `widelt`, `wideltmid` | yes | none found |
| Operand pairs at the deep end of one `<`/`>` chain (one pair) | `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported`, `…GreaterThanChainAreReported` | no | pinned |
| List width at element boundaries, C | `table`, `tablerev` | yes | none found |
| Expression depth over kept pairs, D | `pluskept` | yes (small constant) | none found |
| Small input on each axis | N = 10 | no | the RH3002 suite |

Every cell must keep its diagnostics. The expected counts come from `main`, not from patched code (FC-035): `stmts` gives N per ending, `members`, `types`, and `args` give N, `pluspairs` gives N, `ltparsepair` gives 1, and the B, C, and D cells give 0.

A time-bounded test must be sized so that the quadratic version exceeds its bound by a wide margin, and so that parsing does not dominate (FC-046, FC-017). `ltparse` shows that a chain of `identifier <` parses slowly, which is why the existing `LessThanChain` test uses literals. The existing helper `AssertAnalyzedWithinBoundAsync` (`AmbiguousShapeTests`) uses a 30 s bound that, by its own summary, "only guards against … exponential" growth. At the sizes above, a quadratic regression stays under 30 s for most cells.

FC-015/FC-016: the per-span cache in `GetOperatorPositionsOfSpan` already exists next to the uncached `GetJoiningOperatorPositions` (see *Architecture findings*). A fix for A or B alone leaves C and D.

FC-031: these comments make claims the measurements contradict or that a fix will change:

- `RewriteParseUtilities.ParsesAsWritten` says "the cost does not grow with the size of the document", and `types` contradicts it per pair;
- the summary of `GetPairsBetweenJoiningOperators`, "The cost grows … with the number of brackets and holders around each pair";
- the summary of `ParsesAsWrittenWithoutParentheses`;
- the `IsUnnecessary` comment on the guard order.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3002 analyzer (`RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`, `RH3002OperatorSpanUtilities`, `RH3002TypeArgumentListUtilities`) | must change for cost; every diagnostic must stay |
| `Reihitsu.Core/RewriteParseUtilities` | involved only if A is addressed there. Its other callers, the code fixes of RH3001, RH3005, RH3101, RH3105, and RH3201 (one call per diagnostic), must keep their results; `tests/Reihitsu.Core.Test/RewriteParseUtilitiesTests.cs` pins them |
| RH3002 code fix and Fix All | must stay. They use only `IsFixable` and `CreateReplacement` |
| Spec `sdd/specs/analyzer/RH3002.md` | not involved for #2077. No requirement states cost |
| Rule page, formatter, CLI | not involved |
| Tests | new cost tests. The RH3002 suite (12 files) must pass unchanged |

### Refuse option

- **Leave A–D as they are.** Production cost: zero. The class is rare: it takes hundreds of reported pairs in one block, type, file, or list, or thousands of `<` operand pairs in one statement span. At realistic sizes the time is milliseconds; for example, `members` at 1000 takes about 1.2 s per analysis. The requested change for A has unknown size. If it needs a new type or more than about 100 lines, that is escalation 9.
- **Declaring a shape unsupported** does not apply. No shape costs a special case here: the cost is how per-pair work scales, and an analyzer that refuses no file has no precheck to declare against.
- **Simpler option for B:** the per-span cache `GetOperatorPositionsOfSpan` in the same file already answers the same question for the between-operators check. I found nothing in `src/Reihitsu.Core` that decides spans.
- **Option for A with visible output:** bound the parse check by size and let the guards' decision stand beyond the bound, as the existing `InsufficientExecutionStackException` refusal already does. Beyond the bound, a pair the parse check would keep becomes reported. That changes a diagnostic, so it is an output question if chosen. I do not recommend it while an output-neutral fix exists.

### Output questions

_None._ The issue asks for unchanged diagnostics.

### Internal choices

- **Scope of C and D.** Both are members of the issue's own purpose ("analysis time is bounded by the pair") but of neither named mechanism, and the issue's goals do not cover them. In the run, they make the class complete (FC-016). As follow-ups, the run stays smaller. I recommend taking D in only if the change to the guard chain touches `WouldLeaveCast` anyway. I recommend making C a follow-up unless the A/B fix already removes the per-pair neighbour-token lookups, because C's cause is not traced to a single call. Neither choice changes visible output.
- **Test sizing.** The cost tests are wall-clock tests. Size them per FC-046 and run them under the analyzer helper, not through a code-fix verifier, which repeats the analysis many times.

### Issue goals

- **Drop or replace:** the mechanism-B probes `(a) < (a) < … > (b)` (6000 operands) and `new[] { (a) < b, …, a > (b) }` (3000) are stale. They measure 0.6 s and 0.1–0.4 s net today. B lives on in `ltkept`, `ltafter`, `widelt`, and `wideltmid`, which should replace them as probes. No visible change.
- **Change:** "for one pair it costs as much as Roslyn's parse of the rewritten text" is wrong (`ltparsepair`). The goal "time roughly linear in the number of pairs and the span length" misses that a single reported pair can cost time quadratic in the size of its member. The goal should be the FC-046 criterion: on every cell, no faster than linear and never quadratic. No visible change.
- **Keep:** the same diagnostics, and a test that guards each mechanism.
- **The comment's field-initializer case** has its own cause (C) and does not share the fix for A or B, contrary to the comment's hope.

### Architecture findings

`RH3002OperatorSpanUtilities` decides "which `<` and which joining `>` belong to an operator's span" (RH3002-004, second paragraph) along two routes:

- `GetJoiningOperatorPositions` finds the span from the operator token through `GetSpanHolder` and `GetInnermostOpeningBracket`, rescans it on every call, and is called from `WouldJoinTypeArgumentListAcrossOperands`;
- `GetOperatorPositionsOfSpan` finds the span from the pair's ancestry links, caches it per `(owner, opener)`, and is called from `StandsBetweenJoiningOperators`.

Both share `GetRelationalOperatorsOfSpan`, but the span key is derived twice. The uncached route is the cause of mechanism B (`widelt`, `wideltmid`, `ltkept`). I found no input on which the two routes pick different spans, but I did not search for one exhaustively. Components: the operand guard and the between-operators check. The decision they share: the span of an operator and its operator positions.

### Follow-up candidates

- C (list-boundary neighbour tokens) and D (`WouldLeaveCast` depth walk), if the lead does not take them in.
- If `RewriteParseUtilities` is not changed in the run, its stale cost claim (FC-031) becomes a follow-up.

## thoenissen/Reihitsu#2092

### Premise

Real; the caller is the analyzer, as for #2077.

| Fixture (template) | N | Total (s) | Diagnostics |
|---|---|---|---|
| `elseif`: `void M(int a, int b, int c) { if (a > 0) { }` + N × ` else if ((a + b) * c > <i>) { }` + ` }` | 2000 / 4000 / 8000 | 3.8 / 5.0 / 10.5 | 0 |
| `nestops`: fields `int a, b, c, d, x, y, z;`, `void F(int v) { }`, `void G(bool p, bool q, System.Action r) { }`, and in `M()` the statement nested N times as `G(a < b, (c) > (d + 1), () => { … });` around the innermost `F((x + y) * z);` | 250 / 500 / 1000 | 3.2 / 3.3 / 3.9 | 0 |
| `nestplain` (control, one pair only): nested N times as `G(a, c, () => { … });` around the same innermost statement, with `G(int p, int q, System.Action r)` | 250 / 500 / 1000 | 3.2 / 3.2 / 3.2 | 0 |

`elseif` grows about 4× per doubling: 0.4 / 1.6 / 7.1 s net. Only the link walk of `StandsBetweenJoiningOperators` grows with the nesting there: in that shape, `WouldLeaveCast`, `OpensDeclarationPosition`, and `WouldJoinTypeArgumentListAcrossOperands` each stop within the `if`. `nestops` at N = 2 compiles (`scripts/compile-fixture.sh`: "1 compiled"). At N = 2 with `(d)` instead of `(d + 1)`, it reports only `(d)`, so `a < b, (c) > (d)` reads as two comparisons, not as a generic name.

The issue calls the slow shapes ones "people seldom write". I agree: a realistic 250-arm chain costs about 10 ms by the issue's own numbers.

### Mechanism and candidates

For every pair of the tree, `StandsBetweenJoiningOperators` follows the links of `GetAncestry` to every enclosing bracket owner and span holder up to the root, stopping at the first that answers yes. Each pair therefore costs work proportional to the number of brackets and holders around it.

The link kinds, taken from `GetAncestryFromParent` (`IsSpanHolder` plus own brackets `(`, `[`, `{`), give the candidates:

- span holders: `if`, `else if`, and block statements, lambda block bodies, and members;
- argument lists;
- bracketed argument lists;
- initializer braces;
- tuples.

### Breaking inputs

Failure classes: FC-046, FC-016, FC-031. Matrix *Cost on the analyzer path*, with nesting depth of brackets, braces, and holders as the axis, and many pairs along the nesting:

| Cell | Deep-end candidate | Fails today | Existing test |
|---|---|---|---|
| `else if` chain | `elseif` | yes | none found. `ParenthesesInLastBranchOfDeepElseIfChainAreReported` has one pair only |
| Nested `if` without braces | `if ((a + b) * c > i)` nested N times (issue table) | yes per the issue; not re-measured | none found |
| Nested invocations | `F((a + b) * c, F(…))` (issue table) | yes per the issue; not re-measured | none found |
| Nested lambda blocks | `G((a + b) * c, () => { … })` (issue table) | yes per the issue; not re-measured | none found |
| Nested element access or initializer braces | `x[(a + b) * c, x[…]]`, `new[] { (a + b) * c, new[] { … } }` | not measured | none found |
| Every level holds a `<` and a joining `>` that are not around the pair | `nestops`: 0.7 s net at 1000, growing super-linearly | yes | none found |
| Small input | N = 10 | no | the RH3002 suite |

The issue's "exact narrow fix" (skip spans that lack a `<` or a joining `>` when links are built) would leave `nestops` quadratic. Its `(d + 1)` pairs sit behind each level's `>`, so each walks through every enclosing span that holds both operators. FC-046 does not accept a quadratic deep end, so `nestops` is the cell that tells the narrow fix apart from a full one.

FC-031: the summary of `GetPairsBetweenJoiningOperators` states the current cost.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH3002OperatorSpanUtilities` (`StandsBetweenJoiningOperators`, `GetAncestry`) | must change; the set of pairs it returns must stay |
| Rest of the RH3002 analyzer, code fix, Fix All | must stay |
| Spec, rule page, formatter, CLI | not involved |
| Tests | new cost test(s) |

### Refuse option

- **Leave it.** Cost: zero. The class is rare: thousands of nesting levels. Realistic depth costs milliseconds.
- **The issue's narrow fix:** small, but leaves the `nestops` cell failing. Whether a contrived cell may stay quadratic is the lead's decision; nothing visible depends on it.
- **The issue's "top-down structure" alternative:** larger. If it needs a new type, that is escalation 9.
- **Declaring a shape unsupported** does not apply, for the same reason as in #2077.

### Output questions

_None._

### Internal choices

- **Narrow fix or full fix.** Narrow leaves `nestops` quadratic. Full removes it at a larger change. Neither changes output. I recommend accepting the narrow fix only if the lead records `nestops` as an accepted rare cell or a follow-up, because FC-046 otherwise fails that cell at audit.

### Issue goals

- **Drop:** "Wide trees and deep plain expressions are linear" is overstated. A deep plain expression with many kept pairs is super-linear (#2077, D), and a wide initializer of `<` operand pairs is quadratic (#2077, B). Neither comes from this walk. The goal text needs no change for the run; it is a stale statement, not a demand.
- **Proposal, not binding:** "Exact narrow fix". See *Internal choices*.
- **Keep:** the probes and an equal-diagnostics test with a depth that fails on quadratic growth. `nestops` should join the probes.

### Architecture findings

None beyond #2077's: the link walk is the between-operators route of the shared span decision.

### Follow-up candidates

`nestops`, if the narrow fix is chosen.

## thoenissen/Reihitsu#2093

### Premise

Real, and output-neutral by construction. `OnSyntaxTree` seeds `decisions` with every pair `GetPairsBetweenJoiningOperators` returns, marked as kept, before any `ShouldReport` call. `ShouldReport` returns the seeded value without calling `IsUnnecessary`. No other caller evaluates the guards: the code fix uses only `IsFixable` and `CreateReplacement`.

`WouldJoinTypeArgumentListAcrossArguments` keeps a continuing or closing pair through `CanCloseTypeArgumentList`. With a `>` followed by `(`, `[`, `&`, or `^`, every such pair is also seeded:

- its `(` lies after the opener's `<` and before the closer's `>`;
- both operators sit in the same span. The closer's `>` is reached only through `GetLeadingOperand`, and the opener's `<` only through `GetTrailingOperand`. Neither steps into a bracket, a statement, or a parenthesized expression, so both are direct contents of one list;
- the pair's parent is the `Argument`, so the nearest enclosing parenthesized expression lies outside the list;
- I know of no structured trivia that holds an argument list, a tuple, or an attribute argument list (not run; it only matters because the between-operators check skips structured trivia);
- `IsFollowedByJoiningToken` is the same function on both routes.

So those branches never decide a result today. The opening pair is different: its `(` stands in front of its own `<`, so it is not between the operators, and the first paragraph alone decides it for every follower. The spec author's narrowing in 41f4c77 states exactly that.

### Mechanism and candidates

_N/A_ (no defect; a decision stated twice).

### Breaking inputs

Failure classes: FC-015 (the rule is stated twice), FC-031 (the summary of `WouldJoinTypeArgumentListAcrossArguments` describes the closing and continuing logic for every follower), and FC-035. The candidate matrix is pair role × follower × list kind × parentheses on the closing argument:

- pair role: opening, continuing, or closing;
- follower: `(`, `[`, `&`, `^`, an identifier the joined name declares, an identifier without a declaration, or another token such as `-`;
- list kind: argument list, bracketed argument list, attribute argument list, or tuple;
- closing argument: parenthesized or bare.

Every cell must keep today's result. Existing tests pin most of the joining-follower cells, among them `ParenthesizedClosingArgumentNextToOperandOfLessThanIsNotReported`, `OperandOfLessThanNextToParenthesizedClosingAttributeArgumentIsNotReported`, and `OperandsOfLessThanAndGreaterThanFollowedByHat/OpenBracket/AmpersandAreNotReported` (`TypeArgumentListJoinTests`), and `ParenthesesAroundTupleElementsJoiningIntoGenericInvocationKeepTheClosingPairUntilTheLiteralIsFixed` and `ParenthesesAroundArgumentsJoiningBeforeIndexOperatorKeepTheClosingPair` (`AmbiguousShapeTests`). Tests already cover the identifier-follower cells for the closing and opening pairs:

- `ParenthesesAroundClosingArgumentAfterOutOpeningArgumentAreNotReported`, `…AfterIsOpeningArgumentAreNotReported`, and `…AfterNegatedPatternOpeningArgumentAreNotReported`;
- `ParenthesesAroundClosingTupleElementAfterBareOpeningElementAreNotReported`;
- `ParenthesesAroundOpeningTupleElementBeforeClosingElementEndingInIdentifierKeepTheClosingPair`;
- `ParenthesesAroundClosingArgumentEndingInIdentifierAreReportedAndFixed`;
- `OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed`.

A **continuing** pair with an identifier follower, lines `u` and `v` of the new RH3002-004 example, has no test that I found. That is the one cell the code change can break that nothing pins.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `sdd/specs/analyzer/RH3002.md` RH3002-004 | changed in 41f4c77 |
| `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments` | may change; results must stay |
| Rest of the analyzer, code fix, Fix All, rule page | must stay / not involved |
| Tests | add the continuing-pair identifier-follower cell; the rest exists |

### Refuse option

- **Keep the spec clarification and leave the code.** Cost: zero. The duplicated branches are unreachable for a decision, as shown above, so no output depends on them.
- **The requested code deletion** is not a pure deletion. The joining branch of `CanCloseTypeArgumentList` is still needed by the opening pair's forward scan (`for nextIndex …`). Restricting only the closing and continuing routes to the declaration follower therefore separates the callers rather than removing lines.
- **Declaring a shape unsupported** does not apply.

### Output questions

_None._ Both readings give the same output.

### Internal choices

- **Code part.** Do it only if it deletes more production code than it adds. Otherwise close the issue's purpose with the spec statement alone and record the dropped "Done when" item. Nothing visible changes either way.
- **Spec wording.** In the new first-paragraph sentence, "the pair around the one that holds the `<` whatever follows the `>`" can be read as including followers such as `-`, for which nothing is kept (`OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed`). The preceding "of the arguments or elements that could join" restricts it, but "for each follower that lets them join" would leave no second reading. This is internal spec wording; I recommend the change.

### Issue goals

"The duplicated cases are gone from the code": change it to "where removing them deletes code" (see above). It changes no visible output. "Every RH3002 test passes unchanged" and "no reported diagnostic or fix output differs": keep.

### Architecture findings

The issue itself is one: RH3002-004's argument join is stated in two places, the first paragraph with `WouldJoinTypeArgumentListAcrossArguments` and the second with `StandsBetweenJoiningOperators`. The spec half is resolved by 41f4c77.

### Follow-up candidates

_None._

## Whole run

All measurements ran on the tree at e3d7cd4, through `scripts/apply-fix.sh --diagnostics-only RH3002` and one `scripts/compile-fixture.sh` call. No repository file other than this handover was changed.
