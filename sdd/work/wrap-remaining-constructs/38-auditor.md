Role: auditor
Commit: a61caa81e3dbb5557405f9e3dd840f1ff036f70a
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The repair serves thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together, so nothing below is split by issue.

## Scope

Repair delta `2b8f569..a61caa8`, with `origin/main` 1787428 (confirmed by `git ls-remote`, an ancestor of the head). The checkout was the head, the tree clean, and the diff is what handovers 33 to 37 describe: one new argument in `FormatContext`, one guard in the RH5308 fix, tests, specs, change doc, and one README sentence. No scope growth.

| Earlier finding | Status |
|---|---|
| 1 | closed (in `32-auditor.md`; no formatter phase changed since) |
| 2 | closed: no fix is offered for any member it listed as failing, and the fix of every member it listed as holding is still offered |
| 3 | closed: both failing constructs, in all three parts of a header and in a tuple, get the formatter's layout |
| 4 | closed: the README sentence names the chain of `or` and `and` patterns |

Runs with a harness of my own outside the repository, on Release builds of the head, 2b8f569, and `main`. Each applies the fix of every diagnostic once, formats the result, and compares line breaks and columns inside the fixed construct, apart from the parts RH5308 keeps. A quarter of the inputs use CRLF.

| Run | Result at the head |
|---|---|
| 10,395 generated statements that parse, over 48 places (header parts, tuples, indexes, sizes, lists, lambdas, braces, statements), 1,484 of them with comments | RH5111: 1,994 fixes, none leaves or joins a line break differently from the formatter (2b8f569 did in 454 of the 1,797 in inputs without comments, `main` in 11). RH5308: 12,237 fixes and 2,388 withheld as RH5308-007 states. My own statement of that requirement agrees for every diagnostic; the 149 other withheld fixes are withheld at 2b8f569 and on `main` too |
| 468 inputs with chains, local functions behind labels, and assignments as statements, most of them behind braces inside a header, a tuple, a list, or an index (RH5112, RH5201, RH3208, RH5111) | 1,036 fixes, every result identical to 2b8f569: the new facts change nothing for the callers that pass a statement or a member |
| 90 inputs: nine places of a line break inside a conditional, in ten places of the conditional | Finding 5 and the hint |

No fix changed a token, lost a comment, mixed line endings, changed nothing, or left a layout that a second formatting pass changes. Not run: the test projects (`35-implementer.md` and `36-cleaner.md` cover them, and no finding turns on them) and the cost tests.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `sdd/specs/analyzer/RH5308.md`, RH5308-007, last sentence of *Why* | none of the catalog: a statement in the spec that does not hold | – | PR-introduced | "Outside a header and a tuple, the line break stays and the fix gives the formatter's layout" is not true for every input. When the only line break of the branch in parentheses stands inside one of its parts and the formatter joins it, the fix writes one line there too, as RH5308-004 states, and the formatter spreads it. Input below | Limit the sentence to a line break that is not joined inside a part, and point at RH5308-004 for the other case; or delete the sentence |

Why text cleanup: the sentence is a reason in a spec. The normative part of RH5308-007 is right and matches the code, and no code, diagnostic, or test depends on the sentence.

**Finding 5, input**, then its RH5308 fix for the inner conditional (the same on `main`), then the formatter:

```csharp
var x = a ? 1 : (b ? Get(
                 count) : limit);
```

```csharp
var x = a ? 1 : (b ? Get(count) : limit);
```

```csharp
var x = a
            ? 1
            : (b
                   ? Get(count)
                   : limit);
```

| Line break inside the conditional in parentheses | Outside a header and a tuple |
|---|---|
| Behind `(` of a call in a branch or in the condition; in front of a chain's first link; in front of an `=` | the sentence does not hold |
| In front of or behind `?`; in front of `:`; in front of a binary operator; between two arguments | holds |

