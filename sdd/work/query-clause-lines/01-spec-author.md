Role: spec author
Commit: 7d9d2240
Verdict: shape question

No spec, change doc, or requirement is written yet: the answers to the questions below decide whether the layout is one principle for every query or a wrap by width, and which gaps it covers.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Every input below stood in a file of its own in a fixture directory outside the repository, inside a method of a compilable class. `scripts/compile-fixture.sh`: all inputs and all outputs of `scripts/format.sh` compile, 0 errors. `scripts/format.sh`, a second time on its own output: no change.

- *Before* blocks: `scripts/format.sh` output of the input, as `main` gives it (question 3 and the last part of 4 with `--max-line-length 80`, the others with the default 150).
- *After* blocks of questions 1 to 5: `scripts/format.sh` output of the input with the line breaks written by hand, which today's phases keep; so every column and every other line break in them is what the unchanged phases give.
- *After, B* of question 6 is composed, because today's phases join these line breaks. Its columns are those of `var a = (from … ).Count()` with hand-written breaks and of a tuple and a `for` header that hold a `switch` expression, both run.

Corpus: `src/` of this repository and `thoenissen/Scruffy` hold no query expression. `serilog/serilog` holds some, all written over several lines; none stands on one line. Its one query continuation, in `test/Serilog.Expressions.Tests/Support/AsvCases.cs`, writes `select … into cols` on one line and the next clause on a new one. RH3007, enabled by default, reports every query expression.

## Output questions

Questions 1 to 3 build on each other: 1A decides 2A and 3A as well. Question 5 changes something only with 2A (so also with 1A), question 6 only with 1A.

**1 · Formatter · a query on one line that fits within the maximum line length**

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

Before (`main`): unchanged; every query stays on its line.

After, A (recommended): every query gets one clause per line, whatever its length and however few clauses it has. A nested query is laid out like any other, and a call that holds a query and a second argument gets one argument per line, as it does today for a query written over several lines.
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

After, B: unchanged; a query written on one line stays there while the line fits.

Why A: a query then has one layout that does not depend on how it was typed or how long it is, and it is the layout of every query found in the corpora checked.

**2 · Formatter · a query with some clauses on a shared line, within the maximum line length**

Input:
```csharp
var a = from x in xs
        where x > 0 select x;
var b = from x in xs where x > 0
                           && x < 9 select x;
var c = from x in xs select new Customer { Id = x };
```

Before (`main`):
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

After, A (recommended; follows from 1A): a query that spans several lines, whether at a line break between two clauses or inside one, gets one clause per line.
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

After, B (possible only with 1B): as before; the author's line breaks stay, and clauses that share a line keep sharing it.

Why A: a clause behind the end of another one is easy to miss, most of all behind a wrapped condition or a closing brace.

**3 · Formatter · a query on a line that is too long (maximum line length 80)**

The first statement is the case of the issue. In the second one, a clause is too long even on a line of its own.

Input:
```csharp
var a = from customer in customers orderby customer.LastName, customer.FirstName, customer.Id select customer;
var b = from customer in customers where customer.IsActive && customer.LastName.Length > 0 && customer.Id > 0 select customer.Id;
```

Before (`main`):
```csharp
var a = from customer in customers orderby customer.LastName,
                                           customer.FirstName,
                                           customer.Id select customer;
var b = from customer in customers where customer.IsActive
                                         && customer.LastName.Length > 0
                                         && customer.Id > 0 select customer.Id;
```

After, A (recommended; follows from 1A): every clause gets its own line first, and a clause is wrapped inside only when its own line is still too long. The orderings of `a` then fit on one line.
```csharp
var a = from customer in customers
        orderby customer.LastName, customer.FirstName, customer.Id
        select customer;
var b = from customer in customers
        where customer.IsActive
              && customer.LastName.Length > 0
              && customer.Id > 0
        select customer.Id;
```

After, B (possible only with 1B): the clause is wrapped inside as today, and only the clauses behind it start new lines.
```csharp
var a = from customer in customers orderby customer.LastName,
                                           customer.FirstName,
                                           customer.Id
        select customer;
var b = from customer in customers where customer.IsActive
                                         && customer.LastName.Length > 0
                                         && customer.Id > 0
        select customer.Id;
```

The neighbouring case, a query in an argument list that is too long:
```csharp
N(from customer in customers where customer.IsActive select customer.Id, xs.Length);
```

With 1B, the output is today's under both 3A and 3B: the arguments break first, and the query then fits.
```csharp
N(from customer in customers where customer.IsActive select customer.Id,
  xs.Length);
```

With 1A, this query gets one clause per line, as in question 1.

Why A: the clauses are the outer structure of the query, and breaking them first often makes the inner wrap unnecessary.

**4 · Formatter · the `into` that continues a query behind `group` or `select`**

The `into` of a `join` clause (`d`) is part of that clause and stays on its line under both options; it is shown as the other side of the boundary.

Input:
```csharp
var a = from x in xs
        group x by x % 2 into parity
        where parity.Any()
        select parity.Key;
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

Before (`main`), `into` stays where the author wrote it:
```csharp
var a = from x in xs
        group x by x % 2 into parity
        where parity.Any()
        select parity.Key;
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

After, A (recommended): `into` and its name stand on the line on which the `group` or `select` clause ends, and the clause behind the name starts a new line.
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

