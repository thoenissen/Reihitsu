Role: spec author
Commit: a69b5b1
Verdict: text written

## Changed requirements

Only the `Why:` text changed in each; no normative sentence, example, ID, or output changed. "P" lines give what each statement was verified against. Fixtures are under `/tmp/fx/<name>/a.cs` (outside the repository); rules were run with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF, and the same files were formatted with `scripts/format.sh` on a copy.

- FMT-BREAK-009 — `;` joins the line in front of it — clarified: RH5113 covers field, event field, delegate, property with initializer, and nothing else.
  - P: RH5113-001; the analyzer registers `FieldDeclaration`, `EventFieldDeclaration`, `DelegateDeclaration`, `PropertyDeclaration` only. Fixture `5113`: reported at the field, the const field, the event field, the property initializer, the delegate (5); silent at extern alias, using, accessor, method, constructor, constrained method, expression-bodied property and indexer, event accessors, record, class. The formatter joined all.
- FMT-BREAK-011 — parameter lists hug their declaration — clarified: RH5107 and RH5106 cover every parenthesized list, RH5105 all but a parenthesized lambda's; none covers an indexer; RH5419 only expression-bodied indexers.
  - P: RH5105-001, RH5106-001, RH5107-001 and their non-goals, RH5419-001 and its non-goals. Fixture `5105` (class, struct, record, record struct, union, extension, delegate, constructor, finalizer, method, operator, conversion, local function, anonymous method, lambda, two indexers): RH5105 14, RH5106 15, RH5107 12 (single-parameter and empty lists have no comma); the lambda is absent only from RH5105; no indexer in any of the three. RH5419 reports the expression-bodied indexer, not the one with an accessor list; fixture `5401` shows `int this⏎[ulong a] => 1;` silent. The formatter laid out all.
- FMT-BREAK-016 — assignments keep target, operator, value together — clarified: the constructs RH5111 reports, that it also reports gaps with a comment or directive, that it does not report compound assignments.
  - P: RH5111-001, RH5111-002, RH5111-005, its non-goals, SHARED-DIAG-010. Fixture `5111`: 22 diagnostics, at enum member, field, event field, property, parameter, lambda parameter default, locals, const, using declaration, statement assignment, object and `with` initializer member, nested assignments, comment and `#pragma` gaps; silent at `+=`, the using alias, the anonymous-object member, the `let` clause. `/tmp/f2/5111` is the same file without the comment gaps, which the formatter otherwise refuses; it joined all but the `#pragma` gap.
- FMT-BREAK-017 — binary operators start the continuation line — clarified: RH5302 covers `&&` and `||` at a line end, and also a column that is indentation's.
  - P: RH5302-001, RH5302-002, its non-goals. Fixture `5302`: reported at trailing `&&`, trailing `||`, `&&` starting a line off its column, trailing `&&` with a comment behind it; silent at trailing `&`, `+`, `??`, `==`, `as`, pattern `or`. The formatter moved them all (`/tmp/f2/5302`, without the comment line).
- FMT-BREAK-023 — each generic constraint starts its own line — clarified: the declarations RH5110 covers, the column it also checks, the record struct and the comment/label case it leaves out.
  - P: RH5110-001, RH5110-006, `sdd/README.md` P11 (record struct). Fixture `5110`: 12 diagnostics; silent at `record struct RS<T> where`, `/* c */ class G<T> where`, `label: void L<V>() where`, `/* d */ void N<U>() where`. The formatter moved every clause.
- FMT-BREAK-024 — simple auto-property accessor lists — clarified: RH5408 covers properties only, also reports a wrapped `=` or `;`, and is silent on a wrapped signature, a wrapped value, and a comment or directive inside the initializer or at a line break in front of its `=`.
  - P: RH5408-001 to RH5408-003 and its non-goals. Fixture `5408`: reported A, B (`⏎= 5`), B2 (`⏎;`), H (`get⏎;`), and the interface and abstract property; silent at D (wrapped signature), E and J (value over several lines), F (attribute), G (comment), both indexers. Fixture `/tmp/f4/x`: silent at `} // v⏎= 1;`, `= N(1 /* c */);`, and a `#pragma` in front of `=`; the control F is reported. The formatter put the list of each on one line, except F and G of `5408`.
- FMT-BREAK-026 — arrow of an expression-bodied member — clarified: what RH5401 and RH5419 measure against, and that RH5419 also reports a wrapped parameter list.
  - P: RH5401-001, RH5419-001. Fixture `5401`: RH5401 reports `⏎=> 1`, `=>⏎1`, and the arrow behind a comment, not `int⏎D => 1` or a continued expression; RH5419 reports the wrapped arrow, the wrapped expression, and two wrapped parameter lists. Neither reports the wrapped accessor arrows.
