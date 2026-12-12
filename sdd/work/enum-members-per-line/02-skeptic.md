Role: skeptic
Commit: 591dcda
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue comment that records "answer A" carries the agent footer, so I treat it as a proposal (`sdd/policy.md`, *Issue intake*), as `00-lead.md` and `01-spec-author.md` do.

## Premise

Real, and reached by every caller kind.

- **CLI and whole-document formatting.** `scripts/format.sh` on `main`'s code (branch `src/` = `main`) leaves enum members on a shared line in every parent I tried, under LF and CRLF. Fixtures in `/tmp/skep/fmt` (inputs copied in `/tmp/skep/fmt_orig`); observed outputs:
  - `enum E { A, B, C }` (CRLF) → `{` / `A, B, C` / `}`.
  - `namespace N;⏎⏎enum E{A,B=2,C}` → `A, B = 2, C` on one line.
  - `namespace N { public enum E : byte { A = 0x1, B = A << 1, C = A | B } }` → `A = 0x1, B = A << 1, C = A | B` on one line.
  - `class C { enum E { A, B } struct S { enum F { X = 1, Y = 2 } } }` → `A, B` and `X = 1, Y = 2` each on one line.
  - `enum E⏎{⏎    A, // a⏎    B, C // c⏎}` → unchanged.
- **Code fixes.** `scripts/apply-fix.sh RH5404 /tmp/skep/fix` (LF and CRLF, one iteration each): `enum E { A, [Obsolete] B, C = 1 << 2 }` → `A, [Obsolete] B, C = 1 << 2` between braces; `enum E { A, /* c */ B, C } // tail` → `A, /* c */ B, C`, `} // tail`; `class C { enum E { A, B } void M() { } }` → `A, B`. The RH5110 fix formats the whole generic type (`RH5110…CodeFixProvider.cs:60`, `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`), as `01-spec-author.md` shows. The RH5111 fix of an enum member uses `FormatNodeInDocumentWithContextAsync` with the enum as context (`RH5111…CodeFixProvider.cs:94`), so the target keeps its line (FMT-PIPE-017); its result does not change.
- **No other fix reaches an enum's member list through the formatter.** I listed every caller of `ReihitsuFormatter` and of `BlankLineCodeFixUtilities.Format*` in `src/Reihitsu.Analyzer.CodeFixes`. Only RH5404 (the enum itself, or a type whose nested enum is a part kept as written), RH5110 (a generic type holding an enum), and RH5111 (one enum member) format code that can hold enum members. The others format methods, properties, statements, empty types, or documentation elements, which cannot hold an enum. No caller passes an enum to the detached `FormatNode`.
- **The old non-goal was not a decision.** "Enum member lists keep the line breaks the author wrote" goes back to the pre-split `line-breaks.md`, where it was listed next to unbraced embedded statements and tuple expressions with no `Why:`. No change doc under `sdd/changes/` decides it. `comma-behind-comment-unsupported.md` only observed that enum lists kept their comma layout.
- **The siblings agree with the spec's readings.** `scripts/format.sh` on `/tmp/skep/sib/s1.cs`:
  - `int _a; /* c */ int _b;` → `int _a; /* c */` / `int _b;`.
  - The switch arms `1 => 2, /* c */ 2 => 3` → `1 => 2, /* c */` / `2 => 3`.
  - `1 => 2, /* x⏎y */ 2 => 3` → `y */` / `2 => 3`. So the switch arms break behind a multi-line comment, and the type members do not (`01-spec-author.md`, follow-up 1).
  - In `/tmp/skep/sib2/s.cs`, multi-line collection initializers, object initializers, and collection expressions already get one element per line. Array initializers keep the rows the author wrote (FMT-BREAK-021). An enum's braces always stand on their own lines (FMT-BREAK-002), so FMT-BREAK-065 puts enums with the multi-line lists, not with the arrays. No sibling is left undecided, so I raise no `shape` question.
- **The change also fixes a bug on `main`.** For `A = 1, [Obsolete] B = 2` and `[Obsolete] A, [Obsolete][CLSCompliant(false)] B, C`, `main` leaves `[Obsolete]` behind the comma of the member in front (`A, [Obsolete]` / `[CLSCompliant(false)]` / `B, C`). That violates FMT-BREAK-027 ("each attribute list of a … member MUST start its own line"). The run fixes it through FMT-BREAK-065, and no new output decision is needed for it.

