Role: spec author
Commit: 5bd5f04
Verdict: #2023: change doc written; #2025: spec written (no spec change required)

The prompt carried the maintainer's answer to output question 1 of `02-skeptic.md` (option B) and the lane widening (decision 9). It carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## thoenissen/Reihitsu#2023

### Change doc

`sdd/changes/2026-11/assigned-initializer-brace-joins.md`, `Status: Draft`. It lists the formatter output change (inputs `a` to `f`), the changed results of the RH5301, RH5111, RH5303, and RH5304 fixes, and states that no diagnostic and no rule page changes in this draft. Output question 1 below decides the RH5111 part.

Facts behind the doc's *Why*, from `scripts/format.sh` on this branch:
- Today the line of the brace depends on what the initializer holds. `Inner = { X = 1 }` puts it on its own line. `Inner = { X = 1, Inner = { X = 2 } }` and `Map = { [0] = { X = 1 } }` keep the outer brace on the `=` line in a first run.
- A second run moves that outer brace onto a line of its own, so this output is not idempotent today. Inputs `e` and `f` in the change doc show it. Answer B removes the case.

### Changed requirements

- FMT-BREAK-016 — Assignments keep target, operator, and value together — changed:
  - Its join of the operator and the opening brace now covers every initializer assigned inside an object initializer: the right operand of an assignment that is an element of an object initializer, with a member or an index as target, whatever the initializer holds. It used to cover only a collection initializer.
  - The qualifier gets an example on each side. The other side is an object creation behind the `=` (`Next = new D { X = 3 }`), whose `{` FMT-BREAK-021 puts on a line of its own.
  - *Why* is extended.
  - A new example covers the empty initializer, the member-setting initializer (one-line and brace-below forms), an index target, and the object-creation counterpart.
- FMT-BREAK-021 — Object initializers are always laid out over several lines — changed: it names the empty and member-setting initializers assigned inside an object initializer next to the collection initializer. Their brace stays on the `=` line (FMT-BREAK-016), and every element and the closing brace go on lines of their own.
- FMT-INDENT-023 — Initializers without a keyword align to their brace — changed:
  - Title, first sentence, *Why*, and example changed. The sentence "an opening brace that starts a line takes the column of the assigned member" is gone, because no input reaches such a brace any more: the brace is joined, and a comment in front of it is refused (FMT-UNSUP-020).
  - The assigned initializer now joins the list of initializers whose closing brace takes the opening brace's column.
  - The example's input now has the brace on the `=` line, so it shows indentation, not the join.
- RH5304-001, RH5304-004 — clarified (wording only): the brace's line is attributed to FMT-BREAK-016, which owns it since 89aabad, and the elements' lines to FMT-BREAK-021. `Uses` gains FMT-BREAK-016. Behavior is unchanged.
- RH5111-002 — not edited. Its *Why* ("its opening brace goes on a line of its own") and the matching sentence on `documentation/rules/RH5111.md` (line 24) are false once answer B is built. Output question 1 decides how they change.

No requirement ID added; the ledger is unchanged.

### Examples for the tests

- FMT-BREAK-016: the new example "an empty initializer, an initializer that sets members, and one assigned to an index join the `=` …".
- FMT-INDENT-023: the changed example.
- The change doc's formatter input `a`–`f`. Cells `e` and `f` are today's non-idempotent shapes, so a second-pass check belongs on them.
- The four fix results in the change doc: RH5301, RH5111, RH5303, RH5304.

### Examples checked

Fixtures were in the session scratchpad, outside the repository.
- FMT-BREAK-016 new example:
  - `scripts/compile-fixture.sh`: input and output both compile.
  - `scripts/format.sh` on the input and on the output gives the example's output except exactly at the four assigned-initializer braces, which today go below the `=`. Everything else matches today's output, the `Next = new D` creation and `Map = {` included.
