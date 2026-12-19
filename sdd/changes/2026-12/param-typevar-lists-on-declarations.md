# A `param:` or `typevar:` list on a declaration is laid out like every other list

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-027 (changed: a `param:` or `typevar:` list on a declaration starts its own line; the placement the requirement left unspecified is decided), FMT-BREAK-032 (changed: in an accessor list over several lines such a list is split and not merged), FMT-STRUCT-028 (changed: such a list on a declaration is split), FMT-STRUCT-029 (changed: such lists on a declaration are not merged), SHARED-ATTR-028 (new: no attribute-target rule checks such a list on an owner that is neither a parameter nor a type parameter), RH5523-001, RH5524-001, RH5529-001 (changed: such a list is not reported), FMT-BREAK-024 (example only), FMT-BREAK-068 (pointer only), FMT-PIPE-034 (example only), SHARED-ATTR-015 (pointer only) |
| Depends on | [Attribute lists are split and merged by the structural transforms](../2026-11/attribute-list-structural.md) |

## What

**Placement** (FMT-BREAK-027). On a type, a delegate, a member, an enum member, a local function, and an accessor in an accessor list laid out over several lines, a list whose specifier is `param:` or `typevar:` starts its own line like every other list, and the declaration starts its own line behind it. Before, such a list stayed on the line of the token behind it, and the requirement left that placement unspecified. Which of the two placements a list gets is decided by the node it is attached to: a parameter's and a type parameter's lists stay on their line whatever their specifier, and so do a lambda's own lists (unchanged).

**Shape** (FMT-STRUCT-028, FMT-STRUCT-029). On those declarations, a `param:` or `typevar:` list with several attributes is split into one list per attribute, and two such lists of one target are not merged, like every other list of a declaration. Before, they kept the parameter shape on every owner: never split, and merged by target. The lists of a parameter, a type parameter, and a lambda are still merged by target and never split.

**Accessors** (FMT-BREAK-032). In an accessor list the line-break phase lays out over several lines, a `param:` or `typevar:` list of an accessor is split and not merged, like every other accessor list there, and starts its own line (FMT-BREAK-027). In an accessor list that stays on the declaration's line, nothing changes: every list stays on that line and the lists of one target are merged, whatever the target.

**Rules** (SHARED-ATTR-028, RH5523-001, RH5524-001, RH5529-001). No rule of `shared/attribute-targets.md` reports a `param:` or `typevar:` list attached to a node that is neither a parameter nor a type parameter. Before, RH5523 and RH5524 reported a `param:` list on such an owner and RH5529 a `typevar:` list, and asked for the parameter shape there. The rules of the owner's own targets did not check such a list before and do not now, because it names none of their targets.

## Why

The maintainer decided that on a declaration the target an attribute list names does not matter for its layout: a `param:`, `typevar:`, or `return:` list is laid out like a list without a specifier, one attribute per list, each list on its own line. The earlier rule kept a `param:` or `typevar:` list in the parameter shape wherever it was written (decided in the change this one depends on, under *A `param:` or `typevar:` list keeps the parameter shape on every owner*), so a declaration's lists were laid out by two rules, and a list of another target behind such a list did not start its own line. One rule now covers every list of a declaration, decided by the node the list is attached to.

The rules follow the formatter: RH5523, RH5524, and RH5529 ask for the parameter shape, which the formatter now takes back on such an owner (SHARED-DIAG-010), so they check only the lists of a parameter or a type parameter.

## Visible output changes

The inputs compile (a `param:` or `typevar:` list on a method, a type, a delegate, an enum member, or a finalizer draws compiler warning CS0657; it is still formatted). Each output was checked with `scripts/format.sh` or `scripts/apply-fix.sh` today; each output after the change was checked against today's output for the same input with `return:` in place of every `param:` and `typevar:` list of a non-parameter owner, which today's formatter already lays out this way.

### 1 · Formatter — placement on declarations (FMT-BREAK-027)

```csharp
// input
[typevar: A] class D<T>;

[param: A] delegate void E(int x);

enum G
{
    [param: A] X
}

class C
{
    [param: A] [return: R] void M([param: B]
        int a)
    {
        [param: A] void L()
        {
        }
    }

    [param: A] [B] void U()
    {
    }

    [B] [param: A] ~C()
    {
    }
}
```

