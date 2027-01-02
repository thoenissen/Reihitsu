Role: skeptic
Commit: d8d6e5ed
Verdict: output question

The confirmed rule is sound, and one requirement is the right place for it. The draft follows it, except in the points under *Corrections to the draft*. Questions 1 to 5 of the draft stay, with the missing rows below; two more outputs (6 and 7) and one page text (8) are open.

Nothing in the prompt asked for a particular verdict. The issue's own goals count for nothing here where the maintainer's answers replace them.

## Premise

Real. The code fixes decide one by one which conditional directives withhold them, and some of them damage another build today. Run on this commit (production code unchanged from `origin/main`), under LF and CRLF with the same result:

| Input | Command | Today |
|---|---|---|
| F1 below | `scripts/apply-fix.sh RH7104 <dir>` | fixed; with `X` defined, the result has CS0262 |
| F2 below | `scripts/apply-fix.sh RH8107 <dir>` | fixed; the `<returns>` text that the build with `X` needs is gone |
| F3 below | `scripts/apply-fix.sh RH4106 <dir>` | no fix offered |
| F4 below | `scripts/apply-fix.sh RH5601 <dir>` | fixed |
| F4 below | `scripts/apply-fix.sh RH6024 <dir>` | no fix offered, because of the tab; with spaces in place of the tabs: fixed |
| indented `#if` / `#endif` in a method | `scripts/apply-fix.sh RH6004 <dir>` | fixed |

F1 — another declaration of the type only in excluded code:

```csharp
namespace N;

partial class C
{
}

class D
{
}

#if X
public partial class C
{
}
#endif
```

F2 — the return type depends on the build; both builds compile:

```csharp
class C
{
    /// <summary>Runs</summary>
    /// <returns>The count</returns>
    public
#if X
        int
#else
        void
#endif
        M()
    {
#if X
        return 1;
#endif
    }
}
```

F3 — the same as F1 for a private name:

```csharp
namespace N;

partial class C
{
    private int Value;

    int Read() => Value;
}

class D
{
}

#if X
partial class C
{
    int Other() => Value;
}
#endif
```

F4 — `→` marks a tab:

```csharp
class C
{
    void M()
    {
#if DEBUG
→→M();
#endif
→→N();
    }

    void N()
    {
    }

    int P(int a)
    {
        return a+1;
    }
}
```

`scripts/format.sh` corrects the indented `#if` of RH6004 and the tab in front of `N();` of F4, so users of the CLI lose nothing there.

## Corrections to the draft

For the spec author, before the batch. C1 and C2 follow from the confirmed answers; C3 to C5 need no answer either.

- **C1 · A `partial` type with a declaration in excluded code (SHARED-FIX-009, *A type* and *A private member*).** The draft counts only "its declarations that the build compiles". F3 then becomes `_value`, and the build with `X` reports CS0103 (`scripts/compile-fixture.sh`). `main` withholds this fix, and confirmed row 2.3 ("private field, excluded code uses the name": no fix) demands that it stays withheld. Reading the excluded code is forbidden, so the place has to be wider. How wide is question 3.
- **C2 · RH5604 contradicts the rule.** RH5604-005 and the change doc say that the fix changes the whole file. SHARED-FIX-009 checks the smallest piece that holds every line break the fix *changes*. For a file whose only wrong line break stands in a method without a directive, the confirmed sentence gives exactly one output: fixed. The file is checked only when the wrong line breaks stand in several pieces. Recommendation: drop the RH5604 exception and keep the sentence.
- **C3 · The gap is a list that misses members (question 12).** The list names no start and no end of the file, no opening brace of a type or namespace, and no delegate outside a type. By its words, the blank line that RH5603 removes at the end of the file, and the ones RH5028 removes at its start, stand in no gap, so "the file, everything else" applies, and one `#if` in any method withholds both fixes. The handover's own table says "the gap", and today both are fixed. State the cause instead: a gap is everything between two neighbouring tokens, in front of the first, or behind the last token of the file, when no single member, type head, using directive, or other smallest piece holds both sides. Say also that a delegate counts as a type, as the handover's table treats RH5525, and a member when it is nested.
- **C4 · SHARED-FIX-015 excepts one case of a wider cause.** See question 7. It also still says that the RH5601 fix "replaces every tab it reports, and the other fixes are then offered", which the draft makes untrue.
- **C5 · SHARED-DIAG-008 gives a reason that is not true for two groups.** It allows silence "for a comment or another directive in the same place alike". RH5001 to RH5019 and RH3202 to RH3208 are silent for every directive but **do** report a comment in the same place (run for RH5002, RH5008, RH5011, RH5021, RH3202, RH3203, RH3208). Say "for every directive in the same place alike". Row 7 of question 4 is wrong for the same reason.

