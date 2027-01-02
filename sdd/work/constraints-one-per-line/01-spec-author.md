Role: spec author
Commit: 5f87b79
Verdict: shape question

No spec, change doc, or rule page is written yet: the answers below decide how many specs there are and what each one covers. The prompt and `00-lead.md` carry no intended fix. The issue's "one rule" is treated as a proposal (question 1).

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Every input below was written as its own file outside the repository and run on `main`.

- `scripts/compile-fixture.sh`: every clause input quoted here compiles.
- `scripts/format.sh`: every formatter output quoted here is the real one. It is also what a fix under the recommended options writes, except for the code inside a constraint (question 5).
- `scripts/apply-fix.sh --diagnostics-only` for RH5101, RH5102, RH5105, RH5107, RH5108, RH5109, RH5110, RH5125, RH5126, RH5127, and RH5203 on the clause inputs: no diagnostic. "Before: not reported" is therefore observed for all of them. RH5104 reports the comments that share a line with code.
- `scripts/apply-fix.sh RH5110` on the same clauses with the `where` in the wrong column: the outputs and the withheld fixes quoted in questions 5 and 6.
- Corpus (this repository's `src/` and `thoenissen/Scruffy` at 0a4f3f05): a text search of the `where` lines finds clauses with several constraints on one line, and no wrapped one.

## Output questions

The blocks leave out the surrounding `class C { … }` and the method's `{ }`. Marked spans are `{|name:…|}`. The rule numbers are not assigned yet, so each new rule is named by a working title:

- `lines` — "Constraints should either all be on one line or each on its own line"
- `comma` — "Comma must be on same line as previous constraint"
- `first` — "The first constraint should be on the same line as the colon"

### 1 · New rule · Constraints of a wrapped `where` clause — one rule or one per mistake

The issue proposes one rule for two mistakes: constraints that share a line in a wrapped clause, and a comma that starts a line. The neighbours have a rule per mistake:

| Mistake | Parameters | Arguments of a call | Arguments of an attribute | Constraints |
|---|---|---|---|---|
| Elements share a line in a wrapped list | RH5109 | RH5102 | RH5127 | the issue |
| A comma starts a line | RH5107 | RH5125 | RH5125 | the issue |
| The first element is below the opening token | RH5108 | RH5101 | RH5126 | question 2 |

Input:
```csharp
void M<T>()
    where T : class, IComparable<T>,
        IEquatable<T>, new()

void N<T>()
    where T : class
              , new()

void O<T>()
    where T : class
              , IDisposable, new()
```

Before (`main`): not reported.

After, A (recommended) — two rules; the last clause gets both diagnostics:
```csharp
void M<T>()
    where T : {|lines:class, IComparable<T>,
        IEquatable<T>, new()|}

void N<T>()
    where T : class
              {|comma:,|} new()

void O<T>()
    where T : {|lines:class
              {|comma:,|} IDisposable, new()|}
```

After, B — one rule, one diagnostic per clause:
```csharp
void M<T>()
    where T : {|lines:class, IComparable<T>,
        IEquatable<T>, new()|}

void N<T>()
    where T : {|lines:class
              , new()|}

void O<T>()
    where T : {|lines:class
              , IDisposable, new()|}
```

Under both options, every fix lays out the whole clause, so the code after the fix is the same:
```csharp
void M<T>()
    where T : class,
              IComparable<T>,
              IEquatable<T>,
              new()

void N<T>()
    where T : class,
              new()

void O<T>()
    where T : class,
              IDisposable,
              new()
```

Why A: parameters, calls, and attributes already have one rule per mistake, so a project can turn each off alone, and in `N` every constraint does have its own line.

### 2 · New rule · First constraint below the colon

The issue does not mention this case. The formatter moves such a constraint.

Input:
```csharp
void M<T>()
    where T :
        IDisposable

void N<T>()
    where T :
        class,
        new()

void O<T>()
    where T :
        class, new()

void P<T>()
    where T :
        class, IDisposable,
        new()
```

Before (`main`): not reported.

After, A (recommended) — reported by a rule of its own (`first`); with answer 1B, the one rule reports it instead. `P` breaks both rules:
```csharp
void M<T>()
    where T :
        {|first:IDisposable|}

void N<T>()
    where T :
        {|first:class|},
        new()

void O<T>()
    where T :
        {|first:class|}, new()

void P<T>()
    where T :
        {|lines:{|first:class|}, IDisposable,
        new()|}
```
and the fix writes what the formatter writes:
```csharp
void M<T>()
    where T : IDisposable

void N<T>()
    where T : class,
              new()

void O<T>()
    where T : class,
              new()

void P<T>()
    where T : class,
              IDisposable,
              new()
```

After, B — not reported: `M`, `N`, and `O` stay without a diagnostic. `P` is reported only for the constraints that share a line, and its fix writes the same code as under A.

In `O`, the fix gives each constraint its own line, because the formatter counts the line break behind the colon as a wrap. For an attribute, `[A(⏎1, 2)]` becomes `[A(1, 2)]`.

A first constraint that a comment or a directive keeps below the colon (`where T : // c⏎ class`) is not reported under either option, as RH5126 does it: the formatter keeps it there.

Why A: parameters, calls, and attributes each have this rule, and without it a layout the formatter never writes stays silent.

### 3 · New rule `lines` · Constraint behind the last line of a constraint that spans lines

Input:
```csharp
void M<T>()
    where T : IEquatable<(int, // c
                          string)>, new()

void N<T>()
    where T : IEquatable<
                  T>, new()
```

Before (`main`): not reported.

After, A (recommended) — reported whenever two neighbouring constraints share a line, also the last line of the one in front:
```csharp
void M<T>()
    where T : {|lines:IEquatable<(int, // c
                          string)>, new()|}

void N<T>()
    where T : {|lines:IEquatable<
                  T>, new()|}
```
and the fix writes (in `N`, the only line break is one the formatter joins, so the clause ends on one line):
```csharp
void M<T>()
    where T : IEquatable<(int, // c
                          string)>,
              new()

void N<T>()
    where T : IEquatable<T>, new()
```

After, B — reported only when two constraints start on one line: neither clause is reported.

The neighbours on each side are the same under A and B. This one is reported:
```csharp
void O<T>()
    where T : {|lines:class, IEquatable<
                         T>|}
```
and this one is not, because it holds only one constraint:
```csharp
void P<T>()
    where T : IEquatable<
                  T>
```

Why A: it is the answer given for attributes (RH5127, `}, 3)`), and `string)>, new()` is neither one line nor one constraint per line.

### 4 · New rules · Line break in front of the colon or behind `where`

Input:
```csharp
void M<T>()
    where T
        : class, new()

void N<T>()
    where
        T : class, new()

void O<T>()
    where T
        : class, IDisposable,
          new()
```

Before (`main`): not reported. The formatter joins all three.

After, A (recommended) — these line breaks are not reported. `O` is reported for its constraints only:
```csharp
void O<T>()
    where T
        : {|lines:class, IDisposable,
          new()|}
```
and its fix lays out the whole clause:
```csharp
void O<T>()
    where T : class,
              IDisposable,
              new()
```

After, B — a further rule reports them as well: the colon in `M` and `O`, and the `T` in `N`. The fix writes `where T : class, new()` for `M` and `N`.

The line break behind the colon is question 2. The list of line breaks is complete: behind `where`, in front of the colon, behind the colon, between constraints, and inside a constraint (question 3).

Why A: no constraint and no comma is out of place, so none of the titles describes it. It would be a rule of its own, which the issue does not ask for and no corpus file needs.

### 5 · New rules · What the fix does with the code inside a constraint

Input:
```csharp
void M<T>()
    where T : class, IEquatable< (int,int) >,
              new( )
```

Before (`main`): not reported, no fix. When the `where` is misplaced too, the RH5110 fix writes the output of option B for this clause.

After, A (recommended) — the code inside a constraint stays as written:
```csharp
void M<T>()
    where T : class,
              IEquatable< (int,int) >,
              new( )
```

After, B — the whole clause is formatted, as the RH5110 fix does it:
```csharp
void M<T>()
    where T : class,
              IEquatable<(int, int)>,
              new()
```

Under both options, a line break inside a constraint that the formatter removes is removed (`N` in question 3).

Why A: the diagnostic is not about the code inside a constraint; the fixes for parameters, calls, and attributes keep it for that reason.

### 6 · New rules · Comment or directive between the constraints

Input:
```csharp
void M<T>()
    where T : class, IDisposable,
              // c
              new()

void N<T>()
    where T : class, IDisposable,
#pragma warning disable CS0168
              new()

void O<T>()
    where T : // c
              class, IDisposable,
              new()

void P<T>()
    where T : class, IDisposable, // c
              new()
```

Before (`main`): not reported, no fix. The neighbours differ: the RH5110 fix is offered for `M`, `N`, and `O` when the `where` is misplaced too, and the fixes for parameters and attributes are withheld for a comment or a directive at these places of their lists.

After, under both options: all four clauses are reported, and `P` gets no fix, because the fix would split the line on which the comment stands, which no fix does.

After, A (recommended) — the fix is offered for `M`, `N`, and `O`, whose comment or directive keeps its line and stays in front of the same constraint:
```csharp
void M<T>()
    where T : class,
              IDisposable,

              // c
              new()

void N<T>()
    where T : class,
              IDisposable,
#pragma warning disable CS0168
              new()

void O<T>()
    where T : // c
              class,
              IDisposable,
              new()
```

After, B — no fix is offered for `M`, `N`, and `O` either; the diagnostics stay.

Why A: nothing the user wrote moves away from its constraint, and the RH5110 fix already writes this layout for the same clause.

## Internal choices

_None that a draft depends on yet._ Notes for the lead:

- Questions 1 to 4 decide the number of specs and what each one reports. Questions 5 and 6 decide the two fix requirements, what the fix writes and when it is withheld, which every new spec shares. They are in this batch because existing specs point both ways (RH5110-003 against RH5109, RH5126, and RH5127).
- Questions 3 and 5 follow recorded maintainer answers on attribute arguments (`sdd/changes/2027-01/attribute-argument-lines.md`, *An argument behind the last line of a multi-line argument is reported* and *The code inside an argument stays as written*). Those answers name other rules, and RH5110 does the opposite of question 5 on this same construct, so both are asked.
- A comma that a comment holds on a later line (`class // c⏎ , new()`) is a shape the formatter refuses (FMT-UNSUP-009), so no fix can be offered (SHARED-FIX-010). The issue proposes not to report it; RH5125-002 reports the same comma of an argument list without a fix. Whether it is reported, the location of the `lines` diagnostic, the texts, and files with a syntax error go into the change doc of the full draft, for the second batch.
- Not offered as an option: widening RH5110, which its non-goals exclude, or widening RH5107 or RH5125, whose titles name parameters and arguments. A constraint list is a different construct (P11).

## Follow-up candidates

- **A wrapped type parameter list is reported by no rule** (new-rule candidate, P11; outside the issue). Input `class B<T,⏎        U, V>`; the formatter joins it to `class B<T, U, V>`, and RH5107, RH5108, and RH5109 stay silent. It damages no user code. No corpus hit (text search of `src/` and Scruffy). By the follow-up filter it belongs in the deferred register, not in an issue.
