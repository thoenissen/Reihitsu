Role: spec author
Commit: 18ca29d
Verdict: shape question

No spec, change doc, ledger, index, or rule page is written yet: the questions below decide which constructs the two rules report, where, and what their fixes write. The rule IDs are proposals: RH5117 for thoenissen/Reihitsu#2145 and RH5118 for thoenissen/Reihitsu#2144, the next free numbers behind RH5116; `rg` finds neither ID in the repository.

The nine questions are numbered through both issues. *Before* was run on the committed tree with `scripts/apply-fix.sh --diagnostics-only` and `scripts/format.sh`; *After* is derived, not built. The line *For the lead* below a question is not part of it.

## thoenissen/Reihitsu#2145

### Changed requirements

_None yet._ The new spec RH5117 and one change doc follow the answers.

### Examples for the tests

_None yet._

### Examples checked

- Question 1, 2, 3, and 4 inputs — `scripts/compile-fixture.sh`: compile. `scripts/apply-fix.sh --diagnostics-only` with RH5206, RH5204, RH5107, RH5402, and RH5303 on the inputs of 1 and 2: only RH5206 reports, and only the one-line switch expression. `scripts/format.sh`: puts every arm of every input on its own line.
- Question 4, option B — `scripts/apply-fix.sh RH5206` gives exactly this output today, under LF and CRLF.
- Question 4, option A — compiles; the formatter changes only `1+2` in it.

### Output questions

**1 · RH5117 (new) · Switch expression arms must be placed on separate lines — which arms are reported**

Input:
```csharp
int a = x switch
        {
            1 => 10, 2 => 20,
            _ => 0
        };
int b = x switch
        { 1 => 10,
            _ => 0
        };
int c = x switch
        {
            1 => 10
            , _ => 0
        };
```

Before (`main`): nothing is reported by any rule. `reihitsu-format` puts every arm on its own line, with the comma behind the arm in front of it.

After, A (recommended) — only an arm that starts on the line on which another arm ends:
```csharp
int a = x switch
        {
            1 => 10, {|RH5117:2 => 20|},
            _ => 0
        };
int b = x switch
        { 1 => 10,
            _ => 0
        };
int c = x switch
        {
            1 => 10
            , _ => 0
        };
```

After, B — also an arm behind the opening brace:
```csharp
int a = x switch
        {
            1 => 10, {|RH5117:2 => 20|},
            _ => 0
        };
int b = x switch
        { {|RH5117:1 => 10|},
            _ => 0
        };
int c = x switch
        {
            1 => 10
            , _ => 0
        };
```

After, C — every arm that is not the first code on its line, so also one behind a comma that starts the line:
```csharp
int a = x switch
        {
            1 => 10, {|RH5117:2 => 20|},
            _ => 0
        };
int b = x switch
        { {|RH5117:1 => 10|},
            _ => 0
        };
int c = x switch
        {
            1 => 10
            , {|RH5117:_ => 0|}
        };
```

The three positions are complete: in front of an arm on its line stands another arm, the opening brace, or a comma that starts the line. A comment between two arms on one line changes nothing: the second arm is reported.

Why A: the rules for statements and using directives draw the same line; code behind an opening brace and a comma at the start of a line are mistakes of the brace and the comma, not of two arms sharing a line.

For the lead: touches the new RH5117, FMT-BREAK-008, FMT-BREAK-038, FMT-BREAK-060, and the RH5206 non-goal on shared lines; precedents are RH5103-001, RH5114-001, and RH5107 beside RH5109.

**2 · RH5117 (new) · Switch expression arms must be placed on separate lines — a switch expression on one line**

Input:
```csharp
int a = x switch { 1 => 10, 2 => 20, _ => 0 };
```

Before (`main`): RH5206 (*Switch expression braces should be anchored*) reports the whole switch expression; its fix also puts every arm on its own line.

After, A (recommended): RH5206 as today, and RH5117 as well:
```csharp
int a = x switch { 1 => 10, {|RH5117:2 => 20|}, {|RH5117:_ => 0|} };
```

After, B: RH5117 does not report a switch expression that stands on one line; RH5206 alone reports it, as today. A project that turns RH5206 off gets no diagnostic for it.

With both options, a switch expression over several lines is reported by RH5117 as question 1 decides:
```csharp
int b = x switch
        {
            1 => 10, {|RH5117:2 => 20|},
            _ => 0
        };
```

Why A: the braces and the arms are two mistakes — correcting the braces by hand leaves the arms on one line — and either fix corrects both.

For the lead: touches RH5117 and RH5206-001. The issue's own trigger example is this input. The marks assume 1A; with 1B or 1C the first arm is marked too. The other way was decided for an indexer with an expression body (`indexer-parameter-list-rules.md`: one mistake gets one diagnostic), which is why this is asked.

**3 · RH5117 (new) · Switch expression arms must be placed on separate lines — where the diagnostic is**

Input:
```csharp
int a = x switch
        {
            1 => y switch
                 {
                     2 => 3,
                     _ => 4
                 }, 5 => 6, _ => 0
        };
```