Checked for the `true` branch, the `false` branch, and double parentheses in a declaration, and for the `false` branch in a `return`, an argument, an index, a collection expression, and a block inside a header.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The RH5308 fix is withheld (`IsParenthesizedBranchInJoinedConstruct`) | From the outermost conditional through its parentheses to the conditional around it, then the joined-construct fact | `TernaryLineBreakRewriter.GetNestedConditional` (parentheses alone); `JoinedConstructUtilities.GetJoinedGaps`, behind the same fact | Yes. A `!`, a cast, and `checked( )` end both. It also withholds for a branch that cannot stand on one line, whose fix would be right; decision 25 takes the whole class, and a test pins it | ok |
| Facts of a context | From the context to the construct around it | Those of a target | Same method. The target lies in the context, and what stands between the two is part of the root and read directly | ok |
| The precheck of the RH5111 fix | The context | What the formatter receives | Unchanged | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Facts about the construct around a root | `ReihitsuFormatterHelpers.CaptureRootConstruct`; callers: target, context, the RH5308 guard | ok |
| What a nested conditional branch is | `TernaryLineBreakRewriter.GetNestedConditional` (private, downwards); the RH5308 guard (upwards) | Two short walks in opposite directions through the same node kind, which agree in the runs above; no shared form without a new helper. ok |
| Which contexts get facts | FMT-PIPE-024 and `FormatContext` | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5308…JoinedConstructTests` | The fix is withheld exactly for the class of RH5308-007; the other fixes give the formatter's layout | A fix offered for a marked branch, one missing elsewhere, or another text | Number of actions per diagnostic; exact text, LF and CRLF; formatting changes nothing | ok; both sides of each condition are held, braces and several parentheses included |
| `RH5111…JoinedConstructTests` | The fix gives the formatter's layout in a header, a tuple, and an argument, and keeps wraps elsewhere | A kept or joined line break too many | Exact text, LF and CRLF; formatting changes nothing | ok |
| `ReihitsuFormatterNodeJoinedConstructTests`, the two new methods | A context hands its facts to its target | Another document text | Exact text through `FormatNodeInDocumentWithContextAsync`, LF and CRLF | ok; list, joined-construct, header, and index facts each have a row that fails without them |

Visible output: the RH5111 results rest on RH5111-004, which already demanded the formatter's layout in place, the argument case that also differs from `main` included. RH5308-007 withholds a fix for a rare class (`sdd/policy.md`, *Code-fix coverage*). Nothing is undecided.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-016, FC-027: *Guard scope*, and the runs over all places and nestings.
- FC-004, FC-005, FC-019, FC-020, FC-021: no join is new; comments are kept in 1,484 inputs. Directives take the same unchanged paths.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036, FC-045: whitespace only, tokens compared; no semantic decision.
- FC-007, FC-008, FC-009: no fix is a no-op or needs a second pass; Fix All ends with the withheld diagnostics left, and a test holds that.
- FC-010, FC-011, FC-012, FC-013, FC-014: no phase, loop, or analyzer changed; every result is stable.
- FC-015, FC-044: *Policy ownership*; the guard reads the syntax and a captured fact and predicts no layout.
- FC-017, FC-033, FC-034, FC-035: *Assertion adequacy*; the expected values come from the requirements.
- FC-018: no naming fix.
- FC-028: the class of findings 2 and 3; the runs above.
- FC-030: the targets are unchanged, and the code around them stayed as written in every RH5111 and RH5308 fix.
- FC-031: the changed summaries describe the code. FC-037: no text-only claim is made.
- FC-032: my runs used the Release build of the head, whose formatter has the same checksum as the repository's.
- FC-038 to FC-043: no shape is declared, and both precheck questions are unchanged.
- FC-046: the guard is one walk up per diagnostic, like the target search beside it.

## Architecture findings

_None._

## Hints

- The behavior behind finding 5 is older than this run and the same on `main` and at 2b8f569. It has the mechanism of finding 2, whose matrix in `32-auditor.md` says "holds" for every place outside a header and a tuple; that is wrong for the four line breaks above. It is no defect of the run and needs no guard: RH5308-004 decides the one line (*a conditional whose only line break such a join removes is laid out on one line*), the rule is satisfied, and formatting gives one stable layout.

## Follow-up candidates

_None._

## Processes and files

My clone, builds, and harness are in `/tmp/aud38`. `/tmp/aud` is untouched; from `/tmp/aud32` I only read the build of `main` and copied the harness project.
