# Run: doc-element-end-tag

- Issue: thoenissen/Reihitsu#961 (`agent-filed`: goals are proposals).
- Branch: `claude/festive-rubin-r2wi7g` (designated by the session).
- Lane: behavior-change. Triage reclassified the issue as an extension; FMT-DOC-010 today keeps case 1 and FMT-DOC-009 leaves inline elements undecided, so requirements change and a change doc is due.
- Roles: all eight, plus the issue manager when there are candidates marked `issue`. None skipped.

## Intake check

`scripts/format.sh` on `main` (c0c1e29) with the issue's inputs: neither goal holds yet.

- Case 1 (summary whose second content line carries `</summary>`): left unchanged. A `<param>` and a `<returns>` of the same shape are left unchanged as well.
- Case 2 (`<b>` wrapping inside `<remarks>`): `<b>` is rebuilt, its start tag at the end of a prose line and its end tag on a line of its own. `<c>` behaves the same.

## Maintainer clarifications

The comments on thoenissen/Reihitsu#961 and thoenissen/Reihitsu#915 carry the agent footer, so they are proposals and not maintainer answers.

## Maintainer answers

The maintainer took the recommended option of all three output questions in 01-spec-author.md:

- **1A** - An end tag behind the last of several content lines gets a line of its own, in every laid-out element, nested ones included, whatever its length.
- **2A** - The same shape with one content line, in an element other than `<summary>`: the end tag moves down to its own line; the element is not joined.
- **3A** - Inline elements stay as written, wherever they stand. Complete list: `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, `u`. Every other element is laid out, `seealso` and unknown ones included. RH8307 no longer reports a wrapped inline element that stands outside every other element; an unknown element there is still reported.

The maintainer also took the recommended option of the second batch:

- **4A** (02-spec-author.md, question 1) - A moved end tag and a moved first content line take the indentation of the line where the start tag begins; also in the RH8305 and RH8307 fixes.
- **5A** (03-skeptic.md, question 1) - Content beside the end of a start tag that spans lines is laid out as for a start tag on one line; RH8307 stays silent on these shapes, as today.
- **6A** (03-skeptic.md, question 2) - Everything inside `<code>` stays as written, at any depth; only the tags of `<code>` itself are laid out.
- **7A** (03-skeptic.md, question 3) - The empty first line of an element whose end tag moves is dropped; an element whose end tag already has its own line keeps it.
- **8A** (04-spec-author.md, question 1) - Empty lines at the edge of a `<code>` sample go when the tags of `<code>` are laid out, as in every other element. A `<code>` whose tags already have their own lines keeps them.

- **9C** (question 9, the maintainer's own rule, confirmed against concrete outputs) - An element that starts right behind another element's end tag, with nothing but white space between them, moves to a `///` line of its own when it or the element before it spans several lines, nested or not. Two elements that each fit on one line stay together (RH8304 keeps reporting such elements that are not nested). Not affected: inline elements (3A), anything inside `<code>` (6A), and elements with text between them. This replaces both options of 07-implementer.md, item 1. The confirmed outputs, for one `<list type="bullet">`:

  ```csharp
  // input
  ///   <item>
  ///     First.
  ///     Second.</item><item>Third.
  ///     Fourth.</item>
  ///   <item><term>Name</term><description>Text.</description></item>

  // output
  ///   <item>
  ///     First.
  ///     Second.
  ///   </item>
  ///   <item>
  ///   Third.
  ///     Fourth.
  ///   </item>
  ///   <item><term>Name</term><description>Text.</description></item>
  ```

The maintainer took option A of questions 1 to 5 of 09-skeptic.md, asked as 10 to 14:

