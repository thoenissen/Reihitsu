# The formatter wraps lines over the maximum line length at operators, conditional expressions, patterns, collections, and base lists, and lays out `for` headers and tuples whoever wrote their line breaks

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-089 to FMT-BREAK-101, FMT-INDENT-042 (added); FMT-BREAK-086 (retired); FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081, FMT-BREAK-082, FMT-BREAK-083, SHARED-CHAIN-002 (changed); FMT-BREAK-017, FMT-BREAK-021, FMT-BREAK-046, FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-082, FMT-PIPE-024, FMT-PIPE-042, SHARED-CHAIN-002 (changed: a construct in a `for` header that cannot stand on one line); FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-046, FMT-BREAK-087, FMT-PIPE-014 (changed: a construct on a line over the limit); FMT-BLANK-019, FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-056, FMT-BREAK-059, FMT-BREAK-063, FMT-INDENT-034, FMT-PIPE-024, FMT-PIPE-027, FMT-PIPE-042 (changed: the layout of a `for` header and a tuple); RH5308-007 (added); RH5111-004, RH5111-006 (changed: the code around the construct); the non-goals of `formatter/line-breaks.md` and `formatter/line-breaks-lists-expressions.md` |
| Depends on | [The wrap by width](wrap-by-width.md) |

## What

- **New break points.** A line longer than the maximum line length is also wrapped at a chain of binary operators (FMT-BREAK-089), a conditional expression (FMT-BREAK-091), a chain of `or` and `and` patterns (FMT-BREAK-092), a collection expression, a list, positional, or property pattern, and a `{ key, value }` element of a collection initializer (FMT-BREAK-093), an array initializer (FMT-BREAK-095), and a base list (FMT-BREAK-096). Each gets the multi-line form it has today, except that an array initializer gets one element per line. The order is the one of the other break points: the outermost first, and of two side by side the last (FMT-BREAK-079, FMT-BREAK-080). The one new exception is a `case` label, whose pattern breaks before its `when` guard (FMT-BREAK-098).
- **One line or stacked.** A construct the author broke in part is broken fully as soon as one of its lines is too long, whichever line that is, a line between the braces of a block or an initializer inside it included (FMT-BREAK-077). A method chain is such a construct (FMT-BREAK-082).
- **`for` headers are on one line or one part per line.** A header that fits stands on one line, also when the author wrapped it. A header that is too long, or one of whose parts has to span several lines, gets its initializers, its condition, and its incrementors on a line each, an empty one included, and what stands inside a part is wrapped only when the line of that part is still too long (FMT-BREAK-099, FMT-INDENT-042). An operator chain, a method chain, an array initializer, or an `or`/`and` pattern chain in a header that cannot stand on one line itself is stacked, however short its lines are.
- **Tuples stand on one line.** Nothing in a tuple or on the left side of a deconstruction is wrapped because of its length, and the line breaks an author wrote there are joined, also when the line becomes too long. A tuple that cannot stand on one line gets one element per line (FMT-BREAK-100).
- **Lines within the limit.** The layouts of `for` headers and tuples are the part of this change that also reaches them.
- **What stays no break point.** A comparison with `null`, `true`, `false`, or a number (FMT-BREAK-090), a construct with a single element (FMT-BREAK-094), a tuple type (FMT-BREAK-097), and an operator directly in an index or in the size of an array (FMT-BREAK-101). What stands inside or in front of them is wrapped.
- **Nothing is held back any more.** Until now a call inside or in front of one of these constructs stayed on its long line (FMT-BREAK-086). Every one of them is now a break point or never will be, so the requirement is retired.
- **Otherwise, nothing changes within the limit.** A wrap the author wrote on lines that fit stays outside `for` headers and tuples, and so does an array's arrangement in rows.
- **Code fixes.** They still never wrap a line because of its length (SHARED-FIX-014), but they format as the formatter does, so they join the line breaks in a `for` header or a tuple they lay out, or that holds what they lay out (FMT-PIPE-024), and give a header or a tuple that cannot stand on one line its new layout. The one fix withheld there is that of RH5308 for a conditional in parentheses that is a branch of another one (RH5308-007).
- **Documentation.** The CLI README lists the new places and the layout of the two constructs. This repository's own files are now formatted with the default maximum line length, so the instructions to pass a length to `scripts/format.sh` are gone.

No analyzer reports an over-long line, a wrapped `for` header, or a wrapped tuple, and no rule page changes.

## Why

