Role: skeptic
Commit: c75497b
Verdict: #2105: proceed; #2106: proceed

No output question is open. Every result below marked *observed* was produced at c75497b (production code equals `main` 6890905) with `scripts/format.sh --force` on fixtures outside the repository. Outputs of the finished change are derived from the spec; no code produces them yet.

## thoenissen/Reihitsu#2105

### Premise

Real, and reached by the CLI and whole-document formatting on ordinary code: `orderby a,⏎b` is a common way to write a clause. Observed: the later ordering stands four columns right of `orderby`. The breaks next to the comma have no owner in `JoinedGapUtilities.GetGap`, and no rewriter of `LineBreakPhase` names `OrderByClauseSyntax`. The code fixes RH5403, RH3202, and RH5102 reach it too, as the change doc shows.

No spec conflict. FMT-BREAK-048 excluded these gaps on answer 11A, which answer 4 of this run replaces. No analyzer judges the layout of orderings (`OrderByClauseSyntax`/`OrderingSyntax` occur only in RH3002, which is about parentheses), so FC-013 is not reached; the rewrite of analyzer-clean code is intended (P11). No corpus hit in `src/`.

### Mechanism and candidates

_N/A._ (behavior change)

### Breaking inputs

The decision has four parts: an ordering that spans lines as the phase leaves it, a break plus a comment, directive, or disabled text in one gap behind a comma, the side of the comma, and the column. A wrap can never turn a one-line surrounding construct into a multi-line one, because the clause already spans several lines whenever it is wrapped. A join can turn a multi-line one into a one-line one, so the surrounding-construct cells matter.

**Two existing tests assert the replaced behavior** and change with the run: `QueryClauseKeywordJoinTests.GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak` (its two `orderby` rows) and `QueryClauseAlignmentTests.LinesInsideAClauseAreContinuationLinesOfTheClause` (its `orderby` lines).

Trivia in the gap behind the comma (FC-003, FC-004, FC-019 to FC-021):

| Cell | Expected | Existing test |
|---|---|---|
| Break behind, in front, on both sides; with blank lines | joined | none found |
| `y, /* c */ -y`; `y /* c */, -y` | unchanged | support pinned by `UnsupportedUnownedGapCommentTests` (rows at 653, 654); layout: none found |
| `y⏎, /* c */ -y` | `y, /* c */ -y` | none found |
| `y, // c⏎-y`; `y⏎, // c⏎-y` | wrapped, comment behind the comma | none found |
| `y,⏎// c⏎-y`; `y,⏎/* c */ -y`; `y, /* c */⏎-y` | wrapped, comment where it is | none found |
| `y, /* a⏎b */ -y`, no other cause to wrap | not wrapped; an argument list does the same (observed) | none found |
| the same gap in a clause wrapped for another cause | break behind the comment's last line; an argument list does the same (observed) | none found |
| `y, /** c */ -y` on one line | see *Internal choices*, 1 | none found |
| `#pragma` pair, `#if`/`#endif` active and inactive, `#region`-free directive behind the comma | wrapped | none found |
| `y⏎+ 1,⏎⏎-y` (wrapped, blank line behind the comma) | the blank line stays; an argument list keeps it (observed) | none found |
| comment or multi-line comment between an ordering and a comma on a later line | refused, FMT-UNSUP-009 (observed) | pinned for lists |
| comment between `descending` and the comma | refused, FMT-UNSUP-017 (observed) | row at 261 and neighbours |

An ordering that spans several lines (FC-027), each as first, middle, and last of three orderings:

- kept: a binary wrap; a multi-line verbatim string; a multi-line raw string as a later ordering (its content and closing line have to follow the new column, FMT-RAW); a multi-line comment between two tokens of the ordering; `( // c⏎y)`;
- written by the phase in a one-line clause: a lambda block, an object initializer (`new { A = y }.A`), a switch expression, a nested conditional, a wrapped chain — all observed to span lines today;
- removed by a join, so no wrap: `-⏎y`, `y is⏎1`, `(int⏎?)y`, `F(y⏎.A)`, an inner `orderby z,⏎-z` in a one-line nested query;
- a nested query whose own clauses stand on several lines: the outer clause wraps, the inner one is decided alone;
- a single ordering over several lines: nothing changes.

Surrounding construct where the join removes the only line break (FMT-BREAK-063). Observed today for `where⏎-y > 1` in the same places: conditional and chain stay on one line, and that is the expected result here too:

| Place | Expected |
|---|---|
| `N(1, from … orderby y,⏎-y select y)` | list on one line |
| `q ? (from … orderby y,⏎-y select y).Count() : 2` | conditional on one line |
| `(from … orderby y,⏎-y select y).Where(…).ToList()` | chain on one line |
| `[(from … orderby y,⏎-y select y).Count(), 2]` | one element per line, the clause joined (FMT-BREAK-022 counts the break) |
| `xs[(from … ).Count()]`, a switch arm, an object initializer value, a lambda body, a statement header | joined |