- FMT-BREAK-027 — attribute lists of declarations — clarified: each placement rule covers one target; what no placement rule checks; the wrapped property whose accessor list is reported although the formatter keeps it inline.
  - P: SHARED-ATTR-001 to SHARED-ATTR-006, SHARED-ATTR-027, SHARED-ATTR-028, RH5530-001. Fixture `attr`, all placement rules (odd IDs RH5501 to RH5527, and RH5530): reported on every declaration kind, and on `int⏎W { [A] get; set; }` (RH5530) and `int⏎W2 { [return: A] get; set; }` (RH5527), which the formatter keeps inline; silent at both type parameters' lists, `[foo: A]`, `[param: A]` on a method and an accessor, and the lambda. RH5529, the type-parameter rule, checks the list shape only. Fixture `/tmp/f2/attrc`: `[A] /* c */ class C`, `[A] /* c */ void R()` are silent, and the formatter starts the declaration's line behind the comment.
- FMT-BREAK-069 — a comment between an attribute list's brackets — clarified: "report the same placements" replaced by what the rules compare (SHARED-ATTR-004). Not named by the issue; see Internal choices.
- FMT-STRUCT-001 — `if` and `else` bodies are braced — clarified: RH5405 one-line bodies, RH5406 bodies over several lines, RH5407 mixed branches, and bodies a directive keeps unbraced.
  - P: SHARED-BRACE-001, SHARED-BRACE-003, RH5405-001, RH5406-001, RH5407-001, FMT-STRUCT-003. Fixture `5405`: RH5405 6, RH5406 3, RH5407 1 (also reported by RH5405); the body behind `#if DEBUG … #else` is reported by RH5405 and left unbraced by the formatter. Fixture `/tmp/f3/x`: bodies behind a directive reported by RH5406 and by RH5407.

`Uses` of `line-breaks-attributes-accessors.md` gained SHARED-ATTR-002 and SHARED-ATTR-005.

`scripts/test.sh --project architecture`: 331 passed, 0 failed. After one last wording edit of FMT-BREAK-024, the spec and work-folder tests passed again.
`LANE CHECK: confirmed — claimed docs, diff needs docs`

## Examples for the tests

_None._ No example changed.

## Examples checked

_None changed._ The fixtures above compile under `scripts/compile-fixture.sh`, except `5113` (CS0430, the extern alias has no reference) and `attr` (CS0305 and CS0563, the operator of a generic class names `C` without its type argument); both parse, and no conclusion depends on the errors.

## Output questions

_None._

## Internal choices

- FMT-BREAK-069 carried the same claim in the same file as FMT-BREAK-027, so it was corrected too; the alternative is to leave it, as the issue does not list it.
- The rules are described in words, without their requirement IDs, except where the attribute text already cited `SHARED-ATTR` IDs; the alternative cites the IDs and grows five `Uses` rows.
- FMT-BREAK-016 says RH5111 reports "a simple assignment" without a restriction, because the rule reports nested ones as well; RH5111-001 names only expression statements and object-initializer members (first follow-up candidate).
- The one mismatch in the other direction, an accessor's list in a property wrapped in front of its accessor list (FMT-BREAK-027), is stated because SHARED-ATTR-006 already decides it.
- No change doc: only `Why:` text changes, and nothing visible does.

## Follow-up candidates

- **RH5111-001 is narrower than the rule.** It names a simple assignment "that forms an expression statement or a member of an object initializer"; the analyzer registers every `SimpleAssignmentExpression` and also reports, for example, `Console.WriteLine(x⏎= 5)`, `y = x⏎= 4`, `() => x⏎= 7`, and a `for` initializer or incrementor. The formatter joins all of them, so the output does not look wrong; this is a gap in the spec text. A clarification needs a covering test, so it does not fit the docs lane. Damages no user code; corpus not searched for the shape.
- **The `Why:` of SHARED-ATTR-005 is wrong about the formatter.** It says the formatter does not split across a comment behind an attribute list. For `[A] /* c */ class C`, the formatter writes `[A] /* c */⏎class C` (FMT-BREAK-069 states it too), and the attribute placement rules stay silent on the input. The `Why:` is a text correction; whether the rules should report the declaration case is the rules' own gap under P11. Damages no user code; no corpus hit for a comment directly behind a `]` on a declaration's line in this repository's `src/`; `thoenissen/Scruffy` not searched.
