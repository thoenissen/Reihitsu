Role: skeptic
Commit: 7e220206
Verdict: #1155: proceed; #1649: proceed

No intended fix, suspected cause, or expected verdict was in my prompt. Three spec sentences need a wording repair by the spec author (*Internal choices* under `## Whole run`); none changes a visible output, so none blocks the answered outputs.

**How the runs were made.** *Branch* means this tree, whose code is `main`'s code apart from the message text. *Scratch* means a throwaway clone (deleted) whose analyzer skips no parent and registers the 13 assignment kinds; it shows that the drafted requirements can hold, not that the implementation does. A cell that only *scratch* showed is an expectation to re-derive from the spec, never a source of expected values (FC-035).

**The position sweep.** One fixture per cell: 100 places an assignment can stand × operator behind or in front of the line break × simple or compound = 400 fixtures, LF and CRLF. 396 parse; the four `when`-guard cells of a switch arm need parentheses and do not parse. 384 compile; a collection-initializer element, a `throw` operand behind `??`, and the base arguments of a class do not, in the form I wrote them, so take no expectation from those three places.

| Run | Result |
|---|---|
| *branch*, `scripts/apply-fix.sh --diagnostics-only RH5111` | every simple assignment is reported except where its parent is an `EqualsValueClauseSyntax`; no compound assignment is reported; the four compound fixtures with a diagnostic wrap an outer `=` as well |
| *scratch*, the same | 816 diagnostics, one per wrapped assignment or declarator; 0 `no-diagnostic` |
| *scratch*, `scripts/apply-fix.sh RH5111` | 792 `fixed`, 0 `no-fix-offered`, 0 `not-converged`, 0 `no-progress`, 0 `invalid-result`, 0 `line-ending-drift` |
| `scripts/format.sh` on the same files, then *scratch* diagnostics | 0 diagnostics: the formatter joins every cell, so no formatter output is reported by the widened rule (FC-013) |

## thoenissen/Reihitsu#1155

### Premise

Real. `OnSimpleAssignmentExpression` returns when `assignment.Parent is EqualsValueClauseSyntax`; nothing else is skipped. On *branch*, `var b = x⏎= 1;`, `static int F = s⏎= 1;`, `int Q { get; } = s⏎= 1;`, a second field declarator, a `for` declaration, and a `using var` declaration give `no-diagnostic`; a `return`, an argument, a lambda body, a switch arm, a tuple element, an interpolation, an object or `with` initializer member, and every other place of the sweep are reported. The issue's motivation is overstated: an assignment that is the value of *another assignment* is reported today. Callers: the analyzer in a build and the IDE, and the RH5111 fix.

The answer the issue cites from thoenissen/Reihitsu#1120 is agent text, as 01-spec-author.md says; answer 1A replaces it.

### Mechanism and candidates

RH5111 skips a wrapped simple assignment exactly when its direct parent is an equals-value clause. The clause's owners are a declarator (local, field, event field, `for`, `using`), a property, a parameter, and an enum member; the last two need a constant, so an assignment there does not compile and needs no test.

### Breaking inputs

See `## Whole run`; the sweep and the matrices cover both issues in one enumeration.

### Surfaces

See `## Whole run`.

### Refuse option

Leave the position unreported: rejected by answer 1A, and it would keep a condition the change deletes. Report without a fix: costs a new guard, while the fix needs no change. The class is rare (no corpus hit in 01-spec-author.md), but the change removes code instead of adding it. No simpler option exists.

### Output questions

_None._

### Internal choices

See `## Whole run`.

### Issue goals

- "RH5111-001/002/004 name nested assignments": keep the purpose, not the form; the draft names every assignment expression, which includes them. No visible effect.
- "Both inputs fixed in one application", "one-line form unreported", "a change doc": hold (*scratch*).

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1649

### Premise

Real, and a behavior change rather than a bug: the non-goal *Compound assignments* covers today's silence. On *branch*, `x⏎+= 1;`, `x +=⏎1;`, and every compound cell of the sweep give `no-diagnostic`; `scripts/format.sh` joins all of them. Same callers as above. The issue names `sdd/specs/formatter/line-breaks.md` for FMT-BREAK-016; the requirement is in `line-breaks-lists-expressions.md`.

### Mechanism and candidates

The analyzer registers only `SyntaxKind.SimpleAssignmentExpression`; the other twelve kinds of `AssignmentExpressionSyntax` never reach it. The draft's list of operators is complete: it names those twelve, and *scratch* reports and fixes each of the 13, operator in front of and behind the line break, as a statement and as a declaration's value. The formatter's owner, `LineBreakAssignmentRewriter`, already covers them.

### Breaking inputs

See `## Whole run`.

### Surfaces

See `## Whole run`.

### Refuse option

Not reporting is option B, rejected by answer 2A. Reporting without a fix needs a new guard and gives nothing. Declaring a comment or directive *in front of* the operator unsupported is an option by its shape, but the maintainer already rejected it (`sdd/changes/2026-12/rh5111-fix-guard-span.md`, *Alternatives considered*: whole files refused to delete one small guard); the reason is the same for a compound operator and the guard is the same one line, so it is not a new escalation 10. The gap *behind* the operator is already refused (FMT-UNSUP-020).

