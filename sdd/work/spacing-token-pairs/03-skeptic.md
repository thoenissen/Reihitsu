Role: skeptic
Commit: 32e8b9d
Verdict: output question

The change is worth making and its premise holds. Five output questions are open; questions 3 and 4 are contradictions between the draft and unchanged requirements, found by running the code. With them answered, the run can proceed. All fixtures lay outside the repository and are deleted.

## Premise

Real, and reached by ordinary callers: `dotnet build` and the IDE run the analyzers on any file; no unusual input is needed.

- **Code.** RH6006 and RH6007 read only `GetWhitespaceBehind`; RH6009 reads only the character in front of the brace; RH6016's token test has no `::`; RH6001's keyword list has no `when`. No analyzer reads the gap in front of `switch`, `with`, or `when`, or next to a range's `..`.
- **Run.** RH6001 to RH6025 with `--diagnostics-only` on fixtures that hold every construct of RH6006-004/-005, RH6007-004, RH6026-001, and RH6027-001: none reports a front-side gap. Two different rules never report the same new gap: `int? [] n`, `int* [] p`, `j[0] [1]`, `List<int> ()`, `i++  switch`, and `operator + (` were included. The one gap two diagnostics share is the `{{` of RH6009-004.
- **Formatter agrees.** `scripts/format.sh --force` writes the decided form for each pair; a second pass is stable. Exceptions are output questions 3 and 4.
- **Severity.** The wrong gaps are rare (the first batch's count found none in `src/` or Scruffy). The issue's "occur throughout `src/`" is true of the constructs, not of the wrong spacing. That does not speak against the maintainer's answers.

## Mechanism and candidates

_N/A_ as a bug. Which bracket is tight is already decided by the syntax tree in `src/Reihitsu.Core/TightTokenUtilities.cs` (`OpensTightList`, private, built from `AttachedPartGapUtilities.IsAttachedPartGap`, `OpensKeywordParenthesis`, `OpensDelimiterOfNew`, `OpensListOfTypeOrDeclaration`). Compared with it, the drafts leave these members undecided or unnamed:

| Bracket | Helper says tight | Draft |
|---|---|---|
| `(` of an anonymous method's parameters | yes | in no requirement (question 1) |
| `(` of the `new()` constraint | yes | in no requirement (question 1) |
| `(` of a local function's parameters, of an extension block's, of a union's case types | yes | reported by RH6006-004, not named by answer 1 (question 1) |
| `(` of `__makeref`, `__reftype`, `__refvalue` | yes | not reported by answer 2 ("complete list"); only an unmarked example line of RH6006-005 says so |
| `[` of `new []`, `[` of `n? [0]` | yes | not reported, RH6022 and RH6016 do; stated |
| every other member | yes | reported, matches |

## Breaking inputs

**Classes that can reach the change:** FC-002, FC-003, FC-005, FC-007, FC-008, FC-013, FC-015, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-031, FC-046. No token is removed and no node is built, so *Both sides of a removed token*, *Tokens that touch*, *Picking the last element*, *Converted type*, and the ordering matrix do not apply; no column is computed.

**Defect 1 — a gap where one rule asks for a space and another forbids it** (SHARED-FIX-004, FC-007). Axis: every token in front of which a spacing rule forbids whitespace, directly behind a `{`; and every token behind which a rule forbids it, directly in front of `switch`, `with`, `when`.

| Member | Fails? |
|---|---|
| `{` + `;` (RH6003): `{; }`, `{;}`, `{;;}` | **yes** — question 3 |
| `{` + `}` | no, RH6009-005 excepts it |
| `{` + `,` `)` `]` `<` `>` `.` `?` `->` `::`, postfix `++`/`--`, a tight `(` or `[`, a range's `..` with a left bound | no compiling input has the pair |
| `{` + `(`, `[` (cast, collection expression, implicit element access), prefix operator, `..` without a left bound | no rule forbids the space |
| range's `..` + `switch` | no, RH6027-002 leaves that side to RH6026 |
| `(`, `[`, member-access symbol, prefix operator + the three keywords | no compiling input has the pair |
| RH6001's `when (` against RH6006's front side | no, the `(` opens a condition (RH6006-006) |

**Defect 2 — formatted code that a new diagnostic reports** (FC-013, SHARED-DIAG-010). Axis: construct of the `{` × language version. With C# 11 or later no formatted output held a `{` glued behind. With `--lang-version 10`, inside a one-line `$"..."`:

| `{` of | Formatter output | Reported by the draft |
|---|---|---|
| initializer, property pattern, accessor list | `{ X = 1 }` | no |
| anonymous object | `{X = 1 }` kept | **yes** |
| switch expression, `switch` statement | `{1 => 2, ...}`, `{case 1: ...}` kept | **yes** |
| lambda, anonymous method, `try`/`finally`, `checked`, `for`, nested block | `{i++; }` kept | **yes** |
| block the formatter itself adds: `if (i > 0) i++;`, `bool F() => true;` | **writes** `{i++; }`, `{return true; }` | **yes** |

The other rules of the change keep "formatted code raises no RH####" for every input run.

**Candidate inputs to cover.** Existing tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH60*AnalyzerTests.cs`; "none" means none found for the new behavior.

| Input | Pinned today |
|---|---|
| RH6006/RH6007: one input per list of -004/-005, on an identifier, `>`, `)`, `]`, a keyword, an operator symbol, `?`, `*`, a string literal in front (`"x" [0]`, `new int? [3]`, `operator + (`, `operator (int, int) (`, `n?.a [0]`, `n? [0] [1]`) | none |
| Both sides spaced, one side only; a space and a tab; bracket on its own line; `M ·` + line break + `(a)` | back side: `VerifyIssueIsDetectedAndFixed` of both; front: none |
| Trivia matrix for each front gap: `/* */`, `/** */` in front and behind the whitespace, `//` + line break, `#if`/`#pragma` in the gap (no fix; the bracket then starts its line, so no report) | back side: `SpacingNextToCommentsTests` and the `...WhenACommentIsOnALaterLine...`/`...DirectiveIsInTheGap` tests; front: none |
| Tight-looking neighbours that stay unreported: tuple type behind `new`/`operator`/`in`, cast, positional pattern in `is`, `case`, and an arm (`P (1, 2)when(b)`), `await (t)`, `static (x) =>`, `int (x) =>`, `stackalloc []`, `is [1]`, `[1] = 2` | none |
| A method named `when`: `when(1)` | none; ran: not a keyword token |
| RH6001/RH6026: `when` glued on both sides, in all three places; `when(b, 1) == (true, 1)`; `> 5when b`, `"a"when(b)`; Fix All of each rule | none |
| RH6026: every token of FMT-SPACE-039's list in front of `switch`; `} switch` chained; form feed, no-break space, space + tab (no fix while the tab stands); a comment on the same line outside the gap (no fix, SHARED-FIX-017) | none |
| RH6027: `[ ..2]`, `[1.. ]`, `( ..2)`, `(1.. )`, `(1.. , 2)`, `= ..5`, `b ? 1.. : ..2`, `r.End.. switch`, `1 .. ..2`, `1 .. .5`, `1 .. -n`, one side wrapped, a range in an interpolation hole | none |
| RH6009: `{{1, 2 }`, `{{{1 } } }` (three braces, one gap each), outer first, inner first, and Fix All; `{}`; `{ {}}`; `{` before a comment; a `{` in a hole of each string kind | front side: the hole tests; the interpolation braces stay pinned by `VerifyNoDiagnosticsForBracesOfNestedInterpolations` and `VerifyNoDiagnosticsForInterpolationBracesOfADoubleDollarRawString` |
| Many `(`/`[`/`{`/keywords with a comment next to each | extend `SpacingAnalysisCostTests` |

**Stale expected values:** `RH6009...AnalyzerTests.cs` lines 115, 217, 218, 246, 271, 335, 366 (`{1 }` results become `{ 1 }`). `RH6023...AnalyzerTests.cs` lines 971 and 983 hold `{1,2}` but run RH6023 alone and stay.

**Fix All of RH6009.** Both fixes of `{{1` insert at the same position. The RH6009 provider returns `WellKnownFixAllProviders.BatchFixer`, which merges independent edits; RH6016's provider returns `DocumentOrderFixAllProvider` because its fixes share a gap, as its remark states. SHARED-FIX-002 asks for one application, so the test must be a single Fix All, not repeated ones.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH6001, RH6006, RH6007, RH6009, RH6016; new RH6026, RH6027 | must change |
| RH6003 | must stay under question 3 A; changes under B |
| Code fixes RH6009 (both sides), RH6026, RH6027 | must change / new |
| Code fixes RH6001, RH6006, RH6007, RH6016 | not involved: they act on the reported span or token; `RemoveWhitespaceRunCodeFixProviderBase` brackets the gap around the run, so it serves a front-side run |
| Fix All | must change for RH6009; others not involved |
| Formatter | must stay, except under question 4 A (`InitializerBraceSpacingRule`, FMT-SPACE-037) |
| `Reihitsu.Core` | the shared predicates are read from here (*Architecture findings*) |
| CLI, Playground | not involved |
| Rule pages, resources, `.editorconfig`, package README | must change; the spec author's list is complete |
| Specs | `RH6010.md` line 18, "The whitespace after a closing brace — no analyzer rule checks it", becomes wrong with RH6026 (`}switch`) and is not in the diff |

## Refuse option

- **Report nothing** (P11 allows it): no cost, but the maintainer chose the reports with answers 1 to 9.
- **Report without a fix**: saves little; each fix edits one gap.
- **`{` in front of `;`**: not reporting it costs one token-kind test; the class is rare, since RH3102 reports every empty statement (question 3 A). Withholding only the fix does not help: the two reports would still contradict each other.
- **One-line interpolations before C# 11**: not reporting them needs the language version and the hole's position in the analyzer (question 4 C); widening the formatter's one condition is cheaper (4 A).
- **Declaring a shape unsupported**: no option. No shape here costs a formatter guard that a refusal would delete.

## Output questions

The spec author's question is widened as question 1; the lead's second open point is question 2.

**1 · RH6006 · Opening parenthesis must be spaced correctly — a space in front of the parentheses the first batch did not name**

Input:
```csharp
using System;

class C<T>
    where T : new ()
{
    int M(int a)
    {
        int L (int b)
        {
            return b;
        }

        Action<int> d = delegate (int x)
                        {
                        };
        Func<int, int> f = static (x) => x;

        d(a);

        return f(L(a));
    }
}

static class E
{
    extension (string s)
    {
    }
}

union U (int, string);
```

Before (`main`): not reported.

After, A (recommended): all five are reported — a local function's parameters, an anonymous method's parameters, an extension block's parameter, a union's list of types, and the `new()` constraint. With the first batch's answers the list is complete.
```csharp
using System;

class C<T>
    where T : new{|RH6006: |}()
{
    int M(int a)
    {
        int L{|RH6006: |}(int b)
        {
            return b;
        }

        Action<int> d = delegate{|RH6006: |}(int x)
                        {
                        };
        Func<int, int> f = static (x) => x;

        d(a);

        return f(L(a));
    }
}

static class E
{
    extension{|RH6006: |}(string s)
    {
    }
}

union U{|RH6006: |}(int, string);
```

The code fix deletes the reported whitespace:
```csharp
using System;

class C<T>
    where T : new()
{
    int M(int a)
    {
        int L(int b)
        {
            return b;
        }

        Action<int> d = delegate(int x)
                        {
                        };
        Func<int, int> f = static (x) => x;

        d(a);

        return f(L(a));
    }
}

static class E
{
    extension(string s)
    {
    }
}

union U(int, string);
```

After, B: as A, but the anonymous method's `delegate (int x)` is not reported.
```csharp
using System;

class C<T>
    where T : new{|RH6006: |}()
{
    int M(int a)
    {
        int L{|RH6006: |}(int b)
        {
            return b;
        }

        Action<int> d = delegate (int x)
                        {
                        };
        Func<int, int> f = static (x) => x;

        d(a);

        return f(L(a));
    }
}

static class E
{
    extension{|RH6006: |}(string s)
    {
    }
}

union U{|RH6006: |}(int, string);
```

After, C: none of the five is reported.

In every option, a lambda's `static (x)` is not reported, and a method's `int M (int a)` is.

Why A: each of these parentheses belongs to the name or keyword in front of it as a method's does, and the formatter already writes all five without the space.

---

**2 · RH6027 (new) · Range operators must be spaced correctly — the side of a range that has no bound**

Input:
```csharp
using System;

class C
{
    static int N(Range r)
    {
        return 1;
    }

    void M(int[] a, bool b)
    {
        var c = a[ ..2];
        var d = a[1.. ];
        var e = N( ..2);
        var f = N(1.. );
        var g = (1.. , 2);
        var h = b ? 1.. : ..2;
        var i = a[ .. 2];
    }
}
```

Before (`main`): the space in `c` and in front of the `..` of `i` is reported by RH6007, in `d` by RH6008, in `e` by RH6006, and in `g` by RH6002. The space in `f` and those in `h` are not reported.

After, A (recommended): RH6027 reports only a side that has a bound, here the `2` of `i`. The other spaces are reported as before.
```csharp
using System;

class C
{
    static int N(Range r)
    {
        return 1;
    }

    void M(int[] a, bool b)
    {
        var c = a[{|RH6007: |}..2];
        var d = a[1..{|RH6008: |}];
        var e = N({|RH6006: |}..2);
        var f = N(1.. );
        var g = (1.. {|RH6002:,|} 2);
        var h = b ? 1.. : ..2;
        var i = a[{|RH6007: |}{|RH6027:..|} 2];
    }
}
```

After, B: RH6027 also reports a side without a bound when a bracket or a comma stands there, in addition to the other rules.
```csharp
using System;

class C
{
    static int N(Range r)
    {
        return 1;
    }

    void M(int[] a, bool b)
    {
        var c = a[{|RH6007: |}{|RH6027:..|}2];
        var d = a[1{|RH6027:..|}{|RH6008: |}];
        var e = N({|RH6006: |}{|RH6027:..|}2);
        var f = N(1{|RH6027:..|} );
        var g = (1{|RH6027:..|} {|RH6002:,|} 2);
        var h = b ? 1.. : ..2;
        var i = a[{|RH6007: |}{|RH6027:..|} 2];
    }
}
```

The code fixes of all reported rules together write `a[..2]`, `a[1..]`, `N(..2)`, `(1.., 2)`, and `a[..2]` in both options; `N(1.. )` becomes `N(1..)` under B only.

In both options, the spaces of `b ? 1.. : ..2` and of `Range r = ..5;` stay.

Why A: such a space belongs to the bracket or the comma, whose own rule reports it; `N(1.. )` stays unreported like the space in `N(1 )`.

---

**3 · RH6009 / RH6003 · Opening braces / Semicolons must be spaced correctly — an empty statement directly behind the brace**

Input:
```csharp
using System;

class C
{
    void M(int a)
    {
        if (a > 0) {; }

        Action f = () => {;};

        if (a > 1) { ; }

        Action g = () => {a++; };
    }
}
```

Before (`main`): RH6003 reports the space in front of the `;` in `{ ; }`, and its fix writes `{; }`; RH6010 reports the `}` of `{;}`. No `{` is reported.

After, A (recommended): RH6009 does not report a `{` directly followed by a `;`. RH6003 stays as it is.
```csharp
using System;

class C
{
    void M(int a)
    {
        if (a > 0) {; }

        Action f = () => {;{|RH6010:}|};

        if (a > 1) {{|RH6003: |}; }

        Action g = () => {|RH6009:{|}a++; };
    }
}
```

After, B: RH6009 reports that `{`, and RH6003 no longer reports the space behind a `{`; the fixes write `{ ; }`.
```csharp
using System;

class C
{
    void M(int a)
    {
        if (a > 0) {|RH6009:{|}; }

        Action f = () => {|RH6009:{|};{|RH6010:}|};

        if (a > 1) { ; }

        Action g = () => {|RH6009:{|}a++; };
    }
}
```

After, C: RH6009 reports `{; }` and RH6003 reports `{ ; }`; no spelling on one line satisfies both, and each fix undoes the other.

The `;` is the only token besides `}` for which this question arises; the list is complete.

Why A: `;` takes no space in front of it anywhere else on a line except behind a label, and an empty statement is reported by RH3102 anyway.

---

**4 · Formatter / RH6009 · Opening braces must be spaced correctly — a block inside a one-line interpolated string, C# 10 or earlier**

Input, compiled as C# 10:
```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) i++; })}";
        var b = $"{new {X = 1 }.X}";
        var c = $"{i}";
    }
}
```

Before (`main`): the formatter adds braces in `a` without the space, keeps `b`, and RH6009 reports nothing:
```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) {i++; } })}";
        var b = $"{new {X = 1 }.X}";
        var c = $"{i}";
    }
}
```

After, A (recommended): the formatter writes the space behind every such brace, except an interpolation's, so formatted code has nothing to report; RH6009 reports a brace without it, such as the one of `b` in the input.
```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) { i++; } })}";
        var b = $"{new { X = 1 }.X}";
        var c = $"{i}";
    }
}
```

After, B: the formatter stays as it is, and RH6009 reports what it writes; the RH6009 fix then gives the result of A, which the formatter keeps.
```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) {|RH6009:{|}i++; } })}";
        var b = $"{new {|RH6009:{|}X = 1 }.X}";
        var c = $"{i}";
    }
}
```

After, C: the formatter stays as it is, and RH6009 does not report a missing space behind such a brace there.

In every option, code compiled as C# 11 or later is not affected: there the formatter puts these blocks on lines of their own. An object initializer and a property pattern (`{ X = 1 }`) already get the space.

Why A: otherwise running the formatter creates a diagnostic, which no other spacing rule does.

---

**5 · RH6026 (new) · the title and message of the rule**

Input:
```csharp
class C
{
    int M(int i)
    {
        return i  switch
               {
                   1 => 2,
                   _ => 3
               };
    }
}
```

Before (`main`): not reported. After, the `switch` is reported, as already decided; open is the text.

| Text | After, A (recommended) | After, B |
|---|---|---|
| Title and message of RH6026 | `Keywords must be preceded by exactly one space` | `Keywords must be preceded by a space` |
| Name of its code fix | `Fix space in front of keyword` | `Fix space in front of keyword` |

Why A: `i  switch` already is preceded by a space, so B's message says nothing wrong is there; RH6005 says "Operator keyword must be followed by exactly one space".

For the lead, not part of the messages:

- **Question 1.** `02-spec-author.md` asks only about two of the five. The union's list and the extension block are reported by the draft although answer 1's "complete" list ("the parameters of a type or member") does not name them, exactly the case of the local function (decision 3). Input and result A compile; `format.sh` on the input gives result A. RH3004 reports the anonymous method anyway.
- **Question 2.** Input and fix result compile; `format.sh` gives the fix result. The marks of the existing rules are observed; RH6027's are proposed.
- **Question 3.** The draft violates an unchanged requirement: SHARED-FIX-004 forbids a fix that restores the code another rule's fix started from. Observed: `scripts/apply-fix.sh RH6003` rewrites `{ ; }` to `{; }`; RH6009-005 reports `{; }` and RH6009-004 writes `{ ; }`. The formatter writes no space there either, where it leaves the block on one line (C# 10, `$"{N(() => {; })}"` stays).
- **Question 4.** Decision 4 rests on the change doc's statement that `{new {X = 1 }.X}` "stays as written". The formatter also *writes* the shape itself, from code without the brace (observed with `--lang-version 10`, stable on a second pass). SHARED-DIAG-010 forbids a layout rule to report a shape the formatter keeps, and none of its named exceptions covers this; `squad/maintainer.md`, *Ask unless an example decides it*, asks for such a case. The precedent the change doc names, `({ A: 1 })`, is an entry of the deferred register, not a decision. Under A, FMT-SPACE-037 is widened from two node kinds to every `{` but an interpolation's, and the deferred entry `one-line-interpolation-block-brace-spacing.md` is settled. Under B or C, SHARED-DIAG-010 respectively RH6009-005 needs the exception written down.

## Internal choices

- **RH6006-006 is a list; state it by its cause.** Its cause is "the parenthesis opens something that is no list of the name, type, or keyword in front of it". The list misses `__makeref (a)`, `__reftype (r)`, `__refvalue (r, int)`, `await (t)`, `return (a)`, `case (3)`, and, until question 1 is answered, the five cases there. Recommendation: once answered, "every opening parenthesis RH6006-004 and RH6006-005 do not name", with today's list as examples. No output changes.
- **RH6007-005: the same**, "every opening square bracket RH6007-004 does not name". Its list is complete for code that compiles.
- **RH6009-005's exception** is stated as one token (`}`); under question 3 A its cause is "a token in front of which another spacing rule decides the gap", with `}` (RH6010) and `;` (RH6003) as the complete list.
- **RH6001-002, RH6026-001, RH6027-002** state their boundaries by a maintainer's complete list or by the cause; no change.
- **RH6010, first non-goal**: name RH6026 for a keyword behind the brace.
- **Change doc**, *RH6009 can report formatted code…*: rewrite with the answer to question 4; "stays as written" is incomplete today.

## Issue goals

- *New rules for `typeof (` and `::`*: dropped by answers 2 and 7 in favor of existing rules.
- *One new rule for `switch` and initializer braces*: replaced by RH6026 and RH6009 (answers 5 and 9).
- *RH6006/RH6007 for invocation and element access only*: widened by answers 1 and 3.
- No further goal needs to be dropped. `Closes` fits: every pair the issue names is covered.

## Architecture findings

- **Which token is a tight one has one owner, `TightTokenUtilities`, and the change is about to copy it.** `RH6016...Analyzer.IsMemberAccessSymbol` is already a private copy of `TightTokenUtilities.IsMemberAccessToken` (it accepts any dot; the helper lists the dot's parents), and adding `::` there would duplicate `IsAliasQualifier`. RH6006 and RH6007 need the lists of `OpensTightList`, whose three public parts and `AttachedPartGapUtilities.IsAttachedPartGap` exist; a private node-kind list in each analyzer would be a third statement next to FMT-SPACE-012/-034/-035/-043 and SHARED-TOUCH-002. Recommendation: read the public predicates and except `__makeref`, `__reftype`, `__refvalue`, `new[]`, and `?[` by name. No new type.
- **"The neighbour touches the `..` with a dot"** is private in the formatter's `RangeOperatorSpacingRule` (`TouchesWithADot`). RH6027-002 needs the same decision, so it belongs next to `IsRangeOperator` in `Reihitsu.Core` instead of being written twice.

Both stay far below escalation 9.

## Follow-up candidates

_None._
