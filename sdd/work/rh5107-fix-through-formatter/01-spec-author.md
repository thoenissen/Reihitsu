Role: spec author
Commit: d11585f
Verdict: shape question

My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. The issue body does propose an approach ("format the parameter list through `ReihitsuFormatter`, as RH5111 does"). I treated that as a proposal of an `agent-filed` issue, not as a decision.

## Summary

This is not a pure clarification. The issue's goal is that the fix lays out through the formatter with no column computation of its own. On the inputs below, that goal and today's fix output cannot both hold. `RH5107-003` specifies the hand-written edit as normative output: spaces up to the first parameter's column, or the comma's line removed while the next parameter keeps its own line. Whole-document formatting of the same parameter list gives a different result on five of eight probe inputs (a, b, c, d, h below). A fix that "lays out through the formatter" therefore either changes these outputs or keeps a layout decision of its own. Which one it does is visible output, so I wrote only the question and no spec diff. The full draft follows the answer.

The issue says "with RH5107-004 in place no known input produces a different result". That holds only for the comma's own line. It does not hold for the parameter list the fix would format.

## Changed requirements

_None yet (shape question pending)._

## Examples for the tests

_None yet._

## Examples checked

All fixtures are in `/tmp/rh5107/fix` (inputs, today's fix) and `/tmp/rh5107/fmt` (the same inputs after `scripts/format.sh`).

- `scripts/compile-fixture.sh /tmp/rh5107/fix`: 8 of 8 compile.
- `scripts/apply-fix.sh RH5107 /tmp/rh5107/fix`: 16 fixed under LF and CRLF, 0 of any other status. These are the "today" outputs quoted below.
- `scripts/format.sh /tmp/rh5107/fmt`: gives the "formatter" outputs quoted below.
- `apply-fix.sh --diagnostics-only` for RH5106, RH5108, and RH5109:
  - b is also reported by RH5108.
  - c is also reported by RH5109.
  - d is also reported by RH5106.
  - a and h are reported by no rule other than RH5107. RH5201 to RH5204 report nothing on the fixtures.

## Output questions

### Q1 (shape): what does the formatter-delegating RH5107 fix lay out?

**Inputs, today's fix (`RH5107-003`), and whole-document formatting.** Only the parameter list is shown. `class C { … }` and the empty bodies are omitted.

a. The comma's line holds only the comma, and the next parameter is not aligned (reported only by RH5107):

```csharp
void N(int a
       ,
    int b)
```

today:

```csharp
void N(int a,
    int b)
```

formatter:

```csharp
void N(int a,
       int b)
```

b. The first parameter is below the opening parenthesis (RH5108 also reports):

```csharp
void M(
    int a
    , int b)
```

today:

```csharp
void M(
    int a,
    int b)
```

formatter:

```csharp
void M(int a,
       int b)
```

c. Two parameters share a line in a multi-line list (RH5109 also reports):

```csharp
void M(int a, int b
       , int c)
```

today:

```csharp
void M(int a, int b,
       int c)
```

formatter:

```csharp
void M(int a,
       int b,
       int c)
```

d. The closing parenthesis is on its own line (RH5106 also reports):

```csharp
void M(int a
       , int b
    )
```

today:

```csharp
void M(int a,
       int b
    )
```

formatter:

```csharp
void M(int a,
       int b)
```

h. A later parameter is not aligned (reported only by RH5107):

```csharp
void M(int a
       , int b,
    int c)
```

today:

```csharp
void M(int a,
       int b,
    int c)
```

formatter:

```csharp
void M(int a,
       int b,
       int c)
```

e. Spacing inside a parameter:

```csharp
void M(int  a
       , int  b)
```

today:

```csharp
void M(int  a,
       int  b)
```

The formatter also writes `int a` / `int b`. Under option 1 the fix keeps `int  a` / `int  b` (`SHARED-FIX-013`: each part keeps its own code), so this case is the same under both options.

f and g: in the aligned shapes, which are the ones every `RH5107-003` example and the lambda example use, today's fix and the formatter agree.

**Why today's output looks wrong for the issue's goal.** In a through h, two components decide the layout of one parameter list:
- the fix uses the first parameter's column, or leaves the next line as written;
- the formatter uses `FMT-BREAK-011`, `FMT-BREAK-012`, and `FMT-INDENT-012`.

A fixed file and a formatted file then keep two layouts. Formatting the fix result still changes the list in a, b, c, d, and h.

**Requirement IDs:** `RH5107-003` (changes under option 1). Also `SHARED-FIX-006`, `SHARED-FIX-007`, and `SHARED-FIX-013`, plus `FMT-BREAK-011`, `FMT-BREAK-012`, and `FMT-INDENT-012`. `RH5109-003` is the model for option 1.

**Option 1 (recommended): lay out the whole parameter list.** The fix lays out the parameter list as the RH5109 fix does. The construct is the parameter list, from its opening through its closing parenthesis, and its parts are its parameters, laid out with `FormatNodeInDocumentAsync` in layout-only mode (`SHARED-FIX-013`, `FMT-PIPE-035`).
- Results: a, b, c, d, and h each give the "formatter" output above. e keeps the code inside each parameter. f and g are unchanged.
- `RH5107-003` is rewritten to name the construct and its parts instead of the column rule.

**Option 2: keep today's outputs.** The fix keeps changing only the comma's line, so `RH5107-003` stays as it is.
- The formatter cannot produce these results: today's output in a, b, c, d, and h is not the formatter's layout of any node the fix could pass.
- The fix therefore keeps its own column and line decision, and the issue's goal is dropped. The run would end with no production change, and the issue would be closed as not planned.

**Recommendation: option 1.**
- It is the only option that meets the issue's goal: the fix result equals the formatter's layout of the list. That is the issue's "Done when", read for the node the fix formats, because `SHARED-FIX-006` keeps a fix from formatting the whole document.
- It agrees with the RH5109 fix on parameter lists and with the RH5102 fix on argument lists.
- In b, c, and d the extra change is exactly what the RH5108, RH5109, or RH5106 fix would do.
- In a and h it aligns the parameters, as formatting the document does.

Options 1 and 2 change different outputs for the same inputs, so this is the maintainer's question.

## Internal choices

These are the recommendations the full draft will be written on. None of them changes visible output beyond what Q1 decides.

- **Keep `RH5107-004` (withheld when a comment stands behind the comma) unchanged.** Withholding a fix for a rare class is not in question (`sdd/policy.md`, *Code-fix coverage*). Offering the fix there would be a visible change that the issue does not ask for. The issue's "check before starting" names the documentation-comment relocation (`FMT-BREAK-012`), which a delegating fix would otherwise inherit. Alternative: offer the fix for `//` and `/* */` comments and accept the formatter's placement. That would be a separate output question, and I do not recommend it in this run.
- **Under option 1, the guard follows `RH5109-004`.** That means: a comment or directive in a gap of the list, or inside a parameter, withholds the fix. This widens today's guard, which looks only at the gap in front of the comma and behind it on its line, to the whole list. Widening it withholds the fix for a rare class (RH5035 reports every comment in a parameter list), so it is not in question. The PR names the class under `Review notes`. Alternative: keep today's narrower guard and rely on `SHARED-FIX-010` and the layout-only mode to keep the other comments. I chose not to, because RH5109 already states the list-wide guard for the same construct.
- **No change doc** if option 1 is answered "yes": the answer is recorded under `Maintainer answers`, and `RH5107-003` is rewritten as a requirement change in the spec. The lead decides whether the widened lane, a behavior change, needs one. Recommendation: write one, because `RH5107-003`'s output changes for inputs a, b, c, d, and h.
- **The rule page `documentation/rules/RH5107.md` stays.** What is reported and how to fix it do not change for the user in the normal (aligned) case.

## Follow-up candidates

- The RH5105, RH5106, and RH5108 fixes are hand-written text edits on the same parameter list, like RH5107's today. Their specs (`RH5105-003`, `RH5106-003`, `RH5108-003`) do not use `SHARED-FIX-007` or `SHARED-FIX-013`. If Q1 is answered with option 1, the same duplicate-decision finding applies to each of them. This is out of scope for #1758, so the lead may have it filed as an `agent-filed` issue. I have not checked whether their outputs diverge from the formatter.
