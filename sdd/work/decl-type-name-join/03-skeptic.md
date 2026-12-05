Role: skeptic
Commit: b3d2a38
Verdict: #1829: proceed; #2102: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The statements below come from the issues, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the spec diff and change doc at b3d2a38, and the commands quoted. Every fixture was written under `/tmp/sk/` (outside the repository) and deleted afterwards. "Kept today" means that `scripts/format.sh` at b3d2a38 left the line break unchanged and a second run reported "Formatted 0 of 1".

Both issues ask about one gap and share one spec diff. The full analysis is under thoenissen/Reihitsu#1829. The section for thoenissen/Reihitsu#2102 adds only what applies to that issue alone.

## thoenissen/Reihitsu#1829

### Premise

The issue is real, and callers reach it:
- **CLI and whole-document formatting.** `scripts/format.sh` keeps the gap.
- **Code fixes.** Every fix that formats a declaration through the formatter reaches it (see *Surfaces*).

The issue is a decision request, not a bug report. The maintainer decided it with 1A, 2A, and 3A (`00-lead.md`).

I measured further shapes beyond the spec author's sweep. Fixture `/tmp/sk/p1/a.cs` compiles (`scripts/compile-fixture.sh`). Under `scripts/format.sh`, every one of these line breaks is kept today, the name on a continuation line:
- `static C⏎I<C>.operator +`, `int⏎I<C>.P => 1`, `event Action⏎I<C>.E { add { } remove { } }`;
- `ref int⏎R(...)`, `T⏎G<T>()`;
- `case int⏎i:`, a switch-expression arm `string⏎str => 1`;
- `using var⏎u`, `await using var⏎v`, `ref int⏎q = ref xs[0]`;
- `int⏎#if DEBUG⏎#endif⏎d = 1;`;
- `for (int⏎k = 0; …)`, `using (Stream⏎t = s)`;
- `o is var⏎vv`, `o is var⏎(p1, p2)`.

The only gap in that fixture that is joined today is `N(out var⏎w)` → `N(out var w);` (FMT-BREAK-015).

`/tmp/sk/p5/a.cs` parses. Its only compile errors are CS0227 (`/unsafe`). These breaks are kept today:
- `public void⏎operator⏎+=(int x)`;
- `operator⏎checked⏎+(C a, C b)`, `explicit operator⏎checked⏎int(C c)`;
- `delegate*<int, void>⏎_fp;`, `public fixed int⏎Buffer[4];`.

The anonymous method `a = delegate⏎(int x) { };` is already joined today to `a = delegate(int x)`. That matches FMT-BREAK-057's statement that this gap is not its own.

Stale parts of the issue text:
- Its *Before* puts the name at the member column. Today it gets a continuation indent (FMT-INDENT-034).
- Its modifier gap (`public⏎static void N()`) is already joined by FMT-BREAK-041.
- The coordinator comment's claim (break kept, continuation indent) holds.

### Mechanism and candidates

_N/A._ This is a behavior change, not a bug. The candidate inputs derived from the syntax types are listed under *Breaking inputs*.

### Breaking inputs

**Failure classes that reach the change:**

- **Trivia:** FC-004, FC-005, FC-019, FC-020, FC-021.
  - Today, `ContinuationJoinRewriter` joins its gaps without inspecting their trivia. Its remarks say the precheck refuses a comment, directive, or disabled text in every one of them (FMT-UNSUP-011, FMT-UNSUP-017). The one exception is the `;` gap, which calls `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`.
  - The new gaps keep such trivia instead (3A). No precheck shape covers them, apart from FMT-UNSUP-004 (a comment inside a variable declaration or an event field) and FMT-UNSUP-010 (a directive in a field with several declarators).
  - So for these gaps, FMT-BREAK-001 is the only safety net. Every trivia cell below is a must-test cell.
