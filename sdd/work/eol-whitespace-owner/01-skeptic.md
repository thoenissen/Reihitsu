Role: skeptic
Commit: ab2028c
Verdict: proceed narrower

The prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing was ignored for that reason.

## Premise

The issue (thoenissen/Reihitsu#2022, `agent-filed`) is partly real. It is a structural finding with no visible defect: every final output I checked already holds no whitespace at the end of a line. No MUST is violated except the stale remark. FMT-CLEAN-001 says "the formatter MUST remove", not "only the cleanup phase". FMT-BREAK-029's MUST binds only the line-break phase, and the claim of one owner stands only in its `Why:`. So the reproduction is a phase-level observation, not a wrong output.

I checked each remover the issue names, plus the siblings `rg` finds, against the cleanup phase's two rules (`CleanupPhase.CleanWhitespaceBeforeEndOfLine`: whitespace trivia directly in front of an end-of-line in the same list; `EndOfLineWhitespace.StripBeforeFollowingLineBreak`: the last trailing whitespace trivia when the trailing list holds no end-of-line and the next token's leading trivia starts with one). I also checked whether a caller reaches each one.

1. **`DocumentationCommentFormattingPhase` — real; covered by the cleanup phase; reached by the CLI and by code fixes.**
   - The phase has two removals:
     - `RelocateOffPositionDocumentationComments`, lines 168–173: the last whitespace trivia of the token in front loses its place, and then `count` end-of-lines are appended. When the count is 0 (a delimited comment), the end-of-line goes into the owning token's leading trivia instead.
     - `MoveBeforeOwningToken`, lines 124–128: the whitespace in front of the documentation comment in the owning token's leading trivia, for example the `/* banner */   ///` shape of FMT-DOC-002.
   - Without the first removal, the trivia becomes either `[…, ws, EOL]` in one list or `[…, ws]` + next leading `[EOL, …]`. The two cleanup rules cover exactly these shapes. Without the second removal, the leading trivia becomes `[/* banner */, ws, EOL, ///…]`, which `CleanWhitespaceBeforeEndOfLine` covers.
   - The phase runs only inside `FormattingPipeline`, which always ends in `CleanupPhase`. The only phase run outside the pipeline is the using phase (`ReihitsuFormatter.cs:387`). The phase edits only tokens inside the root (`isPreviousTokenInRoot`), so the token whose whitespace it removes is never the root's last token.
   - Callers: the CLI and whole-document formatting, for any file with a documentation comment written behind code (FMT-DOC-001). Also the RH7101 fix through `FormatNodeInDocumentWithContextAsync`, whose context holds such a comment (`ReihitsuFormatterFieldSplitTests`).
   - Trace of `doc1.cs` (below): the phase's output already lacks the whitespace. FMT-DOC-001's "the whitespace … MUST be removed" is a formatter-level requirement and is still met when cleanup removes it.
2. **`ExpressionBodiedMethodTransform`:72 and `ExpressionBodiedConstructorTransform`:68/74 — real, but the issue mislabels them.**
   - `RemoveTrailingWhitespace` on the trailing trivia of the parameter list's `)`, or of the initializer's `)`, acts only when `)` and `=>` share a line. If `=>` is on the next line, the list ends in an end-of-line and nothing is removed.
   - At that moment the whitespace is not in front of a line break. It separates `)` from the created `{`, from `where` (constraint clause), or from the `:` of a constructor initializer, all on one line. It only becomes end-of-line whitespace once `LineBreakPhase` moves the next token onto a new line (`DeclarationBraceLineBreakRewriter.EnsureConstructorInitializerOnNewLine` is unconditional, and so is brace placement).
   - Trace of `eb3.cs`: the transform writes `void M<T>()where T : class {N();}`. It removes a same-line separator, which belongs to the line-break phase and the cleanup phase, or to the spacing phase if the gap ever stayed on one line.
   - The sibling transforms that build the same block through `ExpressionBodyToBlockConverter.CreateBlock` remove nothing: finalizer, operator, conversion, and local function. Their whitespace survives until `CleanupPhase` removes it (traces of `eb1.cs` and `eb3.cs`, `~C() ` / `operator +(C a, C b)   ` / `int L() ` / `where T : class `). Same final output.
   - The existing phase-level tests pin the inconsistency: `ExpressionBodiedTransformTests` expects `int Foo(){return 42;}` and `C(){_x = 1;}`, but `public static C operator +(C a, C b) {return new C();}` and `~C() {Cleanup();}`.
   - Callers: the CLI and whole-document formatting, for any expression-bodied method or constructor that is not preserved (FMT-STRUCT-005).
