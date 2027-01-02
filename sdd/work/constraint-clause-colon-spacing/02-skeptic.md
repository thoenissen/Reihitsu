Role: skeptic
Commit: 337f695d — the spec reviewed; this handover is the next commit
Verdict: output question

The premise holds and the draft's design is right; nothing in it has to be built differently. Before the tests, one input class the draft does not decide has to be decided — a clause whose `:` is not written yet, where a copy of RH6021 deletes the user's `{` — and output questions 1 and 2 need the missing neighbours below.

"Prototype" below is a throwaway clone outside the repository in which the RH6021 analyzer also visits the constraint clause; its diagnostics stand for RH6028.

## Premise

Real. Callers: the analyzer in a build or an IDE, and its code fix.

- On `main`, no rule reports the colon. `scripts/apply-fix.sh --diagnostics-only <ID>` over `where T:class`, `where T :class`, `where T  :  class`, and every declaration of RH6028-001, for RH6001, RH6002, RH6005, RH6006, RH6012, RH6021, RH6024, RH6025, RH6026, RH5110, and RH5104: only RH6021 on a base-list colon and RH5110 on the position of a clause. So RH6028 reports no gap a second time.
- The formatter decides the gap: `SingleSpaceSpacingRule.IsSpacedColonToken` names `TypeParameterConstraintClauseSyntax` (FMT-SPACE-009). `scripts/format.sh` over every spec example, then the prototype: no diagnostic left, second run unchanged. FC-013 and FC-014 do not apply.
- P11 asks for a rule of its own, not a wider RH6021. That holds: RH6021-002 pins `class F<T> : B where T:class` as not reported.
- Severity is low: layout only, and `src/` of this repository holds no such colon.

## Mechanism and candidates

_N/A._

## Breaking inputs

**1. A clause without a written colon (new; not decided by the draft).** The parser fills in a missing colon: a token of kind `ColonToken` with an empty span. RH6021's check is `IsKind(ColonToken)`, which the missing token passes. A base list and a constructor initializer exist only when their colon is written, so RH6021 never meets this; the constraint clause does, each time somebody types one. Run on the prototype through a throwaway test (`apply-fix.sh` refuses a fixture that does not parse):

| Input | Diagnostic | Action offered, result |
|---|---|---|
| `class C<T> where T{}` | empty span in front of `{` | `class C<T> where T : }` — the `{` is deleted |
| `where  T  {}` | empty span in front of `{` | `where  T : }` — the `{` is deleted |
| `where T  class` | empty span in front of `class` | `where T class` |
| `where T` + line break + `{` | empty span behind `T` | none |
| `where T class`, `void M<T>() where T;`, `class C<T> where`, `where T::X {}` | empty span | not run |
| `where T:{}` (colon written, constraint missing) | on the colon | `where T : {}` — correct |
| `where :class` (colon written, name missing) | on the colon | not run |

The cause is one: the colon is missing (`IsMissing`), not "the file has a syntax error". The last two rows have a written colon and hold as RH6021 holds for `class D:{}`, which it reports. The visible result is output question 4. Deleting a brace is a SHARED-FIX-003 violation under every answer.

**2. Trivia in a gap, both sides of the colon** (FC-003, FC-004, FC-005, FC-019, FC-020, FC-021). Prototype, LF and CRLF alike:

| Gap | In front | Behind |
|---|---|---|
| nothing; several spaces; form feed; no-break space | reported, fixed (no-break space not run) | reported, fixed (form feed not run) |
| tab | reported, no fix until RH5601 ran | not run |
| line break | not reported, kept | not reported, kept |
| `/* */` on the colon's line | side not reported | side not reported |
| `/** */` on the colon's line | not run | side not reported |
| comment line of its own; `//` behind `T` with the colon below | side not reported, other side fixed | side not reported, other side fixed (`//` behind the colon: fix withheld, the line changes) |
| `#pragma`, `#if` with disabled text, `#region` | side not reported, other side fixed (`#region` not run) | side not reported, other side fixed (`#if`, `#pragma` not run) |
| multi-line `/* */` that ends in front of the colon | side not reported, other side reported, no fix | not run |

A comment anywhere on the colon's line withholds the fix, also behind the constraint (`where T:class /* c */`). Disabled text with a second clause (`#else where T:struct`) is not reported and stays. Inputs: `where T:/* c */ class`, `where T /* c */:class`, `where T:class // note` are each reported and get no action.

**3. Parents** (FC-016, FC-027): class, struct, interface, record, record struct, delegate, method, local function, union, and extension block are in the draft. Also run and correct: a top-level local function, a `partial` method without a body, an override with `where V:default`, a nested type. Every clause kind of constraint works the same, because only the colon is read.

**4. Several colons on one line** (FC-008, FC-026), Fix All. Prototype, seven actions, converged:

```csharp
class C<@class, T, U>:B where @class:class where T:@class where U  :  global::System.IDisposable
```
gives, together with RH6021's own colon,
```csharp
class C<@class, T, U> : B where @class : class where T : @class where U : global::System.IDisposable
```

**To cover** (no existing test pins RH6028, "none found" for all; the counterpart is `RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests`):

- the spec examples, both line endings; the form feed in front and the no-break space behind the colon;
- every row of table 1 that has an action, the row with the written colon and missing constraint, and one missing colon at a line end;
- the cells of table 2, the "not run" ones included;
- input 4 as the Fix All scenario, and `where V:default`;
- RH6028 rows in `SpacingNextToCommentsTests`, next to RH6021's in each of its tables;
- formatter output raises no RH6028, as `RH6021ColonsMustBeSpacedCorrectlyFormatterTests` does for RH6021.

