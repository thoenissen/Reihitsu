Role: spec author
Commit: cba6c0e
Verdict: change doc written

This handover replaces `02-spec-author.md`. It carries decisions 6, 7, 8, and 10 of `00-lead.md`, with the skeptic's findings they name. Change doc: `sdd/changes/2026-12/comment-tail-member-fixes.md`, Status `Accepted`. No rule page changes: the fix is withheld for a corner case, which `general-notes.md` covers.

## Changed requirements

All of the run, against `origin/main`; "amended" marks what this handover changed.

- SHARED-FIX-020 — Where only a comment that spans several lines separates two members, the member fixes are withheld — added; amended: the condition is stated by its cause (a gap in which the fix separates the changed member from another one), with the enum comma, tokens of no member, top-level statements, local functions, and accessors
- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out (*Sharing a line*) — changed: points to SHARED-FIX-020
- SHARED-ATTR-026 — The separate-line fix separates the member from the member behind it — changed: points to SHARED-FIX-020; duplicate example removed
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of the list — changed: excepts SHARED-FIX-020; amended: names the comma behind an enum member
- RH2001-007 — The fix is withheld for a comment or directive inside the property — changed (new in this handover): its sentence on a comment behind the property points to SHARED-FIX-020
- RH5110-006 — A declaration directly behind comment text or its own label on its line is not reported — changed (new in this handover): its paragraph on what the fix does points to SHARED-FIX-020
- RH5111-005 — A comment or directive around the operator keeps the report and withholds the fix — changed: excepts SHARED-FIX-020 for a property declaration
- RH5113-005 — The fix is offered for a declaration that holds a shape the formatter refuses — changed: SHARED-FIX-020 withholds it
- SHARED-GETONLY-008 — The fix and a member that shares its line — clarified: refers to SHARED-FIX-020; behavior unchanged

## Examples for the tests

- SHARED-FIX-020, all fourteen examples. New: RH5517 withheld (`E`, `F`, `G`), RH5517 offered (`E`, `F`, `G`), RH5505 behind a top-level statement and behind a `using` directive, RH5513 on local functions.
- The change doc: sections 1 to 5 hold one input for each affected rule, side, and comment kind; section 6 holds the enum members (`E` to `G` withheld, `H` to `N` offered); section 7 holds the other neighbours that stay.
- `03-skeptic.md`, *Candidates the ten examples of SHARED-FIX-020 do not hold*: further cells (several comments or a directive in the gap, a member with siblings on both sides, Fix All next to a withheld member, U+2028 in the comment). They agree with the amended text.
- SHARED-GETONLY-008: unchanged examples; the existing tests tagged with it stay valid.

No existing test expects a fix that SHARED-FIX-020 withholds (searches of `02-spec-author.md` and `03-skeptic.md`).

## Today's outputs

`scripts/apply-fix.sh`, LF and CRLF, equal results. "Offered" means today, and that the change withholds it. The first four rows are taken over from `02-spec-author.md`.

| Position and comment | Offered today | Not offered today |
|---|---|---|
| Changed member in front of `/** c⏎d */` | RH2001, RH3202, RH3203, RH3205 to RH3207, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, the eleven attribute-placement rules | RH3209, RH3210, RH7101 |
| Changed member in front of `/* c⏎d */` | RH2001, RH5110, RH5111, RH5404, RH5408, RH5417 (on an accessor), the eleven, where the fix leaves the member's last line as written | the others, in every input run |
| Changed member behind `/** c⏎d */` | RH5113, the eleven | the others; RH5110 does not report |
| Changed member behind `/* c⏎d */` | RH3202, RH3203, RH3205 to RH3207, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, the eleven, where the fix leaves the comment's last line as written | RH2001 (in every input run), RH3209, RH3210, RH7101; RH5110 does not report |
| Enum member behind `, /** c⏎d */`, its first list (RH5517) | yes | – |
| Enum member behind `, /* c⏎d */`, its first list (RH5517) | where the list spans several lines, so the fix leaves the comment's lines as written | where the list is on the comment's closing line only |

The eleven: RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527.

Offered today and after the change:

- RH5517 on an enum member in front of the comma and the comment; on the line below the `*/`; behind a comment that starts a line of its own or stands behind the opening brace; and for a later list of an enum member behind the comma and the comment;
- the comment starts a line of its own (RH5113 and the eleven);
- a token of no other member in front of the comment: the opening brace, a `using` directive, the `;` of a file-scoped namespace, the `]` of a file attribute list (each run with RH5505 or RH5412; an extern alias directive was not run);
- a local function (RH5513, RH5110), a later list of an accessor (RH5530);
- the comment stands between two other members, or between members of the list around.

RH5517 offers no fix today, and is not affected, where the comment stands in front of the comma (`V /** c⏎d */, [A] W` and `[A] V /** c⏎d */, W`).

An enum member whose first list ends its line behind the comment (`V, /** c⏎d */ [A]⏎W`) is not reported.

## Examples checked

- SHARED-FIX-020, all 24 blocks — `scripts/compile-fixture.sh`: 23 compile; the top-level-statement block is parsed only: `error CS8805: Program using top-level statements must be an executable.`
- SHARED-FIX-020, new offered examples (RH5517, RH5505 behind `using`, RH5513) — `scripts/apply-fix.sh`: the result equals the output block.
- SHARED-FIX-020, new withheld examples (RH5517 `E`, `F`, `G`; RH5505 behind the top-level statement) — each is reported at the marked span and offered today; the change withholds it.
- SHARED-FIX-020, the other blocks — unchanged in this handover; checked in `02-spec-author.md`.
- Change doc, section 6 and the new inputs of section 7 — every block compiles, and the runner's result equals the *before* block, except the top-level-statement variant (described in one sentence, run, parsed only as above).
- Change doc, sections 1 to 5 — inputs and outputs unchanged, not run again.
- RH2001-007, RH5110-006, SHARED-ATTR-032 — no example changed.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers SHARED-FIX-020 yet. The run was made before a last change to one change-doc fixture (section 7, accessor), which touches no spec.

## Output questions

_None._

## Internal choices

- The cause is the gap, not the fix's actual edit in the input: a gap counts when the fix would separate the two members in it on one line, *supposing* the line where the chain starts begins with a member. The skeptic's wording, "the fix would write a line break between the two members if the gap stood on one line", alone would leave out a type written on one line (change doc, section 3), where the fix writes none, and which decision 3 withholds.
- A later list of an enum member behind the comma and the comment keeps its fix, for either comment kind. SHARED-ATTR-032, unchanged in this, has that fix leave the gap in front of the first list as written, also on one line; the skeptic states the same. The alternative is to withhold it with the first list's fix.
- An enum member behind a comma that stands on a line below the member in front (`V⏎, /** c⏎d */ [A] W`) is withheld like the others: SHARED-ATTR-032 breaks the line behind the comma there as well, and the check needs only the gap. The alternative is to keep the fix, because no other member shares the comment's first line.
- The ordinary-comment cell of decision 7 is the list that spans several lines; with a list on one line, SHARED-FIX-017 already withholds the fix.
- The neighbours are section 7 of the change doc now; the enum members got section 6.

## Follow-up candidates

_None._
