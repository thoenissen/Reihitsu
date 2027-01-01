Role: auditor
Commit: ca5bbfa73e33db8ac9a0e2f8f4f01a3c6d0e2575
Verdict: pass

All three findings of `21-auditor.md` are closed, and the repair brings no new one.

## Scope

Repair delta against ea48b701512a57685cfb67268ef24e0298f54bbf, seven files outside `sdd/work/`. `origin/main` is 695fa7a1f23bb83d9b99f5f00d57dfff44dda38f, confirmed with `git ls-remote`, and is merged. During the audit HEAD moved to b10e42b, which adds only the spec checker's handover; one line of it (its check 2) came up in a search after my checks, and no statement here rests on it. The scope did not grow: no requirement is new, and the two changed ones are clarified without an output change.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `ArrayInitializerUtilities.IsRow` in `src/Reihitsu.Core` is the one predicate; the analyzer, the code fix, and `ObjectInitializerContributor` call it, and the private copy is gone. Its condition is the same as in both old copies |
| 2 | closed | RH5310-005 states the tuple case, and FMT-BREAK-046 names it among its exceptions. Both match the real output, see below |
| 3 | closed | The test is now `OpeningOrClosingBraceIsReportedForASingleLineBreakInsideTheBraces`, which is what its two arrays show; only the name changed |

Run, in a worktree and a fixture directory outside the repository, both removed: 22 fixtures with arrays in tuples and `for` headers, all through `scripts/format.sh` and 21 of them through `scripts/apply-fix.sh RH5310` (LF and CRLF). They vary the trivia in a gap (directive, `#if` with disabled text, `//`, `/* */`), a string over two lines, rows, jagged arrays, a call between the tuple and the array, a tuple in a `for` header, and a block between.

- Fix: in a tuple, only the line breaks the new sentence names stay, such as `1, // c⏎2, 3`; the element behind a multi-line row starts its line; in a `for` header, also in a tuple there, one element per line; behind a block's braces, the author's line breaks stay. Every fixture reached a supported end state.
- Formatter: the same line breaks between the elements as the fix, with one decided exception. In a tuple, the fix writes `{ new P { X = 1 },⏎new P { X = 2 } }` on one line, while the formatter breaks each object initializer and so the array. The elements are parts, and the array is laid out around the parts as they are kept (SHARED-FIX-013; FMT-PIPE-035, *The shape around the parts*); the fix of RH5301 then breaks the initializers. This is no finding.
- A second `format.sh` run on 16 of the 22 fixtures changed nothing; it refused one as unsupported both times (a comment between an element and its comma).

No test was run again; the results in `25-cleaner.md` postdate the last compiled change, and the spec author ran the architecture tests on the final spec text.

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Node is a row: `ArrayInitializerUtilities.IsRow` | The node's kind and its parent's kind | None left; the parameter is now `SyntaxNode` for the formatter too, which passes an initializer | Same condition; a node without a parent is no row in both | holds |

The other guards are unchanged since the first audit.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a row is | `ArrayInitializerUtilities.IsRow`. `ArrayInitializerBraceLineBreakRewriter.PlaceMultiLineRows` and the fix's `GetInitializerParts` start from the array and pick its elements that are initializers, which needs no parent test. The inline climb in RH3106 predates the run | ok |
| Which line breaks stay in a tuple | FMT-BREAK-100; RH5310-005 and FMT-BREAK-046 state the consequence for an array and refer to it | ok |
| Spec that owns `ArrayInitializerUtilities` | RH5310 alone, in its header and in `sdd/specs/README.md` | ok, as `sdd/README.md`, *Spec format*, states |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `OpeningOrClosingBraceIsReportedForASingleLineBreakInsideTheBraces` (renamed) | Exactly the marked braces are reported | A further report, a missing one, or one on another brace | `VerifyDiagnostics` | adequate |

The new spec example is pinned by the unchanged `ArrayInATupleOrAForHeaderWithALineBreakThatStaysIsLaidOut` (`d` and `b`), with exact text, single fixes, and Fix All. No expected value changed, and FMT-BREAK-099 and FMT-BREAK-100 decide the outputs the text now states, so no visible output is undecided.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-013, FC-044 — no condition changed; the predicate moved with the same body.
- FC-015, FC-016 — see *Policy ownership*.
- FC-017, FC-033, FC-034, FC-035 — one test name changed, no input and no expected value.
- FC-031 — the summaries of the moved type and its methods name their three users and the requirements; nothing else describes the deleted copy.
- FC-032 — see *Scope*.
- FC-046 — the predicate stays a constant-time check.
- FC-037 — no text-only claim.
- All others — the repair changes no trivia handling, rewrite, fix registration, phase order, or precheck; the evidence of `21-auditor.md` stands for the unchanged code.

Checks 7, 9, 11, and 12: the type is public like the other shared helpers of `Reihitsu.Core`; no edit lies outside the run; no special case was added.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None new._ The `register` sighting of `21-auditor.md` (cost of Fix All) and the `register` cleanup of `22-implementer.md` (RH3106) stand.
