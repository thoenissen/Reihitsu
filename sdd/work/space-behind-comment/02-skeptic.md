Role: skeptic
Commit: 6b6fbfa (production code as on `main`; nothing is built yet)
Verdict: #2040: proceed; #1556: proceed

No output question is open. Two things must be done before or while the tests are written: correct one false sentence in the change doc (`Breaking inputs`, C1), and move the inputs, not only the expected values, of 50 existing tests (`Breaking inputs`, T1).

How the results below were obtained: today's output with `scripts/format.sh`; diagnostics with `scripts/apply-fix.sh --diagnostics-only`. "Trial" means a throwaway copy of the tree outside the repository in which only the decided gap was changed, used to find inputs that break FMT-SPACE-045 as drafted; the copy is deleted. A trial result shows where to look. It is no source of expected values: those come from the spec (FC-035).

## thoenissen/Reihitsu#2040

### Premise

Real. Whole-document formatting (the CLI) reaches it: `HorizontalSpacingRewriter.VisitToken` sets the whitespace at the end of the left token's trailing trivia to what `SpacingPolicy` decides for the token pair, and `NoSpaceSpacingRule` answers 0 as soon as the left token is a `(`, `[`, generic `<`, or `->`, without looking at a comment between them. Run: `N(/* lead */ static (int x) => x + 1);` gives `N(/* lead */static (int x) => x + 1);`, the same under LF and CRLF, stable on a second pass.

It is a behavior change, not a defect against a requirement: the example of FMT-SPACE-013 on `main` stated the tight output. One thing does speak for a defect: in front of a `{`, today's output is reported by a rule and the rule's fix and the formatter undo each other (C1). The change removes that.

Corpus: no file under `src/` holds a comment behind one of these brackets (`rg`). Scruffy was not checked. In an argument list the shape violates RH5038 anyway, so it is rare by definition.

### Mechanism and candidates

The gap behind a comment gets the decision of the pair around the comment, although the left half of that decision ("tight behind a bracket") is about the token next to the bracket, which is the comment. Membership: the left token alone asks for no space, and the comment is in its trailing trivia.

Dispatch: `NoSpaceSpacingRule.HasNoSpaceAfter` first, then the ordered list in `SpacingPolicy`. Every left token whose own rule gives 0:

| Left token | Comment behind it reaches the phase? | Result |
|---|---|---|
| `(`, `[` | yes | member |
| `<` of type arguments, type parameters, function pointer | yes; in a declaration's type (FMT-UNSUP-024) and in front of omitted type arguments (FMT-UNSUP-018) the file is refused | member |
| `->` of a pointer member access | yes | member |
| `,` of an interpolation alignment | yes | stays tight (FMT-SPACE-008); `{a,/* d */ 3}` is reported by RH6002 (run), so the exclusion is right |
| `,` of a rank specifier or an unbound generic | rank: the token behind is `,` or `]`; unbound: refused | not affected |
| prefix operators, `.`, `?.`, `?[`, `::`, range `..`, `with` of a collection element, `new` in front of `(` or `[` | no: each run, each refused as unsupported | not affected |
| keyword in front of its own `(` (`typeof /* c */ (int)`) | yes | the right token asks for none; stays |

Every right token that asks for none and can stand behind one of the four: `)`, `]`, `,`, `;`, and the `..` of a range without a left operand. The `>` occurs only in the refused `List</* c */>`. So the list in FMT-SPACE-045 is complete, and the `..` is the only right token whose own rule (FMT-SPACE-040) gives 0 and which still gets the space; the draft names it. Decision 4 of the lead is covered by the answers: `F(a, /* c */ ..2)` keeps its space today, and "reads like every later one" allows no second output.

### Breaking inputs

**C1 — the change doc's last sentence of "Code fixes" is wrong.** It says "the spacing rules report neither form behind such a comment". RH6009 reports the tight form in front of a property pattern's `{`:

```csharp
class C
{
    bool M(object o, int a)
    {
        var s = $"{a,/* d */ 3}";

        return o is (/* c */ { });
    }
}
```