- FMT-INDENT-023 changed example: both compile. `scripts/format.sh` differs from the example only at `Child = {`, which today goes below the `=`. The array initializer `b` matches.
- Change doc formatter input:
  - Compiles. The *Before* block is `scripts/format.sh`, first run.
  - A second run changes only the outer braces of `e` and `f`, as the doc states.
  - The *After* block compiles. `scripts/format.sh` on it differs from it only at the six changed braces and their blocks.
  - A script that joins each brace below a `=` and shifts its block produced the *After* block from the second-run output, and it equals the hand-written one.
- Change doc fix results:
  - Inputs compile. The *before* results are today's `scripts/apply-fix.sh RH5301|RH5111|RH5303|RH5304` results, LF arm; the CRLF arm is fixed too.
  - The *after* results were derived from those with the same join script. They compile, and `scripts/format.sh` on them differs only at the `Inner = {` block.
- Diagnostics on the expected output:
  - `scripts/apply-fix.sh` ran for every RH5xxx and RH6xxx ID that has a code fix, on a fixture of the expected B layout (the change doc's shapes plus empty and nested variants). All gave `no-diagnostic`, except RH5603, which reported the fixture's final newline, an artifact of the fixture.
  - The RH50xx IDs without a fix (RH5033–RH5049) are comment-placement rules, and the fixture holds no comment.
  - RH5111, RH5301, RH5303, and RH5304 also give `no-diagnostic` on a misaligned `Items = {⏎  },` and `Inner = {⏎X = 1⏎      }` (see the follow-up candidate).
- `scripts/test.sh --project architecture`: 281 passed.

### Output questions

**1 · RH5111 · Assignments must have proper line breaks — an empty initializer or one that sets members, below the `=`**

Input:
```csharp
var c = new C
        {
            Inner =
            {
                X = 1
            },
            Items =
            {
            }
        };
```

Before (`main`): not reported. Today `L =⏎{ 1 }` with a collection initializer is reported, and so is `P =⏎1`.

After, A: not reported, as today.

After, B (recommended): each assignment is reported, and the fix joins the brace to the `=`:
```csharp
var c = new C
        {
            {|RH5111:Inner =
            {
                X = 1
            }|},
            {|RH5111:Items =
            {
            }|}
        };
```
```csharp
var c = new C
        {
            Inner = {
                        X = 1
                    },
            Items = {
                    }
        };
```

Why B: the formatter now lays these out like a collection initializer, which RH5111 already reports below the `=`. The rule's only stated reason for the exception was that their brace goes on a line of its own, and answer B removes that reason.

Background for the lead, not for the maintainer:
- RH5111-002 exempts every initializer that is not a `CollectionInitializerExpression` (`RH5111AssignmentsMustHaveProperLineBreaksAnalyzer`). Its *Why* and the RH5111 rule page give the brace's own line as the reason.
- Under A, both texts are rewritten without that reason. Under B, RH5111-002 drops the exception, its example's `Inner =⏎{` gets the diagnostic, and the rule page sentence goes. That is a behavior change of the rule, listed in this change doc, or in a doc of its own if the lead moves it to a follow-up.
- Under *P11*, this is the rule's own gap (the `=` of an assignment is RH5111's construct). The lead may instead file it as an `agent-filed` follow-up and leave RH5111-002 as it is in this run. Its *Why* and the rule page still need a true reason then, for example "the rule leaves the brace of a nested object initializer to the formatter".

Two further changes are listed in the change doc but are not open questions here. FMT-BREAK-016's unchanged first sentence (every assignment's value starts on the operator line) decides them once answer B removed the exception, and the spec is written on them. If the lead still asks them as boundary checks of answer B (*Both sides of a boundary*), these are the blocks:

**2 · Formatter — the opening brace written below the `=` (the layout `main` writes)**

Input:
```csharp
var c = new C
        {
            Inner =
            {
                X = 1
            }
        };
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
var c = new C
        {
            Inner = {
                        X = 1
                    }
        };
```

