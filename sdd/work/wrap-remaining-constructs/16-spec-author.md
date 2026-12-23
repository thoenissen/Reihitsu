Role: spec author
Commit: 1012923
Verdict: change doc written

Answers 12A and 13B are written, 12A with the reach of decision 17. Two output questions came up; neither blocks the tests of the decided cases. No intended fix was named.

Both issues share the mechanism; everything stands here once for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230.

## Changed requirements

- FMT-BREAK-101 — An operator in an index is not broken because of its length — added (answer 12A, decision 17)
- FMT-BREAK-083 — An argument list or a parameter list breaks between its elements — changed: "A break point inside an index is one like any other" now holds for an argument list, not for an operator directly in the index
- FMT-BREAK-077, FMT-BREAK-089, FMT-BREAK-091, FMT-BREAK-092 — changed: each refers to FMT-BREAK-101
- FMT-BREAK-089 — clarified: a number on the right makes no difference (answer 13B, no output change)

Also changed: the ledger, one sentence of the CLI README, and in the change doc the affected requirements, *What*, item 27, two decisions, and two rejected alternatives. The CLI specs and `sdd/formatter-architecture.md` say nothing about an index and stay true. No rule page changes.

## Examples for the tests

- FMT-BREAK-101, both examples; change doc item 27 holds both in one file.
- FMT-BREAK-089, *A number on the right*: `width` in the first example of FMT-BREAK-101.

## Examples checked

- FMT-BREAK-101 and item 27: the blocks were taken back out of the documents. Every input and output compiles (`scripts/compile-fixture.sh`: 7 compiled). `scripts/format.sh --max-line-length 80` of `origin/main` gives the *Before* of item 27.
- The outputs of 12A come from a throwaway clone outside the repository with the rule built in: every input gives the shown output, and every output is unchanged when formatted again. The clone was not run on the corpus.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, only because FMT-BREAK-101 has no test yet. One wording edit in the lead sentence of an example followed that run.

## Output questions

Both at 80 characters. Neither case is written into the spec or the change doc. Until they are answered, no test should cover them. The change doc still says `Accepted`; its status is the lead's to set.

**1 · Formatter · an operator in the size of an array**

Neither answer 12A nor decision 17 names it: FMT-BREAK-014 separates a size from an index, while the reason of 12A fits a size as well. Touches FMT-BREAK-089, FMT-BREAK-101. `stackalloc int[…]` and a fixed buffer's size (`fixed int data[…]`) follow the answer; the list is complete.

Input:

```csharp
var sizes = new int[module.FirstPosition + module.Owner.Offset + module.Width + column];
var table = new int[module.Count + 1, module.Owner.CountOfAllEntriesOfTheModule + 1];
```

Before (`main`): unchanged.

After, A (recommended): unchanged; the lines stay long, as with an index.

After, B (what the code does now):

```csharp
var sizes = new int[module.FirstPosition
                    + module.Owner.Offset
                    + module.Width
                    + column];
var table = new int[module.Count
                    + 1, module.Owner.CountOfAllEntriesOfTheModule
                         + 1];
```

Why A: a size stands in the same brackets as an index, and a line break tears it apart in the same way.

**2 · Formatter · a call inside a `? :` in an index**

The two halves of 12A meet: the `? :` never breaks because of the length, and the call wraps. Once the call is on several lines, FMT-BREAK-018 puts `?` and `:` on lines of their own. Touches FMT-BREAK-018, FMT-BREAK-101. A call next to a binary operator is not concerned, since FMT-BREAK-017 keeps the operator where it is (`found` in FMT-BREAK-101's example).

Input:

```csharp
var entry = tokens[module.IsActive ? access.Find(module.Name, module.Owner, 1) : 0];
```

Before (`main`): unchanged.

After, A (recommended):

```csharp
var entry = tokens[module.IsActive
                       ? access.Find(module.Name,
                                     module.Owner,
                                     1)
                       : 0];
```

After, B: unchanged; a call in a `? :` that stands directly in an index does not wrap either.

Why A: a call in an index wraps, and a `? :` on several lines always has one branch per line.

A is what the requirements give literally, so the lead may take the case as decided. The call breaks first here, also where breaking the `? :` alone would have been enough.

## Internal choices

- "Directly in an index" is stated by its cause, the innermost delimiters around the operator. Decision 17 names call arguments and braces; the cause also covers the brackets of a collection expression inside an index (`values[Count([a + b, c])]`), whose operators break, since a collection expression is no index. The same holds for the elements of a list or positional pattern. Alternative: only arguments and braces.
- By the same cause, the operators in the body of a lambda without braces, and in `checked(…)`, stand directly in the index and stay.
- An operator chain in an index that the author broke in part stays so, also on a line that is too long, since it is no break point. Alternative: none that fits 12A.
- The case is a requirement of its own, like FMT-BREAK-090, 094, and 097. Alternative: a clause in FMT-BREAK-089, 091, and 092 each.

## Follow-up candidates

_None._

## For the implementer

- `SyntaxNodeUtilities.IsIndexArgumentList` already decides which bracketed argument list is an index.
- Formatting the repository's files again does not join the indexes the rewrite broke (`tokens[tokens.Count⏎- 1]`): the wrap never removes a line break. They have to be joined by hand, and then formatted.
