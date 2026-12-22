Role: spec author
Commit: 716877b
Verdict: shape question

No spec or change doc is written yet; the six questions below decide its shape. Every example uses the maximum line length 80, and its lines are statements at column 8 of a method body unless a member is shown.

How the outputs were made: each *Before* is the input run through `scripts/format.sh --max-line-length 80` on 716877b, which left it unchanged. Each *After* is the layout `scripts/format.sh --max-line-length 2147483647` gives when an author writes the option's line breaks, so every option is a layout the formatter already has. The fixture of the questions compiles (`scripts/compile-fixture.sh`: 1 compiled, 0 with errors); the three statements that show consequences (`isFirst`, the one-element collection with a call, and the mixed array in 3C) were formatted but not compiled.

## thoenissen/Reihitsu#2229

### Changed requirements

_None yet._ Expected: FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-086 (changed or retired), new FMT-BREAK requirements from 089 on, one per construct group, and the change doc.

### Examples for the tests

_None yet._

### Examples checked

See the paragraph at the top.

### Output questions

**1 · Formatter · a comparison with `null`, `true`, `false`, or a number**

Input:
```csharp
var entry = access.Find(module.Name, module.Owner, module.Priority, width) == null;
var hasNames = names.Where(x => x.Length > 3).Select(x => x.Trim()).Distinct().Count() > 0;
```

Before (`main`): unchanged; both lines stay long.

After, A: the comparison is the outermost construct, so its operator breaks first; the second statement is still too long, so its chain breaks too.
```csharp
var entry = access.Find(module.Name, module.Owner, module.Priority, width)
            == null;
var hasNames = names.Where(x => x.Length > 3)
                    .Select(x => x.Trim())
                    .Distinct()
                    .Count()
               > 0;
```

After, B (recommended): a comparison (`==`, `!=`, `<`, `<=`, `>`, `>=`) whose right side is `null`, `true`, `false`, or a number is not a break point; the code in front of it is wrapped, as in front of `is not null`. The list of right sides is complete.
```csharp
var entry = access.Find(module.Name,
                        module.Owner,
                        module.Priority,
                        width) == null;
var hasNames = names.Where(x => x.Length > 3)
                    .Select(x => x.Trim())
                    .Distinct()
                    .Count() > 0;
```

The other side of the boundary, the same under A and B: a comparison with anything else breaks at its operator first.
```csharp
var isSame = access.Find(module.Name, module.Owner, width) == access.Find(module.Id);
```
```csharp
var isSame = access.Find(module.Name, module.Owner, width)
             == access.Find(module.Id);
```

Under B, a comparison with a literal and nothing to wrap in front of it stays long.

Why B: `== null` then looks like the `is not null` you already decided, and a line that holds only `== false` shortens the line above it by a few characters.

**2 · Formatter · different operators of the same rank in one expression**

Input:
```csharp
var size = width * 2 + margin * 2 - padding * module.Scale + border * module.Scale;
```

Before (`main`): unchanged.

After, A (recommended): every operator of the same rank starts its line; a `*` inside binds more tightly and stays unless its own line is too long.
```csharp
var size = width * 2
           + margin * 2
           - padding * module.Scale
           + border * module.Scale;
```

After, B: only operators of the same kind that follow each other directly break together, starting with the last one. The rest breaks only if it is still too long.
```csharp
var size = width * 2 + margin * 2 - padding * module.Scale
           + border * module.Scale;
```

The groups of the same rank under A are complete: `+ -`, `* / %`, `<< >> >>>`, `== !=`, `< <= > >=`. Every other operator (`&&`, `||`, `&`, `|`, `^`, `??`) is a group of its own, so in `a && b || c && d` only the `||` breaks first, under A and B. Parentheses start an expression of their own.

Why A: the operands of one sum stand one per line, and no part of it is hidden at the end of a line.

Neighbours named by neither question, and already decided by the 1.9.0 answers and `wrap-by-width.md`: `&&` / `||` / `??` / `|` / `+` chains of one operator, `? :`, and `or` / `and` patterns.

### Internal choices

- The word "operator chain" of the issue is read by question 2's answer. The `is` of a type test and `as` stay no break points, as the change doc's decision on `is` / `as` states.
- An author-broken chain with one part over the limit is broken at every operator of the chain, those on other lines included (FMT-BREAK-079, unchanged).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2230

### Changed requirements

_None yet._ Expected: as above, plus FMT-BREAK-021 and FMT-BREAK-046 when question 3 is answered A or C, and FMT-BREAK-022.

### Examples for the tests

_None yet._

### Examples checked

See the paragraph at the top.

### Output questions

**3 · Formatter · an array initializer in braces**

The issue asks for one element per line in the "existing multi-line form". For an array initializer these differ: today the formatter puts only the braces on lines of their own and keeps the author's rows, because arrays are often long lists of data (FMT-BREAK-021, FMT-BREAK-046).

Input:
```csharp
string[] names = { "configuration", "repository", "permission", "owner", "user" };
int[] codes = {
                  100, 200, 300,
                  400000001, 400000002, 400000003, 400000004, 400000005, 400000006, 7
              };
```

Before (`main`): unchanged.

After, A (recommended): one element per line for the whole array, rows that fit included.
```csharp
string[] names = {
                     "configuration",
                     "repository",
                     "permission",
                     "owner",
                     "user"
                 };
int[] codes = {
                  100,
                  200,
                  300,
                  400000001,
                  400000002,
                  400000003,
                  400000004,
                  400000005,
                  400000006,
                  7
              };
```

After, B: only the braces move; the elements stay on their lines, also when a line stays too long.
```csharp
string[] names = {
                     "configuration", "repository", "permission", "owner", "user"
                 };
int[] codes = {
                  100, 200, 300,
                  400000001, 400000002, 400000003, 400000004, 400000005, 400000006, 7
              };
```

