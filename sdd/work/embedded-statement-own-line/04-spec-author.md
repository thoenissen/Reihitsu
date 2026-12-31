Role: spec author
Commit: 672fd04d
Verdict: open question

The draft is amended with batch 2 and decisions 3 to 5. Applying two of the answers to neighbouring inputs gives two outputs each, and nothing recorded picks one, so two output questions are open. The change doc stays `Draft`. Both cases are left out of the specs; every other requirement is complete and can be tested.

Change doc: `sdd/changes/2026-12/embedded-statement-own-line.md`.

**Numbers needed**

- `RH5120`, `RH5121`: two rule IDs, still placeholders. Requirements RH5120-001 to -008 and RH5121-001 to -007 (new since `02-spec-author.md`: RH5120-008 and RH5121-007; RH5120-005 has a new content).
- `FMT-PIPE`: one, FMT-PIPE-045, the next free one on this branch. It occurs in `formatter/pipeline.md`, `formatter/structural-transforms.md`, `formatter/line-breaks-statements.md`, `analyzer/RH5120.md`, the ledger, and the change doc.
- Every other `FMT-*` prefix: none. `SHARED-*`: none. The answers to the open questions need no further number.

## Changed requirements

Since `02-spec-author.md`; what that handover lists and this one does not is unchanged.

- RH5120-001 — `await foreach` and `await using` named, the labeled statement dropped — changed (draft)
- RH5120-004 — "no braces around it"; a header or `while (…)` the formatter cannot keep; RH5204 behind an owner that does not start its line; the `else while` example moved to RH5120-008 — changed (draft)
- RH5120-005 — A statement that cannot keep its lines is laid out like formatted code (was: the fix is withheld) — changed (draft)
- RH5120-006 — example rewritten: the lambda's block now spans lines, because RH5120-008 alone withheld the fix in the old one — changed (draft)
- RH5120-008 — The fix is withheld inside code that another rule reports for standing on one line — added
- RH5121-001 — an `else` behind the closing brace of a loop that is the body of the `if` is not reported — changed (draft)
- RH5121-003 — example of a wrapped condition — changed (draft)
- RH5121-004 — a token of the chain counts only at the start of its line; otherwise the first `if` or its label decides — changed (draft)
- RH5121-005 — examples rewritten, for the reason given for RH5120-006 — changed (draft)
- RH5121-007 — The fix is withheld inside code that another rule reports for standing on one line — added
- FMT-PIPE-045 — The layout-only mode puts no braces around an embedded statement that is a part — added
- FMT-PIPE-035, FMT-STRUCT-001, FMT-BREAK-073 — point to FMT-PIPE-045 — changed

Rule pages, package README, and the `sdd/specs/README.md` rows: unchanged, no correction needed.

## What became of `03-skeptic.md`

| Item | Result |
|---|---|
| Premise 1, "any order" without RH5204 | The change doc (item 9) now claims it for RH5120, RH5121, RH5403, and RH5204; run in all 24 orders |
| Premise 2, today's RH5403 output gets no fix | It gets one (RH5120-005); same runs |
| Premise 3, labeled statement | Dropped from RH5120-001 |
| D1, the withheld fix | Gone with answer 1B; RH5120-005 names both reasons of FMT-PIPE-035 and has an example of case 3 |
| D2, the lost fix of another rule | RH5120-008 and RH5121-007, by the cause. Every row of the table run in ID order and in reverse ID order |
| D2, `if (a) if (b) { … } else { … }` | Withheld for RH5121. In ID order it still ends with RH5406, caused by the RH5403 fix as on `main` (registered follow-up); in reverse order it is laid out |
| D2, members that hold | Fix stays offered; examples below a header and in the block of a `try` |
| Both `await` forms | Named, with an example |
| `do c--; while (a` ⏎ `&& c>0);` | Statement and example in RH5120-004 |
| Owner not at its line's start, RH5204 | Statement in RH5120-004 |
| Code behind the owner on its line; `do …; while (a); while (b) c++;` | No change: RH5120-004 states that it stays, RH5103 reports it |
| Comments, `#pragma`, `#if` in the gaps | No change: RH5120-001 and SHARED-FIX-017 decide them |
| Chain start in the middle of a line (internal choice 1) | RH5121-004, with an example |
| RH5403: `VerifyEmptyCoveredBodyAndCatchAreExcluded`, FMT-PIPE-036 fixtures | No spec change; tests to change |
| Cost of a long `else if` chain | For the implementer; no spec change |
| Question 1 | 1B: RH5120-005, FMT-PIPE-045. Leaves output question 1 |
| Question 2 | 2A: RH5121-004. Leaves output question 2 |
| Question 3 | 3A: RH5121-001 |
| Question 2 of `02-spec-author.md` | 4A: RH5121-003. RH5302 reports the `&&` on the result, and its fix gives the layout of B (run) |
| Internal choices 2, 3 | Done (RH5120-004, RH5120-001) |
| Internal choice 4 | Kept: both specs refer to RH5403-003 |
| Internal choice 5, RH5403 and a missing brace | Kept as it is; no statement |
| Issue goals | "A Fix All breaks all of them" holds with RH5204; the rest as the skeptic says |
| Architecture findings | Owner list: decision 1. The fix needs no verdict from the formatter any more |
| Follow-up candidate (RH5403 fix) | Already recorded in `00-lead.md` |

