# The formatter wraps lines over the maximum line length at operators, conditional expressions, patterns, collections, tuples, and base lists

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-089 to FMT-BREAK-097 (added); FMT-BREAK-086 (retired); FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081 (changed); FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-046, FMT-BREAK-087, FMT-PIPE-014 (changed: a construct on a line over the limit); the non-goals of `formatter/line-breaks.md` and `formatter/line-breaks-lists-expressions.md` |
| Depends on | [The wrap by width](wrap-by-width.md) |

## What

- **New break points.** A line longer than the maximum line length is also wrapped at a chain of binary operators (FMT-BREAK-089), a conditional expression (FMT-BREAK-091), a chain of `or` and `and` patterns (FMT-BREAK-092), a collection expression, a list, positional, or property pattern, and a `{ key, value }` element of a collection initializer (FMT-BREAK-093), an array initializer (FMT-BREAK-095), a tuple expression, and a base list (FMT-BREAK-096). Each gets the multi-line form it has today, except that an array initializer gets one element per line. The order is the one of the other break points: the outermost first, and of two side by side the last (FMT-BREAK-079, FMT-BREAK-080).
- **What stays no break point.** A comparison with `null`, `true`, `false`, or a number (FMT-BREAK-090), a construct with a single element (FMT-BREAK-094), a tuple type, and the names of `var (first, second)` (FMT-BREAK-097). What stands inside or in front of them is wrapped.
- **Nothing is held back any more.** Until now a call inside or in front of one of these constructs stayed on its long line (FMT-BREAK-086). Every one of them is now a break point or never will be, so the requirement is retired.
- **Within the limit, nothing changes.** A wrap the author wrote on lines that fit stays, and so does an array's arrangement in rows.
- **Documentation.** The CLI README lists the new places. This repository's own files are now formatted with the default maximum line length, so the instructions to pass a length to `scripts/format.sh` are gone.

No analyzer reports an over-long line, and no rule page changes.

## Why

The wrap by width covered chains, argument lists, parameter lists, and `orderby` clauses, so a line that is long because of a condition, a sum, a `? :`, a pattern, or a list of elements stayed long, and every call inside or in front of one of them stayed long with it (thoenissen/Reihitsu#2229, thoenissen/Reihitsu#2230).

## Visible output changes

Every example is formatted with the maximum line length 80 to keep it short; with the default, the same happens to lines of more than 150 characters.

### 1. Formatter · binary operators

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, int width, int margin)
    {
        if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var size = width * 2 + margin * 2 - module.Padding * module.Scale + module.Border;
        var isShown = module.IsActive && user.IsActive || module.IsPublic && user.IsGuest;
        var label = module.DisplayName ?? module.FullName ?? module.Name ?? module.Owner.Name;
        var kinds = module.PublicKinds | module.InternalKinds | module.Kinds & user.Kinds;
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, int width, int margin)
    {
        if (access.IsAvailable(module.Name, user)
            && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var size = width * 2
                   + margin * 2
                   - module.Padding * module.Scale
                   + module.Border;
        var isShown = module.IsActive && user.IsActive
                      || module.IsPublic && user.IsGuest;
        var label = module.DisplayName
                        ?? module.FullName
                        ?? module.Name
                        ?? module.Owner.Name;
        var kinds = module.PublicKinds
                    | module.InternalKinds
                    | module.Kinds & user.Kinds;
    }
}
```

### 2. Formatter · operators and the constructs around them

The argument list around the `+` breaks first, as before. A chain the author broke at one operator breaks at all of them when one of its lines is too long.

Input:

```csharp
using System;

class C
{
    void M(dynamic access, dynamic user, dynamic module, string text)
    {
        access.Register(module.Name, module.Priority + module.Offset, module.Owner, user);
        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);