- **10A** - Whether an element spans several lines is judged by the result: elements the formatter joins onto one line stay together.
- **11A** - An element without an end tag (`<br/>`, `<hr/>`, `<include/>`) counts like any other, in front and behind; inline ones excepted.
- **12A** - An inline element in front counts as text: the element behind it stays on its line. RH8304 keeps reporting such pairs that are not nested.
- **13A** - The moved element is indented like the line on which the start tag of the element in front begins.
- **14A** - The RH8307 and RH8305 fixes indent the lines they move like the line, as written, on which the reported element's start tag begins.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | The five internal choices of 01-spec-author.md (judge by name, case-insensitively; when the end side applies; nested block elements; RH8307 not widened) | Accepted | They follow existing requirements and P11 | The outputs they touch are shown in the open questions or stay as today | – |
| 2 | Spec author | Internal choices of 02-spec-author.md (prefixed names, text beside a moved end tag, one block form, two requirements) | Accepted | 3A's list is complete; the formatter does not reflow prose | Prefixed names keep today's output; the rest follows FMT-DOC-009, FMT-DOC-011 and the change doc's shown outputs | b50a0a2 |
| 3 | Skeptic | Architecture finding: RH8307 and the formatter would both own the inline names, next to their copied misalignment predicate | One owner in `Reihitsu.Core` for the inline decision and the predicate; the registered cleanup `rh8307-misaligned-element-predicate-copy` joins as an adjacent fix and its entry is deleted | The narrow fix would add a second copy; the run changes both holders | Moves a decision, changes no output | - |
| 4 | Skeptic | Internal choices of 03-skeptic.md (line on which a start tag ends or starts; FMT-DOC-017 named alike in FMT-DOC-003, -004, -012, -013; RH8305 names FMT-DOC-016 and -017) | Take all; the start-tag wording follows the answer to question 5 | Precise wording | Wording only | - |
| 5 | Skeptic | Goals: block list of goal 2 and the label "bug fix" | Replaced by answer 3A; stated in the PR | Maintainer answer | Decided by 3A | - |
| 6 | Lead | Decision 2 took content beside the end of a multi-line start tag as internal | Withdrawn; asked as question 5 | It changes visible output | It does not hold; hence the question | - |
| 7 | Lead | Decision 3 after 5A: the predicates of the formatter and RH8307 differ in the start-tag line they compare with | One owner in `Reihitsu.Core` for the inline names and for finding the first content; the compared line is an argument or stays with each caller | 5A keeps RH8307 silent there | Output decided by 5A | - |
| 8 | Spec author | Answered pattern 4A: the end tag of a rebuilt element that already had its own line | Indented under its start tag too | Reason of 4A: the end tag stands under its start tag | Covered by 4A; list in the PR | b43a707 |
| 9 | Spec author | Answered pattern 5A: a summary whose start tag spans lines, an empty one included | Gets its three lines | Reason of 5A: same shape whether or not the start tag wraps | Covered by 5A; list in the PR | b43a707 |
| 10 | Spec author | Answered pattern 7A: several empty first lines | All go | Reason of 7A | Covered by 7A; list in the PR | b43a707 |
| 11 | Spec author | Other internal choices of 04-spec-author.md | Accepted | Consistent with decisions 1 and 2 | Prefixed and differently cased names follow the accepted comparison | b43a707 |
| 12 | Spec author | FMT-DOC-018 refers to FMT-DOC-011 for the empty edge lines of `<code>` | Accepted | Its `Why:` would otherwise contradict 8A | Decided by 8A | see 05-spec-author.md |
| 13 | Test implementer | An indented empty summary keeps `/// ` as its middle line | Accepted | FMT-DOC-019 indents only what moves | Output as on `main` | ed0318b |
| 14 | Implementer | Comment text lost: `///` right behind a start tag is dropped when the element is rebuilt (07-implementer.md, item 2) | Taken into the run as an adjacent fix, with a test | Drops comment text; one or two lines in the component the run changes; the run newly reaches it through 5A | The unchanged FMT-DOC-011 demands the text is kept | - |
| 15 | Implementer | Direct unit tests for the two new `Reihitsu.Core` members | Add them | Core tests cover the shared utilities directly | Tests only | - |
| 16 | Spec author | Answered pattern 4A: a start tag on a line that an end tag moves to, with text between the elements | The line's new indentation counts | Reason of 4A: the end tag stands under its start tag; the outputs of 9C show the same | Covered by 4A and 9C; list in the PR | 01f8293 |
| 17 | Spec author | Answered pattern 9C: `<summary>Total</summary><remarks>...` | `<remarks>` moves in the same run | The summary spans three lines once laid out; a second run must not change the output | Covered by 9C; list in the PR | 01f8293 |
| 18 | Spec author | Other internal choices of 08-spec-author.md | Accepted | Follow SHARED-FIX-006 and 9C; the character reference between elements keeps today's output for a rare class | Outputs as today or shown by 9C | 01f8293 |
| 19 | Lead | A second skeptic pass on the 9C amendment alone, before the batch is asked | Run it | 9C is a mechanism the first pass did not see; its questions belong in one batch | Process only | - |
| 20 | Skeptic | Two block elements nested in an inline one (`<i><para>...</para><para>...</para></i>`) | Separated like any other pair; gets a spec example | 9C says "nested or not"; the inline element's own wrap stays | Covered by 9C; list in the PR | - |
| 21 | Skeptic | SHARED-DIAG-010 and RH8304-001 state the RH8304 exception by one instance | State it by its cause | Also covers an inline element and an element behind `&#32;` | RH8304 reports as today | - |
| 22 | Test implementer | Fix All of RH8305 and RH8307 differs from the single fixes in document order (11-test-implementer.md, *Finding*) | In scope, repaired in this run | Introduced by 4A; SHARED-FIX-002 is unchanged and demands equality; the repository has a shared provider for document order (`DocumentOrderFixAllProvider`), so no new mechanism is due | SHARED-FIX-002 and 14A give the one output | - |
| 23 | Implementer | Optional parameter of `BuildReplacement` kept for four tests; row of the phase in `sdd/formatter-architecture.md` | Leave both as they are | The default means "not indented"; the row is still true | Internal | b19ee6f |
| 24 | Auditor | Finding 1: indentation of an element behind a rebuilt element with a tag that spans lines (17-auditor.md) | Form (b) for members 3 and 4: behind such an element, the rest of that line waits for the next round. Member 5 is excluded in FMT-DOC-019 by its cause | One cheap condition that reads the line again instead of computing it; member 5 would need more reasoning for a rare class, which `sdd/policy.md` refuses | Members 3 and 4 get the output FMT-DOC-019 already demands; member 5 is a refused rare class; name it in the PR | - |
| 25 | Implementer | `MaximumNormalizationRounds` raised from 16 to 64 (20-implementer.md) | Accepted, with a test that pins the shape needing it | Waiting costs rounds; the loop ends at the first round without a change, so ordinary comments pay nothing | One run now settles what needed two; FMT-PIPE-004 demands it | 76a3231 |
| 26 | Auditor | Finding 3: the exclusion in FMT-DOC-019 is stated too narrowly; it repeats the class of finding 1 | State it by its cause, text only; no code | Decision 24 already refuses the class | The output is the one decision 24 accepted | - |
| 27 | Spec checker, auditor | More than 64 elements that wait for each other need a second run | Dropped | Nobody writes it, and only more machinery would cover it | A bound on absurd input; `main` has the same bound at 16 nested levels | - |
| 28 | Lead | `main` moved by three commits after the audit | Merge, cleaner, then CI; no second audit or validator run | The only common file is the requirement-ID ledger, with independent entries, and the merge had no conflict | No output of this run is touched | the merge commit |

## Follow-up candidates

- `register` - RH8307 is silent on an end tag behind the last content line (02-spec-author.md). No corpus hit, no damage.
- `register` - RH8307 is silent on content beside the end of a start tag that spans lines (03-skeptic.md). No hit in `src/`, no damage.
- `register` - The RH8304 fix drops the indentation behind `///`, which the formatter keeps (08-spec-author.md). No hit in `src/`, no damage.
- `register` - RH8305 is silent on a summary whose wrapped start tag makes it span three lines, which the formatter now rewrites (14-spec-checker.md, finding 1). No hit in `src/`, no damage.

## State

Validator passed on 6c964fb (26-validator.md). `origin/main` a10fb12 merged. Running: cleaner on the merged tree (27). Then publishing: delete `squad/deferred/rh8307-misaligned-element-predicate-copy.md`, write the four `register` entries, the note, and the PR.