## Examples for the tests

- RH5120-001: the seven owners; the `await` forms; other kinds, label, header over lines, comment in the gap.
- RH5120-002: two empty statements.
- RH5120-003: nested `using`.
- RH5120-004: one-line bodies of several owners with a label; statements over lines that move as one piece; an owner that does not start its line; the `while (…)` that cannot keep its lines; two comments, no fix.
- RH5120-005: four statements that cannot keep their lines; the line break behind `?.`; a statement whose only later line is joined.
- RH5120-006: label with a comment in a raw interpolated string; the same without the comment gets the fix.
- RH5120-007: C# 10 and C# 11, non-verbatim and verbatim.
- RH5120-008: four withheld cases and a method body; the other side, below a header and in a `try`.
- RH5121-001: reported; not reported, with the loop that ends in a brace. RH5121-002: the same.
- RH5121-003: chain with K&R braces; wrapped condition.
- RH5121-004: one-line chain; label; behind a loop header; behind a statement; a chain whose first `else` stands behind `c++;`; a brace behind code; a chain whose line starts with a closing brace.
- RH5121-005: three withheld cases; N and O without the comment get the fix.
- RH5121-006: C# 10 and C# 11, non-verbatim and verbatim.
- RH5121-007: three withheld cases; the other side, below a header.
- RH5403-001, and in RH5403-003 the example of empty blocks and the sentence about `if (x) { } else if (y) { … }` on one line.
- FMT-PIPE-045: its example, through `FormatNodeInDocumentAsync` with the header and the embedded statement as parts; also with a `do` and its `while (…);` as third part.
- Change doc item 9: RH5120, RH5121, RH5204, RH5403 in several orders, on the issue's input, on today's RH5403 output, on `while (a) if (c > 0) { c--; }`, and on two `using` headers above one block.

## Examples checked

Nothing of this is built. I ran the examples in a throwaway prototype in a clone under `/tmp`, not committed; it shows what the requirements produce together and is no implementation to copy.

- Every C# block of RH5120, RH5121, RH5403, and the change doc (wrapped in a method) — `scripts/compile-fixture.sh`: compiles, except the first block of RH5120-001 and four change-doc blocks with `fixed`: parsed only, `CS9401` on `unsafe`.
- Every block of the three specs — `apply-fix.sh --diagnostics-only`: the reported spans start where marked; the blocks for C# 10 with `--lang-version 10`.
- Every before/after pair of RH5120 and RH5121, FMT-PIPE-045 (through the RH5120 fix), both rule pages, and the change doc — `apply-fix.sh`: the result is the second block (LF). CRLF runs had the same status as LF.
- Every "no code fix is offered" of RH5120-004, -006, -008, RH5121-005, -007 — `apply-fix.sh`: none offered; without the comment, the fix of RH5120-006 and of RH5121-005 is offered.
- Change doc item 9 — 24 orders of the four rules on six inputs: one result per input, nothing left reported.
- RH5302 on the result of RH5121-003 — `apply-fix.sh` on `main`'s code.
- Corpus: no RH5120 and no RH5121 diagnostic, and no RH5403 diagnostic with the wider condition, in `thoenissen/Scruffy` (1062 files); `src/` per `03-skeptic.md`.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, because the rules and tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

**1 · RH5120 (new) · Embedded statements must start on their own line — missing braces inside a statement that is laid out like formatted code**

Input:
```csharp
foreach (var x in xs) if (x > 0)
    c--;
while (a) while (b) N(c,
    c);
foreach (var x in xs) switch (x)
{
    case 1:
        c--;
        c++;
        break;
}
```