        var isPermitted = user.IsAdministrator && module.IsActive && user.IsActive
                          || access.Permits(user, module.Owner, module.Priority, 1);
        var hint = text + module.Name
                   + module.Description.Replace("the module", module.Name) + module.Owner.Name;
    }

    void Subscribe(Func<dynamic, dynamic, bool> handler)
    {
    }
}
```

Before (`main`):

```csharp
using System;

class C
{
    void M(dynamic access, dynamic user, dynamic module, string text)
    {
        access.Register(module.Name,
                        module.Priority + module.Offset,
                        module.Owner,
                        user);
        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);

        var isPermitted = user.IsAdministrator && module.IsActive && user.IsActive
                          || access.Permits(user,
                                            module.Owner,
                                            module.Priority,
                                            1);
        var hint = text + module.Name
                   + module.Description.Replace("the module", module.Name) + module.Owner.Name;
    }

    void Subscribe(Func<dynamic, dynamic, bool> handler)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M(dynamic access, dynamic user, dynamic module, string text)
    {
        access.Register(module.Name,
                        module.Priority + module.Offset,
                        module.Owner,
                        user);
        Subscribe((sender, message) => sender.IsActive
                                       && message.IsActive
                                       && user.IsActive);

        var isPermitted = user.IsAdministrator
                          && module.IsActive
                          && user.IsActive
                          || access.Permits(user,
                                            module.Owner,
                                            module.Priority,
                                            1);
        var hint = text
                   + module.Name
                   + module.Description.Replace("the module", module.Name)
                   + module.Owner.Name;
    }

    void Subscribe(Func<dynamic, dynamic, bool> handler)
    {
    }
}
```

### 3. Formatter · a comparison with a literal

Input, unchanged before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<string> names, int width)
    {
        var isMissing = access.Find(module.Name, module.Owner, module.Priority) == null;
        var hasNames = names.Where(x => x.Length > 3).Select(x => x.Trim()).Distinct().Count() > 0;
        var isWide = width * module.Scale + module.Margin * module.Scale + module.Border >= -1;
        var isSame = access.Find(module.Name, module.Owner, 1) == access.Find(module.Id);
        var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner) == "first";
        var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
    }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<string> names, int width)
    {
        var isMissing = access.Find(module.Name,
                                    module.Owner,
                                    module.Priority) == null;
        var hasNames = names.Where(x => x.Length > 3)
                            .Select(x => x.Trim())
                            .Distinct()
                            .Count() > 0;
        var isWide = width * module.Scale
                     + module.Margin * module.Scale
                     + module.Border >= -1;
        var isSame = access.Find(module.Name, module.Owner, 1)
                     == access.Find(module.Id);
        var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner)
                      == "first";
        var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
    }
}
```

### 4. Formatter · conditional expressions

