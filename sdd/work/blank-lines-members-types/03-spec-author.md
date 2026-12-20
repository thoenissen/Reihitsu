Role: spec author
Commit: 279babc3 (the merge of `origin/main` at f9aa54ed); the spec and change-doc updates below are in the commit that carries this handover
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The lead's note that `main` changed `sdd/specs/formatter/blank-lines.md` heavily does not hold: `git diff 94398a0c f9aa54ed` leaves that spec untouched. Main changed the formatter specs `line-breaks-attributes-accessors`, `line-breaks-joins`, `line-breaks-lists-expressions`, `line-breaks-statements`, `line-breaks`, `indentation`, `pipeline`, `structural-transforms`, and `unsupported-syntax`, the shared code-fix specs, and the layout fixes (RH5110, RH5403, RH5404, RH5417).

## Merge resolution

- One conflict, in the `Uses` row of `sdd/specs/formatter/structural-transforms.md`. Main's side adds FMT-BREAK-068 and SHARED-ATTR-027 and drops RH5110-005, which main retired. The run's side adds FMT-BLANK-021. The resolution is main's row with FMT-BLANK-021 added at its sorted place. The rest of the file, the run's output updates and its two sentences naming FMT-BLANK-021, merged without conflict.
- Merge commit 279babc3 (`[skip ci]`). It holds only the merge's files. The lead's unstaged edit to `00-lead.md` was left out.
- Requirement IDs: main added no FMT-BLANK ID. FMT-BLANK-021 to FMT-BLANK-025 are still free on `main` and sit in `requirement-ids.txt` at their sorted place. `scripts/test.sh --project architecture` on the merged tree: 310 passed. The only failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BLANK-021 to FMT-BLANK-025 having no tests yet, as before the merge.

## What I changed

- **`sdd/specs/analyzer/RH5110.md`**: the run's earlier edit to the output of the RH5110-006 example (*the other side of the condition*) is reverted. That edit added blank lines behind `int _a;` and behind `/* f */ int _b;` on the grounds that "Fix All formats the whole class". After #2316 that no longer holds. The fix lays out only the constraint clauses and keeps the body as written (RH5110-003). The line break it writes between two members that shared a line comes without a blank line (SHARED-FIX-007, *Shared line* and *Blank lines*), and the run does not change that requirement. `scripts/apply-fix.sh RH5110` on the example, with the markup removed, gives exactly main's output.
- **Main's new formatter examples that this change makes stale (outputs only).** I found these with a Roslyn gap check over every C# block that main added or changed, then sorted the hits by hand into inputs, node-level examples, and whole-document outputs:
  - `formatter/line-breaks-attributes-accessors.md`, 4 outputs: the top-level `class A : Attribute;` / `class B : Attribute;` (/ `class F` / `class R`) lines get blank lines between them (FMT-BLANK-021). These are the param/typevar example, the FMT-BREAK-068 example and its other side, and the accessor-list specifier example.
  - `formatter/structural-transforms.md`, 3 outputs, the same attribute classes: the param/typevar split example, the lambda merge example, and the method `param:`/`typevar:` merge example.
  - `formatter/unsupported-syntax.md`, the output of the *other side* example of the accessor-list comment requirement: the blank line between the undocumented fields `_r` and `_h` is removed (FMT-BLANK-022).
  - Left alone: the node-level FMT-PIPE-018 example in `pipeline.md` (a `#endif` in front of a method, written back with the target), the analyzer and code-fix inputs (markup), and every code-fix output under SHARED-FIX-006 and FMT-PIPE-035, where the fix keeps the gaps between members. The other sorts of change docs are records of their decisions and are not edited.
- **`sdd/changes/2026-12/blank-lines-members-types.md`**:
  - *Visible output changes* intro: code-fix results now change only where a fix lays out a whole node that holds a switch section behind a section ending with `}`. No fix lays out a whole node that holds two members any more.
  - *Code fixes that format a whole node*: RH5110 is removed from the list, and the paragraph now states why its result does not change (RH5110-003). It also states that a shared-line split writes no blank line (SHARED-FIX-007). RH3004 is narrowed to the expression-body case. The RH5110 example is replaced by an RH5205 example, checked below.
  - Every other example in the doc still holds (see *Examples checked*).
- `formatter/blank-lines.md` and the run's other spec edits needed no change.

## Changed requirements

None added or changed in this round. Examples only: the stale outputs listed above, and the RH5110-006 output, reverted to `main`.

## Examples for the tests

Unchanged from 01: FMT-BLANK-021 to FMT-BLANK-025, the FMT-BLANK-006 member example, the change doc's decided example, and its code-fix example, which is now RH5205 instead of RH5110. The RH5110 tests keep `main`'s expected outputs.

## Examples checked

All runs used the merged tree (279babc3 + working tree), with fixtures under `/tmp/sa3/`.

- Change doc, formatter part: `scripts/format.sh --force` on the 10 inputs, run twice. Each result equals its "Before" block, or the input where the doc says "Before: unchanged", apart from the final newline. Each "After" differs from its "Before" only in blank lines. My gap check finds none of the new gaps left open in an "After", except the intended directive case (FMT-BLANK-006). `scripts/compile-fixture.sh` on all 27 blocks: 25 compile; the two top-level-statement blocks are parsed only (CS8805, library compile).
- Change doc, code-fix part: `scripts/apply-fix.sh RH5205` on the new input gives exactly "Before" (LF and CRLF). `scripts/format.sh` on that result changes nothing, so the fix's result is the formatter's. "After" is "Before" plus the FMT-BLANK-025 blank line. Input and output compile. The old RH5110 example: `apply-fix.sh RH5110` gives its "Before" and leaves `int _x;` / `void M()` and the sections as written, so an "After" with blank lines would not be the fix's result. That is why the example was replaced.
- Whole-node fixes, probed with a lambda holding `case 1: y++; break;` directly followed by `default:`:
  - The fixes of RH3208, RH3202 (and RH3203 through the same `ExpressionBodyCodeFixUtilities`), RH5205, and RH3004 on an expression-body anonymous method write FMT-BLANK-004's blank line in front of `default:`, so the blank-line phase runs over the node.
  - RH3004 on a block body does not write it: the fix keeps the statements as written (`MoveStatementsAsync`).
  - RH5404 on `class C { void M() { } void N() { } }` gives the two members without a blank line, as the doc states.