Before (`main`): nothing is reported about the line the inner statement starts on.

After, A — the fix adds the braces that formatting writes inside the moved statement:
```csharp
foreach (var x in xs)
    if (x > 0)
    {
        c--;
    }
while (a)
    while (b)
    {
        N(c,
          c);
    }
foreach (var x in xs)
    switch (x)
    {
        case 1:
            {
                c--;
                c++;
            }
            break;
    }
```

After, B (recommended) — the fix adds no braces anywhere:
```csharp
foreach (var x in xs)
    if (x > 0)
        c--;
while (a)
    while (b)
        N(c,
          c);
foreach (var x in xs)
    switch (x)
    {
        case 1:
            c--;
            c++;
            break;
    }
```

In both, the moved statement itself gets no braces around it, as decided. The three kinds are complete: the body of an `if` or `else`, the body of a loop, `using`, `lock`, or `fixed`, and a switch section.

Why B: the fix is about the line, and the missing braces of an `if` have a warning and a fix of their own.

For the lead: answer 1B says "laid out like formatted code, without new braces around it", which read literally gives A; answer 2A of batch 1 says the fix adds no braces, which gives B. The input of 1B held no such body. With A, the second statement depends on the order: the fix of the inner diagnostic first leaves no braces, the fix of the outer one first adds them. Both outputs were run in the prototype. The first shape is common for people who leave out braces; no corpus hit. It touches RH5120-005 and FMT-PIPE-045. After the answer, the last sentence of the first paragraph of both goes, and:

- A: both add that bodies and switch sections inside the statement get the braces FMT-STRUCT-001 and FMT-SWITCH-001 state. The RH5120 page then says "It adds no braces around the body".
- B: both add that no braces are added inside the statement either; FMT-STRUCT-001 and FMT-SWITCH-001 point to FMT-PIPE-045.

**2 · RH5121 (new) · An else must start on its own line — an `else` behind a closing brace that does not stand under its `if`**

Input:
```csharp
while (b) if (a)
{
    c++;
} else
{
    c--;
}
if (a)
    {
        c++;
    } else
    {
        c--;
    }
```

Before (`main`): no `else` is reported.

After, A (recommended) — under the closing brace:
```csharp
while (b) if (a)
{
    c++;
}
else
{
    c--;
}
if (a)
    {
        c++;
    }
    else
    {
        c--;
    }
```

After, B — under its `if`:
```csharp
while (b) if (a)
{
    c++;
}
          else
{
    c--;
}
if (a)
    {
        c++;
    }
else
    {
        c--;
    }
```

An `else` behind a block on one line goes under its `if` in both, as decided, and where the brace already stands under the `if`, A and B are the same.

Why A: the `else` stays in line with the braces of both branches.

For the lead: answer 2A says "under its `if`, also when the `if` does not start its line", which read literally gives B, but its inputs held only blocks on one line, and the reason given there, that the `else` must not look as if it belonged to the `while`, speaks for B here too. The earlier draft had A without naming the difference. A was run, B is derived by hand. With A, all 24 orders of the four rules end in the same layout on the first statement. It touches RH5121-004. After the answer, the last sentence of its normative part goes, and:

- A: a first condition is added, "When the closing brace in front of the `else` starts its line, the column of that brace."
- B: nothing is added.

## Internal choices

- FMT-PIPE-045 is a requirement of its own and not a sentence in FMT-PIPE-035: it has its own reason, and the caller options FMT-PIPE-037 and FMT-PIPE-038 are requirements of their own too. Alternative: amend FMT-PIPE-035, which needs no new number.
- FMT-PIPE-045 needs no new argument at the entry point: passing the embedded statement itself as a part is the condition, and only the RH5120 fix does so. Alternative: a flag the caller sets.
- RH5120-008 withholds the fix in the body of an `if` or `else` only when the body starts on the header's line. Below the header, RH5406 keeps a fix once the body spans lines, so nothing is lost.
- RH5120-008 does not ask whether the other rule is turned off, or whether it offers a fix (as for the lambda, which stays with both reports). Alternative: reading either, which is no cheap check of the syntax.
- RH5121-007 refers to the list of RH5120-008 instead of repeating it.

For the implementer: `sdd/formatter-architecture.md` does not mention the new condition of the structural transforms.

## Architecture findings

None beyond decision 1. RH5120-008 and RH5121-007 share one condition, which needs one owner that both fixes read.

## Follow-up candidates

_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