Input:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);
        var entry = access.Get(module.Name, user) ? module.DefaultEntryOfTheUser : module.Entry;
        var title = isShort ? module.Name : access.GetTitleOf(module.Name, module.FullName, module.Owner, 1);

        access.Register(module.Name, isShort ? module.Name : module.FullName, module.Owner);
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);
        var entry = access.Get(module.Name, user) ? module.DefaultEntryOfTheUser : module.Entry;
        var title = isShort ? module.Name : access.GetTitleOf(module.Name, module.FullName, module.Owner, 1);

        access.Register(module.Name,
                        isShort ? module.Name : module.FullName,
                        module.Owner);
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        var label = isShort
                        ? access.Get(module.Name, 1)
                        : access.Get(module.FullName, 2);
        var entry = access.Get(module.Name, user)
                        ? module.DefaultEntryOfTheUser
                        : module.Entry;
        var title = isShort
                        ? module.Name
                        : access.GetTitleOf(module.Name,
                                            module.FullName,
                                            module.Owner,
                                            1);

        access.Register(module.Name,
                        isShort ? module.Name : module.FullName,
                        module.Owner);
    }
}
```

### 5. Formatter · `or` and `and` patterns

Input, unchanged before (`main`):

```csharp
enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic registry, dynamic module, object item, int value)
    {
        if (registry.GetKind(module, value) is ModuleKind.Published or ModuleKind.Internal)
        {
            return 0;
        }

        var isNumber = item is not (int or long or short or byte or uint or ulong or ushort);

        switch (value)
        {
            case > 1000000 and < 2000000 or > 3000000 and < 4000000 or 5000000 or 6000000:
                return 1;
        }

        return value switch
               {
                   1000000 or 2000000 or 3000000 or 4000000 or 5000000 or 6000000 => 2,
                   _ => 3
               };
    }
}
```

After:

```csharp
enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic registry, dynamic module, object item, int value)
    {
        if (registry.GetKind(module, value) is ModuleKind.Published
                                            or ModuleKind.Internal)
        {
            return 0;
        }

        var isNumber = item is not
                            (
                                int
                                or long
                                or short
                                or byte
                                or uint
                                or ulong
                                or ushort
                            );

        switch (value)
        {
            case > 1000000
                 and < 2000000
                 or > 3000000
                    and < 4000000
                 or 5000000
                 or 6000000:
                return 1;
        }

        return value switch
               {
                   1000000
                   or 2000000
                   or 3000000
                   or 4000000
                   or 5000000
                   or 6000000 => 2,
                   _ => 3
               };
    }
}
```

### 6. Formatter · collection expressions, list, positional, and property patterns, and `{ key, value }` elements

Input:

```csharp
using System.Collections.Generic;

class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }

    public void Deconstruct(out string name, out int order)
    {
        name = Name;
        order = Order;
    }
}

class C
{
    void M(dynamic access, dynamic module, object item, string[] names)
    {
        string[] keys = ["configuration", "repository", "permission", "owner", .. names];
        var isOpen = access.Find(module, item) is Section { Order: 1, IsActive: true };
        var isKnown = names is ["configuration", "repository", "permission", "owner", ..];
        var isFirst = item is Section("the name of the section shown first", 1000000);
        var labels = new Dictionary<string, string>
                     {
                         { "configuration", "the settings that are read at the start" },
                         { "repository", "the list of modules" }
                     };

        Register("the module", ["configuration", "repository", "permission"], names);
    }

    void Register(string name, string[] keys, string[] names)
    {
    }
}
```

Before (`main`):

```csharp
using System.Collections.Generic;

class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }

    public void Deconstruct(out string name, out int order)
    {
        name = Name;
        order = Order;
    }
}

class C
{
    void M(dynamic access, dynamic module, object item, string[] names)
    {
        string[] keys = ["configuration", "repository", "permission", "owner", .. names];
        var isOpen = access.Find(module, item) is Section { Order: 1, IsActive: true };
        var isKnown = names is ["configuration", "repository", "permission", "owner", ..];
        var isFirst = item is Section("the name of the section shown first", 1000000);
        var labels = new Dictionary<string, string>
                     {
                         { "configuration", "the settings that are read at the start" },
                         { "repository", "the list of modules" }
                     };

        Register("the module",
                 ["configuration", "repository", "permission"],
                 names);
    }

    void Register(string name, string[] keys, string[] names)
    {
    }
}
```

After:

```csharp
using System.Collections.Generic;

class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }

    public void Deconstruct(out string name, out int order)
    {
        name = Name;
        order = Order;
    }
}

class C
{
    void M(dynamic access, dynamic module, object item, string[] names)
    {
        string[] keys = [
                            "configuration",
                            "repository",
                            "permission",
                            "owner",
                            .. names
                        ];
        var isOpen = access.Find(module, item) is Section
                                               {
                                                   Order: 1,
                                                   IsActive: true
                                               };
        var isKnown = names is [
                                   "configuration",
                                   "repository",
                                   "permission",
                                   "owner",
                                   ..
                               ];
        var isFirst = item is Section(
                                         "the name of the section shown first",
                                         1000000
                                     );
        var labels = new Dictionary<string, string>
                     {
                         {
                             "configuration",
                             "the settings that are read at the start"
                         },
                         { "repository", "the list of modules" }
                     };

        Register("the module",
                 ["configuration", "repository", "permission"],
                 names);
    }

