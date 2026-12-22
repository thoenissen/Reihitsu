Role: spec author
Commit: 7dd59fd
Verdict: change doc written

One change doc covers both issues: `sdd/changes/2026-12/wrap-remaining-constructs.md` (Draft). One output question is open; it blocks one example only.

## thoenissen/Reihitsu#2229

### Changed requirements

- FMT-BREAK-089 — An operator chain breaks in front of every operator — added
- FMT-BREAK-090 — A comparison with a literal is not broken because of its length — added
- FMT-BREAK-091 — A conditional expression that is too long breaks in front of `?` and `:` — added
- FMT-BREAK-092 — A pattern chain breaks in front of every combinator — added
- FMT-BREAK-086 — retired (both issues): no construct is left that holds a break point back
- FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081 — changed (both issues): the new break points, and no reference to FMT-BREAK-086
- FMT-BREAK-017, FMT-BREAK-018 — changed: an expression or a pattern on one line stays there unless its line is too long

### Examples for the tests

FMT-BREAK-089 (two examples), FMT-BREAK-090, FMT-BREAK-091, FMT-BREAK-092; change doc items 12 and 13 for `for` headers, `when` clauses, comments, and interpolated strings (item 12 depends on the question below).

### Examples checked

See *Whole run*.

### Output questions

**1 · Formatter · a comparison in a `for` header**

The draft is written on A, which the rules give without an exception. It is raised because the result looks odd: the operator stands alone under a short name, far to the right. A `for` header with `&&` is not in question.

Input (maximum line length 80, the line has 91 characters):
```csharp
for (var line = text.GetLine(position); line < text.GetLine(module.End, 1); line++)
{
    module.Add(line);
}
```

Before (`main`): unchanged.

After, A: the comparison breaks like any other; the line behind it is still too long here, so the argument list breaks too.
```csharp
for (var line = text.GetLine(position); line
                                        < text.GetLine(module.End,
                                                       1); line++)
{
    module.Add(line);
}
```

After, B (recommended): a comparison that is the whole condition of a `for` header is no break point; what stands inside it breaks, and a line without such a place stays long.
```csharp
for (var line = text.GetLine(position); line < text.GetLine(module.End,
                                                            1); line++)
{
    module.Add(line);
}
```

Under both, `line < module.End && line < module.Last` breaks in front of the `&&`.

Why B: the break in front of the operator shortens the line only by the short name on its left (here 5 characters), as `== null` alone on a line would. The case is rare: in this repository, `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` holds one.

Requirement IDs: FMT-BREAK-079, FMT-BREAK-089. Answer B adds a sentence and an example to FMT-BREAK-089 and changes item 12 of the change doc.

### Internal choices

- "A number" of answer 1B is a numeric literal with or without a sign (`> -1`); a named constant, a string, and an operand in parentheses are no such right side.
- The operator of a comparison with a literal is no part of a chain of `==` and `!=`, since a break in front of it would be the one the answer rules out.
- `&`, `|`, `^`, `&&`, `||`, and `??` are a rank each, as the question's list says.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

- FMT-BREAK-093 — A collection expression and a delimited pattern break into one element per line — added
- FMT-BREAK-094 — A construct with a single element is not broken because of its length — added
- FMT-BREAK-095 — An array initializer that is too long gets one element per line — added
- FMT-BREAK-096 — A tuple expression and a base list break between their elements — added
- FMT-BREAK-097 — A tuple type and a deconstruction's names are not broken because of their length — added
- FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-046, FMT-BREAK-087, FMT-PIPE-014 — changed: the exception for a line that is too long

### Examples for the tests

FMT-BREAK-093 to FMT-BREAK-097, every example.

### Examples checked

See *Whole run*.

### Output questions

_None._

### Internal choices

- Answer 4A names a collection, an array, and a property pattern. A list pattern, a positional pattern, and a `{ value }` element with one element follow it, because its reason (a single element is no reason to break) gives one output for them. The change doc's `Decisions` record this.
- The names of `var (first, second)` stay on their line, as the text of question 6 said under both options.

### Follow-up candidates

_None._

## Whole run

### How the examples were checked

The behavior does not exist yet. To run the examples, I changed `WidthConstruct` in a throwaway clone outside the repository so that it follows the requirements above, and ran the repository's scripts there. The clone is a measuring tool and not a proposal for the implementation. Nothing of it is in the branch.

- All 11 examples of FMT-BREAK-089 to FMT-BREAK-097 and all 13 formatter examples of the change doc: formatted at 80, the output is the one shown, and a second run changes nothing. All 13 inputs and outputs compile (`scripts/compile-fixture.sh`: 13 compiled, 0 with errors). Every *Before* is the output of this branch's own formatter.
- The examples of FMT-BREAK-077 to FMT-BREAK-085 and FMT-BREAK-088 still give the output they show, and so do those of FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-021, FMT-BREAK-022, and FMT-BREAK-046 at the default length.
- A script listed the length of every line in the examples; the counts in the text are from it.
- No formatter spec holds an example line over 150 characters, so no other example changes at the default length.
- Code fixes: RH5412, RH3202, and RH5302 were run with `scripts/apply-fix.sh` on constructs already broken like this; each kept their line breaks.
- `scripts/test.sh --project architecture`: 329 passed, 2 failed. Both failures wait for the tests: FMT-BREAK-089 to FMT-BREAK-097 have no covering test, and 10 `[Requirement("FMT-BREAK-086")]` tags in `WrapByWidthHeldBackTests` (8) and `PrimaryConstructorBaseListTests` (2) name the retired requirement.

### Facts about the corpus, measured in the clone

- `src/` and `tests/` (2,408 files) at 150: 875 files change, and a second run changes none. At 80: 1,988 files change, and a second run changes none.
- The rewritten repository compiles, and no layout rule reports anything in it. The rewrite pushes 9 methods over the limit of RH2008 and 6 types over the limit of RH2111, which fail a Release build:
  - RH2008: `CasingCodeFixProviderBase{T}.cs(406)`, `RH3004UseLambdaSyntaxCodeFixProvider.cs(218)`, `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs(87)`, `ArgumentAlignmentContributor.cs(134)`, `KeptPartLayout.cs(108)`, `PrecheckPhase.cs(379)` and `(808)`, `UsingDirectiveOrderingRewriter.cs(62)`, `ReihitsuFormatter.SplitField.cs(153)` (lines after the rewrite).
  - RH2111: `CasingCodeFixProviderBase{T}`, `CasingRenameSafetyUtilities`, `ConfigurationManager`, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`, `FormatCommandHandler`, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests`.

### Texts that depend on work of later roles

- `AGENTS.md`, `CONTRIBUTING.md`, and `scripts/README.md` no longer pass `--max-line-length 2147483647`. They are true once the repository's files are rewritten.
- `scripts/README.md` now says that every self-hosting row formats with the default length of 150. The formatter stability rows of `Reihitsu.SelfHosting.Test` still format without a limit.
- `sdd/formatter-architecture.md` no longer says that `WidthConstruct.Create` states which constructs hold others back. The code comments in `WidthConstruct` and `OverlongLine` still name FMT-BREAK-086.
- `src/Reihitsu.Cli/README.MD` lists the new places. The package README names no construct and stays. No rule page changes, since no rule reports a long line.

### Not done

The trivia-free measurement of both issues' "Done when" was not run.