- **Stability:** FC-010, FC-012.
  - The join, the accessor-list layout (FMT-BREAK-024 via `AccessorListLayout` → `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`), the arrow join (FMT-BREAK-026), and the parameter-list layout all run in the line-break phase.
  - `CanJoinSignatureOntoAccessorList` requires the signature on one line as the tree holds it. FMT-BREAK-056's last example asserts `public int P { get; set; }` after one pass. If the join and that helper decide in the other order, the first pass would write `public int P⏎{⏎get;⏎set;⏎}` and the second pass would collapse it.
  - The modifier join already gets this right in one pass today: `/tmp/sk/p4`, `public⏎int B⏎{⏎get;⏎}` → `public int B { get; }`, and the second run reports "Formatted 0 of 1".
  - Assert the exact one-pass output plus a stable second pass, under LF and CRLF (FC-017).
- **Analyzer and formatter disagreement:** FC-013. RH5408, RH5401, and RH5419 stay silent on heads the formatter now joins. See *Conflicts (P11)* below and *Follow-up candidates*.
- **Shapes and parents:** FC-016, FC-024, FC-025, FC-027. Explicit interface implementations, static abstract operators, all seven expression-bodied kinds, and every parent of a pattern or declaration expression.
- **Identifiers:** FC-023.
  - `int⏎@class` joins with no separator, because `int@class` lexes as two tokens. FMT-SPACE-021 must then write `int @class`.
  - Write the fixture byte-exact.
- **Entry points:** FC-028. The code fixes reach the join through `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` (see the RH5111 cell below).
- **Code fixes:** FC-030, FC-032.
  - Every fix that formats a declaration now also joins its head. That is intended, because those fixes lay code out as the formatter does.
  - Analyzer test results flip with the formatter, so analyzer tests must be re-run after the production change.
- **Stale comments:** FC-031. The XML remarks of `ContinuationJoinRewriter`, `ListElementInteriorJoinRewriter`, and `DeclaredNameSpacingRule` list their gaps, and the comment-safety claim in `ContinuationJoinRewriter` becomes false if new gaps are added there.

**Matrices of *Matrices for every change* whose condition holds:**

**1. Trivia in a gap** (the change joins gaps). The trivia members are none, `/* */`, `/** */` (plus `///` for a member gap, FC-040), `#if …#endif` with disabled text, and `#pragma`. The line members are on one line, on a line of its own, and an end-of-line `//`. Each trivia × line cell applies to three gap families, each with its own expected outcome:

