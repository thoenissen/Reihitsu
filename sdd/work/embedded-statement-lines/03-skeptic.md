Role: skeptic
Commit: 7b29db7
Verdict: #2250: output question; #2232: output question

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came along with the spawn were background only, and I did not act on them. I worked from `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the spec diff and change doc (`git diff origin/main -- sdd/specs sdd/changes`), and the code that decides each case.

Tools: every fixture lives under `/tmp/skep/` (deleted afterwards). I used `scripts/format.sh` (run twice wherever stability is claimed), `scripts/apply-fix.sh` (LF and CRLF, and the two arms always agreed), `scripts/apply-fix.sh --diagnostics-only`, `scripts/trace.sh`, and `scripts/compile-fixture.sh`, all on the tree at 7b29db7. No build or test run was needed.

## thoenissen/Reihitsu#2250

### Premise

The issue is real. Whole-document formatting (CLI) keeps an unbraced embedded statement on its owner's line. I confirmed the lead's intake with more owners and parents. On today's code, `scripts/format.sh` on `/tmp/skep/fmt` kept each of the following on one line:
- `foreach (var (a, b) in xs) x = false;` (the `ForEachVariableStatementSyntax` form)
- `await foreach (var y in ys) x = false;`
- `await using (d) x = false;`
- `for (…) for (…) x = i == j;`
- `while (a) a = false;` inside a `case 1:` section
- top-level `while (x) x = false;` and `do x = false; while (x);`
- `xs.ForEach(x => { while (a) a = false; });`
- `delegate { while (a) a = false; }`
- `do do x = false; while (a); while (b);`
- `A: B: while (a) a = false;`
- `D: do a = false; while (a);`

`while (x) checked { … }`, `unsafe { … }`, and `try { … } finally { … }` keep the keyword on the header's line, with the braces at 12. A second pass changed nothing.

Callers that reach the case:
- the CLI and whole-document formatting;
- every code fix that formats a node holding such a statement inside a lambda or anonymous-method block (change doc item 6).

The parts-based fixes (`ConstructPartsCodeFixUtilities`: RH5403, RH5404, RH5417, and the list fixes) keep statements as parts, so they do not reach it.

### Mechanism and candidates

_N/A_ (behavior change).

Dispatch facts for the candidate set:
- In Roslyn, the statements that own an embedded `Statement` are `WhileStatementSyntax`, `DoStatementSyntax`, `ForStatementSyntax`, `CommonForEachStatementSyntax` (`ForEachStatementSyntax` and `ForEachVariableStatementSyntax`), `UsingStatementSyntax`, `LockStatementSyntax`, `FixedStatementSyntax`, `IfStatementSyntax`, `ElseClauseSyntax`, and `LabeledStatementSyntax`. The draft's seven owners plus `if`, `else`, and a label are therefore complete.
- `checked`, `unchecked`, and `unsafe` statements take a block, not an embedded statement. As embedded statements themselves, they are "not a block" and move.

### Breaking inputs

Failure classes that reach the change:
- FC-003: both sides of each condition.
- FC-004, FC-019, FC-021: a comment in the split gap.
- FC-010: CRLF and a second pass.
- FC-012: neighbouring phases react to the new line, which shows in the switch bracing below.
- FC-013: analyzer clean on the new output.
- FC-016, FC-027: owners, parents, and nesting.
- FC-028: detached versus in-document formatting of a lambda.
- FC-030, FC-032: code fixes that format lambda bodies change their results.
- FC-040: a `/** */` in the gap.
- FC-017: two passes and both line endings in every test.

Applicable matrices: *Trivia in a gap* (gap A is the end of the header to the embedded statement; gap B is the end of the embedded statement to the `while` of a `do`), and *Parents of the handled node*, applied to the owner.

**A visible consequence the change doc does not list (see Q10).** FMT-SWITCH-003 counts "a line break that FMT-BREAK adds to a statement written on one line". Once a one-line loop in a switch section is split, its section is multi-line, so FMT-SWITCH-001 braces every section of that switch. Evidence:
- `format.sh` on the split form (`case 1:` / `while (a)` / `a = false;` / `break;` next to `case 2: a = true; break;`) braced both sections.
- Today, the one-line form keeps the switch unbraced.

The switch also braced in `/tmp/skep/pred/p1.cs`, where it was the only line that changed.

Trivia cells, gap A (`)` or `do` → first token of the embedded statement):

| Trivia | Today | Under the draft | Existing test |
|---|---|---|---|
| none, no space (`while (x)x = false;`) | kept | split | none found |
| one space | kept | split | none found |
| `/* c */` on the line (`foreach (…) /* c */ x = false;`) | kept | split behind the comment (FMT-BREAK-070 example) | none found |
| multi-line `/* p` ⏎ `q */` | kept | kept behind `*/` (example) | none found |
| `/** d */` (`while (a) /** d */ x = false;`) | the documentation-comment phase moves it: `while (a)` ⏎ blank line ⏎ `/** d */ x = false;` (trace: DocumentationCommentFormattingPhase, then BlankLinePhase), stable | unchanged: the gap already holds a line break when FMT-BREAK-070 runs. The draft's sentence "a comment between the header and the embedded statement stays behind the header" is not true for this cell (see Internal choices) | none found |
| `//` comment or directive | line break already there | kept (FMT-INDENT-004 column) | none found |

