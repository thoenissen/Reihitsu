Role: spec author
Commit: 09a1be2
Verdict: shape question

Before the full draft, one shape question decides what the requirement covers: is the join a rule about the async case the issue names, or the principle that every member arrow the formatter keeps is on the declaration's line, whatever kept it. It changes visible output, so per the role file only the questions and their inputs are written here; no spec, change doc, or requirement ID is written yet.

Notes on inputs:

- The issue's only comment (under the maintainer's account) records "answer A (join)" but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer answer; question 1 below is still asked. `00-lead.md` says the same.
- The prompt carried no intended fix or verdict beyond the lane; nothing to ignore.

## Changed requirements

_None yet_ — waiting on the shape question.

## Examples for the tests

_None yet._

## Examples checked

Every "Before" below is the real output of `scripts/format.sh` on `main` (09a1be2) over a fixture directory under `/tmp/aaj/` (`probe`, `probe2`, `probe4`, `probe5`). The "After" outputs of the options are not built; each was derived from the formatter's real output for the same shape on a property, whose arrow FMT-BREAK-026 already joins:

- `probe/issue.cs`, `probe/multi.cs`: every wrap in front of or behind the `=>` of an `async` method or local function with return type alias `T` stays as written. Today a `=>` on a line of its own with the expression on the next line gets the expression indented one level further. A modifier wrap (`public⏎ async`) is already joined (FMT-BREAK-041). An argument-list wrap inside the expression is already joined (FMT-BREAK-011).
- `probe/directive.cs`, `probe/ctor.cs`: a method or constructor that keeps its expression body because a conditional group crosses the span from the arrow to the `;` (FMT-STRUCT-007) keeps the wraps around the active branch's `=>` as written.
- `probe2/prop.cs`: the same conditional-group shape on a property: the active branch's `int P =>⏎ 0` becomes `int P => 0`, and the disabled branch stays as written. A blank line in front of a property's `=>` is joined (`int Q => 2;`).
- `probe4/a.cs`, `probe5/a.cs`: behind a joined property arrow, a `??` wrap inside the expression stays on its own line, aligned one level (four columns) past the column after the `(`. The async case today keeps `=>` on its own line and the `??` wrap. The After of 1A's last neighbour uses the property's column, measured with a property name padded to the same prefix length (`probe5`).

No example was put through `scripts/compile-fixture.sh` yet; that happens on the full draft.

## Output questions

### 1 · Formatter · a wrap around the `=>` of an async method whose return type is an alias or custom task type

This is the issue's own question (thoenissen/Reihitsu#2098).

Input:
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync()
        => await T.Delay(1);

    async T StartAsync() =>
        await T.Delay(1);

    async T GoAsync()

        => await T.Delay(1);

    void M()
    {
        async T LocalAsync()
            => await T.Delay(1);
    }
}
```

Before (`main`): unchanged.

After, A (recommended) — join:
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() => await T.Delay(1);

    async T StartAsync() => await T.Delay(1);

    async T GoAsync() => await T.Delay(1);

    void M()
    {
        async T LocalAsync() => await T.Delay(1);
    }
}
```

After, B — keep as written: unchanged, as today.

Neighbour on the other side of the boundary: only the gaps directly in front of and behind the `=>` are joined. A wrap inside the expression stays, as it does for a property today.

Input:
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync()
        => await (_first
                  ?? _second);
}
```

Before (`main`):
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync()
        => await (_first
                      ?? _second);
}
```

After, A:
```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync() => await (_first
                                     ?? _second);
}
```

After, B: as Before.

Why A: every other member arrow the formatter keeps (property, indexer, accessor) is laid out on the declaration's line. An async method that keeps its arrow only because the formatter cannot see its task type should not look different from the others.

### 2 · Formatter · the same wrap on a method or constructor that keeps its arrow for another reason

This only matters if 1A is chosen. The formatter also keeps a method's, a local function's, a constructor's, a finalizer's, or an operator's expression body when converting it would split a conditional group (`#if`/`#else`) or could otherwise not be done safely. The question is whether the join applies to these arrows too, or only to the async case of question 1.

Input:
```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() =>
        0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() =>
        _x = 0
#endif
        ;
}
```

Before (`main`): unchanged. The CLI defines no `DEBUG`, so the `#else` branches are the active code and the `#if` branches are disabled text.

After, A (recommended) — every expression body the formatter keeps on a member is joined, whatever kept it:
```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() => 0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() => _x = 0
#endif
        ;
}
```

After, B — only the async case of question 1 is joined: unchanged, as today.

The disabled branches stay as written under both options; the formatter never lays out disabled text.

Comparison: in today's output, a property in exactly this shape already gets its active arrow joined (`int P => 0`).

Why A: it is one rule, "a member's arrow is on its declaration's line", with no list of the reasons a body was kept. Under B, the next reason a body is kept reopens the same question. A also lays out these members the way the same shape on a property is laid out today.

## Internal choices

- Which spec carries the join (my recommendation; the lead decides): with 1A and 2A, widen FMT-BREAK-026 from "property, indexer, accessor" to every expression-bodied member whose arrow the line-break phase sees, the method, local function, constructor, finalizer, operator, and conversion operator included. Then FMT-STRUCT-025 and FMT-STRUCT-007 need no change of their own. With 1A and 2B, add one FMT-BREAK requirement keyed on FMT-STRUCT-025. With 1B, write a clarification that the wraps stay. This is decided on the answer, in the full draft.

## Follow-up candidates

_None._
