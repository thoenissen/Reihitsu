Role: spec author
Commit: 06094b0
Verdict: open question

One change doc covers both issues: `sdd/changes/2026-12/wrap-remaining-constructs.md`. It stays `Draft`, because two output questions are open: question 1 (a `for` header with an empty part) and question 2 (a method chain around a long line), both under #2229. This file replaces `02-spec-author.md` and `04-spec-author.md` and lists every requirement the branch changes compared with `main`.

The answers of batch 3 and batch 4 are written into the specs, the examples, the change doc's items and Decisions, the CLI README, and `sdd/formatter-architecture.md`. The two open shapes are the only ones the changed requirements still name as unspecified: in FMT-BREAK-099 (*A part without code*) and FMT-BREAK-077 (*A construct the author broke in part*, its last sentence). No test may assert an output of them yet.

My task named no intended fix. The code in the questions is a method's body, shown without its 8 columns of indentation; line lengths count them.

## thoenissen/Reihitsu#2229

### Changed requirements

- FMT-BREAK-089 — An operator chain breaks in front of every operator — added
- FMT-BREAK-090 — A comparison with a literal is not broken because of its length — added
- FMT-BREAK-091 — A conditional expression that is too long breaks in front of `?` and `:` — added
- FMT-BREAK-092 — A pattern chain breaks in front of every combinator — added
- FMT-BREAK-098 — The pattern of a `case` label breaks before its `when` guard — added
- FMT-BREAK-099 — The header of a `for` statement is on one line or one part per line — added; rewritten now for batch 4
- FMT-INDENT-042 — The parts of a `for` header align under its first token — added now
- FMT-BREAK-086 — retired (both issues)
- FMT-BREAK-077 — changed (both issues): the new break points, the `for` header among them; a construct breaks fully as soon as any of its lines is too long, a line between braces included (answers 1 B and 8 B)
- FMT-BREAK-079 — changed (both issues): what contains what, a `for` header and its parts included
- FMT-BREAK-080, FMT-BREAK-081 — changed (both issues)
- FMT-BREAK-017, FMT-BREAK-018 — changed: the exception for a line that is too long
- FMT-BREAK-041 — changed: the gap behind a `;` of a `for` header is joined unless FMT-BREAK-099 breaks it
- FMT-BREAK-063, FMT-PIPE-024 — changed (both issues): the joins in a `for` header and a tuple; the fact of FMT-PIPE-024 is now called *Joined construct*
- FMT-PIPE-027, FMT-PIPE-042 — changed now: like the line breaks of an `orderby` clause, those the wrap writes in a `for` header are kept in the run and joined by the line-break phase run alone
- FMT-BLANK-019, FMT-BREAK-051, FMT-BREAK-056, FMT-BREAK-059, FMT-INDENT-034 — changed (both issues): each said that a line break in a header or a tuple stays, or that no requirement removes it

### Examples for the tests

FMT-BREAK-077 (the last two examples), FMT-BREAK-089 to FMT-BREAK-092, FMT-BREAK-098, FMT-BREAK-099, FMT-INDENT-042; change doc items 1 to 5, 15 to 23.

### Examples checked

See *Whole run*.

### Output questions

**1 · Formatter · a `for` header with an empty part that does not fit on one line**

The rule gives each of the three parts a line. A part can be empty. A header with an empty part that fits stays on one line, such as `for (; module.IsActive;)`.

Input, at 80 characters per line (105, 100, 98, 94, and 95 characters):
```csharp
for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
for (var line = access.Find(module.DisplayName, module.Id);; line = access.GetNext(line, 1))
for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id);;)
```

Before (`main`):
```csharp
for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
for (var line = access.Find(module.DisplayName,
                            module.Id);; line = access.GetNext(line,
                                                               1))
for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
for (var line = access.Find(module.DisplayName,
                            module.Owner.DisplayName,
                            module.Id);;)
```

After, A (recommended): every part with code behind a `;` starts its own line; an empty part gets none, and its `;` or the `)` stays behind the `;` in front of it.
```csharp
for (;
     position < module.EndPosition
     && access.Permits(module.DisplayName, position);
     position++)
for (var line = access.Find(module.DisplayName, module.Id);;
     line = access.GetNext(line, 1))
for (var index = text.Start;
     index < module.EndPosition && access.Permits(module, index);)
for (;
     position < module.EndPosition
     && access.Permits(module.DisplayName, position);)
for (var line = access.Find(module.DisplayName,
                            module.Owner.DisplayName,
                            module.Id);;)
```

