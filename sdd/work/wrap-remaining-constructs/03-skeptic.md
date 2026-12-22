Role: skeptic
Commit: f10a00b (spec diff of d1ccfe6)
Verdict: #2229: output question; #2230: output question

Both changes should be made as specified. Three output questions are new, and the spec author's question about `for` headers needs a wider wording. No repository role has to redo work before the questions are asked.

The prompt carried no intended fix, cause, or hoped-for verdict.

How the behavior was run: I wrote my own prototype of FMT-BREAK-089 to FMT-BREAK-097 in a clone outside the repository and did not read the spec author's clone. Every *After* below is its output at the maximum line length 80, unless a line says otherwise. A case it shows is a claim about the requirements, not about code of the run, so the test implementer derives expected values from the requirements and uses the outputs here to compare (FC-035).

## thoenissen/Reihitsu#2229

### Premise

Real. `WidthConstruct.GetGapsOfHoldingConstruct` creates operators, `? :`, and pattern combinators with `isBreakPoint: false`, and `OverlongLine.SelectBreakPoint` then returns nothing for them. The CLI reaches it with every document; `scripts/format.sh --max-line-length 80` on f10a00b leaves each such line long. The shape is common: at 150, the specified behavior changes 875 of the 2,408 files under `src/` and `tests/` (12,453 lines added, 3,747 removed), and a second run changes none.

### Mechanism and candidates

_N/A_ (not a bug). The candidate set was derived from `BinaryExpressionSyntax` kinds, `ConditionalExpressionSyntax`, `BinaryPatternSyntax`, and every parent that can hold an expression or a pattern.

### Breaking inputs

Classes that can reach the change: FC-003, FC-004, FC-010, FC-011, FC-012, FC-013, FC-016, FC-019, FC-020, FC-021, FC-027, FC-038, FC-046.

What was run, each case through two passes at 80:

| Sweep | Cases | Result |
|---|---|---|
| *Parents of the handled node*: 95 places an expression can stand in, times 19 constructs of both issues | 1,805 (7 do not parse) | no hang, second pass changes nothing, no token lost |
| 18 patterns in `case` labels, switch arms, `is`, `when`, `where`, tuple arms | 180 | the same |
| *Trivia in a gap*: 8 kinds (`/* */`, `/** */`, two comments, a comment over two lines, `//`, `#pragma`, a comment line, `#if` with disabled text) in every gap of 25 statements | 2,632 (924 refused as unsupported, as on `main`) | the same; the second pass refuses exactly the files the first refused (FC-038 holds) |
| `src/` and `tests/` at 40, 100, and 150 | 2,408 files each | second pass changes nothing |

Candidate cells for the tests. "None found" means that no existing test pins the value.

1. Every operator of each rank, first, middle, and last in a chain of three or more; mixed ranks; a chain inside parentheses of the same rank. None found.
2. FMT-BREAK-090, both sides: `null`, `true`, `false`, `0`, `-1`, `0x1F`, `1.5m` on the right; and as operators that break: `'.'`, `default`, `string.Empty`, `null!`, `(byte)0`, a literal on the left. A comparison with a literal inside an outer chain, in front of `&&`, and as the left operand of another comparison. None found.
3. Chains the author broke in part, all three cases: every line fits (stays); the long line holds an unbroken operator (breaks fully, `hint` in the draft); the long line holds none (output question 1 in *Whole run*). None found.
4. Length exactly 80 and 81 for one operator chain and one `? :`. `LineIsWrappedFromOneCharacterOverTheMaximum` pins the boundary for the engine only.
5. Multi-line operands: a lambda with a block, a raw string, and a verbatim string in front of further operators; `#if` between two operands. The prototype keeps the literal's text. None found.
6. Places: `for` parts, `when` in a `case` label and in an arm, `catch … when`, `orderby` with one and with two orderings, an index with one and with two elements, an array size, an enum member, a default parameter value, a constructor initializer, `throw`, `ref` conditional, a chain root in parentheses. None found.
7. An attribute argument `[Foo(A | B)]` and an interpolation hole stay (FMT-BREAK-084, FMT-BREAK-085). For the interpolation hole, `ConstructThatHoldsNothingBack` ("Operator inside an interpolated string") pins only the call in front of it.
8. A comment in front of an operator, a `?`, a `:`, and a combinator stays on the line above. `CommentInABrokenGapStaysInFrontOfTheBreak` covers lists and chains only.
9. FC-046: a chain of 2,000 operands and 48 nested parentheses. The prototype needed 1.5 s and 1.0 s, process start included. An inner operator of the chain must not walk the whole chain again. `LongExpressionCostTests` has no case with a wrapped operator chain.
10. `WrapByWidthHeldBackTests` and two tests of `PrimaryConstructorBaseListTests` pin the old outputs. Their inputs stay useful: nearly every `…Stays` row now breaks, at the construct instead of at the call. The rows of `ConstructThatHoldsNothingBack` for a list pattern and a positional pattern with two elements change as well: the pattern breaks instead of the call.
11. A section of a `switch` that a wrapped operator spreads over several lines gets braces (FMT-SWITCH-001), as with a wrapped call. `SpecExampleAWrappedSwitchSectionGetsBraces` pins it for a call.

