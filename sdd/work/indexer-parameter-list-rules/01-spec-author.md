Role: spec author
Commit: 725c7df
Verdict: shape question

The lead's intake finding holds. Four output questions decide which specs the draft changes, so no spec or change doc is written yet.

## Facts established

Run on `main`'s code with fixtures outside the repository; every fixture compiles (`scripts/compile-fixture.sh`). "Method" is the same list written on a method.

| Shape of the list | Method, reported by | Indexer with accessors | Indexer with `=>` | `scripts/format.sh` on the indexer |
|---|---|---|---|---|
| `(` or `[` on its own line | RH5105 | nothing | RH5419 | one line |
| `)` or `]` on its own line | RH5106 | nothing | RH5419 | one line |
| comma starts a line | RH5107 | nothing | RH5419 | one line |
| first parameter below `(` or `[` | RH5108 | nothing | RH5419 | one line |
| two parameters share a line of a wrapped list | RH5109 | nothing | RH5419 | one line |
| one parameter per line, commas last | nothing | nothing | RH5419 | one line; the method keeps its lines |

- The formatter keeps an indexer's list on several lines only when it holds a comment, a directive, or disabled text, or when a parameter spans lines (FMT-BREAK-058). It then lays it out as a method's list: one parameter per line, comma last, `]` behind the last parameter. A second formatter run changed nothing.
- A comment between a parameter and the comma behind it is refused by the formatter, and RH5107 does not report that comma for a method (SHARED-JOIN-001). No question: every option below keeps that silence.
- For a method, a comment in the list keeps the diagnostic and withholds the fix; a parameter that spans lines keeps both the diagnostic and the fix.
- Corpus: no indexer declaration in `src/`, and none found in a fresh clone of `thoenissen/Scruffy` (search for `this` followed by `[`, on one line or with the line ending behind `this`). The shapes are rare in the corpus.
- The five specs name the indexer's list as a non-goal, and FMT-BREAK-011's `Why:` says none of RH5105, RH5106, RH5107 reports it. No change doc records a maintainer decision on it; [indexer-parameter-list-join](../../changes/2026-12/indexer-parameter-list-join.md) only states that the five rules do not check it.

## Changed requirements

_None yet._ With the recommended answers: RH5105-001, -003, -004; RH5106-001, -003, -004; RH5107-001, -003, -004; RH5108-001, -003, -004; RH5109-001, -003, -004; their non-goals; the `Why:` of FMT-BREAK-011; the five rule pages; one change doc.

## Examples for the tests

_None yet._

## Examples checked

- Inputs of questions 1 to 3: `scripts/compile-fixture.sh` — compile. `scripts/apply-fix.sh` with RH5105, RH5106, RH5107, RH5108, RH5109, and RH5419 — the *Before* lines are what it reported.
- Question 1's one-line result: `scripts/format.sh --force` on the input gives it for all six indexers.
- Question 3's result: compiles. It and option 2B's result for the second indexer are derived from the RH5107 fix on the same list of a method (`int b = 1 +⏎2` moved as one piece), which was run; no fix exists yet to run on an indexer.

## Output questions

Ask all four in one batch. Questions 2 to 4 apply only if question 1 is answered A or B.

**1 · RH5105 to RH5109 · the parameter list of an indexer with accessors**

RH5105 Opening parenthesis must be on declaration line; RH5106 Closing parenthesis must be on line of last argument; RH5107 Comma must be on same line as previous parameter; RH5108 Parameter list must follow declaration; RH5109 Parameters must be on same line or separate lines. The list of rules is complete.

Input:
```csharp
interface I
{
    int this[int a
             , int b] { get; set; }

    int this[long a, long b
        ] { get; set; }

    int this
        [short a, short b] { get; set; }

    int this[
        byte a, byte b] { get; set; }

    int this[uint a, uint b,
             uint c] { get; set; }

    int this[char a,
             char b] { get; set; }
}
```

Before (`main`): nothing is reported. Formatting the file puts each of the six lists on one line.

After, A (recommended): all five rules check the list, as they do for a method. The last indexer is not reported, as the same list of a method is not.
```csharp
interface I
{
    int this[int a
             {|RH5107:,|} int b] { get; set; }

    int this[long a, long b
        {|RH5106:]|} { get; set; }

    int this
        {|RH5105:[|}short a, short b] { get; set; }

    int this[
        {|RH5108:byte|} a, byte b] { get; set; }

    int this{|RH5109:[|}uint a, uint b,
             uint c] { get; set; }

    int this[char a,
             char b] { get; set; }
}
```
The fix of each rule gives the formatter's layout, which for an indexer is one line and not one parameter per line:
```csharp
interface I
{
    int this[int a, int b] { get; set; }

    int this[long a, long b] { get; set; }

    int this[short a, short b] { get; set; }

    int this[byte a, byte b] { get; set; }

    int this[uint a, uint b, uint c] { get; set; }

    int this[char a,
             char b] { get; set; }
}
```

