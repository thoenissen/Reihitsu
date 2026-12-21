Role: spec author
Commit: 9c8879e
Verdict: #2103: spec written (one output question, 16, on two reason texts); #2104: spec written; #2108: spec written

Amendment on the second batch's answers (9A, 10A, 11A, 12B, 13A, 14A, 15A), the lead's decisions 3–7, and the skeptic's findings (`03-skeptic.md`). The change doc `sdd/changes/2026-12/token-alone-joins.md` is set to `Status: Accepted`, as the lead instructed. Two points need the lead before that acceptance holds (see *Output questions*): the reason texts of question 9's refused gaps were never shown (question 16), and the real output of 12B is `..(`, not the `.. (` the question showed. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the answers and decisions.

Fixtures are under `/tmp/sa4/`. Every *today* claim is `scripts/format.sh` on 9c8879e, run twice where stability is stated.

## thoenissen/Reihitsu#2103

### Changed requirements

- FMT-BREAK-070 — The keywords of a `yield`, a `goto`, or a directive's head join each other and what follows them — changed (title, list, the first condition, Why, a new `goto` example, the directive example), for 9A: it now also joins `goto`→label, `goto case`→value, `alias`→alias name, and the head's last keyword (`using`, `static`, `unsafe`)→the imported name. The Why records `using unsafe` as the answered pattern of 2A (decision 4).
- FMT-UNSUP-017 — changed: the intro names the gaps behind the head; two new rows, *A `goto`'s label or value* and *A directive's name*, with their reasons; the refused example gains `goto case /* c5 */ 2;`, `goto // c6⏎L;`, `extern alias /* c5 */ Bar;`, `using // c6⏎System.Text;`, `using static /* c7 */ System.Console;`.
- `sdd/formatter-architecture.md` — the precheck's eleventh shape and the line-break row name the gaps behind a `goto`'s or a directive's head.

### Examples for the tests

FMT-BREAK-070 (four examples: statements, `goto` label and value, directive heads with the names behind them, `else⏎if` on the other side); FMT-UNSUP-017's refused example *a comment between the keywords of a `yield` or a `goto` statement …* (two blocks).

### Examples checked

- FMT-BREAK-070, `goto` label and value: `/tmp/sa4/c/g.cs` (the output) stable under `scripts/format.sh`; today the input gives braced sections with the split kept (`/tmp/sa4/c/gin.cs`); input and output compile (`scripts/compile-fixture.sh /tmp/sa4/f`).
- FMT-BREAK-070, directive heads: the joined input formats to the example's output, which is stable (`/tmp/sa4/c/d.cs`); input and output compile but for `CS0430` (extern alias `Foo`) — parsed only.
- FMT-UNSUP-017, the two refused blocks (`/tmp/sa4/f/ref_stmt.cs`, `ref_dir.cs`): the statement block compiles; the directive block compiles but for `CS0430` (`Foo`, `Bar`) — parsed only. Locations unchanged: (10,22) and (1,8), counted by hand.

### Output questions

**16 · CLI · the reasons of the gaps question 9 declared unsupported** (not shown with question 9 or question 10)

Answer 9A refuses a comment or a directive behind a `goto`'s or a directive's head. Neither reason of question 10 nor question 3 names these gaps (`goto /* c */ L;` is not "between the keywords of … goto case …", and `using /* c */ System.Text;` is not "in front of the name of a using alias"). The rows are complete.

