Role: spec author
Commit: 342df4a (code at 0aabc44 on `main`; no source changed since)
Verdict: change doc written

The answers 5A, 6B, and 7A, rows 8 and 9 of `Decisions taken`, and the internal choices of `03-skeptic.md` are worked in. The change doc is `sdd/changes/2026-12/using-comment-own-line.md`, `Status: Accepted`: every visible change it lists (1 to 7) is answered. One case that no answer decides is under *Output questions*; it is in neither the spec nor the change doc and blocks no test of another case. This file replaces `02-spec-author.md` for the next roles.

## Changed requirements

The whole run, against `origin/main`:

- FMT-USING-013 — A comment that starts its line keeps starting it at the top of the block — added
- FMT-USING-011 — A header changes no directive's indentation — changed: *Where a line break starts the block*, its `Why:`, and its examples
- FMT-USING-003, FMT-USING-008, FMT-USING-009 — changed: they point to FMT-USING-013
- SHARED-USING-010 — changed: the exception of FMT-USING-011
- FMT-PIPE-030 — changed: the whitespace behind the token in front of the block, the blank line kept there, and the exception of FMT-USING-011
- FMT-BREAK-064, FMT-CLEAN-010 — changed: the line break of FMT-USING-013 and the whitespace it replaces
- RH7201-004 to RH7207-004 — changed: FMT-USING-013 and the one exception to "nothing outside the block"

`sdd/formatter-architecture.md` names the decision in the using phase's row. No code owner is added, no rule page changes, and no diagnostic or code-fix text changes.

Changed since `02`: FMT-USING-013 (title; the condition "starts its line in the source"; the blank line above the comment; below an opening brace), FMT-USING-011 (stated by the line break, no longer by the brace), and the pointers in FMT-USING-003, FMT-USING-008, SHARED-USING-010, FMT-PIPE-030, and FMT-BREAK-064.

## Examples for the tests

- FMT-USING-013, all examples, in the formatter's output or the code fixes' output as each one says. The requirement also decides the four comment kinds (`//`, `/* */`, `///`, `/** */`) behind each of: the `{`, the `;` of an extern alias directive, the `;` of a file-scoped namespace, and a header's comment (`/* h */`) on the first directive's line.
- FMT-USING-011, the examples from "FMT-USING-013 writes its line break behind an opening brace" on; all are the output of the code fixes.

New against `02`:

| Case | Formatter | Code fixes |
|---|---|---|
| FMT-USING-011: `// v` indented behind an unindented `;`, both kinds of `;` | text as before | the directive that shared the line takes the comment's column |
| FMT-USING-011: `// v` in column 2, `using System;` in column 4, behind `{` | as before | `using Microsoft.Win32;` in column 2 |
| FMT-USING-013: one blank line above the comment, behind a `;` | as before | the blank line stays |
| FMT-USING-013: the same behind `/* h */` | the blank line stays | not offered |
| FMT-USING-013: the same behind `{` | none written | none written |
| FMT-USING-013: the comment ends on the directive's line, behind `{` and both kinds of `;` | changed for `/** */`; `/* */` as before | newly offered |
| FMT-USING-013: the same behind `/* h */` | changed for `/* */` and `/** */` | not offered |
| FMT-USING-013: `namespace N; /* h */ using ...` | changed for `///` and `/** */`; `//` and `/* */` as before | not offered |

Three examples pass already and pin the other side: `/* v */` that trails `using Microsoft.Win32;`, `/* h */` without `// v`, and `{ // h`. So do some *Formatter* cells marked "as before".

Code fixes that format the affected code: only those of RH7201 to RH7207. The issue's "Done when" is wider now, as row 10 of `Decisions taken` states.

## Examples checked

Every `csharp` block of FMT-USING-013, the examples of FMT-USING-011 from the line break on, and every block of the change doc, each in its own file:

- `scripts/compile-fixture.sh`: all compile, except the extern alias blocks (FMT-USING-013, FMT-USING-011, change 5), which report only CS0430, because no reference with that alias exists: parsed only.
- `scripts/format.sh --force`, twice: every expected formatter output is unchanged, and the second run changes nothing. The formatter inputs give the *Before* of the change doc, and the three other-side examples give the output shown.
- `scripts/apply-fix.sh RH7207`, LF and CRLF: the inputs of changes 2, 3, 5, and 6 give their *Before* (LF compared as whole text); the other sides of FMT-USING-011 and FMT-USING-013 give the output shown. No fix is offered today for the inputs of changes 4 and 7. That the fix is offered for change 7 once the line break is written rests on the skeptic's scratch copy (03); it is not built here.
- The expected fix outputs raise no RH7207 diagnostic. Formatting them changes only columns and the blank line of FMT-BLANK-011.
- `--diagnostics-only RH5020` and `RH5022`: 6B's output raises neither; a blank line below `{`, also behind `{ /* h */`, raises RH5022, which is why none is written there.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered` reports FMT-USING-013, which has no test yet.

## Output questions

**1 · RH7201 to RH7207 code fixes · several blank lines above the comment, behind a `;`**

Input:
```csharp
namespace N; using Microsoft.Win32;


// v
using System;

class C
{
    int x;
}
```

Before (`main`):
```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A (recommended): one blank line stays.
```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, B: all of them stay.
```csharp
namespace N;


// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

The answer covers the `;` of an extern alias directive too. With one blank line in the input, that one stays (answered). Behind a `{`, none is written in either option. Whole-document formatting writes one blank line in either option.

Why A: further down in the block, the fixes already turn several blank lines above a comment into one.

For the lead: FMT-USING-013, FMT-USING-010. The reason of 6B ("the author's blank line stays, and no new RH5020") fits both outputs, and FMT-USING-010 covers only a directive that continues a group, so nothing decides it. FMT-USING-013 says "exactly one blank line" and leaves the case open. The run can go on; only a test of this case waits. Answer A turns the condition into "one or more blank lines"; answer B adds a sentence.

## Internal choices

- The blank line above a comment whose block's first directive starts its own line stays unspecified. `03` proposed one sentence about it; the output is a registered candidate that looks wrong, and `sdd/README.md` (*Open questions*) keeps such a case out of a spec. Alternative: specify today's loss of the blank line.
- Several comments above the directive in different columns: the directives that shared a line take the column of the first one, because FMT-USING-011 already lets the first comment stand for the block's start. Alternative: the comment nearest to the directive.
- "Below an opening brace" is stated by the line the comment comes to stand under, so below `{` and a header's comment on a line of its own (`/* h */ using ...` on the next line) the author's blank line stays, as RH5022 and FMT-BLANK-007 allow it.
- The example of row 8 uses `/// v` instead of `// v`: with `//`, the formatter already writes that output, so it would show no change. The change doc says so.

## Follow-up candidates

None new. The three in `00-lead.md` stand.