    void Register(string name, string[] keys, string[] names)
    {
    }
}
```

### 7. Formatter · a single element

Input:

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, object item, int value)
    {
        string[] names = ["the name of the configuration that is read when the tool starts"];
        string[] titles = { "the name of the configuration that is read when the tool starts" };
        string[] keys = [access.GetNameOfConfiguration(module.Name, module.Owner, value)];
        var isDefault = item is Section { Name: "the name of the configuration that is read" };
        var isKnown = item is Section { Order: 1000000 or 2000000 or 3000000 or 4000000 };
        var isFirst = access.Find(module.Name, module.Owner, 1) is Section { Order: 1 };
    }
}
```

Before (`main`):

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, object item, int value)
    {
        string[] names = ["the name of the configuration that is read when the tool starts"];
        string[] titles = { "the name of the configuration that is read when the tool starts" };
        string[] keys = [access.GetNameOfConfiguration(module.Name, module.Owner, value)];
        var isDefault = item is Section { Name: "the name of the configuration that is read" };
        var isKnown = item is Section { Order: 1000000 or 2000000 or 3000000 or 4000000 };
        var isFirst = access.Find(module.Name,
                                  module.Owner,
                                  1) is Section { Order: 1 };
    }
}
```

After:

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, object item, int value)
    {
        string[] names = ["the name of the configuration that is read when the tool starts"];
        string[] titles = { "the name of the configuration that is read when the tool starts" };
        string[] keys = [
                            access.GetNameOfConfiguration(module.Name,
                                                          module.Owner,
                                                          value)
                        ];
        var isDefault = item is Section { Name: "the name of the configuration that is read" };
        var isKnown = item is Section
                           {
                               Order: 1000000
                                      or 2000000
                                      or 3000000
                                      or 4000000
                           };
        var isFirst = access.Find(module.Name,
                                  module.Owner,
                                  1) is Section { Order: 1 };
    }
}
```

### 8. Formatter · array initializers

Input, unchanged before (`main`):

```csharp
class C
{
    void M()
    {
        string[] names = { "configuration", "repository", "permission", "owner", "user" };
        var keys = new[] { "configuration", "repository", "permission", "owner", "user" };
        int[] codes = {
                          100, 200, 300,
                          400000001, 400000002, 400000003, 400000004, 400000005, 6, 7
                      };
        int[] rows = {
                         100, 200, 300,
                         400, 500, 600
                     };
        int[,] table = { { 400000001, 400000002, 400000003 }, { 400000004, 400000005, 6 } };
    }
}
```

After:

```csharp
class C
{
    void M()
    {
        string[] names = {
                             "configuration",
                             "repository",
                             "permission",
                             "owner",
                             "user"
                         };
        var keys = new[]
                   {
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
                          6,
                          7
                      };
        int[] rows = {
                         100, 200, 300,
                         400, 500, 600
                     };
        int[,] table = {
                           { 400000001, 400000002, 400000003 },
                           { 400000004, 400000005, 6 }
                       };
    }
}
```

### 9. Formatter · tuple expressions

Input, unchanged before (`main`):

```csharp
class C
{
    object M(dynamic access, string repository, string owner, int revision)
    {
        var entry = (access.GetRepository(1), access.GetOwner(1), access.Revision);
        (repository, owner, revision) = (access.Repository, access.Owner, access.Revision);

        return (access.DisplayName, access.Find(access.Owner.Name, access.Revision), 1);
    }
}
```

After:

```csharp
class C
{
    object M(dynamic access, string repository, string owner, int revision)
    {
        var entry = (access.GetRepository(1),
                     access.GetOwner(1),
                     access.Revision);
        (repository, owner, revision) = (access.Repository,
                                         access.Owner,
                                         access.Revision);

        return (access.DisplayName,
                access.Find(access.Owner.Name, access.Revision),
                1);
    }
}
```