3. **`ExpressionBodyToBlockConverter.ExtractSignificantTrivia`:140 — not in the issue's class.**
   - It strips the trailing whitespace of the significant trivia carried from the `;` of the expression body. That list ends behind the last directive or disabled text, so its final whitespace is the indentation in front of `;` on the line after `#endif`. That whitespace starts a line; it never ends one (trace of `eb2.cs`: `;` at column 0 after the structural phase, then placed by the indentation phase).
   - FMT-BREAK-029 says that whitespace starting a line is not decided there. This is out of scope.
4. **`TargetWriteBackUtilities` — real, but the cleanup phase cannot take it over.**
   - `EndTargetLineAsFormatted` (line 133, called from `ReihitsuFormatter.cs:353` and `:565`) and `WriteBackSplitFields`/`ReplaceTargetByFields` (lines 183 and 233) run after the pipeline. They act on trivia the pipeline's result does not supply: the target's original trailing trivia from the document, and the last token of the member in front of the target, outside the written-back fields.
   - The node-level spec demands the removal: FMT-PIPE-010 ("both MUST remove the whitespace directly in front of that line break, as document-level formatting removes it (FMT-CLEAN-001)") and FMT-PIPE-029 ("No whitespace is left at the end of a line").
   - Callers: every code fix that calls `FormatNodeInDocumentAsync`/`FormatNodeInDocumentWithContextAsync` on a target whose last line ends in whitespace, and RH7101 for the split. `ReihitsuFormatterNodeTrailingLineEndTests` (`WhitespaceBehindAConvertedMethodIsRemoved`, `WithContextWhitespaceBehindTheTargetIsRemoved`, `SplitFieldWhitespaceBehindTheTargetIsRemoved`, …) and `ReihitsuFormatterFieldSplitTests.FirstFieldOfATargetBehindAMemberOnItsLineStartsTheNextLine` pin them.
   - This is a remaining remover with a spec reason. The issue's second "Done when" alternative applies.
5. **Sibling the issue missed — `UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia` (lines 50, 61) — must stay.**
   - The using phase removes the whitespace and end-of-line run behind a directive before it writes the line break that ends the directive's line.
   - `OrganizeUsingDirectivesInDocumentAsync` runs this phase alone, "so the phase's output is the block's final layout" (FMT-PIPE-030), and the RH7201–RH7207 fixes take that output. No cleanup runs on that path, so this removal is the only one there.
   - Observed: `scripts/apply-fix.sh RH7201 /tmp/skeptic-eol/fix1` with `using Foo;   using System;` + blank line + `class C { }` (LF and CRLF) → `fixed (1 action(s), 1 iteration(s))`, output `using System;` / blank / `using Foo;` / blank / `class C …`, with no whitespace at any line end. The three spaces behind `using Foo;` are gone only because this builder strips them.
6. **The `EndOfLineWhitespace` remark is stale (FC-031).** It says node-level formatting applies `StripBeforeFollowingLineBreak` to the token in front of the target. `rg "StripBeforeFollowingLineBreak" src` finds one caller only, `CleanupPhase.cs:193`. `git log -S` gives no older evidence (the history starts at the import commit 13b0ed2). The remark's second sentence, that the documentation phase trims the same whitespace on its own, is true today and goes stale if item 1 changes.
7. **Line-break-phase removers, checked and out of class.** `LineBreakTriviaUtilities.CreateJoinedTrailingTrivia`:227 and `RemoveTrailingEndOfLineTrivia`:367, and `TernaryLineBreakRewriter`:156/194, remove whitespace together with the end-of-line they remove: a join (FMT-BREAK-031). `ChainLineBreakRewriter`:200 and `ArrayInitializerBraceLineBreakRewriter`:118 trim leading trivia, which is whitespace that starts a line. `EmptyTypeDeclarationSemicolonTransform.StripTrailingFormattingTrivia` is a join too. None removes whitespace in front of a line break that stays.

Commands (fixtures in `/tmp/skeptic-eol`, written with `printf`):