FC-013: the 2,408 files formatted at 80 and built with the shipped analyzers report only RH2008 and RH2111, no layout rule. The build ran as `dotnet build` in the clone, because `scripts/build.sh` stops at the first warning. On 255 synthetic fixtures (all patterns in `case` labels and arms, all questions below), `scripts/apply-fix.sh --diagnostics-only` reports nothing for RH5102, RH5106, RH5107, RH5111, RH5112, RH5301, RH5302, RH5303, RH5305, RH5306, and RH5308, under LF and CRLF.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, wrap by width | must change |
| Formatter phases | must stay; every new line break is one they already keep |
| Analyzers | not involved; no rule reports a long line, and P11 calls the rewrite of analyzer-clean code intended |
| Code fixes, Fix All | must stay (SHARED-FIX-014) |
| `Reihitsu.Core` | not involved |
| CLI, Playground | output changes through the formatter only |
| Rule pages | not involved |
| Tests | must change: item 10, and the self-hosting rows that still format without a limit |

### Refuse option

Leave the lines long, as today. It costs nothing and is no option here: the class is common (875 files of this repository), and the maintainer decided the output in the 1.9.0 round. The requested change is small: it turns existing constructs into break points and removes the mechanism of FMT-BREAK-086. No new type is needed for it.

No shape needs to be declared unsupported: no cell above needs a special case, and the precheck already refuses the comments behind an operator.

### Output questions