### Output questions

_None._ Answer 2A covers every cell of the sweep; 3A covers the message, also for an enum member, a parameter default, and a property.

### Internal choices

See `## Whole run`.

### Issue goals

"Needs a change doc, a rule-page update, and tests": all sensible; nothing to drop.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Checks of the spec diff

- **Examples.** All 60 `csharp` blocks of `RH5111.md` and the change doc, without their markup, run with `--diagnostics-only RH5111` in *scratch*: the reported spans equal the markup in every block that carries markup, LF and CRLF. The unmarked blocks that are reported are the *Before* blocks of the change doc and, in RH5111-005, the result block that shows `value` with a directive in front of its `=`, which is on `main` as well.
- **No conflict with a test.** `scripts/test.sh --project analyzer` in *scratch*: 17865 passed, 0 failed. So no existing test pins the silence on either group, no other analyzer test and no self-hosting scan breaks, and the new message breaks no metadata test.
- **Fix equals formatter.** For 50 fixtures with multi-line values (call, object creation, binary chain, conditional, switch expression, fluent chain, nested assignment, raw string, lambda, collection expression, anonymous method) as a statement, a declaration's value, an assignment's value, and an argument, the fix gives the reported assignment the same lines as formatting the document; only code around it differs, as RH5111-004 states. Formatting the fix's result equals formatting the input for every fixture the formatter accepts.
- **SHARED-DIAG-010.** Widening its exception follows from 2A (a comment or directive in the gap keeps the report).
- **P11.** Both groups are the rule's own construct. The added non-goal (anonymous-object member, `let`, using alias, attribute argument) is complete for the `=` tokens of the C# grammar that RH5111-001 does not name.

### Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-005, FC-007, FC-008, FC-013, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-027, FC-028, FC-031, FC-035, FC-043. Not reached: FC-046 (no new walk, constant work per node), the unsupported-shape classes other than FC-043, FC-006 (no token changes).

Two matrices of *Matrices for every change* apply: *Parents of the handled node* and *Trivia in a gap*. Every cell below held in *scratch*, LF and CRLF.

| Candidate | Expected | Existing test |
|---|---|---|
| Each of the 13 operators, line break in front of, behind, and on both sides; the one-line form next to it (FC-003) | reported and joined; one-line form not reported | `=` only: `RH5111…AnalyzerTests`; compound: none found |
| Parent is an equals-value clause: local, field, second declarator of a field, property, `for` declaration, `using var`; simple and compound | reported on the assignment, fix joins it | none found |
| Other parents: another assignment's value (simple and compound), parentheses, argument (also named), element-access argument, `return`, `yield return`, arrow body of a method, local function, property and accessor, lambda, block of a lambda and an anonymous method, `for` initializer, condition and incrementor, `if`/`while`/`do`/`switch`/`lock`/`using`/`foreach`/`catch when` expression, switch arm and governing expression, conditional branch and condition, `??` operand, binary, unary, cast and `is` operand, tuple, collection element and spread, array element and size, `stackalloc`, anonymous-object member, member and index of an object initializer, `with`, object-creation argument, constructor initializer, interpolation (single-line and raw), `throw`, `await`, `checked`, query clauses, `ref` operand, range operand, target of `.`, `!`, and `++` | reported, fix joins it | simple: object-initializer member pinned, the other places none found in the RH5111 classes; compound: none found |
| Nested in its own kind: `var c⏎= x⏎= 4;`, `x +=⏎y -=⏎3;`, `var d = x +=⏎y =⏎3;`, `x =⏎y =⏎z =⏎4;` | one diagnostic each; the outer fix joins both | nested member setting only: `VerifyFixAllOverANestedAssignmentWithoutACommentConvergesInOneApplication` |
| Fix All over the row above and `int a = y⏎= 1, b = y⏎+= 2;` in one document (FC-008) | one Fix All iteration equals the single fixes | none found for a declarator or a compound assignment |
| Mixed pair: `var c⏎= y // c⏎= 4;` | outer fix offered and gives `var c = y // c`; the inner one stays reported without a fix | the same for a nested member setting: `VerifyOuterFixIsOfferedWhileANestedAssignmentWithACommentInFrontOfItsEqualsSignStaysWithheld` |
| Mixed pair the other way: `var c // c⏎= y⏎= 4;`, `var c = // c⏎y⏎= 4;`, `int A { get; }⏎#if DEBUG⏎#endif⏎= s⏎= 1;` | inner fix offered (it formats only the assignment, FC-043); the outer one stays reported without a fix | none found |
| Mixed pair with the comment behind the inner operator: `var c⏎= y⏎= // c⏎4;` | both reported, no fix for either (FMT-UNSUP-020 inside the node each formats) | none found |
| Trivia in a wrapped gap, in front of and behind the operator: `/* c */`, `/** c */`, `/* */` spanning lines, end-of-line `//`, `//` and `/* */` and `///` on a line of its own, `#if` with `#endif`, `#if` with disabled text, `#pragma`, `#region`; for `x += 1`, `var b = x = 1`, `var b = x += 1` | reported, no fix | `=` of the other constructs in `RH5111…FixGuardTests`; compound and nested in a declaration: none found |
| The same `/* c */` and `/** c */` with the whole assignment on one line | not reported | compound: none found |
| Trivia outside the gaps: `x⏎+= N(/* c */ 1, 2);`, `N(/* a */ x⏎+= 1 /* b */, 2);`, `var b = /* a */ x⏎= 1;`, `x⏎+= 1; // tail`, `var c = y⏎= 1 // c⏎+ x;`, `x⏎+= 1⏎#if DEBUG⏎+ 2⏎#endif⏎;` | fix offered, trivia kept | compound and nested in a declaration: none found |
| Multi-line value behind a compound operator and behind a declaration's nested assignment: call, `new C { … }`, `b0 ? 1 : 2`, `switch`, fluent chain, raw string, lambda, collection expression | fix equals document formatting | compound: none found |
| Conditional access: `c?.F⏎+= 1`, `c?.L[0]⏎+= 1`, `var a2 = c?.B⏎.F =⏎5;`, `var a3 = c?.B?⏎.F +=⏎5;` | RH5111-006; the assignment's first token keeps its line and column | simple statement form: `RH5111…ConditionalAccessTests`; the others: none found |
| `ref` assignment `r = ref⏎y` (not a gap of the rule), `r =⏎ref y`, deconstruction `(w, v)⏎= (1, 2);` | the last two reported and joined, the first not | none found |
| Shared line: `y = 1; x⏎+= 1; y = 2;`, `int A { get; } = s⏎= 1; int B { get; } = s = 2;` | the code beside the assignment stays, a member on the line included, because the fix changes no property declaration (SHARED-FIX-007) | none found for these |
| Not reported: `a = a⏎+ 1;`, `new { A⏎= 1 }`, `let z⏎= 1`, `using T⏎= …;`, a named attribute argument | silent | none found; one small test per construct |