### 10. Formatter · base lists

Input:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IOrderCache;

interface IOrderLog;

class Service(IOrderRepository orders)
{
    object _orders = orders;
}

class CachedOrderService() : Service(null), IOrderRepository, IOrderService, IOrderCache;

interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

interface IOrderStorage : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

class LoggedOrderService(IOrderRepository orders, int size) : Service(orders), IOrderLog, IOrderCache
{
    int _size = size;
}
```

Before (`main`):

```csharp
interface IOrderRepository;

interface IOrderService;

interface IOrderCache;

interface IOrderLog;

class Service(IOrderRepository orders)
{
    object _orders = orders;
}

class CachedOrderService() : Service(null), IOrderRepository, IOrderService, IOrderCache;

interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

interface IOrderStorage : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

class LoggedOrderService(IOrderRepository orders,
                         int size)
    : Service(orders), IOrderLog, IOrderCache
{
    int _size = size;
}
```

After:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IOrderCache;

interface IOrderLog;

class Service(IOrderRepository orders)
{
    object _orders = orders;
}

class CachedOrderService() : Service(null),
                             IOrderRepository,
                             IOrderService,
                             IOrderCache;

interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

interface IOrderStorage : IOrderRepository,
                          IOrderService,
                          IOrderCache,
                          IOrderLog;

class LoggedOrderService(IOrderRepository orders,
                         int size)
    : Service(orders), IOrderLog, IOrderCache
{
    int _size = size;
}
```

### 11. Formatter · tuple types and the names of a deconstruction stay

