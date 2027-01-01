Role: spec author
Commit: 3e75402ddc97a852f6303b6efb2cd7e6eecfbf5d
Verdict: shape question

No spec, change doc, rule page, or text is written yet. The answers below decide how many specs exist, what each reports, and what the fixes write.

## Changed requirements

None yet.

## Examples for the tests

None yet.

## Examples checked

Every C# block of the questions, without its marks, was wrapped in a method `int M(int x, bool b)` and run through `scripts/compile-fixture.sh`: all 16 compile. The *After* blocks are written by hand, since no rule exists yet.

- *Before*: every RH5### rule with a spec, and RH3102, was run over the inputs with `scripts/apply-fix.sh --diagnostics-only`. No rule reports a label behind `{`, behind another label, or behind `return`, nor any first statement of a section. What is reported next to them is named in each question; RH5008 and RH5010 (blank line in front of `return` and `break`) and RH5603 are left out there as unrelated.
- Question 4, After A: the RH5204 fix corrects the block of `case 3`, and the RH5203 fix aligns the wrapped argument of `case 4`.
- `scripts/format.sh` puts every label on its own line, and every first statement but an empty one, including a label behind the switch's `{` and a block behind a label. It rewrites `case 1: ; break;` to `case 1: ;` with `break;` on the next line.
- Corpus: a line search over `src/` and `thoenissen/Scruffy` (1062 C# files) finds neither a label behind other code nor a first statement behind its label.

## Output questions

The snippets stand in a method body; `RH5122` and `RH5123` stand for the next free IDs.

**1 · New rules for switch labels and the first statement of a switch section — how many, and their texts**

Input:
```csharp
switch (x)
{
    case 1: return 1;
    case 2: case 3:
        return 2;
}
```

Before (`main`): nothing about these lines is reported.

After, A (recommended): two rules, both Layout, warning, on by default, so each can be turned off alone:
```csharp
switch (x)
{
    case 1: {|RH5123:return 1;|}
    case 2: {|RH5122:case 3:|}
        return 2;
}
```
```text
RH5122, title and message: Switch labels must start on their own line
RH5122, code fix:          Move switch label to a new line
RH5123, title and message: The first statement of a switch section must start on its own line
RH5123, code fix:          Move statement to a new line
```

After, B: one rule reports both spans under one ID:
```text
RH5122, title and message: Switch labels and the first statement of a switch section must start on their own line
RH5122, code fix:          Move to a new line
```

After, C: no new rule; only the formatter enforces the layout.

Why A: the label and the statement are different constructs, as with RH5120 and RH5121, and a project that likes `case 1: return 1;` can turn off that half only.

**2 · Switch labels must start on their own line — which labels are reported**

Input:
```csharp
switch (x) { case 1: case 2:
        A();
        return 1; case 3:
        A();
        break; case 4:
        return 4;
}
```

Before (`main`): no label is reported. RH5011 reports the `break` because no blank line follows it, and its fix moves `case 4:` below a blank line.

After, A (recommended): every label on the line of the code in front of it, whatever that code is:
```csharp
switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
        A();
        return 1; {|RH5122:case 3:|}
        A();
        break; {|RH5122:case 4:|}
        return 4;
}
```

After, B: only a label behind another label of its section, as the issue proposes:
```csharp
switch (x) { case 1: {|RH5122:case 2:|}
        A();
        return 1; case 3:
        A();
        break; case 4:
        return 4;
}
```

After, C: a label behind another label or behind a statement other than `break`; the brace is left alone, and `break` stays with RH5011:
```csharp
switch (x) { case 1: {|RH5122:case 2:|}
        A();
        return 1; {|RH5122:case 3:|}
        A();
        break; case 4:
        return 4;
}
```

The three positions are complete: a label stands behind the switch's `{`, behind a label, or behind a statement.

Why A: a switch is read by its labels at the left margin, the formatter moves all of them, and no rule names the first or the third position.

**3 · The first statement of a switch section must start on its own line — a block, and a statement behind a stray `;`**

A `;` that is itself the first statement is not reported in any option: RH3102 reports it, and the formatter leaves it there.

Input:
```csharp
switch (x)
{
    case 1: {
        return 1;
    }
    case 2: { return 2; }
    case 3: ; break;
    case 4: ;
        break;
}
```

Before (`main`): nothing is reported for the line a statement starts on. RH5204 reports the lines of the first block for their indentation, and RH3102 each `;`.

After, A (recommended): blocks are reported like every other statement, and so is a statement behind the `;`, without a fix while the `;` stands there:
```csharp
switch (x)
{
    case 1: {|RH5123:{
        return 1;
    }|}
    case 2: {|RH5123:{ return 2; }|}
    case 3: ; {|RH5123:break;|}
    case 4: ;
        break;
}
```

After, B: blocks are reported, the `break;` behind the `;` is not. Once the RH3102 fix has removed the `;`, `case 3: break;` is reported:
```csharp
switch (x)
{
    case 1: {|RH5123:{
        return 1;
    }|}
    case 2: {|RH5123:{ return 2; }|}
    case 3: ; break;
    case 4: ;
        break;
}
```

After, C: no block is reported, so `case 1: {` stays allowed; the `break;` is reported as in A:
```csharp
switch (x)
{
    case 1: {
        return 1;
    }
    case 2: { return 2; }
    case 3: ; {|RH5123:break;|}
    case 4: ;
        break;
}
```

Why A: the formatter moves both, and RH5103 already looks past an empty statement in the same way.

**4 · The first statement of a switch section must start on its own line — what the fix writes**

Input:
```csharp
switch (x)
{
    case 1: A(); break;
    case 2: if (b)
        {
            A();
        }
        break;
    case 3: {
        A();
        break;
    }
    case 4: B(1,
              2);
        break;
}
```

Before (`main`): no fix moves a first statement. RH5103 reports the `break;` of `case 1`, and its fix moves it. RH5204 reports the later lines of the block of `case 3`.

After, A (recommended): only the line on which the statement starts moves, one level below the label; every other line stays as written. RH5204 reports the later lines of the block of `case 3`, as it does today, and RH5203 then reports the `2`, each with a fix:
```csharp
switch (x)
{
    case 1:
        A(); break;
    case 2:
        if (b)
        {
            A();
        }
        break;
    case 3:
        {
        A();
        break;
    }
    case 4:
        B(1,
              2);
        break;
}
```

After, B: a statement whose later lines do not fit its new place is laid out like formatted code, as the RH5120 fix does:
```csharp
switch (x)
{
    case 1:
        A(); break;
    case 2:
        if (b)
        {
            A();
        }
        break;
    case 3:
        {
            A();

            break;
        }
    case 4:
        B(1,
          2);
        break;
}
```

After, C: no code fix; only the diagnostic.

Why A: the RH5103 fix treats every later statement of the same section this way, and the fixes that exist already correct the lines left behind.

**5 · Switch labels must start on their own line — the column the fix gives a label**

Input — once with labels one level below the brace, once with labels under it, and once with no label at the start of a line:
```csharp
switch (x)
{
    case 1: case 2:
        return 1; case 3:
        return 3;
}
switch (x)
{
case 1: case 2:
    return 1; case 3:
    return 3;
}
switch (x) { case 1: case 2:
        return 1;
}
```

Before (`main`): no fix moves these labels. RH5204 reports the misplaced lines of the second switch.

After, A (recommended): under the closest label above that starts its line, and one level below the line of the switch's `{` when there is none:
```csharp
switch (x)
{
    case 1:
    case 2:
        return 1;
    case 3:
        return 3;
}
switch (x)
{
case 1:
case 2:
    return 1;
case 3:
    return 3;
}
switch (x) {
    case 1:
    case 2:
        return 1;
}
```

After, B: always one level below the line of the switch's `{`; only the second switch differs:
```csharp
switch (x)
{
case 1:
    case 2:
    return 1;
    case 3:
    return 3;
}
```

Why A: the labels of one switch stay in line with each other, as the `else` stays in line with the brace above it in RH5121.

The label `case 1:` of the third switch is reported and moved only under answer 2A; under 2B and 2C it stays behind the `{`.

## Internal choices

Recommendations the full draft will follow; each rests on an unchanged requirement or is a withheld fix for a rare class.

- A first statement that is `;` is not reported — SHARED-DIAG-010 with FMT-BREAK-035; RH3102 reports it. This answers the issue's own question. Alternative: none that SHARED-DIAG-010 allows.
- "On the line of the code in front" is judged as RH5120-001 judges it: by the line on which the token in front ends. A label or statement behind a comment that spans lines is not reported.
- Inside an interpolation of a non-verbatim string before C# 11, nothing is reported — SHARED-DIAG-011.
- The label fix replaces only the gap in front of the label, in every option of question 5.
- A comment, directive, disabled text, or `;` in the gap withholds the fix — the gap requirement SHARED-GAP-001, SHARED-FIX-003, and SHARED-FIX-017. The diagnostic stays.
- Both fixes are withheld where the switch stands in a block or body that RH5120-008 names, for the reason stated there. Alternative: offer them, which ends the other rule's report.
- The statement fix is withheld while the section's first label does not itself start its line, because the statement's column (SHARED-STMT-007) would be taken from foreign code. This applies only if that position is reported (question 2), so the class is one another rule reports; otherwise SHARED-STMT-007 applies as it does for RH5103. Alternative: always follow SHARED-STMT-007 and leave the line to RH5204.
- SHARED-STMT-007 gains the statement rule in its list of fixes when question 4 is answered A.
- The wording of RH5103-001 stays; its non-goals gain pointers to the new rules.

## Follow-up candidates

_None._