- **(a) Variable declaration or event field.** A comment is refused (FMT-UNSUP-004). A directive is kept, except in a field with several declarators, where it is refused (FMT-UNSUP-010).
  - Pinned: `ContinuationLineIndentationTests.FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel` (directive behind a local's type, both builds) and `UnsupportedVariableDeclarationTests` (comment cells, `DocumentationStyleCommentBehindTheType…` included).
  - None found for `#pragma` behind a local's type.
- **(b) Every other FMT-BREAK-056 gap** (method, property, indexer, operator, local function, `foreach`, `catch`, declaration expression or pattern, range variable). Comments and directives are kept, and the line behind them is a continuation line.
  - Pinned for the `/* */` cell of a declared-name spacing case only: `DeclaredNameSpacingTests.CommentBehindTheTypeKeepsItsPlace`.
  - Otherwise none found.
- **(c) FMT-BREAK-057 gaps.** Kept, except behind the `event` keyword of an event field, where a comment is refused (FMT-UNSUP-004). None found.
- **Boundary (FC-003).** A gap with no trivia is joined, and a gap with trivia is kept, in the same fixture.
- **Blank line.** `var⏎⏎y = 2` is joined and the blank line goes too (FMT-BREAK-030; in the spec example). None found.

**2. Parents of the handled node.** The node types come from the Roslyn types that carry a type and then a name, not from the issue text. Each kind is joined unless noted:

- **`VariableDeclarationSyntax`**, under each of its parents:
  - `FieldDeclaration`, including `const` and a fixed-size buffer `fixed int⏎Buffer[4]`;
  - `EventFieldDeclaration`;
  - `LocalDeclarationStatement`, including `const`, `ref`, `using`, and `await using`;
  - `ForStatement`, `UsingStatement`, `FixedStatement` (`int*⏎p`).
- **Members and functions:**
  - `PropertyDeclaration`, `IndexerDeclaration`, and `EventDeclaration`, each with and without an `ExplicitInterfaceSpecifier`;
  - `MethodDeclaration`, including generic, `ref` return, `partial`, an abstract `;` body, and an explicit interface;
  - `LocalFunctionStatement`, including with modifiers or attributes;
  - `DelegateDeclaration`;
  - `OperatorDeclaration`, including `static C⏎I<C>.operator +`, a checked operator, and the instance compound `void⏎operator +=`.
  - `ConversionOperatorDeclaration` has no type in front of a name. Only FMT-BREAK-057 reaches it.
- **Statements:** `ForEachStatement`, including `ref var⏎x` and `await foreach`; `ForEachVariableStatement` (`var⏎(p, q)`); `CatchDeclaration` with a name. `catch (Exception⏎)` has no name, so it has no gap.
- **`DeclarationExpressionSyntax`**, under each of its parents:
  - `Argument` (`out int⏎x`, already joined by FMT-BREAK-015, same output);
  - a `TupleExpression` deconstruction (`(int⏎c, int d) = t`);
  - the left side of an assignment (`var⏎(a, b) = t`);
  - `ForEachVariableStatement`.
- **`DeclarationPattern` and `VarPattern`**, under each of their parents:
  - `IsPatternExpression`;
  - `CasePatternSwitchLabel` (`case int⏎i:`);
  - `SwitchExpressionArm` (`int⏎i =>`);
  - a `Subpattern` (`{ P: int⏎i }`, `(var⏎x, var y)`);
  - a `BinaryPattern` operand (`int⏎i and > 0`);
  - a `ListPattern` element (`[int⏎i, ..]`).
- **Query clauses:** `FromClause` and `JoinClause` with a type.
- **Must stay with another owner:**
  - `Parameter` and `TupleElement` stay with FMT-BREAK-015 (pinned by `ListElementInteriorJoinTests.ParameterWrappedBetweenTypeAndNameIsJoined`, `IndexerParameterWrappedBetweenTypeAndNameIsJoined`, and `TupleTypeElementWrappedBetweenTypeAndNameIsJoined`).
  - The designation of a `RecursivePattern` or `ListPattern` is not joined (spec example).
  - A lambda's return type stays with FMT-BREAK-045.

None of these parents is pinned by an existing test except where named.

**3. Picking the last element** (FMT-BREAK-056 picks the first declarator).
- Cells: one declarator; two (`int⏎x1 = 1,⏎x2 = 2;`, the spec example); three or more (`int⏎a,⏎b,⏎c;` → `int a,⏎b,⏎c;`, with the later declarators keeping their lines).
- Parents to test: a local, an event field with several declarators, `for (int⏎i = 0,⏎j = 0; …)`, `using (Stream⏎a = x,⏎b = y)`.
- A field is split before the join (FMT-STRUCT-021), so every field has one declarator.
- The cell "same element written twice" is not reachable: two declarators with one name do not compile (CS0128).

**Not applicable:**
- *Both sides of a removed token*: no token is removed.
- *Documentation-comment ownership*: no declaration, first token, modifier, or attribute list moves. The `///` member cell is listed under matrix 1.
- *Tokens that touch once elastic trivia is removed*: no fix builds nodes for this.

**Separator cells (FMT-BREAK-031, FMT-SPACE-021, FMT-SPACE-024)**, all derived from the spec and not built yet:
- **Type ends in a word.** `int⏎x` → `int x` (not `intx`).
- **Type ends in `?`, `]`, `>`, `*`, or `)`.** These join with no separator, and FMT-SPACE-021 then writes the space: `int?⏎n`, `int[]⏎a`, `List<int>⏎M()`, `int*⏎p`, `(int, int)⏎L()`.
- **`var` and a parenthesized designation.** `var⏎(a, b)` → `var (a, b)` (FMT-SPACE-024).
- **FMT-BREAK-057 gaps:**
  - two words: `delegate⏎int`, `event⏎Action`, `implicit⏎operator`, `operator⏎checked`, `operator⏎true`, `operator⏎int`;
  - a word and an operator token: `operator⏎-`, `operator⏎+=`, `checked⏎+`. `checked+` is today's one-line output (spec author's follow-up 3).