The wrap by width covered chains, argument lists, parameter lists, and `orderby` clauses, so a line that is long because of a condition, a sum, a `? :`, a pattern, or a list of elements stayed long, and every call inside or in front of one of them stayed long with it (thoenissen/Reihitsu#2229, thoenissen/Reihitsu#2230). A wrap inside one part of a `for` header pushes the next part far to the right, so a header on several lines is split at its parts first. A tuple on several lines reads worse than a long line, so tuples leave the wrap. The formatter gives both one layout whoever wrote them.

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

The argument list around the `+` breaks first, as before. A chain the author broke at one operator breaks at all of them when one of its lines is too long, as item 18 shows for the other constructs.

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

### 9. Formatter · tuples and deconstructions stand on one line

With the maximum line length 80, no tuple is wrapped, and every wrapped one that can stand on one line is joined, however long its line becomes; so is a call inside it.

Input:

```csharp
class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public string Repository { get; set; }

    public int Revision { get; set; }
}

class Access
{
    public (string, string, int) Load()
    {
        return default;
    }

    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
    {
        return default;
    }

    public string Find(string name, string owner, int number)
    {
        return name;
    }
}

class C
{
    string _repository;
    string _owner;
    int _revision;

    object M(Access access, Module module, object item)
    {
        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
        (_repository,
         _owner,
         _revision) = access.Load();

        (string repository,
         string owner,
         int revision) = access.Load();

        var (first,
             second,
             third) = access.Load();
        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
        var other = (module.Repository,
                     access.Find(module.Name,
                                 module.Owner,
                                 1));

        return item is var (name,
                            number);
    }
}
```

Before (`main`):

```csharp
class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public string Repository { get; set; }

    public int Revision { get; set; }
}

class Access
{
    public (string, string, int) Load()
    {
        return default;
    }

    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
    {
        return default;
    }

    public string Find(string name, string owner, int number)
    {
        return name;
    }
}

class C
{
    string _repository;
    string _owner;
    int _revision;

    object M(Access access, Module module, object item)
    {
        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
        (_repository,
         _owner,
         _revision) = access.Load();

        (string repository,
         string owner,
         int revision) = access.Load();

        var (first,
            second,
            third) = access.Load();
        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
        var other = (module.Repository,
                     access.Find(module.Name,
                                 module.Owner,
                                 1));

        return item is var (name,
            number);
    }
}
```

After:

```csharp
class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public string Repository { get; set; }

    public int Revision { get; set; }
}

class Access
{
    public (string, string, int) Load()
    {
        return default;
    }

    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
    {
        return default;
    }

    public string Find(string name, string owner, int number)
    {
        return name;
    }
}

class C
{
    string _repository;
    string _owner;
    int _revision;

    object M(Access access, Module module, object item)
    {
        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
        (_repository, _owner, _revision) = access.Load();

        (string repository, string owner, int revision) = access.Load();

        var (first, second, third) = access.Load();
        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
        var other = (module.Repository, access.Find(module.Name, module.Owner, 1));

        return item is var (name, number);
    }
}
```

### 10. Formatter · a tuple that cannot stand on one line

An object initializer, a lambda's block, a nested `? :`, a string over several lines, or a comment that keeps its line break leaves the tuple on several lines, so each element gets its own. The other line breaks in it are joined, and the code between the braces is laid out as anywhere else.

Input:

```csharp
using System;

class Section
{
    public string Name { get; set; }

    public string Title { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, int width, int height)
    {
        var entry = (new Section { Name = "configuration" }, width, height);
        var title = ("""
                     The title
                     """, width);
        var size = (width, // without the border
                    height, 1);
        var area = (width, Math.Max(width,
                                    height));
        var other = (new Section
                     {
                         Name = access.GetNameOf(module.Name, module.Owner, module.Id),
                         Title = access.GetTitleOf(module.Name,
                                                   module.Owner)
                     }, Math.Max(width,
                                 height));
    }
}
```

Before (`main`):

```csharp
using System;

class Section
{
    public string Name { get; set; }

    public string Title { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, int width, int height)
    {
        var entry = (new Section
                     {
                         Name = "configuration"
                     }, width, height);
        var title = ("""
                     The title
                     """, width);
        var size = (width, // without the border
                    height, 1);
        var area = (width, Math.Max(width,
                                    height));
        var other = (new Section
                     {
                         Name = access.GetNameOf(module.Name,
                                                 module.Owner,
                                                 module.Id),
                         Title = access.GetTitleOf(module.Name,
                                                   module.Owner)
                     }, Math.Max(width,
                                 height));
    }
}
```

After:

```csharp
using System;

class Section
{
    public string Name { get; set; }

    public string Title { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, int width, int height)
    {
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
        var area = (width, Math.Max(width, height));
        var other = (new Section
                     {
                         Name = access.GetNameOf(module.Name,
                                                 module.Owner,
                                                 module.Id),
                         Title = access.GetTitleOf(module.Name,
                                                   module.Owner)
                     },
                     Math.Max(width, height));
    }
}
```

### 11. Formatter · the right side of a deconstruction

The left side stays on one line, and what stands on the right and is no tuple is laid out as in any other assignment.

Input:

```csharp
using System.Collections.Generic;

class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public int Number { get; set; }
}

class Access
{
    public (string, string) Find(string name, string owner, int number)
    {
        return default;
    }

    public List<(string, string)> FindAll(string name, string owner, int number)
    {
        return null;
    }
}

class C
{
    void M(Access access, Module module, Module parent, bool isParent)
    {
        string name;
        string owner;

        (name, owner) = access.Find(module.Name.Trim(), module.Owner.Trim(), module.Number);
        (name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
        (name, owner) = access.Find(module.Name,
                                    module.Owner,
                                    1);

        var (first, second) = access.Find(module.Name.Trim(), module.Owner, module.Number);

        foreach (var (key, value) in access.FindAll(module.Name, module.Owner, module.Number))
        {
            access.Find(name + owner, first + second + key + value, 1);
        }
    }
}
```

Before (`main`):

```csharp
using System.Collections.Generic;

class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public int Number { get; set; }
}

class Access
{
    public (string, string) Find(string name, string owner, int number)
    {
        return default;
    }

    public List<(string, string)> FindAll(string name, string owner, int number)
    {
        return null;
    }
}

class C
{
    void M(Access access, Module module, Module parent, bool isParent)
    {
        string name;
        string owner;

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

        foreach (var (key, value) in access.FindAll(module.Name,
                                                    module.Owner,
                                                    module.Number))
        {
            access.Find(name + owner, first + second + key + value, 1);
        }
    }
}
```

After:

```csharp
using System.Collections.Generic;

class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public int Number { get; set; }
}

class Access
{
    public (string, string) Find(string name, string owner, int number)
    {
        return default;
    }

    public List<(string, string)> FindAll(string name, string owner, int number)
    {
        return null;
    }
}

class C
{
    void M(Access access, Module module, Module parent, bool isParent)
    {
        string name;
        string owner;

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

        foreach (var (key, value) in access.FindAll(module.Name,
                                                    module.Owner,
                                                    module.Number))
        {
            access.Find(name + owner, first + second + key + value, 1);
        }
    }
}
```

### 12. Formatter · base lists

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

### 13. Formatter · constructs around a wrapped tuple

An argument list, an array initializer, and a conditional expression are laid out by the line the tuple becomes; a collection expression still gets one element per line, as for every line break the formatter joins inside it. A tuple type keeps its line break.

Input:

```csharp
class C
{
    void M(int width, int height, bool isWide)
    {
        Register((width,
                  height), isWide);
        (int, int)[] sizes = { (width,
                                height), (height, width) };
        (int, int)[] list = [(width,
                              height), (height, width)];
        var size = isWide ? (width,
                             height) : (height, width);
        (int Width,
         int Height) box = (width, height);
    }

    void Register((int, int) size, bool isWide)
    {
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(int width, int height, bool isWide)
    {
        Register((width,
                  height),
                 isWide);

        (int, int)[] sizes = {
                                 (width,
                                  height), (height, width)
                             };
        (int, int)[] list = [
                                (width,
                                 height),
                                (height, width)
                            ];
        var size = isWide
                       ? (width,
                          height)
                       : (height, width);
        (int Width,
         int Height) box = (width, height);
    }

    void Register((int, int) size, bool isWide)
    {
    }
}
```

After:

```csharp
class C
{
    void M(int width, int height, bool isWide)
    {
        Register((width, height), isWide);

        (int, int)[] sizes = { (width, height), (height, width) };
        (int, int)[] list = [
                                (width, height),
                                (height, width)
                            ];
        var size = isWide ? (width, height) : (height, width);
        (int Width,
         int Height) box = (width, height);
    }

    void Register((int, int) size, bool isWide)
    {
    }
}
```

### 14. Formatter · tuple types stay

Input:

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        (string Repository,
         string Owner) other = access.LoadLatestEntry(2);
    }

    (string Repository, string Owner, int Revision) Find(dynamic access, int number)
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
        (string Repository,
         string Owner) other = access.LoadLatestEntry(2);
    }

    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                         int number)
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
        (string Repository,
         string Owner) other = access.LoadLatestEntry(2);
    }

    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                         int number)
    {
        return default;
    }
}
```

### 15. Formatter · a `for` header

A header that fits stands on one line, also when the author wrapped it. A longer one gets each of its three parts on a line of its own, and what stands inside a part is wrapped only when the line of that part is still too long. The headers of `foreach` and `while` are wrapped like any other line.

Input:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var index = 0; index < module.Count
                            && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var line = text.GetLine(module.Start,
                                     0);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        for (var line = text.GetLine(module.Start, 0); line.IsActive; line = text.GetLine(line, 1))
        {
            module.Add(line);
        }

        for (var position = text.Start; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id); line.IsActive; line = line.Next)
        {
            module.Add(line);
        }

        foreach (var line in text.GetLines(module.Start, module.End, module.IsActive, 1))
        {
            module.Add(line);
        }

        while (text.IsAvailable(module.Start, module.End) && text.IsActive(module.Name, 1))
        {
            module.Clear();
        }
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var index = 0; index < module.Count
                            && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var line = text.GetLine(module.Start,
                                     0); line.IsActive; line = line.Next)
        {
            module.Add(line);
        }

        for (var line = text.GetLine(module.Start,
                                     0); line.IsActive; line = text.GetLine(line,
                                                                            1))
        {
            module.Add(line);
        }

        for (var position = text.Start; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id); line.IsActive; line = line.Next)
        {
            module.Add(line);
        }

        foreach (var line in text.GetLines(module.Start,
                                           module.End,
                                           module.IsActive,
                                           1))
        {
            module.Add(line);
        }

        while (text.IsAvailable(module.Start, module.End) && text.IsActive(module.Name, 1))
        {
            module.Clear();
        }
    }
}
```

After:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = text.GetLine(line, 1))
        {
            module.Add(line);
        }

        for (var position = text.Start;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             position++)
        {
            module.Add(position);
        }

        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        foreach (var line in text.GetLines(module.Start,
                                           module.End,
                                           module.IsActive,
                                           1))
        {
            module.Add(line);
        }

        while (text.IsAvailable(module.Start, module.End)
               && text.IsActive(module.Name, 1))
        {
            module.Clear();
        }
    }
}
```

### 16. Formatter · several initializers and incrementors in a `for` header

They stay on the line of their part. A wrap the author wrote inside a part is joined where the part fits on its line.

Input:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (int first = 0,
                 last = 9;
             first < last;
             first++,
             last--)
        {
            module.Add(first);
        }

        for (int first = text.GetStart(module.Start), last = text.GetEnd(1); first < last; first++, last--)
        {
            module.Add(first);
        }

        for (var line = text.GetLine(module.Start,
                                     0); line.IsActive; line = text.GetNextLine(line,
                                                                                module.End))
        {
            module.Add(line);
        }

        for (; module.IsActive
               && text.IsActive;)
        {
            module.Clear();
        }
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (int first = 0,
            last = 9; first < last; first++,
            last--)
        {
            module.Add(first);
        }

        for (int first = text.GetStart(module.Start), last = text.GetEnd(1); first < last; first++, last--)
        {
            module.Add(first);
        }

        for (var line = text.GetLine(module.Start,
                                     0); line.IsActive; line = text.GetNextLine(line,
                                                                                module.End))
        {
            module.Add(line);
        }

        for (; module.IsActive
               && text.IsActive;)
        {
            module.Clear();
        }
    }
}
```

After:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (int first = 0, last = 9; first < last; first++, last--)
        {
            module.Add(first);
        }

        for (int first = text.GetStart(module.Start), last = text.GetEnd(1);
             first < last;
             first++, last--)
        {
            module.Add(first);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = text.GetNextLine(line, module.End))
        {
            module.Add(line);
        }

        for (; module.IsActive && text.IsActive;)
        {
            module.Clear();
        }
    }
}
```

### 17. Formatter · a part of a `for` header that has to span several lines

A lambda with a block, an object initializer, a switch expression, a nested `? :`, a string over several lines, or a comment that keeps its line break gives every part a line of its own, however short the lines are.

Input:

```csharp
using System;

class Section
{
    public bool IsActive { get; set; }

    public bool IsKnown { get; set; }

    public Section Next { get; set; }
}

class C
{
    void M(Func<Func<Section>, Section> create, dynamic access, int count)
    {
        for (var section = create(() => { return access.Find(1); }); section.IsActive; section = section.Next)
        {
        }

        for (var section = create(() =>
                                  {
                                      return access.Find(access.Name, access.Owner, access.Id);
                                  }); section.IsActive
                                      && section.IsKnown; section = section.Next)
        {
        }

        for (var section = count > 9 ? access.First : count > 5 ? access.Last : null; section != null; section = section.Next)
        {
        }

        for (var index = 0; index < count // the last one is excluded
                            && index
                               < 100; index++)
        {
        }
    }
}
```

Before (`main`):

```csharp
using System;

class Section
{
    public bool IsActive { get; set; }

    public bool IsKnown { get; set; }

    public Section Next { get; set; }
}

class C
{
    void M(Func<Func<Section>, Section> create, dynamic access, int count)
    {
        for (var section = create(() =>
                                  {
                                      return access.Find(1);
                                  }); section.IsActive; section = section.Next)
        {
        }

        for (var section = create(() =>
                                  {
                                      return access.Find(access.Name,
                                                         access.Owner,
                                                         access.Id);
                                  }); section.IsActive
                                      && section.IsKnown; section = section.Next)
        {
        }

        for (var section = count > 9
                               ? access.First
                               : count > 5
                                   ? access.Last
                                   : null; section != null; section = section.Next)
        {
        }

        for (var index = 0; index < count // the last one is excluded
                            && index
                               < 100; index++)
        {
        }
    }
}
```

After:

```csharp
using System;

class Section
{
    public bool IsActive { get; set; }

    public bool IsKnown { get; set; }

    public Section Next { get; set; }
}

class C
{
    void M(Func<Func<Section>, Section> create, dynamic access, int count)
    {
        for (var section = create(() =>
                                  {
                                      return access.Find(1);
                                  });
             section.IsActive;
             section = section.Next)
        {
        }

        for (var section = create(() =>
                                  {
                                      return access.Find(access.Name,
                                                         access.Owner,
                                                         access.Id);
                                  });
             section.IsActive && section.IsKnown;
             section = section.Next)
        {
        }

        for (var section = count > 9
                               ? access.First
                               : count > 5
                                   ? access.Last
                                   : null;
             section != null;
             section = section.Next)
        {
        }

        for (var index = 0;
             index < count // the last one is excluded
             && index < 100;
             index++)
        {
        }
    }
}
```

### 18. Formatter · constructs the author broke in part

An operator chain, an array initializer, and a base list break fully when one of their lines is too long, also when that shortens nothing. The lines of `margin` fit, so it stays.

Input:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IStorage<TFirst, TSecond, TThird>;

class OrderStorage : IOrderRepository, IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

class C
{
    void M(dynamic access, dynamic module)
    {
        object[] values = {
                              1, 2, 3,
                              access.GetNameOf(module.Name, module.Owner, module.Priority),
                              4, 5, 6
                          };
        string[] names = {
                             "one", "two", "three",
                             "the name of the configuration that is read at the start",
                             "four", "five", "six"
                         };
        var size = module.Width + module.Height
                   + access.GetSizeOf(module.Name, module.Owner, module.Priority, 1);
        var margin = module.Left + module.Right
                     + module.Border;
    }
}
```

Before (`main`):

```csharp
interface IOrderRepository;

interface IOrderService;

interface IStorage<TFirst, TSecond, TThird>;

class OrderStorage : IOrderRepository, IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

class C
{
    void M(dynamic access, dynamic module)
    {
        object[] values = {
                              1, 2, 3,
                              access.GetNameOf(module.Name,
                                               module.Owner,
                                               module.Priority),
                              4, 5, 6
                          };
        string[] names = {
                             "one", "two", "three",
                             "the name of the configuration that is read at the start",
                             "four", "five", "six"
                         };
        var size = module.Width + module.Height
                   + access.GetSizeOf(module.Name,
                                      module.Owner,
                                      module.Priority,
                                      1);
        var margin = module.Left + module.Right
                     + module.Border;
    }
}
```

After:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IStorage<TFirst, TSecond, TThird>;

class OrderStorage : IOrderRepository,
                     IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

class C
{
    void M(dynamic access, dynamic module)
    {
        object[] values = {
                              1,
                              2,
                              3,
                              access.GetNameOf(module.Name,
                                               module.Owner,
                                               module.Priority),
                              4,
                              5,
                              6
                          };
        string[] names = {
                             "one",
                             "two",
                             "three",
                             "the name of the configuration that is read at the start",
                             "four",
                             "five",
                             "six"
                         };
        var size = module.Width
                   + module.Height
                   + access.GetSizeOf(module.Name,
                                      module.Owner,
                                      module.Priority,
                                      1);
        var margin = module.Left + module.Right
                     + module.Border;
    }
}
```

### 19. Formatter · a long line between braces

A line between the braces of a block or an initializer counts for the operator chain, the array initializer, or the base list around the braces.

Input:

```csharp
using System.Collections.Generic;
using System.Linq;

class Section
{
    public string Name { get; set; }
}

class C
{
    void M(dynamic access, Section module, int width, List<int> names)
    {
        var total = width + names.Count + names.Sum(name =>
                                                    {
                                                        return access.GetSizeOf(name, module, 1);
                                                    });
        var sum = width + names.Count + names.Sum(name =>
                                                  {
                                                      return name + 1;
                                                  });
        Section[] sections = { access.First, access.Second, new Section
                                                            {
                                                                Name = access.Find(module, 100)
                                                            } };
    }
}
```

Before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class Section
{
    public string Name { get; set; }
}

class C
{
    void M(dynamic access, Section module, int width, List<int> names)
    {
        var total = width + names.Count + names.Sum(name =>
                                                    {
                                                        return access.GetSizeOf(name,
                                                                                module,
                                                                                1);
                                                    });
        var sum = width + names.Count + names.Sum(name =>
                                                  {
                                                      return name + 1;
                                                  });
        Section[] sections = {
                                 access.First, access.Second, new Section
                                                              {
                                                                  Name = access.Find(module,
                                                                                     100)
                                                              }
                             };
    }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class Section
{
    public string Name { get; set; }
}

class C
{
    void M(dynamic access, Section module, int width, List<int> names)
    {
        var total = width
                    + names.Count
                    + names.Sum(name =>
                                {
                                    return access.GetSizeOf(name, module, 1);
                                });
        var sum = width + names.Count + names.Sum(name =>
                                                  {
                                                      return name + 1;
                                                  });
        Section[] sections = {
                                 access.First,
                                 access.Second,
                                 new Section
                                 {
                                     Name = access.Find(module, 100)
                                 }
                             };
    }
}
```

### 20. Formatter · a `case` label with a pattern and a `when` guard

