Role: spec author
Commit: c3623af
Verdict: #1517: change doc written; #1519: spec written (no spec change needed); #1654: spec written; #862: spec written (no spec change needed); #1937: spec written (no spec change needed); #1989: spec written

The prompt carried no intended fix or hoped-for verdict beyond the lead's issue summaries; this handover is derived from the issues, their comments, the specs, and runs of the existing code.

## thoenissen/Reihitsu#1517

### Changed requirements

- FMT-BREAK-029 — Whitespace in front of a line break is left to the cleanup phase — changed (title and reach). The normative sentence now covers every line break the gap holds after the phase: one written into a moved token's leading trivia, one written while the trailing trivia of the token in front is rewritten (a `}` behind `M();`, an object initializer's brace behind its type), and one the phase keeps. A joined gap holds no line break and stays FMT-BREAK-031's (example on that side: `x =` + spaces + line break + `Foo()` becomes `x =Foo()` in the phase output). Whitespace that starts a line is stated as not decided by the requirement. The old "This requirement reaches only that case … it may remove the whitespace together with that rewrite" paragraph is gone. A second example was added.
- Change doc: `sdd/changes/2026-11/line-break-end-of-line-whitespace.md`, `Status: Draft`, `Visible output changes: None` (only the phase's intermediate output changes). Written because a requirement's reach changes (`sdd/README.md`, *When a change doc is required*); see Internal choices.

### Examples for the tests

FMT-BREAK-029 — both examples. The first one is already covered by `LineBreakResidueWhitespaceTests`. The new second example is the seed for a phase-output test (`ObservedPipeline.GetPhaseOutput(…, "LineBreakPhase")`). The test should assert that the line-break phase output keeps `M();` + three spaces, `new C` + one space, `{` + one space, and `X = 1` + one space, each in front of a line break, under every line ending. It should also assert that the final output is the second block. Today the phase output drops the spaces behind `M();`, behind `new C`, and behind `X = 1`, and keeps the one behind `{` (trace below), so this test reproduces the issue. The doc comment of the existing `FinalOutputHoldsNoWhitespaceInFrontOfANormalizedBraceGap` cites the old reach ("may go with the rewrite"), so it is now stale.

### Examples checked

- FMT-BREAK-029 example 2: `scripts/format.sh` was run twice on a copy of the input. The result matches the output block and the second run changed nothing. `scripts/compile-fixture.sh` passes on input and output. `scripts/trace.sh --passes 1` shows today's line-break phase output: `M();` and `new C` and `X = 1` end without spaces, and `{ ` keeps its space.
- FMT-BREAK-029 join sentence: on `x =   ⏎Foo();`, `scripts/trace.sh` gives the line-break phase output `x =Foo();` and the spacing phase output `x = Foo();`. Both match the text.
- FMT-BREAK-029 example 1: unchanged.

### Output questions

_None._

### Internal choices

- A change doc is written for #1517, although `00-lead.md` lists "no change doc" for it. FMT-BREAK-029 is a phase-level requirement whose reach changes, and the rulebook requires a change doc for a changed requirement. The precedent is `no-elastic-phase-output.md`, also phase-internal with no visible change. Alternative: no change doc, with the lead recording why under *Decisions taken*. Dropping it removes only that file.
- The condition is keyed on the line break the gap holds after the phase, not on which rewrite wrote it. Alternative: list the components (gap normalizer, initializer rewriter). Rejected because a spec names behavior, not types, and a list misses members.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1519

No spec change. FMT-BREAK-024 and FMT-BREAK-025 already state the layout of property and indexer accessor lists once, and specs name no rewriter. Which rewriter places the braces is implementation.

The issue's goal "`FormatNodeInDocumentAsync` and `FormatNode` place them for an accessor-list target as for a whole document" is not written into FMT-BREAK-002. I found no caller that passes an `AccessorListSyntax` as a formatting target (`sdd/policy.md`, *Supported inputs*). I grepped every `ReihitsuFormatter.FormatNode*` call in `Reihitsu.Analyzer.CodeFixes`. The targets are argument lists, statements, lambdas, chains, object and collection initializers, collection expressions, list patterns, conditionals, field and type declarations, local functions, and members. Property and indexer declarations are reached through RH5401, RH5419, `GetOnlyMemberExpressionBodyCodeFixProviderBase`, and `ExpressionBodyCodeFixUtilities`, and these always contain the owning declaration. The skeptic should confirm the reachability.

### Changed requirements
_None._

### Internal choices
- FMT-BREAK-002's node-level sentence is not extended to property or indexer accessor-list targets, because no caller reaches that case. Alternative: add it, which would write down an input no caller produces.

## thoenissen/Reihitsu#1654

### Changed requirements

- FMT-BREAK-016 — Assignments keep target, operator, and value together — clarified. One sentence was added: this requirement is the one owner of the gap behind a parameter's default `=`, and FMT-BREAK-015 leaves that gap to it whatever value stands behind the `=`. A new example shows a multi-line raw-string default starting on the `=` line. FMT-BREAK-015 already said "The gap behind it is not this rule's", so that text is unchanged.

### Examples for the tests

FMT-BREAK-016 — the new multi-line raw-string default example (input `void M(string s =⏎"""⏎a⏎""")`, output `void M(string s = """` with the content and closing quotes under the opening quotes). This is the test the issue's "Done when" asks for.

### Examples checked

- FMT-BREAK-016 new example: `scripts/format.sh` twice on a copy. The result matches the output block, the second run changed nothing, and `scripts/compile-fixture.sh` passes on input and output.
- With a second parameter in front (`void M(int a, string s =⏎"""…""")`), today's output puts `string s = """` on its own line below `int a,`, because a multi-line element splits its list (FMT-BREAK-013). So the example uses one parameter.

### Output questions
_None._ Today's output already matches FMT-BREAK-016's existing statement for the multi-line literal default.

### Internal choices
- The ownership is stated in FMT-BREAK-016, mirroring FMT-BREAK-045's "one owner" sentence, rather than as another FMT-BREAK-015 exclusion. Alternative: state it only in FMT-BREAK-015, which already excludes the gap.

## thoenissen/Reihitsu#862

No spec change. RH5047-001, RH5408-001, SHARED-ATTR-006, and FMT-BREAK-024 already state the same test in their own words: none of the accessors has a block body or an expression body. A helper in `Reihitsu.Core` is a general-purpose utility and is a code owner of no spec (`sdd/README.md`, *Spec format*).

Facts for the run, from `rg "Body == null && .*ExpressionBody == null|Body != null \|\| .*ExpressionBody != null"` over `src`:
- The issue names four copies. A fifth is inline in `RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider` (`accessorList.Accessors.All(static accessor => accessor.Body == null && accessor.ExpressionBody == null)`).
- A sixth match is in `Reihitsu.Core/ConditionalGroupUnitUtilities.cs`. It is a single-accessor test (`accessor.Body == null && accessor.ExpressionBody == null`) and does not test the accessor list. The issue's acceptance `rg` would find it too.

### Changed requirements
_None._

## thoenissen/Reihitsu#1937

No spec change. FMT-INDENT-025 and FMT-BREAK-022 each already state their layout once for collection expressions, list patterns, and positional pattern clauses.

On the closing-delimiter list, there is one implementation on `c3623af`. `CommentIndentationContributor` already calls `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression`, so that part of the issue's goal is already met. In the specs, the closing delimiters are named in the comment-column requirement in `indentation.md` and in FMT-BLANK-019/FMT-BLANK-020. These are different decisions with their own reasons, not one decision stated twice.

### Changed requirements
_None._

### Internal choices
- If the implementation adds a new formatter type that implements FMT-INDENT-025 or FMT-BREAK-022, it is a code owner of that spec. The `Code owners` row and `sdd/specs/README.md` then gain it when the type exists, which a spec repair round can do. Nothing is added now because a code owner must exist.

## thoenissen/Reihitsu#1989

### Changed requirements

- FMT-BREAK-015 — Wraps inside a list element are joined — clarified:
  - The exclusion list now names "the gaps FMT-BREAK-041 joins", with FMT-BREAK-041 as their one owner also inside a list element. Two examples are given: behind a lambda's modifier (`N(static⏎(int x) => x)`, also the gap in front of that `(`) and behind a lambda's `=>` (`Bar(x =>⏎x + 1)`).
  - A sentence states that this rule joins the `(` of a parenthesized lambda without a return type only where no other owner decides the gap, as behind a named argument's `:` (`N(f:⏎(x) => x)`).
  - A line under the example attributes the `Bar(x =>⏎x + 1)` arrow to FMT-BREAK-041.
- FMT-BREAK-041 — A continuation behind a keyword … joins its line — clarified. It now says it is the one owner of each listed gap and that FMT-BREAK-015 leaves them to it inside a list element. A new example covers an argument list. The parameter-modifier exception, which leaves those gaps to FMT-BREAK-015, is unchanged.

### Examples for the tests

- FMT-BREAK-041 — the new argument-list example: `N(static⏎(int x) => x)` gives `N(static (int x) => x)`, and `N(x =>⏎x + 1)` gives `N(x => x + 1)`.
- FMT-BREAK-015 — `N(f:⏎(x) => x)` gives `N(f: (x) => x)`, the case where FMT-BREAK-015 still joins a lambda's `(`.

### Examples checked

- FMT-BREAK-041 new example: `scripts/format.sh` twice on a copy. The result matches the output block, the second run changed nothing, and `scripts/compile-fixture.sh` passes on input and output.
- `N(f:⏎(x) => x)` in the same class: `scripts/format.sh` gives `N(f: (x) => x);`, which matches.

### Output questions

_None found._ The two rules could give different output only for a FMT-BREAK-041 gap inside a list element that FMT-BREAK-041 leaves unjoined but FMT-BREAK-015 would join. I checked FMT-BREAK-041's own carve-outs against FMT-BREAK-015's exclusions and found none:
- The pattern behind `is`/`not` that FMT-BREAK-022 starts on its own line: FMT-BREAK-015 excludes lines inside a pattern and gaps at an `is`.
- The anonymous-object `new`, a block-bodied lambda's `=>`, and the initializer behind `with`: FMT-BREAK-015 excludes nested braced constructs.

This was checked by reading the specs, not by running every member. The skeptic should try to break it.

### Internal choices
- Ownership is stated in both requirements, mirroring FMT-BREAK-045 ("one owner … FMT-BREAK-015 leaves it to it"), and the FMT-BREAK-015 example is kept with an attribution line rather than replaced. Alternative: drop the lambda from FMT-BREAK-015's example, which would change the seed of existing FMT-BREAK-015 tests.

### Follow-up candidates
_None._

## Whole run

- Files: `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-015, FMT-BREAK-016, FMT-BREAK-029, FMT-BREAK-041) and `sdd/changes/2026-11/line-break-end-of-line-whitespace.md`. No requirement IDs were added, so `requirement-ids.txt` is unchanged. No `Uses` row or code owner changed, and no rule page changed (formatter only).
- `scripts/test.sh --project architecture`: Passed 281, Failed 0.
- Fixtures are under the session scratchpad, outside the repository.
