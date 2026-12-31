Role: skeptic
Commit: a3b3a2a6
Verdict: output question

The change is worth making and the three rules fit P11. Two parts of the draft do not hold as written: RH5120-005 leaves the issue's own input without a fix in an order users will hit, and both new fixes can take away the fix of another rule. Three output questions; question 1 replaces question 1 of `02-spec-author.md`. Question 2 of `02-spec-author.md` stands as written.

How results were obtained: `scripts/apply-fix.sh` and `scripts/format.sh` on `main`'s code where marked `main`; everything about RH5120, RH5121, and the wider RH5403 in a throwaway prototype of the draft, in a clone under `/tmp` (deleted). It shows what the drafted rules produce together; it is no implementation to copy. `A → B` means that Fix All of A ran to its end, then that of B. LF results; the prototype's CRLF arms had the same status.

## Premise

Real, and reached by the analyzers and their code fixes in any document.

- `main`: `while (b) if (x) { } else if (y) { M(b, y, x); }` is reported only by RH5403, once (intake check, `00-lead.md`; not repeated by me).
- The formatter moves every shape the rules report, so SHARED-DIAG-010 is kept. `scripts/format.sh`, second pass unchanged: `} /* x */ else` gives `} /* x */` ⏎ `else`; `while (a) { /* wait */ }` gives `{ /* wait */` ⏎ `}`; `while (a) /* x */ N(…#if…)`, which gets no braces, gives the call its own line; a `do` with an `#if` in its condition is braced.
- No corpus hit: the prototype reports nothing for RH5120, RH5121, and the new RH5403 cases in the 1112 files of `src/`. `thoenissen/Scruffy` was not run.

Three claims of the draft are wrong or incomplete:

1. **Change doc, item 7, and RH5120-005, `Why:`** — "any order" holds for the three rules, not once RH5204 runs. RH5204 reports exactly what the RH5403 fix writes (the issue says so). Issue input, RH5403 → RH5204 → RH5120: the last one is `no-fix-offered`, and stays so:

   ```csharp
   while (b) if (x)
       {
       }
       else if (y)
       {
           M(b, y, x);
       }
   ```

   Here every later line already stands in its final column and no rule reports it. So the class is not rare for the reason the draft gives ("one whose later lines another layout rule reports"): it is what RH5204 leaves behind. The same happens with `while (a) if (c > 0) { c--; }`.
2. **Today's output of the RH5403 fix** (`FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` pins it) gets no RH5120 fix either:

   ```csharp
   while (b) if (x) { } else if (y)
   {
       M(b, y, x);
   }
   ```
3. **RH5120-001** says a labeled statement is reported like a call. `while (a) L: c--;` does not compile: `scripts/compile-fixture.sh` gives CS1023. Drop the words.

## Mechanism and candidates

_N/A_ as a bug. The mechanisms of the two defects of the draft:

- **D1, the withheld fix (question 1).** The fix is withheld when the layout-only mode does not keep the reported statement as a part. RH5120-005 states one of the two reasons FMT-PIPE-035 has for that: a later line left of the owner's line. The other is a line break in the statement that a phase neither joins nor moves across one token (*Joins inside a part*, case 3). `while (a) n?.P?.` ⏎ `F(1)?.P` ⏎ `?.F(2);`, with both later lines one column right of `n`, has no line that would land left of the owner, yet the mode drops the part and writes braces, which RH5120-004 forbids. The boundary is a list with a missing member; its cause is "the formatter does not keep the statement as a part".
- **D2, the lost fix of another rule.** Both new fixes put a line break into the code around the reported construct. When that code is a block or an unbraced `if`/`else` body that another rule reports *because it stands on one line*, that report and its fix disappear.

## Breaking inputs

### D2, the class and every member

ID order (RH5103, RH5120, RH5121, RH5204, RH5402, RH5403, RH5405, RH5406, RH5407, RH5417, three rounds) in the prototype. With the existing rules alone, every input but the lambda ends with its braces on lines of their own.

