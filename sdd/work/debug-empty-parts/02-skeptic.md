Role: skeptic
Commit: 044c73c
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. The spec author's output questions 1 to 5 stay open. My views on them are under *Output questions* below. I add question 6.

## Premise

**Real, and reachable.** RH2006 and RH2007 run on any user project that references the analyzer package. Both call `DebugMessageTextAnalysisUtilities.IsMessageWithoutText` (`src/Reihitsu.Analyzer/Core/DebugMessageTextAnalysisUtilities.cs`, lines 27-44) on the syntax of the `message` argument. That method recognizes only: a constant (via `GetConstantValue`), a `ConditionalExpressionSyntax`, a `SwitchExpressionSyntax`, and the `string.Empty` field. A `+` concatenation that is not folded, a `??` expression, and an interpolated string with a non-constant hole all fall through to `IsStringEmptyField`, which returns false. So none of them is reported. Neither a code fix nor the formatter is involved.

The issue's statement "today's behavior is not a requirement either way" is only half true. SHARED-DEBUG-001 on `main` ends with "a message whose value is not known at compile time MUST be treated as having text, except the forms SHARED-DEBUG-002 and SHARED-DEBUG-003 name". That sentence already decides all three forms as having text, and SHARED-DEBUG-003's coverage sentence contradicts it. Either way the change alters visible output, so the change doc is required, and it exists.

Observed. I built a scratch project in `/tmp/skeptic2028/proj` that references `src/Reihitsu.Analyzer/bin/Release/netstandard2.0/Reihitsu.Analyzer.dll` and `Reihitsu.Core.dll` (net11.0) and ran `dotnet build -v q | rg "RH200[67]|CS\d+"`. There were no compiler errors. RH2006 was reported only on the lines marked `// RH2006`:

```csharp
using System.Diagnostics;

class Text
{
    public static string operator +(Text left, Text right) => "Combined text.";
}

class C
{
    const string Empty = "";
    const char Space = ' ';

    void M(bool condition, bool flag, string message, int value, object o)
    {
        Debug.Assert(condition, "" + string.Empty);
        Debug.Assert(condition, $"{string.Empty}");
        Debug.Assert(condition, null ?? "");
        Debug.Assert(condition, "" + null);                     // RH2006 (constant "")
        Debug.Assert(condition, "" + (object)null);
        Debug.Assert(condition, $"\t{string.Empty}");
        Debug.Assert(condition, $@"{string.Empty}");
        Debug.Assert(condition, $"""{string.Empty}""");
        Debug.Assert(condition, $"{{{string.Empty}");
        Debug.Assert(condition, message: "" + string.Empty);
        Debug.Assert(condition, "" + string.Empty, "detail");
        Debug.Fail("" + string.Empty, "detail");
        Debug.Assert(condition, "", "detail");                  // RH2006
        Debug.Assert(condition, $"{Space}");
        Debug.Assert(condition, "" + Space);
        Debug.Assert(condition, $"{(object)null}");
        Debug.Assert(condition, $"{$"{string.Empty}"}");
        Debug.Assert(condition, (Text)null + (Text)null);
        Debug.Assert(condition, "" + (Text)null);
        Debug.Assert(condition, $"{Empty}{null}");              // not constant: the null hole is not folded
        Debug.Assert(condition, "" + default(string));          // RH2006 (constant "")
        Debug.Assert(condition, $" {string.Empty}");
        Debug.Assert(condition, Empty ?? message);
    }
}
```

**Severity: lower than the change doc implies, but not only hand-written.** The issue calls the forms rare, and in hand-written code they are. But one of this repository's own code fixes produces them. RH3003's fix turns a message that RH2006 or RH2007 reports today into one they do not report:

`scripts/apply-fix.sh RH3003 /tmp/skeptic2028/fix` on

```csharp
using System.Diagnostics;

class C
{
    void M(bool condition)
    {
        Debug.Assert(condition, "" + " ");
        Debug.Fail("" + null);
    }
}
```

