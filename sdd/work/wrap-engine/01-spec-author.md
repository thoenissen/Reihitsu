Role: spec author
Commit: fa30ac2b4c4b0a7f6220ae9c121587e437931cfd
Verdict: shape question

No spec, change doc, or documentation is written yet: the answers below decide the shape of the requirements. No intended fix or suspected cause was in the prompt.

## Changed requirements

_None yet._ Expected in the full draft: new requirements in `sdd/specs/formatter/line-breaks.md` (wrap by width, its order, its break points) replacing the non-goal; FMT-BREAK-019, SHARED-CHAIN-002, the first non-goal of `fluent-chain-layout.md`, FMT-PIPE-040, FMT-PIPE-001 and FMT-PIPE-025 (see `Internal choices`), SHARED-FIX-014, and the SHARED-LIMIT-003 pointers; one change doc.

## Examples for the tests

_None yet._

## Examples checked

- Every input and every output below, at `scripts/format.sh --max-line-length 80`: on `main` each input stays on its lines, and each output, written as an authored wrap without its columns, comes back with the columns shown; a second run with `--check` reports `0 of 27 file(s) need formatting`. So each option's output is a layout today's requirements keep, with their columns.
- Parsed only, not compiled: the snippets use declarations they do not show.
- Line lengths were counted per file, so each option's break is needed, and enough unless the option says otherwise.

## Output questions

The questions share one setup: a line longer than the maximum line length is wrapped outermost first, at chains, argument lists, and parameter lists.

### 1 · Formatter · two lists side by side on one long line, neither inside the other

Input (maximum line length 80):
```csharp
        registry.Find(module, section).Value = repository.Load(section, revision, mode);
```

```csharp
        Subscribe((sender, message) => dispatcher.Forward(sender, message.Subject));
```

```csharp
        registry.Find(moduleName, sectionName).Value = repository.Load(sectionName, revision);
```

Before (`main`): unchanged.

After, A (recommended): the last one on the line is broken first; the one in front of it only when its line is still too long.
```csharp
        registry.Find(module, section).Value = repository.Load(section,
                                                               revision,
                                                               mode);
```

```csharp
        Subscribe((sender, message) => dispatcher.Forward(sender,
                                                          message.Subject));
```

```csharp
        registry.Find(moduleName,
                      sectionName).Value = repository.Load(sectionName,
                                                           revision);
```

After, B: the first one on the line is broken first; the one behind it only when its line is still too long.
```csharp
        registry.Find(module,
                      section).Value = repository.Load(section, revision, mode);
```

```csharp
        Subscribe((sender,
                   message) => dispatcher.Forward(sender, message.Subject));
```

```csharp
        registry.Find(moduleName,
                      sectionName).Value = repository.Load(sectionName,
                                                           revision);
```

The third input gives the same output in A and B, because one break is not enough there. The rule covers every such pair, for example the two sides of an assignment and a lambda's parameter list next to its body. A primary constructor is question 2.

Why A: the head of the statement and a lambda's short parameter list stay readable, and the wrapped part is the one that runs over the limit.

### 2 · Formatter · a primary constructor's parameter list next to the base type's argument list

Input (maximum line length 80):
```csharp
class OrderService(IOrderRepository orders, ILogger logger) : Service(orders, logger)
```

Before (`main`): unchanged.

After, A (recommended): the parameter list first; the base type's arguments only when their line is still too long.
```csharp
class OrderService(IOrderRepository orders,
                   ILogger logger) : Service(orders, logger)
```

After, B: the base type's arguments first; the parameter list only when its line is still too long.
```csharp
class OrderService(IOrderRepository orders, ILogger logger) : Service(orders,
                                                                      logger)
```

Why A: the parameter list belongs to the type itself, and the base arguments then stay on one line close to it.

### 3 · Formatter · a call inside an operator, `? :`, or collection that wraps only with the later work

Input (maximum line length 80):
```csharp
        if (IsAvailable(configuration, token) && HasPermission(user, module.Owner))
        {
            Run();
        }

        var label = isShort ? Describe(module.Name, 1) : Describe(module.FullName, 2);
```