After, B: `into` starts a line of its own, like a clause.
```csharp
var a = from x in xs
        group x by x % 2
        into parity
        where parity.Any()
        select parity.Key;
var b = from x in xs
        group x by x % 2
        into parity
        select parity.Key;
var c = from x in xs
        select new
               {
                   Value = x,
                   Next = x + 1
               }
        into entry
        select entry.Next;
var d = from x in xs
        join y in ys on x equals y into matches
        select matches.Count();
```

The same on a line that is too long (maximum line length 80). Input:
```csharp
var e = from customer in customers
        group customer by customer.LastName.Trim().ToUpperInvariant() into initial
        select initial.Key;
```

After, A (as before), the clause is wrapped inside:
```csharp
var e = from customer in customers
        group customer by customer.LastName.Trim()
                                           .ToUpperInvariant() into initial
        select initial.Key;
```

After, B:
```csharp
var e = from customer in customers
        group customer by customer.LastName.Trim().ToUpperInvariant()
        into initial
        select initial.Key;
```

Why A: `into` names the result of the clause in front of it, reads like the `into` of a `join`, and is written this way in the one continuation found in the corpora.

**5 · Formatter · a query inside an interpolated string (only with 2A, which 1A includes)**

Input:
```csharp
var a = $"{(from x in xs where x > 0 select x).Count()} items";
```

Before (`main`): unchanged.

After, A (recommended): unchanged; the formatter breaks no clause inside an interpolated string, and line breaks an author wrote between clauses there stay as they are today, also where only some clauses have a line of their own.

After, B: the query is laid out as outside a string — with 1A one clause per line, as below; with 1B and 2A only a query on several lines —, as the arms of a `switch` expression in an interpolated string do today. For C# 10 and earlier, a `$"…"` string stays as in A, since a line break there does not compile.
```csharp
var a = $"{(from x in xs
            where x > 0
            select x).Count()} items";
```

Why A: a string reads as one piece, the reason already given for not wrapping one because of its length, and the output is then the same for every language version.

**6 · Formatter · a query inside a tuple or a `for` header (only with 1A)**

Input:
```csharp
var a = (from x in xs where x > 0 select x, 1);
var b = (from x in xs
         where x > 0
         select x, 1);

for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
{
}
```

Before (`main`), the line breaks in `b` are joined:
```csharp
var a = (from x in xs where x > 0 select x, 1);
var b = (from x in xs where x > 0 select x, 1);

for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
{
}
```

After, A: as before; a query in a tuple or a `for` header stands on one line. In a `for` header, it gets one clause per line only when the line of its part is still too long; in a tuple, it stays on one line whatever its length.

After, B (recommended): the query gets one clause per line here as well, and the tuple and the `for` header around it get one part per line, as they do today around a `switch` expression.
```csharp
var a = (from x in xs
         where x > 0
         select x,
         1);
var b = (from x in xs
         where x > 0
         select x,
         1);

for (var i = (from x in xs
              where x > 0
              select x).Count();
     i < 3;
     i++)
{
}
```

Why B: with 1A a query is always on several lines, as a `switch` expression is, so it is treated alike in the same places.

The list is complete as far as run: line breaks written between two clauses are joined today in a tuple and in a `for` header, and stay in every other place tried — an index, an array size, a `when` guard of a switch arm, a `case` label, and a `catch`, a constructor initializer, a property and a field initializer, a `while` condition, a conditional branch, a collection expression, a lambda, and an interpolated string.

## Internal choices

For the full draft, on these recommendations; nothing visible is in question in them, because an unchanged requirement gives the one output:

- All clause kinds are covered alike — `from` (the later ones), `join`, `let`, `where`, `orderby`, `select`, `group` — and the clause behind a continuation's name; the cause is the gap between two clauses of a query body, not a list of keywords. Alternative: name the clause kinds. A query clause has no other siblings; the gap in front of the first `from` belongs to the construct around the query and stays with its owners (`=⏎from` and `return⏎from` join today, `(⏎from` stays).
- The keywords inside a clause stay joined (FMT-BREAK-048), so a clause without a break point, such as a long `join … on … equals …`, stays long (FMT-BREAK-077).
- The orderings of an `orderby` clause that fits on its own line are joined on one line (FMT-BREAK-075, FMT-BREAK-088). The second example of FMT-BREAK-088, which shows clauses behind a wrapped call on one line, becomes stale and is updated.
- A comment between two clauses stays on the line in front of the new line break (`from x in xs /* c */⏎where …`), as in any gap the phase breaks (FMT-BREAK-077), and blank lines between two clauses stay (FMT-BREAK-030); both run with hand-written breaks.
- Clauses that start a line align under the query's `from` (FMT-INDENT-035).
- With 4A, a comment or directive in front of the continuation's `into` keeps its line break (FMT-BREAK-001). Declaring that shape unsupported would delete no special case, so it is no option under `sdd/policy.md`, *Special cases do not grow the source*.
- Code fixes: with 1A, a fix that formats a whole node writes the clauses one per line inside it; a fix that keeps the parts of its construct writes no line break into a part (FMT-PIPE-035); a fix wraps nothing because of a length (SHARED-FIX-014). The full draft names the fixes and their results.
- A change doc is required, since intended behavior changes in every combination that differs from today's output.

The issue's statement that FMT-BREAK-048 keeps a clause keyword on its neighbour's line holds only inside one clause; between two clauses, no requirement decides whether a line break is written today.

## Follow-up candidates

_None._
