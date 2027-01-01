Role: auditor
Commit: 6c0c5115b9d45c651020ed641ce9eb93007f529d
Verdict: pass

The two sentences and the moved data rows hold; no finding.

## Scope

Repair delta against ca5bbfa73e33db8ac9a0e2f8f4f01a3c6d0e2575, three files outside `sdd/work/`. `origin/main` is 695fa7a1f23bb83d9b99f5f00d57dfff44dda38f (`git ls-remote`) and is merged; the checkout was the audited SHA. The scope did not grow: no production code, no new requirement, no changed output.

Previous findings: #1, #2, and #3 (`21-auditor.md`) were closed in `27-auditor.md`, and nothing in the delta reaches #1 or #3. #2 stays closed: FMT-BREAK-046 still names the tuple case, now with its condition. Both findings of `26-spec-checker.md` are closed.

**FMT-BREAK-046 against the other requirements**

- FMT-BREAK-099 and FMT-BREAK-100: the three kinds of braces are the same as in both *Code between braces* bullets. "A tuple that stands in no `for` header", read with the condition, also covers a tuple behind a block's braces in a header, as the two requirements do.
- RH5310-005: same cases, same results, with the same braces between.
- FMT-BREAK-021: "always lays out over several lines" names its initializers and not array initializers, so the braces of an enclosing array do not end the tuple or the header. Its own list of exceptions is the hint below.

Run with `scripts/format.sh` on a fixture of 13 arrays, in a worktree and a directory outside the repository, both removed. An array keeps its line breaks behind a lambda's block, an anonymous method's block, an anonymous object, a `with` initializer, a collection initializer, an object initializer, and a switch expression inside a tuple, and behind a lambda's block in a `for` header. An array that cannot stand on one line loses them directly in a tuple, also when the tuple itself stands in a collection expression, in an object initializer, or behind a lambda's block in a `for` header. It gets one element per line in a tuple directly in a `for` header. Every result is what the sentence states.

**Change doc.** The row's statement holds: FMT-BREAK-100 makes the exception already, on `origin/main` as well, and the formatter's output is unchanged.

**Test.** The 11 rows are the same text in the same order (compared mechanically). No other test method in the test files of the run has more than 10 data rows.

Run on the audited tree, in the worktree after `scripts/build.sh` (0 warnings):

- The self-hosting scan, every analyzer row and every row whose name holds `RH5310`: 396 passed, 0 failed. Reason: `30-test-implementer.md` ran only the RH2010 and RH2111 rows, so no other rule had seen the new property.
- The changed test class: 47 passed, 0 failed.

## Findings

_N/A — no finding._

## Guard scope

_N/A — the delta changes no predicate, guard, or exemption in code._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which braces end the reach of a `for` header or a tuple | FMT-BREAK-099 and FMT-BREAK-100, each for its construct; FMT-BREAK-046 and RH5310-005 state the consequence for an array and refer to them | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ArrayIsLaidOutFromItsOwnColumnInEveryStatement` (11 cases from `ExpressionPositions`) | The braces take the column of `new` wherever the expression stands | Any other text, or another number of diagnostics | `VerifyFix`, exact text | adequate, unchanged |

No expected value changed, so no visible output is undecided.

## Failure classes dismissed

- FC-031 — the property's summary describes its rows, and the test's summary still fits.
- FC-017, FC-033, FC-034, FC-035 — inputs, assertion, and helper are unchanged.
- FC-015, FC-016 — see *Policy ownership*.
- FC-032 — the delta compiles into one test class only, which ran again.
- FC-037 — the two Markdown files are documentation only: `TEXT-ONLY PROOF: PASS — base=ca5bbfa head=df2bfbb — 6 changed file(s) (6 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`. The test change is compiled and is not claimed as text.
- All others — no analyzer, code fix, formatter, or helper changed.

Checks 7, 9, 11, and 12: the property follows the other `[DynamicData]` sources of the test projects; no edit lies outside the run; no special case was added.

## Architecture findings

_None._

## Hints

- FMT-BREAK-021 lists where an array initializer does not keep the author's layout and names the `for` header (FMT-BREAK-099) but not the tuple (FMT-BREAK-100). It predates the run, which does not change that requirement, and no output is in question: FMT-BREAK-100 states that its join takes precedence over every requirement that keeps an authored line break inside an element.
- The change doc's row names the tuple exception as the addition to FMT-BREAK-046; the same sentence also states the braces condition for the `for` header. The requirement is listed and the statement in the row is true, so nothing has to change.

## Follow-up candidates

_None new._ The sightings of `21-auditor.md` and `22-implementer.md` stand.