Before (`main`): unchanged.

After, A (recommended): the line stays long until operators, `? :`, `or` / `and`, collections, initializers, property patterns, tuples, and base lists are break points too (thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230; the list is complete). The output of this work is the input, unchanged; with the later work it becomes:
```csharp
        if (IsAvailable(configuration, token)
            && HasPermission(user, module.Owner))
        {
            Run();
        }

        var label = isShort
                        ? Describe(module.Name, 1)
                        : Describe(module.FullName, 2);
```

A call around such a construct, or a call without one around it on its line, is wrapped in this work already.

After, B: the call inside is wrapped now. The later work keeps this layout, because an authored wrap that fits is kept. (Shown with 1A; with 1B the first of the two calls is wrapped.)
```csharp
        if (IsAvailable(configuration, token) && HasPermission(user,
                                                               module.Owner))
        {
            Run();
        }

        var label = isShort
                        ? Describe(module.Name, 1)
                        : Describe(module.FullName,
                                   2);
```

Why A: the outermost construct is meant to break first; B writes a layout into files that the finished feature would never choose and does not undo.

### 4 · Formatter · a call inside an interpolated string

Input (maximum line length 80, C# 11 or later):
```csharp
        var text = $"Section {Describe(module.Name, module.Owner)} was loaded again.";

        Write(writer, $"Section {Describe(module.Name, module.Owner)} was loaded.");
```

Before (`main`): unchanged.

After, A (recommended): nothing inside an interpolated string is wrapped; a list or chain around the string is.
```csharp
        var text = $"Section {Describe(module.Name, module.Owner)} was loaded again.";

        Write(writer,
              $"Section {Describe(module.Name, module.Owner)} was loaded.");
```

After, B: calls and chains inside the braces of an interpolated string are wrapped too, after everything around the string.
```csharp
        var text = $"Section {Describe(module.Name,
                                       module.Owner)} was loaded again.";

        Write(writer,
              $"Section {Describe(module.Name, module.Owner)} was loaded.");
```

Why A: a string reads as one piece, like the long string literal that stays long; before C# 11 a line break inside most of these strings does not compile, so the line stays long there in A and B alike.

### 5 · Formatter · a line that is too long only because of the comment at its end

Input (maximum line length 80):
```csharp
        Register(configuration.Name, configuration.Owner); // the owner may be empty
        Register(configuration.Name, configuration.Owner, PermissionKind.Write, token); // all
```

Before (`main`): unchanged.

After, A (recommended): the length is measured to the end of the code, so a trailing comment wraps nothing; in the second statement the code itself is too long.
```csharp
        Register(configuration.Name, configuration.Owner); // the owner may be empty
        Register(configuration.Name,
                 configuration.Owner,
                 PermissionKind.Write,
                 token); // all
```

After, B: the comment counts, so the code in front of it is wrapped.
```csharp
        Register(configuration.Name,
                 configuration.Owner); // the owner may be empty
        Register(configuration.Name,
                 configuration.Owner,
                 PermissionKind.Write,
                 token); // all
```

Why A: the code fits, and wrapping it leaves the comment as long as it was.

### 6 · Formatter · the arguments of an attribute

Input (maximum line length 80):
```csharp
    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
    void M()

    [DataRow("int[] a = [..(1..5)];", "int[] a = [..1..5];", DisplayName = "Range")]
    void M(string a, string b)
```

Before (`main`): unchanged.

After, A (recommended): an attribute's arguments are wrapped like the arguments of a call.
```csharp
    [SuppressMessage("Design",
                     "CA1031",
                     Justification = "Reported to the caller.")]
    void M()

    [DataRow("int[] a = [..(1..5)];",
             "int[] a = [..1..5];",
             DisplayName = "Range")]
    void M(string a, string b)
```

After, B: attributes are never wrapped because of their length; both stay as in the input.

About 1,000 of the 8,217 lines over 150 characters in this repository's `src/` and `tests/` start with an attribute with arguments, almost all of them `[DataRow(...)]` rows; under A each becomes one argument per line.

Why A: an attribute argument list the author wrapped already gets this layout, so a long one follows the same rule.

### 7 · Formatter · property reads in a chain

Input (maximum line length 80):
```csharp
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(configuration.Culture, fallback);
        var lines = order.Customer.PrimaryContact.GetLines(culture).Where(line => line.IsUsed);
```

Before (`main`): unchanged.

After, A (recommended): only what follows the first call is wrapped; a run of property reads stays on one line, also when it alone is too long.
```csharp
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(configuration.Culture,
                                                         fallback);
        var lines = order.Customer.PrimaryContact.GetLines(culture)
                                                 .Where(line => line.IsUsed);
```

After, B: every property read starts its own line too.
```csharp
        var street = order.Customer
                          .PrimaryContact
                          .PostalAddress
                          .StreetName
                          .OriginalText;
        var name = order.Customer
                        .PrimaryContact
                        .GetName(configuration.Culture, fallback);
        var lines = order.Customer
                         .PrimaryContact
                         .GetLines(culture)
                         .Where(line => line.IsUsed);
```

Why A: it is the layout a wrapped chain gets today, where property reads in front of the first call stay together; a type name such as `Microsoft.CodeAnalysis.CSharp.SyntaxFactory` in front of a call would otherwise be split line by line.

### Neighbouring cases the recorded answers or unchanged requirements decide

Not asked; listed so the lead can check them:

- A chain, then the argument lists of its links: the chain breaks first (issue, "Decided output").
- A chain with a single call, or whose only link behind the root is its first link (`Load(a, b).Name`): no break in the chain, because the first link and the first call stay on the root's line (SHARED-CHAIN-003, SHARED-CHAIN-005); the argument list is the break point.
- A list with one element: nothing to break, because the first element stays behind the opening delimiter (FMT-BREAK-012).
- Index lists, type argument and type parameter lists, and an indexer's parameter list: no break point, because they are kept on one line (FMT-BREAK-014, FMT-BREAK-058). A call inside an index is a break point.
- Parameter lists of a method, constructor, operator, delegate, local function, record or other primary constructor, anonymous method, and parenthesized lambda: all break points (FMT-BREAK-012, and FMT-BREAK-058, which names them).
- C# 10 or earlier, inside a non-verbatim interpolated string: never broken (FMT-BREAK-044), whatever question 4 decides.
- A line that stays over the limit after every break, such as one with a long literal: broken anyway where it has a break point, and then left (issue, "Each resulting line is then checked again").
- A wrap that makes a `switch` section span several lines braces every section of that switch (FMT-SWITCH-001). Checked: a two-line `Register(...)` in one section gives braces in both sections. The full draft lists it as a visible change.
- An expression-bodied property whose expression wraps behind the arrow stays expression-bodied and is not reported by RH5401 (RH5401-001). Checked for the formatter.
- The Playground passes no length and so wraps at 150 (FMT-PIPE-040); code fixes never wrap (SHARED-FIX-014).

## Internal choices

- **Where the wrap runs.** Whether a line is too long depends on its final columns and spaces, which phases 9 and 10 write, while FMT-PIPE-001 and FMT-PIPE-025 forbid a phase to predict a later one and to change line breaks after phase 7, and a wrap has to reach the switch-brace and blank-line phases. Recommendation: state it as behavior — the length is that of the finished line, and a wrapped document is laid out by the phases again, so the result equals formatting the wrapped text — and give FMT-PIPE-001 and FMT-PIPE-025 one named exception for this step. Alternative: a prediction of the line's width inside the line-break phase, which both requirements reject.
- **`OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync`.** Recommendation: extend SHARED-FIX-014 to every entry point a code fix calls, by the maintainer's rule that no code fix adds a line break because of length. No visible change.
- **Documentation of the setting for package users.** Recommendation: a short section in the package README, next to the CLI README's; no rule page.
- **The root `reihitsu.json`** gets no `formatting` section in this run: the shipped analyzer still reports it as invalid.

## Follow-up candidates

_None._
