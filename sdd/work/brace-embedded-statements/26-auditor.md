Role: auditor
Commit: ea3dfd9d8fc9d093a88b2e87a8300e8d50231ec4
Verdict: pass

## Scope
Repair delta against 2667306480f77aa9b618d3e573cad7545b618f30: the branch's own commits up to ea3dfd9 (batches 6 and 7, decisions 14 to 18), and their interplay with what `main` brought in. `git ls-remote origin refs/heads/main` gives a28f32e819c3a01e88d4c496f328296c84ab5950, which is merged. The one commit on top, `1af753b`, adds only `25-spec-checker.md`; its three text findings are the spec checker's and are not repeated here. The prompt carried no intended fix, cause, or hoped-for verdict. The scope did not grow: the refusal stays in the components of the earlier audits.

Previous findings:

- **#1 — closed.** Superseded in form: no condition reads disabled text any more. Its members are pinned by the finding-1 tests of `EmbeddedStatementConditionalDirectiveTests`.
- **#2 — closed.**
- **#3 — closed.** Members a, b, c, d, and e and the `if` owners stay unbraced, each with a test. The refusal is by the cause, a conditional directive that reaches the header, the body, the place behind a body that can be continued, or a possible `do` footer; no cell list and no reading of the other build is left.

## Findings
_None._

### Why the class is closed
Without a conditional directive between the owner's first token and the body's last token, every build that holds the owner reads the same tokens there, and the owner's keyword is reserved, so header and body are the same. Only two things can differ: what follows the body, which matters for an `if` without `else` and a `try`, and a `do` in front of a `while (…) ;`. For the footer I traced where that `do` can stand: directly in front of the outermost statement that ends in front of the `while`, or in front of a header that belongs to that statement; both spans are read, and so is every `while (…) ;` in a row.

Evidence, from a throwaway program outside the repository, with the Release build of ea3dfd9. Random statement sequences with up to four conditional groups over two symbols (`#elif` and nested groups included), each kept when at least two of the four builds parse without errors; each parsing build was formatted, and the statement structure of all of them compared before and after:

| Shapes | Valid inputs | Failures |
|---|---|---|
| Statements with lambdas in bodies and headers, one token per line | 41,534 | 0 |
| The same, tokens joined at random, with comments, a quarter with CRLF; comments, directives, and line endings compared as well | 32,251 | 0 |
| Many `do` and `while (…) ;`, both forms | 72,251 | 0 |
| Top-level statements, both forms | 45,096 | 0 |
| The first shape with switch sections | 72,870 | 101, none from this run |

A second pass changed no result. *Failures with switch sections* below covers the 101. No shape without a switch section failed. By hand: field lambdas, `await foreach`, `await using`, a deconstructing `foreach`, and `else if` chains, stable in a second run. A directive cannot stand in an interpolation (CS1056).

### Failures with switch sections
Both runs were replayed completely, against builds of ea3dfd9 and of `origin/main` (a28f32e) in scratch copies. The inputs were gone; the same seeds gave them again, with the same counts: 45,663 valid inputs and 52 failing outputs from 42 inputs, and 27,207 and 49 from 35.

| Run | Failing outputs of the branch | Fails on both | Only on the branch | Only on `main` |
|---|---|---|---|---|
| first | 52 | 52 | 0 | 2 |
| second | 49 | 49 | 0 | 0 |