The pattern breaks first, and the guard only when its own line is still too long. A pattern without a place to break leaves the guard to break, and in a switch-expression arm the guard breaks first. A section that a wrapped operator or pattern spreads over several lines gets braces, as with a wrapped call (FMT-PIPE-042, FMT-SWITCH-001).

Input:

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic access, dynamic user, dynamic module, object item)
    {
        switch (item)
        {
            case Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown:
                return 1;

            case ModuleKind.Internal or ModuleKind.Published when access.Permits(user, module):
                return 2;

            case string name when access.Permits(user, module.Name) && access.Permits(user, name):
                return 3;
        }

        return item switch
               {
                   Section { Name: "configuration", Order: 100 } when user.IsActive && user.IsKnown => 1,
                   _ => 2
               };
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

enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic access, dynamic user, dynamic module, object item)
    {
        switch (item)
        {
            case Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown:
                return 1;

            case ModuleKind.Internal or ModuleKind.Published when access.Permits(user,
                                                                                 module):
                return 2;

            case string name when access.Permits(user, module.Name) && access.Permits(user, name):
                return 3;
        }

        return item switch
               {
                   Section { Name: "configuration", Order: 100 } when user.IsActive && user.IsKnown => 1,
                   _ => 2
               };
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

enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic access, dynamic user, dynamic module, object item)
    {
        switch (item)
        {
            case Section {
                     Name: "configuration",
                     Order: 100000
                 }
                when user.IsActive && user.IsKnown:
                {
                    return 1;
                }

            case ModuleKind.Internal
                 or ModuleKind.Published
                when access.Permits(user, module):
                {
                    return 2;
                }

            case string name when access.Permits(user, module.Name)
                                  && access.Permits(user, name):
                {
                    return 3;
                }
        }

        return item switch
               {
                   Section
                   {
                       Name: "configuration",
                       Order: 100
                   } when user.IsActive
                          && user.IsKnown => 1,
                   _ => 2
               };
    }
}
```

### 21. Formatter · a condition in the `when` clause of a switch-expression arm

The parts of an arm share their line, and no part starts a line of its own, so an operator breaks behind the part in front of it.

Input, unchanged before (`main`):

```csharp
class C
{
    int M(dynamic module, object item)
    {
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
    int M(dynamic module, object item)
    {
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

### 22. Formatter · comments and interpolated strings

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

### 23. Code fixes

No code fix wraps a line because of its length (SHARED-FIX-014), and every new line break of the wrap is one the formatter already keeps when an author writes it, so a fix that lays out a wrapped construct leaves those line breaks as they are.

The new layouts of `for` headers and tuples change results. A fix lays out the code it changes as the formatter does (SHARED-FIX-007), so:

- a fix that lays out a list, an operator, a chain, a pattern, or an initializer inside a `for` header or a tuple puts it on one line, unless something in it has to span several lines. These are the fixes of RH3005, RH5101, RH5102, RH5108, RH5111, RH5112, RH5201, RH5302, RH5305, RH5306, RH5307, and RH5308;
- a fix that formats a statement or a member that holds a `for` header or a tuple gives it the layout it has without a maximum line length, so it joins a wrapped one and splits one that cannot stand on one line, such as those of RH3004, RH3202, RH3203, RH3208, RH3209, RH3210, RH5401, RH5419, and RH7101. A part that a fix keeps as written (SHARED-FIX-013) has these line breaks removed as well, like every line break the formatter joins (FMT-PIPE-035);
- a header that formatting broke because of its length is joined by such a fix, as an `orderby` clause is, and formatting the document afterwards breaks it again.

Input:

```csharp
class C
{
    void M(int first, int second, bool isActive)
    {
        var sums = (Sum(first, second,
                        3), 1);

        for (var index = 0; index < first &&
                            isActive; index++)
        {
        }
    }

    int Sum(int first, int second, int third)
    {
        return first;
    }

    int Get((int, int) pair) => Sum(1, 2, (pair.Item1,
                                           pair.Item2).Item1);
}
```

Before (`main`), the RH5102 fix on the arguments of `Sum` in `sums`, the RH5302 fix on the `&&`, and the RH3202 fix on `Get`:

```csharp
class C
{
    void M(int first, int second, bool isActive)
    {
        var sums = (Sum(first,
                        second,
                        3), 1);

        for (var index = 0; index < first
                            && isActive; index++)
        {
        }
    }

    int Sum(int first, int second, int third)
    {
        return first;
    }

    int Get((int, int) pair)
    {
        return Sum(1,
                   2,
                   (pair.Item1,
                    pair.Item2).Item1);
    }
}
```

After:

```csharp
class C
{
    void M(int first, int second, bool isActive)
    {
        var sums = (Sum(first, second, 3), 1);

        for (var index = 0; index < first && isActive; index++)
        {
        }
    }

    int Sum(int first, int second, int third)
    {
        return first;
    }

    int Get((int, int) pair)
    {
        return Sum(1, 2, (pair.Item1, pair.Item2).Item1);
    }
}
```

The RH3202 fix on a method that holds two `for` headers. The first one stands on three lines, as formatting with a maximum line length of 80 leaves it, and is joined before and after; the second one holds a lambda with a block.

Input:

```csharp
using System;

class C
{
    void M(dynamic text, Func<Func<int>, int> create) => Run(() =>
                                                             {
                                                                 for (var line = text.GetLine(text.Start, 0);
                                                                      line.IsActive;
                                                                      line = text.GetLine(line, 1))
                                                                 {
                                                                 }

                                                                 for (var index = create(() => { return 1; }); index < 9; index++)
                                                                 {
                                                                 }
                                                             });

    void Run(Action action)
    {
    }
}
```

Before (`main`):

```csharp
using System;

class C
{
    void M(dynamic text, Func<Func<int>, int> create)
    {
        Run(() =>
            {
                for (var line = text.GetLine(text.Start, 0); line.IsActive; line = text.GetLine(line, 1))
                {
                }

                for (var index = create(() =>
                                        {
                                            return 1;
                                        }); index < 9; index++)
                {
                }
            });
    }

    void Run(Action action)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M(dynamic text, Func<Func<int>, int> create)
    {
        Run(() =>
            {
                for (var line = text.GetLine(text.Start, 0); line.IsActive; line = text.GetLine(line, 1))
                {
                }

                for (var index = create(() =>
                                        {
                                            return 1;
                                        });
                     index < 9;
                     index++)
                {
                }
            });
    }

    void Run(Action action)
    {
    }
}
```

An operator chain, a method chain, an array initializer, or an `or`/`and` pattern chain in a `for` header that cannot stand on one line comes out stacked from each of these fixes that lays it out (item 29), since its layout depends on no line length.

### 24. CLI and Playground

| Input | Before (`main`) | After |
|---|---|---|
| `reihitsu-format --check src/`, where the only thing to change in `src/A.cs` is an `&&` condition of 160 characters | `0 of 1 file(s) need formatting.`, exit code 0 | `src/A.cs` needs formatting, exit code 1 |
| `reihitsu-format --check --max-line-length 170 src/` with the same file | exit code 0 | exit code 0 |
| The Playground's "Format" on that code | the condition stays on one line | the condition is wrapped at 150 characters |
| `reihitsu-format --check src/`, where the only thing to change in `src/B.cs` is a tuple with a line break between its elements | exit code 0 | `src/B.cs` needs formatting, exit code 1, whatever the maximum line length |

### 25. Formatter · a `for` header with an empty part

A header with an empty part that fits stays on one line, as in item 16. In every other one, an empty part gets a line of its own like the rest, so a `;` or the closing parenthesis can stand alone on a line.

Input:

```csharp
using System;

class C
{
    void M(dynamic text, dynamic module, dynamic access, int position)
    {
        for (; module.IsActive;)
        {
            module.Clear();
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
        {
            module.Remove(index);
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
        {
            module.Remove(position);
        }

        for (var line = access.Find(module.DisplayName, module.Id);; line = access.GetNext(line, 1))
        {
            module.Add(line);
        }
    }

    void N(dynamic module, dynamic access)
    {
        for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id);;)
        {
            module.Add(line);
        }
    }

    void O(Func<Func<int>, int> create)
    {
        for (var index = create(() => { return 1; });;)
        {
        }
    }
}
```

Before (`main`):

```csharp
using System;

class C
{
    void M(dynamic text, dynamic module, dynamic access, int position)
    {
        for (; module.IsActive;)
        {
            module.Clear();
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
        {
            module.Remove(index);
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
        {
            module.Remove(position);
        }

        for (var line = access.Find(module.DisplayName,
                                    module.Id);; line = access.GetNext(line,
                                                                       1))
        {
            module.Add(line);
        }
    }

    void N(dynamic module, dynamic access)
    {
        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id);;)
        {
            module.Add(line);
        }
    }

    void O(Func<Func<int>, int> create)
    {
        for (var index = create(() =>
                                {
                                    return 1;
                                });;)
        {
        }
    }
}
```

After:

```csharp
using System;

class C
{
    void M(dynamic text, dynamic module, dynamic access, int position)
    {
        for (; module.IsActive;)
        {
            module.Clear();
        }

        for (;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             position++)
        {
            module.Add(position);
        }

        for (var index = text.Start;
             index < module.EndPosition && access.Permits(module, index);
             )
        {
            module.Remove(index);
        }

        for (;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             )
        {
            module.Remove(position);
        }

        for (var line = access.Find(module.DisplayName, module.Id);
             ;
             line = access.GetNext(line, 1))
        {
            module.Add(line);
        }
    }

    void N(dynamic module, dynamic access)
    {
        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id);
             ;
             )
        {
            module.Add(line);
        }
    }

    void O(Func<Func<int>, int> create)
    {
        for (var index = create(() =>
                                {
                                    return 1;
                                });
             ;
             )
        {
        }
    }
}
```

### 26. Formatter · a method chain around a line that is too long

A line that is too long between the braces of a lambda's block, or in arguments on several lines, counts for the method chain around it as for an operator chain (items 18 and 19). Every line of `known` fits, so it stays.

Input:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<int> names)
    {
        var sizes = names.Where(name =>
                                {
                                    return access.GetSizeOf(name, module, module.Name, 1);
                                }).Select(name => name + 1).ToList();
        var texts = access.Load("the name of the configuration that is read at the start",
                                module.Name).Trim().ToUpper();
        var found = names.Where(name => name > 1).Select(name =>
                                                         {
                                                             return access.GetSize(name, 1);
                                                         }).ToList();
        var known = names.Where(name =>
                                {
                                    return name > 1;
                                }).Select(name => name + 1).ToList();
    }
}
```

Before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<int> names)
    {
        var sizes = names.Where(name =>
                                {
                                    return access.GetSizeOf(name,
                                                            module,
                                                            module.Name,
                                                            1);
                                }).Select(name => name + 1).ToList();
        var texts = access.Load("the name of the configuration that is read at the start",
                                module.Name).Trim().ToUpper();
        var found = names.Where(name => name > 1).Select(name =>
                                                         {
                                                             return access.GetSize(name,
                                                                                   1);
                                                         }).ToList();
        var known = names.Where(name =>
                                {
                                    return name > 1;
                                }).Select(name => name + 1).ToList();
    }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<int> names)
    {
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
        var found = names.Where(name => name > 1)
                         .Select(name =>
                                 {
                                     return access.GetSize(name, 1);
                                 })
                         .ToList();
        var known = names.Where(name =>
                                {
                                    return name > 1;
                                }).Select(name => name + 1).ToList();
    }
}
```

### 27. Formatter · operators in an index

An operator directly in an index stays, however long the line; a call in the index, and an operator in a call's argument or between braces inside it, is wrapped. An operator outside an index is wrapped, also when it has a number on its right, as in `width`.

Input:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access, int column)
    {
        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
        var found = tokens[access.Find(module.Name, module.Owner, module.Revision) - 1];
        var total = tokens[module.Count - 1] + tokens[module.Owner.Count - 1] + column;
        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner) - 1;
    }

    void N(int[] values, List<int> names, int first, int second, object item)
    {
        var chosen = values[first > 0 ? names.Count - first : names.Count - second] + second;
        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
        var sizes = new Dictionary<int, string>
                    {
                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                    };
        var largest = values[Math.Abs(names.Count + names.Capacity + values.Length + first)];
        var counted = values[Count(() => { return names.Count + names.Capacity + first + second; })];
    }

    int Count(Func<int> count)
    {
        return count();
    }
}
```

Before (`main`):

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access, int column)
    {
        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
        var found = tokens[access.Find(module.Name, module.Owner, module.Revision) - 1];
        var total = tokens[module.Count - 1] + tokens[module.Owner.Count - 1] + column;
        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner) - 1;
    }

    void N(int[] values, List<int> names, int first, int second, object item)
    {
        var chosen = values[first > 0 ? names.Count - first : names.Count - second] + second;
        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
        var sizes = new Dictionary<int, string>
                    {
                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                    };
        var largest = values[Math.Abs(names.Count + names.Capacity + values.Length + first)];
        var counted = values[Count(() =>
                                   {
                                       return names.Count + names.Capacity + first + second;
                                   })];
    }

    int Count(Func<int> count)
    {
        return count();
    }
}
```

After:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access, int column)
    {
        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
        var found = tokens[access.Find(module.Name,
                                       module.Owner,
                                       module.Revision) - 1];
        var total = tokens[module.Count - 1]
                    + tokens[module.Owner.Count - 1]
                    + column;
        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner)
                    - 1;
    }

    void N(int[] values, List<int> names, int first, int second, object item)
    {
        var chosen = values[first > 0 ? names.Count - first : names.Count - second]
                     + second;
        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
        var sizes = new Dictionary<int, string>
                    {
                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                    };
        var largest = values[Math.Abs(names.Count
                                      + names.Capacity
                                      + values.Length
                                      + first)];
        var counted = values[Count(() =>
                                   {
                                       return names.Count
                                              + names.Capacity
                                              + first
                                              + second;
                                   })];
    }

    int Count(Func<int> count)
    {
        return count();
    }
}
```

### 28. Formatter · operators in the size of an array, and a `? :` around a call in an index

An operator directly in the size of an array stays, as in an index: in `new int[…]`, with several dimensions too, in `stackalloc int[…]`, and in the size of a fixed-size buffer (`fixed byte data[…]`), whose lines are the same before and after. A call in the size, and an operator in a call's argument inside it, is wrapped. When a call inside a `? :` that stands directly in an index or a size is wrapped, the `? :` spans several lines and gets one branch per line, as anywhere else; the call was held back until now.

Input:

```csharp
using System;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access)
    {
        var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];
        var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];
        var offsets = new int[access.Find(module.Name, module.Owner, module.Revision) + 1];
        var heights = new int[access.Sum(module.PublicMembers.Count + module.Revision) + 1];
        var entry = tokens[module.IsActive ? access.Find(module.Name, module.Owner, 1) : 0];
    }

    int N(int count, int width, int height, int border)
    {
        Span<int> items = stackalloc int[count * width + count * height + border + 1];

        return items[0];
    }
}
```

Before (`main`):

```csharp
using System;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access)
    {
        var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];
        var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];
        var offsets = new int[access.Find(module.Name, module.Owner, module.Revision) + 1];
        var heights = new int[access.Sum(module.PublicMembers.Count + module.Revision) + 1];
        var entry = tokens[module.IsActive ? access.Find(module.Name, module.Owner, 1) : 0];
    }

    int N(int count, int width, int height, int border)
    {
        Span<int> items = stackalloc int[count * width + count * height + border + 1];

        return items[0];
    }
}
```

After:

```csharp
using System;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access)
    {
        var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];
        var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];
        var offsets = new int[access.Find(module.Name,
                                          module.Owner,
                                          module.Revision) + 1];
        var heights = new int[access.Sum(module.PublicMembers.Count
                                         + module.Revision) + 1];
        var entry = tokens[module.IsActive
                               ? access.Find(module.Name,
                                             module.Owner,
                                             1)
                               : 0];
    }

    int N(int count, int width, int height, int border)
    {
        Span<int> items = stackalloc int[count * width + count * height + border + 1];

        return items[0];
    }
}
```

### 29. Formatter · operator chains, method chains, arrays, and pattern chains in a `for` header that cannot stand on one line

An operator chain, a method chain, an array initializer, or an `or`/`and` pattern chain in a `for` header is stacked completely when a line break has to stay in it — code between braces, a comment that keeps a line break, a nested `? :`, or a string over several lines —, however short its lines are. A plain string over several lines that ends the construct does not stack it, since the line break stands inside its last token: `text != @"…"` keeps its line, while the `!=` in front of an interpolated string over several lines, which consists of several tokens, starts one. A conditional expression that ends with a plain string over several lines is spread as before (FMT-BREAK-018). A construct inside it that can stand on one line stays on one line. The same construct in the header of an `if`, a `while`, or a `foreach`, or in a statement, keeps the author's layout as before.

Input:

```csharp
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Owner { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Order> orders, dynamic access, dynamic module, int limit)
    {
        for (var index = 0; index < limit && orders.Skip(index).Any(order => { return access.Permits(order.Owner, module.Owner, module.Name); }); index++)
        {
        }

        for (var index = 0; index < limit && orders.Any(order => { return order.IsActive; }); index++)
        {
        }

        for (var index = 0; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++)
        {
        }
    }
}
```

Before (`main`):

```csharp
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Owner { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Order> orders, dynamic access, dynamic module, int limit)
    {
        for (var index = 0; index < limit && orders.Skip(index).Any(order =>
                                                                    {
                                                                        return access.Permits(order.Owner,
                                                                                              module.Owner,
                                                                                              module.Name);
                                                                    }); index++)
        {
        }

        for (var index = 0; index < limit && orders.Any(order =>
                                                        {
                                                            return order.IsActive;
                                                        }); index++)
        {
        }

        for (var index = 0; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++)
        {
        }
    }
}
```

After:

```csharp
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Owner { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Order> orders, dynamic access, dynamic module, int limit)
    {
        for (var index = 0;
             index < limit
             && orders.Skip(index)
                      .Any(order =>
                           {
                               return access.Permits(order.Owner,
                                                     module.Owner,
                                                     module.Name);
                           });
             index++)
        {
        }

        for (var index = 0;
             index < limit
             && orders.Any(order =>
                           {
                               return order.IsActive;
                           });
             index++)
        {
        }

        for (var index = 0;
             module.IsActive /* c */
             && access.Permits(module.Name)
             && module.IsKnown;
             index++)
        {
        }
    }
}
```

The other places in a header, and what the rule does not reach: a method chain, an array and its row, a string over two lines, and a tuple on one side; an operator chain in front of a comment, a comparison with a number, an operator directly in an index, code between the braces, and a `while` statement on the other.

Input:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, int limit)
    {
        for (var name = names.Where(item => { return item.Length > 3; }).OrderBy(item => item.Length).First(); limit > 0; limit--)
        {
        }

        for (int[,] table = { { 1, 2 }, { 3, names.Sum(item => { return item.Length; }) } }; limit > 0; limit--)
        {
        }

        for (var index = 0; index < limit; index = Math.Max(index + limit + 1, // the next one
                                                             limit))
        {
        }
    }

    void N(List<string> names, int[] values, string text, int limit)
    {
        for (var index = 0; index < limit && text != @"first
second" && index != 9; index++)
        {
        }

        for (var index = 0; names.Count(item => { return item.Length > 3 && item != text; }) > 0; index++)
        {
        }

        for (var index = 0; index < limit; index = values[index + 1 + names.Sum(item => { return item.Length; })])
        {
        }

        for (var pair = (limit + names.Sum(item => { return item.Length; }) + 1, 2); pair.Item1 > limit; limit++)
        {
        }

        while (limit > 0 && names.Any(item => { return item.Length > limit; }) && text != null)
        {
        }
    }
}
```