Already pinned, no new test: the gap the formatter writes (`ConstraintClauseColonSpacingTests`), RH6021's silence on the constraint colon (RH6021 tests), titles and README row (`AnalyzerPackageMetadataTests`). FC-046 does not apply: one node, constant work.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH6028, code fix with Fix All, resources | must change (new) |
| Rule page, package README row, spec index, `Reihitsu.sln`, `.editorconfig` | must change |
| RH6021 reports and fix results | must stay |
| RH5110, RH6025, RH5104 | must stay |
| Formatter, CLI, Playground | not involved |
| `Reihitsu.Core` | not involved: `AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing` already makes the decision |

## Refuse option

- **No rule** (question 1, option C): saves about 175 lines, mostly the frame every rule has, and leaves analyzer-only projects without a report. The class is not rare syntax, only rarely written tight.
- **Report without a fix**: no gain; the fix is a whitespace edit with an existing base.
- **Refuse inside the rule**: a missing colon, one `IsMissing` check (question 4).
- **Declare a shape unsupported**: not an option; the formatter has no special case here that it would delete.

Recommended: the rule as drafted.

## Output questions

Questions 1 to 3 of `01-spec-author.md` stand, with these additions, and question 4 is new.

**1 · addition.** The issue proposes that the fix hands the layout to the formatter. Dropping that is visible for a wrapped clause, so the question should offer it. For the input

```csharp
class D<T>
    where T
        :class
{
    int _a;
}
```

A (recommended) gives
```csharp
class D<T>
    where T
        : class
{
    int _a;
}
```

D — reported as in A, but the fix writes what the formatter writes for the clause:
```csharp
class D<T>
    where T : class
{
    int _a;
}
```

Why A: the diagnostic is about a space, so the fix changes only spaces, as the fix for a base-list colon does.

**2 · addition: the other side of the boundary.** The question shows no comment next to a wrong gap on the colon's own line:

```csharp
class F<T>
    where T:/* c */ class
{
}

class G<T>
    where T:class // note
{
}
```

Before (`main`): not reported, no fix offered.

After, A (recommended): both colons are reported, and no fix is offered until the comment stands on a line of its own.

After, B: `F` is not reported, because a comment stands next to its colon; `G` is as in A.

Why A: the gap in front of the colon is wrong whatever stands behind it, and no fix changes a line that holds a comment.

**4 · RH6028 (new rule) · Generic type constraint colons must be spaced correctly — the colon is not written yet**

Input, code that does not compile because it is still being typed:
```csharp
class C<T> where T{}

class D<T> where T:{}
```

Before (`main`): neither is reported by a spacing rule; the compiler reports its own errors.

After, A (recommended): `C` is not reported. In `D`, whose colon is written, the colon is reported, and the fix gives
```csharp
class D<T> where T : {}
```

After, B: as A for `D`; `C` is reported as well, at the empty position behind `T`, and no fix is offered.

Why A: there is no colon whose spacing could be wrong, and the compiler already says that it is missing.

## Internal choices

- **Spec, missing colon.** After the answer to question 4, state it by its cause in RH6028-002 (A: a colon that the source does not hold MUST NOT be reported) with the input above. Not "a file with a syntax error": that would silence `D` too.
- **Spec, RH6028-005.** It says a same-line comment MUST NOT withhold the fix "as SHARED-SPACING-002 specifies", but its example shows only comments on other lines, and the change doc shows the opposite case. SHARED-SPACING-002 itself refers to SHARED-FIX-017, so nothing contradicts; recommend an example with `where T:/* c */ class` that is reported and offers no fix, so the test implementer does not read the sentence as an offered fix.
- **One copy or a shared base.** RH6021's `TryGetReplacement` and its analyzer's gap check would be copied line for line; only the node kinds differ. Recommend sharing them (FC-015), which RH6021's tests protect; the implementer picks the form.
- **The fix writes the gaps itself** (decision 1 in `00-lead.md`): agreed as a mechanism. Its visible part is the addition to question 1.
- Boundaries (question 12 of the role): RH6028-001 and RH6028-002 are stated by cause — the colon's clause, not the declaration or the constraint. No list besides the missing colon above.

## Issue goals

- "Its code fix delegates the layout to the formatter" — drop: it would also join wraps and move the clause, which RH5110 and the formatter own. Visible; question 1, options A and D.
- "Report and fix are withheld where a comment, directive, or disabled text stands in the gap (SHARED-FIX-003)" — change: decide each side on its own, as the sibling rules do. SHARED-FIX-003 withholds a fix, never a report. Visible; question 2.
- A new rule, a page, a spec, and a change doc — keep.

## Architecture findings

_None._ The copy of RH6021's fix would become one; see *Internal choices*.

## Follow-up candidates

- **RH6002 · Commas must be spaced correctly — the fix moves code where a comma is missing.** Same cause as breaking input 1, present on `main`: the rule reads commas the parser filled in. Damages user code: the two arguments become one name. Corpus: `no corpus hit`, because the input does not compile. Caller: the code fix in an IDE, on an argument list being typed. Run with the analyzer and fix of `main`:

  Input:
  ```csharp
  class C
  {
      void M(int a, int b)
      {
          M(a 2);
      }
  }
  ```

  Before (`main`): reported at the empty position in front of `2`, and the fix writes `M(a2 );`.

  After, A (recommended): not reported; the compiler reports the missing comma.

  After, B: reported, no fix offered.

  Why A: there is no comma whose spacing could be wrong. Also affected: `M(a"x")`, which becomes `M(a"x" )`, and `{1{2}}`, which becomes `{1{ 2}}`. The other spacing rules reported nothing at an empty position in a sample of incomplete statements; that sample is not complete.
