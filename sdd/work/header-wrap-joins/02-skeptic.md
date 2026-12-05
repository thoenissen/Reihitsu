Role: skeptic
Commit: 596cb8d (behavior observed with `scripts/format.sh` on this tree, whose `src/` equals base 1251eb0)
Verdict: #955: proceed; #1639: proceed (both after the change doc's output questions; one `shape` question added below)

The prompt carried no intended fix or suspected cause. `00-lead.md` relayed claims from agent-written issue comments ("part 2 shipped", "#1639's Before is outdated"); I did not take them as given and checked each on the tree (below).

Fixtures were written under `/tmp/skhwj/` and deleted afterwards. Every formatting result below is `scripts/format.sh <dir>` run twice; the second pass changed nothing (`Formatted 0 of 1 file(s)`) in every fixture, and every fixture compiles (`scripts/compile-fixture.sh`: `compiles`).

## thoenissen/Reihitsu#955

### Premise

Real for part 1, already met for part 2.

- **Reachability:** whole-document formatting (CLI `reihitsu-format` over a file), and RH5417's fix, which formats the whole declaration through the formatter (spec author's `apply-fix.sh RH5417` run, change doc *Code-fix results*). No other code fix touches the gap: `rg ConstructorInitializer src/Reihitsu.Analyzer.CodeFixes` finds nothing; RH6021's fix does not call the formatter.
- **Part 1 reproduces, at another column than the issue says.** `DeclarationBraceLineBreakRewriter.EnsureConstructorInitializerOnNewLine` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationBraceLineBreakRewriter.cs:122`) only prepends a line break to the colon when it has none; nothing touches the gap behind it. Fixture `ctor.cs` (excerpt; the full file also held the trivia cells below):

  ```csharp
  class C : B
  {
      C(string s) :
          base(1)
      {
      }

      C(int a)
          :
          this("x")
      {
      }

      C(decimal a) :
          base
          (1)
      {
      }
  }
  ```

  gives

  ```csharp
      C(string s)
          :
              base(1)
      {
      }

      C(int a)
          :
              this("x")
      {
      }

      C(decimal a)
          :
              base(1)
      {
      }
  ```

  The keyword sits at the continuation indent (FMT-INDENT-034), not at the member's column as the issue's *Actual* block shows; the issue predates FMT-INDENT-034.
- **Part 2 is met.** Fixture `class D<T> where T :⏎    class⏎{⏎    int _a;⏎}` gives `class D<T>⏎    where T : class` — the issue's expected output. `ConstraintClauseLineBreakTests.SingleConstraintWrappedBehindColonIsJoined` pins the same gap, but in a method's clause written on its own line, not the issue's shape (a type's clause on the declaration line).
- The issue's reference to a decision in thoenissen/Reihitsu#918 (comment 6232668152, Q1/Q2 "Decision: bug fix", with `: this(1)` as the output) carries the agent footer. Under `sdd/policy.md`, *Issue intake*, it is agent text and does not answer the output question. The lead may mention it as context, but must still ask the question.

### Mechanism and candidates

_N/A_ (behavior change: no requirement covered the gap before FMT-BREAK-055).

Dispatch: `ConstructorInitializerSyntax` (kinds `BaseConstructorInitializer`, `ThisConstructorInitializer`). Its only parent is `ConstructorDeclarationSyntax`. The gap is `ColonToken` → `ThisOrBaseKeyword`. The gaps next to it belong to FMT-BREAK-010 (in front of the colon) and FMT-BREAK-039 (keyword → argument list).

### Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-005, FC-019, FC-020, FC-021 (trivia in the joined gap), FC-010 (LF/CRLF, second pass), FC-012 (the blank-line phase next to a blocked comment), FC-027 (multi-line forms), FC-028 (RH5417's node-level path compared with whole-document formatting), FC-034 (the issue's exact input), FC-038/FC-040 (a stray `///` behind the colon; no phase may produce a declared shape).

