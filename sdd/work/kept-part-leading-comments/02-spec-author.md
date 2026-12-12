Role: spec author
Commit: 8ce4266
Verdict: spec written

The full draft follows the maintainer's shape answers 1A and 2A (`00-lead.md`, *Maintainer answers*). The prompt carried no intended fix or hoped-for verdict. The draft raises two new output questions. I wrote both into the specs on my recommendation, and the run can go on to the skeptic. The lead asks them in the batch before the test implementer starts.

Files:
- `sdd/changes/2026-12/kept-part-leading-comments.md` (new, `Status: Draft`)
- `sdd/specs/formatter/pipeline.md`
- `sdd/specs/shared/code-fixes.md`
- `sdd/specs/formatter/indentation.md`
- `sdd/specs/analyzer/RH5404.md`, `RH5303.md`, `RH5304.md`
- `sdd/specs/requirement-ids.txt`

Rule pages: left alone. The change affects only a code-fix result in a corner of the normal case (comment lines above a part). No rule page shows or describes those lines.

## Changed requirements

- FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part — added
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — changed. *A part's code* now excepts the lines above the part and points to FMT-PIPE-037.
- SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code — changed. The lines above each part stay with it unless the rule's spec says otherwise. The tab withholding now covers a moving line above a part. Two new examples (RH5305, and RH5404 with a tab).
- FMT-INDENT-009 — clarified. A directive line above a kept part is not placed by it.
- FMT-INDENT-010 — clarified. A region directive above a kept part is not placed by it.
- RH5404-003 — changed. The lines above a member stay with it. New example: the issue's input.
- RH5303-005, RH5304-004 — changed. The lines above an element do not stay with it (output question 1). Each gets a new example that shows today's output.

`scripts/test.sh --project architecture`: 294 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-PIPE-037: no test covers it`. The test implementer adds that test. The spec-structure, consistency, and work-folder-pointer tests pass.

## Examples for the tests

FMT-PIPE-037 (four examples), SHARED-FIX-013 (the RH5305 example, and the tab example with both sides), RH5404-003 (the documentation-comment example), RH5303-005 and RH5304-004 (the comment-above-an-element examples). The change doc's *Visible output changes* 6 (RH5403, other block) and 7 (RH5417, other accessor) are seeds for rule-level tests of those two fixes. Their specs did not change, because SHARED-FIX-013 carries the rule.

## Examples checked

Fixtures are in `/tmp/f2181b/`. Every C# block of the new and changed examples, and every block of the change doc's *Visible output changes*, was extracted into `/tmp/f2181b/specex/`. `scripts/compile-fixture.sh /tmp/f2181b/specex` compiled all 47 of 47.

Each "before" block, and each example that states today's output, was compared byte for byte with today's fix result. I got that result by applying the LF diff that `scripts/apply-fix.sh` printed (`/tmp/f2181b/today/`). All 11 matched. LF and CRLF agreed in every run.

- FMT-PIPE-037, member moves left with `// c`, a `///` line, a column-0 line, `#region`, and `#pragma` (`in/e2.cs`): today's output matches the change doc's "before". The "after" (`out/e2.cs`) compiles, and `apply-fix.sh RH5404 /tmp/f2181b/out` shows no-diagnostic. The unchanged parts match today's output: the `#endregion` blank line and column, and `int _b;`.
- FMT-PIPE-037, comment that spans lines (`e4`): same checks, matches.
- FMT-PIPE-037, other side, `///` behind code and a comment before `}` (`e3`): today's output equals the example's output, which is unchanged.
- FMT-PIPE-037, a line that would land left of the target's line (`e5`): today's output differs from the example only in `// d`, which the requirement keeps. The output is no-diagnostic.
- SHARED-FIX-013, RH5305 (`in5305/e6.cs`): the span `(3,18)-(5,11)` matches the markup. The "after" is no-diagnostic (`apply-fix.sh RH5305 /tmp/f2181b/out5305`).
- SHARED-FIX-013, tab (`tab/t1.cs`, `tab/t2.cs`): today the fix is offered for both. After the change, `t1` is withheld (not built yet). The output of `t2` (`tabout/t2.cs`) compiles and is no-diagnostic. Span `(1,7)-(1,8)`.
- RH5404-003 (`in/e1.cs`): the span `(1,7)-(1,8)` matches. The "after" is no-diagnostic.
- RH5303-005 (`/tmp/f2181/rh5303/g01.cs`) and RH5304-004 (`in5304/p1.cs`): the spans are `(4,22)-(6,12)` and `(10,18)-(12,27)`. The examples show today's output, which the fixes reach in one iteration.
- Change doc 6 and 7 (RH5403 `/tmp/f2181/m2/rh5403/i01_else.cs`, RH5417 `/tmp/f2181/m2/rh5417/j01_accessor.cs`): the "after" outputs (`o5403`, `o5417`) compile and are no-diagnostic.