- **FMT-BREAK-057 must not take keyword-kind lookalikes.** `delegate*<…>` (a function-pointer type) and `delegate⏎(int x) { }` (an anonymous method, already joined today by another owner) are not delegate-declaration keywords.

**FMT-SPACE-021 extension.**
- **Cells:**
  - `int?I.M()`, `int[]P`, `int[]this`, `Action?E { add … }`, `C?operator +`, `(int, int)L()`;
  - `delegate int?D()`, `List<int>Q()`, `ref int?M()`.
- **Must not change:** `implicit operator int?(C c)`, where the gap in front of `(` belongs to another rule.
- **Measured.** `/tmp/sk/sp/before` compiles, and `format.sh` leaves every one of these unchanged today. So the visible change of decision 2 in `00-lead.md` is real.
- **No conflict with the spacing rules.** `scripts/apply-fix.sh` for RH6001, RH6005, RH6006, RH6007, RH6008, RH6011, RH6012, and RH6015 reports `no-diagnostic` on both the one-line input and its spaced form (`/tmp/sk/sp/after`). The extended rule's output is flagged by none of them.

**Entry-point cells (FC-028):**
- `FormatNode` on a detached property or indexer, as RH5401 and RH5419 call it.
- `FormatNodeInDocumentWithContextAsync` on a field split (RH7101, FMT-STRUCT-021 example).
- RH5111, whose target is the `VariableDeclaratorSyntax` and whose context is the declaration (`GetFormattingNode`/`GetFormattingContextNode`).
  - The gap `int⏎x` lies in front of the target. The entry point writes the target's first token back with its document leading trivia (FMT-PIPE-017, FMT-PIPE-018).
  - So RH5111 on `int⏎x =⏎1;` should still give `int⏎    x = 1;`, as it does today (`/tmp/sk/cf2/RH5111`, fixed in 2 iterations).
  - No requirement changes this output. The cell checks that the join in the context leaks nothing into the target.

**Existing tests whose expected value holds the kept break** (coverage-first: update them, do not add duplicates):
- `ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin` (`foreach (var⏎y in xs)`);
- `FieldDeclarationSplitTests.LineBreakBehindTheTypeIsRepeatedInEveryField`, `…ForDeclaratorsWithInitializers`, `…AndLineBreakBehindACommaIsNot`, and `SingleDeclaratorWithLineBreakBehindTheTypeIsLaidOutAsASplitField`;
- `RH5419…AnalyzerTests.VerifyFixIsWithheldForALineBreakBetweenTheTypeAndThis`, `VerifyFixIsWithheldForALineBreakBetweenTheTypeAndAnExplicitInterfaceName`, and `VerifySpecificationExampleOfWithheldFixes` (the RH5419-004 example changed);
- type-name breaks in expected values of `RH7101DoNotCombineFieldsFormatterTests`, `RH7101DoNotCombineFieldsAnalyzerTests`, and `RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests`. Check each one: some hold comments and stay refused.