Matrices that apply: *Trivia in a gap* (the change joins a gap). *Parents of the handled node* applies only partly: the parent axis has one member. *Both sides of a removed token* does not apply, because no token is removed.

The "Today" column is observed on this tree. "After" follows from FMT-BREAK-055/FMT-BREAK-001.

| # | Cell (input behind the parameter list) | Today | After | Existing pin |
|---|---|---|---|---|
| 1 | `C(string s) :⏎ this(1)` (issue's input) | `:` alone, `this(1)` at +4 | `: this(1)` | none found |
| 2 | colon already on its own line, `:⏎ base()` | same | `: base()` | none found |
| 3 | one blank line behind the colon (and two) | blank kept | joined, blank gone | none found |
| 4 | argument list spanning lines (`base(a,⏎ 2)`) | — | spec example 2 | none found |
| 5 | `base⏎ (1)` behind a wrapped colon (FMT-BREAK-039 next to it) | `:` alone, `base(1)` at +4 | `: base(1)` | none found |
| 6 | expression-bodied constructor `C(float a) :⏎ base(1) => M();` | block body, `:` alone | `: base(1)` above the block | none found |
| 7 | `{ }` body on the keyword's line (RH5417 path, also whole document) | `:` alone | `: this(1)` | change doc example, no test |
| 8 | wrapped parameter list, colon at its end `C(int a,⏎ int b) :⏎ this(1)` | not run | `: this(1)` below the list | none found |
| 9 | `//` end-of-line on the colon's line `: // c⏎ base(a, 2)` | colon line `: // c`, keyword at +4 | unchanged | none found (spec example 3) |
| 10 | `//` on its own line `:⏎ // c⏎ this(1)` | `:`, **blank line**, `// c`, `this(1)` at +4 | unchanged | none found |
| 11 | `/* */` on the colon's line `: /* c */⏎ base(1)` | `: /* c */`, keyword at +4 | unchanged | none found |
| 12 | `/* */` on the keyword's line `:⏎ /* c */ this(1)` | `:`, `/* c */ this(1)` at +4 | unchanged | none found |
| 13 | multi-line `/* c⏎ d */ base(1)` behind the colon, no other line break | unchanged | unchanged | none found |
| 14 | `/** d */` on the colon's line | `: /** d */`, keyword at +4 | unchanged | none found |
| 15 | stray `///` behind the colon `:/// x⏎ base(1)` | unchanged | unchanged | `RH6021ColonsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported` |
| 16 | `#if DEBUG / #else / #endif` around the keyword | active `base(2)` at +4, disabled text kept | unchanged | none found |
| 17 | `#pragma warning disable` between colon and keyword | `#pragma` kept, keyword at +4 | unchanged | none found |
| 18 | `#region`/`#endregion` around the keyword | file refused (FMT-UNSUP-023), `Skipped 1 file(s) with unsupported syntax` | unchanged (still refused) | existing FMT-UNSUP-023 tests |
| 19 | comment in front of the colon on its line `C(long s)⏎ /* d */ :⏎ this(1)` | `/* d */ :`, keyword at +4 | `/* d */ : this(1)` | none found |
| 20 | `//` behind the parameter list, `C(string s) // d⏎ : base(1, 2)` | unchanged | unchanged | none found (spec example 3) |
| 21 | `/* d */` behind the parameter list, colon ending the line `C(char a) /* d */ :⏎ base(1)` | `C(char a) /* d */`, `:` alone, keyword at +4 | `C(char a) /* d */`⏎`: base(1)` | none found |

Each "unchanged" cell must also be asserted as *formatted*, not refused: no `Unsupported` outcome. The constructor-initializer colon is not a gap of `JoinedGapUtilities.GetGap`, and the precheck's FMT-UNSUP-017 reads that method.

Fixture for cells 6, 10, 11, 12, 13, 16, 17 and 21 (`ctor.cs`, rest of the file above):

```csharp
    C(long a) : /* c */
        base(1)
    {
    }

    C(short a) :
#if DEBUG
        base(1)
#else
        base(2)
#endif
    {
    }

    C(byte a) :
#pragma warning disable CS0168
        base(1)
    {
    }

    C(char a) /* d */ :
        base(1)
    {
    }

    C(double a) : /* c
        d */ base(1)
    {
    }

    C(float a) :
        base(1) => M();
```

gives

```csharp
    C(long a)
        : /* c */
            base(1)
    {
    }

    C(short a)
        :
#if DEBUG
        base(1)
#else
            base(2)
#endif
    {
    }

    C(byte a)
        :
#pragma warning disable CS0168
            base(1)
    {
    }

    C(char a) /* d */
        :
            base(1)
    {
    }

    C(double a)
        : /* c
        d */ base(1)
    {
    }

    C(float a)
        :
            base(1)
    {
        M();
    }
```

Cell 10 / 12 / 19 fixture:

```csharp
    C(string s) :
        // c
        this(1)
    {
    }

    C(long s)
        /* d */ :
        this(1)
    {
    }

    C(byte c) :
        /* c */ this(1)
    {
    }
```

gives

```csharp
    C(string s)
        :

            // c
            this(1)
    {
    }

    C(long s)
        /* d */ :
            this(1)
    {
    }

    C(byte c)
        :
            /* c */ this(1)
    {
    }
```

Cell 18 fixture `C(string s) :⏎#region r⏎        this(1)⏎#endregion` → file left unchanged, reported as unsupported.

Every cell must be checked under LF and CRLF, with a second pass. Cells 1, 2 and 7 must also go through RH5417's fix (`scripts/apply-fix.sh RH5417`), the node-level path (FC-028).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (constructor-initializer gap) | must change |
| Formatter `IndentationPhase` (`ConstructorInitializerContributor`, continuation indent) | must stay |
| Formatter `BlankLinePhase` | must stay (cell 10's blank line is FMT-BLANK-011's, today's output) |
| Formatter `HorizontalSpacingPhase` | must stay (`SingleSpaceSpacingRule` already spaces the initializer colon) |
| `PrecheckPhase` / `JoinedGapUtilities.GetGap` / FMT-UNSUP-017 | must stay: the gap must not become an FMT-UNSUP-017 gap, or cells 9–17 would be refused |
| Code fix RH5417 | code must stay; its result changes through the formatter (change doc) |
| Analyzers RH6021, RH5417 | must stay; RH6021 is line-break tolerant and reports nothing on `: this(1)` |
| `Reihitsu.Core` | not involved |
| Rule docs | not involved (no rule page shows the wrap) |
| CLI | not involved |
| Tests | new: FMT-BREAK-055; RH5417 fix result |

### Refuse option

- **Leave as written:** keep today's `:` alone with the keyword at +4. It costs nothing, but the input class is not rare: a trailing colon behind the parameter list (`C(...) :⏎    base(...)`) is a style people commonly write, and today it ends in a lone colon line. Refusing it would leave common code visibly broken. The requested change is one more join of one gap, behind the generic FMT-BREAK-001 guard. It needs no new type or mechanism.
- **Declare unsupported:** the shape would be a comment, directive, or disabled text between the initializer's `:` and its `this`/`base` keyword, excepting nothing. It would delete no special case: the join's only guard is the shared FMT-BREAK-001 check, and the kept keyword's column is the generic continuation indent. It would refuse rare code (RH5043-like comment placement). Under `sdd/policy.md` ("A shape that deletes nothing is not declared") it is no option. This agrees with the lead's decision #1, which I checked independently.
- **Simpler option:** none. A narrower change (only a colon that ended the parameter line) would leave cell 2 with the same lone colon.

### Output questions

_None_ of its own beyond the change doc's. See the `shape` question under #1639, which covers both issues.

### Internal choices

- FMT-BREAK-055 does not say which line breaks count. FMT-BREAK-037 says "a line break is one that SHARED-BLANK-008 counts". For cell 13 both readings ("the comment blocks" / "no line break to join") give the same unchanged output, so the choice is internal. I recommend that FMT-BREAK-055 refer to SHARED-BLANK-008 as FMT-BREAK-037 does, so the test of cell 13 has a stated basis.

### Issue goals

- *Expected 1* (`: this(1)` below the parameter list): keep. FMT-BREAK-055 states it.
- *Expected 2* (join behind `where T :`): drop as work, because it already ships (FMT-BREAK-037). I recommend one test of the issue's exact input (a type's clause on the declaration line, cell 1 of #1639's table is its sibling) so `Closes #955` rests on that input (FC-034). No visible change.
- *Actual* block (keyword at the member's column): stale. Today's keyword is at +4. No visible effect; the change doc's *Before* is fresh.
- "Squad lane: bug fix": superseded by triage (behavior change), which the run follows.

### Architecture findings

_None._ The three header-colon joins (base list in `LineBreakListRewriter`, constraint in `GenericConstraintLineBreakRewriter`, and the new one) are separate call sites of the shared `LineBreakTriviaUtilities.JoinGaps`/`WouldJoinAcrossUnjoinableTrivia`, not copies of a decision.

### Follow-up candidates

See *Whole run*.

## thoenissen/Reihitsu#1639

### Premise

Real, and the issue's *Before* is outdated, as its comment says.

- **Reachability:** whole-document formatting (CLI), and the fixes of RH5417 and RH5110, which format the declaration through the formatter (spec author's `apply-fix.sh` runs, change doc *Code-fix results*).
- Today `where⏎T : …` keeps `T` one level deeper than `where` (the issue's option B), for every owner the dispatch admits. `GenericConstraintLineBreakRewriter.JoinUnstructuredWraps` (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/GenericConstraintLineBreakRewriter.cs:125`) lists the gap name → colon and the gaps inside constraints, but not `where` → name.

  Fixture `where.cs`:

  ```csharp
  using System;

  interface I<T> where
      T : class
  {
  }

  struct S<T> where
      T : struct
  {
  }

  record R<T> where
      T : new();

  record struct RS<T>
      where
      T : unmanaged;

  class C<T, U>
      where T : class
      where
      U : struct
  {
      void M<V>()
          where
          @V : IDisposable
      {
          void L<W>()
              where
              W : class
          {
          }
      }

      void N<V>() where /* c */
          V : class
      {
      }

      void O<V>()
          where
  #if DEBUG
          V : class
  #else
          V : struct
  #endif
      {
      }

      void P<V>()
          where
          V : allows ref struct
      {
      }

      void Q<V>()
          where
          V :
          class,
          new()
      {
      }
  }

  class Base
  {
      public virtual void M<T>() { }
  }

  class Derived : Base
  {
      public override void M<T>()
          where
          T : default
      {
      }
  }

  static class E
  {
      extension<T>(T t)
          where
          T : class
      {
          public void X()
          {
          }
      }
  }
  ```

  gives (empty bodies and the expression body are rewritten by FMT-STRUCT, unrelated):

  ```csharp
  using System;

  interface I<T>
      where
          T : class;

  struct S<T>
      where
          T : struct;

  record R<T>
      where
          T : new();

  record struct RS<T>
      where
          T : unmanaged;

  class C<T, U>
      where T : class
      where
          U : struct
  {
      void M<V>()
          where
              @V : IDisposable
      {
          void L<W>()
              where
                  W : class
          {
          }
      }

      void N<V>()
          where /* c */
              V : class
      {
      }

      void O<V>()
          where
  #if DEBUG
          V : class
  #else
              V : struct
  #endif
      {
      }

      void P<V>()
          where
              V : allows ref struct
      {
      }

      void Q<V>()
          where
              V : class,
                  new()
      {
      }
  }

  class Base
  {
      public virtual void M<T>()
      {
      }
  }

  class Derived : Base
  {
      public override void M<T>()
          where
              T : default
      {
      }
  }

  static class E
  {
      extension<T>(T t)
          where
              T : class
      {
          public void X()
          {
          }
      }
  }
  ```

  Fixture `union U<T>(T, int) where⏎    T : class;` gives `union U<T>(T, int)⏎    where⏎        T : class;`.

### Mechanism and candidates

_N/A_ (behavior change).

Dispatch: `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter` (`:74`) admits `ClassDeclarationSyntax`, `StructDeclarationSyntax`, `InterfaceDeclarationSyntax`, `RecordDeclarationSyntax` (class and struct), `UnionDeclarationSyntax`, `ExtensionBlockDeclarationSyntax`, `MethodDeclarationSyntax`, `DelegateDeclarationSyntax` and `LocalFunctionStatementSyntax`. The gap is `TypeParameterConstraintClauseSyntax.WhereKeyword` → `Name` (an `IdentifierNameSyntax`). The change doc lists "a type, a method, a local function, a delegate, or an extension block". A union is a type, but it is the member that an owner list most easily forgets (FC-016).

### Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-005, FC-019, FC-020, FC-021, FC-010, FC-012, FC-016 (every owner), FC-023 (verbatim type parameter), FC-027 (a clause wrapped between constraints; a second clause; nesting), FC-028 (the RH5417 and RH5110 fixes), FC-038/FC-040 (stray `///` behind `where`).

Matrices that apply: *Trivia in a gap*, and *Parents of the handled node* (owner × nesting × form).

| # | Cell | Today | After | Existing pin |
|---|---|---|---|---|
| 1 | owner: class, clause on the declaration line `class D<T> where⏎ T : class` | `where` alone, `T` at +4 | `where T : class` | none found |
| 2 | owner: struct, interface, record, record struct, union, extension block, delegate (one cell each) | `where` alone, `T` at +4 (fixture above) | joined | none found |
| 3 | owner: method; local function nested in a method | same | joined | none found |
| 4 | second clause of one declaration (`where T : class⏎ where⏎ U : struct`) | same | joined | none found |
| 5 | verbatim `@V` | same | `where @V : IDisposable` | none found (`WrappedClauseOfVerbatimTypeParameterIsLaidOut` is an unwrapped `where`) |
| 6 | `T : default`, `allows ref struct` | same | joined | none found |
| 7 | blank line(s) behind `where` | blank kept | joined, blank gone | none found |
| 8 | `where⏎ T⏎ : class` (both first-step gaps) | not run | `where T : class` | none found |
| 9 | `where⏎ V :⏎ class,⏎ new()` (clause wrapped) | `V : class,` / `new()` aligned | `where V : class,` / `new()` aligned under `class` | none found |
| 10 | `where⏎ T : // c⏎ class` | `T : // c` / `class` aligned | `where T : // c` / `class` aligned under the first-constraint column | none found |
| 11 | `//` end-of-line behind `where` (spec example) | unchanged | unchanged, **not refused** | none found |
| 12 | `//` on its own line `where⏎ // c⏎ T : class` | `where`, **blank line**, `// c`, `T` at +4 | unchanged | none found |
| 13 | `/* c */` on `where`'s line, then line break | `where /* c */`, `T` at +4 | unchanged | none found |
| 14 | `/* c */ T` on the type parameter's line | not run | unchanged | none found |
| 15 | multi-line `/* a⏎ b */ T` behind `where` (spec example) | unchanged | unchanged | none found |
| 16 | stray `///` behind `where` (`where /// x⏎ T : class`) | doc phase moves `/// x` to its own line with a blank above: `where`⏎⏎`/// x`⏎`T : class`, `T` at +4, idempotent | unchanged | none found |
| 17 | `#if/#else/#endif` around the type parameter | active `V : struct` at +4, disabled text kept | unchanged | none found |
| 18 | `#pragma` in the gap | not run | unchanged | none found |
| 19 | query `where` (`from x in xs where⏎ x > 0`) | joined (FMT-BREAK-048) | unchanged: a different construct, and the precheck still refuses a comment there (FMT-UNSUP-017) | `QueryClauseKeywordJoinTests`, `UnsupportedUnownedGapCommentTests` |

Cell 11, and every "unchanged" cell, must be asserted as formatted, not refused. The query `where` is an FMT-UNSUP-017 gap (`JoinedGapUtilities` maps `WhereClauseSyntax`); a constraint clause's `where` is not, and must not become one. Cell 19 is the boundary on the other side.

Cell 10/12/16 fixtures and results (observed):

```csharp
    void N<T>()
        where
        // c
        T : class
    {
    }

    void P<T>() where
        T : // c
        class
    {
    }

    void Q<T>()
        where T : // c
        class, new()
    {
    }

    void R<T>()
        where /// x
        T : class
    {
    }
```

gives

```csharp
    void N<T>()
        where

            // c
            T : class
    {
    }

    void P<T>()
        where
            T : // c
                class
    {
    }

    void Q<T>()
        where T : // c
                  class,
                  new()
    {
    }

    void R<T>()
        where

            /// x
            T : class
    {
    }
```

(`Q` shows the joined form of cell 10, so its result is cell 10's *After*, on today's code.)

LF and CRLF, two passes. Cells 1 and 3 must also go through `scripts/apply-fix.sh RH5110` and `RH5417` (FC-028).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (`GenericConstraintLineBreakRewriter` first step) | must change |
| Wrap decision of the clause (`IsWrapped`) | must stay: a type parameter kept below `where` by a comment does not wrap the clause today (cells 11–13), and FMT-BREAK-037 now states it |
| Formatter `IndentationPhase` (`GenericConstraintContributor`, continuation) | must stay |
| Formatter `BlankLinePhase`, `DocumentationCommentFormattingPhase` | must stay (cells 12, 16) |
| `PrecheckPhase` / `JoinedGapUtilities` / FMT-UNSUP-017 | must stay; the constraint `where` must not be mapped as a query-keyword gap |
| Code fixes RH5110, RH5417 | code must stay; results change through the formatter (change doc) |
| Analyzer RH5110 | must stay: it judges only where `where` starts, and the joined output is clean |
| `Reihitsu.Core`, CLI, rule docs | not involved (`rg` over `documentation/rules/` finds no wrapped `where`) |
| Tests | new: FMT-BREAK-037 additions; RH5110 and RH5417 fix results |

### Refuse option

- **Leave as written:** keep option B, today's output. It costs nothing, and the input class is rare: nobody commonly writes `where⏎T`. The requested change costs about one more entry in the first step's gap list, guarded by the shared FMT-BREAK-001 filter that is already applied there, with no new type or mechanism. Both are acceptable outputs, so this is the issue's own A/B output question, which the change doc carries with a fresh *Before*. My recommendation follows the spec author's: A (join), because it is the same reasoning as the clause's other gaps and costs nearly nothing.
- **Declare unsupported:** the shape would be a comment, directive, or disabled text between a constraint clause's `where` and its type parameter. It would delete no special case: the new FMT-BREAK-037 sentence ("does not wrap the clause") describes the absence of a wrap condition, not a guard. Under the policy it is no option (as above).
- **Simpler option:** none.

### Output questions

**shape — is the answer to the two joins a principle for every declaration-header wrap, or these two gaps only?** The change doc frames both joins as "a wrap in a member header that structures nothing". The same reasoning reads onto sibling header gaps that no requirement owns and that the formatter keeps today. Three of them are already open issues (thoenissen/Reihitsu#1829 and #2102, a declaration's type and name; #1549, an attribute target's colon). The rest are below. The lead should make the question's list explicitly complete (`asking-the-maintainer.md`, *Complete lists*): these two gaps only.

Input:

```csharp
using System;

class C
{
    public static implicit operator
        int(C c) => 1;

    public static C operator
        +(C a, C b) => a;

    event
        Action E1;
}

delegate
    void Dg();
```

Before (`main`; the expression bodies are rewritten by FMT-STRUCT, unrelated):

```csharp
using System;

class C
{
    public static implicit operator
        int(C c)
    {
        return 1;
    }

    public static C operator
        +(C a, C b)
    {
        return a;
    }

    event
        Action E1;
}

delegate
    void Dg();
```

After, A (recommended): unchanged. The answer covers the constructor-initializer colon and `where` only, and these gaps become a follow-up output question.

After, B: every such gap joins too (`public static implicit operator int(C c)`, `public static C operator +(C a, C b)`, `event Action E1;`, `delegate void Dg();`), in this run.

Why A: the run's issues name two gaps, and the siblings are rare shapes with open issues of their own. Folding them in would grow the run past its issues.

### Internal choices

- The union owner is not named in the change doc's owner list ("a type, …"). It is covered by "a type". I recommend that the tests include it (cell 2), with no spec change.

### Issue goals

- *Before* block: stale (today is option B). The change doc replaces it. No visible effect.
- "where a comment blocks the join, it keeps its own line one level deeper than `where`": matches today and FMT-BREAK-037. Keep.
- "Blocked by #1631": met (thoenissen/Reihitsu#1631 is closed; the colon join ships). Drop.
- "Each input gets a regression test with the idempotency check": keep. Use two passes under LF and CRLF (FC-017).

### Architecture findings

_None._

### Follow-up candidates

See *Whole run*.

## Whole run

### Conflicts (question 3)

- SHARED-DIAG-010 / FC-013: no layout rule reports either joined output. RH5110 judges only `where`'s line and column, which the join does not move. RH6021 reports colon spacing, line-break tolerant. RH5417 is satisfied by the formatted braces.
- P11: no analyzer reports either wrap today, so the formatter does more than the analyzers. Neither is a rule's own gap. RH5110's construct is where the clause starts, and FMT-BREAK-037's *Why* already makes the clause's inner layout formatter-only. No rule covers constructor-initializer layout, including FMT-BREAK-010's existing move. Both are therefore new-rule candidates (below), not changes of an existing rule.
- FMT-INDENT-034: not contradicted. It places continuation lines, and the joins remove two of them; the comment-blocked cells keep it.
- FMT-BLANK-011: a `//` on its own line behind the colon or behind `where` gets a blank line above it (cells #955-10, #1639-12). That is today's output, specified, and unchanged, because the comment blocks the join. It is no defect of this run.

### Questions 10 and 11

- No node-level entry point of `ReihitsuFormatter` and no code fix changes, so no prediction is involved.
- No structural cause (see each issue).

### Follow-up candidates

1. **Header keyword gaps that no requirement owns** (`operator` → its type or operator token, `event` → its type, `delegate` → its return type). These exist only if the maintainer answers A to the `shape` question. Today's output is the *Before* above, observed with `scripts/format.sh` (idempotent). They are reachable through the CLI and rare. I recommend that the issue manager first check whether thoenissen/Reihitsu#1829 or #2102 (declaration-head joins) should take them as further inputs, before opening a new issue.
2. **New-rule candidates (P11):** an analyzer counterpart for the constructor initializer's layout (FMT-BREAK-010 and FMT-BREAK-055 together), and one for a constraint clause's inner layout (FMT-BREAK-037). No rule covers either today. I recommend not filing them unless the lead sees demand: both are formatter-only by stated design (FMT-BREAK-037 *Why*), and a new rule is escalation 5 anyway.
