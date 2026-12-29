# RH5110 reports the constraint clauses of a record struct

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5110-001; clarified: RH5110-003, FMT-BREAK-023 |

## What

RH5110-001 names the record struct among the declarations whose constraint clauses it reports. A `where` keyword of a record struct that shares its line with the token in front of it, or that starts a line in another column than four spaces right of the declaration's first token, is reported, as for a record class or a struct.

Every other requirement of RH5110 is stated for the declarations RH5110-001 names and now holds for a record struct as written: one diagnostic per declaration (RH5110-002), the fix and the cases in which it is withheld (RH5110-003), and no report for a declaration directly behind comment text (RH5110-006).

Clarifications that change no output:

- **RH5110-003** gains an example whose declaration is a record struct.
- **FMT-BREAK-023** no longer names the record struct among the declarations RH5110 does not report.

The formatter's output does not change. The rule page of RH5110 names no declaration kinds and does not change.

## Why

Issues thoenissen/Reihitsu#1154 and thoenissen/Reihitsu#1844 report that RH5110 is silent on `record struct R<T> where T : class;`, although it reports the same clause on `record R<T>` and on `struct S<T>`, and the formatter gives the clause a line of its own on all three (FMT-BREAK-023). The clause is the construct the rule names, and the reason to report it — constraints stay readable on lines of their own — does not depend on the kind of type, so the silence is the rule's own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). RH5110-001 did not name the record struct, so closing the gap is a behavior change.

With the record struct, RH5110-001 names every declaration that can own a constraint clause.

## Visible output changes

The outputs before were checked on `main`. A diagnostic is shown as the reported span.

### 1. A clause on the line of the record struct is reported and fixed

```csharp
// input
record struct R<T> where T : class;

readonly record struct S<T, U>(T First, U Second) where T : class where U : struct
{
    public bool Has => First != null;
}
```

Before: not reported.

```csharp
// after: reported
record struct R<T> {|RH5110:where|} T : class;

readonly record struct S<T, U>(T First, U Second) {|RH5110:where|} T : class where U : struct
{
    public bool Has => First != null;
}
```

```csharp
// after: the code fix
record struct R<T>
    where T : class;

readonly record struct S<T, U>(T First, U Second)
    where T : class
    where U : struct
{
    public bool Has => First != null;
}
```

### 2. A clause that starts its line in another column is reported and fixed

```csharp
// input
record struct S<T>(T Value)
where T : struct
{
    public bool Has => true;
}
```

Before: not reported.

```csharp
// after: reported
record struct S<T>(T Value)
{|RH5110:where|} T : struct
{
    public bool Has => true;
}
```

```csharp
// after: the code fix
record struct S<T>(T Value)
    where T : struct
{
    public bool Has => true;
}
```

### 3. A clause whose line also holds the opening brace is reported without a code fix

```csharp
// input
record struct E<T> where T : class {
    public bool Has => true;
}
```

Before: not reported.

```csharp
// after: reported, no code fix is offered
record struct E<T> {|RH5110:where|} T : class {
    public bool Has => true;
}
```

This is what RH5110 does for a record class and a struct (RH5110-003).

### Unchanged neighbours

Neither declaration is reported, before or after: the clause of the first starts its own line in the right column, and the second stands directly behind comment text (RH5110-006).

```csharp
record struct Q<T>
    where T : class;

/* c */ record struct D<T> where T : class;
```

## Decisions

### The clause's column counts as well as its line

The issues show only a clause on the header line. RH5110-001 decides line and column together for every declaration it names, and the formatter moves a misindented clause of a record struct too (FMT-INDENT-017), so a record struct gets both conditions instead of a special case.

### The record struct gets no requirement of its own

It is one more declaration under the same decision with the same reason, so RH5110-001 names it; a separate requirement would restate RH5110-001.

## Alternatives considered

- **Leave the record struct unreported** — rejected: the rule would stay silent on one kind of type for no reason a reader could see, while formatting the document changes the code.
- **A new rule for record structs** — rejected: the construct is the constraint clause, which RH5110 already names; a new rule is for a construct the rule does not name (P11).