Before (`main`):

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, int limit)
    {
        for (var name = names.Where(item =>
                                    {
                                        return item.Length > 3;
                                    }).OrderBy(item => item.Length).First(); limit > 0; limit--)
        {
        }

        for (int[,] table = {
                                { 1, 2 },
                                {
                                    3, names.Sum(item =>
                                                 {
                                                     return item.Length;
                                                 })
                                }
                            }; limit > 0; limit--)
        {
        }

        for (var index = 0; index < limit; index = Math.Max(index + limit + 1, // the next one
                                                            limit))
        {
        }
    }

    void N(List<string> names, int[] values, string text, int limit)
    {
        for (var index = 0; index < limit && text != @"first
second" && index != 9; index++)
        {
        }

        for (var index = 0; names.Count(item =>
                                        {
                                            return item.Length > 3 && item != text;
                                        }) > 0; index++)
        {
        }

        for (var index = 0; index < limit; index = values[index + 1 + names.Sum(item =>
                                                                                {
                                                                                    return item.Length;
                                                                                })])
        {
        }

        for (var pair = (limit + names.Sum(item =>
                                           {
                                               return item.Length;
                                           }) + 1, 2); pair.Item1 > limit; limit++)
        {
        }

        while (limit > 0 && names.Any(item =>
                                      {
                                          return item.Length > limit;
                                      }) && text != null)
        {
        }
    }
}
```

After:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, int limit)
    {
        for (var name = names.Where(item =>
                                    {
                                        return item.Length > 3;
                                    })
                             .OrderBy(item => item.Length)
                             .First();
             limit > 0;
             limit--)
        {
        }

        for (int[,] table = {
                                { 1, 2 },
                                {
                                    3,
                                    names.Sum(item =>
                                              {
                                                  return item.Length;
                                              })
                                }
                            };
             limit > 0;
             limit--)
        {
        }

        for (var index = 0;
             index < limit;
             index = Math.Max(index + limit + 1, // the next one
                              limit))
        {
        }
    }

    void N(List<string> names, int[] values, string text, int limit)
    {
        for (var index = 0;
             index < limit
             && text != @"first
second"
             && index != 9;
             index++)
        {
        }

        for (var index = 0;
             names.Count(item =>
                         {
                             return item.Length > 3 && item != text;
                         }) > 0;
             index++)
        {
        }

        for (var index = 0;
             index < limit;
             index = values[index + 1 + names.Sum(item =>
                                                  {
                                                      return item.Length;
                                                  })])
        {
        }

        for (var pair = (limit
                         + names.Sum(item =>
                                     {
                                         return item.Length;
                                     })
                         + 1,
                         2);
             pair.Item1 > limit;
             limit++)
        {
        }

        while (limit > 0 && names.Any(item =>
                                      {
                                          return item.Length > limit;
                                      }) && text != null)
        {
        }
    }
}
```

A line break next to a comment that the wrap writes, or a phase because of the wrap, decides the layout as an authored one does: the `or` chain fits behind the broken argument list, so it stays on its line.

Input:

```csharp
class C
{
    void M(dynamic access, dynamic module)
    {
        for (var index = 0; access.Permits(module.DisplayName, /* the owner */ module.Owner) is 1000 or 2000 or 3; index++)
        {
        }

        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
        {
        }
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic access, dynamic module)
    {
        for (var index = 0; access.Permits(module.DisplayName, /* the owner */ module.Owner) is 1000 or 2000 or 3; index++)
        {
        }

        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
        {
        }
    }
}
```

After:

```csharp
class C
{
    void M(dynamic access, dynamic module)
    {
        for (var index = 0;
             access.Permits(module.DisplayName, /* the owner */
                            module.Owner) is 1000 or 2000 or 3;
             index++)
        {
        }

        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
        {
        }
    }
}
```

An `or` or `and` pattern chain is stacked when the line break stands inside one of its patterns. In the second header, it stands inside the last token of the chain, so the chain stays on its line; so does the chain in the `while` statement.

Input:

```csharp
class C
{
    void M(object value, int limit)
    {
        for (var index = 0; value is @"first
second" or "third" or null; index++)
        {
        }

        for (var index = 0; index < limit && value is "first" or @"second
third"; index++)
        {
        }

        while (value is @"first
second" or "third" or null)
        {
        }
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(object value, int limit)
    {
        for (var index = 0; value is @"first
second" or "third" or null; index++)
        {
        }

        for (var index = 0; index < limit && value is "first" or @"second
third"; index++)
        {
        }

        while (value is @"first
second" or "third" or null)
        {
        }
    }
}
```

