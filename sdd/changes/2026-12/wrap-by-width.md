# The formatter wraps lines over the maximum line length: chains, argument lists, and parameter lists

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-077 to FMT-BREAK-087 (added), FMT-PIPE-042 (added); FMT-PIPE-040, SHARED-CHAIN-002, SHARED-FIX-014 (changed); FMT-BREAK-041, FMT-INDENT-017 (changed: the base list behind a primary constructor); FMT-PIPE-001, FMT-PIPE-025 (one named exception each); FMT-BREAK-012, FMT-BREAK-019, FMT-BREAK-075 (example), FMT-UNSUP-017, SHARED-CHAIN-008, SHARED-LIMIT-003, CLI-025, CLI-026 (wording); the non-goals of `formatter/line-breaks.md`, `formatter/pipeline.md`, `shared/fluent-chain-layout.md`, and `shared/configured-limits.md` |
| Depends on | [The maximum line length](max-line-length.md) |

## What

- **Lines over the maximum line length are wrapped.** When a whole document is formatted, a line longer than `formatting.maximumLineLength` (150 by default, `--max-line-length` overrides it) is wrapped at a member-access chain, an argument list, or a parameter list, in the multi-line form the construct already has (FMT-BREAK-077, FMT-BREAK-082, FMT-BREAK-083). A line within the limit stays as the author wrote it, and a line without a break point stays long. The length ends with the line's code; a comment behind it does not count (FMT-BREAK-078).
- **The order.** The outermost break point of the line breaks first, and fully; each resulting line is checked again (FMT-BREAK-079). Of two that stand side by side, the last one goes first (FMT-BREAK-080), except that the parameter list of a primary constructor goes before its base type's arguments (FMT-BREAK-081).
- **What is not wrapped.** Attributes (FMT-BREAK-084), code inside an interpolated string (FMT-BREAK-085), a run of property reads (FMT-BREAK-082), and a call inside an operator, a `? :`, a collection, an initializer, a tuple, or a list of base types that shares its line (FMT-BREAK-086).
- **The base list behind a primary constructor.** Where the parameter list of a primary constructor spans several lines, the base list starts its own line with its colon, indented by one level; it used to be joined behind the `)` (FMT-BREAK-087, FMT-BREAK-041, FMT-INDENT-017). This holds whoever wrapped the parameters, and it is the one change that also reaches lines within the limit.
- **How it runs.** The wrap reads the finished lines, and the phases then lay out the wrapped document again, so the output is the one the formatter gives when the author writes those line breaks (FMT-PIPE-042).
- **Code fixes never wrap.** SHARED-FIX-014 now covers every formatter entry point a code fix calls, those for using directives and documentation elements included.
- **Documentation.** The CLI README describes the wrap, the package README the setting. The pipeline trace takes the length as `reihitsu-format` does.

No analyzer reports an over-long line, and no rule page changes.

## Why

The formatter kept every chain, argument list, and parameter list on the line it was written on, however long, so code written without line breaks stayed on lines of any length (thoenissen/Reihitsu#2176, thoenissen/Reihitsu#2228). The limit has reached the formatter since [the setting was added](max-line-length.md); this change uses it. These three constructs come first because they account for most of the gaps the formatter does not wrap. Operators, conditionals, patterns, collections, initializers, tuples, and base lists are separate work (thoenissen/Reihitsu#2229, thoenissen/Reihitsu#2230).

## Visible output changes

Every example is formatted with the maximum line length 80 to keep it short; with the default, the same happens to lines of more than 150 characters.

### 1. Formatter · a chain breaks before the lists inside it

Input, unchanged before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, string replacement, string separator)
    {
        var a = names.Where(x => x.Length > 3).Select(x => x.Insert(0, separator)).ToList();
        var b = names.Where(x => x.Length > 3).Select(x => Join(x.Trim(), replacement, separator)).ToList();
    }

    string Join(string name, string replacement, string separator)
    {
        return name;
    }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, string replacement, string separator)
    {
        var a = names.Where(x => x.Length > 3)
                     .Select(x => x.Insert(0, separator))
                     .ToList();
        var b = names.Where(x => x.Length > 3)
                     .Select(x => Join(x.Trim(),
                                       replacement,
                                       separator))
                     .ToList();
    }

    string Join(string name, string replacement, string separator)
    {
        return name;
    }
}
```

### 2. Formatter · argument lists and parameter lists

Input, unchanged before (`main`):

```csharp
using System.Collections.Generic;