After, C: one element per line, but only for the elements on the line that is too long; the author's other rows stay.
```csharp
string[] names = {
                     "configuration",
                     "repository",
                     "permission",
                     "owner",
                     "user"
                 };
int[] codes = {
                  100, 200, 300,
                  400000001,
                  400000002,
                  400000003,
                  400000004,
                  400000005,
                  400000006,
                  7
              };
```

The same under every option: an array whose lines all fit keeps the author's rows, and a multi-dimensional array first puts each row on its own line, and a row that then fits stays whole:
```csharp
int[,] m = { { 400000001, 400000002, 400000003 }, { 400000004, 400000005, 400000006 } };
```
```csharp
int[,] m = {
               { 400000001, 400000002, 400000003 },
               { 400000004, 400000005, 400000006 }
           };
```

Why A: it is the form of a collection expression, and every other construct breaks fully. Its cost is that one overlong row spreads a whole hand-made data table; C avoids that.

**4 · Formatter · a collection, an array, or a property pattern with a single element**

Input:
```csharp
string[] names = ["the name of the configuration that is read when the tool starts"];
var isDefault = item is Section { Name: "the name of the configuration that is read" };
var isKnown = item is Section { Kind: ModuleKind.Internal or ModuleKind.Published };
```

Before (`main`): unchanged.

After, A (recommended): a single element is no reason to break, as for a call with one argument. What stands inside it still breaks, and the brackets or braces then follow, as they do today.
```csharp
string[] names = ["the name of the configuration that is read when the tool starts"];
var isDefault = item is Section { Name: "the name of the configuration that is read" };
var isKnown = item is Section
                      {
                          Kind: ModuleKind.Internal
                                or ModuleKind.Published
                      };
```

After, B: a single element breaks like several.
```csharp
string[] names = [
                     "the name of the configuration that is read when the tool starts"
                 ];
var isDefault = item is Section
                        {
                            Name: "the name of the configuration that is read"
                        };
var isKnown = item is Section
                      {
                          Kind: ModuleKind.Internal or ModuleKind.Published
                      };
```

The same under A and B: a single element that holds a list which breaks.
```csharp
string[] names = [access.GetNameOfConfiguration(module.Name, module.Owner, 1)];
```
```csharp
string[] names = [
                     access.GetNameOfConfiguration(module.Name,
                                                   module.Owner,
                                                   1)
                 ];
```

B also changes an output already decided: a call in front of a pattern with one property is wrapped today, and under B the pattern breaks first.
```csharp
var isFirst = access.Find(module.Name, module.Owner, 1) is Section { Order: 1 };
```
Today and under A:
```csharp
var isFirst = access.Find(module.Name,
                          module.Owner,
                          1) is Section { Order: 1 };
```
Under B:
```csharp
var isFirst = access.Find(module.Name, module.Owner, 1) is Section
                                                           {
                                                               Order: 1
                                                           };
```

Why A: breaking the brackets of a collection around one element makes the element's line no shorter (here 90 characters become 91), and a one-property pattern reads best on its type's line.

**5 · Formatter · list patterns and positional patterns**

The issue names property patterns only; these two neighbours have the same kind of multi-line form.

Input:
```csharp
var isKnown = names is ["configuration", "repository", "permission", "owner", ..];
var isInternal = item is Section("the name of the configuration", ModuleKind.Internal);
```

Before (`main`): unchanged.

After, A (recommended): both break like a collection expression.
```csharp
var isKnown = names is [
                           "configuration",
                           "repository",
                           "permission",
                           "owner",
                           ..
                       ];
var isInternal = item is Section(
                                    "the name of the configuration",
                                    ModuleKind.Internal
                                );
```

After, B: neither breaks because of its length; the lines stay long.

With property patterns (issue) and `or` / `and` patterns (thoenissen/Reihitsu#2229), these two complete the patterns; a pattern in parentheses follows the `or` or `and` inside it.

Why A: the formatter already lays them out this way when an author wraps them, and B would leave them as the only patterns that stay long.

**6 · Formatter · tuple types**

The issue names tuples; a tuple value `(first, second)` breaks one element per line. This question is about the type.

Input:
```csharp
(string RepositoryName, string OwnerName, ModuleKind KindOfModule) GetModule(int id)
{
    return default;
}
```

Before (`main`): unchanged.

After, A (recommended): unchanged; a type is never broken because of its length, as a list of type arguments `Dictionary<…, …>` is not.

After, B: the tuple type breaks like a tuple value.
```csharp
(string RepositoryName,
 string OwnerName,
 ModuleKind KindOfModule) GetModule(int id)
{
    return default;
}
```

Under both, a parameter list with several parameters behind the type breaks first, and `var (first, second) = …` is not broken.

Why A: a type stays readable as one word of the declaration, and the parameter list usually shortens the line. When B is preferred, a tuple type inside `List<(…)>` would break as well.

### Internal choices

- Decided by the recorded answers and not asked: collection expressions, property patterns, and complex element initializers (`{ key, value }`) with several elements, tuple values, and base lists with several types break outermost first in the form they have today; object, collection, anonymous, and `with` initializers are always multi-line already (FMT-BREAK-021), so they need no break point.
- A base list behind a primary constructor keeps the order of FMT-BREAK-081 and the line of FMT-BREAK-087; its types then break one per line only when that line is still too long.

### Follow-up candidates

_None._

## Whole run

The prompt and the issues carry no suspected cause. FMT-BREAK-086 holds break points back only for constructs that this run turns into break points; what is left of it depends on the answers to questions 1, 4, and 5.
