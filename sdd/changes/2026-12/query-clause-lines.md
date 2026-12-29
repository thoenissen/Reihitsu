# Every query clause stands on its own line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-104 (new), FMT-BREAK-105 (new), FMT-BREAK-106 (new), FMT-BREAK-048 (the gap in front of a continuation's `into` and the gaps between two clauses are no longer kept as written), FMT-BREAK-099 and FMT-BREAK-100 (a query keeps a header or a tuple on several lines), FMT-BREAK-061 (a query is no longer among the constructs a join leaves on one line), FMT-INDENT-035 and FMT-SPACE-030 (which gaps reach them), FMT-BREAK-031 and FMT-BREAK-063 (the join of the `into` is named), FMT-BREAK-039, FMT-BREAK-075, FMT-BREAK-088, FMT-PIPE-024 (a code fix knows that the node it formats lies inside an interpolated string), FMT-BREAK-014, FMT-DOC-014, FMT-SPACE-010, FMT-SPACE-021, FMT-SPACE-024, RH5403-003 (examples or their text only) |
| Depends on | [The formatter wraps lines over the maximum line length at operators, conditional expressions, patterns, collections, and base lists, and lays out `for` headers and tuples whoever wrote their line breaks](wrap-remaining-constructs.md), [`orderby` clauses and the parts of a type join their line, and a comment in front of such a part is unsupported](orderby-and-type-part-joins.md) |

## What

- **Every clause of a query behind its first `from` starts its own line** (FMT-BREAK-104), whatever the length of the query, the number of its clauses, and the lines the author wrote, nested queries included. A clause is wrapped inside only when its own line is too long.
- **The `into` that continues a query stands on the line on which the `select` or `group` clause in front of it ends** (FMT-BREAK-105), and the clause behind its name starts a new line. A comment or a directive in front of the `into` keeps its line break.
- **Inside an interpolated string, the gaps between two clauses stay as written** (FMT-BREAK-106), apart from the line breaks a tuple or the header of a `for` statement joins.

A query then always spans several lines outside an interpolated string, so every construct around it that depends on that is laid out as it is today around a query an author wrote over several lines. In the header of a `for` statement and in a tuple, which join an author's line breaks, a query now stands on several lines as a switch expression does.

No diagnostic, rule page, option, exit code, or message changes.

## Why

Until now no requirement decided the gap between two clauses: the formatter kept what the author wrote, so a query without line breaks stayed on one line, and one that was too long was wrapped inside a clause, which left the later clauses behind the last operand or ordering. A clause there is easy to miss. The formatter's goal is to lay out code written without trivia by itself (`sdd/policy.md`, *Formatter completeness*), and a query is read clause by clause.

## Visible output changes

The formatter's output, in whole-document formatting, the CLI, and the Playground. The blocks show the statements of a method. The *before* is the output of today's formatter for the input. The *after* is the output the new requirements give.

### 1. A query on one line

Input:

```csharp
var a = from x in xs select x;
var b = from x in xs where x > 0 orderby x select x;
var c = from x in xs where (from y in ys where y > x select y).Any() select x;
var d = names.Select(name => from letter in name where letter > 'a' select letter).ToList();

N(from x in xs where x > 0 select x, 1);

foreach (var item in from x in xs where x > 0 select x)
{
}
```

Before: unchanged.

After:

```csharp
var a = from x in xs
        select x;
var b = from x in xs
        where x > 0
        orderby x
        select x;
var c = from x in xs
        where (from y in ys
               where y > x
               select y).Any()
        select x;
var d = names.Select(name => from letter in name
                             where letter > 'a'
                             select letter).ToList();

N(from x in xs
  where x > 0
  select x,
  1);

foreach (var item in from x in xs
                     where x > 0
                     select x)
{
}
```

### 2. A query over several lines whose clauses share a line

Input:

```csharp
var a = from x in xs
        where x > 0 select x;
var b = from x in xs where x > 0
                           && x < 9 select x;
var c = from x in xs select new Customer { Id = x };
```

Before:

```csharp
var a = from x in xs
        where x > 0 select x;
var b = from x in xs where x > 0
                           && x < 9 select x;
var c = from x in xs select new Customer
                            {
                                Id = x
                            };
```

After:

```csharp
var a = from x in xs
        where x > 0
        select x;
var b = from x in xs
        where x > 0
              && x < 9
        select x;
var c = from x in xs
        select new Customer
               {
                   Id = x
               };
```

### 3. A query on a line that is too long

With the maximum line length 80:

Input:

```csharp
var a = from customer in customers orderby customer.LastName, customer.FirstName, customer.Id select customer;
var b = from customer in customers where customer.IsActive && customer.LastName.Length > 0 && customer.Id > 0 select customer.Id;
var c = from customer in customers join other in customers on customer.LastName equals other.FirstName select other;
```

Before:

```csharp
var a = from customer in customers orderby customer.LastName,
                                           customer.FirstName,
                                           customer.Id select customer;
var b = from customer in customers where customer.IsActive
                                         && customer.LastName.Length > 0
                                         && customer.Id > 0 select customer.Id;
var c = from customer in customers join other in customers on customer.LastName equals other.FirstName select other;
```

After:

```csharp
var a = from customer in customers
        orderby customer.LastName, customer.FirstName, customer.Id
        select customer;
var b = from customer in customers
        where customer.IsActive
              && customer.LastName.Length > 0
              && customer.Id > 0
        select customer.Id;
var c = from customer in customers
        join other in customers on customer.LastName equals other.FirstName
        select other;
```

### 4. The `into` of a query continuation

Input:

```csharp
var a = from x in xs group x by x % 2 into parity where parity.Any() select parity.Key;
var b = from x in xs
        group x by x % 2

        into parity
        select parity.Key;
var c = from x in xs
        select new { Value = x, Next = x + 1 } into entry
        select entry.Next;
var d = from x in xs
        join y in ys on x equals y into matches
        select matches.Count();
```

Before:

```csharp
var a = from x in xs group x by x % 2 into parity where parity.Any() select parity.Key;
var b = from x in xs
        group x by x % 2

        into parity
        select parity.Key;
var c = from x in xs
        select new
               {
                   Value = x,
                   Next = x + 1
               } into entry
        select entry.Next;
var d = from x in xs
        join y in ys on x equals y into matches
        select matches.Count();
```

After:

```csharp
var a = from x in xs
        group x by x % 2 into parity
        where parity.Any()
        select parity.Key;
var b = from x in xs
        group x by x % 2 into parity
        select parity.Key;
var c = from x in xs
        select new
               {
                   Value = x,
                   Next = x + 1
               } into entry
        select entry.Next;
var d = from x in xs
        join y in ys on x equals y into matches
        select matches.Count();
```

With a comment or a directive in front of the `into`:

Input:

```csharp
var a = from x in xs
        select x /* c */ into y
        select y;
var b = from x in xs
        select x // c
        into y
        select y;
var c = from x in xs
        select x
#pragma warning disable CS0618
        into y
        select y;
```

Before and after: unchanged.

With the maximum line length 80:

Input:

```csharp
var a = from customer in customers
        group customer by customer.LastName.Trim().ToUpperInvariant() into initial
        select initial.Key;
```

Before and after:

```csharp
var a = from customer in customers
        group customer by customer.LastName.Trim()
                                           .ToUpperInvariant() into initial
        select initial.Key;
```

### 5. A query inside an interpolated string

Input:

```csharp
var a = $"{(from x in xs where x > 0 select x).Count()} items";
var b = $@"{(from x in xs where x > 0 select x).Count()} items";
var c = $"{(from x in xs
            where x > 0 select x).Count()} items";
var d = $"{(from x in xs
            group x by x % 2
            into y
            select y).Count()} items";
```

Before and after: unchanged.

A query around such a string changes, and a string in a tuple keeps the layout it has:

Input:

```csharp
var a = from x in xs where $"{(from y in xs select y).Count()}".Length > x select x;
var b = ($"{(from x in xs
             where x > 0 select x).Count()} items", 1);
```

Before:

```csharp
var a = from x in xs where $"{(from y in xs select y).Count()}".Length > x select x;
var b = ($"{(from x in xs where x > 0 select x).Count()} items", 1);
```

After:

```csharp
var a = from x in xs
        where $"{(from y in xs select y).Count()}".Length > x
        select x;
var b = ($"{(from x in xs where x > 0 select x).Count()} items", 1);
```

A tuple and a `for` header inside a string join the query in them, as they join everything else:

Input:

```csharp
var a = $"{(from x in xs
            where x > 0
            select x, 1)} items";
var b = $"{F(() =>
             {
                 for (var i = (from x in xs
                               select x).Count(); i < 3; i++)
                 {
                 }

                 return 1;
             })} items";
```

Before and after:

```csharp
var a = $"{(from x in xs where x > 0 select x, 1)} items";
var b = $"{F(() =>
             {
                 for (var i = (from x in xs select x).Count(); i < 3; i++)
                 {
                 }

                 return 1;
             })} items";
```

