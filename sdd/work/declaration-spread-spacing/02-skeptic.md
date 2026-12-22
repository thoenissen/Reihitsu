Role: skeptic
Commit: 95186ac1
Verdict: #2357: proceed; #2358: proceed

Both verdicts expect the wording amendments under *Internal choices* before the tests are written. No output question is open.

How outputs were established: `scripts/format.sh --force` on this branch, which holds no production change, on fixtures outside the repository. A gap that keeps the space when written with one **and** stays tight when written tight is decided by no rule today, so a rule at the end of the order (FMT-SPACE-002) decides it. A tight fixture that today's formatter leaves unchanged therefore shows the "after" of #2357, and one written `.. x` the "after" of #2358.

## thoenissen/Reihitsu#2357

### Premise

Real. Whole-document formatting and the CLI reach it. The issue's input keeps every gap (`00-lead.md`, repeated here). `SpacingPolicy` has no rule for these pairs: `ArgumentListSpacingRule` asks `AttachedPartGapUtilities.StartsAttachedPart`, which names argument lists and element accesses only.

Severity: smaller than the issue's "585 files" suggests. Those files are already tight. A text search of `src/` found no file that writes one of these gaps with a space, so no file of `src/` changes.

### Mechanism and candidates

Behavior change; no bug mechanism. Candidates come from the owners the code already names: `JoinedGapUtilities.GetParameterListOpenParenGap` (`BaseMethodDeclarationSyntax`, `DelegateDeclarationSyntax`, `LocalFunctionStatementSyntax`, `AnonymousMethodExpressionSyntax`, `TypeDeclarationSyntax`, a lambda with a return type) and `GetOpenBracketGap` (`ArrayRankSpecifierSyntax`, `BracketedParameterListSyntax`), plus `AttributeArgumentListSyntax`, the bracketed argument list of a `VariableDeclaratorSyntax`, and a function pointer's calling-convention list.

Two fixtures wrote about 90 such gaps, once with a space and once tight. **Every one was undecided today; no earlier rule takes a pair away from FMT-SPACE-043.** The pairs another rule decides came out as the spec says: `new ()` in a constraint, `: this (1)`, `: B (A)`, `new [] `, `new [,]` become tight; `stackalloc [] { 1 }`, `new (int, int)[2]`, `int [] () => null` (in front of the `(`), `static int (int[] z) => 1` keep one space.

### Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-010, FC-013, FC-015, FC-016, FC-017, FC-019 to FC-021, FC-023, FC-031, FC-032. No failing member was found; every cell below is one to pin or is pinned.

**Token in front of the bracket** (the pairs where an earlier rule could have interfered):

| Input (today kept) | After | Existing test |
|---|---|---|
| `int [] _a = new int [3];`, `this [int i]`, `[Obsolete ("x")]`, `void N ()`, `delegate (int x)` | tight | `ArgumentListSpacingTests.ParenthesesAndBracketsOfOtherConstructsKeepTheirGap`: update, do not add |
| `int this [int i, int j]` | tight | `PrefixKeywordSpacingTests.ConstructorInitializersAreTightAndIndexerDeclarationsKeepTheirGap`: update |
| `int* [] p`, `void* []`, `new int* [2]`, `new int? [2]`, `List<int> []`, `delegate*<void> [] f`, `global::System.Int32 [] g`, `dynamic []`, `nint [,]` | tight | none found |
| `int [n] [] [,]`, `params int [][,] [] c` | tight | none found |
| `typeof(int [])`, `default(int [])`, `(int [])o`, `o as int []`, `o is int [] x and not int [] []`, `case int [] a:`, `out int [] x`, `foreach (int [] w in …)`, `using A = int [];`, `class C : List<int []>`, `int [] I<int []>.M ()`, `(int [] a, int [,] b) t` | tight | none found |
| `$"{new int [2].Length}"`, also in a raw string's hole | tight; the text and the format text (`:x (1)`) unchanged | none found |
| `operator -`, `*`, `>`, `<`, `>>>`, `!`, `~`, `==`, `true`, `++`, `checked -`, instance `+=` and `++ ()`, each followed by ` (` | tight | none found |
| `operator int [] (C c)`, `int? (`, `int* (`, `List<int> (`, `delegate*<void> (`, `(int, int) (`, `checked int? (` | tight; `operator (int, int)(C c)` keeps the space behind `operator` | none found |
| methods named `when`, `await`, `nameof`, `with`, `async<T>`, `@class` with ` (` | tight | none found |
| `[Foo<int> (1)]`, `[return: Foo (1)]`, `[assembly: Foo (1)]`, `[module: Foo (1)]`, on a parameter, a type parameter, a lambda | tight | none found |
| `async delegate (int y)`, `static delegate (int y)`, `extension<T> (T s)`, `extension (int [])`, `partial C ()`, `static C ()`, `union U<T> (int [], T)`, `readonly ref struct S (int a)`, `record class RC<T> (…)`, `record struct RS (…)` | tight | none found |
| `fixed int _b [4], _c [5];` | split, both tight | none found |

