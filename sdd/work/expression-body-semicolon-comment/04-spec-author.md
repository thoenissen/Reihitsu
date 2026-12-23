Role: spec author
Commit: 718db99
Verdict: spec written

Amends the spec diff of 1c11d09 with the three rewordings the lead accepted (`00-lead.md`, decision 2). Each wording was derived again from the code. No visible output changes, no new requirement ID.

## Changed requirements

- FMT-STRUCT-006 — The converted body keeps the expression's trivia — clarified: the conversion does not carry a comment in the leading trivia of the token behind the `;`. One on a line of its own stays above the next member; a documentation comment behind the `;` is placed by FMT-DOC-001 in front of a member and by FMT-DOC-003 in front of a token such as the type's `}`. Both IDs are new under `Uses`. One example added.
- FMT-PIPE-013 — Wrapping code in a block keeps the comments' layout — clarified: the sentence holds only for an expression body converted into a block, names the trailing trivia of its `;`, the statement that block holds, and that block's closing brace.
- FMT-STRUCT-026 — The phase writes only the separators its text needs — clarified: the bullet on kept gaps now names the cause, comments behind a `;` or `}` the transform removes that it puts behind a token it creates, with the converted expression body and the accessor's block body as instances.

## Examples for the tests

As in `02-spec-author.md`, and the new example of FMT-STRUCT-006 (`First`, `Last`), which holds both places of a documentation comment.

## Examples checked

Fixtures lay outside the repository.

| Example | Commands | Result |
|---|---|---|
| FMT-STRUCT-006, `/** about Last */` and `/** stray */` | `compile-fixture.sh` on input and output; `format.sh` twice | both compile; the output is the example's, without a line break at the end of the file; the second run formats 0 files |

Runs behind the rewordings, no spec example:

| Input | Observed |
|---|---|
| `int K() => 2; /// last` and `/** last */` in front of the type's `}` | `} /// last`, `} /** last */` |
| `int H() => 1; // h` as a local function in a switch section that gets braces | `} // h`, inside the section's braces |
| `trace.sh`, structural phase: `get { return _v; }    // w`; a get-only property with `}    // r5` behind its getter | `get=>_v;    // w`; `int Q=>_v;    // r5` |
| `class E { };    // e` (final output) | `class E;    // e` |
| `trace.sh`, structural phase: `class E { }    /* e0 */    ;    /* e1 */    // e` | `class E;    /* e0 */    /* e1 */    // e`: the gap in front of the removed `;` is gone |

`scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- FMT-STRUCT-026: not the plain "such as" that `03-skeptic.md` recommends. That would cover every transform, and the last run above drops a gap next to a carried comment when a `;` behind a closing brace is removed. The new text states the cause and leaves removals that create no token to their own requirements, such as FMT-STRUCT-031. Alternative: the plain "such as".
- FMT-STRUCT-006: an example was added for the documentation comment, because the new sentence has two sides. Alternative: the sentence alone.
- A documentation comment in front of a statement, behind a local function, is not mentioned: FMT-DOC-001 does not decide that position.

## Follow-up candidates

_None._