| Shape | Before (`main`) | After, A (recommended, the spec is written on it) | After, B |
|---|---|---|---|
| `extern alias /* c */ Foo;`, `using // c⏎System.Text;`, `global using /* c */ System;`, `using static /* c */ System.Math;` | formatted | `unsupported syntax: a comment or directive in front of the name of an extern alias or a using directive` | `unsupported syntax: a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias` (10A's text, unchanged) |
| `goto /* c */ L;`, `goto // c⏎L;`, `goto case /* c */ 2;` | formatted | `unsupported syntax: a comment or directive in front of the label or the value of a goto statement` | `unsupported syntax: a comment or directive between the keywords of yield return, yield break, goto case, or goto default` (3A's text, unchanged) |

Why A: each reason names the gap the user sees, as the answered reasons of question 10 do; B points the user at keywords the shape does not have between them. An answer of B changes only the two reason cells of FMT-UNSUP-017 (merging each new row into the row whose reason it takes) and the two text blocks in the change doc. The lead may instead treat A as the answered pattern of 10A ("each reason names the construct the user sees") — that is the lead's call; I set no `open question` verdict because tests can be written on A and only a string changes under B.

### Internal choices

- The directive-name row is a separate row from 10A's row, so a comment in front of a using alias's name (`using /* c */ X = …`, `using unsafe /* c */ P = …`) keeps 10A's reason, and one in front of an imported name gets the new one. Alternative: one row with the new reason for both — rejected, it would change 10A's answered text for the alias.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2104

### Changed requirements

- FMT-BREAK-072 — changed, for 12B: a new condition *Whatever pattern follows* (a slice's wrapped property pattern's `{` and parenthesized pattern's `(` join the `..`; behind `is`/`not` they keep their line), Why, and a new example.
- FMT-BREAK-022 — changed: its delimiter rule gains a second exception, the pattern of a slice pattern, whose first token FMT-BREAK-072 joins onto the `..`; its Why records the answer. Its list of joins whose removed line break still counts gains FMT-BREAK-071 and FMT-BREAK-072 (skeptic's matrix cell `[1⏎..⏎2]`: the list keeps one element per line, `[⏎1..2⏎]`; today's rule, now named for the new joins).
- FMT-UNSUP-017 — unchanged by this amendment for #2104; `xs[i /* c3 */ ..j]` is already in its refused example (decision 7).
- Change doc: the question-6 section names `xs[i /* c */ ..j]` as the answered pattern of 6A (decision 7); the Decisions record decisions 5 and 7 with their answers.

### Examples for the tests

FMT-BREAK-072's new example (slice with a wrapped property pattern and a wrapped parenthesized pattern).

### Examples checked

- FMT-BREAK-072, new example (`/tmp/sa4/e/in.cs`, `out.cs`): both compile (`scripts/compile-fixture.sh`). The output is **derived, not run**: today the input keeps the `..` alone with the `{` and `(` at column 16 (the change doc's *Before*, matching `/tmp/sa4/a/a.cs`). The derivation: the spacing of `.. {` and `..(` is today's output of the same patterns on one line (`/tmp/sa4/b/b.cs`: `..{ Length: 2 }` becomes `.. { Length: 2 }`, `..(not null)` stays); the content and closing-delimiter columns follow today's layout of a wrapped positional pattern joined to a slice's `..` (`..(⏎1,⏎2⏎)` in `/tmp/sa4/a/a.cs`: content at the delimiter's column + 4, the closer at the delimiter's column), and of a `case {` brace. The test implementer's test confirms the columns once built; a different column is a spec finding, not an output question, unless it moves the delimiter off the `..` line.

### Output questions

**12B's spacing, to note, not to ask again.** The skeptic's question 12 showed "`.. (` alike for `e`". The join writes no separator (FMT-BREAK-031) and FMT-SPACE-002 keeps it, so the output is `..(`, as `..(not null)` and `..(1, 2)` are today; `.. {` gets its space from the spacing phase as today. This is the same situation as decision 9 (spacing decided by an unchanged requirement); I wrote the spec and change doc on `..(` and recommend the lead record it like decision 9 and name it in the PR. If the lead holds that the maintainer chose `.. (`, it is a spacing change outside this run's requirements (thoenissen/Reihitsu#2358's territory).

### Internal choices

- 12B is stated as a second exception in FMT-BREAK-022, decided by the slice's `..` in front of the pattern, not as a widening of the `case`-label rule (*Checked and kept* in the change doc).

### Follow-up candidates

_None._ (The skeptic's candidate about the column-16 brace is gone under 12B.)

## thoenissen/Reihitsu#2108

### Changed requirements

- FMT-BREAK-009 — changed: the accessor bullet no longer points at FMT-BREAK-024; a new condition *The one owner of the gap* makes FMT-BREAK-009 the one owner of the gap in front of every listed `;`, the accessor's included, in a one-line list and a multi-line list alike (decision 3, spec side; decision 6 already in the list).
- FMT-BREAK-024 — changed: states that the gap in front of an accessor's `;` is FMT-BREAK-009's and that this requirement lays out the gaps between braces and accessors; the "line break the phase joins … does not count" list gains the one in front of an accessor's `;`, with `int T { [A] get⏎; set; }` → `int T { [A] get; set; }`; the Why records answer 13A.
- FMT-UNSUP-017 — changed: the declaration-`;` row is stated by its cause, "a `;` that FMT-BREAK-009 joins", and lists every member of FMT-BREAK-009 — the property initializer's and the bodyless accessor's `;` added (11A), and the field's and event field's, whose comment keeps FMT-UNSUP-004's reason (the paragraph on where the two meet says so, with `int _f /* c */;`); the Why records 11A and 15A (the exemption of a kept expression body's `;` reversed, RH3209/RH3210/RH5401/RH5419 then offer no fix); the refused example gains `get /* c8 */;` and `= 5 /* c9 */;` (the delegate's comment is now `c10`).
- RH5113-001 — clarified: its Why drops "which may wrap onto its own line" (14A's clause); the requirement is unchanged.
- `documentation/rules/RH5113.md` — the Description sentence shortened as answered (14A).
- `sdd/formatter-architecture.md`, precheck row — decision 3: "which `;` that ends a statement, a declaration, or a directive is a joined gap" is among the gaps `GetGap` states, fields and event fields included; no join keeps a list of its own; `DeclarationSemicolonLineBreakRewriter` and `AccessorListLayout` find the `;` they join through `GetGap`. The sentence "stated once in `JoinedGapUtilities.GetGap` … except for two" stays true only once the implementer moves those two joins onto `GetGap` (today they pick their declarations by their own visits and `CollapseAccessorTokensToSingleLine`); this is the structure decision 3 asks for, and the arch doc now states it as the target.

### Examples for the tests

FMT-UNSUP-017 (*a comment in front of the `;` of a declaration or a directive is refused*, now with `R` and `S`); FMT-BREAK-024's inline `int T { [A] get⏎; set; }`; the change doc's question-13 block (`int S { [Obsolete] get⏎; set; }`); the question-11 block.

### Examples checked

- FMT-UNSUP-017 refused `;` block (`/tmp/sa4/f/ref_semi.cs`): compiles; location (1,14) unchanged.
- Question 11 block (`/tmp/sa4/g/q11.cs`): today's output is the change doc's *Before* (`P`'s list spread, `Q` unchanged); location (3,17) counted by hand.
- Question 13 (`/tmp/sa4/g/acc.cs`): today's output is the change doc's *Before*; the *After* `int S { [Obsolete] get; set; }` is stable today (`acc_out.cs`); both compile.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-BREAK-070/071/072 only (no test tags them yet; the test implementer's), as after 02. The rule-page convention tests pass.

### Output questions

_None._

### Internal choices

- The declaration-`;` row of FMT-UNSUP-017 now includes the field's and event field's `;` (so the row equals FMT-BREAK-009's list and `GetGap` can state one gap), with FMT-UNSUP-004's reason winning where both refuse — no visible change, since FMT-UNSUP-004 already refuses every such comment with its own reason. Alternative: leave fields out of the row and out of `GetGap`, which keeps a second list beside FMT-BREAK-009's — the drift decision 3 removes.
- RH5113's spec keeps its scope (field, event field, delegate, property with initializer); the skeptic's RH5113 candidate stays with the lead (registered).

### Follow-up candidates

_None._

## Whole run

- Change doc: `Status: Accepted`; *Affected requirements* adds FMT-BREAK-022, FMT-BREAK-024, RH5113-001; *What* covers 9A, 12B, 11A/13A/15A; *Visible output changes* turns the three open sections into decided ones and adds questions 12–15; *Decisions* records 9A–15A and the answered patterns of decisions 4–7 next to the answers they follow; *Alternatives* adds the B options of 9–15; *Checked and kept* adds FMT-BREAK-022's `case` exception.
- No requirement ID added or retired; `requirement-ids.txt` unchanged.
- Skeptic findings not treated as spec gaps: the stale issue paths (decision 8, not spec); the trivia and parent matrices, FC-038 probes, and the pinned tests to flip (test implementer); the follow-up candidates (registered by the lead).
- Files: `sdd/changes/2026-12/token-alone-joins.md`, `sdd/formatter-architecture.md`, `sdd/specs/formatter/line-breaks-joins.md`, `sdd/specs/formatter/line-breaks-attributes-accessors.md`, `sdd/specs/formatter/line-breaks-lists-expressions.md`, `sdd/specs/formatter/unsupported-syntax.md`, `sdd/specs/analyzer/RH5113.md`, `documentation/rules/RH5113.md`.