### 6. A query in a tuple and in the header of a `for` statement

Input:

```csharp
var a = (from x in xs where x > 0 select x, 1);
var b = (from x in xs

         where x > 0
               && x < 9
         select x, 1);
```

Before:

```csharp
var a = (from x in xs where x > 0 select x, 1);
var b = (from x in xs where x > 0 && x < 9 select x, 1);
```

After:

```csharp
var a = (from x in xs
         where x > 0
         select x,
         1);
var b = (from x in xs
         where x > 0 && x < 9
         select x,
         1);
```

Input:

```csharp
for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
{
}

for (var i = (from x in xs

              where x > 0
                    && x < 9 select x).Skip(1).Count(); i < 3; i++)
{
}
```

Before:

```csharp
for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
{
}

for (var i = (from x in xs where x > 0 && x < 9 select x).Skip(1).Count(); i < 3; i++)
{
}
```

After:

```csharp
for (var i = (from x in xs
              where x > 0
              select x).Count();
     i < 3;
     i++)
{
}

for (var i = (from x in xs
              where x > 0 && x < 9
              select x).Skip(1)
                       .Count();
     i < 3;
     i++)
{
}
```

### 7. Constructs around a query

These layouts follow from requirements that do not change, because the query now spans several lines: one branch per line (FMT-BREAK-018), the line breaks of a wrapped index list as written, no longer joined (FMT-BREAK-014), one element per line in a collection expression (FMT-BREAK-022), the braces of an array initializer on lines of their own with the line breaks between its elements as written (FMT-BREAK-046), one ordering per line (FMT-BREAK-075), and a block in every section of a switch in which one section holds a statement over several lines (FMT-SWITCH-001, FMT-SWITCH-003). Behind a query without parentheses in a `from` or a `join` clause, the rest of the outer clause stays on the line of the query's last clause (FMT-BREAK-048). Each of them is today's output for a query written with one clause per line.

Input:

```csharp
var c = b ? from x in xs select x : null;
IEnumerable<int>[] d = [from x in xs select x, ys];
IEnumerable<int>[] e = { from x in xs select x, ys };
var f = from x in xs orderby (from y in ys select y).Count(), x select x;
var g = from x in from y in ys select y join z in from y in ys select y on x equals z select x;

switch (k)
{
    case 1:
        k = (from x in xs select x).Count();
        break;
    default:
        k = 2;
        break;
}
```

Before:

```csharp
var c = b ? from x in xs select x : null;
IEnumerable<int>[] d = [from x in xs select x, ys];
IEnumerable<int>[] e = { from x in xs select x, ys };
var f = from x in xs orderby (from y in ys select y).Count(), x select x;
var g = from x in from y in ys select y join z in from y in ys select y on x equals z select x;

switch (k)
{
    case 1:
        k = (from x in xs select x).Count();
        break;

    default:
        k = 2;
        break;
}
```

After:

```csharp
var c = b
            ? from x in xs
              select x
            : null;
IEnumerable<int>[] d = [
                           from x in xs
                           select x,
                           ys
                       ];
IEnumerable<int>[] e = {
                           from x in xs
                           select x, ys
                       };
var f = from x in xs
        orderby (from y in ys
                 select y).Count(),
                x
        select x;
var g = from x in from y in ys
                  select y
        join z in from y in ys
                  select y on x equals z
        select x;

switch (k)
{
    case 1:
        {
            k = (from x in xs
                 select x).Count();
        }
        break;

    default:
        {
            k = 2;
        }
        break;
}
```

The indexer of `c` takes an `IEnumerable<int>` and an `int`. An element of an index list and a later declarator of a local declaration that stand on the line of the query's end stay there, behind its last clause:

Input:

```csharp
var a = c[from x in xs select x,
          1];
var b = c[from x in xs select x, 1];
IEnumerable<int> d = from x in xs select x, e = xs;
```

Before:

```csharp
var a = c[from x in xs select x, 1];
var b = c[from x in xs select x, 1];
IEnumerable<int> d = from x in xs select x, e = xs;
```

After:

```csharp
var a = c[from x in xs
          select x,
          1];
var b = c[from x in xs
          select x, 1];
IEnumerable<int> d = from x in xs
                     select x, e = xs;
```

### 8. Comments, blank lines, and directives between two clauses

Input:

```csharp
var a = from x in xs /* c */ where x > 0 select x; // d
var b = from x in xs // c
        /* d */ where x > 0 select x;
var c = from x in xs

        where x > 0 select x;
var d = from x in xs
#if DEBUG
        where x > 0
#endif
        where x < 9 select x;
```