**1 · Formatter · a comparison in a `for` header (the spec author's open question, with a wider boundary)**

The spec author's option B excepts "a comparison that is the whole condition". That is one instance, not the cause: the same lone name appears when the comparison is an operand of `&&` in the header. This repository holds both. At 150, the rules as drafted give, in `src/Reihitsu.Playground/PlaygroundHighlighter.cs`:

```csharp
            for (var candidate = previousRoot.FindNode(previousSpan, getInnermostNodeForTie: true); candidate != null
                                                                                                    && candidate.FullSpan
                                                                                                       == previousSpan; candidate = candidate.Parent)
```

I recommend asking it with this option B: *a comparison in the condition of a `for` header is no break point, whether it is the whole condition or an operand of its `&&` or `||`; what stands inside it breaks.*

Input:

```csharp
for (var line = text.GetLine(position: 0); line < text.GetLine(module.End, 1); line++)
{
    module.Add(line);
}

for (var line = text.GetLine(position: 0); line < module.End && line < module.Last; line++)
{
    module.Add(line);
}

for (var entry = module.FirstEntry; entry != module.LastEntryOfAll; entry = entry.Next)
{
    module.Add(entry);
}

for (var position = text.Start; position + module.Offset < module.EndPosition; position++)
{
    module.Add(position);
}

for (var position = text.Start + module.Offset; position < module.End; position++)
{
    module.Add(position);
}
```

Before (`main`): unchanged.

After, A (bodies left out):

```csharp
for (var line = text.GetLine(position: 0); line
                                           < text.GetLine(module.End,
                                                          1); line++)
for (var line = text.GetLine(position: 0); line < module.End
                                           && line
                                              < module.Last; line++)
for (var entry = module.FirstEntry; entry
                                    != module.LastEntryOfAll; entry = entry.Next)
for (var position = text.Start; position + module.Offset
                                < module.EndPosition; position++)
for (var position = text.Start + module.Offset; position
                                                < module.End; position++)
```

After, B (recommended):

```csharp
for (var line = text.GetLine(position: 0); line < text.GetLine(module.End,
                                                               1); line++)
for (var line = text.GetLine(position: 0); line < module.End
                                           && line < module.Last; line++)
for (var entry = module.FirstEntry; entry != module.LastEntryOfAll; entry = entry.Next)
for (var position = text.Start; position
                                + module.Offset < module.EndPosition; position++)
for (var position = text.Start
                    + module.Offset; position < module.End; position++)
```

Both sides of the boundary: under B the third line stays long, and in the last two the `+` breaks instead of the comparison. Outside a `for` header nothing changes: `if (entry == access.Find(…))` breaks in front of the `==`, as answer 1B states.

Why B: the break saves only the length of the short name. In this repository at 150, three headers change between A and B, one in `RH3004UseLambdaSyntaxCodeFixProvider.cs` and two in `PlaygroundHighlighter.cs`; under A the first is still too long after the break (169 characters become 97 and 158).

**2 · Formatter · a `case` label whose pattern and whose `when` guard can both break**

By FMT-BREAK-080 the guard stands last and breaks first. When the pattern then breaks too, the unchanged FMT-BREAK-028 moves the `when` to a line of its own, and the guard's line break was not needed. The primary constructor and its base list are the same situation, and there the maintainer chose the front part first (FMT-BREAK-081).

Input:

```csharp
switch (item)
{
    case Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown:
        return 1;

    case ModuleKind.Internal or ModuleKind.Published when access.Permits(user, module.Name):
        return 2;
}
```

Before (`main`): the first label is unchanged; in the second, the argument list of `Permits` is broken and the label stays long.

After, A (the draft; the sections' braces and statements are left out here and in B):

```csharp
switch (item)
{
    case Section {
             Name: "configuration",
             Order: 100000
         }
        when user.IsActive
             && user.IsKnown:

    case ModuleKind.Internal
         or ModuleKind.Published
        when access.Permits(user,
                            module.Name):
}
```

After, B (recommended): in a `case` label, the pattern breaks before its guard; the guard breaks only when its own line is still too long.

```csharp
switch (item)
{
    case Section {
             Name: "configuration",
             Order: 100000
         }
        when user.IsActive && user.IsKnown:

    case ModuleKind.Internal
         or ModuleKind.Published
        when access.Permits(user, module.Name):
}
```

The other side of the boundary, the same under A and B: a pattern without a break point leaves the guard to break, and in a switch-expression arm, where `when` never starts a line, the guard breaks first.

```csharp
case string name when access.Permits(user, module.Name) && access.Permits(user, name):
```
```csharp
case string name when access.Permits(user, module.Name)
                      && access.Permits(user, name):
```
```csharp
Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown => 1,
```
```csharp
Section
{
    Name: "configuration",
    Order: 100000
} when user.IsActive
       && user.IsKnown => 1,
```

Why B: the `when` gets a line of its own in any case, so the guard is split for nothing. No file of this repository changes between A and B at 150; `thoenissen/Scruffy` was not checked. B needs one more exception next to the one of FMT-BREAK-081. The question belongs to both issues (`or` patterns here, property patterns in #2230).

The brace behind `Section` is not in question: FMT-BREAK-022 leaves it there in a `case` label, and its example shows `case P {`.

The third question, a construct the author broke in part, is under *Whole run*.

### Internal choices

- **A number with a sign.** The change doc states "A number with a sign is a number" inside the maintainer's decision, but question 1 only said "a number". Recommendation: keep the output, and let the lead record it as a case that follows answer 1B, since `>= -1` alone on a line shortens the line above as little as `> 0`.
- **FMT-BREAK-089, *A chain the author broke in part*.** "Once one of its lines is longer than the maximum and holds one of its operators" contradicts FMT-BREAK-077, which asks for a gap without a line break on that line. Reword it to the answer of question 1 in *Whole run*.
- **Braces of a switch section.** A wrapped operator now gives a section its braces (item 11 above). FMT-PIPE-042 already demands it; one sentence in the change doc would name it.

### Issue goals

- "Per operator kind, for `? :`, for `or` / `and` patterns" and "for idempotency": keep.
- "For an operator chain outside an argument list breaking before that list": keep.
- "The trivia-free measurement shows no such line over the limit": keep. It is reachable: `scripts/trivia-free.sh src/Reihitsu.Formatter` passes 89 of 194 files on f10a00b and 181 of 194 with the prototype. The measurement counts differing gaps, not long lines, so the goal is met by the result of the wrap (FMT-BREAK-077), and the measurement is only supporting evidence.
- The issue's list of operators omits `<<`, `&`, `^`, `*`, `%`, and the relational ones; the draft rightly covers them.

### Architecture findings

_None._ The wrap reads the finished columns, and no part of it predicts a phase. Question 2, answered B, would add an order decision, not a prediction.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Premise

Real, by the same code and the same caller. A list pattern and a positional pattern are not known to `WidthConstruct` at all today, so a call in front of one breaks.

The issue names "object initializer" among the lines that are never wrapped. That part is wrong: an object, collection, anonymous, or `with` initializer always stands on several lines (FMT-BREAK-021), so it has nothing to break. The draft states this.

### Mechanism and candidates

_N/A_ (not a bug).

### Breaking inputs

The classes and sweeps of #2229 cover these constructs. Candidate cells:

1. Every construct of FMT-BREAK-093 with one, two, and three elements, and with none; with a trailing comma (its last gap is named twice, by the comma and by the closing delimiter). None found.
2. A comment behind the opening delimiter, on either side of a comma, and in front of the closing delimiter. A comment over two lines in front of `]` or `}` leaves the delimiter on the comment's last line; that is stable and as on `main` with an authored wrap. None found.
3. Authored blank lines between collection elements stay when the collection breaks. None found.
4. `case` labels: a property pattern (`case Section {`), a parenthesized pattern behind `not` and `and`, a list pattern, a positional pattern. The brace or parenthesis stays on the label's line, and `)` stands under the pattern's first token, so not under its `(` (FMT-BREAK-022, FMT-INDENT-026). The multi-line forms are pinned with authored wraps; none found for the wrap by width.
5. A pattern with a positional and a property clause: `Section(1, 2) { First: 1, Second: 2 } name` breaks the braces first, then the parentheses only when their line is too long. None found.
6. A slice with a pattern, nested property patterns, a tuple in front of `switch`, a tuple in `case`. None found.
7. A multi-dimensional array: rows that fit; one row that is too long; an authored row over two lines; a jagged array. None found.
8. A base list behind a primary constructor with one parameter, with two, and in a record; a union's case types in front of several base types. The union changes without a requirement naming it: the base list now breaks first and the case types only when their line is still too long (FMT-BREAK-080). `BaseListOfAUnionHoldsItsCaseTypesBack` pins the old output.
9. `var (a, b)` stays in a declaration, in `foreach`, and in a pattern (`is var (a, b)`). None found.

### Surfaces

As for #2229.

### Refuse option

As for #2229. Tuples and base lists are rare (17 and 2 gaps in the issue's own count), so leaving only those two as written would be a smaller change. It is not worth it: each costs one line in the list of constructs, and a call in front of them would stay long without the mechanism that is being retired.

### Output questions

**1 · Formatter · a deconstruction that declares its variables one by one**

Answer 6A keeps `var (first, second) = …` on one line. `(string first, string second) = …` is, for the compiler and in the draft, a tuple expression, so it breaks, although it reads like the tuple type that never breaks.

Input:

```csharp
(string repository, string owner, int revision) = access.LoadLatestEntryOfTheModule(1);

foreach ((string name, string displayName, int number) in access.LoadLatestEntriesOf(1))
{
    access.Add(name + displayName + number);
}
```

Before (`main`): unchanged.

After, A (recommended; the draft):

```csharp
(string repository,
 string owner,
 int revision) = access.LoadLatestEntryOfTheModule(1);

foreach ((string name,
          string displayName,
          int number) in access.LoadLatestEntriesOf(1))
{
    access.Add(name + displayName + number);
}
```

After, B: both stay on their line, like `var (…)`; this holds when every element declares a variable.

Both sides of the boundary, the same under A and B:

```csharp
(_repository,
 _owner,
 _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
var (repository, owner, revisionOfTheModule) = access.LoadLatestEntryOfTheModule(1);
```

A break point on the right of the `=` still breaks first under both, so the names only break when the right side has none or its line is still too long.

Why A: `(string first, string second)` holds several declarations, like a parameter list, and a mixed one (`(first, int second) = …`) breaks under both. A search of this repository found only short ones, in test code.

### Internal choices

- **FMT-BREAK-097 is stated as an instance.** "The parenthesized names of a deconstruction with `var`" leaves out `is var (a, b)` and `case var (a, b):`. The cause is that a parenthesized list of names behind one `var` is no list of elements. Recommendation: "the parenthesized names behind a `var`, in a deconstruction, a `foreach`, or a pattern". The output is the same.
- **An example for a `case` label.** FMT-BREAK-093 names the lines of the elements and of the closing delimiter but not of the opening one. Recommendation: one example with `case Section {`, since every other place puts the brace on its own line.
- **FMT-BREAK-021 and FMT-PIPE-014** say that an array with any line over the limit is broken. Their wording follows the answer to question 1 in *Whole run*.

### Issue goals

- "Array or object initializer": drop the object initializer, as above. No visible output changes.
- "The construct breaks fully into its existing multi-line form": for an array initializer this was wrong, as the spec author found, and answer 3A decided it.
- The measurement goal: as for #2229.

### Architecture findings

_None._

### Follow-up candidates

_None._ Constraints of a type parameter (`where T : A, B, C`), index lists, and type argument lists stay long by requirement (FMT-BREAK-083 and the change doc's *No other part of a line becomes a break point*); neither the corpus runs nor the issues ask for more.

## Whole run

### Output questions

**1 · `shape` · Formatter · a construct the author broke in part, where the long line holds none of its open gaps**

The draft gives two answers. FMT-BREAK-077 breaks a construct only when one of its gaps without a line break stands on the long line. FMT-BREAK-021, FMT-BREAK-089, and FMT-PIPE-014 break it when any of its lines is too long, or when that line holds one of its operators. Answer 3A ("an array initializer over the limit goes one element per line as a whole") fits both.

The neighbours are complete: an operator chain, an array initializer, a tuple, and a base list are the only constructs an author can break in part. Every other one gets its full multi-line form with the first line break.

Input:

```csharp
object[] values = {
                      1, 2, 3,
                      access.GetNameOfConfiguration(module.Name, module.Owner, module.Priority, 1),
                      4, 5, 6
                  };
string[] names = {
                     "one", "two", "three",
                     "the name of the configuration that is read when the tool starts and ends",
                     "four", "five", "six"
                 };
var size = module.Width + module.Height
           + access.GetSizeOf(module.Name, module.Owner, module.Priority, module.Index);

return (module.Name, module.Owner,
        access.GetNameOfConfiguration(module.Name, module.Owner, module.Priority, 1));
```

```csharp
class OrderStorage : IOrderRepository, IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>
```

Before (`main`): the calls are broken as under A; everything else is unchanged.

After, A (recommended): the author's lines that fit stay, and only what stands on the long line breaks.

```csharp
object[] values = {
                      1, 2, 3,
                      access.GetNameOfConfiguration(module.Name,
                                                    module.Owner,
                                                    module.Priority,
                                                    1),
                      4, 5, 6
                  };
string[] names = {
                     "one", "two", "three",
                     "the name of the configuration that is read when the tool starts and ends",
                     "four", "five", "six"
                 };
var size = module.Width + module.Height
           + access.GetSizeOf(module.Name,
                              module.Owner,
                              module.Priority,
                              module.Index);

return (module.Name, module.Owner,
        access.GetNameOfConfiguration(module.Name,
                                      module.Owner,
                                      module.Priority,
                                      1));
```

```csharp
class OrderStorage : IOrderRepository, IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>
```

After, B: the whole construct breaks as soon as any of its lines is too long, also when that shortens nothing. Then the call breaks when its line is still too long.

```csharp
object[] values = {
                      1,
                      2,
                      3,
                      access.GetNameOfConfiguration(module.Name,
                                                    module.Owner,
                                                    module.Priority,
                                                    1),
                      4,
                      5,
                      6
                  };
string[] names = {
                     "one",
                     "two",
                     "three",
                     "the name of the configuration that is read when the tool starts and ends",
                     "four",
                     "five",
                     "six"
                 };
var size = module.Width
           + module.Height
           + access.GetSizeOf(module.Name,
                              module.Owner,
                              module.Priority,
                              module.Index);

return (module.Name,
        module.Owner,
        access.GetNameOfConfiguration(module.Name,
                                      module.Owner,
                                      module.Priority,
                                      1));
```

```csharp
class OrderStorage : IOrderRepository,
                     IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>
```

The other side of the boundary, the same under A and B, is decided: a long line that holds two of the construct's elements breaks the whole construct, the rows that fit included.

Why A: breaking the other lines makes the long one no shorter, and an authored wrap that fits is kept. With A, one long string in a table keeps the table.

Requirement IDs: FMT-BREAK-021, FMT-BREAK-077, FMT-BREAK-089, FMT-BREAK-095, FMT-BREAK-096, FMT-PIPE-014. Under A, only the wording of FMT-BREAK-021, FMT-BREAK-089, and FMT-PIPE-014 changes, plus one example; under B, FMT-BREAK-077 changes.

### Order for the batch

The shape question above first, then #2229 questions 1 and 2, then #2230 question 1. None of them blocks the others.

### How the examples were checked

- The fixtures of all four questions compile (`scripts/compile-fixture.sh`: 4 compiled, 0 with errors). Statements stand at column 8 of a method body and a class at column 0; for the shape question, exactly the text above was run.
- *Before* is the output of f10a00b. Option A of each question is the prototype as drafted. Option B of the two questions of #2229 is the prototype with that option added; option B of the shape question is the output for the same code with every element written on its own line, which a second pass keeps; option B of #2230 is the input.

### Not done

The rewrite of this repository's own files, and the methods and types it pushes over RH2008 and RH2111, are decision 1 of `00-lead.md` and were not examined beyond the spec author's list.