- `scripts/format.sh` today: `return o is (/* c */{ });`.
- `scripts/apply-fix.sh --diagnostics-only RH6009` on that output: `P.cs(7,29)-(7,30): RH6009: Opening braces must be spaced correctly`; on the input: nothing.
- `scripts/apply-fix.sh RH6009` on that output writes `(/* c */ { })`, which the formatter turns back (FC-012, FC-013).

With the space, the formatter's output is clean. No rule's behavior changes, so "no diagnostic and no rule page changes" can stay; the reason must name this case, and the case belongs in the doc as a point for the change. The lead's note in `00-lead.md` ("no rule RH6001 to RH6024 reports the space behind a comment") is about the spaced form and holds. FMT-SPACE-045 would gain from `is (/* c */ { })` as an example.

**T1 — the spec author's list of affected tests misses most of them.** The trial run of the formatter, analyzer, and CLI test projects had 72 failing tests (62, 8, 2); every other test passed. The 59 formatter tests that print both full texts differ only in the space and in lines aligned to the code behind the comment, which move by exactly one column, and their new outputs were stable on a second trial pass. Failing test, by file:

- `HoleAnchorInStatementColumnAlignmentTests`, `LambdaHoleAnchorInStatementColumnAlignmentTests`, `HoleAnchorOnUnmovedLineAlignmentTests`: 50 tests of the form `K {M(/* one` / `aaaaa */delegate { … })}`. **Not on the list, and an updated expected value is not enough.** Each one puts the anchor in a chosen column (statement column 8, one left, one right, the shift column, one block deeper) by the length of the comment's last line. The new space moves the anchor one column to the right, so the "in column 8" test would then test column 9, and the boundary column would lose its test (FC-003, FC-034). The comment in the input has to become one character shorter so that the anchor's output column, which the test names and its summary states, stays the same. Then the expected block columns stay as they are, and only the comment line changes. `AnonymousMethodBehindSpacedCommentEndLineLeftOfShiftIsAlignedUnderDelegate` also states in its summary that the anchor "loses the space".
- Not on the list: `ListWrapByElementsTests` 1130, `ConstraintClauseLineBreakTests` 1348, `ParenthesizedNestedConditionalLayoutTests` 945, `HorizontalSpacingRequirementTests` 802 (the spec example of FMT-SPACE-013), `IndexerParameterListJoinTests` 1132 (only its row for the documentation mode `None`), `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests` 991 (its summary says the space is removed).
- On the list and confirmed: `AttributeListStructuralFinalOutputTests`, `FieldDeclarationSplitTests` (two), `IndexerParameterListJoinTests` 910, `MultiLineCommentGapSpacingTests` (its name says `…IsRemovedAsBehindSingleLineComment`), `UnsupportedDeclarationHeadCommentTests` 233, `UnsupportedTypePartCommentTests` 218, RH2001 trivia tests, RH5111 fix-guard tests, RH5112, RH7101 (two), and both CLI tests.
- On the list but still passing, so no expected value there changes: `UnsupportedDeclarationHeadCommentTests` 540-542, `UnsupportedUnownedGapCommentTests` 631 and 635, `UnsupportedLinkDotNameCommentTests` 310 and 919. Where such a text copies an updated spec example, it has to follow the example.

**Candidate inputs.** Outputs are what FMT-SPACE-045 gives; the trial agreed with each, was stable on a second pass, and gave the same for the input written tight. "None found" means that `rg` found no test that pins the new value.

Token in front of the comment × token behind it (FC-016, FC-027):