## Output questions

**1 · RH5303 · Collection initializer should be formatted correctly, and RH5304: the comment lines above an element**

The 1A answer listed RH5303 to RH5306 among the affected rules. RH5303 and RH5304 report a comment above an element that does not start in the element's column (SHARED-INIT-001). If the fix keeps such a comment with the element, the element is still reported after the fix, so the fix no longer corrects its diagnostic (SHARED-FIX-001). I measured this: under 1A, the "after" output of the input below is reported again at the element `2` (`apply-fix.sh RH5303 /tmp/f2181b/o5303`: 2 fixed, meaning re-reported).

Input:
```csharp
using System.Collections.Generic;
class C
{
    List<int> M() => new List<int> { 1,
            // c
        2 };
}
```

Real output today, and option A (recommended; the comment lines above an element are laid out as today, for RH5303 and RH5304 only):
```csharp
using System.Collections.Generic;
class C
{
    List<int> M() => new List<int>
                     {
                         1,

                         // c
                         2
                     };
}
```

Option B: the comment keeps its text, but goes to the element's column. For `//` and `/* */` comments this output is identical to A. It differs only for a `///` comment inside an initializer, which the compiler warns about (CS1587), so B adds a rule and almost never changes anything.

Option 1A applied literally (moved with `2` by its shift, to column 29) leaves RH5303 reported at `2`. It is not offered, because it violates SHARED-FIX-001.

Requirement IDs: RH5303-005, RH5304-004, SHARED-FIX-013, FMT-PIPE-037. Why A: for these two rules, the comment's column is part of what they report. The reason given for 1A was "the comment is not part of what the diagnostic reports", and here that reason points the other way. The draft is written on A.

**2 · RH5404 · Element must not be on a single line (all affected rules): a line above a part that would land left of the construct's line**

FMT-PIPE-035 (*A part that cannot keep its lines*) lays out a whole part in the formatter's other mode when one of its later lines would start left of the indentation of the construct's line. The answer 1A did not say whether the lines above a part follow that fallback too.

Input:
```csharp
namespace N
{
    class K { int _a;
  // c
        int _b = 1+2;
    // d
        int _c = 3+4; }
}
```

Real output today:
```csharp
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1+2;
        // d
        int _c = 3+4;
    }
}
```

Option A (recommended): only the lines above that part are laid out as today, and the part keeps its code. `// d` stands in exactly the declaration line's indentation, so it stays.
```csharp
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1+2;
    // d
        int _c = 3+4;
    }
}
```

Option B: the lines above count as the part's later lines, so the whole part falls back to the other mode, and `1+2` is formatted:
```csharp
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1 + 2;
    // d
        int _c = 3+4;
    }
}
```

Requirement IDs: FMT-PIPE-037 (*A line that would land left of the target's line*), FMT-PIPE-035. Why A: under B, a misplaced comment would decide whether the member's own code is reformatted, which the diagnostic is not about. A changes nothing from today for the part. The draft is written on A.

## Internal choices

- A new requirement, FMT-PIPE-037, instead of more bullets in FMT-PIPE-035. It is one decision with its own *Why*, and tests can tag it separately. The alternative was to extend FMT-PIPE-035, which my earlier handover planned.
- The boundary is the leading trivia of the part's first token, in front of its line, where that trivia starts at the start of a line. A `///` comment written behind code, and every line of the trivia behind it, stays the phases'. This follows my earlier recommendation, and the maintainer's answer lists "`///` written behind code" as staying as today.
- The layout-only mode keeps the lines above the parts only when its caller asks for it. SHARED-FIX-013 has every fix ask, except where the rule's spec says otherwise (RH5303-005, RH5304-004). The alternative was a per-rule requirement in every rule spec.
- FMT-PIPE-037 decides only parts whose first token starts its line, as written and in the result, and that are not the target's first token. A part whose first token stands behind a comment on its own line, or which the formatter joins onto a line, is left unspecified by a coverage sentence. These shapes are rare. The alternative was to specify "as today" for them, which would need a guard.
- Blank lines above a part are not touched. FMT-PIPE-035 (*Blank lines between parts*) and the phases keep deciding them, as the answer says ("blank lines stay as today").
- The tab withholding is extended to a moving line above a part, whether or not the part spans lines. This is a rare class, because RH5601 reports tabs, and withholding a fix for a rare class puts nothing in question. The change doc still lists it as change 8.
- Rule pages are unchanged (see above). RH5403, RH5417, and RH5305 rely on SHARED-FIX-013 without a spec change. RH5101, RH5102, RH5306, RH5307, and RH5308 never reach the case, and the change doc names why for each.

## Follow-up candidates

_None._
