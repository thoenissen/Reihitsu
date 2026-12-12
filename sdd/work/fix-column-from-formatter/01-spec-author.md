Role: spec author
Commit: c381f50433d141bda6b3756e856b0e8660a78a18
Verdict: shape question

The issue (thoenissen/Reihitsu#1684, `agent-filed`) prescribes a mechanism: delegate to `FormatNodeInDocumentAsync`. I treated that as a proposal. The prompt carried no intended fix. This handover is about the output only, and the mechanism is left to the skeptic and the implementer.

Which column the moved statement gets decides the shape of the whole spec diff: SHARED-STMT-004 (its column paragraphs, the refusal inside an initializer, and three of its examples), SHARED-AFTERBRACE-002 (its refusal, which reuses SHARED-STMT-004), and RH5103-003 (the column of the preceding statement's line as written). "The formatter's column" has more than one meaning for a statement inside an object initializer or anonymous object, and the meanings give different visible output, so I have written no draft. No change doc, no spec edits, and no rule pages are committed yet.

## Changed requirements

None yet. The answer decides the following. Under reading B, SHARED-STMT-004 and SHARED-AFTERBRACE-002 change and RH5103-003 changes. Under reading A, nothing changes and the issue closes with the reason.

## Examples for the tests

None yet.

## Examples checked

- Today's outputs: `scripts/apply-fix.sh RH5002` and `scripts/apply-fix.sh RH5103` on the inputs E1–E4 below, under LF and CRLF. The results are quoted under each example as "A".
- Reading C: `scripts/format.sh` on E1, and on the same initializer shape with the brace one level deeper. Whole-document formatting puts the initializer's `{` under `new` (column 15) and the lambda block's statements in column 27.
- Every input and every output shown below (13 files): `scripts/compile-fixture.sh`. All compile.
- The B outputs are not built yet. They are derived from the reading, not run.

## Output questions

### Q1 — Column of a statement that a fix moves to a line of its own (shape question)

Applies to the statement blank-line fixes (RH5001–RH5021, RH5029), the RH3208 fix where it moves a statement (SHARED-AFTERBRACE-002), and the RH5103 fix. Requirements: SHARED-STMT-004, SHARED-AFTERBRACE-002, RH5103-003.

What happens today:
- Statement fixes and RH3208, outside an initializer: the column comes from the nesting depth (FMT-INDENT-003).
- Statement fixes and RH3208, inside an initializer or anonymous object: the column is read from the line on which the preceding statement starts, as written, with one extra level when that line starts with a label. The fix is withheld whenever that line starts with anything other than a statement or label of the same list: the tail of a multi-line comment, a wrapped argument, a nested statement, a closing brace, or a label continuation.
- RH5103, everywhere: in a block, the column is the indentation of the line on which the preceding statement starts, as written.

The readings:
- **A (today):** keep the rules above. The issue closes without a change.
- **B (recommended):** in every one of these fixes and everywhere, the moved statement takes one indentation level more than the line on which its list opens. For a block, that is the line of its `{`. For a switch section, it is the line of the section's first label. The line is taken as it stands in the document. This is the column the formatter gives the statements of a block when it lays the block out from that line (FMT-PIPE-017). The statements around the moved one are not changed (SHARED-FIX-006). The fix is offered in every case it is withheld today for lack of a column.
- **C:** the moved statement takes the column that formatting the whole document would give it.

Example E1 — RH5002 inside an initializer. The preceding statement starts behind the tail of a block comment.

```csharp
class Holder
{
    public System.Action<int> A { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                value++; /* x
                        y */ value++; {|RH5002:if|} (value > 2) { }
            },
        };
    }
}
```

- A: the diagnostic is reported and no code fix is offered.
- B: the `if` goes to column 16, one level below the `{` line.
- C: the `if` goes to column 27. Formatting the document moves the initializer's `{` under `new`, but the fix does not.

```csharp
// B
            A = value =>
            {
                value++; /* x
                        y */ value++;

                if (value > 2) { }
            },
// C
            A = value =>
            {
                value++; /* x
                        y */ value++;

                           if (value > 2) { }
            },
```

Example E2 — RH5002 inside an initializer. The statements stand two columns right of where their `{` puts them.

```csharp
            A = value =>
            {
                  value++; {|RH5002:if|} (value > 2) { }
            },
```

- A: the `if` goes to column 18, the sibling's column as written.
- B: the `if` goes to column 16.
- C: the `if` goes to column 27.

```csharp
// A
            {
                  value++;

                  if (value > 2) { }
            },
// B
            {
                  value++;

                if (value > 2) { }
            },
```

Example E3 — RH5103 in a method body, no initializer. The preceding statement stands behind an unbraced `if` body.

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
            a--; a++; {|RH5103:a += 2;|}
    }
}
```

- A: `a += 2;` goes to column 12, the column of the embedded `a--;`, because RH5103-003 demands the column of the line on which the preceding statement starts. This looks wrong: `a += 2;` is a statement of the method body, not of the `if`.
- B: `a += 2;` goes to column 8.
- C: `a += 2;` goes to column 8.
- For comparison, the RH5002 fix on the same shape already gives column 8 today.

```csharp
// A
        if (a > 0)
            a--; a++;
            a += 2;