`SyntaxNodeUtilitiesTests.CanJoinSignatureOntoAccessorListReturnsFalseForSignatureWrappedBehindTypeWithoutModifiers` pins the Core helper on source text. It stays valid, because the helper does not change.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (FMT-BREAK-056, FMT-BREAK-057; ownership inside list elements moves from FMT-BREAK-015) | Must change |
| Formatter `HorizontalSpacingPhase` (`DeclaredNameSpacingRule`, FMT-SPACE-021) | Must change |
| Formatter precheck (`unsupported-syntax.md`) | Must stay: nothing new is declared (3A) |
| Formatter indentation (FMT-INDENT-034) | Must stay: it already places a kept continuation line |
| Formatter structural phase (field split) | Must stay: it repeats the head as written, and the line-break phase joins it |
| `Reihitsu.Core` (`SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList`, `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`) | Must stay. The first is shared by RH5408 and the formatter; the second is the existing FMT-BREAK-001 check |
| Code fixes: RH5419 and RH5401 | No code change: both decide by reading `ReihitsuFormatter.FormatNode` output (`FormatsOnOneLineKeepingBlankLines`), so the newly offered fix follows by itself. Visible output changes (in the change doc) |
| Code fixes that format a declaration: RH2001, RH3202, RH3205, RH3206, RH3208, RH3209, RH3210, RH5110, RH5113, RH5417, RH7101, plus the rest of the 32 `FormatsThroughFormatter => true` providers where their node holds a head | No code change; visible output changes. Measured today with `scripts/apply-fix.sh` on `/tmp/sk/cf/<rule>`: each keeps `int⏎Name` (or `implicit⏎operator`) in its result, for example RH3205 gives `public static C⏎    operator +(C a, C b)⏎{ … }` and RH2001 gives `private int⏎    _value;`. The change doc lists only RH3202, RH7101, RH5419, and RH5401 (see *Internal choices*) |
| RH5111 code fix | Must stay: its target starts behind the gap (entry-point cell above) |
| Analyzers RH5408, RH5401, RH5419 | Not changed in this run. Each one's own gap is a follow-up (P11) |
| Spacing analyzers RH6001–RH6015 | Not involved (measured: no diagnostic on either spacing form) |
| Rule pages | Not involved: no rule's reporting changes, and fix gaps are not documented on rule pages (`sdd/policy.md`) |
| CLI | Not involved beyond whole-document formatting |

**Conflicts (P11).** The formatter now rewrites `public int⏎Q⏎{⏎get;⏎set;⏎}` to `public int Q { get; set; }`. RH5408 does not report it (`/tmp/sk/p2`: the RH5408 run reported only the property `P`, whose signature is on one line). The reason is RH5408-002, which excludes a signature that spans several lines because "a wrapped signature … cannot be on one line".
- Its own example, `public⏎int B⏎{⏎get;⏎}`, has already been joined by the formatter since FMT-BREAK-041 (`/tmp/sk/p4` → `public int B { get; }`). So this gap predates the run; the run widens it to the type gap.
- `int⏎P => 1;` and `int⏎this[int i] => i;` are not reported by RH5401 or RH5419 (`/tmp/sk/p3`: `no-diagnostic` on both), and the formatter will now join them.
- Classified under P11 as *the rule's own gap*, a behavior change of each rule. No formatter output is flagged, so SHARED-DIAG-010 is not violated. This becomes a follow-up candidate, not a blocker.

**Q10.** RH5419 and RH5401 make no prediction: they read the `FormatNode` result. No entry point gains a prediction.

### Refuse option

- **Leave the construct as written** (keep every type-name and keyword gap). This was #1829's own recommendation.
  - Cost: zero production lines, one spec statement.
  - The maintainer rejected it with 1A and 2A, so it is no longer open.
- **Requested change, by inspection:**
  - new gap kinds in `JoinedGapUtilities.GetGap`, with a join that checks FMT-BREAK-001 itself, because the precheck no longer protects these gaps;
  - an ownership hand-off in `ListElementInteriorJoinRewriter.IsOwnedGap`;
  - more parent kinds in `DeclaredNameSpacingRule`.
  - It needs no new mechanism. The guard already exists: `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (a wrapper around `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in `Reihitsu.Core`), and `ContinuationJoinRewriter` already uses it for the `;` gap.
  - The input class is common: any declaration whose name is wrapped behind a long type.
