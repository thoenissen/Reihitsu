Role: spec author
Commit: 97e762d9
Verdict: change doc written

The change doc is `sdd/changes/2026-12/query-clause-lines.md` (`Status: Draft`); the spec diff is complete with it. Output questions 7 to 9 are open in form only: the maintainer decided in advance that follow-up questions of this run take the recommendation, and the draft is written on it.

## Changed requirements

- FMT-BREAK-104 — Every query clause starts its own line — added (`line-breaks-lists-expressions.md`)
- FMT-BREAK-105 — The `into` of a query continuation joins the clause in front of it — added (`line-breaks-joins.md`)
- FMT-BREAK-106 — The gaps between the clauses of a query in an interpolated string stay as written — added (`line-breaks-lists-expressions.md`)
- FMT-BREAK-048 — A query clause's keywords join the tokens next to them — changed: the gaps between two clauses and in front of a continuation's `into` are no longer kept; both examples changed
- FMT-BREAK-099 — The header of a `for` statement — changed: the clauses of a query are among the line breaks that have to stay; new example
- FMT-BREAK-100 — A tuple — changed through FMT-BREAK-099's list; new example
- FMT-BREAK-061 — A member access joined inside a list element — changed: a query is no element that stays on one line
- FMT-INDENT-035 — Query clauses align with the query's first token — clarified: when an `into` still starts a line
- FMT-SPACE-030 — One space on each side of a query clause's keyword — changed: which gaps between two clauses are still on one line; examples
- FMT-BREAK-031, FMT-BREAK-063 — the join of FMT-BREAK-105 added to their lists of joins
- Examples only: FMT-BREAK-039, FMT-BREAK-075, FMT-BREAK-088 (second example replaced), FMT-DOC-014, FMT-SPACE-010, FMT-SPACE-021, FMT-SPACE-024. Text behind an example only: RH5403-003
- Also changed: `Uses` rows, the ledger, the scope and non-goal texts of `line-breaks.md` and `line-breaks-lists-expressions.md`, and the `LineBreakPhase` row of `sdd/formatter-architecture.md`

`sdd/specs/README.md` is unchanged: no code owner exists yet for the new requirements. The implementer adds the type that carries them to its spec's header, the index, and the guard column of `sdd/formatter-architecture.md`.

No rule page changes: what the rules report does not change. The RH5401 page already says that the expression may continue on following lines; no page says that the fix is then withheld, which holds for a switch expression today as well.

## Examples for the tests

FMT-BREAK-104, FMT-BREAK-105, FMT-BREAK-106, FMT-BREAK-048, FMT-BREAK-099 and FMT-BREAK-100 (the examples with a query), FMT-BREAK-039, FMT-BREAK-061 (the query sentence), FMT-BREAK-075 (the last example), FMT-BREAK-088 (the second example), FMT-SPACE-010, FMT-SPACE-021, FMT-SPACE-024, FMT-SPACE-030, FMT-DOC-014. Section 9 of the change doc for the code fixes.

Existing tests that quote the old outputs of these examples or hold a query on one line change with them; the outputs of section 1 to 8 decide their new expected values.

## Examples checked

How the outputs were obtained: *Before* is the command-line tool (or the runner of `scripts/apply-fix.sh`) built from the source at 97e762d9. *After* was not written by hand: a throwaway copy of the repository outside the tree produced it, and it is not kept. For every example outside a tuple and a `for` header, today's formatter leaves the *After* unchanged as well. In a tuple and a header, today's phases join the line breaks, so there the *After* rests on that throwaway copy alone.

- FMT-BREAK-104 (five examples; the third at maximum line length 80), FMT-BREAK-105 (three; the third at 80), FMT-BREAK-106 (two), the new examples of FMT-BREAK-099 and FMT-BREAK-100, FMT-BREAK-088 (second, at 80): input and output formatted twice, second run without a change; `scripts/compile-fixture.sh`: every input and output compiles.
- FMT-BREAK-105 (second and third example) and FMT-BREAK-106 (first example): today's output already; no change.
- FMT-BREAK-039, FMT-BREAK-048, FMT-BREAK-075, FMT-SPACE-030, FMT-DOC-014: input gives the shown output, second run without a change; compile.
- FMT-SPACE-010 (CS8518), FMT-SPACE-021 (CS0103 for `N`, CS0021, CS8985, CS1935), FMT-SPACE-024 (CS0103 for `N`, CS9401): parsed only, with these errors; they are in the unchanged lines and were there before.
- Every other `csharp` block of the specs and `documentation/` that holds a query (98 blocks): formatted at 80 and at 150; every formatter-spec output that the change alters is updated.
- Code fixes: `scripts/apply-fix.sh` before and after on one fixture per rule. Result changes: RH3004, RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5201, RH5205, RH5206, RH5301, RH5302, RH7101. No change for a query on one line kept as a part: RH5102, RH5303, RH5308, RH5403. Fix withheld now: RH5401, RH5419. The analyzer-spec examples with a query of RH3001, RH3002, RH4105, and RH5403: no change.
- Diagnostics: every RH3, RH5, and RH6 rule was run with `--diagnostics-only` over four files that hold queries in about 60 positions, on today's and on the new formatter output: the same number of diagnostics for each rule.
- `scripts/test.sh --project architecture`: only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for FMT-BREAK-104, FMT-BREAK-105, and FMT-BREAK-106, which have no test yet.