Before: unchanged.

After:

```csharp
var a = from x in xs /* c */
        where x > 0
        select x; // d
var b = from x in xs // c
        /* d */ where x > 0
        select x;
var c = from x in xs

        where x > 0
        select x;
var d = from x in xs
#if DEBUG
        where x > 0
#endif
        where x < 9
        select x;
```

A blank line between two clauses stays, except in a gap whose line breaks a tuple or a `for` header joins, where section 6 shows it removed. They join no gap that holds a comment, a directive, or disabled text, and none in the code between the braces of a block, an initializer, or a switch expression, so there the blank line stays as well:

Input:

```csharp
var a = (from x in xs

         // c
         where x > 0 select x, 1);
var b = (new { A = from x in xs

                   where x > 0 select x }, 1);
var c = (F(() =>
           {
               return (from x in xs

                       where x > 0 select x).Count();
           }), 1);
```

Before:

```csharp
var a = (from x in xs

         // c
         where x > 0 select x,
         1);
var b = (new
         {
             A = from x in xs

                 where x > 0 select x
         },
         1);
var c = (F(() =>
           {
               return (from x in xs

                       where x > 0 select x).Count();
           }),
         1);
```

After:

```csharp
var a = (from x in xs

         // c
         where x > 0
         select x,
         1);
var b = (new
         {
             A = from x in xs

                 where x > 0
                 select x
         },
         1);
var c = (F(() =>
           {
               return (from x in xs

                       where x > 0
                       select x).Count();
           }),
         1);
```


### 9. Code fixes

A code fix that formats a whole node writes the clauses one per line inside it. The RH3202 fix on:

```csharp
class C
{
    IEnumerable<int> Get(int[] xs) => from x in xs where x > 0 select x;
}
```

Before:

```csharp
class C
{
    IEnumerable<int> Get(int[] xs)
    {
        return from x in xs where x > 0 select x;
    }
}
```

After:

```csharp
class C
{
    IEnumerable<int> Get(int[] xs)
    {
        return from x in xs
               where x > 0
               select x;
    }
}
```

The RH5111 fix on:

```csharp
class C
{
    void M(int[] xs)
    {
        IEnumerable<int> a;

        a =
            from x in xs where x > 0 select x;
    }
}
```

Before:

```csharp
class C
{
    void M(int[] xs)
    {
        IEnumerable<int> a;

        a = from x in xs where x > 0 select x;
    }
}
```

After:

```csharp
class C
{
    void M(int[] xs)
    {
        IEnumerable<int> a;

        a = from x in xs
            where x > 0
            select x;
    }
}
```

Run with the same change of the result: the fixes of RH3004, RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5201, RH5205, RH5206, RH5301, RH5302, and RH7101. The list is what was run, not a complete list for every input: every fix that formats a node holding a query follows the formatter (SHARED-FIX-007).

A fix that formats a node inside an interpolated string leaves the clauses in it as written (FMT-BREAK-106, FMT-PIPE-024), so its result does not change, such as that of the RH3004 and RH5201 fixes, and that of the RH5302 fix on:

```csharp
var a = $"{(from x in xs where x > 0 select x).Any() && b &&
    xs.Any()} items";
```

Before and after:

```csharp
var a = $"{(from x in xs where x > 0 select x).Any() && b
           && xs.Any()} items";
```

A fix that keeps the parts of its construct writes no line break between any two clauses of a part (FMT-PIPE-035): clauses that share a line, all of them or only some, still share it, so the results of the RH5102, RH5303, RH5307, RH5308, and RH5403 fixes for a query on one line do not change. It makes the joins inside a part, so the `into` of a query continuation joins there as well. The RH5101 fix on:

```csharp
N(
    from x in xs
    group x by x % 2
    into y select y, 1);
```

Before:

```csharp
N(from x in xs
  group x by x % 2
  into y select y,
  1);
```

After:

```csharp
N(from x in xs
  group x by x % 2 into y select y,
  1);
```

RH5401 and RH5419 report a property or an indexer whose `=>` or expression starts below its name, and their fixes promise a declaration on one line. A query as the expression keeps the declaration on several lines, so the fixes are withheld for it (RH5401-004, RH5419-004), as they are today for a switch expression. The diagnostic stays, and formatting the document corrects the line:

```csharp
class C
{
    private int[] _all;

    IEnumerable<int> P
        => from x in _all where x > 0 select x;
}
```