| Input | Report that is lost | End state of the draft |
|---|---|---|
| `if (a) while (b) c--;` | RH5405, with a fix | RH5406, no fix (SHARED-BRACE-003) |
| `else while (b) c--;` behind a block; also `if (a) c++; else foreach (…) c--;` | RH5405, with a fix | RH5406, no fix |
| `while (a) { while (b) c--; }` | RH5403, with a fix | nothing reported; `{ while (b)` ⏎ `c--; }` stays |
| `void F(…) { while (a) c--; }` | RH5417, with a fix | nothing reported; `{ while (a)` ⏎ `c--; }` stays |
| `System.Action f = () => { while (a) c--; };` | RH5417, without a fix for this input | nothing reported; `{ while (a)` ⏎ `c--; }` stays |
| `while (a) { if (b) { c++; } else { c--; } }` (RH5121) | RH5403, with a fix | nothing reported; `{ if (b)` … `} }` stays |

`if (a) if (b) { c++; } else { c--; }` is the same shape for RH5121 and RH5405, but ID order ends with RH5406 and no fix there on `main` too, because of the RH5403 fix (*Follow-up candidates*).

The third example of RH5120-004 with `else while (b) c--;` is a member: the draft shows the loss as its expected output. Members that hold: the owner in a block over several lines, in an `if` body below its header (`if (a)` ⏎ `while (b) c--;`), in a loop's body on the header's line, behind a label, in a `case`.

With both fixes withheld while such an enclosing block or body stands on one line, ID order ends with every member laid out and nothing reported, apart from the lambda, which stays as written with both reports (prototype). See *Refuse option*.

### Failure classes and cells

FC-001, FC-002, FC-003, FC-005, FC-007, FC-008, FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-046, FC-017, FC-033.

"None found" throughout for RH5120 and RH5121, which have no tests; the formatter's side is pinned by `EmbeddedStatementLineBreakTests` and `ChainedContinuationKeywordTests`.

- **RH5120, owners**: the seven, with `foreach` over a deconstruction, `await foreach`, and `await using`. The spec names neither `await` form; the prototype reports both.
- **RH5120, parents of the owner**: a block, an `if` body and an `else` on the header's line and below it, another owner, a label, a `case`, a lambda's block, a method body on one line, a top-level statement, each interpolation kind in C# 10 and later. All but the withheld ones gave the expected column.
- **RH5120, form**: a body on one line; one written from its own first token; from the owner's line; from the RH5204 column; with a joined line break only; with the case 3 line break (D1); with a verbatim and a raw string over lines; a lambda argument with its block under the owner.
- **RH5120, trivia in each gap** — header to body, and body to the `while` of a `do`: none; `/* */`; `/** */`; `//` behind the body; a comment over lines; a `#pragma` and an `#if` between them (the body then starts a line).
- **RH5120, code behind the owner on its line**: `while (a) c--; c++;` gives `while (a)` ⏎ `c--; c++;`; RH5103 still reports `c++;` and its fix puts it back under the `while` (`main`). `do c--; while (a); while (b) c++;` likewise.
- **RH5120, header and `while (…)` parts that cannot be kept**: `do c--; while (a` ⏎ `&& c>0);`, continuation left of the `do` once moved, gives `&& c > 0` under `a`. That is SHARED-FIX-013 as it stands, as for RH5403 today, but RH5120-004 says the header keeps its code without that exception.
- **RH5120, owner not at its line's start**: the fix result of `c++; while (a) c--;` is reported by RH5204 (`main`: it moves the body from column 17 to 12). RH5403-003 says this about its own result; RH5120-004 does not.
- **RH5121**: `else` with an `if`, a block, an unbraced body; the block of the `if` on one line, over several, with its `}` behind code; a chain of three with two or more on one line (FC-026); behind a label; behind a loop header; comment before and behind the `else` (`} else // y` and `} else { // x` are reported without a fix by SHARED-FIX-017).
- **RH5121, chain start in the middle of a line** — see *Internal choices*, 1.
- **RH5403**: each covered owner with an empty block; `{ }` on its own line; `{ /* */ }`; `while (a) { } // t`; each interpolation kind. `VerifyEmptyCoveredBodyAndCatchAreExcluded` asserts the opposite of RH5403-001 for `do { } while (false);` and changes; its `catch` half stays valid. Tests holding `if (x) { } else if (y) {|RH5403:{|}…` (FMT-PIPE-036) now report two diagnostics.
- **Orders**: the issue's input with RH5204 in every place between the three rules, and today's RH5403 output (premise 2) as input.
- **Cost (FC-046)**: a long `else if` chain on one line; RH5121-004 walks the chain for each `else`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change: RH5120, RH5121 new; RH5403 condition |
| Code fix | must change: two new; RH5403's stays |
| Fix All | must change: both new fixes; nested RH5120 diagnostics need document order |
| Formatter output | must stay |
| Formatter layout-only mode | must stay under question 1 A, apart from telling the fix that a part was dropped; must change under B |
| `Reihitsu.Core` | must change: one list of owners (*Decisions taken*, 1) |
| Rule pages, package README, resources | must change |
| Tests | must change, one RH5403 test and the FMT-PIPE-036 fixtures |
| CLI, Playground | not involved |

