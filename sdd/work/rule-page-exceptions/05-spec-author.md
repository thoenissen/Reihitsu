Role: spec author
Commit: 8d25803
Verdict: text written

Rows 1 to 3 of *Decisions taken* are written. No further passage needs to leave a page; the second reading found nine kinds of passage without an inventory row, all proposed to stay (below).

## Changed requirements

_None._ No spec is edited.

## Changed pages

| Page | Change | Requirement | Result |
|---|---|---|---|
| RH5030 | "The `break` that ends a `case` or `default` section needs none, unless it stands inside a block." | RH5030-001, SHARED-BLANK-004 | agrees |
| RH5020 | "… and a comment directly below another comment line need none." | RH5020-002, RH5020-003 | agrees |
| RH8201 | the sentence "A member of a base class is not reported just because …" is removed | RH8201-002 states it | nothing lost |

RH8201:19 keeps "A member only counts as an implementation when its own type implements the interface." Row 3 names one sentence, so only that one went. The spec checker calls the remaining sentence the lead-in of the removed one; see row 1 below.

## Further missed passages

Read again: all prose of the *Description*, *How to fix it*, and additional sections of all 354 rule pages. The *Why is this a problem?* sections were searched by keyword (report, rule, only, except, ignore, allow, leave alone, and similar words), not read in full. None of these passages is edited.

| # | Page and line | Text | Requirement | Proposed treatment | Reason |
|---|---|---|---|---|---|
| 1 | RH8201:19 | "A member only counts as an implementation when its own type implements the interface." | RH8201-002 | keep; the lead may remove it | true and one sentence, but without the removed one it adds little to the bullet above it |
| 2 | RH8201:31 | "The rule is satisfied as soon as the comment contains an `<inheritdoc/>` tag anywhere." | RH8201-001 | keep | form the rule accepts; it backs the advice to add a `<remarks>` |
| 3 | RH2008:39, RH2009:45, RH2111:39 | "A method with exactly that many lines is accepted." (RH2009: "exactly that complexity"; RH2111: "A type …") | RH2008-001 and RH2111-001 (SHARED-LINES-002), RH2009-001 (SHARED-LIMIT-002) | keep | defines the limit |
| 4 | RH7003:12 | "… reports a namespace only when it is the one declaration in its file and declares no namespace inside it" | RH7003-001, RH7003-002, RH7003-005 | keep | normal scope; rows 73 and 95 cover only its neighbours |
| 5 | RH7305:29+31, RH7305A:21+32+34 | RH7305A "stays silent on a type whose members are all of one kind", and its repetitions | RH7305A-002 | keep | the difference between the two rules, as row 76 |
| 6 | RH8308:20 | "… onto the next `///` line, where text after a finished tag is allowed" | RH8308-002 | keep | advice on the fix |
| 7 | RH8501:29 | "The value may be a string constant rather than a literal …" | RH8501-002 | keep | accepted form |
| 8 | RH8402:39 | "A header that needs no placeholders at all … is equally valid." | RH8402-002 | keep | configuration |
| 9 | RH5112:12+22, RH5401:20 | later members of a chain, or a longer expression, "may continue on following lines" | RH5112-001, RH5401-001 | keep | accepted layout, as rows 130 to 134 |

Not listed, because they say what the rule asks for and not what it leaves out: "A declaration counts as documented when it has a `<summary>` tag or uses `<inheritdoc/>`" on the documentation pages, and the layouts to choose from on RH5305 and RH5306.

## Examples for the tests

_None._

## Examples checked

No example on a page changed. Fixtures outside the repository, `scripts/apply-fix.sh`, LF and CRLF with the same result; `scripts/compile-fixture.sh` compiles all five:

- RH5030, exempt side: a section-ending `break` below an `if` block, below a braced section body, and below a `while` block in `default`: no-diagnostic.
- RH5030, other side: `case 1: { if (a > 0) { … } break; }` over several lines: reported and fixed.
- RH5020, exempt side: the first comment in a block, a `//` line below it, and a `//` line below a `/* */` line: no-diagnostic.
- RH5020, other side: a comment below `var x = 1; // trailing`, and a comment below code: each reported and fixed.

## Checks

- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`. No C# file changed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting.RuleDocumentation"`: 5 passed, 0 failed.
- The sentences were replaced as bytes, each found exactly once, so byte order marks and line endings are untouched; the diff is one line per page.

## Output questions

_None._

## Internal choices

- RH8201: only the sentence row 3 names is removed. Alternative: remove the whole line 19.

## Follow-up candidates

_None new._