- `formatter/blank-lines.md`: all 81 example pairs were extracted and formatted twice. 66 match exactly. 14 differ only in the blank lines the run adds or removes: FMT-BLANK-006's member example, FMT-BLANK-020's `G`/`H` output, and FMT-BLANK-021 to FMT-BLANK-025. One differs in a column. That one is FMT-BLANK-020's first example, outside the run's diff (see *Follow-up candidates*).
- The run's edited outputs in `horizontal-spacing`, `line-breaks-declarations`, `line-breaks-joins`, `line-breaks-lists-expressions`, `line-breaks-statements`, `pipeline` (the `␍` example), `structural-transforms`, and `switch-case-braces` (C# 10 and C# 11 via `--lang-version`): every input was formatted twice, and each result matches its output apart from blank lines. The gap check is clean on every output.
- My 8 updated `main` outputs: the formatted inputs differ from the outputs only in the blank lines I added or removed. The gap check is clean.
- Questions: the inputs of Q1, Q2, Q3, Q5, Q6, S1, S2, S3, S4, and S5 (both inputs), and the S5 statement snippet, were formatted twice. Each gives its stated "Before". Every "After" differs from its input's formatted output only in blank lines. `apply-fix.sh --diagnostics-only RH5020` gives S1's input 1 diagnostic (`/* c */`), option B's output 2, and option A's output none. All question blocks compile, apart from Q2's three blocks (top-level, CS8805, parsed only).

## Output questions

The maintainer has not answered batch 1; nothing is decided here. Main's merge changes none of these questions:

- **Q1, Q2, Q3, Q5, Q6** (01-spec-author.md): Input, Before, and every After hold as written.
- **S1, S2, S3, S4, S5** (02-skeptic.md): Input, Before, and every After hold as written. The RH5020 claims in S1 hold.
- **S6 no longer holds.** On the merged code, the RH5110 fix keeps the type's body as written (RH5110-003, #2316), so the run changes no RH5110 result, and the question about RH5110 no longer arises. The code-fix case that is still in question is a fix that lays out a whole node holding a switch. The corrected block, with the same option labels:

**S6 · Code fix · RH5205 Statement lambda opening braces should be aligned, on a lambda whose switch has a braced section**

Input:
```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
            {
                switch (x)
                {
                    case 1:
                        {
                            x++;

                            break;
                        }
                    default:
                        {
                            x--;

                            break;
                        }
                }
            };
    }
}
```

Before (`main`, `scripts/apply-fix.sh RH5205`): the fix lays out the whole lambda as the formatter does, and the sections stay without a blank line between them:
```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        x++;

                                        break;
                                    }
                                default:
                                    {
                                        x--;

                                        break;
                                    }
                            }
                        };
    }
}
```

After, A (recommended, the draft; the fix lays out the lambda as the formatter does):
```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        x++;

                                        break;
                                    }

                                default:
                                    {
                                        x--;

                                        break;
                                    }
                            }
                        };
    }
}
```

After, B: as Before. The fix leaves the gap between the sections as written. This needs a change to the fix outside the run's issues.

Why A: the fix already lays out the whole lambda as the formatter does, so its result stays what the formatter writes. The same holds for the RH3208 fix on a local function, the RH3202 and RH3203 fixes that turn an expression body into a block, and the RH3004 fix where the lambda it writes has an expression body. The RH5110 fix and the parts-based layout fixes keep the body, and the gaps between members, as written, so their results do not change.

## Internal choices

- RH5110-006's output goes back to `main`'s. The alternative, keeping blank lines between the split members, would contradict SHARED-FIX-007 (*Blank lines*), which the run does not change. The result is that a shared-line split by a layout fix (RH5110, RH5404, …) still leaves two members without a blank line, which formatting the document then adds. That follows the existing decision that a fix's blank lines follow SHARED-FIX-006. It is not a new visible change of this run.
- In the change doc, the code-fix example is RH5205 rather than RH3208 or RH3202. Its input is the smallest one that reaches a whole-node layout with a `}`-ending section.
- The other change docs (`sdd/changes/2026-12/*` from main) were left unedited, although some of their examples show adjacent types. They record their own decisions, not current output.

## Follow-up candidates

**FMT-BLANK-020's first example is stale on `main` (outside the run, pre-existing on `main`; not caused by the merge or the run)**

Input: the first example of FMT-BLANK-020 in `sdd/specs/formatter/blank-lines.md` (`int[] F = [⏎        1⏎        // end of list⏎⏎    ];` …).

The spec's output puts `// end of list` in the column of `]`:
```csharp
    int[] F = [
                  1

              // end of list
              ];
```

Today's `scripts/format.sh` output, which `CommentBeforeBraceBlankLineTests` pins, puts the comment in the column of the elements:
```csharp
    int[] F = [
                  1

                  // end of list
              ];
```

The code and its test agree; only the spec example disagrees, and the example is about blank lines, not the column. Recommended: the lead files it or writes it to the deferred register, as the follow-up filter decides. The fix is an example correction in the spec that owns the comment's column (FMT-INDENT); it is not asked in this run.