## Refuse option

- **D2: withhold both fixes while the construct stands in a one-line block or `if`/`else` body that RH5403, RH5417, or RH5405 reports.** Recommended. Cost: one walk over the ancestors, comparing the lines of two tokens each; no new type. The class is rare by `sdd/policy.md`: another rule reports every member. After that rule's fix, this one is offered. State it by the cause, not by the table. A one-line block no rule reports, such as `try { while (a) c--; } catch { }`, is outside the cause, or its fix would never come. The refusal needs a requirement in both specs and a line in the change doc, and moves the `else while` example of RH5120-004 to the withheld side.
- **D1: keep the refusal (question 1, A).** Cost: the formatter has to tell the caller that a part was dropped. Not rare, see *Premise*, 1. RH5120-005 would have to be stated by its cause.
- **No RH5120 or RH5121 fix at all**: cheapest, but it contradicts answers 2A and 5A.
- **Declaring a shape unsupported**: no option; no shape here costs the formatter a special case.

## Output questions

**1 · RH5120 (new) · Embedded statements must start on their own line — a statement whose later lines cannot move together with it** (replaces question 1 of `02-spec-author.md`)

Input:
```csharp
using (var s = new MemoryStream()) using (var t = new MemoryStream())
{
    c--;
}
while (a) N(c,
    c);
while (a) if (c > 0)
    {
        c--;
    }
while (c > 0) Array.ForEach(xs, x =>
{
    c--;
});
while (a) if (c > 0)
          {
              c--;
          }
```

The third statement is what the RH5403 fix and then the RH5204 fix make of `while (a) if (c > 0) { c--; }`.

Before (`main`): nothing is reported about the line the inner statement starts on.

After, A — all five are reported. Only the last one gets a fix; the first four are moved by hand:
```csharp
while (a)
    if (c > 0)
    {
        c--;
    }
```

After, B (recommended) — all five get a fix; where the later lines cannot move along, the statement is laid out like formatted code, without new braces around it:
```csharp
using (var s = new MemoryStream())
    using (var t = new MemoryStream())
    {
        c--;
    }
while (a)
    N(c,
      c);
while (a)
    if (c > 0)
    {
        c--;
    }
while (c > 0)
    Array.ForEach(xs,
                  x =>
                  {
                      c--;
                  });
while (a)
    if (c > 0)
    {
        c--;
    }
```

After, C — all five get a fix; the first four also get braces, as when formatting the document, for example:
```csharp
while (a)
{
    N(c,
      c);
}
```

Why B: with A, the fixes for the braces and the indentation can leave the loop from the issue with a warning that has no fix.

For the lead: B's output was run in the prototype, not derived (`System.Array`, inside a method). It needed one more condition where the formatter adds braces, plus, in a real change, a way for the fix to ask for it. RH5204 reports nothing on the result, and the issue's input reaches the expected layout for RH5403 → RH5204 → RH5120. B also settles case 3 of D1, makes RH5120-005 and the verdict from the formatter unnecessary, and reformats the statement's own code only where the mode cannot keep it (FMT-PIPE-035). C conflicts with answer 2A.

**2 · RH5121 (new) · An else must start on its own line — the column of an `else` whose `if` does not start its line**

Input:
```csharp
while (b) if (a) { c++; } else { c--; }
c++; if (a) { c++; } else { c--; }
if (a) { c++; } else { c--; }
```

Before (`main`): no `else` is reported.