// B and C
        if (a > 0)
            a--; a++;
        a += 2;
```

Example E4 — RH5103 in a misindented method body.

```csharp
    void M(int a)
    {
          a++; {|RH5103:a += 2;|}
    }
```

- A: column 10.
- B: column 8.
- C: column 8.
- The RH5002 fix on the same shape gives column 8 today, and gives column 8 under every reading.

```csharp
// A
          a++;
          a += 2;
// B and C
          a++;
        a += 2;
```

Why I recommend B:
- B is one rule for all four fixes, with no case list.
- It equals today's output wherever a list's statements stand where their opening line puts them. That is the normal case, including every offered case of the current SHARED-STMT-004 examples: the label-continuation example gives the column of `break;`, and the two-labels example gives one level below the label line.
- It gives a column in every case withheld today: the comment tail, a wrapped argument, a nested statement, a closing brace, and a label continuation with no other statement of the section on its own line.
- It removes E3's wrong column. It also makes RH5103 and the statement fixes agree on the same input, which E3 and E4 show they do not today.

Why not C:
- People commonly write an initializer's `{` under `return`, not under `new`. For that layout, C puts the moved statement 11 columns right of its siblings.
- C would also withhold the move in any document the formatter refuses as a whole.

Why not A:
- It keeps the per-construct refusal and the label special cases that the issue asks to remove.
- It keeps E3.

The full draft written on B would also state, as consequences of the principle and with examples on each side:
- A switch section's first label that stands behind other code on its line, such as `case 1: break; case 2: …`, uses that line.
- A label that spans lines uses the line on which the label starts.
- Under B, SHARED-STMT-004's "inside an object initializer" paragraphs and refusal would be deleted, and so would SHARED-AFTERBRACE-002's refusal. RH5103-003's case list (block, switch section, coverage sentence) would become the same principle.
- RH5103-005 stays as written. See *Internal choices*.

## Internal choices

- **Verdict `shape question` rather than a full draft.** A, B, and C change the requirement text and the examples, not only one value.
- **RH5103-005 stays out of the run.** That is the RH5103 refusal for a block whose `{` stands on the preceding statement's line, such as `Action a = () => { M(); M(); };`. In that case the line of the `{` is the code that owns the block, and the formatter puts a lambda block's statements under the lambda (column 23, measured with `scripts/format.sh`), not one level below that line (column 12). B therefore gives no formatter column there, and the requirement's refusal stays. The alternative is to apply B there as well, which gives column 12.
- **How a fix gets B's column is not specified.** It could come from a node-level formatting call on the list, with the result read back, or from reading the line. That is the implementer's choice and the skeptic's premise check. If B is answered but is reached without a formatter call, the issue's goal "the column comes from the formatter" is met in output but not in mechanism. Under *Issues are hypotheses*, that is the lead's call on an `agent-filed` goal.

## Follow-up candidates

_None._
