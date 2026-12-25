Role: spec author
Commit: 7916a18
Verdict: spec written

Repair round 1, decision 18 (finding 1) and the check for decision 19 (finding 2). This adds to `05-spec-author.md`. The prompt carried no intended fix beyond the recorded decisions.

## Changed requirements

- **RH5104-007 — The fix is withheld where the comment would pass another comment or a directive, or leave its member** — changed, new title. The second paragraph now names the cause: RH5104-010 goes to a line above the comment's, and the first token of that line lies outside the member for which it goes there.
- The change doc: entry 12 (two more inputs, and the cause), the bullet under *What*, and the decision that names the causes.

Not changed:

- **RH5104-010, and the first paragraph of RH5104-007**: they already say what decision 19 needs. A documentation comment above which the comment goes counts only on the reported comment's own line, so `/** d */ int _b =` / `1; // c` is offered. By the same words it is also offered for a statement inside a member whose documentation starts that line, `/** d */ void M() { a =` / `1; // c`.
- **`RH5104.md` (rule page) and `general-notes.md`**: neither names the narrower cause.

## The condition

Each line RH5104-010 goes to is judged, not only the last:

| Step of RH5104-010 | The member the line's first token must belong to |
|---|---|
| 1: the line on which the code in front of the comment starts | the innermost member that holds that code, or the code itself if it is a member |
| 3: the line on which the attribute lists or documentation of a declaration start | the innermost member that holds that declaration, or the declaration itself if it is a member |

The member of step 3 can differ from that of step 1. In the pinned case `int _s; int _t; // t` below documentation, `_t` starts on the comment's line, so step 1 is not judged; step 3 goes to the documentation of `_s`, and that line starts inside `_s`. The fix stays offered.

Every failing row of the auditor's table is refused by step 1. `int _a; void M([X]` / `int /* c */ b)` is refused by step 3.

## Examples for the tests

- RH5104-007: the two new examples, one refused and one offered.
- The rows of finding 1 the spec does not show: attribute list of a parameter, local function with an attribute list, switch arm, initializer element, and `_a` with documentation and `[Obsolete]` above it.
- The top-level block `int a = 1; { a++;` / `a++; } // c`: now offered, above the line of `int a = 1;`.
- Decision 19: the failing members of finding 2, and the documented method with a statement on its line.

## Examples checked

Run in a clone outside the repository at 7916a18, LF and CRLF.

- RH5104-007, refused example: `compile-fixture.sh` compiles. `apply-fix.sh RH5104` still offers all six; the implementer changes that.
- RH5104-007, offered example: input and output compile, and the fix gives exactly the output shown.
- Change doc, entry 12: compiles. The fix is still offered for `// declarator` and `// header` only; the other four are refused already.
- `/** d */ int _b =` / `1; // c`: no fix is offered yet (finding 2).
- `scripts/test.sh --project architecture`, with the changed documents: 368 of 368 pass.

Not run: the *before* of the two inputs added to entry 12 on `main`. It rests on `19-auditor.md` for the declarator, and on the rule of `main`, above the comment's line, for `// header`.

## Output questions

_None._

## Internal choices

- **Decision 18 is applied per step, not to the final target line alone.** Taken literally, "starts with code outside the member that holds the comment" would also refuse `int _s; int _t; // t` below documentation, which 15A and decision 9 offer and a test pins.
- **A top-level statement and a namespace are not members here**, and code no member holds is never refused. This follows decision 12 (a statement behind a statement) and 18A, which names only a member. So `using System; using Text =` / `System.String; // c` stays offered. Alternative: count the top-level statements as one member, which refuses a statement behind a `using` directive on the same line.
- **`{` or `}` in front of the member on its line counts as code outside it**, as in `{ int _b =` / `1; // c`. The fix is refused there already.

## Follow-up candidates

_None._