Severity: this is a feature for formatter completeness, not a defect. The issue's count (377 occurrences in 59 files) comes from the trivia-free measurement, and I did not re-measure it. The intake check and the fixtures above show the gap on `main`.

## Mechanism and candidates

_N/A_ (behavior change). Where the code decides:
- **Members.** `EnumDeclarationSyntax.Members` is a `SeparatedSyntaxList<EnumMemberDeclarationSyntax>`. A member's first token is the `[` of its first attribute list, or its identifier. The token in front of it is the separating comma, or `{` for the first member, which `DeclarationBraceLineBreakRewriter` breaks (FMT-BREAK-002).
- **`EnumMemberDeclarationSyntax` derives from `MemberDeclarationSyntax`.** `MemberLineStartRewriter` counts a line break inside a comment's text, and `BlankLineCodeFixUtilities.TryGetMemberColumn` accepts any `MemberDeclarationSyntax`. Both treat enum members only through that base type.
- **Today's owners of the gap.**
  - `LineBreakAssignmentRewriter.VisitEnumMemberDeclaration` owns the value behind `=`.
  - `EnumTrailingCommaRemovalTransform` owns the trailing comma (FMT-STRUCT-019).
  - `DocumentationCommentFormattingPhase` relocates a `/** */` or `///` written behind the comma in the documentation modes `Parse` and `Diagnose`, and inserts a blank line in front of it. On `main`, `A, /** doc B */ B` gives `A,` / blank line / `/** doc B */ B`.
  - The precheck refuses a comment, directive, or disabled text in front of an enum comma on a later line (FMT-UNSUP-009). `A /* x⏎y */, B` was skipped as unsupported.

## Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-007, FC-010, FC-012, FC-013, FC-016, FC-017, FC-019, FC-020, FC-021, FC-027, FC-030, FC-032, FC-033, FC-038, FC-040, FC-046. These do not reach the change:
- **FC-028:** no caller passes an enum to `FormatNode`.
- **FC-044:** no guard models a computed result.
- **FC-008:** applies only through the RH5404 Fix All row below.

**FC-013 check on the spec's expected outputs** (`/tmp/skep/exp`, the outputs of FMT-BREAK-065 examples 2–4 and of FMT-BREAK-038's enum example; `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF):
- RH5404, RH5517, RH5518, RH5204, RH5023, RH5103, and RH5033 report nothing.
- RH5104 reports the comments that share a line with code. They already share a line in the inputs, and the formatter keeps comments in place everywhere (`int _a; // first` is RH5104's own example). This is not new.
- RH5020 reports `/* c */ C`, a line the change keeps.
- No rule reports output that the change newly produces.

Matrices whose condition the change meets, with each cell, the expected output's source, and the existing test that pins it (`coverage-first.md`):

**Trivia in a gap** (the gap between a comma and the next member, which the change splits, and the comma-first gap, which it joins):