After, B: the header breaks only between two parts with code, so the first part with code stays behind `for (`.
```csharp
for (; position < module.EndPosition
       && access.Permits(module.DisplayName, position);
     position++)
for (var line = access.Find(module.DisplayName, module.Id);;
     line = access.GetNext(line, 1))
for (var index = text.Start;
     index < module.EndPosition && access.Permits(module, index);)
for (; position < module.EndPosition
       && access.Permits(module.DisplayName, position);)
for (var line = access.Find(module.DisplayName,
                            module.Owner.DisplayName,
                            module.Id);;)
```

After, C: every part gets its own line, an empty one too.
```csharp
for (;
     position < module.EndPosition
     && access.Permits(module.DisplayName, position);
     position++)
for (var line = access.Find(module.DisplayName, module.Id);
     ;
     line = access.GetNext(line, 1))
for (var index = text.Start;
     index < module.EndPosition && access.Permits(module, index);
     )
for (;
     position < module.EndPosition
     && access.Permits(module.DisplayName, position);
     )
for (var line = access.Find(module.DisplayName,
                            module.Owner.DisplayName,
                            module.Id);
     ;
     )
```

The same choice holds when a part has to span several lines, such as one with a lambda's block. The list of shapes is complete.

Why A: every part with code starts at the same column, as you decided for a full header, and no line holds only a `;` or a `)`. No header in this repository's `src/` and `tests/` has this shape on a line over 150 characters; I did not search Scruffy.

Requirement IDs: FMT-BREAK-099, FMT-INDENT-042.

**2 · Formatter · a method chain with a line that is too long inside one of its calls**

You decided that a line that is too long counts for the operator chain, the array, or the base list around it. A method chain has the same shape, and I had not shown it: the calls behind a lambda with a block, or behind arguments on several lines, may stay on the last line.

Input, at 80 characters per line (the `return` line of `sizes` and the first line of `texts` have 90 characters each; every line of `known` fits):
```csharp
var sizes = names.Where(name =>
                        {
                            return access.GetSizeOf(name, module, module.Name, 1);
                        }).Select(name => name + 1).ToList();
var texts = access.Load("the name of the configuration that is read at the start",
                        module.Name).Trim().ToUpper();
var known = names.Where(name =>
                        {
                            return name > 1;
                        }).Select(name => name + 1).ToList();
```

Before (`main`):
```csharp
var sizes = names.Where(name =>
                        {
                            return access.GetSizeOf(name,
                                                    module,
                                                    module.Name,
                                                    1);
                        }).Select(name => name + 1).ToList();
var texts = access.Load("the name of the configuration that is read at the start",
                        module.Name).Trim().ToUpper();
var known = names.Where(name =>
                        {
                            return name > 1;
                        }).Select(name => name + 1).ToList();
```

After, A (recommended): the chain around the long line is stacked too, also when that shortens nothing.
```csharp
var sizes = names.Where(name =>
                        {
                            return access.GetSizeOf(name,
                                                    module,
                                                    module.Name,
                                                    1);
                        })
                 .Select(name => name + 1)
                 .ToList();
var texts = access.Load("the name of the configuration that is read at the start",
                        module.Name)
                  .Trim()
                  .ToUpper();
var known = names.Where(name =>
                        {
                            return name > 1;
                        }).Select(name => name + 1).ToList();
```

After, B: unchanged from *Before*; only what stands on the long line breaks.

Under both, `known` stays as it is, and a chain whose long line holds a `.` it can break at is stacked, as today.

Why A: it is your rule "one line or stacked, never a mix", and a sum around the same lambda is stacked already. The options differ in 9 of the 2,408 files in `src/` and `tests/` at 150 characters, each a `.ConfigureAwait(false)` behind arguments on several lines, as in `texts`; no file has the shape of `sizes`.

Requirement IDs: FMT-BREAK-077, FMT-BREAK-082. Answers 1 B and 8 B point to A, but the list shown to the maintainer named the operator chain, the array, and the base list, and the earlier draft and `03-skeptic.md` called that list complete. It is not: a member-access chain can be broken in part as well.

### Internal choices