Trivia cells, gap B (end of the embedded statement → `while` of a `do`):

| Trivia | Today | Under the draft | Existing test |
|---|---|---|---|
| none, `/* d */` | kept on one line | the `while` gets its own line (FMT-BREAK-071 examples) | `ChainedContinuationKeywordTests.UnbracedDoWhileBodyStaysUnchanged` pins today's `do Foo(); while (x);` and must be updated |
| `/** e */` (`do x = false; /** e */ while (x);`) | kept, not moved by the documentation-comment phase | `x = false; /** e */` ⏎ `while (x);` | none found |
| multi-line `/* x` ⏎ `*/` | kept | kept (example) | none found |

The parents, nesting, and form cells, each to be covered under LF and CRLF over two passes:

| Cell | Expected under the draft | Existing test |
|---|---|---|
| method block (examples) | split | none found |
| switch section, `case 1: while (a) a = false; break;` | split, and the switch braced (Q10) | none found |
| top-level statements (`while (x) x = false;` as a global statement) | split, embedded statement at column 4. `p2.cs`, the predicted output with no blank lines added, is stable today | none found |
| lambda block and anonymous-method block, document level | split. Lines inside lambda blocks are not checked by RH5204 (RH5204-004) | none found |
| non-verbatim interpolation, C# 10 | kept (FMT-BREAK-044) | `NonVerbatimInterpolationLineBreakTests.UsingStatementInInterpolationKeepsItsLineInCSharp10` |
| non-verbatim interpolation, C# 11 or later | split | none found |
| behind a label: `W:`, `A: B:`, `D: do`, `L: using (…) using (…) { }` | label line kept; embedded statement at label + 4; `while` at the label column | `LabelColonSpacingTests` (`G: lock (o) M(x, o, y);`, line 276) pins today's one-liner and must be updated |
| same-kind nesting: `while while`, `do do … while (a); while (b);`, `using using`, `lock lock`, `fixed fixed`, `for for` | each one level deeper. `do do` gives `do` / `    do` / `        x = false;` / `    while (a);` / `while (b);` | none found |
| `do` whose body is a braced loop: `do while (a) { a = false; } while (b);` | `do` / `    while (a)` / `    {` … `    }` / `while (b);` (FMT-BREAK-071: the body is not a block) | none found |
| embedded statement that is `checked`, `unsafe`, `try … finally`, `switch` | keyword on its own line, braces under it | none found |
| `foreach (var (p, q) in xs)`, `await foreach`, `await using` | split | none found |
| empty body: `while (a) ;`, `for (; a;) ;`, `do ; while (x);` (today `do; while (x);`) | `;` on its own line | none found |
| the header spans lines; the embedded statement spans lines (`while (a) M(a,` ⏎ `b, x);`, `do M(a,` ⏎ `b, x); while (x);`) | split. For `do`, the `while` breaks behind the statement's last line | none found |
| `if` body left unbraced by FMT-STRUCT-001 (only with a directive, so it already starts a line) | not decided by the change | `ComputeHandlesUnbracedElseIfChainWithoutAccumulatingIndentation` (layout only) |

Predicted outputs checked with today's formatter: `/tmp/skep/pred/p1.cs` and `/tmp/skep/clean/p3.cs` hold the draft's outputs for most cells above. Today's formatter left them unchanged apart from the switch bracing (Q10) and the final newline, and they compile.