delegate void Handler(string sender, string message, int revision, bool isCritical);

class B
{
    protected B(string sender, string message, int revision)
    {
    }
}

class C : B
{
    int[] _values = [];

    C(string sender, string message, int revision, int priority, bool isCritical)
        : base(sender.Trim(), message.Trim(), revision + priority)
    {
    }

    C(string message, int revision)
        : base("the sender of every message without one", message.Trim(), revision)
    {
    }

    int this[string firstName, string secondName, int revision, bool isCritical] => 1;

    void M(string sender, int revision)
    {
        var a = new Dictionary<List<string>, Dictionary<int, string>>(revision, null);
        var b = _values[Compute(sender.Length, revision, sender.Length + revision, 1)];
        var c = Identity("a list with one argument has nothing to break between");
    }

    int Compute(int length, int revision, int sum, int factor)
    {
        return length;
    }

    string Identity(string text)
    {
        return text;
    }
}
```

After:

```csharp
using System.Collections.Generic;

delegate void Handler(string sender,
                      string message,
                      int revision,
                      bool isCritical);

class B
{
    protected B(string sender, string message, int revision)
    {
    }
}

class C : B
{
    int[] _values = [];

    C(string sender,
      string message,
      int revision,
      int priority,
      bool isCritical)
        : base(sender.Trim(), message.Trim(), revision + priority)
    {
    }

    C(string message, int revision)
        : base("the sender of every message without one",
               message.Trim(),
               revision)
    {
    }

    int this[string firstName, string secondName, int revision, bool isCritical] => 1;

    void M(string sender, int revision)
    {
        var a = new Dictionary<List<string>, Dictionary<int, string>>(revision,
                                                                      null);
        var b = _values[Compute(sender.Length,
                                revision,
                                sender.Length + revision,
                                1)];
        var c = Identity("a list with one argument has nothing to break between");
    }

    int Compute(int length, int revision, int sum, int factor)
    {
        return length;
    }

    string Identity(string text)
    {
        return text;
    }
}
```

### 3. Formatter · only the lines over the limit

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner, module.Kind, module.Order);
        registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
        registry.Register(module.Name,
                          module.Owner);

        var text = "This literal has no break point, so its line stays as it is.";
    }
}
```

After:

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner, module.Kind, module.Order);
        registry.Register(module.Name,
                          module.Owner,
                          module.Kind,
                          module.Orders);
        registry.Register(module.Name,
                          module.Owner);

        var text = "This literal has no break point, so its line stays as it is.";
    }
}
```

### 4. Formatter · two lists side by side

Input, unchanged before (`main`):

```csharp
using System;

class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.Find(section, revision).Value = repository.Load(section, revision, 1);
        registry.FindModule(section, revision, true).Value = repository.Load(section, revision);
        Subscribe((sender, message) => repository.Forward(sender, message, revision));
    }

    void Subscribe(Action<string, string> handler)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.Find(section, revision).Value = repository.Load(section,
                                                                 revision,
                                                                 1);
        registry.FindModule(section,
                            revision,
                            true).Value = repository.Load(section,
                                                          revision);
        Subscribe((sender, message) => repository.Forward(sender,
                                                          message,
                                                          revision));
    }

    void Subscribe(Action<string, string> handler)
    {
    }
}
```

### 5. Formatter · property reads in a chain

Input, unchanged before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic order, List<string> names, string culture, string fallback)
    {
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(culture, fallback, true, false);
        var count = names.Where(x => x.Length > 3).Select(x => x.Trim()).ToList().Count;
        var first = this.Settings.Lines.Where(x => x.Length > 3).First(x => x != culture);
    }

    C Settings { get; set; }

    List<string> Lines { get; set; }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic order, List<string> names, string culture, string fallback)
    {
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(culture,
                                                         fallback,
                                                         true,
                                                         false);
        var count = names.Where(x => x.Length > 3)
                         .Select(x => x.Trim())
                         .ToList()
                         .Count;
        var first = this.Settings.Lines.Where(x => x.Length > 3)
                                       .First(x => x != culture);
    }

    C Settings { get; set; }

    List<string> Lines { get; set; }
}
```