- **Declare a shape unsupported.** For a comment, directive, or disabled text between a declaration's type and its name, or behind a delegate, event, or operator head keyword:
  - Span: from the last token of the type (or the keyword) through the first token of the name or designation. It would except variable declarations and event fields, which FMT-UNSUP-004 and FMT-UNSUP-010 already cover.
  - Special cases it would delete: none. The keep path is the shared FMT-BREAK-001 guard, which other joins still need.
  - Code it would refuse: `public int // cached⏎Get()` and `foreach (var /* c */⏎z in xs)`.
  - The maintainer already answered this as escalation 10 (3A: not declared). Nothing is left to ask.
- **Narrower option:** join only variable declarations, as #2102 originally scoped it. The maintainer's 1A rules this out.

_No other simpler option._

### Output questions

_None._ Every visible output within the run's issues is decided, by 1A, 2A, 3A, or decisions 1–3 taken under the maintainer's standing instruction (`00-lead.md`). Every cell I derived above is decided by FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-001, FMT-UNSUP-004, FMT-UNSUP-010, FMT-SPACE-021, or FMT-SPACE-024 as drafted.

### Internal choices

1. **The change doc's code-fix list is incomplete.** Its *What* and *Code-fix results* read as if only RH3202, RH7101, RH5419, and RH5401 change. RH2001, RH3205, RH3206, RH3208, RH3209, RH3210, RH5110, RH5113, and RH5417 also change today's measured output (see *Surfaces*): each keeps the line break behind the type, or behind `implicit`, in its result today.
   - These outputs follow from each fix's own "format as the formatter does" requirement together with 1A, so no output question arises.
   - Recommendation: name the principle (every fix that formats a declaration through the formatter now joins its head) and either list all of these fixes or mark the list as examples.
2. **RH5419-004 enumerates which gaps in front of `this` the formatter joins** (FMT-BREAK-011, -041, -052, -056). That enumeration is how its old text came to name a type-gap break as "kept". The fix's code reads the formatter result and does not depend on the list.
   - Option: keep the list, updated as drafted, or shorten it to "a bare line break the formatter joins does not withhold the fix".
   - Either gives the same visible output. Recommendation: keep it as drafted in this run (lowest churn) and accept that it can drift.
3. **Owner of `out int⏎x` inside a list element** (FMT-BREAK-056 vs FMT-BREAK-015): same output either way. The spec author's choice (FMT-BREAK-056) is fine.

### Issue goals

- The recommendation of option A (keep) is dropped. The maintainer chose join (1A), so this is a maintainer answer, not a lead decision.
- The *Before* block (name at the member column, modifier gap kept) is stale: today the name has a continuation indent, and the modifier gap is joined by FMT-BREAK-041. This is a goal change with no visible effect; the modifier gap needs no work.
- The property in the input (accessor-list expansion) is thoenissen/Reihitsu#1830's case. After this run, a bare break there is joined, and FMT-BREAK-024 lays out the property on one line. That matches the spec author's follow-up 4 and needs no change in this run.

### Architecture findings

_None._

- `CanJoinSignatureOntoAccessorList` is one shared helper with two consumers: RH5408 reads it on the source, and the formatter on its intermediate tree. That is no second owner.
- The disagreement it produces is an analyzer-formatter gap (FC-013), which `findings.md` excludes from architecture findings unless the class repeats. It goes to *Follow-up candidates*.

### Follow-up candidates