- In both runs, every build the branch breaks is broken by `main` in the same input too. The two outputs that fail only on `main` are braces around the body of an `if` that the branch now leaves out.
- To rule out that the section braces hide a body brace this run adds, both seeds ran again with a scratch build of ea3dfd9 that does not brace a section holding a conditional directive: one failure is left in each run. In both, the section braces close behind a `try` or an `if` without `else` that is itself a statement of the section, and cut off the `finally` or `else` of the group behind the section. Both fail on `main` in the same builds. No failure comes from a brace of this run.
- Two of the 52 outputs, both of one input and the same on `main`, are no defect: the comparison took a block inside the new section block for a changed structure.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Directive in header or body (`ContainsConditionalDirective` in `CanWrap`) | end of the owner's first token to the end of the body; the owner of an `else` body is the `else` clause, that of a `do` body the `do` | the leading- and trailing-trivia check for any directive in front of the body | the first overlaps the second in front of the body and adds header and body; a directive in front of the owner is outside both, as FMT-STRUCT-003 states | ok |
| `#if` behind a body (`IsFollowedByIfDirective`, `EndsInContinuableStatement`) | the leading trivia of the next token, end of file included; every node that ends with the body's last token | `StartsConditionalGroup` for a root in a document | same helper; an `#if` nested in a later branch is not active and does not count in either | ok |
| Footer of a `do` (`CanBeFooterOfDo`) | full span of the `while`, then of the outermost statement in front, past each `while (…) ;` | none | FMT-STRUCT-003 states the same span; at a node-level root, only the root's tree (decision 17) | ok; I found no fix that passes such a root (`FormatNodeInDocument` callers) |
| Which token follows an inserted `}` | `CanWrap` of each owner | `CanWrap` in `BraceBody` | same predicate | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which bodies stay unbraced | `ControlFlowBraceTransform.CanWrap`, FMT-STRUCT-003 | ok |
| An `#if` starts behind code | `ReihitsuFormatterHelpers.StartsConditionalGroup`, called by the transform and both node-in-document entry points | ok |
| A span holds a conditional directive | `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary`, shared with the two trailing-comma transforms | ok |
| Facts of a node-level root | `FormattingContext`, FMT-PIPE-024, the two entry points | ok; the former fact and its helper are gone from `src`, `tests`, and `sdd/specs` |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmbeddedStatementConditionalDirectiveTests` (29) | exact output on both sides of each condition, for every group of owners | a brace added or missing, an unstable second pass | `AssertRuleResult` | adequate |
| `RH5403…ConditionalDirectiveTests` (3 and Fix All) | the fact decides a body at the target's end as the document does, with compiled and with disabled code behind it, and with a later branch | another text, LF or CRLF; the first test tells the fact from *Followed by disabled text* | exact fix result | adequate |
| `ReihitsuFormatterNodeBraceTests` (one kept) | an `#if` nested in a later branch does not count for a target | a missing brace | `AssertFormatsTarget` | adequate |
| `StructuralTransformSeparatorTests` (two changed) | separators where the outer body stays unbraced, and in front of a `#pragma` | another phase output | phase output | adequate |
| `EmbeddedStatementBraceTests` (blank line in front of a directive) | same output for `while` as for `if` | a blank line kept or lost for one of them | `AssertRuleResult` | adequate |

Check 10: every changed expected value follows from batches 1, 4, 6, and 7, from decisions 14 to 18, which apply those answers, or from an FMT-STRUCT-003 example. No rule page changes.

## Failure classes dismissed
Unless named here, as in `20-auditor.md`; the repair changes one guard and one fact, and no rewrite.

- FC-001, FC-002, FC-003, FC-016, FC-044 — see *Guard scope* and *Why the class is closed*.
- FC-004, FC-005, FC-019 to FC-021 — the repair only withholds braces; no comment or directive changed in the random runs.
- FC-006, FC-010 to FC-012 — no failure of this change in the random runs.
- FC-015 — one owner per policy.
- FC-013 — RH5405 and RH5406 report the bodies left unbraced, as the change doc states.
- FC-028 — both entry points compute the fact from the original tree with the helper the transform uses.
- FC-031 — the changed comments of the transform, the context, and the helper describe the new code.
- FC-035 — the expected values are spec examples or written by hand (`22-test-implementer.md`).
- FC-038 to FC-043 — no shape is declared.
- FC-046 — see *Hints*; the other guards search one owner's span and stop there.
- Interplay with `main`: the new line for a statement behind an empty one (FMT-BREAK-006, FMT-BREAK-007) meets the `;` bodies in every random run, stable. The attribute rules do not touch these bodies.

## Architecture findings
_None._

## Hints
- `CanBeFooterOfDo` walks a row of `while (…) ;` back for every member, so its cost is quadratic in the row. `23-implementer.md` measured 9.7 s for 1000 against 7.1 s for a like input, and such a row is not real code.
- `squad/deferred/directive-in-unbraced-body-or-switch-section-trivia.md` still says that FMT-STRUCT-003 braces an `if` body whose group lies wholly inside it, and proposes to brace such bodies. Batches 6 and 7 decide the opposite; the update at publishing has to correct both, not only add the owners.

## Follow-up candidates
- **Braces of a switch section around a statement with a conditional group that holds a section boundary.** `SwitchCaseBraceRewriter.SectionCarriesDirectives` (FMT-SWITCH-010) reads only the trivia of labels and directly owned statements, so a directive inside a statement is missed. With `case 1:` ⏎ `if (b)` ⏎ `#if !X` ⏎ `N(1);` ⏎ `break;` ⏎ `case 2:` ⏎ `#endif` ⏎ `N(2);` ⏎ `N(3);` ⏎ `break;`, the closing brace of section 1 stands in one branch only, and the build with `X` fails (CS1513). Exists on `main` with the same output, and is neither caused nor newly exposed by the run. It damages user code (the other build no longer compiles); corpus not searched. No structural cause. A second shape of the same guard, also the same on `main`: the group stands behind the section, so its directive leads the label of the next section. With `case 1:` ⏎ `try { return; } catch { return; }` ⏎ `#if X` ⏎ `finally { F(0); }` ⏎ `#endif` ⏎ `case 2:` ⏎ `F(1);` ⏎ `F(2);` ⏎ `break;`, the closing brace of section 1 cuts off the `finally`, and the build with `X` no longer parses.
