Role: spec author
Commit: adf80499432fcc580e8094488caaaeb4c25fb1a8
Verdict: shape question

No change doc and no spec diff yet: two output questions decide the draft's shape (`squad/roles/spec-author.md`, *Before the full draft*). The full draft follows on the answers. My prompt carried no intended fix or suspected cause.

## Facts the questions rest on

Fixtures in `/tmp/sa2066` (outside the repository); every input and every output shown below compiles (`scripts/compile-fixture.sh /tmp/sa2066/in` and `/tmp/sa2066/out`, `--lang-version 12`: 10/10 and 14/14 compile).

1. **Today (`main` adf8049):** RH5412 reports every input below and offers no fix (SHARED-EMPTY-005); the intake check in `00-lead.md` shows the same. RH5404 reports `class C { int _x; } // note⏎;` without a fix (RH5404-004); RH5110 reports `class D<T> where T : class⏎{ … }⏎// c⏎;` without a fix (RH5110-005).
2. **Whole-document formatting (`scripts/format.sh`) today** — the "B" outputs below are copied from it. A `//` comment that ends up on its own line behind the declaration gets a blank line above it (FMT-BLANK-011); a `/** */` comment between `}` and `;` moves to its own line in front of the next declaration (decision 11 of `sdd/changes/2026-12/type-semicolon-removal.md`); a conditional directive pair stays behind `class P;` without a blank line.
3. **The cause of the withholding, as recorded:** `sdd/changes/2026-12/type-semicolon-removal.md`, *The fixes that format such a declaration are withheld* and decision 10: once the semicolon is removed, the trivia that stood between `}` and `;` lies behind the formatted declaration, outside the code a fix formats; FMT-STRUCT-031 (*Inside the formatted node*) leaves the node-level result for that node undecided. Decision 10 states explicitly that whether the empty-type fixes follow the formatter "is a decision of its own" — this issue asks for it.
4. **Experiment, scratch worktree only (removed; the repository tree was not touched):** with only the `HasMeaningfulTriviaInFrontOfSemicolon` term dropped from the empty-type guard, `scripts/apply-fix.sh RH5412` applies the fix on every input of the gap and **deletes everything in the gap**: `} // note⏎;` → `class A;`, `}⏎// c⏎;` → `class B;`, `} /** d */;⏎class O;` → `class M;⏎class O;`, `}⏎#if X⏎int _y;⏎#endif⏎;` → `class Q;` (disabled code lost). So the node-level formatter today does not keep the gap's trivia for this node; whatever the answers, the fix must keep it (SHARED-FIX-003), and the skeptic should weigh what keeping it costs against *Special cases do not grow the source*. This is a fact for the run, not a proposed implementation.
5. RH5020 (comment preceded by a blank line) already reports `// c` in the input `class B⏎{⏎}⏎// c⏎;`, and still reports it in reading A's output `class B;⏎// c` (`scripts/apply-fix.sh --diagnostics-only RH5020`, fixtures `b_in.cs`, `b_a.cs`, `d_in.cs`, `d_a.cs`).

## Changed requirements

_None yet_ — waiting on the shape questions. Expected, depending on the answers: SHARED-EMPTY-005 changed (its withholding clause replaced); FMT-STRUCT-031's *Inside the formatted node* paragraph and FMT-STRUCT-018's last Why sentence restated; under question 1 B also RH5404-004 and RH5110-005 retired or changed. No rule page changes in any reading: the pages already say to replace the brace body with a semicolon, and a withheld-fix corner case is not on them.

## Examples for the tests

_None yet._

## Examples checked

Inputs and outputs of the questions below: `scripts/format.sh` (whole-document, the B outputs), `scripts/apply-fix.sh RH5412 / RH5110`, `--diagnostics-only RH5404 / RH5020` (today), `scripts/compile-fixture.sh --lang-version 12` (all compile). The A outputs are not produced by any code yet; they are derived from FMT-STRUCT-031's text removal with nothing outside the declaration laid out, and compile.

## Output questions

### 1 · Shape — which fixes are offered for trivia between a type's closing brace and the semicolon behind it

