Role: skeptic
Commit: 1a5af3a
Verdict: output question

Nothing in the draft speaks against making the change. Before the tests are written, the maintainer has to answer the spec author's four questions, one of them (question 1) with a case added, and one new question (5): the draft leaves a comment line above a constraint in the wrong column, which the recorded answer 6 does not show. The prompt carried no intended fix and no suspected cause.

How it was checked: a prototype of the three rules lies in `/tmp/proto` (the spec author's clone, outside the repository; its fixes call `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the clause as construct, the constraints as parts, and `keepsLinesAboveParts: true`, and refuse what `FindUnsupportedSyntax` finds in the clause). `scripts/apply-fix.sh`, `scripts/format.sh --force`, and `scripts/compile-fixture.sh` were run from there on 231 fixtures (12 gaps × 16 kinds of trivia, what stands in front of and behind the clause, the kinds of constraints) and on about a dozen targeted ones. All but one compile; that one is a `default` constraint outside an override, which does not matter here. "Observed" below means this prototype, or the shipped rule where one is named.

## Premise

Real. The analyzers and their fixes are the callers, and the formatter's side exists: `GenericConstraintLineBreakRewriter.LayOutConstraints` (FMT-BREAK-037) rewrites each reported shape, and no shipped rule reports one.

- The issue's case is rare in practice: `src/` holds 84 constraint clauses, none with two constraints, so none is wrapped (text search).
- FC-014 does not apply: a formatter phase owns the layout.
- FC-013 does not apply: after formatting the 231 fixtures, the three rules report nothing in any file the formatter accepts; every remaining diagnostic stands in a file it refuses. The wrap by width breaks no constraint clause (run with `--max-line-length 60` and `90`).
- The fixes hold: 272 `fixed` arms over the 231 fixtures under LF and CRLF, no `not-converged`, `no-progress`, `invalid-result`, or line-ending drift; no character other than whitespace differs between input and result; no result is reported by any of the three rules; formatting a result again leaves the clause as it is, apart from the code inside a constraint and the column of a `where` that RH5110 reports.

## Mechanism and candidates

_N/A_ for a mechanism (behavior change). The dispatch is one node kind, `TypeParameterConstraintClauseSyntax`. Its parents are the nine of `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter`: class, struct, interface, record (class and struct), union, extension block, method, delegate, local function. RH5128-001 names all of them.

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-007, FC-008, FC-016, FC-019, FC-020, FC-021, FC-027, FC-030, FC-046. No failing member under the draft's text, apart from the output that question 5 puts in question.

No existing test pins a cell for the new rules ("none found"). The formatter's side is pinned for FMT-BREAK-037 in `LineBreakRequirementTests`, titles and messages by `AnalyzerPackageMetadataTests`, and the texts by `AnalyzerResourcesTests` and `CodeFixResourcesTests`, so those need no new test.

**Trivia in a gap**, in a clause RH5129 reports (`class, IDisposable,⏎ new()` or one with a break inside a constraint). `F` = fix offered, `W` = withheld, `-` = not reported. Each row is one place; "own line" is the same for `/* */`, `/** */`, `//`, and `///`.

| Gap | `/* c */` on one line with both tokens | `/* c */` behind the front token, then a line break | `/* c */` in front of the back token, at its line's start | `// c` behind the front token | own line | `#pragma` | `#if` true, false, or with disabled text | `#region` |
|---|---|---|---|---|---|---|---|---|
| `where` – type parameter | W | F | W | F | F | F | F | W |
| type parameter – colon | W | F | W | F | F | F | F | W |
| colon – first constraint | W | F | W | F | F | F | F | W |
| first constraint – comma | - | W | W | W | W | W | W | W |
| comma – constraint on the same line (`class,¦ IDisposable, new()`) | - | F | W | F | F | F | F | W |
| comma – constraint on its own line (`class, IDisposable,¦⏎ new()`) | - | W | F | W | F | F | F | W |
| inside a constraint (`IDictionary<int,¦ string>`) | - | W | W | W | F | F | F | W |

In the row "first constraint – comma", RH5130 reports the comma as well, also without a fix. Most cells have an example in the specs; the ones without one that the test implementer should cover:

- `#region` in a clause: reported, no fix (the formatter refuses a region inside a member).
- `/* c */` in front of a constraint that starts its line (`IDisposable,⏎ /* c */ new()`): fixed.
- a comment that spans lines: `class, IDisposable, /* c⏎ d */⏎ new()` is reported without a fix; `class⏎ /* c⏎ d */ , new()` is reported by RH5130; `class /* c⏎ d */, new()` and `where T :⏎ /* c⏎ d */ class, new()` by none.
- a conditional directive in both builds. This is fixed in a build that defines `X`, and the `#else` branch stays as written:

```csharp
#define X
using System;

class C
{
    void M<T>()
        where T : class, IDisposable,
#if X
                  ICloneable, IFormattable,
#else
                  IConvertible, IComparable,
#endif
                  new()
    {
    }
}
```

**Further candidates**

- Held colon or held first constraint with a break only inside a constraint: `where T // c⏎ : class, IEquatable<⏎ T>` is reported, and the fix writes `: class,⏎ IEquatable<T>`, not one line.
- RH5128 behind a held colon: `where T // c⏎ :⏎ class, new()` becomes `: class,⏎ new()`.
- Every kind of constraint as first, middle, and last of three: `class?`, `unmanaged`, `notnull`, `new()`, a nested generic, a tuple argument, an alias-qualified name, `allows ref struct` (also broken between its words: `IDisposable, allows⏎ ref⏎ struct` becomes one line).
- Two clauses of one declaration on one line, both reported, and a Fix All over them: the second clause moves with the first one's fix.
- What stands behind the clause on its line: `{ }`, `;`, `=> 1`, `// e`, and a second `where`; none withholds the fix. A comment in front of `where` on its line (`void M<T>() /* d */ where T : class, IDisposable,⏎ new()`) withholds it.
- A `where` in column 0 and one far to the right: it keeps its column, and the constraints align to it.
- A tab that RH5601 reports anywhere in the file: no fix (SHARED-FIX-015).
- Fix All (FC-008) over a document that holds all three diagnostics, for each of the three providers.
- Cost (FC-046), in `WrappedListAnalysisCostTests`: a long constraint list, and a constraint with deeply nested type arguments, for the walk that looks for a line break inside a constraint.
- A local function in an interpolation needs no counterpart of RH5110-004: these rules report only where a line break already stands in the clause.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5128 to RH5130 | Must change (new) |
| Code fixes of the three rules, Fix All | Must change (new); one shared construct and part definition |
| `ConstructPartsCodeFixUtilities` | Must change only by the parts of a constraint clause |
| Formatter phases | Must stay; every result above comes from the unchanged formatter |
| RH5110 and its fix | Must stay |
| `Reihitsu.Core` | Not involved beyond its existing helpers (`AreSeparatedByEndOfLine`, `WouldJoinAcrossUnjoinableTrivia`) |
| Rule pages, package README, resources, `.editorconfig`, `Reihitsu.sln` | Must change |
| `general-notes.md` | Must stay; it covers a diagnostic without a fix |
| Tests | Must change: one analyzer and one formatter test class per rule, cost tests |

## Refuse option

- **No rule.** Saves about 660 production lines (the size of RH5125 to RH5127 with their fixes) and three diagnostics for a shape the corpus does not hold. The maintainer chose three rules in answers 1 and 2 knowing that, so it is not recommended.
- **Withhold the fix for every conditional directive in the clause.** It would need an extra guard, and the fix without it is right in every build, because it changes only whitespace. Not recommended.
- **Declare a comment, directive, or disabled text in a clause unsupported** (from `where` through the last constraint). Answer 6 already shows such clauses laid out, so the run has no open question here. The shape would delete the held-gap handling in FMT-BREAK-037 but would refuse clauses with an `#if` around a constraint, which multi-target code uses.
- No existing helper of `Reihitsu.Core` makes one of the rules' decisions as a whole.

## Output questions

The spec author's questions stay open; no unchanged requirement and no recorded answer decides any of them. My recommendation is theirs (A) in each. What to add before they are asked:

- **Question 1 (comment or directive in front of the comma): add the case below.** It is the one shape of this class that people commonly write, in code for several target frameworks: `allows ref struct` has to be the last constraint. Moving its comma up breaks the build without the symbol, so the author has to write the clause twice. In the build that defines the symbol:

  Input:
  ```csharp
  void M<T>(T value)
      where T : notnull
  #if NET9_0_OR_GREATER
                , allows ref struct
  #endif
  {
  }
  ```

  Before (`main`): not reported. The formatter leaves the file unchanged and reports it as unsupported in this build; in a build without the symbol it formats the file.

  After, A (recommended) — reported, no code fix offered:
  ```csharp
  void M<T>(T value)
      where T : notnull
  #if NET9_0_OR_GREATER
                {|RH5130:,|} allows ref struct
  #endif
  {
  }
  ```

  After, B — not reported.

  After, C (A for a comment or a `#pragma`, B for a conditional directive) — not reported here.

  The author can clear it like this, which no option reports and the formatter accepts:
  ```csharp
  void M<T>(T value)
  #if NET9_0_OR_GREATER
      where T : notnull, allows ref struct
  #else
      where T : notnull
  #endif
  {
  }
  ```

  Why A: RH5125 reports the same comma of an argument list, and the formatter already asks the author for the same rewrite.

- **Question 2 (constraints on one line below a comment): add the neighbour** `where // c⏎ T : class, new()`. It is not reported under either option, and the formatter leaves it unchanged. Option B would draw its boundary between this clause and the two of the question. Checked: RH5102 and RH5109 stay silent for `N( // c⏎ 1, 2)` and `void N( // c⏎ int a, int b)`, as the question says.
- **Question 3**: nothing to add.
- **Question 4 (texts)**: add one line that the three rules are warnings and enabled by default. The change doc lists it, no answer covers it, and every one of the 384 specified rules is a warning and all but one are enabled.

### 5 · RH5128, RH5129, and RH5130 · Column of a comment line above a constraint (new)

Input:
```csharp
void M<T>()
    where T : class, IDisposable,
        // c
              new()

void N<T>()
    where T : class, IDisposable,
// ICloneable,
        new()

void O<T>()
    where T :
    // c
        class, IDisposable,
        new()
```

Before (`main`): not reported, no fix. The RH5110 fix, when the `where` is misplaced too, and whole-document formatting write the output of option A.

After, A (recommended) — the comment line is aligned with the constraint below it:
```csharp
void M<T>()
    where T : class,
              IDisposable,

              // c
              new()

void N<T>()
    where T : class,
              IDisposable,

              // ICloneable,
              new()

void O<T>()
    where T :

              // c
              class,
              IDisposable,
              new()
```

After, B — the comment line moves by as many columns as its constraint, and one in column 0 stays there. This is what the draft states today (RH5129-005, "moves with the constraint"):
```csharp
void M<T>()
    where T : class,
              IDisposable,

        // c
              new()

void N<T>()
    where T : class,
              IDisposable,

// ICloneable,
              new()

void O<T>()
    where T :

          // c
              class,
              IDisposable,
              new()
```

The neighbour is the same under both: a comment line written in the column of its constraint stands in the constraint's column afterwards, as in the three clauses of answer 6. A directive keeps its column under both.

Why A: the comment ends up over its constraint, which is the layout answer 6 points to when it says that the RH5110 fix already writes it.

Evidence: B is the observed output of the prototype. A is the observed output with `keepsLinesAboveParts: false`, the mode the RH5110 fix uses; over the 231 fixtures, that switch changes no other result. In the specs, A changes one sentence of RH5129-005 and the reference to FMT-PIPE-037, which both of its readings allow (SHARED-FIX-013: "unless the rule's spec states that the formatter lays them out").

## Internal choices

**Whether the answers cover what the draft reads into them**

| Reading | Covered? |
|---|---|
| A conditional directive does not withhold the fix | Yes. Answer 6 asks about "comment or directive", and its reason (the RH5110 fix writes this layout for the same clause) gives one output: the RH5110 fix was run on a clause with `#if X` and disabled text and lays it out. SHARED-DIAG-008 and SHARED-FIX-009 agree, because the directive, its line, and the excluded code stay and no other build has to be worked out. Name both in the `Why` of RH5129-005 |
| A blank line between the colon and a comment line | Yes, but by an unchanged requirement, not by answer 6: RH5110-003 shows this very output |
| A constraint without room is formatted | Not by answer 5, whose text says the code stays as written. An unchanged requirement decides it: SHARED-FIX-013 with FMT-PIPE-035 (*A part that cannot keep its lines*). Record that as the basis. Observed: the case needs a comment or a directive inside the constraint, because every other line break there is joined |
| `class, /* c⏎ d */ new()` is not reported | Yes, by SHARED-COMMENT-012 |
| The construct is the clause, and a misplaced `where` keeps its place | This is visible, not internal, but decided: answer 1 says every fix lays out the whole clause, and SHARED-FIX-006 keeps a fix to the code its diagnostic is about. Keep it |
| The column of a comment line above a constraint | No. Question 5 |

**Boundaries stated as lists (no output change)**

- RH5129-005 says the fix is withheld "where one of the conditions every code fix has withholds it" and then lists two. The list reads as complete but leaves out conditions that apply too, such as a tab RH5601 reports (SHARED-FIX-015, observed), text another build compiles as code (SHARED-FIX-012), and a directive line that can be text of a string in another build (SHARED-FIX-018). State the cause (every condition the shared code-fix spec has for every fix) and mark the two bullets as examples. RH5128-004 and RH5130-004 then follow.
- RH5129-002 names "a clause whose first constraint or whose colon a comment or a directive keeps on a line of its own" and leaves out the type parameter. The cause is that nothing in front of the first constraint counts, which RH5129-001 already says for a line break without a comment. Restate it that way, if question 2 is answered A.

**Where the shared layout is stated.** Keep it in RH5129-004 and RH5129-005. One statement with two references cannot drift, and a `shared/` spec for three rules of one construct adds nothing.

## Issue goals

- "A new rule" for both mistakes: replaced by answers 1 and 2 (three rules). Visible, decided.
- "Commas start a line where nothing blocks their move": changed if question 1 is answered A. Visible, open.
- "Withheld where the layout would move a comment, directive, or disabled text (`SHARED-FIX-003`)": changed by answer 6; the fix is offered where the line stays as written. Visible, decided.
- "Delegates to `FormatNodeInDocumentAsync`, like RH5110's": a prescribed solution. It still holds, but with the clause as the target and the constraints as parts, not the declaration.
- "Widen RH5110" was rejected by the issue, and rightly so: by P11 the constraint list is a different construct.

## Architecture findings

_None._ The fixes read the formatter's result and predict nothing. The one decision an analyzer and the fix share, the gap a join cannot cross, has one owner in `SyntaxTriviaUtilities`.

## Follow-up candidates

- Both candidates of `01-spec-author.md` (a wrapped type parameter list; the column of a wrapped constraint) are P11 new-rule candidates, damage no user code, and have no corpus hit. Deferred register, as proposed there.
- Nothing new.