| Case | Input → output | Existing test |
|---|---|---|
| `(` of each list or header: arguments, parameters, attribute arguments, tuple, tuple type, cast, parenthesized expression, `if`, `while`, `for`, `foreach`, `lock`, `using`, `switch`, `catch`, `when`, `typeof`, `default`, `nameof`, `sizeof`, `checked`, lambda and `delegate` parameters, positional and parenthesized pattern, primary constructor, `extension`, `with(…)` element | `(/* c */ x` keeps its space, `(/* c */x` gets it | none found |
| `[`: attribute list also with a target (`[/* c */ assembly: …]`), a parameter's and a type parameter's attribute list, indexer, element access and `?[`, array size, `stackalloc`, collection expression, list pattern, dictionary initializer key, calling convention | same | none found |
| `<`: type arguments, type parameters also with `in` or attributes, function pointer; base list and constraint clause | same | none found |
| `->` | `p->/* c */V` → `p->/* c */ V` | none found |
| Behind it a token with a rule of its own | `(/* c */ -a)`, `(/* c */ > 1, _)`, `(/* c */ { })`, `(/* c */ [A] int a)`, `(/* c */ (int x) => x)`, `b[/* c */ ^1]`, `[/* c */ .., 1]`, `[/* c */ ..b]` (the spread's own gap then follows FMT-SPACE-044) | none found |
| Behind it the `..` of a range without a left operand | `b[/* c */ ..2]`, `b[/* c */ ..]`, `b[/* c */ ..^1]` | none found |
| Behind it a token that asks for none (FC-003) | `M(/* c */ )` → `M(/* c */)`; `[/* c */ ]` → `[/* c */]` as expression and as pattern; `for (/* c */ ; ; )` → `for (/* c */;;)`; `typeof(int[/* c */ ,])` → `typeof(int[/* c */,])` | rank without size and `for` appear as inputs in `UnsupportedDeclarationTypeCommentTests` and `UnsupportedJoinedGapCommentTests`; output: none found |
| Alignment comma | `{a,/* d */ 3}` → `{a,/* d */3}` | `InterpolationAlignmentSpacingReproTests` 371-380 |

*Trivia in a gap* (the gap the change edits; FC-019, FC-020, FC-021):

| Cell | Expected | Existing test |
|---|---|---|
| no comment: `M( a)` | `M(a)` | FMT-SPACE-004 tests |
| `/* */` on one line; several spaces behind it; `/**/`; `/***/` | one space | none found |
| two comments: `/* a *//* b */a`, `/* a */  /* b */  a` | one space behind the last one, the gap between them only collapsed | none found |
| `/* */` over two lines, code behind `*/` | one space behind `*/` | T1 |
| space in front of the comment: `M( /* c */a)` | `M( /* c */ a)` | `HorizontalSpacingRequirementTests` 802 |
| `/** */` in front of a node | on its own line. Run in about 100 positions of the tables above; none left a gap on one line, so the draft's claim holds | `IndexerParameterListJoinTests` 1132 for `[` |
| `/** */` in front of `)`, `]`, `,`, `;`; `M(/* c */ /** d */ )` | no space behind it (FMT-SPACE-014) | none found |
| `/* c */ /** d */ a` | `M(/* c */`, then `/** d */ a` on the next line | none found |
| `/* c */ // d` with the argument on the next line; `/* c */` followed by `#if`/`#else`/`#endif` | left as written (FMT-SPACE-001) | none found |
| line break between the bracket and the comment, or between the comment and the code | left as written; the line-break phase joins none of these gaps, run for 20 brackets | none found |

Layout that depends on the column of the code (FC-010, FC-012), stable after one pass in the trial:

- wrapped arguments, a wrapped condition, a chain, a switch expression, a ternary, a block lambda, an object initializer, and a raw string with holes behind `(/* c */`: everything aligned to the code moves one column, and later arguments stay aligned under the comment;
- a call whose last token ends in column 150 without the space and 151 with it: it now wraps (FMT-BREAK-077). None found that combines the two;
- LF and CRLF give the same text.

Rules on the new output (FC-013): 67 rules (RH5101-RH5116, RH5201-RH5206, RH5301-RH5308, RH5403, RH5404, RH5411-RH5419, RH5038, RH6001-RH6024, RH3201) were run on today's and on the trial's output of the same files. The only difference is RH6009, which disappears (C1).

Code fixes (FC-007, FC-028), trial, LF and CRLF: RH3202, RH7101, RH5111, RH5302, RH5303, RH5305, RH5308, RH5206, RH3004, RH3005, RH3103, RH3001, and RH5403 all converged on a file full of such comments. RH3202 kept `int N(/* c */int a, …)` and wrote `return N(/* c */ a);`, as the change doc says.

Classes that do not reach the change: FC-006 (a space behind `*/` cannot join or split a token), FC-011, FC-038 (the gap is no declared shape). The other matrices of *Matrices for every change* do not apply: no token is removed, no node is built, no element is picked.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, horizontal spacing phase | must change |
| Other formatter phases, precheck | must stay |
| Code fixes that lay code out with the formatter | results change with it; no code change |
| Code fixes that edit text only (RH3001, RH3002, RH3103, RH3105) | must stay |
| Analyzers, diagnostics, resource texts | must stay |
| Rule pages | not involved; no page shows such a comment |
| `Reihitsu.Core` | not involved |
| CLI, Playground | output changes with the formatter; `--check` newly reports files that hold the tight form |
| Specs | done in the draft; C1 in the change doc |
| Tests | must change, T1 |

### Refuse option

- Leave the gap as the author wrote it: about the same size as the requested change, and the maintainer rejected it (question 1, B).
- No change: no code, but the RH6009 loop of C1 stays, and the maintainer rejected it (question 1, C).
- Declare the shape unsupported (a comment from behind an opening `(`, `[`, generic `<`, or `->` up to the next token on the line): it would delete no special case, because no phase has one for it, and it would refuse files with `F(/* name: */ value)` and `F(/* none */)`, which people write. A shape that deletes nothing is not declared (`sdd/policy.md`), so this is no escalation 10.
- Size: the class is rare, but the change is one more check of the token kinds and the trivia at hand, with no new mechanism, so *Special cases do not grow the source* does not argue against it.

### Output questions

_None._

### Internal choices

- Which statement says "the token behind the comment takes no space". Today `NoSpaceSpacingRule` answers for both tokens at once. A second list of right tokens next to it would be a private copy of the same policy (FC-015). Recommended: one statement of the right-hand half that both decisions read.
- A comment behind the bracket in the leading trivia of the next token that is no documentation comment: the parser does not produce it on one line, no phase and none of the fixes above builds it, and FMT-SPACE-045 does not cover it. Recommended: no requirement and no test (`sdd/policy.md`, *Supported inputs*).
- The row for the documentation mode `None` in `IndexerParameterListJoinTests` pins an input no caller reaches. Recommended: update its expected value; do not extend it.

### Issue goals

- "A formatter test with an idempotency check covers `N(/* lead */ static (int x) => x + 1)`": keep.
- Reading B limits the space to a right token that "starts an expression" and keeps what the author wrote. Both are superseded by answers 1A and 2A; the result is wider than the issue asks, which the PR should say.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1556

### Premise

Real, reached by whole-document formatting: `void M(/* c */ [A] int a) { }` gives `void M(/* c */[A] int a)`. The attribute list plays no part; `void O(/* c */ int a)` loses the space as well. The issue's lane label `bug-fix` is wrong: FMT-SPACE-004 with FMT-SPACE-013 demanded today's output, so `behavior-change` is right.

### Mechanism and candidates

As for #2040. `(` followed by the `[` of an attribute list has no rule of its own for the `[`, so it is an ordinary member.

### Breaking inputs

Beside the shared tables: the comment in front of a parameter's attribute list in a method, an indexer (`this[/* c */ [A] int i]`), a type parameter (`<[/* c */ A] T>`, `</* c */ [A] U>`), a lambda (`(/* c */ [A] (int x) => x)`), and behind the list's own `[`. A list with an interior comment is neither split nor merged (`InteriorContainsCommentOrDirective`), so `[/* c */ A, B]` stays one list and only gains the space. Existing tests: `AttributeListStructuralFinalOutputTests.ListWithACommentOrDirectiveNextToABracketIsNotSplit` pins the tight form and changes; for the others none found.

### Surfaces

As for #2040.

### Refuse option

As for #2040.

### Output questions

_None._

### Internal choices

_None._

### Issue goals

The expected output is met. The issue asks to keep the author's space; answer 1A also writes it where there was none.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- All outputs shown in FMT-SPACE-045 and in the change doc's main example agree with the trial, both sides and the line-break example included.
- `rg` over `sdd/specs` and `documentation` finds no other example that shows the tight form as an output.
- Neither the prompt nor the handovers carried an intended fix or a verdict.
- The fixtures with every position parse; they were not all compiled as a whole (`unsafe` code and undeclared names), so a test input taken from the tables needs its own `scripts/compile-fixture.sh` run.
- Not run: the architecture, core, tooling, and playground tests, in the trial or on the branch.