Column (FMT-INDENT-041): `orderby` at the start of a line and behind other clauses on one line; inside an argument; in a hole of a `$"…"`, a `$@"…"` (also a hole on a later text line), and a `$"""…"""` string. Observed: argument lists in all three kinds of hole align under the first argument, while a later ordering in a raw-string hole keeps its written column today, so the raw-string hole is a real change. Before C# 11, a non-verbatim hole stays as written.

Also: LF and CRLF, a second pass (FC-010), an `orderby` behind `into` (a second query body), and deep nesting of queries inside orderings (FC-046: "does the ordering span lines" is asked once per level).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Line-break phase, indentation phase | must change |
| Precheck | must stay: a comment behind an ordering's comma is supported |
| Horizontal spacing | must stay (comma spacing) |
| Analyzers, rule pages, CLI | not involved |
| Code fixes | no code change; results change through the formatter |
| `Reihitsu.Core` | not involved |

### Refuse option

- Leaving the clause as written costs nothing, but the shape is common code and the maintainer chose the join twice.
- Declaring a comment or a directive behind an ordering's comma unsupported (span: from the comma to the next ordering's first token) would delete one of the two causes to wrap. The wrapped layout and its column would stay for an ordering over several lines. It would refuse `orderby a, // why⏎b`, which people write. Answer 6 decides its layout, so it is not reopened; not recommended.
- No narrower change gives the answered outputs.

### Output questions

_None._ The three rows of `00-lead.md` (1 to 3) follow their answers with one output each; the argument-list side of rows 2 and 3 was observed.

### Internal choices

1. **A documentation comment behind the comma on one line is not mentioned.** FMT-BREAK-073 says a comment on the line of both orderings "keeps nothing". For `orderby y, /** c */ -y` that is not the result: the documentation-comment phase runs first and moves the comment onto a line of its own. Observed: `orderby y,⏎⏎/** c */ -y`, and the same in an argument list. The line-break phase then finds a break and a comment in the gap, so the clause is wrapped and `/** c */` stands in the column of FMT-INDENT-041. One output follows from the phase order and answer 6. Recommendation: one sentence in FMT-BREAK-073, as FMT-BREAK-012 has for lists, a test cell, and a row under *Decisions taken*.
2. **The order of join and wrap inside the phase is free, but two facts bind it.** The surrounding constructs above are decided on the joined lines, while whether an ordering spans lines is known only after the rewriters that lay out its content. And a wrapped clause keeps the blank lines behind its commas. A join first and a wrap later would lose those blank lines. The blank-line cell above decides it.

### Issue goals

"The chosen output is a requirement with covering tests" — met by FMT-BREAK-073 and FMT-INDENT-041. Nothing to drop.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

### Premise

Real; the CLI and whole-document formatting reach it. Observed kept in: a field, property, event, base list, method's return type, conversion operator, local, `ref` local, `foreach`, `for`, `using`, `catch`, cast, `default`, `stackalloc`, array creation, object creation, `as`, type test, declaration and recursive pattern, `case` label, switch arm, lambda return type, using alias, `using static`, method group, invocation, conditional access, and interpolation hole. Already joined inside a list element and a constraint. No hit in `src/`; `thoenissen/Scruffy` was not searched.

Joining by hand gives the expected result of each: the hand-joined file is laid out as the change doc shows and a second pass changes nothing. The spacing phase adds no space in front of the three tokens. No join can change the parse, since the parser does not look at the line break.

No spec conflict. RH6015 and RH6011 do not report the joined output.

### Mechanism and candidates

_N/A._ (behavior change)

### Breaking inputs

**Three existing tests assert behavior that answer 9 replaces**; the input is refused after the change:

- `HorizontalSpacingTests.BlockCommentBeforeGenericBracketOnSameLineIsGluedToBracket`
- `HorizontalSpacingTests.BlockCommentBeforeGenericBracketOnContinuationLineKeepsGapUntouched`
- `UnsupportedOmittedTypeArgumentCommentTests.CommentOutsideAListOfOmittedTypeArgumentsIsSupported`, row `typeof(Dictionary /* c */ <,>)`

Owner nodes: `NullableTypeSyntax`, `PointerTypeSyntax`, `GenericNameSyntax` with its `TypeArgumentListSyntax`.

Join cells (none pinned unless named):