## Output questions

Decided by the recommendation, as the maintainer allowed; each is an entry under `Decisions` in the change doc.

**7 · Formatter · the `into` of a query continuation inside an interpolated string (follows 4A and 5A)**

Input:
```csharp
var a = $"{(from x in xs
            group x by x % 2
            into y
            select y).Count()} items";
```

Before (`main`): unchanged.

After, A (recommended, taken): unchanged; in an interpolated string, no gap between two clauses is broken or joined.

After, B: the `into` joins, as outside a string.
```csharp
var a = $"{(from x in xs
            group x by x % 2 into y
            select y).Count()} items";
```

Why A: 5A keeps the line breaks between clauses there, and one rule for every such gap is simpler than two. Requirements: FMT-BREAK-105, FMT-BREAK-106.

**8 · Formatter · a blank line between two clauses in a tuple or a `for` header (follows 6B)**

Input:
```csharp
var a = (from x in xs

         where x > 0
         select x, 1);
```

Before (`main`):
```csharp
var a = (from x in xs where x > 0 select x, 1);
```

After, A (recommended, taken): the blank line is removed.
```csharp
var a = (from x in xs
         where x > 0
         select x,
         1);
```

After, B: the blank line stays, as it does between two clauses everywhere else.
```csharp
var a = (from x in xs

         where x > 0
         select x,
         1);
```

Why A: the layout of a tuple and of a header does not follow from the line breaks an author wrote there, and a blank line in front of a branch of a nested conditional expression is removed there today. Requirements: FMT-BREAK-099, FMT-BREAK-100, FMT-BREAK-104.

**9 · Code fix · the `into` of a query in an argument that RH5101's fix keeps as written**

Input:
```csharp
N(
    from x in xs
    group x by x % 2
    into y select y, 1);
```

Before (`main`):
```csharp
N(from x in xs
  group x by x % 2
  into y select y,
  1);
```

After, A (recommended, taken): only the join is made; the clause behind the name stays on its line.
```csharp
N(from x in xs
  group x by x % 2 into y select y,
  1);
```

After, B: the whole argument is formatted.
```csharp
N(from x in xs
  group x by x % 2 into y
  select y,
  1);
```

Why A: a fix keeps the code its diagnostic is not about and writes no line break into it; every other join inside such an argument is made alone too. Which of the two results depends on whether one step of the phase or two decide the `into` and the clause behind it: FMT-PIPE-035 (*Joins inside a part*) reads each rule on its own. The same holds for every fix that keeps parts. Requirements: FMT-BREAK-105, FMT-PIPE-035.

Visible changes that an unchanged requirement already gives, so no question (sections 7 and 9 of the change doc):

- RH5401 and RH5419 withhold their fix for a query that starts on the line below the name (RH5401-004, RH5419-004): the formatted declaration spans several lines. The diagnostic stays.
- `{ from x in xs select x, ys }` in an array initializer keeps `ys` behind the query's last clause (FMT-BREAK-046).
- A switch in which one section holds a query as part of a statement gets a block in every section (FMT-SWITCH-001, FMT-SWITCH-003).
- Behind a query without parentheses in a `join` clause, the `on` stays on the line of the query's last clause (FMT-BREAK-048).

## Internal choices

- Three requirements, one per decision: the lines of the clauses, the `into`, and the interpolated string. Alternative: one requirement with conditions; the reasons differ.
- FMT-BREAK-104 states the gap between two clauses of the syntax tree as the cause, with the clause kinds only as explanation.
- A clause behind a comment that starts its line keeps its place on that line, as a switch-expression arm does (FMT-BREAK-060); today's output already.
- The bullet of FMT-BREAK-088 on joining a clause the wrap has broken, when another line break moves it, is unchanged. Its old example cannot show it any more, since the clause has its own line, and I found no input that still reaches it: a clause's line now waits for the lines in front of it (FMT-BREAK-077). The new example shows that waiting. Alternative: drop the bullet; recommended only if the skeptic or the implementer confirms that nothing reaches it.
- FMT-UNSUP-017 is unchanged: a comment or a directive in front of a continuation's `into` stays supported.
- The change doc has no `Special cases` section, since it declares no shape unsupported.

## Follow-up candidates

_None._