gives, under LF and CRLF alike, `Debug.Assert(condition, string.Empty + " ");` and `Debug.Fail(string.Empty + null);`. In the scratch project, RH2006 is reported on `Debug.Assert(condition, "" + " ")` and RH2007 on `Debug.Fail("" + null)`. Neither is reported on the two lines RH3003 writes. So today a Reihitsu fix hides an RH2006 or RH2007 diagnostic without adding text. SHARED-DEBUG-005 closes that. The change doc's *Why* could state this, which is internal text.

`Debug.Assert(condition, "", "detail")` and `Debug.Fail("", "detail")` are reported today, because the detail message does not count. So under the draft, `Debug.Assert(condition, "" + string.Empty, "detail")` and `Debug.Fail("" + string.Empty, "detail")` become reported too. That is consistent.

**Change doc and the triage comment.** The triage comment of 2026-11-29 on thoenissen/Reihitsu#2028 ends with the agent footer, so it is agent text (`sdd/policy.md`, *Issue intake*). `00-lead.md` already treats it that way. But the change doc still cites it as the decision in two places: *Why* ("Decided as option A of thoenissen/Reihitsu#2028") and the first *Decisions* entry ("recorded in the triage comment"). Both have to cite the maintainer's real answer once it is given.

## Mechanism and candidates

_N/A._ This is a behavior change. The dispatch the change extends is the `switch` in `IsMessageWithoutText`, which runs after `ValueTransparencyUtilities.SkipTransparentWrappers` (parentheses, `!`) and after the constant check. The node types the draft adds to it:

- `BinaryExpressionSyntax` of kind `AddExpression`. It qualifies only when the operator symbol is the predefined string concatenation (`string + string`, `string + object`, `object + string`), not a user-defined operator.
- `BinaryExpressionSyntax` of kind `CoalesceExpression`.
- `InterpolatedStringExpressionSyntax`, with its contents `InterpolatedStringTextSyntax` and `InterpolationSyntax` (and `InterpolationAlignmentClauseSyntax` and `InterpolationFormatClauseSyntax`). Its start token is one of `$"`, `$@"`/`@$"`, or `$"""`/`$$"""`, single-line or multi-line.

Recursion already exists for conditional branches and switch arms. The draft adds `+` operands, `??` operands, and hole expressions to it.

## Breaking inputs

Classes that can reach the change: FC-002 (the qualifiers "binds to the predefined string concatenation", "literal text … white space", and "right operand that is a `throw`"), FC-003 (both sides of each boundary), FC-006 (user-defined operators and conversions; the interpolated string bound to `Debug.AssertInterpolatedStringHandler` for `Debug.Assert` against `string` for `Debug.Fail`), FC-016 (sibling shapes, below), FC-022 (verbatim and raw interpolated strings, escapes in literal text), FC-027 (nesting and parents), FC-031 (the XML summary of `IsMessageWithoutText` lists today's forms and must change), and FC-034 (cover the issue's exact three forms, not a cousin). The trivia, code-fix, formatter, and unsupported-shape classes cannot reach the change: no code fix, no formatter phase.

**Matrix: Parents of the handled node.** The handled nodes are `+`, `??`, and the interpolated string. Parent, taken from the dispatch: the `message` argument, positional or named, or in the 3- or 4-argument `Debug.Assert` overload or the 2-argument `Debug.Fail` overload; a conditional branch; a switch arm; a `+` operand, left or right; a `??` operand, left or right; an interpolation hole; inside parentheses or behind `!`. The analyzer judges no other parent: a local that holds such a value stays "has text" (SHARED-DEBUG-001). Nesting: each form at the top, and each form inside itself (left-nested `+` chain, right-nested `a + (b + c)`, `??` chain, interpolation in a hole). Form: one line, and spanning lines (a multi-line raw interpolated string, whose literal text holds line breaks and indentation).

**Defect class found: a null constant whose user-defined implicit conversion to `string` runs.** I checked every member in the scratch project with this type:

```csharp
class W { public static implicit operator string(W w) => "Converted text."; }
```