After:

```csharp
class C
{
    void M(object value, int limit)
    {
        for (var index = 0;
             value is @"first
second"
                   or "third"
                   or null;
             index++)
        {
        }

        for (var index = 0;
             index < limit && value is "first" or @"second
third";
             index++)
        {
        }

        while (value is @"first
second" or "third" or null)
        {
        }
    }
}
```

The RH5111 fix joins the line breaks in the construct it lays out for every kind of construct, an assignment behind a `?.` and a lambda's parameter included (FMT-PIPE-024, RH5111-004). For these two, it now also joins the line breaks that formatting joins in an argument (FMT-BREAK-015), as it did for every other assignment.

Input:

```csharp
class Module
{
    public int Value;
}

class C
{
    void M(Module module, int limit)
    {
        for (var index = 0; index < limit; module?.Value
                                                   = Sum(index,
                                                         limit))
        {
        }

        for (var sum = (int first, int second
                                    = 1
                                      + 2) => first + second; limit > 0; limit--)
        {
        }

        var pair = (module?.Value
                    = Sum(1,
                          limit), 1);

        First(module?.Value
              = (
                  limit));
    }

    int First(int? value)
    {
        return 0;
    }

    int Sum(int first, int second)
    {
        return first + second;
    }
}
```

Before (`main`), the RH5111 fix on each reported construct:

```csharp
class Module
{
    public int Value;
}

class C
{
    void M(Module module, int limit)
    {
        for (var index = 0; index < limit; module?.Value = Sum(index,
                                                               limit))
        {
        }

        for (var sum = (int first, int second = 1
                                                + 2) => first + second; limit > 0; limit--)
        {
        }

        var pair = (module?.Value = Sum(1,
                                        limit), 1);

        First(module?.Value = (
            limit));
    }

    int First(int? value)
    {
        return 0;
    }

    int Sum(int first, int second)
    {
        return first + second;
    }
}
```

After:

```csharp
class Module
{
    public int Value;
}

class C
{
    void M(Module module, int limit)
    {
        for (var index = 0; index < limit; module?.Value = Sum(index, limit))
        {
        }

        for (var sum = (int first, int second = 1 + 2) => first + second; limit > 0; limit--)
        {
        }

        var pair = (module?.Value = Sum(1, limit), 1);

        First(module?.Value = (limit));
    }

    int First(int? value)
    {
        return 0;
    }

    int Sum(int first, int second)
    {
        return first + second;
    }
}
```

The RH5308 fix is no longer offered for a conditional in parentheses that is a branch of another one, in a `for` header or a tuple (RH5308-007); the diagnostic stays, and formatting the document corrects it. For the inner conditionals in

```csharp
class C
{
    void M(bool a, bool b, int limit, int count)
    {
        for (var index = a ? limit : (b
                                          ? count : limit); index < count; index++)
        {
        }

        var pair = (a ? limit : ((b
                                      ? count : limit)), 1);
    }
}
```

the fixes on `main`, applied together with those of the conditionals around them, gave

```csharp
class C
{
    void M(bool a, bool b, int limit, int count)
    {
        for (var index = a
                             ? limit
                             : (b
                                    ? count
                                    : limit); index < count; index++)
        {
        }

        var pair = (a
                        ? limit
                        : ((b
                                ? count
                                : limit)), 1);
    }
}
```

After, only the fixes of the conditionals around them are offered, which move the conditional in parentheses as one piece and keep its line break:

```csharp
class C
{
    void M(bool a, bool b, int limit, int count)
    {
        for (var index = a
                             ? limit
                             : (b
                                    ? count : limit); index < count; index++)
        {
        }

        var pair = (a
                        ? limit
                        : ((b
                                ? count : limit)), 1);
    }
}
```

## Decisions

### The order, the forms, and authored layout — maintainer, 1.9.0 question round, questions 3 and 4, answer A each

The highest construct on the line breaks first, fully, in the columns its multi-line form already has, with an operator at the start of its line. Only a line over the limit is wrapped; an authored wrap that fits, and an authored blank line between two collection elements, is kept, apart from a `for` header and a tuple, which later answers lay out (below). Enum members are not concerned: they always stand one per line.

### A comparison with a literal — maintainer, question 1, answer B

A comparison whose right side is `null`, `true`, `false`, or a number is no break point, and the code in front of it is wrapped, as in front of `is not null`. The list is complete.

A number with a sign (`>= -1`) is not named in the answer and follows it: the operator with a short literal alone on a line shortens the line above it as little.

### Operators of one rank — maintainer, question 2, answer A

`+` and `-` break together, and so do `*`, `/`, and `%`, the shifts, `==` and `!=`, and the four relational operators; every other operator is a group of its own. A comparison with a literal is no part of such a group, since its operator never starts a line because of the length.

### Operators in an index — maintainer, sixth batch, question 12, answer A

An operator directly in an index is never broken because of the line's length, and the line stays long; a call inside an index is still wrapped. In `tokens[tokens.Count - 1] = …`, a line break in the index would tear it apart and hardly shorten the line.

The reason gives the same output for the cases the answer does not name:

- the operators are those of every operator construct of this change: the chains of binary operators, `? :`, and `or` and `and` patterns;
- parentheses, a unary operator, or a range around the operator change nothing;
- the index of a conditional element access (`?[ ]`) and the index in an object or dictionary initializer (`[a + b] = …`) are indexes too.

What stands in a call's arguments or between braces inside the index is wrapped as anywhere else, and a collection expression is no index.

A call inside a `? :` that stands directly in an index is wrapped as well, and the `? :` around it then gets one branch per line: the answer wraps the call, and FMT-BREAK-018, which this change leaves as it is there, gives a `? :` on several lines that form.

### Operators in the size of an array — maintainer, seventh batch, question 14, answer A

An operator directly in the size of an array is never broken because of the line's length, as in an index, and a call inside the size is still wrapped. The sizes are those of `new int[…]`, `stackalloc int[…]`, and a fixed-size buffer; the list is complete. Which operators these are, when one stands directly in the size, and what a `? :` around a wrapped call gets is decided as for an index.

### An operator with a number on its right — maintainer, sixth batch, question 13, answer B

Outside an index and the size of an array, an operator with a number on its right (`… + 1`, `….Length - 1`) breaks like any other, also when it is the only one: operators are broken anyway, and a line that starts with the operator shows better what still follows. Comparisons keep their own answer (above).

### Array initializers — maintainer, question 3, answer A

The whole initializer gets one element per line as soon as one of its lines is too long, the rows that fit included. A row of a multi-dimensional array is one element of the array around it.

### A single element — maintainer, question 4, answer A

A collection expression, an array initializer, or a property pattern with one element does not break by itself; what stands inside it does, and its delimiters then follow. The reason, that a single element is no reason to break, gives the same output for a list pattern, a positional pattern, and a `{ value }` element with one element.

### List patterns and positional patterns — maintainer, question 5, answer A

They break like a collection expression.

### Tuple types — maintainer, question 6, answer A

A tuple type is never broken because of its length.

### One line or stacked — maintainer, second batch, question 1, answer B

A construct is on one line or stacked, never a mix of both. An operator chain, an array initializer, or a base list that the author broke in part is therefore broken fully as soon as any of its lines is too long, also when that shortens nothing.

### A long line between braces — maintainer, third batch, question 8, answer B

When something breaks anyway, the construct around it is stacked too: a line that is too long between the braces of a block, an initializer, or a switch expression counts as a line of the operator chain, the array initializer, or the base list around the braces.

### A method chain around a line that is too long — maintainer, fifth batch, question 11, answer A

The two decisions above hold for a member-access chain too: it is stacked as soon as one of its lines is too long, a line between the braces of a lambda's block or in arguments on several lines included, also when that shortens nothing. When every line fits, it stays as written.

### `for` headers — maintainer, second to fifth batch, a rule of the maintainer's own

The maintainer first decided that nothing in a `for` header is wrapped, and then replaced that rule. The final one:

