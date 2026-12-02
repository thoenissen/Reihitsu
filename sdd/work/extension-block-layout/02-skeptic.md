Role: skeptic
Commit: 51682e1
Verdict: #1785: proceed; #1636: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue bodies name a cause and prescribe a solution (one owner for the kind set); I treated both as claims and checked them against the code (below).

Fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/sk/`. Every fixture compiled with `scripts/compile-fixture.sh` unless stated otherwise. Each formatter result is from `scripts/format.sh` on a copy of the fixture. A second run on that output changed 0 files in every case, so every output quoted here is stable today.

## thoenissen/Reihitsu#1785

### Premise

The issue is real, and the CLI reaches it. Whole-document formatting (`scripts/format.sh`) of any file that holds an extension block written with K&R braces or on one line keeps the braces where they were written, while the members between them are split (FMT-BREAK-007).

- Code: `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationBraceLineBreakRewriter.cs`) accepts `ClassDeclarationSyntax or StructDeclarationSyntax or InterfaceDeclarationSyntax or RecordDeclarationSyntax or UnionDeclarationSyntax` and nothing else. `MemberLineStartRewriter` and `LineBreakListRewriter` already override `VisitExtensionBlockDeclaration`, which is why the members are split and the parameter-list opener is collapsed today.
- Observed (`sk/in/c01…c10`, output in `sk/p1/`): for example, `extension(int value) /* c */ { public int Twice => value * 2; }` becomes `extension(int value) /* c */ {⏎        public int Twice => value * 2; }`.
- The code fixes reach it too:
  - The RH5404 fix of a type that holds an extension block (change doc, change 6). It formats the type, and the block inside keeps glued braces.
  - Once the fix is offered for the block itself (change 5), the RH5404 fix on the block.
- Today's output contradicts no requirement with a `Why:`. The only text that defended it was RH5404-003's withheld-fix paragraph. Its `Why:` described a formatter limitation ("the formatter does not place the braces"), not a reason for keeping the layout.
- `sdd/changes/2026-11/constraint-clause-wrap.md` (*Scope: extension blocks*) left this open on purpose. `sdd/changes/2026-11/region-column-nested-rows.md` already treats the block like a nested type.

An existing SHARED-DIAG-010 tension goes away with either answer to the empty-block question. The formatter keeps `extension(long value) { }` on one line, and RH5404-001 reports exactly that shape. The rule had no fix for an extension block, so strictly the requirement did not cover it yet. Once change 5 offers the fix, the formatter has to stop keeping that shape, and both A and B stop keeping it.

### Mechanism and candidates

_N/A._ This is a behavior change. Dispatch facts for the test implementer:

- Roslyn 5.12 parses `ExtensionBlockDeclarationSyntax` as a `BaseTypeDeclarationSyntax`. The RH5404 analyzer and fix already cast it as one, and `ArchitectureTests/General/TypeDeclarationKindsTests` pins the kind `ExtensionBlockDeclaration`.
- An extension block whose opening brace is missing (`extension(int v);`) is the semicolon form. `IsBracedTypeDeclaration` already skips a declaration whose opening brace is missing.
- Parents of the block (matrix *Parents of the handled node*): only a top-level, non-generic, static class compiles. Other parents parse but do not compile (`scripts/compile-fixture.sh sk/par`):
  - nested static class, generic static class, namespace, non-static class: CS9283;
  - extension block inside an extension block: CS9282;
  - attribute on the block: CS7014.
  These are rare, so they are no candidates. The class itself may stand in a block namespace, in a file-scoped namespace, or at top level, and may be written on one line or on several.

### Breaking inputs

Applicable classes: FC-003, FC-004, FC-010, FC-012, FC-013, FC-017, FC-019, FC-021, FC-026, FC-027, FC-028 (only through the RH5404 fix's document-scoped target), FC-007, FC-008, FC-009, FC-030, FC-031 (the RH5404 fix's guard comment, and the `<summary>` of `DeclarationBraceLineBreakRewriter`, which says "type and namespace declarations").

Matrices that apply: *Trivia in a gap* (the change splits three gaps: header → `{`, `{` → first member, last member → `}`), *Parents of the handled node* (above), and *Picking the last element* (`EnsureFirstContentOnNewLine` picks the first token behind `{`, so zero, one, and three or more members). *Both sides of a removed token*, *Documentation-comment ownership*, and *Tokens that touch* do not apply: the change removes no token, moves no declaration's first token, and builds no node.

The class analog is the expected value: the brace placer that types already use is the code the change extends to the block. Each analog below is today's stable class output (`sk/cls/in/k1.cs` → `sk/cls/p/k1.cs`, `sk/glued/in/g1.cs`, `sk/doc/in/d1.cs`). Candidates:

| # | Input (inside `static class E { … }`) | Today | Class analog today (expected for the block) | Existing test |
|---|---|---|---|---|
| 1 | `extension(int value) /* c */ { public int Twice => value * 2; }` | `extension(int value) /* c */ {` ⏎ `public int Twice => value * 2; }` | `class A /* c */` ⏎ `{` ⏎ member ⏎ `}` | none found |
| 2 | `extension(long value) // c` ⏎ `{ public long Twice => value * 2; }` | `{` stays alone, `}` glued to the member | `{` ⏎ member ⏎ `}` | none found |
| 3 | `extension(int value) { // c` ⏎ `public int Twice => value * 2; }` | unchanged | `class C` ⏎ `{ // c` ⏎ member ⏎ `}` (FMT-BREAK-003) | none found |
| 4 | `extension(long value) { /* c */ public long Twice => value * 2; /* d */ }` | `{ /* c */` ⏎ `… /* d */ }` | `{ /* c */` ⏎ `… /* d */` ⏎ `}` | none found |
| 5 | Empty: `{ }`, `{ /* c */ }`, `{ // c` ⏎ `}`, `{` ⏎ `}` | all unchanged | an empty enum's: `enum F` ⏎ `{ /* c */` ⏎ `}`, and `enum G` ⏎ `{ // c` ⏎ `}` (reading A) | none found |
| 6 | `/** c */` in front of `{` and in front of `}` (`sk/doc/in/d1.cs`) | glued | `class A /** c */` ⏎ `{`; `… => 1; /** d */` ⏎ `}` | none found |
| 7 | `/* c */ {` and `/* d */ }`, each glued at the start of its own line | kept | kept, for a class and an enum alike (`sk/glued`) | `GluedCommentBlankLineTests.RemovesBlankLinesAboveCommentsGluedToExtensionBlockBraces` already pins the block, and the run must keep it green |
| 8 | Directive behind a glued `{`: `extension(int value) {` ⏎ `#if DEBUG` … `#endif` ⏎ `}`; and `#pragma` in front of `}` (`sk/in/c04`) | `{` stays on the header line | `{` on its own line; the directives stay where they are | none found |
| 9 | `#region`/`#endregion` inside a block with a glued `{` (`sk/in/c04`) | `{` glued; the region is formatted | `{` on its own line | `UnsupportedRegionInsideMemberTests` pins only the precheck |
| 10 | Members: zero, one, three, with a doc comment behind `{` (`sk/in/c09`) | three: `}` glued to the third member | the first member on its own line, `}` alone | three-member case: none found; split members: `OneLineClassBodyMembersFullPipelineTests.SeparatesMembersInExtensionBlock` |
| 11 | Several blocks on one line: `extension(long value) { … } extension(short value) { … }` (FC-026) | split into blocks with glued braces | each block Allman | none found |
| 12 | Block with a semicolon behind it: `extension(int value) { … };` | semicolon removed, braces glued (`sk/in/c06`) | semicolon removed, Allman | `DeclarationClosingBraceSemicolonRemovalTests` (Allman input only) |
| 13 | Static members, `extension(int) { public static int Zero => 0; }` (receiver without a name) | glued | Allman | none found |
| 14 | CRLF input of 1 and 5 (FC-010) | — | inserted line breaks are CRLF | none found |

RH5404 code fix (change 5; FC-007, FC-008, FC-009, FC-030). Today `scripts/apply-fix.sh RH5404 sk/r5404/in` gives `no-fix-offered` for every extension fixture, under LF and CRLF.

- 15: `extension(int value) /* c */ { public int D => value; }` and `extension(int value) { /* c */ }`. The fix must be offered and must converge in one iteration under LF and CRLF.
- 16: Block on the header line of a class whose braces are on different lines: `static class X { extension(int value) { public int D => value; }` ⏎ `}`. Only the block is reported. Class analog today (`apply-fix.sh RH5404`, `nested_class.cs`, LF and CRLF): `static class X { class Y` ⏎ `                 {` ⏎ `                     public int D => 1;` ⏎ `                 }` ⏎ `}`. The block will get the same shape. That is the open non-goal of thoenissen/Reihitsu#1446, not a new question.
- 17: Fix All on `static class X { extension(int value) { } }` and on the change doc's change 5 input. The type's diagnostic and the block's diagnostic nest. `VerifySingleLineTypeHoldingASingleLineExtensionBlockKeepsItsFixWhileTheBlockGetsNone` asserts that the block gets no action. It has to be rewritten, together with these RH5404 tests that call `VerifyNoCodeFixIsOffered` for a block:
  - `VerifySingleLineExtensionBlockIsFlagged`
  - `VerifyEmptySingleLineExtensionBlockIsReportedOnItsKeywordWithoutCodeFix`
  - `VerifyGenericSingleLineExtensionBlockIsReportedOnItsKeywordWithoutCodeFix`
  - `VerifySingleLineExtensionBlockBehindAnotherTypeIsReportedOnItsKeywordWithoutCodeFix`
  - `VerifySingleLineExtensionBlockBehindAUsingDirectiveIsReportedOnItsKeywordWithoutCodeFix`
- 18: Both sides of the semicolon guard (FC-003):
  - `extension(int value) { public int D => value; };`: the fix is offered.
  - `extension(int value) { public int D => value; } /* c */ ;`: the fix is withheld by `HasMeaningfulTriviaInFrontOfSemicolon`, which already accepts a `BaseTypeDeclarationSyntax`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakPhase` (brace placement) | Must change |
| Formatter, `StructuralTransformPhase` (FMT-STRUCT-017) | Must stay under reading A; must change under reading B |
| Formatter, `IndentationPhase`, `BlankLinePhase` | Must stay. Allman blocks are fixed points today (`sk/bl`, the spec author's probes) |
| RH5404 analyzer | Must stay |
| RH5404 code fix | Must change (drop the extension-block exclusion and its comment) |
| RH5404 Fix All (`BatchFixer`) | Must stay; test it (17) |
| `Reihitsu.Core` | Not involved (`EmptyTypeDeclarationSemicolonAnalysisUtilities` already handles extension blocks) |
| Rule page RH5404 | Must change (change 7, already written) |
| Other code fixes that format through the formatter | Not involved. I checked the callers of `FormatMemberOnLinesOfItsOwnAsync` and `FormatNodeInDocumentAsync`: none other formats a node that holds an extension block in compiling code. The blank-line and expression-body fixes format a member inside a block, never the block |
| Tests | Must change: the RH5404 tests listed in 17 |

### Refuse option

- Leave the block as written: this is option B of the issue. It saves one line of production code. The production change is two list entries in two formatter rewriters, one RH5110 registration with its handler, and one deleted guard in the RH5404 fix: no new type, no new mechanism.
- Extension blocks are ordinary C# 14 code, not a rare class. Refusing would leave a construct unformatted for code people commonly write, so it is not a local refusal. It is the maintainer's B, already offered in the change doc.
- Declaring a shape unsupported: none here. The change adds no special case and deletes none. The one neighbouring shape, trivia between a closing brace and a type's own semicolon, was already ruled moot in `sdd/changes/2026-12/type-semicolon-removal.md` (question 8).
- Withholding the RH5404 fix for the block, as today, is a supported end state. But it leaves RH5404's empty-block shape reported while the formatter keeps it. Under the change the fix is free.

### Output questions

No new one. Changes 1, 3, 5, 6, and 7 of the change doc are this issue's visible changes, and the spec author's empty-block question (A, braces on two lines; B, `extension(long value);`) stands. I recommend A, for the spec author's reason. In addition:

- The spec author says B "gains the extension block (with a version gate)". `extension(long value);` compiles with `scripts/compile-fixture.sh sk/semi14 --lang-version 14` and with the default version. Extension blocks themselves need C# 14, so B needs no gate beyond the one the block already has.
- Under A, the RH5404 page's sentence "A type with a one-line empty body is turned into a semicolon declaration instead … because an empty brace body would immediately be reported again by the rule for empty types of that kind" still reads correctly. Its reason clause limits it to kinds that have an empty-type rule, as it already does for enums. No extra page text is needed.

### Internal choices

The narrow change adds `ExtensionBlockDeclarationSyntax` to `IsBracedTypeDeclaration`. The alternative selects the braced declarations by the syntax base type. The output is the same either way; see *Architecture findings*. Recommendation: the lead decides (findings.md).

### Issue goals

- Keep the specs, the change doc, and the "If A" layout with regression and idempotency tests.
- Drop "the kind set has one owner", with no visible change:
  - The issue's own agent comment reports that a single derived set is not achievable with typed `Visit…` overrides.
  - thoenissen/Reihitsu#1788 (closed, completed) chose the remedy for list drift: `TypeDeclarationKindsTests`, which fails when Roslyn's type-declaration kinds change.
  - The kind lists in `indentation.md`'s base-list paragraph, RH3202-001, and `RegionDirectiveUtilities` decide other rules. An extension block has no base list.
- Correct the motivation, which is stale: it says the members stay glued. They do not: FMT-BREAK-007 already splits them (`sk/p1/c07`, `OneLineClassBodyMembersFullPipelineTests.SeparatesMembersInExtensionBlock`). Only the braces and the `where` keyword stay. No visible change.

### Architecture findings

These lists name which declarations get type layout. Each states for its own rule a set that the Roslyn base type already states, so the lists drift apart one kind at a time. The run's two issues are exactly such drift:

- Formatter, line-break phase:
  - `MemberLineStartRewriter` and `LineBreakListRewriter`: typed overrides, extension block included.
  - `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration`: a type list, extension block missing.
  - `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter`: a type list, extension block missing.
- Analyzers:
  - RH5404: kind registrations, extension block included.
  - RH5110: kind registrations, extension block missing, and `RecordStructDeclaration` missing as well (thoenissen/Reihitsu#1844, thoenissen/Reihitsu#1154, both open).

After this run, both formatter lists cover every brace-bodied `TypeDeclarationSyntax` subtype Roslyn 5.12 has: class, struct, interface, record and record struct, union, and extension block. A match on the base type would then state the same set without a list, with no output change.

RH5110's kind registrations cannot simply follow the base type: that would also report record structs, which is the open output question of thoenissen/Reihitsu#1844.

Per findings.md the lead decides between a narrow fix and the structural shape. The structural shape stays inside the components the run changes and adds no type.

### Follow-up candidates

_None._ RH5110 on record structs is already filed (thoenissen/Reihitsu#1844, thoenissen/Reihitsu#1154). thoenissen/Reihitsu#1446 keeps its RH5404 half (candidate 16).

## thoenissen/Reihitsu#1636

### Premise

The issue is real. Both surfaces are silent today.

Formatter:

- `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter` lists class, struct, interface, record, union, method, delegate, and local function, but not `ExtensionBlockDeclarationSyntax`.
- Observed (`sk/in/c05`, `sk/in/c08`, `sk/in/c10`): `extension<T>(T value) /* c */ where T : class { … }` keeps `where` on the header line.
- `where` clauses that already start a line are indented by FMT-INDENT-017 today: `extension<T>(T[] values) // c` ⏎ `    where T : struct {` becomes `        where T : struct {`. This confirms the issue's claim that the indentation side reaches every owner.

Analyzer:

- RH5110 registers class, struct, interface, record (`RecordDeclaration` only), union, method, delegate, and local function, but not `ExtensionBlockDeclaration`.
- `scripts/apply-fix.sh RH5110 sk/r5110/in` gives `no-diagnostic` under LF and CRLF for `static class S { extension<T>(T value) where T : class; }`.

Callers: the CLI on any file with a generic extension block that has a constraint, and the RH5110 fix once it reports.

RH5110 is the rule for this construct, so the gap is the rule's own (P11). FMT-BREAK-023's `Why:` ("RH5110 reports the same shape") supports the change.

### Mechanism and candidates

_N/A._ This is a behavior change.

- The RH5110 fix needs no new path. `FindDeclaration` returns `clause.Parent`, the extension block is a `MemberDeclarationSyntax`, so the fix runs through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`. Its semicolon guard already takes any `BaseTypeDeclarationSyntax`.
- The analyzer's expected column is the first token's column plus four. For a block, the first token is `extension`. The block takes no attributes (CS7014, `sk/par/p6_attr.cs`) and no modifiers (CS0106, the spec author's check), and a doc comment is trivia. So the analyzer's column agrees with FMT-INDENT-017's (FC-013): column 8 for a block at column 4, as the spec author's `b023` and `r5110_1` probes show.

### Breaking inputs

Applicable classes: FC-003, FC-007, FC-008, FC-010, FC-013, FC-017, FC-019, FC-021.

| # | Input (inside `static class E { … }`) | Today | Class analog today (expected) | Existing test |
|---|---|---|---|---|
| 1 | `where` behind `)` with no space: `extension<T>(T value)where T : class { … }` | kept | covered by the spec example | none found (FMT-BREAK-023's new example) |
| 2 | Two clauses on the header line; second clause on the first clause's line (`sk/in/c05`, third block) | kept | each `where` on its own line, column 8 | none found |
| 3 | `/* c */` in front of `where`: `extension<T>(T value) /* c */ where T : class` | kept | `class H<T> /* c */` ⏎ `        where T : class` | none found |
| 4 | `// c` behind the header, `where` on the next line in column 4 | moved to column 8 today | unchanged | `ConstraintClauseAlignmentTests` (column only) |
| 5 | `/** e */` in front of `where` (`sk/doc/in/d1.cs`) | `extension<T>(T value)` ⏎ (blank line) ⏎ `        /** e */ where T : class {` | `class G<T>` ⏎ (blank line) ⏎ `    /** e */ where T : class;`: the same blank line, which FMT-BLANK-011 gives a documentation comment that starts its line | none found; rare (a doc comment outside a doc position) |
| 6 | Semicolon-bodied block: `extension<T>(T value) where T : class;` (`sk/r5110/in/semi.cs`) | kept; RH5110 silent | `record struct R<T>(T X)` ⏎ `    where T : struct;` | none found. FMT-BREAK-023's text ("every where clause of an … extension block") covers it; the spec has no example |
| 7 | `where` and a glued `{` on one line: `… where T : notnull { … }` (`sk/in/c08`) | kept | `where` and `{` each on their own line | none found |
| 8 | Wrapped parameter list: `extension<T>(` ⏎ `T value) where T : class { … }` (`sk/in/c10`) | the parenthesis is collapsed, `where` kept | each on its own line | `LineBreakRewriterTests` (parenthesis only) |

RH5110 analyzer and fix:

- 9: Both sides of the column boundary (FC-003):
  - on the header line: reported;
  - in the column of `extension`: reported;
  - four columns right of `extension`: not reported.
  RH5110-001's new example carries all three.
- 10: A line led by a comment in front of `where` (SHARED-COMMENT-011), for a block.
- 11: Nested Fix All (FC-008): a block whose `where` is on its header line holds a method `public void M<U>() where U : T { }` with its own diagnostic. The block's fix formats the method too (`DocumentOrderFixAllProvider`).
- 12: The semicolon-bodied block of 6, through the fix. LF and CRLF for 9 and 11 (FC-010).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, `LineBreakPhase` (constraint clauses) | Must change |
| Formatter, `IndentationPhase` (FMT-INDENT-017, FMT-INDENT-032) | Must stay (already applied) |
| RH5110 analyzer | Must change (report extension blocks; record structs stay out, see thoenissen/Reihitsu#1844) |
| RH5110 code fix | Must stay (it already reaches the block); its tests must change |
| RH5110 Fix All | Must stay; test it (11) |
| Rule page RH5110 | Not involved (it names no declaration kinds) |
| `Reihitsu.Core` | Not involved |

### Refuse option

- Leave `where` on the header line and keep RH5110 silent: this is the issue's option B. It saves one list entry and one registration with its handler (about 15 lines). Generic extension blocks with constraints are ordinary code, not a rare class.
- Declaring a shape unsupported: none; no special case is involved.
- No simpler option. No helper in `src/Reihitsu.Core` decides which declarations own constraint clauses. The RH5110 analyzer and the formatter rewriter each state that set themselves; see #1785's *Architecture findings*.

### Output questions

No new one. Changes 2 and 4 of the change doc cover this issue's visible changes. Candidate 6, the semicolon-bodied block, follows from FMT-BREAK-023's unchanged "every" and puts nothing new in question.

### Internal choices

_None._

### Issue goals

- Keep the formatter and RH5110 changes with regression, idempotency, and LF/CRLF fix tests.
- Drop "Derive the owner set once if this is implemented", with no visible change. The reason is the same as #1785's dropped goal, and an owner set derived for RH5110 would pull in record structs, which is thoenissen/Reihitsu#1844's open output question.
- "The rule page changes only where RH5110's report description names the declarations" holds as it stands: the page names none, so it does not change.

### Architecture findings

See #1785. It is the same finding: `GetConstraintClauseAdapter` and the RH5110 registrations are two of the lists named there.

### Follow-up candidates

_None._

## Whole run

- `scripts/compile-fixture.sh` compiled every quoted fixture except those in `sk/par`, which are deliberately non-compiling.
- `scripts/format.sh`: two passes on every formatter fixture; the second pass changed 0 files in every set.
- `scripts/apply-fix.sh RH5404 sk/r5404/in` and `scripts/apply-fix.sh RH5110 sk/r5110/in` were run under LF and CRLF, with the results quoted above.
- No repository file other than this handover was changed.