- **An authored wrap inside a part of a header that is too long as a whole** is joined where the part fits on its line. Batch 4 decides it: "Only when the line of a part is still too long, what stands inside that part wraps".
- **Several initializers or incrementors** are one part, and the gaps behind their commas are never broken because of the length. Batch 4 names three parts, and elsewhere no comma between declarators or statement expressions is a break point. A part with two long initializers therefore breaks only inside them.
- **A comment behind the `(` or in front of the `)`** that keeps its line break also gives every part its own line: the header cannot stand on one line. The first part or the `)` then keeps the column FMT-INDENT-034 gives it today. The same reading holds for a tuple.
- **A code fix joins a header** that formatting broke because of its length. SHARED-FIX-014 demands it, and the maintainer decided the same for `orderby` clauses (`wrap-by-width.md`, question 12, answer A).
- The sign in front of a number (`>= -1`) is a case that follows the answer (decision 3).
- "Header" is from the `for` keyword through the closing parenthesis, as RH5039 has it.
- FMT-UNSUP-017 still refuses a comment behind a `;` of a header, and its text is unchanged.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

- FMT-BREAK-093 — A collection expression and a delimited pattern break into one element per line — added
- FMT-BREAK-094 — A construct with a single element is not broken because of its length — added
- FMT-BREAK-095 — An array initializer that is too long gets one element per line — added
- FMT-BREAK-096 — A base list breaks between its base types — added
- FMT-BREAK-097 — A tuple type is not broken because of its length — added
- FMT-BREAK-100 — A tuple is on one line or one element per line — added; extended now for answers 5 A, 6 C, and 7
- FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-046, FMT-BREAK-087, FMT-PIPE-014 — changed: the exception for a line that is too long
- `formatter/line-breaks-lists-expressions.md`, the non-goal that a tuple keeps the author's line breaks — removed
- the requirements marked *both issues* above

### Examples for the tests

FMT-BREAK-059 (the example with a parenthesized expression), FMT-BREAK-093 to FMT-BREAK-097, FMT-BREAK-100; change doc items 6 to 14, 18, 19, and 23.

### Examples checked

See *Whole run*.

### Output questions

_None._

### Internal choices

- A list pattern, a positional pattern, and a `{ value }` element with one element follow answer 4 A of the first batch (decision 2).
- FMT-BREAK-100 names the parenthesized names behind a `var` by their cause, in a deconstruction, a `foreach`, or a pattern (decision 4). When a comment keeps a line break between them, each name gets a line, in the column FMT-INDENT-034 gives it today.
- A construct around a wrapped tuple follows FMT-BREAK-063: a call, an array, and a `? :` count the tuple as the one line it becomes, and a collection expression still gets one element per line, as on `main`.
- Both dropped goals (object initializers, one tuple element per line) are in the change doc's Decisions (decisions 6 and 7).

### Follow-up candidates

_None._

## Whole run

### How the examples were checked

The behavior does not exist yet. I ran the examples in a throwaway clone outside the repository whose wrap and layouts follow the requirements. It is a measuring tool, not a proposal, and nothing of it is in the branch.

- 81 of 82 example pairs were formatted at 80 characters, twice: those of the changed requirements in the three formatter specs, and the change doc's items 1 to 22. The second run changes nothing. 76 outputs are the ones shown. The others:
  - FMT-BREAK-098 and item 20: the clone does not build the rule that a `case` pattern breaks before its guard. These outputs were checked by the earlier spec author only, whose text I did not change.
  - FMT-BREAK-100's second example and item 13: the clone puts the collection expression around a wrapped tuple on one line. FMT-BREAK-063 demands one element per line, which `main` writes, so the documents show that.
  - FMT-BREAK-041's first example: the method's signature is longer than 80; the example has no limit, and its `for` header is as shown.
  - The 82nd pair is no pair: a code block of FMT-BREAK-059 followed by "is left unchanged", which my script read wrongly.