## Mechanism and candidates

_N/A._ (behavior change). The place where every fix passes is `ReihitsuCodeFixProviderBase`, which decides before registration.

## Breaking inputs

Classes that reach the change: FC-001, FC-003, FC-005, FC-006, FC-008, FC-016, FC-020, FC-024, FC-036, FC-044.

Class of C1 and F1, *code outside the checked piece decides whether the fix is safe*; the axis is what the fix depends on:

| Member | Draft | Holds? |
|---|---|---|
| private name, excluded declaration of a `partial` type in the same file (F3) | fixed, breaks | fails, regression |
| type parameter of a `partial` type, the same (RH4121) | fixed, CS0264 with `X` | fails, regression (`main`: no fix offered) |
| private name, excluded declaration in another file | fixed, breaks | fails; `main` too, read from `ExcludedCodeUtilities.GetReferenceScope`, not run |
| accessibility of a `partial` type (RH7104, F1) | fixed, CS0262 with `X` | fails; `main` too |
| field order, `[StructLayout]` on an excluded declaration (RH7109) | fixed, other layout with `X` | fails; `main` too |
| `<returns>` on a method whose return type depends on the build (RH8107, F2) | fixed, text lost for `X` | fails under 1A; `main` too |
| parameter, named argument in excluded code | fixed, CS1739 | fails (question 5) |
| implicit implementation (RH8201) | no fix offered | holds (RH8201-003) |
| private name or accessibility of a type that is not `partial` | as confirmed | holds: a directive that could make it `partial` stands in the type or next to it |
| RH2004 | as confirmed | holds: it reports no `partial` type or method, and offers no fix for other `partial` members |

Inputs for the test implementer, next to the rows of every question; "none found" means no existing test in the rule's test class:

| Input | Expected | Existing test |
|---|---|---|
| F1 to F4 | as answered | none found for F1, F2, F4; `RH4106PrivateFieldCasingAnalyzerTests` pins excluded names, not F3's place |
| RH5603 and RH5028, `#if` in a method only | fixed | none found |
| RH5603, `#endif` as the last directive of the file | no fix offered | line 317 of the RH5603 tests holds the shape |
| a group around three members; the middle one holds the diagnostic (RH6024), its branch compiled | fixed for the middle one, not for the outer two: no directive stands in or next to it | none found |
| the same group, private name of the type | no fix offered | none found |
| a file wrapped in one `#if NET` … `#endif`, fix inside a method in the middle | fixed | none found |
| local variable (RH4115), `#if` in a member that is not a neighbour | fixed | none found |
| a rename that changes two members of one type, `#if` in a third one | no fix offered (the type holds both) | none found |
| a comma between two enum members with an `#if` behind it, rename of the member in front | no fix offered, as a public name | none found |
| a nested type: `#if` in the outer type's own method, order of the nested type's members | fixed | none found |
| Fix All over one withheld and one offered diagnostic of one document, and of two documents | only the second | `BatchCodeFixTestsBase` scenarios hold no directive |

Existing tests that pin an offered fix next to a directive change on purpose, such as the RH6004 test with `{|#0:        |}#if FEATURE` and the partial-method test of RH4105 near line 777.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Code fixes, Fix All | must change, once in `ReihitsuCodeFixProviderBase`; the casing Fix All asks it per diagnostic |
| Analyzers RH3108, RH5601, RH5602, RH5604, RH7207, RH7302, RH7306, RH7307, RH7311 | must change (confirmed) |
| Analyzers RH3202 to RH3208 | open, question 4, row 5b |
| Formatter, CLI, Playground | must stay (confirmed) |
| `Reihitsu.Core` | must change only where analyzers share a guard with the formatter (RH3108, RH5601 to RH5604, RH7207): the formatter keeps its decision |
| `documentation/rules/general-notes.md` | open, question 8 |
| Rule pages | must stay; none names one of the exemptions that go |

## Refuse option

The change is itself the refusal, and the cheapest one: one check of where directives stand, in place of 14 retired requirements. No unsupported shape is worth declaring: `#if` is common code.