Before (`main`): not reported.

After, A (recommended) — one diagnostic on each arm that shares the line, the whole arm marked:
```csharp
int a = x switch
        {
            1 => y switch
                 {
                     2 => 3,
                     _ => 4
                 }, {|RH5117:5 => 6|}, {|RH5117:_ => 0|}
        };
```

After, B — one diagnostic on the whole switch expression, however many arms share a line:
```csharp
int a = {|RH5117:x switch
        {
            1 => y switch
                 {
                     2 => 3,
                     _ => 4
                 }, 5 => 6, _ => 0
        }|};
```

Why A: each mark names an arm that has to move, as for statements and using directives that share a line.

For the lead: touches RH5117. RH5103 and RH5114-002 mark each element; RH5102-002 and RH5206-002 mark the construct.

**4 · RH5117 (new) · Switch expression arms must be placed on separate lines — what one application of the fix writes**

Input:
```csharp
int a = x switch
        {
            1 => 1+2, {|RH5117:2 => 20|}, {|RH5117:3 => 30|},
              _ => 0
        };
```

Before (`main`): no RH5117. RH5206 reports the last arm's column, and its fix gives output B.

After, A (recommended) — the whole switch expression is laid out, and the code inside each arm stays as written:
```csharp
int a = x switch
        {
            1 => 1+2,
            2 => 20,
            3 => 30,
            _ => 0
        };
```

After, B — the whole switch expression is laid out, and the arms are formatted too:
```csharp
int a = x switch
        {
            1 => 1 + 2,
            2 => 20,
            3 => 30,
            _ => 0
        };
```

After, C — only the arm the fix is applied to moves (here `2 => 20`); Fix All moves both:
```csharp
int a = x switch
        {
            1 => 1+2,
            2 => 20, 3 => 30,
              _ => 0
        };
```

With A and B, a switch expression on one line also gets its braces on lines of their own. With C, it would keep them on the arms' lines.

Why A: one application finishes the layout, and the diagnostic is not about the code inside an arm; the argument-list and parameter-list fixes work the same way.

For the lead: touches RH5117, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-013, FMT-PIPE-035, and RH5206-003, whose fix formats the arms (option B).

### Internal choices

- The ID is RH5117, in the group of the "own line" rules (RH5114), not RH5208 next to RH5206; the alternative changes only the number.
- An interpolation that cannot hold a line break before C# 11 is not reported: SHARED-DIAG-011 decides it, as RH5206-004 does. Not asked.
- An arm behind a comment on the line of the arm in front is reported, because the formatter splits the line there (SHARED-DIAG-010, FMT-BREAK-060); the fix is withheld (SHARED-FIX-017). Not asked.
- RH5206 keeps what it reports and its non-goal; the non-goal will point at the new rule. Its rule page stays: "the rule never asks you to split arms apart" remains true of RH5206.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2144

### Changed requirements

_None yet._ The new spec RH5118 follows the answers, in the same change doc or its own; with 8A, the title of the RH5106 spec changes too.

### Examples for the tests

_None yet._

### Examples checked

- Question 5, 6, and 7 inputs — `scripts/compile-fixture.sh`: compile. `scripts/apply-fix.sh --diagnostics-only` with RH5101, RH5102, RH5106, and RH5204: no diagnostic; RH5203 reports only a misaligned argument. `scripts/format.sh` joins the `)` in every input.
- Question 7, option A — `scripts/apply-fix.sh RH5101` writes this layout for the same list with its first argument wrapped (`1+2` kept, `2` aligned, `)` joined), and `scripts/apply-fix.sh RH5106` does so for a parameter list.
- The formatter keeps the `)` behind a `//` comment on its own line, confirmed by running it.

### Output questions

**5 · RH5118 (new) · Closing parenthesis must be on line of last argument — the argument list of an attribute**

Input:
```csharp
[A(1, 2
    )]
class C
{
    void N()
    {
        M(1,
          2
          );
    }
}
```

Before (`main`): neither is reported. `reihitsu-format` moves both parentheses up.

After, A (recommended) — both are reported and fixed:
```csharp
[A(1, 2
    {|RH5118:)|}]
class C
{
    void N()
    {
        M(1,
          2
          {|RH5118:)|};
    }
}
```

After, B — only the call is reported:
```csharp
[A(1, 2
    )]
class C
{
    void N()
    {
        M(1,
          2
          {|RH5118:)|};
    }
}
```

With both options, "call" stands for the complete list of parenthesized argument lists: calls, `new C(…)`, `new(…)`, `: this(…)` and `: base(…)`, the base type of a primary constructor, and `with(…)` in a collection expression.

Why A: the mistake, the text, and the correction are the same, and a new rule can name both constructs from the start.

For the lead: touches RH5118 and FMT-BREAK-059, which covers both. B is what P11 in `sdd/README.md` says of the existing rule RH5101 (an attribute argument list is a different construct and gets a rule of its own), and RH5101, RH5102, and RH5203 leave attributes out.