- `doc1.cs`: `class C\n{\n    int A;   /// <summary>B</summary>\n    int B;\n    int D; /** <summary>E</summary> */ int E;\n}\n`
- `doc2.cs`: `/* banner */   /// <summary>C</summary>\nclass C\n{\n}\n`
- `doc3.cs`: `class C\n{\n    int a, b;   /// <summary>c</summary>\n    int c;\n    int d; /* x */   /** <summary>e</summary> */ int e;\n}\n`
- `eb1.cs`: `class C\n{\n    C() : base() => M();\n    C(int a) : this()   => M();\n    ~C() => M();\n    void M() => N();\n    int N()   => 1;\n    static C operator +(C a, C b)   => a;\n}\n`
- `eb2.cs`: `class C\n{\n    void M() => N()\n#if A\n#endif\n        ;\n    void N() { }\n}\n`
- `eb3.cs`: `class C\n{\n    void M<T>() where T : class => N();\n    void N()\n    {\n        int L() => 1;\n    }\n}\n`

I ran `scripts/trace.sh <file> --passes 2` on each. Every fixture was stable after pass 2, and the whitespace that items 1 and 2 discuss was removed by `CleanupPhase` wherever no earlier component removed it. I then ran `scripts/format.sh` twice over LF and CRLF copies of all six: the second pass changed nothing, `rg '[ \t]\r?$'` found no trailing whitespace, and the CRLF output equals the LF output once CR is removed.

## Mechanism and candidates

Mechanism: a pipeline component removes whitespace trivia that ends, or will end once a later phase writes a line break, a line inside the formatted root. It decides this itself instead of leaving it to `CleanupPhase`, which runs last in every pipeline run. A component that runs where no `CleanupPhase` follows — after the pipeline, or as the only phase — is not a member.

Dispatch type: the components that write trivia, which are the phases in `FormattingPipeline.CreatePhases` plus the code the entry points run outside it (`ReihitsuFormatter.cs:353, 387, 565, 748–778`). I found the candidates with `rg` over `RemoveTrailingWhitespace|RemoveAt(.*Count - 1)|StripTrailing|TrimEnd` in `src/Reihitsu.Formatter`, and classified each:

| Component | Member? |
|---|---|
| `DocumentationCommentFormattingPhase` (previous-token trailing, owning-token leading) | yes |
| `ExpressionBodiedMethodTransform`, `ExpressionBodiedConstructorTransform` (both `)`) | yes (end-of-line only after the line-break phase) |
| `ExpressionBodyToBlockConverter.ExtractSignificantTrivia` | no: whitespace that starts a line |
| `UsingTrailingTriviaBuilder` | no while it is the only phase of FMT-PIPE-030; inside the full pipeline it duplicates cleanup, and it must stay for the standalone path |
| `TargetWriteBackUtilities` (three sites) | no: after the pipeline, demanded by FMT-PIPE-010/029 |
| `LineBreakTriviaUtilities`, `TernaryLineBreakRewriter`, `ChainLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `EmptyTypeDeclarationSemicolonTransform`, `HorizontalSpacingRewriter`:92, `ReihitsuFormatter.RemoveLeadingComments` | no: joins, leading whitespace, or comment removal |
| `DocCommentElementNormalizer` `TrimEnd` | no: text inside a documentation comment (FMT-DOC-005/006) |

## Breaking inputs

Failure classes that reach the change: FC-015 and FC-016 (the decision's owners and their sibling copies; the using builder is the sibling the issue missed); FC-010 and FC-017 (LF and CRLF, two passes); FC-012 (none of the phases between the remover and cleanup reacts to the whitespace that now survives); FC-025 (the expression-bodied member kinds); FC-028 (document versus node-level; the remover is inside the root either way); FC-031 (stale comments: the `EndOfLineWhitespace` remark, the `RegisterRelocation` parameter doc and inline comment "the token in front only loses the whitespace that ended its line", the `// Strip trailing whitespace from parameter list close paren` comment, and the class summary of `DelimitedDocumentationRelocationPhaseTests`, "removes the whitespace in front of it"); FC-033 and FC-035 (phase-level tests pin the phase's output; the final output must be asserted through the whole pipeline).

Matrix *Trivia in a gap*, for the gap the documentation phase splits:
- Trivia: none; a `/* */` comment in front of the documentation comment; the documentation comment's own form (`///` or `/** */`).
- A directive or disabled text cannot share the line in front of a documentation comment written behind code, because a directive starts its line, so those cells are not reachable.
- For the expression-body gap `)` → `=>`, the precheck refuses a comment, a directive, or disabled text (FMT-UNSUP-013), so only "none" is reachable there, on one line or with `=>` on the next line.

Matrix *Both sides of a removed token* (the transforms remove `=>` and `;`): the side touched here is the trailing trivia of the token in front of `=>`. The other sides are not changed by this issue.

