Role: spec author
Commit: 556bb9c
Verdict: spec written

I amended the draft (02-spec-author.md) to the maintainer's answers 3A, 4, 5A, and 6 as `00-lead.md` records them, and set the change doc `sdd/changes/2026-12/async-arrow-join.md` to `Status: Accepted`, as the prompt directs. The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Changed requirements

- FMT-BREAK-026 — The arrow of an expression-bodied member is on one line with its expression, and starts a line only behind a constraint clause or a constructor initializer — changed (title and text).
  - The expression always joins the `=>`'s line.
  - The placement of the `=>` is decided by the node the token in front of it ends:
    - Behind the last token of a `TypeParameterConstraintClauseSyntax` or a `ConstructorInitializerSyntax` (`: this(…)`, `: base(…)`), the `=>` starts a line of its own, with one line break and no blank line. This holds also where it was written on that line.
    - Behind every other token, the `=>` joins that token's line. That covers a name, an accessor keyword, a `]`, and a `)`, also the `)` of a parameter list over several lines.
  - The column comes from FMT-INDENT-034: one level deeper than the member's line, which is the clause's column (FMT-INDENT-017).
  - `Uses` gained FMT-INDENT-017 and FMT-INDENT-034.
  - The head example was rewritten: `where` written on the declaration's line, `where` with a blank line and the arrow alone, a wrapped parameter list, a local function, `: this(…)`, and `: base(…)`.
- RH5110-003 — The fix puts each constraint clause on its own line — changed (*Behind the last clause*, its `Why`, three examples).
  - The `=>` of an expression body is not part of the code the fix keeps. The arrow and the gaps on both sides of it are the formatter's, so the `=>` starts a line below the last clause and the expression joins it.
  - The expression keeps its code and its lines. Its later lines keep their offset to its first token.
  - Only a semicolon still stays behind the clause on its line.
- FMT-PIPE-014 (`pipeline.md`) and FMT-BREAK-031 (`line-breaks.md`) — only the wording of their pointer to FMT-BREAK-026 changed.

No ID was added or retired, and the code owners are unchanged. No rule page changes: no page under `documentation/rules/` shows an arrow behind a clause or an initializer.

## Examples for the tests

- FMT-BREAK-026: the head example is new. The other examples are unchanged from 02.
- RH5110-003, three examples:
  - same-line expression body, `M` and local `L`;
  - later line `M`, `N`, plus new `O`, where the arrow is alone with the expression below it;
  - the spans-lines pair: the left side falls back to a block body, and the right side keeps `2);` under `1`.

Effect on existing RH5110 tests in `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests`:
- `VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow` no longer changes. `main`'s `where T : class⏎        => 1+2;` is the new expected result. This reverses what 02 said.
- `VerifySpecificationExampleOfAnExpressionBodyBehindTheClauseIsKept`, `VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause`, and the test the skeptic found at line 1570 pin an arrow on the clause's line, so they change. I did not open the test at line 1570, so the test implementer should check that it really changes.

## Examples checked

Fixtures are in `/tmp/aaj4/`.
- FMT-BREAK-026 head example:
  - `scripts/compile-fixture.sh` on the input (`in/`) and the output (`out/`): both compile.
  - `scripts/format.sh` on the output (`run2/`): unchanged, apart from the file's final newline.
  - `scripts/format.sh` on the input (`run1/`, today's code): `where` and the initializer already go to their own lines. Today's result differs from the example's output only in the gaps at the five changed arrows: `RunAsync`, `StartAsync` (blank line and lone arrow), `GoAsync`, `: this(0)`, and `: base(0)`. `LocalAsync` already matches.
  - That run is the change doc's "Before". A script confirmed that the example blocks in the spec and the change doc equal the fixture files.
- RH5110-003:
  - `scripts/apply-fix.sh RH5110` on the inputs (`rhin/`, `fx/`, `rhdoc/`), LF and CRLF: all `fixed`.
  - Today's results: `M` and `N` on a later line already match the new output. `O` (lone arrow), the same-line pair, and the right-hand spans-lines example differ only at the arrow. The left-hand spans-lines example already falls back to a block body (unchanged).
  - `scripts/compile-fixture.sh` on the inputs and on the new outputs (`rhout/`, `rhdocout/`): all compile.
  - The new "After" results are not built yet.
- The blank line between a `where` and the `=>` (`bl/`): `main` keeps it. The new text removes it (see the internal choices).
- `scripts/test.sh --project architecture`: 331 passed.

## Output questions

_None._ All answers are in. Two consequences follow from the answers without the maintainer having seen them. I recommend recording them as covered rather than asking again:
- **A blank line in front of an arrow that starts a line is removed.** Answer 1A removed a blank line at the arrow (`GoAsync`), and 02's text already said "also where a blank line stands in it" for both gaps. The skeptic's RH5110 `e_blank_line` row follows too.
- **More expressions fall back to a block body in the RH5110 fix.** The `=>` now moves to the clause's indentation instead of behind the clause, so an expression body that spans lines shifts further left than before. More such expressions therefore hit FMT-PIPE-035's fallback, a block body as on `main`. The change doc names this under the RH5110 item. It is the existing fallback rule applied to the answer's layout.

## Internal choices

- **The cause is stated by node kind,** the token in front of the `=>` ending a constraint clause or a constructor initializer, rather than by "the head spans lines". The alternative contradicts answer 6, which treats a wrapped parameter list the other way.
- **In RH5110-003, the kept code of an expression body is its expression, not the `=>`.** That puts both arrow gaps with the formatter, which gives the maintainer's result for the lone-arrow input, and later lines keep their offset to the expression's first token. The alternative, offset to the `=>`, would leave a lone-arrow multi-line expression hanging left of its first token. No example shows that cell. The implementer may build it either way, as long as the outputs hold.
- **The change doc gained a decision for 5A** (neither shape declared unsupported) and alternatives for 3A's first reading, the wrapped-list row, the skeptic's RH5110 options A and C, and 5B. It has no `Special cases` section, because nothing is declared unsupported.

## Follow-up candidates

_None_ beyond the P11 new-rule candidate already in `00-lead.md`.