**6 · RH5118 (new) · Closing parenthesis must be on line of last argument — an empty list, and a last argument over several lines**

Input:
```csharp
M(
 );
M(1,
  () =>
  {
  }
  );
```

Before (`main`): not reported. `reihitsu-format` writes `M();` and `});`.

After, A (recommended) — both are reported:
```csharp
M(
 {|RH5118:)|};
M(1,
  () =>
  {
  }
  {|RH5118:)|};
```
and the fix gives
```csharp
M();
M(1,
  () =>
  {
  });
```

After, B — only the second is reported; an empty list has no last argument:
```csharp
M(
 );
M(1,
  () =>
  {
  }
  {|RH5118:)|};
```

After, C — only the first is reported; a parenthesis below an argument that spans several lines may stay:
```csharp
M(
 {|RH5118:)|};
M(1,
  () =>
  {
  }
  );
```

After, D — neither is reported.

With every option, a parenthesis below a last argument on one line is reported, and one that a comment behind the last argument holds on its line is not:
```csharp
M(1, 2
  {|RH5118:)|};
M(1, 2 // c
  );
```

Why A: the rule for parameter lists also reports an empty list, and the formatter moves the parenthesis in both cases.

For the lead: touches RH5118, RH5106-001, and FMT-BREAK-059. SHARED-DIAG-010 decides the comment case.

**7 · RH5118 (new) · Closing parenthesis must be on line of last argument — what the fix writes**

Input:
```csharp
M(1+2,
    3
    {|RH5118:)|};
```

Before (`main`): no RH5118. RH5203 (*Multi-line arguments should be aligned*) reports `3`.

After, A (recommended) — the argument list is laid out, and the code of each argument stays as written:
```csharp
M(1+2,
  3);
```

After, B — only the parenthesis moves; RH5203 stays on `3`:
```csharp
M(1+2,
    3);
```

Why A: the fix of the rule for parameter lists lays out the whole list too, so one application gives the final layout.

For the lead: touches RH5118, RH5106-003, RH5101-003, SHARED-FIX-007, and SHARED-FIX-013.

**8 · RH5106 · Closing parenthesis or bracket must be on line of last argument — its text**

Input:
```csharp
void M(int a,
       int b
       {|RH5106:)|}
{
}
```

Before (`main`): title and message `Closing parenthesis or bracket must be on line of last argument`. The rule checks parameter lists only.

After, A (recommended): title and message `Closing parenthesis or bracket must be on line of last parameter`, also in the heading of the rule page and in the package's rule table.

After, B: unchanged.

What the rule reports and its fix stay the same with both options.

Why A: the rule covers parameters, and the new rule for arguments would otherwise have nearly the same text.

For the lead: this is the question the issue names. It changes no requirement, only texts.

### Internal choices

- The ID is RH5118, behind the proposal for the other issue; the alternative changes only the number.
- A bracketed list (`m[1,⏎2⏎]`) is left out: RH5307 already reports it. The closing parentheses of a tuple, of `typeof(…)`, and of a parenthesized expression are other constructs and become non-goals. Not asked.
- A comment, a directive, or disabled text in front of the `)` keeps the parenthesis from being reported (SHARED-DIAG-010, SHARED-JOIN-001). One elsewhere in the list keeps the report and withholds the fix, as RH5101-004 does; that is a rare input (`sdd/policy.md`). Not asked.
- RH5102's non-goal on the closing parenthesis stays; the reasoning of FMT-BREAK-059 ("no rule reports it") and FMT-BREAK-060 is corrected with the full draft.

### Follow-up candidates

_None._

## Whole run

### Output questions

**9 · RH5117 and RH5118 (new) · texts and severity**

Input: the two new rules. Before (`main`): neither exists.

| Text | After, A (recommended) | After, B |
|---|---|---|
| RH5117 title and message | `Switch expression arms must be placed on separate lines` | `Each switch expression arm must start its own line` |
| RH5117 code fix | `Place each arm on its own line` | `Place each arm on its own line` |
| RH5118 title and message | `Closing parenthesis must be on line of last argument` | `Closing parenthesis of an argument list must be on the line of its last argument` |
| RH5118 code fix | `Move closing parenthesis` | `Move closing parenthesis` |
| Severity of both | Warning, enabled by default | Warning, enabled by default |

The rows are complete, and each row can be answered on its own.

Why A: the texts follow RH5114 (*Using directives must be placed on separate lines*) and RH5106.

For the lead: with 1B or 1C, the RH5117 title of column B fits better and is then the recommended one, because the rule also reports an arm that shares its line with no other arm. With 8B, the RH5118 title of column B is the recommended one, because column A would nearly repeat the unchanged RH5106. With 4C, the RH5117 fix title becomes `Move the arm to its own line`.

### Notes

- Order of dependence: 1 decides the marks in 2 and the title in 9; 8 decides the RH5118 title in 9. All nine can be answered in one message.
- No intended fix, suspected cause, or hoped-for verdict was in the prompt.