1. **RH5408 · Simple auto-properties should be single lined — a signature wrapped only behind a modifier or the type** (P11, the rule's own gap; also covers RH5401 and RH5419 for the same head gap).

   Input:
   ```csharp
   class C
   {
       public int
           P
       {
           get;
           set;
       }

       public
           int Q { get; set; }
   }
   ```

   Before (`main`): not reported (RH5408-002). The formatter rewrites both properties to `public int P { get; set; }` and `public int Q { get; set; }`. `Q` is already rewritten on `main` (FMT-BREAK-041); `P` will be after this run.

   After, A (recommended): both are reported, and the fix gives:
   ```csharp
   class C
   {
       public int P { get; set; }

       public int Q { get; set; }
   }
   ```

   After, B: not reported, as today.

   Why A: RH5408-002's reason (a wrapped signature cannot be put on one line) no longer holds for a bare line break that the formatter joins.

   The same question applies to RH5401 (`int⏎P => 1;`) and RH5419 (`int⏎this[int i] => i;`). Both are `no-diagnostic` today (`/tmp/sk/p3`), and both are joined after this run. The list is complete for the layout rules I found with this gap: RH5408, RH5401, RH5419.

2. I agree with the spec author's follow-ups 1–3 (type declaration keyword and name; a designation behind a recursive or list pattern; `checked+` spacing) and with note 4 on thoenissen/Reihitsu#1830. I have nothing to add to them.

## thoenissen/Reihitsu#2102

### Premise

The issue is real. Its four inputs (field, `int` local, `var` local, `foreach` variable) are in `/tmp/sk/p1` or the spec author's Q1 fixture, and all four are kept today with a continuation indent. They are reached through the CLI and through every fix listed under thoenissen/Reihitsu#1829, *Surfaces*.

### Mechanism and candidates

_N/A._ Shared with thoenissen/Reihitsu#1829.

### Breaking inputs

Shared with thoenissen/Reihitsu#1829. The cells that belong to this issue in particular:
- the trivia matrix, family (a), with the **directive** cells: `int⏎#if X⏎#endif⏎x = 1;` is kept, and a directive behind the type of a field with several declarators is refused (FMT-UNSUP-010). The local cell is pinned by `ContinuationLineIndentationTests.FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel`; none found for the field or the `#pragma` cell;
- the comment cells, already refused today (FMT-UNSUP-004), for which `UnsupportedVariableDeclarationTests` pins the refusal;
- the `foreach` cells (`var⏎z`, `ref var⏎z`, `var⏎(p, q)`).

### Surfaces

Shared with thoenissen/Reihitsu#1829.

### Refuse option

Shared with thoenissen/Reihitsu#1829. For this issue's narrow scope (fields, locals, `foreach`), the refuse option is keeping the break as written, with zero production cost. 1A rejected it.

### Output questions

_None._

### Internal choices

_None beyond those under thoenissen/Reihitsu#1829._

### Issue goals

- "Done when … including a comment or directive in the gap (declared unsupported or kept, as the maintainer decides)." The maintainer decided: kept (3A), with the existing refusals FMT-UNSUP-004 and FMT-UNSUP-010 unchanged. FMT-BREAK-056's comment paragraph states this. The goal stays as written; the tests cover the directive cells named above.
- No goal is dropped.

### Architecture findings

_None._

### Follow-up candidates

_None beyond those under thoenissen/Reihitsu#1829._

## Whole run

Commands run, all on b3d2a38:
- `scripts/compile-fixture.sh` on `/tmp/sk/p1`, `/tmp/sk/p5`, `/tmp/sk/sp/before`, and `/tmp/sk/sp/after`;
- `scripts/format.sh` twice on copies of `/tmp/sk/p1`, `/tmp/sk/p2`, `/tmp/sk/p4`, `/tmp/sk/p5`, and `/tmp/sk/sp/before`;
- `scripts/apply-fix.sh` for:
  - RH2001, RH3205, RH3206, RH3208, RH3209, RH3210, RH5110, RH5113, and RH5417 (all `fixed`, head kept in the result);
  - RH5408 (`no-diagnostic` on the wrapped head; `/tmp/sk/p2` fixed only the property `P`, whose signature is on one line);
  - RH5111 and RH7101 (`fixed`, head kept);
  - RH5401 and RH5419 on `/tmp/sk/p3` (`no-diagnostic`);
  - RH6001–RH6015 on both spacing forms (`no-diagnostic`).

The fixtures were deleted afterwards.