- A header that fits on one line stands on one line, also when the author wrapped it, between its parts or inside one.
- A header that is too long gets its three parts on a line each. Only when the line of a part is still too long, what stands inside that part is wrapped, as anywhere else.
- When one part has to span several lines — a lambda with a block, an object initializer, a switch expression, a nested `? :`, a string over several lines, or a comment that forces a line break — all three parts start their own line, however short the lines are.
- In a header that does not stand on one line, an empty part gets a line of its own too (fifth batch, question 10, answer C): the second `;` stands alone on its line without a condition, and the closing parenthesis without an incrementor. A header with empty parts that fits stays on one line.
- The code between braces inside a header is wrapped as anywhere else.
- The rule holds for `for` only; the headers of `foreach`, `while`, and `if` are wrapped like any other line.

What follows from the rule and from unchanged requirements:

- An authored wrap inside a part whose line fits is joined also in a header that is too long as a whole, because only a part's line that is too long is wrapped.
- Several initializers or incrementors are one part. The comma between two declarators or two expressions is no break point anywhere else, so it is none here, and a part that is still too long is wrapped only at the constructs inside it.
- A comment in front of the first part or behind the last one that keeps its line break gives every part its own line as well, since the header cannot stand on one line.
- A code fix joins a header that formatting broke because of its length, as the maintainer decided for `orderby` clauses ([The wrap by width](wrap-by-width.md), question 12), and SHARED-FIX-014 demands it: a fix knows no maximum line length.

### Constructs in a `for` header that cannot stand on one line — maintainer, eighth batch, question 15, answer A

An operator chain, a method chain, or an array initializer in a `for` header that cannot stand on one line, because of code between braces or a comment that keeps a line break, is stacked completely, however short its lines are. The list of the three is complete, since the other constructs already behave so. `if`, `while`, `foreach`, and statements are unchanged.

Without the rule, formatting a header twice gave two layouts: the first run stacked the chain because a line between the braces was too long, and the second one joined it, because the first had wrapped that line. The answer lets only the line breaks that have to stay decide.

What follows from the answer, from the earlier ones, and from unchanged requirements:

- What decides is the line break that has to stay, not what keeps it. A nested `? :` and a string over several lines keep a header on several lines like code between braces and a comment (above), so a chain around one of them is stacked too, apart from a chain whose last token is such a string: a plain string is one token, and a line break inside the last token is not in front of it. An interpolated string consists of several tokens, so a chain that ends with one is stacked.
- Where one of the other constructs did not behave so, it now does: an `or` or `and` pattern chain is stacked also when the line break stands inside one of its patterns.
- A chain is stacked only when the line break stands inside it. An operand, a row, or an element that can stand on one line stays on one line.
- An operator directly in an index or in the size of an array and a comparison with a literal still stay on their line (questions 1, 12, and 14), since they are no break points; a chain with one call has nothing to stack. Code between braces is laid out as anywhere else.
- A tuple in a header is part of the header, so a chain in it follows the rule. A tuple in any other statement keeps its layout.
- A line break the wrap writes next to a comment, or a phase because of the wrap, stays in the next run like an authored one. The header is laid out again as soon as it is written, so both runs give the same layout.
- A code fix gives such a construct the same layout, since the rule depends on no length. The one exception is a conditional in parentheses that is a branch of another one, whose RH5308 fix is withheld (RH5308-007): the formatter spreads it because of the conditional around it, which the fix does not format, and the input is rare.

### `case` labels — maintainer, second batch, question 3, answer B

The pattern breaks before its `when` guard, as the parameter list of a primary constructor breaks before its base list. The guard breaks only when its own line is still too long.

### Tuples and deconstructions — maintainer, second batch, question 4, a rule of the maintainer's own

- A deconstruction is never on several lines, and neither is a tuple: `(_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);` stays as it is, however long.
- A tuple or a deconstruction the author wrapped is always joined onto one line, also when that line becomes too long, whether its elements are existing variables, declared variables, or the names of `var (…)`.
- No tuple breaks between its elements because of its length, wherever it stands.
- Nothing inside a tuple is wrapped because of its length, a call included.

The third batch settled its reach:

- The left side of a deconstruction stays on one line, and a right side that is no tuple is laid out as in any other assignment (question 5, answer A).
- A tuple that cannot stand on one line gets one element per line, however it was written (question 6, answer C). That is every tuple in which a line break is left after the joins, wherever the comment or the code that keeps it stands, and the names behind a `var` follow it.
- The code between the braces of a block, an object initializer, or a switch expression in a tuple is laid out as anywhere else (question 7).

This departs from the goal of thoenissen/Reihitsu#2230 that a tuple breaks one element per line. The names behind a `var` in a pattern (`is var (first, second)`) are the same names and follow the rule.

### Object initializers need no wrap

thoenissen/Reihitsu#2230 names object initializers among the lines that are never wrapped. They always stand on several lines (FMT-BREAK-021), so there is nothing to wrap, and that goal is dropped.

### Braces of a switch section

A label or a statement that the new break points spread over several lines makes its section span several lines, so the sections of the switch get braces (FMT-SWITCH-001), as with a wrapped call. FMT-PIPE-042 demands it already.

### No other part of a line becomes a break point

The maintainer's answers and the two issues name no other construct. The line break in front of a `when`, a switch arm's `=>`, an `is`, or an assignment's `=` stays where the other requirements put it; only the operators, calls, and lists inside these parts are break points.

## Alternatives considered

- **Breaking `== null` in front of its operator** — rejected by the maintainer: a line with `== null` alone hardly shortens the line above it.
- **Breaking an operator in an index or in the size of an array like any other** — rejected by the maintainer: it tears the index or the size apart and hardly shortens the line.
- **Leaving a call inside a `? :` in an index on its long line** — rejected: a call in an index is wrapped, whatever stands around it.
- **Keeping a single operator with a number on its right behind the code in front of it, as a comparison** — rejected by the maintainer: the operator at the start of a line shows what still follows.
- **Breaking only the last run of the same operator** — rejected by the maintainer: `a + b - c` is one expression.
- **Moving only the braces of an array initializer, or breaking only the row that is too long** — rejected by the maintainer.
- **Breaking a construct around its single element** — rejected by the maintainer: it makes the element's line no shorter in a collection expression.
- **Leaving list and positional patterns long, or breaking tuple types** — rejected by the maintainer.
- **Breaking only what stands on the long line of a construct the author broke in part, and keeping its other lines** — rejected by the maintainer: it leaves a mix of one line and stacked.
- **Never wrapping a `for` header** — the maintainer's first answer, replaced by them: a header that is too long is split at its parts.
- **Breaking a `for` header at its operators and calls before its parts, or keeping an authored wrap in a header that fits** — rejected by the maintainer: the parts are the outer list, and a header that fits stands on one line.
- **Joining what can be joined in a `for` header or a tuple that cannot stand on one line, and leaving the rest on the line of a closing brace, or keeping such a tuple as written** — rejected by the maintainer: one line or stacked, never a mix.
- **Keeping the operator chain or the array around a long line between braces as written** — rejected by the maintainer: the construct is on several lines anyway.
- **Leaving the calls behind a lambda's block or behind arguments on several lines on their last line when a line of the method chain is too long** — rejected by the maintainer: the chain is on one line or stacked.
- **Giving an empty part of a `for` header no line of its own, or breaking the header only between two parts with code** — rejected by the maintainer: every part gets its line.
- **Keeping an operator chain, a method chain, or an array initializer in a `for` header on the lines around the braces or the comment while its lines fit** — rejected by the maintainer (question 15, answer B): the construct is on several lines anyway, and stacked it shows its operands, calls, or elements one below the other.
- **Keeping the line breaks an earlier run wrote in a `for` header** — rejected: they cannot be told from authored ones, which are joined.
- **Laying out the right side of a deconstruction on one line, or the code between braces in a tuple or a `for` header without a wrap** — rejected by the maintainer: both are laid out as anywhere else.
- **Breaking the `when` guard of a `case` label before its pattern** — rejected by the maintainer: the `when` gets a line of its own in any case.
- **Breaking a tuple into one element per line, or only a deconstruction that declares its variables, or keeping an authored wrap in a tuple** — rejected by the maintainer: a tuple is on one line where it can stand on one.
- **Keeping FMT-BREAK-086 for the constructs that are no break points** — rejected: a call would wait for a break that never comes.