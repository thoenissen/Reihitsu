Role: spec author
Commit: 689a711
Verdict: open question

One change doc covers both issues: `sdd/changes/2026-12/wrap-remaining-constructs.md`. It stays `Draft`, because four output questions are open (1 to 3 below under #2230, 4 under #2229). This file replaces `02-spec-author.md`: it lists every requirement the branch changes compared with `main`.

What waits for the answers is small: every requirement and example is written, and the open shapes are named as unspecified in FMT-BREAK-077, FMT-BREAK-099, and FMT-BREAK-100. No test may assert an output of them yet. The code in the questions is a method's body, shown without its 8 columns of indentation; line lengths count them.

My task named no intended fix. It asked me to leave undecided outputs open, which I did.

## thoenissen/Reihitsu#2229

### Changed requirements

- FMT-BREAK-089 — An operator chain breaks in front of every operator — added
- FMT-BREAK-090 — A comparison with a literal is not broken because of its length — added
- FMT-BREAK-091 — A conditional expression that is too long breaks in front of `?` and `:` — added
- FMT-BREAK-092 — A pattern chain breaks in front of every combinator — added
- FMT-BREAK-098 — The pattern of a `case` label breaks before its `when` guard — added (answer 3 B)
- FMT-BREAK-099 — The header of a `for` statement is on one line — added (answers 2.1 A, 2.2 B)
- FMT-BREAK-086 — retired (both issues)
- FMT-BREAK-077 — changed (both issues): the new break points, and a construct breaks fully as soon as any of its lines is too long (answer 1 B)
- FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081 — changed (both issues)
- FMT-BREAK-017, FMT-BREAK-018 — changed: the exception for a line that is too long
- FMT-BREAK-063, FMT-PIPE-024 — changed (both issues): the joins of a `for` header and a tuple
- FMT-BLANK-019, FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-056, FMT-BREAK-059, FMT-INDENT-034 — changed (both issues): each said that a line break in a header or a tuple stays, or that no requirement removes it

### Examples for the tests

FMT-BREAK-077 (the new second example), FMT-BREAK-089 to FMT-BREAK-092, FMT-BREAK-098, FMT-BREAK-099; change doc items 1 to 5 and 13 to 18.

### Examples checked

See *Whole run*.

### Output questions

**4 · Formatter · a long line inside a block or an initializer that stands in an operator chain or an array**

Input, at 80 characters per line (the line in the block has 92, the line in the initializer 95, and the last one 82):
```csharp
var total = width + margin + names.Sum(name =>
                                       {
                                           return access.GetSizeOf(name, module, 1);
                                       });
Section[] sections = { access.First, access.Second, new Section
                                                    {
                                                        Name = access.Find(module, 100)
                                                    } };
var text = "the name " + module.Name + access.GetNameOf(module.Name,
                                                        "a long literal");
```

Before (`main`):
```csharp
var total = width + margin + names.Sum(name =>
                                       {
                                           return access.GetSizeOf(name,
                                                                   module,
                                                                   1);
                                       });
Section[] sections = {
                         access.First, access.Second, new Section
                                                      {
                                                          Name = access.Find(module,
                                                                             100)
                                                      }
                     };
var text = "the name " + module.Name + access.GetNameOf(module.Name,
                                                        "a long literal");
```

After, A (recommended): only the code inside the braces breaks. The sum and the array around it keep their layout. `text` breaks at every `+` under both options, because its long line is not inside such braces.
```csharp
var total = width + margin + names.Sum(name =>
                                       {
                                           return access.GetSizeOf(name,
                                                                   module,
                                                                   1);
                                       });
Section[] sections = {
                         access.First, access.Second, new Section
                                                      {
                                                          Name = access.Find(module,
                                                                             100)
                                                      }
                     };
var text = "the name "
           + module.Name
           + access.GetNameOf(module.Name,
                              "a long literal");
```

After, B: the long line counts for the sum and the array as well, so they are stacked, although their own lines fit.
```csharp
var total = width
            + margin
            + names.Sum(name =>
                        {
                            return access.GetSizeOf(name, module, 1);
                        });
Section[] sections = {
                         access.First,
                         access.Second,
                         new Section
                         {
                             Name = access.Find(module, 100)
                         }
                     };
var text = "the name "
           + module.Name
           + access.GetNameOf(module.Name,
                              "a long literal");
```

Why A: the code inside a block or an object initializer is laid out on its own, and its length says nothing about the sum around it. In the corpus (3,357 files, 150 characters) the options differ in no file.

Requirement IDs: FMT-BREAK-077, FMT-BREAK-089, FMT-BREAK-095, FMT-BREAK-096.

### Internal choices

- The sign in front of a number (`>= -1`) is a case that follows the answer (decision 3).
- In a `for` header, the block of a lambda, an object initializer, the arms of a switch expression, and a nested conditional keep the line breaks their unchanged requirements give them, and so does the gap of a comment (FMT-BREAK-001). All other line breaks around them are joined. This follows from "nothing in a `for` header is ever wrapped" and "always joined", so I did not ask it. An argument list with a comment between two arguments then gets one argument per line (FMT-BREAK-012).
- "Header" is from the `for` keyword through the closing parenthesis, as RH5039 has it.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

- FMT-BREAK-093 — A collection expression and a delimited pattern break into one element per line — added
- FMT-BREAK-094 — A construct with a single element is not broken because of its length — added
- FMT-BREAK-095 — An array initializer that is too long gets one element per line — added
- FMT-BREAK-096 — A base list breaks between its base types — added
- FMT-BREAK-097 — A tuple type is not broken because of its length — added
- FMT-BREAK-100 — A tuple is on one line — added (answers 4.1 to 4.4)
- FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-046, FMT-BREAK-087, FMT-PIPE-014 — changed: the exception for a line that is too long
- `formatter/line-breaks-lists-expressions.md`, the non-goal that a tuple keeps the author's line breaks — removed

### Examples for the tests

FMT-BREAK-059 (its second example is new), FMT-BREAK-093 to FMT-BREAK-097, FMT-BREAK-100; change doc items 6 to 12, 15, and 19.

### Examples checked

See *Whole run*.

### Output questions

**1 · Formatter · the right side of a deconstruction that is not a tuple**

Your input for 4.1 had a call with one argument on the right, which has no place to break. This is a call with several arguments, and a `? :`.

Input, at 80 characters per line:
```csharp
(name, owner) = access.Find(module.Name.Trim(), module.Owner.Trim(), module.Number);
(name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
(name, owner) = access.Find(module.Name,
                            module.Owner,
                            1);

var (first, second) = access.Find(module.Name.Trim(), module.Owner, module.Number);
```

Before (`main`):
```csharp
(name, owner) = access.Find(module.Name.Trim(),
                            module.Owner.Trim(),
                            module.Number);
(name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
(name, owner) = access.Find(module.Name,
                            module.Owner,
                            1);

var (first, second) = access.Find(module.Name.Trim(),
                                  module.Owner,
                                  module.Number);
```

After, A (recommended): the left side stays on one line, and the right side is laid out like the right side of any other assignment.
```csharp
(name, owner) = access.Find(module.Name.Trim(),
                            module.Owner.Trim(),
                            module.Number);
(name, owner) = isParent
                    ? (parent.Name, parent.Owner)
                    : (module.Name, module.Owner);
(name, owner) = access.Find(module.Name,
                            module.Owner,
                            1);

var (first, second) = access.Find(module.Name.Trim(),
                                  module.Owner,
                                  module.Number);
```

After, B: the whole statement stands on one line, and a wrapped right side is joined.
```csharp
(name, owner) = access.Find(module.Name.Trim(), module.Owner.Trim(), module.Number);
(name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
(name, owner) = access.Find(module.Name, module.Owner, 1);

var (first, second) = access.Find(module.Name.Trim(), module.Owner, module.Number);
```

Under both, the call in `foreach (var (key, value) in access.FindAll(module.Name, module.Owner, module.Number))` is still wrapped, and the three inputs of 4.1 do not change.

Why A: a call there is wrapped today already, and `var pair = access.Find(…)` is wrapped as well. The options differ in 28 files of the corpus (3,357 files, 150 characters).

Requirement IDs: FMT-BREAK-077, FMT-BREAK-083, FMT-BREAK-100. `00-lead.md` records "the right side does not break either"; the answer behind it only covers right sides without a break point or with a tuple.

**2 · Formatter · a tuple that cannot stand on one line**

An element with an object initializer, a lambda with a block, a nested `? :`, a string over several lines, or a comment behind an element keeps the tuple on several lines whatever the formatter does.

Input:
```csharp
var entry = (new Section { Name = "configuration" },
             width,
             height);
var title = ("""
             The title
             """,
             width);
var size = (width, // without the border
            height,
            1);
```

```csharp
var call = (width, Math.Max(width,
                            height));
var other = (new Section { Name = "configuration" }, width, height);
```

Before (`main`):
```csharp
var entry = (new Section
             {
                 Name = "configuration"
             },
             width,
             height);
var title = ("""
             The title
             """,
             width);
var size = (width, // without the border
            height,
            1);
```

```csharp
var call = (width, Math.Max(width,
                            height));
var other = (new Section
             {
                 Name = "configuration"
             }, width, height);
```

After, A: every line break that can go is joined.
```csharp
var entry = (new Section
             {
                 Name = "configuration"
             }, width, height);
var title = ("""
             The title
             """, width);
var size = (width, // without the border
            height, 1);
```

```csharp
var call = (width, Math.Max(width, height));
var other = (new Section
             {
                 Name = "configuration"
             }, width, height);
```

After, B: such a tuple stays as the author wrote it, so all of it is as under *Before*, except `call`, which becomes one line.

After, C (recommended): such a tuple gets one element per line, like the arguments of a call. This also changes `other`, which was written on one line.
```csharp
var entry = (new Section
             {
                 Name = "configuration"
             },
             width,
             height);
var title = ("""
             The title
             """,
             width);
var size = (width, // without the border
            height,
            1);
```

```csharp
var call = (width, Math.Max(width, height));
var other = (new Section
             {
                 Name = "configuration"
             },
             width,
             height);
```

Why C: it is your rule "one line or stacked, never a mix", and calls are laid out like this already. The options differ in one file of the corpus.

Requirement IDs: FMT-BREAK-001, FMT-BREAK-013, FMT-BREAK-021, FMT-BREAK-100.

**3 · Formatter · code inside a block or an object initializer that stands in a tuple or a `for` header**

Input, at 80 characters per line:
```csharp
var entry = (new Section
             {
                 Name = access.GetNameOf(module.Name, module.Owner, module.Id),
                 Title = access.GetTitleOf(module.Name,
                                           module.Owner)
             }, width);

for (var section = create(() =>
                          {
                              return access.Find(module.Name, module.Owner, width);
                          }); section.IsActive; section = section.Next)
{
}
```

Before (`main`):
```csharp
var entry = (new Section
             {
                 Name = access.GetNameOf(module.Name,
                                         module.Owner,
                                         module.Id),
                 Title = access.GetTitleOf(module.Name,
                                           module.Owner)
             }, width);

for (var section = create(() =>
                          {
                              return access.Find(module.Name,
                                                 module.Owner,
                                                 width);
                          }); section.IsActive; section = section.Next)
{
}
```

After, A (recommended): unchanged from *Before*; code between such braces is laid out as anywhere else.

After, B: nothing in it is wrapped, and a wrap the author wrote there is joined.
```csharp
var entry = (new Section
             {
                 Name = access.GetNameOf(module.Name, module.Owner, module.Id),
                 Title = access.GetTitleOf(module.Name, module.Owner)
             }, width);

for (var section = create(() =>
                          {
                              return access.Find(module.Name, module.Owner, width);
                          }); section.IsActive; section = section.Next)
{
}
```

Why A: the statements of a block and the members of an initializer have lines of their own, so a wrap there does not split the header or the tuple. The options differ in no file of the corpus.

Requirement IDs: FMT-BREAK-077, FMT-BREAK-099, FMT-BREAK-100 (both issues).

### Internal choices

- A list pattern, a positional pattern, and a `{ value }` element with one element follow answer 4 A of the first batch (decision 2).
- FMT-BREAK-100 names the parenthesized names behind a `var` by their cause, in a deconstruction, a `foreach`, or a pattern (decision 4); all of them are joined.
- A construct around a wrapped tuple follows FMT-BREAK-063, which is unchanged in this: a call, an array, and a `? :` count the tuple as the one line it becomes, and a collection expression still gets one element per line, as on `main`.
- Both issue goals that are dropped (object initializers, one tuple element per line) are in the change doc's Decisions (decisions 6 and 7).

### Follow-up candidates

_None._

## Whole run

### How the examples were checked

The behavior does not exist yet. I ran the examples in a throwaway clone outside the repository whose wrap follows the requirements. It is a measuring tool, not a proposal, and nothing of it is in the branch.

- All examples of FMT-BREAK-077 to FMT-BREAK-100 and FMT-BREAK-059, and the change doc's formatter items (58 files), formatted at 80, twice: the output is the one shown, and the second run changes nothing. One exception: in FMT-BREAK-100's second example and item 11, the clone puts the collection expression around a wrapped tuple on one line. FMT-BREAK-063 demands one element per line, which `main` writes, so the documents show that; the clone's output is wrong there.
- Every *Before* of a formatter item, and every "unchanged before", is the output of `main`'s formatter.
- `scripts/compile-fixture.sh` on the 58 inputs and the 58 outputs: 58 compiled and 0 with errors, twice. The fixtures of the four questions compile too.
- RH3005, RH5101, RH5102, RH5106 to RH5109, RH5111, RH5112, RH5201 to RH5206, and RH5301 to RH5308 report nothing on the 58 outputs (`scripts/apply-fix.sh --diagnostics-only`).
- All C# blocks in the specs and rule pages at the default length, `main` against the clone: outside the new requirements, only one example of FMT-BREAK-059 changed. I replaced it.
- Item 19 (code fixes): the *Before* results are from `scripts/apply-fix.sh`. The *After* is **derived** from SHARED-FIX-007 and FMT-PIPE-024 and not run; the clone does not join for a code fix.
- `scripts/test.sh --project architecture`: 329 passed, 2 failed. Both wait for the tests: FMT-BREAK-089 to FMT-BREAK-100 have no covering test, and 10 tags name the retired FMT-BREAK-086 (next section).

### For the test implementer and the implementer

- The two joins hold at every maximum line length, also without a limit, so they also hold for the code fixes.
- Existing tests whose input has a wrapped `for` header or tuple need new expectations. In the clone, these failed for that reason or need a look: `TupleLeadingCommaStaysAligned`, `TupleLeadingCommaAtBlockColumnIsAlignedWithTheElements`, `TupleArgumentElementsAlignVertically`, `RequirementExampleTupleExpressionKeepsItsClosingParenthesisOnItsLine`, `WrappedParenthesizedVariableDesignationIsNotLaidOutAsAPositionalPattern`, `KeepsBlankLineBeforeClosingParenthesisOfParenthesizedVariableDesignation`, `SemicolonOfAForHeaderIsNotAStatementsSemicolon`, `LaterDeclaratorsOfAnEventFieldAForInitializerAndAUsingStatementKeepTheirLines`. Two wait for question 2: `ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndTheirElementListsKeepTheirLayout` and `FirstCommentBehindOtherOpeningTokensGetsNoBlankLine`. `MethodChainInForeachDeclarationRemainsUnchanged` holds lines over 150 characters. The remaining failures are the tests of FMT-BREAK-086 and of the constructs that were not wrapped before.
- 10 `[Requirement("FMT-BREAK-086")]` tags name the retired requirement: `WrapByWidthHeldBackTests` (8) and `PrimaryConstructorBaseListTests` (2). The code comments in `WidthConstruct` and `OverlongLine` name it too.

### Facts about the corpus

- Measured before this amendment, `src/` and `tests/` (2,408 files): 875 files change at 150 characters, 1,988 at 80. With the amendment, 1,026 of 3,357 files (Scruffy included) change at 150; I did not measure the two directories alone again.
- Measured before this amendment, so to be repeated: the rewritten repository compiles, and no layout rule reports anything in it. 9 methods go over the limit of RH2008 and 6 types over that of RH2111:
  - RH2008: `CasingCodeFixProviderBase{T}.cs(406)`, `RH3004UseLambdaSyntaxCodeFixProvider.cs(218)`, `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs(87)`, `ArgumentAlignmentContributor.cs(134)`, `KeptPartLayout.cs(108)`, `PrecheckPhase.cs(379)` and `(808)`, `UsingDirectiveOrderingRewriter.cs(62)`, `ReihitsuFormatter.SplitField.cs(153)`.
  - RH2111: `CasingCodeFixProviderBase{T}`, `CasingRenameSafetyUtilities`, `ConfigurationManager`, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`, `FormatCommandHandler`, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests`.

### Texts that depend on work of later roles

- `AGENTS.md`, `CONTRIBUTING.md`, and `scripts/README.md` no longer pass a line length for this repository's files. That is true once the files are rewritten. The formatter stability rows of `Reihitsu.SelfHosting.Test` still format without a limit, while `scripts/README.md` says every row uses the default.
- `src/Reihitsu.Cli/README.MD` and `sdd/formatter-architecture.md` state the answers. No rule page changes, since no rule reports a long line, a wrapped header, or a wrapped tuple.

### When the questions are answered

Remove or fill the sentences that leave a shape unspecified: FMT-BREAK-077 (questions 1 and 4), FMT-BREAK-099 (question 3), FMT-BREAK-100 (question 2; for question 3 as well when B is chosen). FMT-PIPE-024's row *One-line construct* follows questions 2 and 3. Record the answers in the change doc and set it to `Accepted`.

### Not done

The trivia-free measurement of both issues' "Done when" was not run.