```csharp
// before
[typevar: A] class D<T>;

[param: A] delegate void E(int x);

enum G
{
    [param: A] X
}

class C
{
    [param: A] [return: R]
    void M([param: B] int a)
    {
        [param: A] void L()
        {
        }
    }

    [param: A] [B]
    void U()
    {
    }

    [B]
    [param: A] ~C()
    {
    }
}
```

```csharp
// after
[typevar: A]
class D<T>;

[param: A]
delegate void E(int x);

enum G
{
    [param: A]
    X
}

class C
{
    [param: A]
    [return: R]
    void M([param: B] int a)
    {
        [param: A]
        void L()
        {
        }
    }

    [param: A]
    [B]
    void U()
    {
    }

    [B]
    [param: A]
    ~C()
    {
    }
}
```

### 2 · Formatter — shape on declarations (FMT-STRUCT-028, FMT-STRUCT-029)

```csharp
// input
class C
{
    [param: A, B] [typevar: F, A] void M<T>([param: A, B] int a) { }

    [param: A,
        B] void N() { }

    [param: A] [param: B] [typevar: F] [typevar: A] void O<T>([param: A] [param: B] int a) { }
}
```

```csharp
// before
class C
{
    [param: A, B] [typevar: F, A] void M<T>([param: A, B] int a)
    {
    }

    [param: A,
            B] void N()
    {
    }

    [param: A, B] [typevar: F, A] void O<T>([param: A, B] int a)
    {
    }
}
```

```csharp
// after
class C
{
    [param: A]
    [param: B]
    [typevar: F]
    [typevar: A]
    void M<T>([param: A, B] int a)
    {
    }

    [param: A]
    [param: B]
    void N()
    {
    }

    [param: A]
    [param: B]
    [typevar: F]
    [typevar: A]
    void O<T>([param: A, B] int a)
    {
    }
}
```

### 3 · Formatter — accessors (FMT-BREAK-032, FMT-BREAK-027)

`P` and `R` stay on the declaration's line and do not change.

```csharp
// input
class C
{
    private int _v;

    int P { get; [param: A] [param: B] set; }

    int R { get; [param: A, B] set; }

    int Q
    {
        get => _v;
        [param: A] set => _v = value;
    }

    int S
    {
        get => _v;
        [param: A] [param: B, F] set => _v = value;
    }

    int U { get; [param: A]
        set; }

    int V { get; [param: A]
        [param: B] set; }
}
```

```csharp
// before
class C
{
    private int _v;

    int P { get; [param: A, B] set; }

    int R { get; [param: A, B] set; }

    int Q
    {
        get => _v;
        [param: A] set => _v = value;
    }

    int S
    {
        get => _v;
        [param: A, B, F] set => _v = value;
    }

    int U
    {
        get;
        [param: A] set;
    }

    int V
    {
        get;
        [param: A, B] set;
    }
}
```

```csharp
// after
class C
{
    private int _v;

    int P { get; [param: A, B] set; }

    int R { get; [param: A, B] set; }

    int Q
    {
        get => _v;
        [param: A]
        set => _v = value;
    }

    int S
    {
        get => _v;
        [param: A]
        [param: B]
        [param: F]
        set => _v = value;
    }

    int U
    {
        get;
        [param: A]
        set;
    }

    int V
    {
        get;
        [param: A]
        [param: B]
        set;
    }
}
```

### 4 · RH5523 · Parameter attributes must stay inline, RH5524 · Parameter attributes must use merged attribute lists, RH5529 · Generic parameter attributes must use merged attribute lists

```csharp
// input
[typevar: A]
[typevar: B]
class D<T>;

class C
{
    [param: A]
    [param: B]
    void M<[typevar: A] [typevar: B] T>([param: A]
        int a, [param: A] [param: B] int b)
    {
    }

    int P
    {
        get;
        [param: A]
        [param: B]
        set;
    }
}
```