- every parent listed under *Premise*, plus an attribute's name, an explicit interface specifier, a type argument, a tuple element, a function-pointer parameter, a constraint;
- last token of the element type: a keyword, an identifier, `>` (`List<int>⏎?`), `]` (`int[]⏎?`), `)` (`(int, int)⏎?`), `*` (`int*⏎*`), and the `>` of a function-pointer type (`delegate*<int, void>⏎* g`), whose `*` is a pointer type's and joins;
- two joined gaps in a row: `int⏎?⏎n`, `int⏎?⏎[3]`, `A⏎.List⏎<int>`;
- the element inside a list: `ListElementInteriorJoinTests` (line 717) pins `M(int⏎? value)`; the constraint case is pinned by the `ConstraintClause*` tests;
- surrounding construct: `b ? new List⏎<int>() : c` and `case List⏎<int> q when …:` get one line; `[new List⏎<int>(), null]` gets one element per line (FMT-BREAK-022); `xs.OfType⏎<int>().Where(…).ToList()` stays on one line;
- the other side: `o is int⏎? 1 : 2`, `a⏎* b`, `class G⏎<T>`, `void N⏎<T>()`, `delegate⏎*<int, void>`, `delegate*⏎<int, void>`;
- using directives: the order of `using static X.G⏎<char>;`, `X.G<int>`, `X.G⏎<byte>` is the same as with joined names (observed), so the later join needs no second pass;
- RH5401 and RH5419 newly offered, LF and CRLF.

Trivia in each gap: `/* */`, `/** */`, `//`, `///`, `#pragma`, `#if` active and inactive, on one line and on a line of its own. Which reason is given, observed today and unchanged by the answer:

| Place of the comment | Today |
|---|---|
| cast, `typeof`, invocation, type argument, type test, recursive pattern, base type, constraint, attribute, using alias | formatted; refused with the new reason after the change |
| property, parameter, `foreach`, declaration pattern, lambda return type, conversion operator | FMT-UNSUP-024's reason, stays |
| local, field, `using` declaration, `delegate*<int /* c */ *, void> f` as a local | FMT-UNSUP-004's reason, stays |
| directive in a field with several declarators | FMT-UNSUP-010's reason, stays |
| in front of a type parameter list's `<` or a conditional's `?`; behind the `<` | formatted, stays supported |

Unsupported-shape classes: FC-038 — no phase or transform writes a comment into these gaps, and the documentation-comment phase runs behind the precheck; FC-039 — a type nested in a type argument, and a type inside a lambda inside an initializer value; FC-040 — `/** c */` in every documentation mode; FC-041 — a node-level target that is only the type argument list or only holds the token behind the gap is not refused; FC-042 — none found on `main`, as the change doc says; FC-043 — RH5403 with `Array.Empty /* c */ <int>()`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Line-break phase, precheck | must change |
| List-element join, constraint rewriter | must change: both join these gaps today and FMT-BREAK-074 becomes the one owner |
| Horizontal spacing, indentation | must stay |
| Code fixes | no code change; results and offers change through the formatter |
| Analyzers, rule pages | must stay; RH6011 and RH6015 change only their `Why:` |
| CLI | no code change; three new reason texts |
| `Reihitsu.Core` | not involved |

### Refuse option

- Leaving the wraps as written costs nothing and the class is rare, but the maintainer chose the join.
- The unsupported shape is declared (answer 9): span from the last token of the element type or the name to the `?`, `*`, or `<`; it saves one refusal per join and refuses nothing people commonly write.
- The existing helper is `JoinedGapUtilities.GetGap`: the joins and the precheck read it, and the list-element join leaves its gaps alone. No new mechanism is needed.

### Output questions

_None._

### Internal choices

1. **FMT-BREAK-074 excludes documentation comments for one of its three gaps only** ("A type argument list inside a documentation comment is no code"). A `cref` holds the other two as well: `<see cref="M(int⏎/// ?)"/>` and `Q(int⏎/// *)`. Observed: neither is changed or refused today, like a name's `.` and an array's `[` there. The cause is that nothing inside a documentation comment is code to this phase. Recommendation: say it for the whole requirement.
2. **The boundaries are stated by their cause.** The owner node decides both the join and the refusal, and the places in "Wherever the type or the name stands" are examples. The list of three gaps is complete by the maintainer's answer. The parts of a type it leaves out are the function-pointer head and the type parameter list, both already named in `01-spec-author.md`.

### Issue goals

"With covering tests, including a comment in the gap" — the comment is refused instead of keeping the break, by answer 9. Nothing to drop.

### Architecture findings

_None._ The gap `<`, `?` in a constraint and in a list element has a second and a third owner in the code today; the spec diff removes them, so the implementation has to as well.

### Follow-up candidates

- RH3103 (use shorthand for nullable types) writes `typeof(int /* b */?)` from `typeof(Nullable<int /* b */>)`, as RH3103-004 demands. After this change the formatter refuses the file the fix produced; for a declared type it does so on `main` already. Question: keep the fix (recommended) or withhold it where a comment stands behind the type argument. Damages no code; no corpus hit named (`src/` searched, `thoenissen/Scruffy` not). The refusal itself follows answer 9, so it is no output question of this run.

## Whole run

The prompt carried no intended fix or hoped-for verdict. No build or test run was needed.