I checked run-time values with `dotnet run /tmp/skeptic2028/run/run.cs`, a file-based app that prints each value in brackets.

| Member | Analyzer today | Under the draft | Run-time message | Holds? |
|---|---|---|---|---|
| top level `Debug.Assert(condition, (W)null)`, `default(W)`, `Debug.Fail((W)null)` | RH2006 / RH2007 | RH2006 / RH2007 | `Converted text.` | fails (pre-existing; SHARED-DEBUG-001 "a cast of null" demands it) |
| conditional branch `flag ? (W)null : ""` | RH2006 | RH2006 | `Converted text.` when `flag` | fails (pre-existing, SHARED-DEBUG-003) |
| switch arm `value switch { 1 => (W)null, _ => "" }` | RH2006 | RH2006 | `Converted text.` for 1 | fails (pre-existing, SHARED-DEBUG-003) |
| `+` operand `"" + (W)null` (binds to `string + string`, converting) | not reported | RH2006 | `Converted text.` | **fails, new member the draft adds** |
| `??` operand `(W)null ?? ""` | not reported | RH2006 | `""` | holds |
| hole `$"{(W)null}"` (no conversion; formatted as null) | not reported | RH2006 | `""` | holds |

The class is very rare: a type with an implicit conversion to `string`, cast from `null`, as a debug message. Question 6 asks about the new member. The pre-existing members are a follow-up candidate.

Candidate inputs. None of these is pinned by an existing test, except where named:

- **Issue forms (FC-034):** `"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""`, for RH2006 and RH2007. None found.
- **Concatenation, no text:** `string.Empty + string.Empty`; `string.Empty + null`; `"" + (object)null` (the `string + object` overload); the chain `string.Empty + " " + null`; right-nested `"" + (string.Empty + "")`; `("" + string.Empty)!`; with a conditional or switch part; the RH3003 fix outputs `string.Empty + " "` and `string.Empty + null`. None found. The constant `"" + " "` is pinned by `RH2006…Tests.VerifyNullEmptyAndWhitespaceMessagesTriggerDiagnostics` (#8) and the matching RH2007 test (#7).
- **Concatenation, has text:** `"" + message`; `string.Empty + value` (`int`); `"" + ' '` (question 5); `"" + (string)string.Empty` (a cast is not transparent, as `VerifyCastOfStringEmptyIsNotReported` pins for the top level); `(Text)null + (Text)null` and `"" + (Text)null` where `Text` declares `operator +(string, Text)` (user-defined, FC-002; note that RH1003's private `IsFlattenableAddition` decides by result type and would take the user-defined `+` for a concatenation, so it is not the same decision). None found.
- **`??`:** `null ?? ""`; `string.Empty ?? " "`; `null ?? null ?? string.Empty`; `"" ?? throw …` and `(string)null ?? throw …` (question 4); `(W)null ?? ""` (reported, correct). The other side: `message ?? ""`, `null ?? message`, `"" ?? message` (mirrors `true ? "" : message`, which `VerifyConditionalWithConstantConditionAndOneBranchWithTextIsNotReported` pins as not reported), and `message ?? throw …`. `flag ? "" : message ?? ""` is pinned as not reported (RH2006 tests, line 548).
- **Interpolation, no text:** one hole; several holes; a `null` hole (`$"{Empty}{null}"`, not folded today); white-space literal text `$" {string.Empty}"`; escapes judged by value, `$"\t{string.Empty}"` and `$" {string.Empty}"` (see *Internal choices*); verbatim `$@"{string.Empty}"`; raw single-line `$"""{string.Empty}"""`; raw multi-line with indentation; `$$"""{{string.Empty}}"""`; alignment and format (question 3); nested `$"{$"{string.Empty}"}"`; hole `(object)null`. RH2006 binds to the handler overload and RH2007 to `string`, so cover both rules. None found.
- **Interpolation, has text:** `$"{message}"`; `$"Value {string.Empty}"`; `$"{string.Empty}{value}"`; `$"{{{string.Empty}"` (literal text `{`); `$"{' '}"` (question 5). None found.
- **Argument position:** `Debug.Assert(condition, "" + string.Empty, "Detail")` and `Debug.Fail("" + string.Empty, "Detail")` are reported. `Debug.Assert(condition, "Text.", "" + string.Empty)` is not reported, because only the message argument is judged. `VerifyOnlyMessageArgumentIsChecked` and `VerifyStringEmptyIsJudgedOnlyAsTheMessageArgument` pin the lookup for the forms of today, so one new line per form is enough.
- **User-defined conversion:** `"" + (W)null`, as question 6 decides.

No existing test flips. I grepped both test files and the repository's own `Debug.Assert` and `Debug.Fail` calls (`rg` over `src` and `scripts`). No negative assertion and no self-hosting call uses `+`, `??`, or an interpolation with a hole that the draft would report.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `DebugMessageTextAnalysisUtilities` (shared by RH2006 and RH2007) | Must change, including its XML summary (FC-031) |
| `ValueTransparencyUtilities` | Must stay. `DoValueBranchesSatisfy` already gives question 4's option A for `[left, right]` |
| RH2006 and RH2007 analyzers | Must stay. They pass the message argument to the shared utility |
| Code fix, Fix All | Not involved: none exists |
| Formatter | Not involved |
| `Reihitsu.Core` | Not involved. No helper there decides string concatenation or interpolation text (`rg` for `BuiltinOperator`, `InterpolatedStringText`, `CoalesceExpression`, `IsNullOrWhiteSpace`) |
| Rule pages RH2006 and RH2007 | Must change. Done in 4c0aaef; no other copy of the sentence exists |
| Resources, titles, messages | Must stay |
| Specs, change doc | Must change. Done; *Why* and *Decisions* need the maintainer's answer (see *Premise*) |
| RH2006 and RH2007 tests | Must change: new tests only |
| Self-hosting scan | Must stay: nothing in the repository's own code is newly reported |

## Refuse option

- **Refuse (issue option B):** keep today's output. The draft's 004 and 005 would become one sentence stating that `??`, concatenations, and interpolations with non-constant holes have text, which SHARED-DEBUG-001 already says. Cost: spec only, no production lines.
- **The requested change, estimated:** three arms of the existing `switch` in one file, plus the operator-symbol check and a loop over the interpolation contents. Roughly 30 to 50 production lines, no new type, no new mechanism: it reuses the recursion and `DoValueBranchesSatisfy`.
- **Rarity:** the input class is rare in hand-written code, but RH3003's own fix produces it (*Premise*). The difference in cost is small.
- **Declaring a shape unsupported:** not an option. The change touches only analyzers; there is no formatter precheck or code fix that a declared shape could refuse, and no special case it would delete.
- **Narrower options:**
  - Question 2's option B, direct parts only. It costs more code than A, because it needs a second, non-recursive predicate next to the recursive one.
  - Reporting only `??` and `+`, not the interpolation. The issue rejects it, and it would split one reason.

I recommend the requested change, on the answers to the output questions.

## Output questions

On the spec author's questions:

- **Question 0** is settled in `00-lead.md`.
- **Questions 1 to 5:** I agree with every recommendation and add facts that support them:
  - Question 2: option A is also the cheaper implementation (see *Refuse option*).
  - Question 3: I confirmed by running it that `$"{string.Empty,4}|"` gives `[    |]`.
  - Question 4: option A follows from the helper that already exists. `"" ?? message` not being reported matches `true ? "" : message`, which an existing test pins as not reported. Option B would need a special case.
  - Question 5: option A needs no check beyond SHARED-DEBUG-001.
- **The second batch:** it should show RH3003's rewrite `"" + " "` → `string.Empty + " "` with question 1. The maintainer then sees that, under option B, a Reihitsu fix keeps silencing these rules.

**6 · RH2006 · Debug.Assert must provide message text / RH2007 · Debug.Fail must provide message text: a part that converts itself to text**

Input:
```csharp
using System.Diagnostics;

class Wrapper
{
    public static implicit operator string(Wrapper value) => "Converted text.";
}

class C
{
    void M(bool condition)
    {
        Debug.Assert(condition, "" + (Wrapper)null);
    }
}
```

Before (`main`): not reported.

After, A (recommended):
```csharp
        {|RH2006:Debug.Assert(condition, "" + (Wrapper)null)|};
```

After, B: not reported.

Both sides, the same under A and B. `Debug.Assert(condition, (Wrapper)null)` is reported today, and the draft keeps it. `Debug.Assert(condition, $"{(Wrapper)null}")` and `Debug.Assert(condition, (Wrapper)null ?? "")` are reported under the draft, and at run time their message is empty. The message of `"" + (Wrapper)null` at run time is `Converted text.`.

Why A: the part is judged exactly as the same code is judged as the whole message today. Whether a conversion like this gives text is better decided once for every position, in a separate change.

## Internal choices

- **Literal text of an interpolated string is judged by its value.** SHARED-DEBUG-005 says "whose literal text is empty or white space only". It does not say whether that means the source spelling or the value after escapes. The two give different results for `$"\t{string.Empty}"` and `$" {string.Empty}"`. Only the value reading is consistent with SHARED-DEBUG-001, which reports the constant `" \t\n"` by its value. So nothing visible is in question once questions 1 and 2 are answered A. I recommend adding "as `string.IsNullOrWhiteSpace` decides for its value" to the bullet, and testing an escape. `{{` stays text (`{`) under both readings.
- **Where the `throw` right operand of `??` is stated.** SHARED-DEBUG-004 states it locally and points to SHARED-DIAG-005 by analogy. The alternative is to extend SHARED-DIAG-005 to the `??` right operand. Its other users (RH1001, RH1002 through `EqualityComparerArgumentUtilities`, RH2001) do not judge `??`, so extending it changes nothing today, but it would make the rule apply to them later without a decision. I recommend keeping it local.
- **The user-defined `+` check.** It reads the bound operator symbol (`semanticModel.GetSymbolInfo(binary)`, a built-in operator on `string`), not the result type. A result-type check, as RH1003 uses, would treat the `Text` operator as a concatenation. This is a recommendation about which computed result to read, not about the implementation.

## Issue goals

thoenissen/Reihitsu#2028 is `agent-filed`.

- **Option A, its rule pages, and the replaced coverage sentence:** keep all three, subject to questions 1 to 5.
- **"Today's behavior is not a requirement either way"** is stale. SHARED-DEBUG-001 decides it as "has text" (see *Premise*). Dropping this statement changes no visible output.
- **"Priority is low: the forms are rare"** is overstated. RH3003's fix produces the forms from messages that RH2006 and RH2007 report today. This changes no output; it only affects priority.

No goal needs to be dropped.

## Architecture findings

_None._ The new forms reuse the one shared utility and the one `throw` helper. No second owner of the decision appears.

## Follow-up candidates

- **Output question, outside the run's issues (pre-existing):** RH2006 and RH2007 report a message that is a `null` constant of a type with a user-defined implicit conversion to `string`, as the whole message, a conditional branch, or a switch arm. At run time the conversion runs and supplies text. The table under *Breaking inputs* shows the class. In the follow-up's form:

  Input: `Debug.Assert(condition, (Wrapper)null);`, `Debug.Assert(condition, flag ? (Wrapper)null : "");`, and `Debug.Fail((Wrapper)null);`, with `Wrapper` as in question 6.
  Before (`main`): reported, RH2006 / RH2006 / RH2007.
  After, A: not reported; the user-defined conversion supplies the text.
  After, B: reported, as today.
  Why A: the message at run time is `Converted text.`.

  If question 6 is answered A, this follow-up also decides `"" + (Wrapper)null`. A cheap check reads the conversion the compiler applies (`SemanticModel.GetConversion(...).IsUserDefined`); it does not model it. The class is very rare.
- **New-rule candidate:** none.

Fixtures used: `/tmp/skeptic2028/` (scratch project, RH3003 fixture, run-time program). They are deleted after this handover.
