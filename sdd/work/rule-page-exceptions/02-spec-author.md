Role: spec author
Commit: cebe121
Verdict: text written

Row numbers are those of the inventory in `01-spec-author.md`. Three approved texts are written as shown although a spec or another page contradicts them (*Approved texts that do not fit*, 1 to 3); each needs a decision before the PR is published.

## Changed requirements

_None._ No spec is edited.

## Changed pages

99 files: 98 rule pages and `general-notes.md`. Every rule page of a row with the treatment `remove` or `shorten` is changed, and no other one; compared by script, planned set against `git diff --name-only`, no difference in either direction.

| Rows | Pages |
|---|---|
| 1 to 14 (Q1) | RH5001 to RH5021, RH5029 to RH5032, RH8303 |
| 15 to 25 (Q2) | RH3201, RH5010, RH5019 to RH5021, RH5029 to RH5032, RH8303 |
| 26 to 34, 38 to 42 (Q3) | RH2001, RH2004, RH2005, RH2101 to RH2103, RH8020 to RH8025, RH8028, RH8029, RH8032 to RH8034 |
| 43 to 53 (Q4) | RH5203, RH6003, RH6008 to RH6012, RH6014, RH6015, RH6017, RH6021, RH6023, RH6024 |
| 54, 55, 58, 61, 62, 66, 67, 71, 77, 80, 85 (Q5) | RH1002, RH5047, RH5105, RH5112, RH5201, RH5403, RH5417, RH6004, RH6024, RH7308, RH7501 |
| 87 to 89 (Q6) | RH5035, RH5038, RH5039, RH5043, RH5044 |
| 90 to 92 (Q7) | RH5023, RH5601, RH5602, `general-notes.md` |
| 96, 97 (Q9) | RH7103, RH7110 |
| 98 to 101, 103, 105 (Q10) | RH5408, RH5527, RH5530, RH5531 |
| 106 to 128, 129 (clear) | RH1001, RH1002, RH3001, RH3104, RH3204, RH4001, RH5301, RH6002, RH6018 to RH6020, RH7207, RH7302, RH7310, RH8202, RH8203, RH8303, RH8306, RH8309 |

Q8 (rows 93 to 95) and every other `keep` row: unchanged.

## Deviations from the shown texts

Wording changed without changing the meaning:

1. **RH5021**: "may follow without one" is written "may follow without a blank line". The sentence before it ends in "counts as a declaration", so "one" would read as "a declaration".
2. **RH4001**: "as in the migration files `20210501083748_InitialCreate.cs`" is written "migration file"; one file is named.

Placement the shown texts left open:

3. **RH8203**: the `cref` sentence stands at the end of the first paragraph of *How to fix it*, behind the advice on when to keep `<inheritdoc/>`, not at the end of the section behind "No code fix is offered".
4. **general-notes.md**: the new paragraph is the last one of its section, behind the example.

## Approved texts that do not fit

Written as shown. 1 to 3 are contradictions; 4 to 6 are imprecise only.

1. **RH2004**, "Members of an interface and partial methods are not reported." A type or delegate nested in an interface is a member of it and is reported (RH2004-004). The removed text said so. Confirmed with `scripts/apply-fix.sh --diagnostics-only RH2004`: `internal interface IExample { void Method(); class Nested { } }`, written over several lines, is reported on `Nested` only. Text that fits: "Members of an interface other than nested types, and partial methods, are not reported."
2. **RH5038**, "A comment inside the body of a lambda argument is not reported." This holds for a block body only (SHARED-COMMENT-006). Confirmed with `scripts/apply-fix.sh --diagnostics-only RH5038`: a comment inside `{ … }` of a lambda is not reported, a comment between `=>` and an expression body is. Text that fits: "A comment inside the block body of a lambda argument is not reported."
3. **general-notes.md**, "Rules about blank lines, tabs, and spaces do not report anything in it." RH8301 reports a tab, or a missing space, directly behind `///`; its page says so. Read from the page and not run. Text that fits: "Apart from the documentation rules (`RH8###`), rules about blank lines, tabs, and spaces do not report anything in it."
4. **RH1002**, "checked only as LINQ methods": the `Queryable` methods are LINQ methods too and are not reported (RH1002-003). The removed text named them.
5. **RH5030**, "The `break` that ends a `case` or `default` section needs none.": a `break` that ends the section from inside its block still needs the blank line (SHARED-BLANK-004), and RH7501 calls that one "the `break` that ends the section". RH5010 has the same sentence, but the sentence in front of it covers the block.
6. **RH7308**, "Nested types are not checked." means that a nested type is not judged as a member of the region. Its own regions are checked (RH7308-001). The removed text, "are out of scope", left the same doubt.

RH6017 has no "on the same line" in its main sentence, unlike the other pages of question 4 that only lose a sentence. It is written as question 4 states.

## Requirement coverage

The normative text of every requirement the inventory names for a `remove` or `shorten` row was read against the removed passage. Each states the behavior; no passage had to stay for lack of one. The two gaps of `01-spec-author.md` concern text that stays in the *Description* of RH5530 and RH5531.

## Checks

- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`. No C# file changed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting.RuleDocumentation"`: 5 passed, 0 failed, run again after the last page edit.
- Encoding, by script against `HEAD` for each changed file: byte order mark present or absent as before, no carriage return before or after, final line break as before.
- Structure, by script on each changed page: no empty section, no doubled blank line, no heading or footer glued to text, no trailing whitespace.
- Headings: no *Exceptions*, *Exclusions*, *Exemptions*, *Compliant by exemption*, or *Not reported* heading is left under `documentation/rules/`.
- Dangling references: the changed pages were searched for "these/those cases, positions, exceptions, exemptions, forms", "exempt", "exception", "exclusion", "as well", and "listed/described/shown above/below". Every hit refers to text that is still there, such as the verb list on RH8306.
- Links: no `.md` or `.cs` file of the repository links to a heading of a rule page or of `general-notes.md`.
- Examples: the ones that only illustrated removed text are gone (RH2001, RH3201, RH4001, RH7310).

## Examples for the tests

_None._

## Examples checked

- RH2004 and RH5038 fixtures as described under *Approved texts that do not fit*; both parse, with the same diagnostics for LF and CRLF.
- The *Violation* and *Correction* examples of the changed pages are unchanged and covered by the test run above.

## Output questions

_None new._ Points 1 to 3 under *Approved texts that do not fit* change the wording of an answered text on a visible surface; the lead decides how they are settled.

## Internal choices

- A shown text that contradicts a spec is written as shown and reported. The alternative, writing the text that fits, would change the meaning of an answered text without a decision.

## Follow-up candidates

- **RH5530-001, RH5531-002: clarify one-line owners whose accessor has a body, and one-line events** (from `01-spec-author.md`). It damages no user code; the behavior matches the pages. `no corpus hit`: a search for an attribute list in front of an accessor, and for an event with accessors on one line, finds nothing in `src/` (1004 C# files) and nothing in `thoenissen/Scruffy` at `ff4b126` (999 C# files).
- **`create-rule-doc.md`, *Rule page vs. general notes***: the list of behaviors that `general-notes.md` owns does not name the new statement on the text of strings and comments, so a later page author may write it on a rule page again. A process document, which the filter does not hold back.