### 6. Formatter · a primary constructor and its base type's arguments

Input, unchanged before (`main`):

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

class OrderService(IOrderRepository orders, ILogger logger) : Service(orders, logger);

class DefaultOrderService(ILogger logger) : Service(new OrderRepository(), logger);

class OrderRepository : IOrderRepository;
```

After:

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

class OrderService(IOrderRepository orders,
                   ILogger logger)
    : Service(orders, logger);

class DefaultOrderService(ILogger logger) : Service(new OrderRepository(),
                                                    logger);

class OrderRepository : IOrderRepository;
```

### 7. Formatter · the base list behind a primary constructor's parameters over several lines

The line length does not matter here. Input:

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

interface IOrderService;

interface IOrderCache;

class OrderService(IOrderRepository orders,
                   ILogger logger) : Service(orders, logger), IOrderService;

class OrderCache(IOrderRepository orders, ILogger logger,
                 int size) : IOrderCache
{
    object[] _values = [orders, logger, size];
}

class CachedOrderService(IOrderRepository orders,
                         ILogger logger) :
    Service(orders, logger),
    IOrderService,
    IOrderCache;

record OrderKey<T>(T Order,
                   int Revision) : IOrderCache where T : class;

class LoggedService(ILogger logger)
    : Service(null, logger);

class PlainCache
    : IOrderCache, IOrderService;
```

Before (`main`), the types of the input that change:

```csharp
class OrderService(IOrderRepository orders,
                   ILogger logger) : Service(orders, logger), IOrderService;

class OrderCache(IOrderRepository orders,
                 ILogger logger,
                 int size) : IOrderCache
{
    object[] _values = [orders, logger, size];
}

class CachedOrderService(IOrderRepository orders,
                         ILogger logger) : Service(orders, logger),
                                           IOrderService,
                                           IOrderCache;

record OrderKey<T>(T Order,
                   int Revision) : IOrderCache
    where T : class;
```

After:

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

interface IOrderService;

interface IOrderCache;

class OrderService(IOrderRepository orders,
                   ILogger logger)
    : Service(orders, logger), IOrderService;

class OrderCache(IOrderRepository orders,
                 ILogger logger,
                 int size)
    : IOrderCache
{
    object[] _values = [orders, logger, size];
}

class CachedOrderService(IOrderRepository orders,
                         ILogger logger)
    : Service(orders, logger),
      IOrderService,
      IOrderCache;

record OrderKey<T>(T Order,
                   int Revision)
    : IOrderCache
    where T : class;

class LoggedService(ILogger logger) : Service(null, logger);

class PlainCache : IOrderCache, IOrderService;
```

A blank line the author wrote in front of the colon stays, as in front of a constructor initializer's; before, it was removed with the line break.

### 8. Formatter · a comment behind the code

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner); // the owner may be empty here
        registry.Register(module.Name, module.Owner, module.Kind, module.Versions); // all
        /* the short form */ registry.Register(module.Name, module.Owner, module.Kind);
    }
}
```

After:

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner); // the owner may be empty here
        registry.Register(module.Name,
                          module.Owner,
                          module.Kind,
                          module.Versions); // all
        /* the short form */ registry.Register(module.Name,
                                               module.Owner,
                                               module.Kind);
    }
}
```