After, B (the issue's proposal): only RH5106 and RH5107 check the list. The first two indexers are reported and fixed as in A; the other four are not reported.

After, C: not reported, as today.

After, D: none of the five rules checks the list. A new rule reports all six, the last one included, and its fix puts each on one line. It is the counterpart of RH5419 for indexers with accessors.

Why A: it is a parameter list like a method's, so the same mistake gets the same diagnostic; B would report the closing bracket but not the opening one. D is the only option that reports everything the formatter changes, at the price of a new rule.

**2 · RH5105 to RH5109 · an indexer with an expression body, which RH5419 already reports**

RH5419 Expression style get-only indexers should be single lined.

Input:
```csharp
class C
{
    int this[int a
             , int b] => a;

    int this[long a
             , long b = 1 +
                        2] => 0;
}
```

Before (`main`): RH5419 reports each whole indexer. Its fix gives `int this[int a, int b] => a;` for the first; no fix is offered for the second, whose parameter spans lines.

After, A (recommended): unchanged. The rules of question 1 check only indexers without an expression body.

After, B: both are reported twice, by RH5419 as today and by RH5107 on the comma:
```csharp
class C
{
    int this[int a
             {|RH5107:,|} int b] => a;

    int this[long a
             {|RH5107:,|} long b = 1 +
                        2] => 0;
}
```
RH5107's fix gives the same one line for the first. For the second it gives the code below, which RH5419 still reports:
```csharp
    int this[long a,
             long b = 1 +
                      2] => 0;
```

Why A: one mistake gets one diagnostic, and RH5419 already asks for the whole indexer on one line. The cost is that a user who turns RH5419 off gets no report for these lists.

**3 · RH5105 to RH5109 · a list of an indexer with accessors that the formatter keeps on several lines**

Input — a parameter that spans lines, and lists that hold a comment (which RH5035 reports today):
```csharp
interface I
{
    int this[int a
             , int b = 1 +
                       2] { get; set; }

    int this[long a
             , long b, // second
             long c] { get; set; }

    int this[short a, // first
             short b
        ] { get; set; }
}
```

Before (`main`): only the comments are reported, by RH5035. Formatting the file moves both commas and the `]` to the end of the line above and keeps one parameter per line.

After, A (recommended): reported as for a method.
```csharp
interface I
{
    int this[int a
             {|RH5107:,|} int b = 1 +
                       2] { get; set; }

    int this[long a
             {|RH5107:,|} long b, // second
             long c] { get; set; }

    int this[short a, // first
             short b
        {|RH5106:]|} { get; set; }
}
```
The fix gives the first list one parameter per line; no fix is offered for the two lists that hold a comment:
```csharp
    int this[int a,
             int b = 1 +
                     2] { get; set; }
```

After, B: not reported. The rules check only a list the formatter puts on one line.

Why A: these are the lists the formatter lays out exactly like a method's, so the same report and the same limits of the fix apply.

**4 · RH5105, RH5106 · the texts, once the rules also report a bracket**

The table is complete; the texts of RH5107, RH5108, and RH5109 name no parenthesis and stay. With answer 1B, only the two RH5106 rows apply.

| Text | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH5105 title and message | Opening parenthesis must be on declaration line | Opening parenthesis or bracket must be on declaration line | unchanged |
| RH5105 code-fix title | Move opening parenthesis | Move opening parenthesis or bracket | unchanged |
| RH5106 title and message | Closing parenthesis must be on line of last argument | Closing parenthesis or bracket must be on line of last argument | unchanged |
| RH5106 code-fix title | Move closing parenthesis | Move closing parenthesis or bracket | unchanged |

Why A: a message about a parenthesis on a `[` or `]` names a token that is not there.

Requirement IDs behind the questions, for the lead only: 1 — RH5105-001, RH5106-001, RH5107-001, RH5108-001, RH5109-001 and their non-goals, FMT-BREAK-011, FMT-BREAK-058; 2 — RH5419-001, RH5419-004; 3 — RH5105-004, RH5106-004, RH5107-003, RH5107-004, RH5108-004, RH5109-004, SHARED-DIAG-010; 4 — the resource texts, the rule pages, the package README rows, and the spec titles.

Answer 1D is escalation 5 (a new rule) and would need its own ID, title, and page, confirmed before a draft.

## Internal choices

- One change doc for all rules the answers name, since they share one cause; alternative: one per rule.

## Follow-up candidates

_None._ The list with one parameter per line and its commas last, which formatting joins and no rule reports, is decided by question 1 (option D).