One data row per left-token kind is enough; the rows do not need a class each.

**Matrix *Trivia in a gap*:**

| Gap | Result today and after |
|---|---|
| A rank specifier, `this [`, and every parameter list, with a comment (R1 to R10, R13 to R21, R26 to R28 of the sweep; `union`, `struct`, and `interface` included) | refused, FMT-UNSUP-017; existing tests pin the reasons |
| `fixed int _b /* c */ [3];`, a field or parameter typed `delegate* unmanaged /* c */ [Cdecl]<void>` | refused, FMT-UNSUP-004 or FMT-UNSUP-024 |
| `[Obsolete /* a */ ("x")]` | becomes `[Obsolete /* a */("x")]` (FMT-SPACE-013) |
| `[Obsolete/* a */ ("x")]` | `[Obsolete/* a */("x")]`: no space inserted in front of the comment |
| `[Obsolete /* a */ /* b */ ("x")]` | the space between the comments stays, the one behind `/* b */` goes |
| `[return: Obsolete /* m⏎ */ ("x")]` | the comment's own line break is no line break of the gap (FMT-SPACE-001), so the space behind it goes |
| `(delegate* unmanaged /* c */ [Cdecl]<void>)p`, `typeof(delegate* unmanaged /* c */ [Cdecl]<void>)` | the space behind the comment goes |
| `[Obsolete /** d */ ("x")]`, `(delegate* unmanaged /** d */ [Cdecl]<void>)p` | the documentation phase puts the comment on a line of its own first, so the gap holds a line break and FMT-SPACE-014 is not reached; the space behind the comment stays |
| `[Obsolete // e⏎("x")]`, `[Obsolete⏎/* a */ ("x")]`, `[Obsolete⏎#pragma …⏎("x")]`, `[Obsolete⏎#if X … #endif]` | the gap holds a line break; unchanged |
| `[Obsolete⏎("x")]` | joined to `[Obsolete("x")]` today |
| `_b⏎[4]`, `unmanaged⏎[Cdecl]` | line break stays (FMT-SPACE-001) |

**Matrix *Parents of the handled node*, form several lines:** `void M(int a,⏎int b)`, `delegate(int x,⏎int y) { … }` as an initializer and as an argument, `int[2]⏎{ 1, 2 }`, `operator +(C a,⏎C b)`, `record R(int A,⏎int B)`, `struct S(int a,⏎int b)`, `[Obsolete("x"⏎+ "y")]`: in the tight form the second pass changes nothing. With the space, the continuation columns are one further right today, so cover one wrapped parameter list and one wrapped anonymous method from the spaced input (`AnonymousMethodAlignmentTests` holds the shapes).