| Cell | Input → expected | Pinned by |
|---|---|---|
| none, one line | `enum E{A,B,C}` → one member per line | none found; `OneLineClassBodyMembersFullPipelineTests.KeepsEnumMembersOnSharedLine` pins today's `A, B` and has to change |
| `/* */` behind the comma, one line | `A, /* c */ B` → `A, /* c */⏎B` | none found |
| `/* */` in front of the comma, member's line | `F /* e */, G` → `F /* e */,⏎G` | none found |
| `/* */` starting the member's own line | `A,⏎/* c */ B` → unchanged | none found |
| multi-line `/* */` ending on the member's line | `A, /* x⏎y */ B` → `y */⏎B` (an output question in the change doc) | none found; `CommentBelowMultiLineTrailingBlockCommentTests.InsertsBlankLineBelowTwoLineTrailingBlockCommentBehindEnumMember` pins the neighbouring `First, /* a⏎b */⏎// Describes⏎Second` and must stay green |
| `/** */` behind the comma, `Parse`/`Diagnose` | `A, /** d */ B` → `A,⏎⏎/** d */ B`, as on `main` (documentation phase) | `DelimitedDocumentationRelocationTests.MovesDelimitedDocumentationBehindEnumMemberBelowBlankLine`, `DelimitedDocumentationRelocationPhaseTests.StartsNewLineInFrontOfDelimitedDocumentationBehindEnumMember` (check that the input is this shape) |
| `/** */` behind the comma, `None` (FC-040) | `A, /** d */ B` → `A, /** d */⏎B` (the comment trails the comma there) | none found |
| `//` behind the comma | `A, // a⏎B` → unchanged; `B, C // c` → `B,⏎C // c` | none found |
| `#if` with disabled text between members | the change doc's inactive-branch example | none found |
| `#if` active branch | `A, B,⏎#if !X⏎C, D,⏎#endif⏎F` → `A,`/`B,`/`#if !X`/`C,`/`D,`/`#endif`/`F` (today unchanged, `/tmp/skep/fmt/f05_ifactive.cs`) | none found |
| `#pragma` pair between members | `A,⏎#pragma warning disable CS0618⏎B, C⏎#pragma warning restore CS0618` → `B,⏎C` inside (`f04_pragma.cs`) | none found |
| `#region` between members | `A, B,⏎#region R⏎C, D⏎#endregion` → today `A, B,`/blank/`#region R`/blank/`C, D`/blank/`#endregion // R` (`f03_region.cs`); after: `A,`/`B,` and `C,`/`D` with the region's blank lines unchanged | none found |
| comma-first, comment behind the comma | FMT-BREAK-038's enum example (`, // c`) | none found |
| comma-first, `/** */` behind the comma, `Parse` | `A⏎, /** d */ B` → `A,⏎⏎/** d */ B` (today `A`/`,`/blank/`/** d */ B`, `/tmp/skep/cf/c4.cs`); `None` → `A, /** d */⏎B` | none found |
| comma-first trailing comma kept by FMT-STRUCT-019 | `A⏎, B⏎,⏎#if X⏎C,⏎#endif⏎}` → `A,`/`B,`/`#if X`… (today unchanged, `/tmp/skep/cf/c1.cs`) | none found |
| comma in front of a comment, refused | `A /* x⏎y */, B` and `A // c⏎, B` → refused (FMT-UNSUP-009) | `UnsupportedListSeparatorCommentTests` holds enum cases (5 enum hits); keep green |

**Documentation-comment ownership.** In every cell the comment has to document the same member after the change. The cells are `///` and `/** */`, each in front of the member's first attribute list and in front of a member without attributes, each in both documentation modes. Between two attribute lists is CS1587 territory and documents nothing. `/** */` and `///` written behind a comma move under the documentation phase today (`f01_doc.cs`: `A, /** doc B */ B, /// doc C⏎C` → `A,`/blank/`/** doc B */ B,`/blank/`/// doc C`/`C`). Pinned: the delimited-documentation tests above, `BlankLinePhaseDocumentationCommentTests.InsertsNoLineBreakInFrontOfDelimitedDocumentationBehindEnumMember` and `.SeparatesDelimitedDocumentationStartingItsLineFromEnumMember`, and `EndOfLineWhitespaceOwnerTests` (two enum tests). These have to stay green. A cell with an attribute list (`A, /** d */ [X] B`) was not found pinned.