After, B: unchanged, so only a brace the author wrote on the `=` line stays there.

Why A: answer B lays these out like `Items = { 1 }`, whose brace joins the `=` wherever it was written.

**3 · Formatter — an initializer assigned to an index**

Input:
```csharp
var f = new C { Map = { [0] = { X = 1 } } };
```

Before (`main`, first run; a second run moves `Map`'s brace onto its own line):
```csharp
var f = new C
        {
            Map = {
                      [0] =
                      {
                          X = 1
                      }
                  }
        };
```

After, A (recommended):
```csharp
var f = new C
        {
            Map = {
                      [0] = {
                                X = 1
                            }
                  }
        };
```

After, B: `[0] =⏎{` stays as *Before*, and `Map = {` stays on the `=` line.

Why A: a collection initializer assigned to an index (`[0] = { 1 }`) already joins its `=` today.

If the maintainer picks B on 2 or 3, FMT-BREAK-016's new sentence and example, FMT-BREAK-021's `[0] = { … }`, and FMT-INDENT-023's `[0] = { … }` are narrowed, and the change doc drops `c`, `d`, and `f`.

### Internal choices

- The change doc is filed under `sdd/changes/2026-11/` with `Date 2026-11`, the month it was written. If the PR merges in December, the lead moves it to `2026-12`. Alternative: `2026-12` now, which guesses the merge.
- RH5304's `Uses` gains FMT-BREAK-016, and FMT-BREAK-021 stays for the elements. Alternative: keep citing FMT-BREAK-021 for the brace, which since 89aabad says it does not decide that gap.
- FMT-PIPE-024's row in `pipeline.md` (the line-break phase "keeps the opening brace of an assigned collection initializer on the assignment's line" for a root that is that initializer) is left as it is. No caller formats an assigned initializer as the root (skeptic 02), so widening it would decide no visible output. Alternative: widen it to every initializer assigned inside an object initializer, which only matters if the implementation's root fact is widened too.
- RH5111-002 and the RH5111 rule page are left untouched until output question 1 is answered, so the spec does not record an undecided case. Alternative: rewrite the *Why* now on recommendation B.

### Follow-up candidates

**RH5301 / RH5304 — layout of an empty initializer or one that sets members, assigned inside an object initializer, is reported by no rule**

This holds today and after this change. P11 makes it a new-rule candidate for the member-setting initializer, and RH5304's own gap for the empty `Items = { }` assigned to a collection member, which the parser reads as an object initializer.
- RH5304 checks only `CollectionInitializerExpression`.
- RH5301 checks only the initializer of an object creation.
- RH5111 exempts these initializers (output question 1).

Input, not reported by RH5111, RH5301, RH5303, or RH5304 (`scripts/apply-fix.sh`: `no-diagnostic` on each):
```csharp
var a = new C
        {
            Items = {
              },
            Inner = {
               X = 1
                         }
        };
```
The formatter writes:
```csharp
var a = new C
        {
            Items = {
                    },
            Inner = {
                        X = 1
                    }
        };
```

## thoenissen/Reihitsu#2025

No spec change; answer B does not touch it. FMT-BREAK-022's constructs (collection expression, list pattern, positional and property pattern clauses, parenthesized pattern, complex element initializer) do not include an initializer assigned inside an object initializer. The FMT-BREAK-016/021 change touches only the object-initializer path of `VisitInitializerExpression`, not its complex-element branch. Earlier result: `01-spec-author.md`.

## Whole run

- Files changed: `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/indentation.md`, `sdd/specs/analyzer/RH5304.md`, `sdd/changes/2026-11/assigned-initializer-brace-joins.md` (new), and this handover.
- `scripts/test.sh --project architecture`: 281 passed.
- In the repository's own `.cs` sources, `rg` finds no object initializer member written as `Name =⏎{` outside test-data strings, so the self-hosting formatter rows should not be affected by the layout change. Not run.