**FC-013:** 39 rules (RH5101 to RH5110, RH5115, RH5201 to RH5206, RH5301 to RH5308, RH5419, RH6001, RH6002, RH6005 to RH6009, RH6012 to RH6015, RH6018, RH6024, RH3002; the ones among them that exist) ran with `scripts/apply-fix.sh --diagnostics-only` over the tight wrapped forms and the `.. ` forms, LF and CRLF: no diagnostic except RH3002 on redundant parentheses I wrote, which is no layout rule.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` | must change: the rules, the order in `SpacingPolicy` and its summary |
| Line-break, indentation, precheck phases | must stay |
| Analyzers, rule pages, resources | not involved |
| Code fixes | code unchanged; results change where they format (SHARED-FIX-007): RH3202 (change doc). FC-032: rerun the analyzer project |
| `Reihitsu.Core` | not involved |
| Specs | FMT-SPACE-043, amended as below; the new rule classes join `Code owners` |
| Tests | update the tests `01-spec-author.md` lists; the names that say `KeepTheirGap` no longer hold |
| Repository sources | none found that need reformatting; `FormatterSelfHostingTests` checks it |

### Refuse option

Leave the gaps as written: no production line. The maintainer rejected it (answer 1A). The requested change is one small rule plus one list entry, no new mechanism. No shape to declare unsupported: a comment in front of an attribute's argument list or a calling-convention list costs no special case (FMT-SPACE-013 is general), so a declaration would delete nothing.

### Output questions

_None._

### Internal choices

1. **`interface I (int a)`** (CS9122, parses, reached through the CLI). FMT-SPACE-043 lists "a class, a struct, a record, or a record struct" and says it "specifies the outcome only for the lists it names", so the spec leaves a changed output undecided, while the spec author intends tight. Recommendation: an answered pattern. The reason recorded for struct and union (written like a class's and a record's) gives one output, and today's formatter already joins `interface I⏎(int a)` to `interface I(int a)` while it keeps `interface I (int a)`. State the bullet by its cause, "the parameter list of a type declaration, whatever its keyword", and record the case in the change doc's `Decisions`. The other way, an exception for code that never compiles, costs a special case.
2. **One owner of the parameter-list question.** FMT-SPACE-043's bullet "a parameter list, except a lambda's" and `JoinedGapUtilities.GetGap` (`ParameterListOpenParen`, `ArrayRankSpecifier`, `IndexerParameterList`) name the same owners. Three spacing rules already read `JoinedGapUtilities`. Recommendation: read it instead of writing a second owner list (FC-015). Its `ParameterListOpenParen` also covers a lambda with a return type, which FMT-SPACE-026 decides earlier with one space.
3. `documentation/cognitive-complexity.md` shows `delegate (int value)` and `delegate (Job job)` in hand-written examples that are not formatter output. Recommendation: leave them.

### Issue goals

The issue's list of constructs is replaced by the maintainer's complete list; nothing else to drop.

### Architecture findings

_None._ Internal choice 2 avoids one.

### Follow-up candidates

- `o is R (1)`: `squad/deferred/positional-pattern-parenthesis-gap.md` already holds it. Add a sighting, no new file.
- Analyzer: whitespace in front of a declaration's or a type's `(` or `[` is not reported (RH6006 and RH6007 name it as a non-goal). By P11 the formatter's rewrite is intended, and the gap is RH6006's and RH6007's own (a behavior change of them). No damage; no corpus hit in `src/`, `thoenissen/Scruffy` not checked.

## thoenissen/Reihitsu#2358

### Premise

Real. Whole-document formatting and the CLI reach it: `[..arr]` and `[1, ..var rest]` keep the gap, `..   arr` becomes `.. arr`. `RangeOperatorSpacingRule` decides a `..` of `RangeExpressionSyntax` only. A text search of `src/` found no spread written tight, so no file of `src/` changes.

### Mechanism and candidates

Behavior change; no bug mechanism. The dispatch types are `SpreadElementSyntax` and `SlicePatternSyntax { Pattern: not null }`, which `JoinedGapUtilities.GetPunctuationGapBehind` already names as `JoinedGap.SpreadOrSlice`. The first tokens of an operand were swept as `..x` on this branch. **An earlier rule decides one of them, `..{ Length: 1 }`, and gives the same one space (FMT-SPACE-009).** All others are undecided today.

### Breaking inputs

Classes that reach the change: FC-003, FC-010, FC-013, FC-016, FC-019 to FC-021, FC-031, FC-032. No failing member was found.

| Input | After | Existing test |
|---|---|---|
| `[.., 1]`, `[1, ..var rest]`, `[..arr, .. arr]` | `[.., 1]`, `[1, .. var rest]`, `[.. arr, .. arr]` | `RangeOperatorSpacingTests.SpreadAndSlicePatternKeepTheirGap`: update |
| `[1, .. xs, ..xs]` | one space each | `SpreadAndSliceJoinTests.SpreadAndSliceOnOneLineAreKept`: update |
| `[..1 .. n]`, `[i .. 2, .. rs, ..rs]` | `[.. 1..n]`, `[i..2, .. rs, .. rs]` | the two data rows of `RangeOperatorSpacingTests`: update |
| `[.. ..5]`, `[..   ..n]`, `[..<tab>.. n]` | one space | `RangeOperatorSpacingTests.SpreadInFrontOfARangeKeepsItsGap`: unchanged |
| an operand that starts with a prefix operator or a sign: `..-1`, `..!a`, `..^1`, `..&a` | one space behind the `..`, none behind the operator | none found |
| an operand that starts with `(`, `[`, `@a`, `global::X`, `$"a"`, `'c'`, `new`, `stackalloc`, `await` | one space | the spec example holds `(`, `[`, and `new`; the others: none found |
| `.. .5` | one space | none found |
| a slice's pattern `..> 3`, `..>= 3 and < 5`, `..{ Length: 1 }`, `..1`, `..(> 1)`, `..var x or 1` | one space | none found |
| `$"{(a is [..var q] ? 1 : 2)}"` | one space | none found |
| `[..with (1)]` against `[with (1), ..a]` | `[.. with(1)]`, `[with(1), .. a]` | none found |

One data row per kind of first token is enough.

**Matrix *Trivia in a gap*:** a comment behind the `..` of a spread and of a slice is refused (FMT-UNSUP-017), and so is a directive; `UnsupportedTokenAloneGapCommentTests` and `RangeOperatorSpacingTests` pin it. A line break is joined (`SpreadAndSliceJoinTests`).

**Matrix *Parents of the handled node*, form several lines:** `.. ` in front of a chain, a conditional expression, an object creation with an initializer, a query, a parenthesized conditional, a lambda with a block, a wrapped argument list, a `switch` expression, a wrapped list pattern, a wrapped `{ … }`, and `(⏎not null⏎and …)`: in the form with the space, the second pass changes nothing, and the 39 rules above report no layout diagnostic, RH5305 and RH5306 included. From the tight input, the lines anchored behind the `..` move one column to the right; cover one chain and one parenthesized pattern (FMT-BREAK-072's second example is the latter).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `HorizontalSpacingPhase` | must change: the rules, the order in `SpacingPolicy` and its summary |
| `ContinuationJoinRewriter`, precheck | must stay: the join still writes no space (FMT-BREAK-072) |
| `RangeOperatorSpacingRule` | must stay |
| Code fixes | code unchanged; RH5305 and RH3202 write `.. xs` (change doc). RH3002 does not lay out its result and keeps the gap: `[..(xs)]` becomes `[..xs]`, `[.. (xs)]` becomes `[.. xs]` (`scripts/apply-fix.sh RH3002`), as SHARED-FIX-007 has it |
| Analyzers, rule pages, `Reihitsu.Core` | not involved |

### Refuse option

Leave the gap as written: no production line. The maintainer rejected it (answer 2A). The requested change is one small rule plus one list entry. No shape to declare unsupported: comments and directives in the gap already are.

### Output questions

_None._

### Internal choices

1. **"of a slice pattern in a list pattern"** in FMT-SPACE-044 narrows the rule to a position the code cannot need. A slice elsewhere parses and is formatted (`a is ..var x`, `a is [not ..var x]`; CS8980), and answer 2A names every slice pattern with a pattern behind it. Recommendation: drop "in a list pattern", so the requirement is stated by the node. With the qualifier, the spec leaves the gap to FMT-SPACE-002 while the natural condition writes the space.
2. **FMT-SPACE-040** still says that a gap next to a touching dot "keeps the author's spacing, collapsed (FMT-SPACE-002)", and two sentences later that FMT-SPACE-044 decides the spread's. The output is the same. Recommendation: say in the first sentence "is not this rule's" only, and name FMT-SPACE-002 where the gap of two ranges and of a literal is described.

### Issue goals

The purpose holds. The answer to Q3 widens the issue's goal to the spread of a range with a left operand; nothing to drop.

### Architecture findings

_None._

### Follow-up candidates

- Analyzer: a tight `..` of a spread or a slice is not reported, and the RH3002 fix can write one. By P11 a new-rule candidate, since no rule names the construct. No damage; no corpus hit in `src/`, `thoenissen/Scruffy` not checked.

## Whole run

- The prompt carried no intended fix or hoped-for verdict.
- The statement in `01-spec-author.md` that no analyzer rule reports either gap holds for the 39 rules run and for the non-goals of RH6001 and RH6005 to RH6007.
- The clone's test results in `01-spec-author.md` were not repeated.
- No `scripts/build.sh` or `scripts/test.sh` ran, so the timing log has no skeptic line.