The empty-type fixes (RH5412 to RH5416, RH5418), RH5404 (Element must not be on a single line), and RH5110 (Generic type constraints should be on their own line with proper indentation) are withheld for the same gap, for the same recorded reason (fact 3). The issue names only the empty-type fixes. The list of fixes in each option is complete: no other fix withholds for this gap (`rg HasMeaningfulTriviaInFrontOfSemicolon src` finds exactly these three callers).

Input (RH5412 · Empty classes should use semicolon declarations):
```csharp
class A
{
} // note
;
```

Input (RH5404 · Element must not be on a single line):
```csharp
class C { int _x; } // note
;
```

Before (`main`): both reported, no fix offered.

After, A (recommended) — the empty-type fixes only:
```csharp
class A; // note
```
RH5404 (and RH5110): still no fix offered.

After, B — every fix that withholds for this gap:
```csharp
class A; // note
```
```csharp
class C
{
    int _x;
} // note
```

After, C — no fix offered for either; the diagnostics stay (today's behavior).

Why A: it is what the issue asks for, and the same answer for RH5404 and RH5110 is a separate decision for rules the issue does not name; with A, the lead files RH5404-004 and RH5110-005 as one follow-up carrying the answer to question 2.

### 2 · RH5412 to RH5416, RH5418 · what the fix writes where a comment stands on its own line between `}` and `;`

Principle: once the semicolon goes, a comment on a line of its own in the gap stands behind the converted declaration. Either the fix leaves it there as written (A), or it also writes the layout whole-document formatting gives it there — a blank line above a `//` comment, a documentation comment moved to its own line (B). Shown for RH5412; RH5413 to RH5416 and RH5418 alike.

Input:
```csharp
class B
{
}
// c
;

class E;
```

Before (`main`): no fix offered.

After, A (recommended):
```csharp
class B;
// c

class E;
```

After, B (whole-document formatting's output, as the issue proposes):
```csharp
class B;

// c

class E;
```

Why A: the fix changes only the declaration and keeps the blank lines around it as the author wrote them, as every other fix does; the missing blank line above `// c` is reported by RH5020 before and after the fix, and its own fix or formatting the document adds it.

Neighbours, for both sides of the boundary (each input today: reported, no fix):

- Comment on the brace's line — A and B agree:
  ```csharp
  class A
  {
  } // note
  ;
  ```
  ```csharp
  class A; // note
  ```
- Delimited comment on the semicolon's line — A and B agree:
  ```csharp
  class C
  {
  } /* note */;
  ```
  ```csharp
  class C; /* note */
  ```
- Conditional directives on their own lines — A and B agree (no blank line above a directive):
  ```csharp
  class P
  {
  }
  #if X
  #endif
  ;
  ```
  ```csharp
  class P;
  #if X
  #endif
  ```
- A comment behind the semicolon after a `//` comment in the gap — differs:
  ```csharp
  class I
  {
  } // note
  ; // tail
  ```
  A:
  ```csharp
  class I; // note
  // tail
  ```
  B:
  ```csharp
  class I; // note

  // tail
  ```
- A documentation comment between `}` and `;` — differs:
  ```csharp
  class M
  {
  } /** d */;
  class O;
  ```
  A:
  ```csharp
  class M; /** d */
  class O;
  ```
  B:
  ```csharp
  class M;

  /** d */
  class O;
  ```
- Option C for this question as a whole: no fix offered for any of these (today's behavior), if the answer to question 1 is C.

## Internal choices

- One change doc for the issue, `sdd/changes/2026-12/empty-type-trivia-semicolon.md`, written after the answers; alternative: fold it into the earlier change docs — rejected, merged change docs are history.
- Question 2 asked as a principle with neighbours rather than as one case per comment kind, because the cause (what the fix lays out outside the declaration) decides every neighbour the same way.

## Follow-up candidates

- Under question 1 A: RH5404-004 and RH5110-005 withhold for the same gap; whether those fixes follow the formatter there is the same question for rules the issue does not name (inputs and outputs as in question 1, B).