After, A (recommended) — under its `if`:
```csharp
while (b) if (a) { c++; }
          else { c--; }
c++; if (a) { c++; }
     else { c--; }
if (a) { c++; }
else { c--; }
```

After, B — where the line starts:
```csharp
while (b) if (a) { c++; }
else { c--; }
c++; if (a) { c++; }
else { c--; }
if (a) { c++; }
else { c--; }
```

Why A: under the start of the line, the `else` looks as if it belonged to the `while`.

For the lead: the draft decides A as an internal choice, but the column is visible and two decided patterns point apart. RH5403-003 puts the `else` under such an `if`; FMT-PIPE-036 puts the braces, and a further `else`, of an `else if` behind a loop header where the line starts. With question 1 A, B also loses the RH5120 fix on this input (run: no fix offered).

**3 · RH5121 (new) · An else must start on its own line — an `else` behind the closing brace of a loop that is the body of the `if`**

Input:
```csharp
if (a)
    while (b)
    {
        c++;
    } else
{
    c--;
}
```

Before (`main`): the `else` is not reported. RH5406 reports the loop, which has no braces around it.

After, A (recommended) — unchanged. Once the loop has its braces, the `else` stands behind their closing brace and is reported.

After, B — the `else` is reported, and the fix moves it under the `if`:
```csharp
if (a)
    while (b)
    {
        c++;
    }
else
{
    c--;
}
```

Why A: the body of the `if` has no braces, and an `else` behind such a body was to stay unreported.

For the lead: answer 5A says both "on the line of the closing brace in front of it" and "behind a body without braces stays unreported"; its example showed only `if (a) c++; else c--;`. The draft reads it as A but does not name the case. B's output is derived by hand.

## Internal choices

1. **RH5121-004, a chain token in the middle of the line.** "The first of these tokens on the line" also picks an `else` or a `}` that does not start its line. `c++; else if (b) { c--; } else { c = 0; }` below `if (a)` in column 8 gives the last `else` column 17, under the first `else`; the formatter writes column 8. For `c++; } else if (b) { c--; } else { … }` the result depends on which `else` is fixed first (read from the requirement for the order last `else` first; document order gives column 8, run). Recommended: an `else` or `}` of the chain counts only when it starts its line; otherwise the column is that of the `if` that starts the chain, or of its label. The `Why:` already says this ("under the start of the chain"), and SHARED-FIX-007 asks for the formatter's column. Question 2 decides the case where that `if` itself does not start its line.
2. **RH5120-004** should say that a part the formatter cannot keep is laid out by it (header, `while (…)`), and that RH5204 reports the body behind an owner that does not start its line.
3. **RH5120-001** should name `await foreach` and `await using`, as FMT-BREAK-073 does.
4. **RH5120-006 and RH5121-005** refer to the conditions of RH5403-003 instead of restating them, and the existing check decides them. Keep.
5. **RH5403 and a missing brace.** RH5417 does not report a block whose brace is missing, and RH5403 has no such condition; an empty block widens the reach to unfinished code at the end of a file. Either way is fine; read, not run.

## Issue goals

- Items 1 to 3 and the extension: keep.
- "A Fix All breaks all of them": keep, but the change doc should claim it with RH5204 among the rules, or say that it does not hold (question 1).
- The expected layout "one whole-document formatting writes": stale since thoenissen/Reihitsu#2412; the draft handles it.
- "No special handling for the shape": literally this is question 1 C, which answer 2A excludes. B is the nearest to both.

## Architecture findings

- The owner list (`02-spec-author.md`): confirmed, both copies agree. Nothing to add to decision 1.
- Under question 1 A, a fix that decided on its own whether the lines can be kept would be a second owner of FMT-PIPE-035's decision. The draft avoids it by reading the verdict; B removes the need.

## Follow-up candidates

- The RH5403 fix has defect D2 today (`main`): `void F(bool a, int c) { if (a) { c--; } }`, RH5403 before RH5417, ends as `{ if (a)` ⏎ `{` … `} }` with nothing reported; `if (a) while (b) { c--; }`, RH5403 before RH5405, ends with RH5406 without a fix. Damages no code; no corpus hit.

Nothing in the prompt suggested a fix, a cause, or a verdict.