Candidate inputs, each to be checked in final output through the whole pipeline (LF and CRLF, second pass unchanged):

| # | Input | Existing test that pins the final output |
|---|---|---|
| D1 | `int A; /// <inheritdoc/>` + `int B;` (FMT-DOC-001 example) | `BlankLineRequirementTests`, `BlankLinePhaseDocumentationCommentTests` (check which run the full pipeline) |
| D2 | D1 with a run of several spaces in front of `///` | none found |
| D3 | `int A; /** doc */ int B;` (count-zero path) | `DelimitedDocumentationRelocationTests` (full pipeline) |
| D4 | `int d; /* x */   /** e */ int e;` (comment in front of the moved delimited comment) | `DelimitedDocumentationRelocationTests` (pattern found; verify the shape) |
| D5 | `int d; /* x */ /// e` + `int e;` | `CommentBelowMultiLineTrailingBlockCommentTests`, `ReihitsuFormatterNodeBlankLineTests` (verify) |
| D6 | `/* banner */   /// <summary>C</summary>` + `class C` (owning-token leading path, FMT-DOC-002) | `TrailingDocumentationCommentPreservationTests`, `DocumentationCommentWithoutOwnEndTagTests`, `ReihitsuFormatterTests` (verify the whitespace) |
| D7 | `First, /** doc */` + `Second` (enum member) | phase-level `DelimitedDocumentationRelocationPhaseTests` only; full pipeline: none found |
| D8 | `int a, b;   /// c` + `int c;` (field split in front of the relocation, `doc3.cs`) | none found |
| D9 | D1 inside the context of the RH7101 fix (`FormatNodeInDocumentWithContextAsync`) | `ReihitsuFormatterFieldSplitTests.DocumentationCommentBehindTheTargetGoesWithTheMemberBehindIt` and neighbours |
| E1 | `void M() => N();` and `int N() => 1;` | `ExpressionBodiedTransformTests` is phase-level only; full pipeline: RH3202 / formatter structural regression tests (verify) |
| E2 | `C() => x;` and `C() : base() => M();` | none found for `base` |
| E3 | `C(int x) : this() => _x = x;` | `Regression/Structural/ExpressionBodiedConstructorTests.ConstructorWithThisOrBaseConvertsCorrectly` |
| E4 | `void M<T>() where T : class => N();` (constraint clause behind `)`) | none found for a method |
| E5 | `void M()` + newline + `    => N();` (`=>` on the next line; the removal is a no-op) | none found |
| E6 | E1/E2 as the target of a node-level code fix (`FormatNodeInDocumentAsync`), with whitespace behind the target | `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceBehindAConvertedMethodIsRemoved` |
| U1 | `using Foo;   using System;` through RH7201 (must stay unchanged) | none found for whitespace between two directives on one line; observed output above |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `DocumentationCommentFormattingPhase` | must change (the issue's goal), with its comments |
| `ExpressionBodiedMethodTransform`, `ExpressionBodiedConstructorTransform` | must change (the issue's goal), with the stale inline comment |
| `ExpressionBodyToBlockConverter` | must stay (not end-of-line whitespace) |
| `CleanupPhase`, `EndOfLineWhitespace` | code must stay; the `EndOfLineWhitespace` remark must change |
| `TargetWriteBackUtilities` | must stay (FMT-PIPE-010/029) |
| `UsingTrailingTriviaBuilder` / using phase | must stay (FMT-PIPE-030, RH7201–RH7207) |
| Line-break phase | not involved |
| Specs | FMT-BREAK-029 `Why:` and FMT-CLEAN-001 may name the remaining removers outside the pipeline (internal wording); no MUST changes |
| Phase-level unit tests (`ExpressionBodiedTransformTests`, `DelimitedDocumentationRelocationPhaseTests`, `DocumentationCommentFormattingPhaseTests`, `PhaseCombinationTests`, `StructuralTransformPhaseIntegrationTests`) | may change expected values; internal, nothing visible |
| Analyzers, code fixes, Fix All, `Reihitsu.Core`, rule docs, CLI | not involved; final and code-fix outputs must stay identical |

## Refuse option

There is no input class to refuse. No defect is visible, and the change would withhold no fix and leave no construct as written. Declaring a shape unsupported is not an option: no shape here costs a special case.

The real alternative is **no code change**: correct only the `EndOfLineWhitespace` remark (comment-only, provable with `scripts/verify-text-only.sh`) and state in FMT-BREAK-029 or FMT-CLEAN-001 which components remove the whitespace and why.

- Cost of the requested change: about 4 lines in the documentation phase (the removal at 168–173 and at 124–128, plus the count-zero bookkeeping it serves), about 8 lines in the two transforms, and updated phase-level expectations. No new type or mechanism.
- Cost of no change: zero lines, but the duplicate decisions stay inside the pipeline. The transforms' removal also stays a prediction of what the line-break phase will do with `{`, `where`, and `:` (question 10).

Both are cheap. The requested change is the better one because it removes the duplication rather than documenting it.

## Output questions

_None._ No caller of the repository gets a different output from the narrowed change. Every remover whose removal no later `CleanupPhase` would cover stays (items 4 and 5). If the test implementer's characterization shows a final-output difference for any candidate above after a remover is dropped, that case becomes an output question.

## Internal choices

1. **`TargetWriteBackUtilities` and the using builder restate cleanup's rule for trivia the pipeline does not end.**
   - (a) Keep them as they are, and name them in FMT-CLEAN-001 or FMT-BREAK-029 with FMT-PIPE-010/029/030 as the reason.
   - (b) Route them through the one owner, `EndOfLineWhitespace`. This is a small shared-helper change, but it widens the diff into node-level write-back.

   Recommend (a) for this run. The decision and its reason are already in FMT-PIPE-010/029/030. One difference matters for (b): `TriviaListUtilities.RemoveTrailingWhitespace` removes every trailing whitespace trivia, while `CleanWhitespaceBeforeEndOfLine` and `StripBeforeFollowingLineBreak` remove one. The two agree only for trivia lists the parser produced (no two adjacent whitespace trivia).
2. **`ExpressionBodyToBlockConverter.ExtractSignificantTrivia`'s removal of the indentation in front of `;`.** Recommend dropping it from this run's scope (not end-of-line whitespace; the indentation phase places that line anyway) and not filing a follow-up for it: the shape needs a directive in front of the `;` of an expression body and changes no output.
3. **Phase-level expectations.** Removing a remover changes what a phase-level test sees (for example, `int Foo() {return 42;}` instead of `int Foo(){return 42;}`), not what a user sees. Recommend updating those expectations and asserting the final output of each candidate through the whole pipeline (FC-033).

## Issue goals

- "Whitespace in front of a line break is removed by the cleanup phase alone": change it to "…alone **within the pipeline**". It cannot hold for `TargetWriteBackUtilities` (after the pipeline, FMT-PIPE-010/029) or for the using phase under `OrganizeUsingDirectivesInDocumentAsync` (the only phase, FMT-PIPE-030). Those take the issue's own alternative, "named in the spec with its reason". This changes no visible output.
- Drop `ExpressionBodyToBlockConverter` from the issue's list: the whitespace it removes starts a line. This changes no visible output.
- Add `UsingTrailingTriviaBuilder` to the list of remaining removers that are named but kept. This changes no visible output.
- "The formatter test suite keeps its final outputs": keep it, read as whole-pipeline, entry-point, and code-fix outputs. Phase-level expected values may change.
- "The `EndOfLineWhitespace` remark describes what the code does": keep it. Its documentation-phase sentence also has to follow the change.
- The issue frames this as a bug. No requirement's MUST is violated today, only the single-owner statement in FMT-BREAK-029's `Why:` and the stale remark. The PR should present it as removing duplicate owners, with unchanged output.

## Architecture findings

1. **One decision, three owners inside the pipeline.** Whitespace that ends a line inside the formatted root is removed by `CleanupPhase` (FMT-CLEAN-001), by `DocumentationCommentFormattingPhase` (relocation), and by `ExpressionBodiedMethodTransform` and `ExpressionBodiedConstructorTransform` (FC-015). Evidence: the trace of `doc1.cs` and the phase-level expectations above. The issue's own change removes it.
2. **The structural transforms predict a later phase's line break (FMT-PIPE-001).** They remove the separator behind `)` because the line-break phase will later put `{`, `where`, or the initializer's `:` on the next line. The finalizer, operator, conversion, and local-function transforms make no such prediction and give the same output.
3. **One rule stated in three places for trivia outside the pipeline's output:** `CleanupPhase`, `TargetWriteBackUtilities` (FMT-PIPE-010/029), and `UsingTrailingTriviaBuilder` (FMT-PIPE-030). Each restatement is required by an entry point where no cleanup follows. Recommend naming them (internal choice 1a), not restructuring.

## Follow-up candidates

_None._ `ExtractSignificantTrivia` is not worth an issue (internal choice 2). The restatements outside the pipeline are justified by their requirements.