Input:

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        var (repository, owner, revision) = LoadLatestRevisionOfTheModule("module");
    }

    (string Repository, string Owner, int Revision) Find(dynamic access, int number)
    {
        return default;
    }

    (string, string, int) LoadLatestRevisionOfTheModule(string name)
    {
        return default;
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        var (repository, owner, revision) = LoadLatestRevisionOfTheModule("module");
    }

    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                         int number)
    {
        return default;
    }

    (string, string, int) LoadLatestRevisionOfTheModule(string name)
    {
        return default;
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        var (repository, owner, revision) = LoadLatestRevisionOfTheModule("module");
    }

    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                         int number)
    {
        return default;
    }

    (string, string, int) LoadLatestRevisionOfTheModule(string name)
    {
        return default;
    }
}
```

### 12. Formatter · a condition in a `for` header and in a `when` clause

The parts of a `for` header and of a switch-expression arm share their line, and no part starts a line of its own, so an operator breaks behind the part in front of it.

Input, unchanged before (`main`):

```csharp
class C
{
    int M(dynamic text, dynamic module, object item, int position)
    {
        for (var line = text.GetLine(position); line < text.GetLine(module.End); line++)
        {
            module.Add(line);
        }

        return item switch
               {
                   string name when name.Length == module.DisplayName.Length => name.Length,
                   int number when number > module.FirstNumber && number < module.Last => 1,
                   _ => 0
               };
    }
}
```

After:

```csharp
class C
{
    int M(dynamic text, dynamic module, object item, int position)
    {
        for (var line = text.GetLine(position); line
                                                < text.GetLine(module.End); line++)
        {
            module.Add(line);
        }

        return item switch
               {
                   string name when name.Length
                                    == module.DisplayName.Length => name.Length,
                   int number when number > module.FirstNumber
                                   && number < module.Last => 1,
                   _ => 0
               };
    }
}
```

### 13. Formatter · comments and interpolated strings

As for the other break points, a comment behind the code does not count, a comment in front of an operator stays on the line above it, and nothing inside an interpolated string is wrapped.

Input, unchanged before (`main`):

```csharp
class C
{
    void M(dynamic access, dynamic module, bool isActive)
    {
        var a = module.Width + module.Height; // the border is not part of the outer size
        var b = module.Width /* outer */ + module.Height + module.Border + module.Padding;
        var c = $"The size is {module.Width + module.Height + module.Border + module.Padding}.";
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access, dynamic module, bool isActive)
    {
        var a = module.Width + module.Height; // the border is not part of the outer size
        var b = module.Width /* outer */
                + module.Height
                + module.Border
                + module.Padding;
        var c = $"The size is {module.Width + module.Height + module.Border + module.Padding}.";
    }
}
```

### 14. Code fixes

None changes its result. No code fix wraps a line because of its length (SHARED-FIX-014), and every new line break is one the formatter already keeps when an author writes it. A fix that lays out one of these constructs — such as those of RH5302 (logical expressions), RH5305 (collection expressions), RH5308 (conditional expressions), or RH5412 (a type with a base list) — therefore leaves the line breaks of the wrap as they are and adds none; formatting the document wraps a line of its result that is too long.

### 15. CLI and Playground

| Input | Before (`main`) | After |
|---|---|---|
| `reihitsu-format --check src/`, where the only thing to change in `src/A.cs` is an `&&` condition of 160 characters | `0 of 1 file(s) need formatting.`, exit code 0 | `src/A.cs` needs formatting, exit code 1 |
| `reihitsu-format --check --max-line-length 170 src/` with the same file | exit code 0 | exit code 0 |
| The Playground's "Format" on that code | the condition stays on one line | the condition is wrapped at 150 characters |

## Decisions

### The order, the forms, and authored layout — maintainer, 1.9.0 question round, questions 3 and 4, answer A each

The highest construct on the line breaks first, fully, in the columns its multi-line form already has, with an operator at the start of its line. Only a line over the limit is wrapped; an authored wrap that fits, and an authored blank line between two collection elements, is kept. Enum members are not concerned: they always stand one per line.

### A comparison with a literal — maintainer, question 1, answer B

A comparison whose right side is `null`, `true`, `false`, or a number is no break point, and the code in front of it is wrapped, as in front of `is not null`. The list is complete. A number with a sign is a number.

### Operators of one rank — maintainer, question 2, answer A

`+` and `-` break together, and so do `*`, `/`, and `%`, the shifts, `==` and `!=`, and the four relational operators; every other operator is a group of its own. A comparison with a literal is no part of such a group, since its operator never starts a line because of the length.

### Array initializers — maintainer, question 3, answer A

The whole initializer gets one element per line as soon as one of its lines is too long, the rows that fit included. A row of a multi-dimensional array is one element of the array around it.

### A single element — maintainer, question 4, answer A

A collection expression, an array initializer, or a property pattern with one element does not break by itself; what stands inside it does, and its delimiters then follow. The reason, that a single element is no reason to break, gives the same output for a list pattern, a positional pattern, and a `{ value }` element with one element.

### List patterns and positional patterns — maintainer, question 5, answer A

They break like a collection expression.

### Tuple types — maintainer, question 6, answer A

A tuple type is never broken because of its length, and neither is `var (first, second)`, as the question stated.

### No other part of a line becomes a break point

The maintainer's answers and the two issues name no other construct. The line break in front of a `when`, a part of a `for` header, a switch arm's `=>`, an `is`, or an assignment's `=` stays where the other requirements put it; only the operators, calls, and lists inside these parts are break points.

## Alternatives considered

- **Breaking `== null` in front of its operator** — rejected by the maintainer: a line with `== null` alone hardly shortens the line above it.
- **Breaking only the last run of the same operator** — rejected by the maintainer: `a + b - c` is one expression.
- **Moving only the braces of an array initializer, or breaking only the row that is too long** — rejected by the maintainer.
- **Breaking a construct around its single element** — rejected by the maintainer: it makes the element's line no shorter in a collection expression.
- **Leaving list and positional patterns long, or breaking tuple types** — rejected by the maintainer.
- **Keeping FMT-BREAK-086 for the constructs that are no break points** — rejected: a call would wait for a break that never comes.