The one cost to watch is that every one of the 261 providers would have to say what it changes, which is a prediction (FC-044). `ReihitsuCodeFixProviderBase` already computes a fix's result to find the lines it changes (SHARED-FIX-017, `ChangesCommentLineAsync`). Reading the changed text from that result gives the piece for every fix without a list of providers. For names, `ExcludedCodeUtilities.GetReferringDocuments` already returns the files that can refer to a symbol, and `ConditionalGroupUnitUtilities.GetConditionalDirectives` finds the directives of a span.

Reach of the accepted row 2.4, for the record: thoenissen/Scruffy holds four conditional groups in four files of `Scruffy.Data` and `Scruffy.Services`, so almost no public name of these projects keeps its fix. All four stand in column 0, three inside a method and one around a field.

## Output questions

Questions 1 to 5 of `03-spec-author.md`, corrected, and three more. No row changes the formatter.

**1 · A change between two declarations.** The principle and option A stay. Two rows are missing:

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 7 | RH8107 · `#if` in the return type of the documented method (F2) | fixed, `<returns>` removed for every build | fixed, `<returns>` removed for every build | no fix offered |
| 8 | RH7301, and RH7302 when the `#endregion` carries no name · `#if` in a method of the type | fixed | fixed, only one region line changes | no fix offered when that method directly follows the line, otherwise fixed |

Recommendation: A, **row 7: B**. RH8107 is the one documentation fix that depends on the declaration (`void` or not), as the RH8201 fix depends on the base list (confirmed row 1.10). So RH8107 is checked against the member it documents, and the author's row 2 and the RH8107 example of SHARED-FIX-009 become "no fix offered"; another documentation rule, such as RH8301, takes their place.

**2 · Private names: an `#if` directly above the type.** Complete; A is right. Only the two sides shown exist, because a directive behind the type is the same case.

**3 · A `partial` type.** The principle has to ask about declarations that no fix can see, too. Replace the options:

- **A (recommended)** — A `partial` type is its compiled declarations in every file. For a change of a name or an accessibility, a `partial` type can be continued in any file of its project, so a conditional directive in any file of the project withholds it, as for a public name.
- **B** — All compiled declarations, and nothing more (the draft's A).
- **C** — Every fix that checks a `partial` type looks at every file of the project.

| Row | Input | Before (`main`) | After, A | After, B | After, C |
|---|---|---|---|---|---|
| 1 | RH7103 and the other order rules · `#if` in a method of another declaration | fixed | no fix offered | no fix offered | no fix offered |
| 2 | RH7109 · `#if` around `[StructLayout]` on another declaration | no fix offered | no fix offered | no fix offered | no fix offered |
| 3 | RH5412 and the other fixes of a type's head · as row 1 | fixed | no fix offered | no fix offered | no fix offered |
| 4 | private name · `#if` in another declaration | fixed unless the excluded code names it | no fix offered | no fix offered | no fix offered |
| 5 | private name or type parameter · another declaration only in excluded code of the same file (F3) | no fix offered | no fix offered | fixed; the other build breaks | no fix offered |
| 6 | the same in another file | fixed; the other build breaks | no fix offered | fixed; the other build breaks | no fix offered |
| 7 | RH7104 · an excluded declaration says `public` (F1) | fixed, `internal` added; the other build breaks | no fix offered | fixed; the other build breaks | no fix offered |
| 8 | RH7109 · `[StructLayout]` on a declaration only in excluded code | fixed; the other build gets another layout | fixed, as before | fixed, as before | no fix offered |
| 9 | private name of a `partial` type · `#if` in an unrelated file of the project | fixed | no fix offered | fixed | no fix offered |
| 10 | member order of a `partial` type · `#if` in an unrelated file of the project | fixed | fixed | fixed | no fix offered |

Row 6 before is read from the code, the others were run. Why A: confirmed row 2.3 rules B out for row 5, and C takes the order fixes from every `partial` type of a project for one very rare shape (row 8).

**4 · Diagnostics: an `#if` in a gap the formatter does not join.** Rows 1 to 4 hold (run with the rules RH5101, RH5105, RH5106, RH5108, RH5113, RH5118, RH5126, RH5128, RH5408, RH5505 with `#if`, `#region`, `#pragma`, and a comment: never reported). Rows 5 to 7 are wrong as written:

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 5a | RH3202 to RH3208 · any directive between the `=>` and the expression | not reported; with a comment there: reported | as before | reported for `#if`, no fix |
| 5b | RH3202 to RH3208 · an `#if` group that only partly lies between the `=>` and the `;` | not reported; with a `#pragma` pair in the same places: reported | reported, no fix | reported, no fix |
| 5c | the same · the whole group between the expression and the `;` | reported | as before | as before |
| 6 | RH5001 to RH5019, RH5021, RH5029 · any directive directly above the statement | not reported; with a comment there: reported | as before | reported for `#if`, no fix |
| 7 | rows 1 to 4 with a comment, rows 1 to 6 with `#pragma` or `#region` | not reported, except `#pragma` in row 5b | as before | as before |

Row 5b, input (RH3202):
```csharp
class C
{
    int F() => 1
#if X
        + 1;
#else
        + 2;
#endif
}
```

Row 5b is the one place where the `#if` itself is the reason for the silence, so the confirmed answer already decides it: reported, no fix. SHARED-BODY-001 and FMT-STRUCT-007's shared predicate keep it silent in the draft. Only the rule changes; the formatter keeps the member. Recommendation: A, with row 5b reported.

**5 · Parameters: a named argument in excluded code.** The table is missing; the principle is "a parameter's name can be used wherever its member can be called":

| Row | Input | Before (`main`) | After, A: the member | After, B (recommended): wherever the member can be called |
|---|---|---|---|---|
| 1 | RH4105 · public method, `c.M(Value: 1)` in excluded code of another type | no fix offered | fixed; the other build breaks | no fix offered |
| 2 | RH4105 · private method, the same call in another method of the type | no fix offered | fixed; the other build breaks | no fix offered |
| 3 | RH4105 · primary constructor, `new C(Value: 1)` in excluded code | no fix offered | fixed; the other build breaks | no fix offered |
| 4 | RH4105 · delegate, `f(Value: 1)` in excluded code | no fix offered | fixed; the other build breaks | no fix offered |
| 5 | rows 1 to 4 · an `#if` there that does not use the name | fixed | fixed | no fix offered |
| 6 | parameter of a lambda or a local function, type parameter of a method, local variable · `#if` in another member | fixed | fixed | fixed |

Rows 1 to 4 before were run; row 1 and row 3 after A give CS1739. Why B, against the draft: today the fix is withheld, so A would *add* a fix that breaks another build, and the maintainer said that risky fixes are no goal. The price, row 5, is the one the maintainer accepted for the name of the public method itself. A is what the confirmed sentence says word for word, so this has to be asked.

**6 · Fixes that change only the space on the line of an `#if` itself.** The handover lists RH6004 as decided. The confirmed sentence gives the draft's output, but its reason (other code in another build) does not reach a fix that touches no code, the rule is mainly about such lines, and its page names `#if`. So it has to be shown.

- **A (recommended)** — No exception: no fix offered; `reihitsu-format` still corrects the line.
- **B** — These fixes stay offered.

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 1 | RH6004 · an indented `#if`, `#elif`, `#else`, `#endif` | fixed | no fix offered | fixed |
| 2 | RH5601 · a tab between `#if` and its condition | fixed | no fix offered | fixed |
| 3 | RH5602 · spaces at the end of an `#if` or `#endif` line | fixed | no fix offered | fixed |
| 4 | the same on a `#pragma` line with no `#if` in the member or next to it | fixed | fixed | fixed |

Row 1, input:
```csharp
class C
{
    void M(int x)
    {
        #if FEATURE
        x++;
        #endif
    }
}
```

Row 1, after B:
```csharp
class C
{
    void M(int x)
    {
#if FEATURE
        x++;
#endif
    }
}
```

Why A: one rule without exceptions. No file of the corpus (this repository's `src/` and thoenissen/Scruffy) holds an indented `#if`.

**7 · A tab in a method that holds an `#if`.** A file with a tab gets no other fix until the RH5601 fix has replaced the tab. The new rule withholds that RH5601 fix in such a method, so one tab there blocks every fix of the file until somebody replaces it by hand or runs the formatter.

- **A (recommended)** — A tab that the RH5601 fix may not replace because of an `#if` blocks no other fix.
- **B** — The RH5601 fix stays offered next to an `#if`.
- **C** — As drafted.

| Row | Input | Before (`main`) | After, A | After, B | After, C |
|---|---|---|---|---|---|
| 1 | RH5601 · the tab in `M` (F4) | fixed | no fix offered | fixed | no fix offered |
| 2 | RH6024 · `a+1` in `P`, tab still in `M` (F4) | no fix offered until row 1 is fixed | fixed | no fix offered until row 1 is fixed | no fix offered |
| 3 | RH6024 · `a+b` in `M` itself, next to the `#if` | no fix offered until row 1 is fixed | no fix offered | no fix offered | no fix offered |
| 4 | RH6024 · `a+1` in `P`, a tab in a method without an `#if` | no fix offered until the tab is fixed | as before | as before | as before |

Why A: it is safe without a further check. Every fix that touches the place of such a tab is checked against a piece that holds the tab's piece, and so the `#if`, and is withheld anyway. It also replaces the draft's single exception for tabs on lines the formatter keeps.

**8 · The page `general-notes.md`.** Its last sentence on `#if` explains a missing fix by code "that another build configuration compiles differently". After this change, `a+b` in a method with an `#if` gets no fix, and the page does not say why.

Before: `A code fix is not offered where it would have to change code that another build configuration compiles differently; correct such code by hand so that every configuration stays correct.`

After, A (recommended):
```text
A code fix is not offered when an `#if`, `#elif`, `#else`, or `#endif` stands in the member, the type, or the block of `using` directives the fix would change, or directly next to it. A fix that changes a name is not offered when one stands anywhere the name can be used. Correct such code by hand so that every configuration stays correct.
```

After, B: unchanged.

Why A: it is the one general rule, in the one place where users look for it.

## Question tables

- **1**: checked against the providers that write trivia between declarations (RH50##, RH560#, RH73##, RH8###). Missing: rows 7 and 8. None to drop.
- **2**: one case, complete.
- **3**: checked against the fixes that read or write a whole type, and `ExcludedCodeUtilities.GetReferenceScope`. Missing: rows 5 to 10. None to drop.
- **4**: checked by running 26 rules with four kinds of trivia in the gap, and against `ExpressionBodyRewriteUtilities.BlocksRewrite`. Row 5 mixes three cases, rows 5 to 7 misstate the comment.
- **5**: no table in the handover; rows from the symbol kinds `GetReferenceScope` tells apart.
- **6, 7**: new, complete for the rules whose diagnostic can stand on a conditional directive's own line and for the one requirement that lets a tab block other fixes. The comment counterpart (SHARED-FIX-017) blocks only fixes that change the comment's own line, which the new rule withholds as well.

Outputs the handover treats as decided:

- RH5604-007, reported: agreed, it follows the answered pattern of RH5601-005 and RH5602-005, whose reason is the same.
- RH3004-008, a string line that starts with `#`: agreed, the pattern of confirmed row 1.11. SHARED-FIX-012 still covers the dangerous string inside a group.
- RH6004: not decided by its reason, question 6.
- RH5604 checks the whole file: not what the confirmed sentence gives, C2. RH8402 is named in the confirmed table, and top-level statements, file attributes, and namespace heads fall under its last row: agreed.

## Internal choices

Mine:

- Reading the checked code from the fix's result or from a span each provider states: `no`, both have to give the same piece. Recommendation: the result.

The spec author's:

- The rule in SHARED-FIX-009 or under a new number: `no`, only the place of the text.
- One requirement or two: `no`, the same.
- RH2004 is no change of accessibility: `yes`, `class C { }` without a modifier and an `#if` in another file: fixed under the draft, no fix offered under the alternative. It is resolved, not open: the confirmed rule names RH4###, RH2005, and RH2001, and no build can break. RH7104, which the handover does not mention, writes an accessibility as well and can break one: question 3, row 7.
- Every target framework counts as a loaded build: `yes` in principle, but an unchanged requirement (SHARED-FIX-003, compile errors) decides it.
- No rule page is changed: `yes`, the page is visible. Question 8.
- Code owners: `no`, no output.

## Issue goals

Every goal of thoenissen/Reihitsu#2589 that offers a fix although another build may break is dropped, as the maintainer's answers demand; the visible outputs are those of the confirmed tables. The pull request should say so.

## Architecture findings

_None._ for the structure. The rule is stated once; C2 and C4 are the two places where a second statement drifted from it.

## Follow-up candidates

- The two deferred entries the spec author names: agreed, check them when the run ends.