Before: RH5523 reports `[param: A]` and `[param: B]` on `M`, the parameter `a`'s `[param: A]`, and `[param: A]` and `[param: B]` on the setter; RH5524 reports `[param: B]` on `M`, `b`'s `[param: B]`, and `[param: B]` on the setter; RH5529 reports `[typevar: B]` on `D`, and the type parameter `T`'s `[typevar: B]`. Each code fix is offered for its diagnostic: RH5523's joins `[param: A]⏎void M(int a)` into `[param: A] void M(int a)`, and RH5524's merges the setter's lists into `[param: A, B] set;`.

After: only the lists of a parameter and a type parameter are reported — RH5523 the parameter `a`'s `[param: A]`, RH5524 `b`'s `[param: B]`, RH5529 `T`'s `[typevar: B]` —, and no fix is offered on the lists of `D`, `M`, or the setter.

### 5 · Code fixes that format the declaration

The code fixes that format a declaration with its attribute lists show the formatter's new layout; their own requirements do not change. Checked with `scripts/apply-fix.sh`:

- RH5412 · Empty classes should use semicolon declarations, and the other empty-type rules that share its code-fix base — RH5413, RH5414, RH5415, RH5416, RH5418 (RH5413 checked as well):

  ```csharp
  // input
  [typevar: A] [typevar: B]
  class D<T>
  {
  }
  ```

  ```csharp
  // before
  [typevar: A, B] class D<T>;
  ```

  ```csharp
  // after
  [typevar: A]
  [typevar: B]
  class D<T>;
  ```

- RH5417 · Function and accessor body braces must not share a line:

  ```csharp
  // input
  int P
  {
      get { return _v; }
      [param: A]
      set { _v = value; }
  }
  ```

  ```csharp
  // before
  int P
  {
      get
      {
          return _v;
      }
      [param: A] set
      {
          _v = value;
      }
  }
  ```

  ```csharp
  // after
  int P
  {
      get
      {
          return _v;
      }
      [param: A]
      set
      {
          _v = value;
      }
  }
  ```

- RH7101 · Do not combine fields:

  ```csharp
  // input
  [param: A] [param: B]
  int _a, _b;
  ```

  ```csharp
  // before
  [param: A, B] int _a;
  [param: A, B] int _b;
  ```

  ```csharp
  // after
  [param: A]
  [param: B]
  int _a;
  [param: A]
  [param: B]
  int _b;
  ```

The fixes of RH3202, RH3203, RH3207, RH3208, RH5110, and RH5404 were run on a declaration with `param:` or `typevar:` lists and leave its attribute lists as written, before and after.

## Decisions

### The node a list is attached to decides its layout, not its target

The maintainer answered four output questions as recommended, with the reason that the target of an attribute list does not matter: on a declaration, a `param:` or `typevar:` list starts its own line and the declaration starts its own line behind its last list (1A); such a list with several attributes is split into one attribute per list (2A); in an accessor list over several lines such a list starts its own line and is split, while in an accessor list on the declaration's line every list stays on that line and the lists of one target are merged, as for every target (3A); RH5523 and RH5524 check only lists attached to a parameter, so a `param:` list on a method, a type, an accessor, or another owner is not reported by them (4A).

### RH5529 follows the same answer

RH5529 asks for the type-parameter shape as RH5524 asks for the parameter shape. Reporting a `typevar:` list on a type or a method would ask for a merge the formatter takes back under answer 2A, so the answer's reason gives one output: RH5529 checks only the lists of a type parameter.

### One shared requirement states the exemption

SHARED-ATTR-028 states once, for every rule of `shared/attribute-targets.md`, that such a list is not checked, as SHARED-ATTR-027 does for a lambda's own lists, and RH5523-001, RH5524-001, and RH5529-001 reference it. It also holds the rules of the owner's own targets to today's behavior, so the list is not reported by a rule that the formatter's layout does not ask for.

## Alternatives considered

- **Keep the list on the line of the token behind it, never split, merged by target** — today's output, which the first draft of this work wrote down; rejected by the maintainer.
- **Place the list on its own line but keep merging lists of one target** — rejected by answer 2A: a declaration's list gets one attribute, whatever its target.
- **Let the rule of the owner's target, such as RH5513 for a method, check a `param:` or `typevar:` list** — not asked for by either issue; it would add diagnostics, which is a new rule or a change of that rule, and is left to a change of its own.