The message needs no new test for its text beyond one compound report that asserts it: the existing tests read it from the resource.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH5111…Analyzer` | must change: the parent check goes and twelve kinds are registered; its summaries, comments, and names that say "simple assignment" or "equals operator" go with it (FC-031) |
| `RH5111…CodeFixProvider` | must stay: no behavior change was needed for any cell |
| Fix All | must stay: checked in *scratch* for nested pairs, one iteration, LF and CRLF |
| `AnalyzerResources.resx` | changed by the spec author (3A) |
| Formatter, `Reihitsu.Core` | not involved |
| `documentation/rules/RH5111.md` | changed; matches the spec |
| Package README, rule title, code-fix title | must stay |
| Tests | new ones as listed; no existing one contradicts the change |
| `squad/deferred/rh5111-nested-simple-assignment.md` | resolved by the run; the lead decides on it |

### Internal choices

Each is a wording repair for the spec author, before tests are written; I recommend all three.

1. **SHARED-DIAG-010, first paragraph: a list that leaves out members.** The new text says "between the target and the assignment operator or the `=` of an initializer". The old "the `=`" also covered an enum member's value and a parameter's default, which the RH5111 spec's own summary distinguishes from "an initializer". RH5111-005 keeps them reported "whatever kind of construct it is". Recommendation: "between the target and the operator, or between the operator and the value, of a construct RH5111 reports". The alternative, leaving it, states a narrower exception than RH5111-005.
2. **RH5111-003, last sentence: stated for one member of its cause.** "An assignment that is part of another reported construct … gets its own diagnostic" holds for every construct of RH5111-001: a wrapped declarator in the body of an assigned lambda is reported on its own as well, as an example under RH5111-004 shows. Recommendation: "A construct that is part of another reported construct".
3. **RH5111-004, first paragraph: examples written as a definition.** Behind "that construct stays as written:" stand two cases, a declaration or property around an assignment and an assigned lambda around a declarator. The cause is any containing construct; an assignment that is the value of another assignment, or a lambda in a declarator's value, is not in the list. Recommendation: introduce the two cases with "for example".

Smaller, optional: the change doc names FMT-BREAK-016, whose `Why:` alone changes, under *Affected requirements*, but not FMT-UNSUP-020, whose `Why:` changes too; name both, there and in *What*.

### Architecture findings

_None._ The analyzer, the fix's guard, and `LineBreakAssignmentRewriter` agree on every cell. The removed parent check was a boundary only the analyzer drew.

### Follow-up candidates

_None_ beyond the attribute argument in 01-spec-author.md. Its register entry, `squad/deferred/anonymous-member-and-let-equals-on-own-line.md`, names "RH5111 (widening)" as one way to go; the new non-goal rules that way out, so the sighting should correct that line.

### Runs

- `timing.log` holds three entries of role `skeptic`, all made in the scratch clone: the full analyzer run (17865 passed), one focused run that failed to build because of my own scratch test's layout, and its repetition (2 passed).
- `thoenissen/Scruffy` was not reachable from this session; the corpus statement in 01-spec-author.md is taken as given.
