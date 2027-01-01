Role: spec author
Commit: 8d66f88
Verdict: spec written

Repair round 2: findings 1 (spec side) and 3 of `13-auditor.md`. The finding's suggested guard was checked, not taken over; it misses inputs (*Evidence for the class*). No new number is needed.

**One result contradicts the reason of decision 8** (finding A below): a label of a nested `switch` is not the only case that needs document order. The lead decides it before the implementer starts. The specs written here hold for every outcome that keeps the withheld class.

## Changed requirements

- SHARED-BRACE-003 — changed: one more case withholds the fix, *A label behind the body whose column another fix can change*; its reason and three examples
- SHARED-FIX-002, SHARED-BRACE-002, RH5122-004, RH5123 — unchanged; none of them names the Fix All provider
- `shared/code-fixes.md` — finding 3: one space removed in the `Uses` row
- Change doc — header row, *What*, visible change 11, two decisions, two rejected alternatives

The class, all three conditions together:

1. a `case` or `default` label follows the body on its last line;
2. no label in front of it in the same `switch` starts its line (the same test as RH5122-004);
3. the first character that is not whitespace on the line of that `switch`'s `{` is neither the start of its `switch` keyword nor the `{`.

## Evidence for the class

A harness outside the repository ran the Release fixes of this branch twice per document, once with Roslyn's batch fixer and once with `DocumentOrderFixAllProvider`, each candidate guard in front of both, and compared the texts. Generated documents: nested `switch` statements, unbraced and braced `if`/`else`, lambdas in the header, random line breaks and comments; RH5405, RH5406, and RH5407.

| Guard | Runs compared | Different, without finding A |
|---|---|---|
| none | 9,205 + 8,042 | 16 + 44 |
| suggested in finding 1: the line starts with code outside the `switch` | 8,018 | 42 |
| the class above | 8,079 + 7,782 + 6,801 | 0 |

- What the suggested guard misses: a header that spans lines and holds a lambda with an unbraced body, whose end stands on the line of the `{` (second example of SHARED-BRACE-003).
- Condition 2 is not in decision 8's wording. Without it, the fix would also be withheld where the column comes from a label above and no fix changes it (third example).
- Withheld although no fix changes the column: a line of the `{` that starts with a comment, an attribute list, or a part of the header that holds no body, such as `+ y) {`. A guard that compares the nearest statement of the line's first token gives those cases back and also left no difference (7,936 + 6,929 runs); it needs extra handling for comments and multi-line tokens, so the two-position check is specified.

## Examples for the tests

- SHARED-BRACE-003, example 1 (label of an outer `switch` in front). The three tests `FixAllMovesTheLabelsOfNestedSwitchesBehindTheBodiesInDocumentOrder` assert another result now: the body in front of `case 6:` keeps its diagnostic and gets no fix. RH5406 and RH5407 need the same example with their own bodies.
- SHARED-BRACE-003, example 2 (lambda in the governing expression): new.
- SHARED-BRACE-003, example 3 (a label above that starts its line; a line that starts with the `{`): new. The line that starts with `switch` is in `FixPutsALabelBehindTheBodyInTheColumnOfTheLabels`.
- The rest of the class, one withheld case each: an earlier statement in front of the `switch` on its line (change doc, item 11), a `{` of a block, a comment.
- Released: after the RH5122 fix on the same input, the brace fix is offered.
- Finding A, if the lead takes it up: both inputs there, and the same for RH5406.

`LabelBehindCodeThatOtherFixesMoveGetsOneLayoutInEveryOrder` is not in the class; its expected value stays.

## Examples checked

- SHARED-BRACE-003, examples 1 to 3: `scripts/compile-fixture.sh` — all six blocks compile; the guard is not built, so the results come from the harness with the guard in front of the batch fixer, and they equal the written blocks exactly.
- Change doc, item 11, in a method: compiles; the harness withholds the fix for `return 2;` only.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Findings for the lead

**A. The batch fixer breaks SHARED-FIX-002 where two reported bodies end at the same token, and can drop a brace.** Both bodies then get their closing brace at one position. The batch fixer keeps one of two different insertions, and merges two equal ones into one. `main` (448730e, built and run) does this today; this branch's current tree does not, because of `DocumentOrderFixAllProvider`. Carrying out decision 8 with Roslyn's batch fixer brings it back.

Input, two `if` statements in one column, RH5405:

```csharp
if (a)
if (b) return 1;

return 0;
```

Fix All with the batch fixer; the closing brace of `if (a)` is missing, so the file does not compile:

```csharp
if (a)
{
if (b)
{
    return 1;
}

return 0;
```

Fix All in document order, as SHARED-FIX-002 demands:

```csharp
if (a)
{
if (b)
{
    return 1;
}
}

return 0;
```

With the inner `if` indented one level deeper, `if (a)` ⏎ `    if (b) return 1;`, the batch fixer wraps the outer body only, and a second Fix All is needed. RH5406 does both as well, for example for a `return F(1,` ⏎ `2);` below two `if` statements. In all generated runs, every difference that the class above does not cover was of this kind (27 in 8,079).

- It is no output question: the unchanged SHARED-FIX-002 and SHARED-FIX-003 decide the output.
- SHARED-BRACE-003 cannot take it in: nested `if` statements without braces are common code, and the single fixes are right there.
- Choice: (1) a Fix All for the three rules that is not quadratic on ordinary code and right here, in this run — recommended, because the current tree is right and the run would otherwise undo that; (2) Roslyn's batch fixer as on `main`, with the candidate below filed.

## Output questions

_None._ The withheld class is rare: RH5122 reports every label in it.

## Internal choices

- The class is a case of SHARED-BRACE-003, not a requirement of its own. Alternative: a new SHARED-BRACE number.
- Condition 3 reads the start of one line. Alternative: the nearest-statement check above.
- The rule pages stay as they are: a withheld fix in a corner case.

## Follow-up candidates

- Only if the lead takes choice 2 of finding A: Fix All of RH5405 and RH5406 (RH5407 shares the base, not run) on two reported bodies that end at the same token. It damages user code: the result lacks a closing brace and does not compile. Caller: Fix All of the code fix in an IDE or `dotnet format`. Corpus file: not searched.