Before: the RH5401 fix gives

```csharp
class C
{
    private int[] _all;

    IEnumerable<int> P => from x in _all where x > 0 select x;
}
```

After: RH5401 reports the property, and no code fix is offered. Formatting the document gives

```csharp
class C
{
    private int[] _all;

    IEnumerable<int> P => from x in _all
                          where x > 0
                          select x;
}
```

### 10. The CLI's check

`reihitsu-format --check src/`, where the only query in `src/A.cs` stands on one line and the file is formatted otherwise:

Before: `0 of 1 file(s) need formatting.`, exit code 0.

After: `Not formatted:` with the file's path and `1 of 1 file(s) need formatting.`, exit code 1.

## Decisions

### Every query gets one clause per line — maintainer, first batch, questions 1 and 2, answer A each

One layout for every query, whatever its length and number of clauses, and also for a query over several lines whose clauses share a line. It does not depend on how the query was typed.

### The clauses break before what stands inside them — maintainer, question 3, answer A

The clauses are the outer structure of a query, and breaking between them often makes the inner wrap unnecessary.

### The `into` of a query continuation stays with the clause in front of it — maintainer, question 4, answer A

It names the result of that clause and reads like the `into` of a `join` clause. When the line is too long, the clause is wrapped inside and the `into` stays behind it.

### Nothing between two clauses is broken inside an interpolated string — maintainer, question 5, answer A

A string reads as one piece, and the output is the same for every language version. The line breaks an author wrote between clauses there stay.

### A query in a tuple or a `for` header stands on several lines — maintainer, question 6, answer B

A query is always on several lines, as a switch expression is, so the two are treated alike in the same places.

### Follow-up questions, decided by their recommendation

The maintainer decided in advance that follow-up questions of this change take the recommended option:

- **The `into` of a query continuation inside an interpolated string stays on the line it is written on.** The answer on interpolated strings keeps the line breaks between clauses there, and one rule for every gap between two clauses in a string is easier to read than one for the clauses and another for the `into`. Section 5 shows it.
- **A blank line between two clauses is removed in a gap whose line breaks a tuple or a `for` header joins, and stays everywhere else.** In a tuple or a header, that also holds behind a comment and between braces, as section 8 shows. The layout of a tuple and of a header does not follow from the line breaks an author wrote there, and the blank lines around the branches of a nested conditional expression go there as well. Section 6 shows it.
- **In a part a code fix keeps, only the join of the `into` is made.** The clause behind the continuation's name stays on the line it is written on, since the fix writes no line break into a part. Section 9 shows it with the RH5101 fix.
- **A tuple or a `for` header inside an interpolated string joins the query in it.** Neither ever keeps a line break because an author wrote it there, a string in a tuple is joined as well, and nothing changes in a string. Section 5 shows it.
- **A comment or a directive in front of the `into` of a query continuation is not declared unsupported.** It keeps the `into` on its own line, since the join is refused as every join of the phase is (FMT-BREAK-001). A comment at the end of a clause stands in a normal place, the other gaps between two clauses keep theirs, and refusing whole files would only save that one check. Section 4 shows it.

### No analyzer rule changes

RH3007 reports every query expression, and no rule reports how its clauses are laid out. The formatter may do more than the analyzers ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Alternatives considered

- **Break between clauses only when the line is too long, or when the query spans several lines** — rejected: the layout would depend on the length and on how the query was typed.
- **Wrap inside the clause that is too long and break only behind it** — rejected: it breaks the inner construct before the outer one, against the order every other construct has (FMT-BREAK-079).
- **Put the `into` of a query continuation on a line of its own** — rejected: it reads like a clause that does something, and the `into` of a `join` clause stays on its line.
- **Lay out a query inside an interpolated string as anywhere else** — rejected: the string would be broken up, and the output would differ between language versions.
- **Keep a query in a tuple or a `for` header on one line** — rejected: a switch expression there stands on several lines as well.
- **Keep the line breaks between the clauses of a query in a tuple or a `for` header inside an interpolated string** — rejected: the tuple and the header would keep an author's line breaks in a string and nowhere else.
- **Refuse every file with a comment or a directive in front of the `into` of a query continuation** — rejected: it would refuse a comment in a normal place to save one check.
- **Withhold the code fixes that format a node inside an interpolated string holding a query** — rejected: it would take away fixes that work today, and one fact about the node is enough.
- **Lay out a query that a code fix keeps as part of its construct** — rejected: a fix keeps the code its diagnostic is not about (SHARED-FIX-013).
