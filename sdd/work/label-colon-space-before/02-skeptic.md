Role: skeptic
Commit: 20d8c6f
Verdict: table checked

## Output questions

The spec author's question stands as one question with one table, with the changes under *Question tables*. Two changes concern the principle itself:

- **"Keep it as today" has to be an answer.** The principle asks "does the formatter remove the space …?", but both options say yes. Only the issue reports that the maintainer wants it removed, and the chat of this run holds no answer. No extra column is needed: one line below the options is enough, for example "C — change nothing: the column *Before*". The recommendation A is unaffected.
- **B reaches RH6025, and the option does not say so.** RH6025 accepts `case 1 /* c */:` today, and its spec says that the rule and the formatter "decide a gap alike" (SHARED-TOUCH, introduction). Once the formatter inserts a space there, the rule reports the missing one, as it already does behind the colon. So B adds a diagnostic that A does not. This is row 16 below. My reading of B is "reported"; the other reading ("formatter only, RH6025 stays silent") would be the rule's own gap, which the same spec rules out.

## Question tables

Rows checked against: the types below `SwitchLabelSyntax` (`CaseSwitchLabelSyntax`, `CasePatternSwitchLabelSyntax`, `DefaultSwitchLabelSyntax`) and `LabeledStatementSyntax`; the rule list in `SpacingPolicy`; the two gap methods of `HorizontalSpacingRewriter` (the left token's trailing trivia, the colon's leading trivia, the line-break test); `CommentSpaceWriter` with `CommentTouchUtilities`; the code fixes that lay code out.

**The label kinds are complete** (rows 1 to 5). No spacing rule reads the token in front of the colon differently by its kind: a name, a literal, `)`, `}`, `]`, `>`, a keyword in front of the colon all keep the space today (`case global::C :`, `case (1, 2) :`, `case { } :`, `case int[] and [1, ..] :`, `case List<int> :`, `default<tab>:`), so no row per token is needed.

**Missing rows.** Each `Before` was run on `main` (`scripts/format.sh`, second run without a change; `scripts/apply-fix.sh` for code fixes, LF and CRLF). The outputs of A and B for rows 13 and 14 compile and are left unchanged by today's formatter, so they are stable; A for them also equals what the named-argument sibling gives today (`N(a /* c *//* d */ : a)` gives `N(a /* c *//* d */: a)`).

| Row | Construct and input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| 13 | two comments that touch each other: `F /* c *//* d */ : M(x);` | kept | `F /* c *//* d */: M(x);` | `F /* c */ /* d */ : M(x);` |
| 14 | comments on both sides of the colon: `K /* c */ :/* d */M(x);` | `K /* c */ : /* d */ M(x);` | `K /* c */: /* d */ M(x);` | as before |
| 15 | comment only behind the colon: `G :/* c */M(x);`, `case < -9 :// c` | `G : /* c */ M(x);`, `case < -9 : // c` | `G: /* c */ M(x);`, `case < -9: // c` | as A |
| 16 | RH6025 · Comments must not touch code: `case 1 /* c */:`, `L /* c */: M(x);` | not reported | not reported | reported on the comment; the fix writes `case 1 /* c */ :`, `L /* c */ : M(x);` |
| 17 | RH6025's fix on `case 1/* c */:`, `L/* c */: M(x);` | `case 1 /* c */:`, `L /* c */: M(x);` | as before | `case 1 /* c */ :`, `L /* c */ : M(x);` |
| 18 | code fix that keeps the statements as written, such as RH5417 on `void M(int x) { goto L; L :M(x); }` or RH5403 on `if (x > 0) { goto L; L :M(x); }` | `L :M(x);` kept | as before | as before |
| 19 | comment on several lines in front of the colon: `L /* a` ⏎ `b */ : M(x);` | file left unchanged, reported as unsupported syntax | as before | as before |

- Row 14 matters for the choice: under A the comment in front of the colon gets a space on one side only, while the one behind it already has one on each side. The maintainer chose the latter for the gap behind the colon, and that is B's argument; the table should let the reader see it.
- Row 16, A, was run (`--diagnostics-only RH6025`: nothing reported on `F /* c *//* d */: M(x);`, `H /* c */: /* d */ M(x);`, and the like); B is derived. Behind the colon, RH6025 reports both touching sides today (`F:/* c *//* d */M(x);`). Rows 16 and 17 may become one row.
- Row 18 is the other side of row 12's boundary. Row 12 then reads "a code fix that lays out new code", row 18 "a code fix that keeps the statements as written"; name both as examples. A comment inside the RH3202, RH5417, or RH5403 input makes the fix withhold itself (run), so these rows need no comment variant.
- Row 19 is a failure mode: the option does not apply. Reported text: `unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged.`

**Row 10 misses one shape.** Its text names a comment that ends the line in front of the colon, not one on the colon's own line. Run today, and unchanged under A and B because the gap holds a line break:

```csharp
class C
{
    void M(int x)
    {
        goto A;
        A
            /* c */ : M(x);
        B
            /* c */: M(x);
    }
}
```

The directive between the name and the colon (`#if` … `#else` … `#endif`) and `Q // c` ⏎ `: M(x);` were run too: kept, as the row says.

**Rows to change or drop.**

- No row is unreachable; whole-document formatting reaches every one except the code-fix rows, which their fix reaches.
- Row 2: drop `case int? [] :`. Its `[]` changes for an unrelated reason and hides the one change the row is about.
- Row 11: add the sharp case where both colons stand in one label: `case Z > 0 ? 2 : 3 :` is kept today and becomes `case Z > 0 ? 2 : 3:` under A and B (the first colon keeps its space).
- The completeness sentence then says: complete for the labels and for the gap; rows 12 and 18 name examples of their two kinds of code fix.

**Checked, no row needed.**

- A label inside an interpolation's lambda (`$"{F(() => { goto L; L : return 1; })}"`) behaves like row 4.
- A label that is 151 columns wide only because of the space (`case 1 when M(…) :`) is wrapped today; the same label at 150 columns without the space is left on one line. The unchanged width rule decides that, not this question.
- RH6001, RH6002, RH6021, and RH6024 report nothing on any of these labels.

## Internal choices

Question 14, for the spec author's entries:

- **New FMT-SPACE-047 instead of extending FMT-SPACE-042:** `no` — the same gaps get the same output; only where the requirement stands differs.
- **Existing requirements that go stale:** under A, `no` — FMT-SPACE-002's order, and moving the label colon from SHARED-TOUCH-003 to SHARED-TOUCH-002, leave RH6025's decision the same (the comment may touch the colon under either). Under B, `yes` — "RH6025's reports do not change" does not hold: `case 1 /* c */:` is not reported today and is reported under B (row 16). The list also misses, for B, the FMT-SPACE-046 example, whose output `case 1 /* r */: // s` becomes `case 1 /* r */ : // s`, and the SHARED-TOUCH-003 example's `case 1 /* c */:` and `L /* c */:`.
- **Colon on a line of its own (row 10):** `yes` — `case 13` ⏎ `:` stays on two lines, or becomes `case 13:` under the alternative. It is no internal choice. Row 10 already shows it with its output, so it needs no question of its own; remove the entry here. Recommendation unchanged: keep the line break.
- **Analyzers, no rule reports the space:** `yes` in form — under the alternative, `case 3 :` gets a diagnostic. It needs no question: the unchanged RH6021 non-goal leaves a label's colon to no rule, the formatter may do more than the analyzers (P11), and a rule for it would be a new rule, which the issue does not ask for.

My own:

- **Rows 16 and 17 as one row or two:** `no` — presentation only. Recommendation: one row.