- Every *Before* of items 1 to 22 is the output of `main`'s formatter.
- Item 23: the second example's *Before* and *After* are from `scripts/apply-fix.sh RH3202` on `main` and on the clone. The first example's *After* is derived from SHARED-FIX-007 and FMT-PIPE-024 and was not run.
- `scripts/compile-fixture.sh` on these inputs and outputs: everything compiles except two examples of FMT-BREAK-041, which this run does not change.
- RH3005, RH5102, RH5108, RH5111, RH5112, RH5201 to RH5205, RH5302, RH5303, RH5305, RH5306, and RH5308 report nothing on the outputs of items 10, 11, 15 to 17, and 19 and of the two questions (option A). For item 11, that was an earlier version with the same statements.
- `scripts/test.sh --project architecture`: 329 passed, 2 failed. Both wait for the tests: FMT-BREAK-089 to FMT-BREAK-100 and FMT-INDENT-042 have no covering test, and 10 tags name the retired FMT-BREAK-086.

### For the test implementer and the implementer

- The layouts of a header that fits or cannot stand on one line, and those of a tuple, hold at every maximum line length, so they also hold for the code fixes.
- The phases must keep the wrap's line breaks inside a part also when the header itself has none to break (`for (…;;)`); my clone first joined them again and never ended. `WrappedOrderByClauses` does the same job for `orderby` clauses.
- A long line between braces makes the outer operator chain break first, and the code between the braces is then measured again, because it moves.
- Existing tests whose input has a wrapped `for` header or tuple need new expectations. The earlier clone, which kept headers on one line, named these; I did not run the formatter tests again: `TupleLeadingCommaStaysAligned`, `TupleLeadingCommaAtBlockColumnIsAlignedWithTheElements`, `TupleArgumentElementsAlignVertically`, `RequirementExampleTupleExpressionKeepsItsClosingParenthesisOnItsLine`, `WrappedParenthesizedVariableDesignationIsNotLaidOutAsAPositionalPattern`, `KeepsBlankLineBeforeClosingParenthesisOfParenthesizedVariableDesignation`, `SemicolonOfAForHeaderIsNotAStatementsSemicolon`, `LaterDeclaratorsOfAnEventFieldAForInitializerAndAUsingStatementKeepTheirLines`, `ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndTheirElementListsKeepTheirLayout`, `FirstCommentBehindOtherOpeningTokensGetsNoBlankLine`. `MethodChainInForeachDeclarationRemainsUnchanged` holds lines over 150 characters.
- 10 `[Requirement("FMT-BREAK-086")]` tags name the retired requirement: `WrapByWidthHeldBackTests` (8) and `PrimaryConstructorBaseListTests` (2). The code comments in `WidthConstruct` and `OverlongLine` name it too.

### Facts about the corpus

- With this amendment, 876 of the 2,408 files in `src/` and `tests/` change at 150 characters, and a second run changes none. This is the clone's count with option A of both questions.
- Measured before the last two amendments, so to be repeated: the rewritten repository compiles, and no layout rule reports anything in it. 9 methods go over the limit of RH2008 and 6 types over that of RH2111:
  - RH2008: `CasingCodeFixProviderBase{T}.cs(406)`, `RH3004UseLambdaSyntaxCodeFixProvider.cs(218)`, `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs(87)`, `ArgumentAlignmentContributor.cs(134)`, `KeptPartLayout.cs(108)`, `PrecheckPhase.cs(379)` and `(808)`, `UsingDirectiveOrderingRewriter.cs(62)`, `ReihitsuFormatter.SplitField.cs(153)`.
  - RH2111: `CasingCodeFixProviderBase{T}`, `CasingRenameSafetyUtilities`, `ConfigurationManager`, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`, `FormatCommandHandler`, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests`.

### Texts that depend on work of later roles

- `AGENTS.md`, `CONTRIBUTING.md`, and `scripts/README.md` no longer pass a line length for this repository's files. That is true once the files are rewritten. The formatter stability rows of `Reihitsu.SelfHosting.Test` still format without a limit, while `scripts/README.md` says every row uses the default.
- No rule page changes, since no rule reports a long line, a wrapped header, or a wrapped tuple.

### When the questions are answered

- Question 1: replace the last sentence of *A part without code* in FMT-BREAK-099 with the answer, and add an example and a change doc item. Option C also puts a `;` or a `)` under the first token, which FMT-INDENT-042 then has to state.
- Question 2: replace the last sentence of *A construct the author broke in part* in FMT-BREAK-077, and add an example and a change doc item. With option B, FMT-BREAK-077's normative sentence needs an exception for chains.
- Record both in the change doc's Decisions and set it to `Accepted`.

### Not done

The trivia-free measurement of both issues' "Done when" was not run.