**Parents of the handled node** (`EnumMemberDeclarationSyntax`; its parent is always the enum, so the axis is the enum's parent):
- compilation unit;
- block namespace;
- file-scoped namespace;
- class, struct, record, record struct, interface (nested);
- a file with top-level statements (`System.Console.WriteLine();⏎⏎enum E { A, B }` → `A, B` today; `/tmp/skep/cf/c3.cs` formats, CS8805 only because `compile-fixture.sh` compiles as a library).

Form: a one-line member, and a member spanning lines, which is the change doc's `D = A⏎| B, F` row and `[Obsolete]⏎B`. A conditional-expression value is also possible (`A = X⏎? 1⏎: 2, B`). Pinned: `EnumMemberValueLayoutTests`, `LineBreakRequirementTests.EnumMemberWrapBeforeEqualsAndWrapAfterEqualsAreJoined`, and `IndentationTests.EnumMembersCorrectIndentation` pin values and indentation. None pins a member behind a multi-line member on its line.

**Picking the last element** (FMT-BREAK-065 excepts the first member, whose gap is FMT-BREAK-002's):
- one member (`enum E{A}`);
- two members;
- three or more, so that first, middle, and last are distinct;
- a trailing comma behind the last member (`A, B, // c` → today `A, B // c` in `/tmp/skep/cf/c2.cs`; after: `A,⏎B // c`).

Pinned: `StructuralTransformRequirementTests.EmptyEnumKeepsItsBraces` pins the empty enum. The trailing-comma tests in `StructuralTransformPhaseIntegrationTests` and `TrailingCommaDocumentationCommentTests` pin comma removal. None pins one or two members after the change.

**Cost on the analyzer path** (RH5404 reaches the formatter): list length, small and deep. `LongExpressionCostTests.EnumMembersGrowLinearly` pins only members written one per line. No test was found for a long enum written on one line, which is the cell the change creates. `LongListPrecheckCostTests.LongEnumWithoutShapeIsCheckedByTheNodeLevelCheckWithinBudget` covers only the precheck.

**Other candidate inputs:**
- **Idempotency and line endings (FC-010, FC-017, FC-033).** Every formatter cell above needs both passes, under LF and CRLF.
- **RH5404 fix (FC-007, FC-032).**
  - `enum E { One, Two }` and the spec's three updated results. `RH5404ElementMustNotBeOnSingleLineAnalyzerTests` (11 enum shared-line hits) and `RH5404ElementMustNotBeOnSingleLineFormatterTests` pin today's results and have to change.
  - `enum E { A, [Obsolete] B, C = 1 << 2 }` → `A,` / `[Obsolete] B,` / `C = 1 << 2`. The attribute list stays on its member's line because the member is a part (RH5404-003, unchanged sentence). Whole-document formatting gives `[Obsolete]⏎B`. RH5517 reports `[Obsolete] B` both before and after the fix (`/tmp/skep/fix517`), so no new diagnostic. Not pinned.
  - Fix All on a class and its nested one-line enum (the spec's `class C { enum E { A, B }; // note }`).
- **RH5110 fix.** The change doc's generic type that holds an enum. Pinned: none found for a nested enum. `RH5110…FormatterTests` and `RH5110…AnotherBuildTests` have to stay green.
- **RH5111 fix.** An enum member behind another member, with a wrapped value (`A = 1, B =⏎        2` → `A = 1, B = 2`), and behind several spaces (change 17 of `context-target-first-line.md`). Pinned: `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests` (one shared-line enum hit). It has to stay unchanged.
- **Other existing tests with enum members on a shared line, to re-check.** `LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized` (2 hits), `DeclarationClosingBraceSemicolonRemovalTests` (1), and the self-hosting `RuleDocumentationExampleOutcome`, if it formats the rule pages' examples. The RH5509, RH5510, RH5517, RH8013, and RH8014 tests have shared-line enums in fixtures, but their fixes do not call the formatter, so their expected values should not change.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` (enum member line starts; comma-first commas of an enum) | must change |
| `DocumentationCommentFormattingPhase`, `BlankLinePhase`, `IndentationPhase` | must stay; their decisions on enum members are unchanged and must still hold on the new lines |
| `PrecheckPhase` (FMT-UNSUP-009 for enum commas) | must stay |
| `StructuralTransformPhase` (`EnumTrailingCommaRemovalTransform`) | must stay |
| RH5404 code fix | output changes through the formatter, no code change expected; rule page edited (done) |
| RH5110 code fix | output changes through the formatter for nested enums, no code change |
| RH5111 code fix | must stay (FMT-PIPE-017 keeps the target's line) |
| RH5404, RH5517, and other analyzers | must stay; nothing new is reported (FC-013 check above) |
| Fix All (RH5404) | must stay; expected values change |
| `Reihitsu.Core` | not involved |
| CLI | not involved beyond formatter output |
| Tests | must change: new FMT-BREAK-065/038 tests; update `KeepsEnumMembersOnSharedLine` and the RH5404 enum results |

## Refuse option

- **Leave the construct as written (option C of the issue).** It costs no production code, and it is today's behavior. The class is not rare: enums written on one line, or with several members on a line, are ordinary code, and the issue's measurement counts 377 occurrences. Refusing would leave a gap of ordinary syntax that *Formatter completeness* calls core work. Choosing C is the maintainer's answer to the change doc's first output question, not a local refusal.
- **The requested change is small.** `LineBreakInitializerRewriter.VisitSwitchExpression` already does the same for switch arms in two steps: `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine` (FMT-BREAK-038) and then `TokenGapNormalizer.EnsureTokenStartsLine` for each arm after the first. Those steps count line breaks as SHARED-BLANK-008 does (verified on switch arms above). Reusing them for `EnumDeclarationSyntax.Members` needs no new type or mechanism. I expect tens of production lines, not hundreds.
- **Declaring a shape unsupported.** Not an option worth asking. No enum-member shape costs a special case. The multi-line comment case is decided by the shared SHARED-BLANK-008 count, disabled text needs no handling, and the comment-in-front-of-a-comma shape is already declared (FMT-UNSUP-009). A shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*).
- **A narrower change: one member per line only for an enum written on one line, keeping the rows an author broke.** This changes visible output (it is option C for authored rows). It also fails the trivia-free measurement, because the authored file and its token-only copy then format differently. The issue's options already cover it as A versus C, so it adds no reading.

## Output questions

_None beyond the change doc._ Its *Visible output changes* entries go to the maintainer in the batch before the test implementer: the basic layout, the comma-first input, the member behind a multi-line comment, the inactive branch, the RH5404 and RH5110 results, and the RH5404 page sentence. Two boundary cases are not shown there. Unchanged requirements decide both, so they are not in question, but the maintainer sees both sides of the layout boundary only if they are shown. I recommend that the spec author add them to *Visible output changes*:

- RH5404 on `enum E { A, [Obsolete] B }`. Before: `A, [Obsolete] B` between braces. After: `A,` / `[Obsolete] B`, with the list kept on its member's line by RH5404-003. Whole-document formatting gives `[Obsolete]` / `B`.
- Whole-document formatting of a documented member written behind a comma, `A, /** d */ B`. Before and after in `Parse`: `A,` / blank line / `/** d */ B`. This shows that the blank line in front of a documented member is the documentation and blank-line phases' and not FMT-BREAK-065's. Today the change doc says "No blank line is inserted between members", which a maintainer could read as covering this case.

## Internal choices

- **Which code implements FMT-BREAK-065.** The switch-arm path (`CollapseSeparatorsToPreviousElementLine` + `EnsureTokenStartsLine`), or `MemberLineStartRewriter`, which the base type `MemberDeclarationSyntax` invites. `MemberLineStartRewriter` counts a line break inside a comment's text, against FMT-BREAK-065's SHARED-BLANK-008 count, so it would keep `y */ B` on one line. Recommend the switch-arm path. The multi-line-comment cell above catches the other choice.
- **Change doc wording.** "No blank line is inserted between members" could say "FMT-BREAK-065 inserts no blank line between members", with the documented-member case above as an example. Recommend the narrower wording, since no output changes.

## Issue goals

The issue is `agent-filed`, and its one "Done when" item ("the chosen layout is specified and implemented with tests") serves its purpose. I would drop nothing. Its option B (a line-length limit) depends on a width setting the formatter does not have. The change doc already rejects it on that ground, and no output changes because of that.

## Architecture findings

_None for the run._ The "does a member start its own line" decision has two statements in the line-break phase. `MemberLineStartRewriter` (type members) counts a line break inside a comment's text. `TokenGapNormalizer.EnsureTokenStartsLine` (switch arms, and enum members if the recommended path is taken) does not. This predates the run, and the run does not depend on it if it takes the switch-arm path. It is the structural cause behind `01-spec-author.md` follow-up 1, which should name it.

## Follow-up candidates

1. **`01-spec-author.md` follow-up 1** (a type member behind a multi-line comment). Add its structural cause: two line-start helpers that count a line break inside a comment differently (above).
2. **`01-spec-author.md` follow-up 2** (P11 new-rule candidate for enum members on a shared line). Agreed.
3. **RH5517 · Field attributes must be on their own line — the fix on an enum member behind another member.** This is SHARED-FIX-007's definition that a comma between enum members belongs to no member, so the RH5517 fix does not separate `B, C`. It is outside the run's issues, and nothing changes in this run because the fix does not call the formatter.

   Input:
   ```csharp
   enum E
   {
       A, [X] B, C
   }
   ```

   Before (`main`, `sdd/specs/shared/attribute-targets.md` SHARED-ATTR-008 example):
   ```csharp
   enum E
   {
       A, [X]
       B, C
   }
   ```

   After, A (recommended): unchanged.

   After, B:
   ```csharp
   enum E
   {
       A,
       [X]
       B,
       C
   }
   ```

   Why A: the fix stays narrow (SHARED-FIX-006), its result is reported by no rule, and the formatter lays out the rest (P11). File this only if the lead wants SHARED-FIX-007 to track FMT-BREAK-065.