FC-013: I ran `apply-fix.sh --diagnostics-only` for all 133 `RH5*` rules on those two predicted outputs. Only RH5037 and RH5104 report, and only on my `do /* c */` and `x = false; /* d */` comments. They report the same comments on the one-line input today (`/tmp/skep/cin/i.cs`: RH5037 at (6,23), RH5104 at (5,12) and (6,23)), so the change causes none of them. RH5204 reports nothing on `W: while (a)` / `    a = false;`, `D: do` / `    a = false;` / `while (a);`, a nested `using` indented, `do` / `    x = false; /* d */` / `while (x);`, `while (a)` / `    ;`, or `while (a)` / `    while (x)` / `        a = false;` (`/tmp/skep/rh5204/r2_newoutput.cs`, LF and CRLF).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` | must change (FMT-BREAK-070, FMT-BREAK-071) |
| `IndentationPhase` | must stay. FMT-INDENT-004 already gives every column: the predicted outputs are stable today |
| `BlankLinePhase` | must stay (predicted outputs stable) |
| `SwitchCaseBracePhase` | must stay as code. Its output changes as a consequence (Q10) |
| `DocumentationCommentFormattingPhase` | must stay. It already moves a `/** */` in front of an embedded statement |
| `StructuralTransformPhase` (FMT-STRUCT-001) | not involved |
| Code fixes that format a lambda, anonymous-method, or member body through `FormatNodeInDocumentAsync`/`WithContext` (RH3004, RH5205, RH5111; also the fluent-chain fixes through `FluentChainCodeFixHelper`, RH5206, RH5301, RH5302, RH5401, RH5419, RH7101, and the expression-body conversions through `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync`) | must stay as code. Their results change wherever the formatted node holds a one-line loop in a lambda block (change doc item 6, stated by cause) |
| Parts-based fixes (`ConstructPartsCodeFixUtilities`: RH5403, RH5404, RH5417, and others) | must stay; their output is unchanged |
| Analyzers, RH5103 included (its non-goal excludes embedded statements) | not involved: the sweep above |
| Rule pages, `Reihitsu.Core` | not involved |
| Tests | update `ChainedContinuationKeywordTests.UnbracedDoWhileBodyStaysUnchanged` and the `G: lock` line of `LabelColonSpacingTests`. `PipelineInvariantTests` (`foreach … if (c == 'z') return "z";`) asserts invariants only and stays |

### Refuse option

The refuse option is to keep the non-goal: the formatter leaves the embedded statement as written. Its cost is zero production lines. The requested change costs one line-break rule over seven owner kinds plus the `do` footer, with no new mechanism. The class is not rare: one-line loop bodies are ordinary hand-written code, and code written without trivia always has them. Refusing contradicts the maintainer's answers (#2250 A, Q3 A, Q6 yes).

Declaring a shape unsupported is not an option: no shape here costs a special case that a declaration would delete. A `/** */` in gap A is handled by the phase order (the documentation-comment phase runs first), not by a guard. No other simpler option.

### Output questions

**10 · Formatter · a one-line loop in a switch section braces the whole switch**

Input:
```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1: while (a) a = false; break;
            case 2: a = true; break;
        }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1:
                while (a) a = false;
                break;

            case 2:
                a = true;
                break;
        }
    }
}
```

After, A (recommended):
```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1:
                {
                    while (a)
                        a = false;
                }
                break;

            case 2:
                {
                    a = true;
                }
                break;
        }
    }
}
```

After, B: the loop is split, but the switch stays unbraced:
```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1:
                while (a)
                    a = false;
                break;

            case 2:
                a = true;
                break;
        }
    }
}
```

Why A: a section whose loop now spans two lines is multi-line like any other, and today's formatter already braces the switch for exactly this split form (A's output is what `format.sh` writes for it today).

The same holds for a one-line `do … while` and for `for`, `foreach`, `lock`, `using`, and `fixed` with an unbraced body in a section. B needs an exception in the switch rule for these line breaks. The change doc needs this as a visible output change under either answer.

### Internal choices

- **FMT-BREAK-070's comment sentence.** "So a comment between the header and the embedded statement stays behind the header" does not hold for a `/** */` comment when documentation comments are parsed. In that case the documentation-comment phase has already moved it onto a line of its own with a blank line above, and the gap holds a line break when FMT-BREAK-070 runs. With documentation mode `None`, which a code fix can see, the same text is an ordinary comment and FMT-BREAK-070 splits behind it (FC-040). Visible output for this cell is unchanged from today. I recommend the sentence say it applies to the gap as the earlier phases leave it, naming the documentation-comment phase, so no test is written against the sentence.
- **Item 6 coverage.** One regression test per changed code-fix surface is enough (the RH5205 example). The fluent-chain fixes are the commonest real path, because lambdas with block bodies in chains are common, so a second test there is worth its cost.

### Issue goals

The issue is `agent-filed`.
- Question (c) is moot after (a) = A. Dropping it changes nothing visible.
- "The analyzer rules that report the same shapes have a stated result" is met by the change doc's decision *No analyzer rule reports the new line breaks* and by the sweep above. Keep it.
- No other goal to drop.

### Architecture findings

_None._

### Follow-up candidates

- **The documentation-comment phase moves a `/** */` comment in front of a statement, although FMT-DOC-001 says it does not decide that position.** Input: `while (a) /** d */ x = false;` (also behind `x = true;`). Output: `while (a)` ⏎ blank line ⏎ `/** d */ x = false;`, stable (`scripts/trace.sh /tmp/skep/tr/d.cs`). It damages no code (layout only). No corpus hit. It goes to the deferred register.

## thoenissen/Reihitsu#2232

### Premise

The issue is real, as the maintainer re-scoped it (Q5 C, Q2 A).
- **Point 1 (now: the RH5403 fix behind a label).** On `main`, the fix puts the braces under the keyword. `apply-fix.sh RH5403` on `L3: if (a) { c++; } else if (b) { c--; }` gave braces and `else` at 12 (`/tmp/skep/rh5403/l4_stmt.cs`). The existing test `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.FixOfAnIfBehindALabelPutsTheBracesUnderTheIf` pins it. RH5204 reports that column (01-spec-author). Caller: the RH5403 fix.
- **Point 2 (`while (b) if (a)`).** The lead's intake shows it; it is the `if` case of #2250. Caller: whole-document formatting.
- **RH5204 part.** `--diagnostics-only RH5204` reports the RH5403 fix's own kept output for `c++; if (c > 0) { … }` (`/tmp/skep/q9/q9.cs`, lines 19 and 21). Caller: the analyzer on code the fix wrote.

### Mechanism and candidates

_N/A_ (behavior change).

Dispatch facts:
- The RH5403 fix formats `block.Parent?.FirstAncestorOrSelf<StatementSyntax>()`. So for a block behind a label, the target is the labeled statement's statement whatever its kind (`if`, `do`, `while`, `lock`, `checked`, …), and for `J: { … }` it is the labeled statement itself.
- The node-level fact is `ReihitsuFormatterHelpers.ComputeElseIfLine` → `FormattingContext.RootElseIfLine` → `LayoutComputer.ShiftToRootFirstTokenColumn`.
- Callers of `FormatNodeInDocumentAsync` whose target can be a labeled statement's statement:
  - RH5403.
  - RH3208, which instead passes the outermost label on the line as context to `FormatNodeInDocumentWithContextAsync` (`GetLineStartingLabel`).
  - RH5417, which reports `L: void F() { c++; }` but offers no fix (`/tmp/skep/r5417`, `no-fix-offered`).
  - RH5403 does not report a local function's body there (`no-diagnostic`).

### Breaking inputs

Failure classes:
- FC-002: "the statement of a labeled statement" must be the direct parent.
- FC-003: both sides of each condition.
- FC-013 and FC-015: RH5204 against the fix's columns.
- FC-028.
- FC-031: the summaries of `ComputeElseIfLine`, `RootElseIfLine`, and `ShiftToRootFirstTokenColumn` describe only the `else if`.
- FC-046: RH5204-007's nested offsets.

Matrices: *What stands in front of an anchor token* (FMT-PIPE-041 and RH5204-007 both take a column from the label or the statement's first token), *Parents of the handled node* (RH5204-007), and *Cost on the analyzer path* (RH5204-007).

**A failing member of the drafted FMT-PIPE-041: the anchor.** The draft lays the lines out from the *line-start column*, but the maintainer's answer (Q5 C) says "under the label". The two differ when something other than labels stands in front of the first label on its line. The axis is what stands in front of the first label on its line. Each member, with the draft's result:

| In front of the first label | Line-start column vs. label column | RH5204 on the draft's result | Holds? |
|---|---|---|---|
| nothing (the examples) | equal | not reported | holds |
| another label (`A: B:`) | equal (the first label) | not reported | holds |
| a `/* */` comment that starts the line | the comment's column, at the depth | not reported | holds |
| an earlier statement (`c++; L: if …`) | the statement's column, which is the label's depth | not reported | holds |
| a `case`/`default` label (`case 1: L: if (a) { c++; }`) | 12 vs 20 | reported: `/tmp/skep/e36b/p41_case.cs` (braces at 12) gives `(8,13)` and `(10,13)` RH5204 today. Under the drafted RH5204-007 the accepted columns are 16, 20, 23, and 27, so 12 is still reported (derived from the draft's text) | **fails** (SHARED-DIAG-010: the fix's own output is reported) |
| the `{` of the enclosing block with its header (`if (b) { L: if (a) { c++; }` ⏎ `}`) | 8 vs 17 | reported: `p41_brace.cs` gives `(6,9)` and `(8,9)`. Accepted under the draft are 12, 17, 20, and 25 | **fails** |
| a lambda's `{` (`Run(() => { L: if (a) { c++; }` ⏎ `});`) | 8 (under `Run`, left of the lambda's own `{`) vs 20 | not checked inside a lambda block (RH5204-004) | **fails** on layout. The `else if` analogue below shows the shape |

Under the label column, every member holds. The labeled statement is itself a statement that does not start its line, so the drafted RH5204-007 accepts its offset (20 behind `case 1:`, 17 behind `{`).

RH3208's code already uses the label column: `apply-fix.sh RH3208` on `case 1: L: int F() => 1;` writes the braces at 20, under `L` (`/tmp/skep/r3208/f1.cs`). The draft cites RH3208-003 as its precedent, but RH3208-003's text says "the column at which that line starts".

The same anchor already fails for FMT-PIPE-036 on `main`; this is pre-existing, and the draft copies it. `apply-fix.sh RH5403` results:
- `case 1: if (a) { } else if (b) { c++; }`: braces at 12, under `case`. RH5204 reports `(8,13)` and `(10,13)` (`/tmp/skep/e36`, `/tmp/skep/e36b/e1_case.cs`).
- `if (c > 0) { if (a) { } else if (b) { c++; }` ⏎ `}`: braces at 8, reported at `(6,9)` and `(8,9)`.
- `Run(() => { if (a) { } else if (b) { c++; }` ⏎ `});`: braces at 8, left of the lambda's `{` at 18 (`/tmp/skep/e36c`).

These go under Follow-up candidates, not this run's issues.

Other candidate inputs for FMT-PIPE-041 and the RH5403 fix (LF and CRLF, two fix iterations):

| Cell | Expected | Existing test |
|---|---|---|
| `L: if … else …`, `D: do … while`, `A: B: if` | the draft's example | `FixOfAnIfBehindALabelPutsTheBracesUnderTheIf` pins the old column and must be updated |
| `K: /* k */ if` | under the label | none found |
| `L: /* a` ⏎ `b */ if` | under `if` (other side) | none found |
| `L: if (a) { c++; } else if (b) { c--; }`, outer target | everything under `L` | none found |
| the same, inner (`else if`) block alone | FMT-PIPE-036, from the `L` line | none found |
| `L: while (a) { … }`, `L: lock (o) { … }`, `L: checked { … }` | under the label | none found |
| `J: { c++; }` | not affected (the target is the labeled statement) | none found |
| `W: while (b) if (a) { c++; }` | the `if` is not the label's statement: braces under `if` (FMT-PIPE-017) | none found |
| `case 1: L: if …`, `if (b) { L: if …`, `Run(() => { L: if …` | under the label (see the table above) | none found |

Cells for RH5204-007:
- In front of a statement's first token: a label; an earlier statement; a loop header's `)`; `else` (`else while`, and `else if`, see Q9); `case 1:`; a `{`; a `/* */` comment; the closing line of a multi-line comment. The last is pinned by `VerifyEmbeddedIfBehindMultiLineCommentIsFixedWithOneApplicationPerDiagnostic`: braces at 12 under `while (a)` / `/* note` ⏎ `*/ if (b)` are reported and fixed to 16. The draft accepts only 16 or 19 there, so the test stays.
- Nesting: two and three statements that do not start their line, one inside the other.
- Cost: under *Each line is judged on its own* plus offsets that add up, every subset of the holding statements' offsets is accepted. A deep cell (one line of many nested `while (a)` headers over a block) must show that the accepted set is computed as reachable columns, not by enumerating 2^n subsets (FC-046).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `ReihitsuFormatter` node-level fact (`ComputeElseIfLine`, `FormattingContext.RootElseIfLine`) and `LayoutComputer.ShiftToRootFirstTokenColumn` | must change (FMT-PIPE-041) |
| RH5403 code fix | must stay as code. Its result changes behind a label |
| RH5204 analyzer | must change (RH5204-007, and Q8 and Q9) |
| RH5204 code fix | must stay (depth target, RH5204-006) |
| RH3208 code fix | must stay (see Architecture findings) |
| SHARED-BRACE-002 brace fixes (RH5405, RH5406, RH5407) | must stay. `apply-fix.sh RH5405` puts the braces of `else if (b) c++;` at 8, under `else` (`/tmp/skep/b5405`) |
| `FormatNodeInDocumentWithContextAsync` | not involved |
| Rule pages RH5204 and RH5403 | not involved: neither page shows a label or this column case |
| `Reihitsu.Core` | not involved, unless Q9 is answered A (see Internal choices) |

### Refuse option

- **FMT-PIPE-041.** Refusing means keeping the RH5403 fix's braces under the keyword behind a label. That contradicts Q5 C and leaves RH5204 reporting the fix's output today. The requested change extends one existing fact, a few lines.
- **RH5204-007.** A cheaper refusal exists. Withhold the RH5403 fix for a statement that does not start its line and is not laid out from the start of its line (`a++; if`, `while (b) if`, `else while`, `case 1: if`). These shapes are rare: RH5103 reports the first, and whole-document formatting splits or braces the others. RH5204 then needs no second column at all. The cost is one cheap guard against RH5204-007's offset logic and its open questions (Q8, Q9). It reverses Q2 A, so only the maintainer can choose it. I do not recommend re-asking unless Q8 or Q9 makes RH5204-007 grow.
- **Declaring a shape unsupported.** Not an option. A multi-line comment between a label's colon and its statement costs no special case: the "colon on the target's line" condition excludes it, as FMT-PIPE-036's does for `else`.

### Output questions

**9 · RH5204 · Indentation must use 4 spaces per scope level — braces under the `if` of an `else if`, and under a statement behind a label**

The drafted RH5204-007 accepts the column under the first token of *every* statement that does not start its line. The `if` of an `else if` is such a statement, but Q2's input did not show it. No Reihitsu tool writes braces there:
- the RH5403 fix writes the `else`'s line start (FMT-PIPE-036);
- the RH5405 fix writes the `else`'s column (checked);
- whole-document formatting writes the depth.

Since Q5 C, no tool writes the column under a statement behind a label either; Q2's example accepted it before Q5 was decided.

Input:
```csharp
class C
{
    void M(bool a, bool b, int c)
    {
        if (a)
        {
        }
        else if (b)
             {
                 c++;
             }

        K: if (a)
           {
               c++;
           }

        c++; if (c > 0)
             {
                 c--;
             }
    }
}
```

Before (`main`): six diagnostics, one on each brace of the three statements: lines 9, 11, 14, 16, 19, and 21 (`/tmp/skep/q9/q9.cs`, LF and CRLF). The fix moves each brace to column 8.

After, A (recommended): the braces of `else if` and of `K: if` are reported (lines 9, 11, 14, 16), as today, and the fix moves them to column 8. The braces of `c++; if (c > 0)` are not reported.

After, B (the draft): nothing is reported.

After, C: only the braces of `else if` are reported (lines 9, 11). `K: if` and `c++; if` are not reported (Q2's answer as given).

Why A: RH5204 then accepts the column under a statement's first token exactly where a Reihitsu code fix writes it, and keeps reporting it where every tool writes the `else`'s or the label's column.

Both sides: under every option, the braces under the `while` of `else while (y)`, under `if` in `while (b) if (a)`, and under `if` behind `L: /* a` ⏎ `b */` are not reported, because the RH5403 fix writes those columns. The list of shapes is not complete; the options are stated by that cause.

Q8 (mixed columns in one statement) is still open and is asked in the same batch.

### Internal choices

- **The FMT-PIPE-041 anchor.** I recommend the column of the first label on the target's line, rather than the line-start column. The maintainer's answer says "under the label", which gives exactly one output. The two agree whenever the label starts its line, and the label column holds the failing members above. Option: keep the line-start column; it fails the three members. This changes visible output only for those rare members, so I classify it as following the recorded answer, not as a new question.
- **A false sentence in FMT-PIPE-041.** "No caller passes `FormatNodeInDocumentWithContextAsync` a labeled statement's statement as target" is false: RH3208 passes the local function behind a label as target, with the outermost line label as context. It should say that no caller passes such a target without its label as context.
- **If Q9 is A, share the predicate.** RH5204 then needs the same predicate as the node-level fact: an `if` of an `else` on its `else`'s line, or a statement on its label's line. `Reihitsu.Analyzer` does not reference the formatter, so it needs one helper in `Reihitsu.Core` that `ComputeElseIfLine`'s successor and RH5204 both call, not a private copy (FC-015).
- **RH5204-007's Why.** "Both columns are written by a Reihitsu tool" is false for the `else if` and, since Q5 C, for a label. It follows Q9's answer.
- **RH5204-007's nested offsets.** Accepting every subset of the holders' offsets is wider than any tool writes. The alternative is to accept only the column the innermost holder's layout (FMT-PIPE-017) gives. This internal choice depends on Q8; see the FC-046 cell above.

### Issue goals

The issue is `agent-filed`.
- Point 1 (braces under `if`) was replaced by the maintainer (Q5 C). That is decided, not a drop for the lead.
- "Whole-document formatting writes the layouts above" now means point 2 only.
- "The three places agree" still holds: RH5405 → `else` column, checked.
- "RH5204 has a stated result for each shape" is met by RH5204-007 once Q8 and Q9 are answered. The issue's `else /* a` ⏎ `b */ if (y)` shape is accepted under every option of Q9, because the fix writes that column.
- The PR can close the issue.

### Architecture findings

**Two components own "a statement behind a label is laid out from the label".**
- RH3208 decides it itself: `GetLineStartingLabel` plus `FormatNodeInDocumentWithContextAsync` with the label as context, which lays out from the outermost label's column.
- The drafted FMT-PIPE-041 decides it as a node-level fact of `FormatNodeInDocumentAsync`, from the line-start column.

They already disagree for one member:
- `case 1: L: int F() => 1;` → the RH3208 braces at 20 (observed);
- `case 1: L: if (a) { c++; }` → the draft gives 12.

RH3208-003's text (line start) disagrees with RH3208's code (label) for the same member.

With the label-column anchor, the two agree. The RH3208 context call could later become a plain `FormatNodeInDocumentAsync` call; that cleanup belongs in the deferred register if the run does not do it.

### Follow-up candidates

- **FMT-PIPE-036 anchors an `else if`'s lines to the line-start column, even when that line starts with a token of an enclosing construct.** RH5403 on `case 1: if (a) { } else if (b) { c++; }` and on `if (c > 0) { if (a) { } else if (b) { c++; }` ⏎ `}` writes braces that RH5204 reports, so the fix's output is reported by a layout rule (SHARED-DIAG-010). `Run(() => { if (a) { } else if (b) { c++; }` ⏎ `});` gets braces left of the lambda's brace. All observed above. It damages no code. No corpus hit. It goes to the deferred register, unless the lead takes it in as an adjacent fix with FMT-PIPE-041's anchor; its anchor (the first token on the line of the `if` that owns the `else`) is more than a few lines.
- **RH3208-003's text says "the column at which that line starts", while the code lays out from the outermost label on the line.** `case 1: L: int F() => 1;` → braces at 20. It damages no code. No corpus hit. It goes to the deferred register, or is resolved with the architecture finding.

## Whole run

- Lane: unchanged (behavior-change). I edited only this file.
- Corpus: `rg` over `src/` finds no unbraced one-line loop and no labeled statement, so self-hosting output does not change. Tests that hold such shapes in formatter-checked code are listed under each issue.
- Order for the batch before the test implementer: Q8 (spec author), Q9, Q10, and the change doc's visible output changes. Q10 has to be added to the change doc's list under either answer.
- No build or test runs, so there is nothing to add to the timing log.