### 9. Formatter · attributes

Input, unchanged before (`main`):

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
    void M()
    {
    }

    void N([SuppressMessage("Design", "CA1801")] int first, int second, int third)
    {
    }
}
```

After:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
    void M()
    {
    }

    void N([SuppressMessage("Design", "CA1801")] int first,
           int second,
           int third)
    {
    }
}
```

### 10. Formatter · interpolated strings

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic writer, dynamic module)
    {
        var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

        writer.Write(module, $"{writer.Describe(module.Name, module.Owner)} was loaded.");
    }
}
```

After:

```csharp
class C
{
    void M(dynamic writer, dynamic module)
    {
        var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

        writer.Write(module,
                     $"{writer.Describe(module.Name, module.Owner)} was loaded.");
    }
}
```

### 11. Formatter · a call inside an operator or a conditional expression

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);

        access.Register(module.Name, module.Priority + module.Offset, module.Owner, user);

        var isPermitted = user.IsAdministrator
                          || access.Permits(user, module.Owner, module.Priority, 1);
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);

        access.Register(module.Name,
                        module.Priority + module.Offset,
                        module.Owner,
                        user);

        var isPermitted = user.IsAdministrator
                          || access.Permits(user,
                                            module.Owner,
                                            module.Priority,
                                            1);
    }
}
```

### 12. Formatter · what a new line break changes around it

A line break the wrap writes counts like one the author writes. A wrapped statement in a `switch` section makes that section span several lines, so every section of the switch gets braces:

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic registry, dynamic module, int kind)
    {
        switch (kind)
        {
            case 1:
                registry.Register(module.Name, module.Owner, module.Kind, module.Id);
                break;

            case 2:
                registry.Clear();
                break;
        }
    }
}
```

After:

```csharp
class C
{
    void M(dynamic registry, dynamic module, int kind)
    {
        switch (kind)
        {
            case 1:
                {
                    registry.Register(module.Name,
                                      module.Owner,
                                      module.Kind,
                                      module.Id);
                }
                break;

            case 2:
                {
                    registry.Clear();
                }
                break;
        }
    }
}
```

### 13. Code fixes · the base list behind a primary constructor

No code fix wraps a line because of its length. The fixes that lay out a type declaration follow change 7:

RH5412, RH5413, RH5414, RH5415, and RH5416 write a semicolon declaration for an empty class, struct, interface, record, and record struct; an interface has no primary constructor, so the RH5414 fix does not change. Input for RH5412:

```csharp
interface IOrderCache;

class {|RH5412:OrderCache|}(int orders,
                 int logger) : IOrderCache
{
}
```

Before (`main`):

```csharp
interface IOrderCache;

class OrderCache(int orders,
                 int logger) : IOrderCache;
```

After:

```csharp
interface IOrderCache;

class OrderCache(int orders,
                 int logger)
    : IOrderCache;
```

RH5404 keeps the header as written, apart from the line breaks formatting joins; the line break in front of the colon is no longer one of them. Input for RH5404:

```csharp
interface IOrderCache;

class {|RH5404:OrderCache|}(int orders,
                 int logger)
    : IOrderCache { public int A = orders; public int B = logger; }
```

Before (`main`):

```csharp
interface IOrderCache;

class OrderCache(int orders,
                 int logger) : IOrderCache
{
    public int A = orders;
    public int B = logger;
}
```

After:

```csharp
interface IOrderCache;

class OrderCache(int orders,
                 int logger)
    : IOrderCache
{
    public int A = orders;
    public int B = logger;
}
```

With the base list written behind the `)`, the RH5404 fix still leaves it there, and formatting the document moves it.

### 14. CLI and Playground

| Input | Before (`main`) | After |
|---|---|---|
| `reihitsu-format --check src/`, where the only thing to change in `src/A.cs` is a call of 160 characters | `0 of 1 file(s) need formatting.`, exit code 0 | `src/A.cs` needs formatting, exit code 1 |
| `reihitsu-format --check --max-line-length 170 src/` with the same file | exit code 0 | exit code 0 |
| The Playground's "Format" on that code | the call stays on one line | the call is wrapped at 150 characters |

A file that was formatted before can need formatting now when it has a line over the limit or a base list behind a primary constructor's parameters over several lines.

## Decisions

### The wrap, its order, and authored layout — maintainer, 1.9.0 question round, questions 3 and 4, answer A each

The outermost construct breaks first, fully, and each resulting line is checked again, working inward; a line without a break point stays long. Only lines over the limit are wrapped, and an authored wrap that fits is kept.

### Two lists side by side — maintainer, question 1, answer A

The last one on the line breaks first, the one in front of it only when its line is still too long: the head of the statement and a lambda's short parameter list stay readable. The answer's example also shows that a property read behind a chain's only call stays behind the wrapped argument list.

### A primary constructor and its base list — maintainer, question 2, answer A with a rule of their own, confirmed

The maintainer chose the parameter list first, and corrected the layout behind it: the base list becomes a new line. Two follow-up questions confirmed the rule: it holds whether the width or the author wrapped the parameters, and whatever the base list holds, with the base types staying together on its line. The maintainer limits it to primary constructors: ordinary inheritance keeps its layout, and so does a primary constructor whose parameter list stays on one line.

### A call inside an operator, `? :`, or a collection — maintainer, question 3, answer A

The line stays long until the construct around the call is a break point itself. Breaking the call would write a layout into files that the finished feature would never choose and does not undo.

### Interpolated strings — maintainer, question 4, answer A

Nothing inside an interpolated string is wrapped; a list or a chain around it is.

### A comment at the end of a line — maintainer, question 5, answer A

The length is measured to the end of the code.

### Attributes — maintainer, question 6, answer B

Attributes are never wrapped because of their length. Rows of test data, such as `[DataRow(…)]`, stay rows.

### Property reads — maintainer, question 7, answer A

Only what follows the first call is wrapped; a run of property reads stays on one line, also when it alone is too long.

### A code fix follows the base list rule, but not the limit

The maintainer's rule for code fixes is about length: a fix adds no line break because a line is long. The line break in front of a primary constructor's base list has another reason, like the one in front of a constructor initializer, and the unchanged requirements of the fixes that lay out a type have them write the formatter's layout (SHARED-EMPTY-003, RH5404-003).

### The wrap stands outside the phases

The length of a line is known only when its spaces and columns are, behind the last phase, and the line breaks it needs reach back into the switch braces and the blank lines. FMT-PIPE-001 and FMT-PIPE-025 forbid a phase to predict a later one, so the wrap reads the finished document, and the phases lay the wrapped one out again; both requirements name this one exception (FMT-PIPE-042).

### A comment in front of the base list's colon stays unsupported

The precheck judges the gap by its two tokens. Whether the parameter list in front of it spans several lines is known only after the line-break phase, so the gap is refused in either case (FMT-UNSUP-017), as before.

## Alternatives considered

- **Predicting a line's width in the line-break phase** — rejected: it repeats the rules of the spacing and the indentation phase, which FMT-PIPE-001 and FMT-PIPE-025 rule out.
- **Breaking only as many elements as the line needs** — rejected by the maintainer's answer: a construct breaks fully.
- **Joining an authored wrap that fits** — rejected by the maintainer's answer.
- **The base type's arguments before the primary constructor's parameters** — rejected by the maintainer: the parameters belong to the type itself.
- **The base list on its own line for every wrapped type header** — rejected by the maintainer: it applies to primary constructors only.
- **Wrapping a call inside an operator or a collection now** — rejected by the maintainer: the later work would not undo it.
- **Wrapping attribute arguments like the arguments of a call** — rejected by the maintainer.
- **A `formatting` section in this repository's own `reihitsu.json`** — not part of this change: the shipped analyzer reports the section as unknown until its binaries are rebuilt.
