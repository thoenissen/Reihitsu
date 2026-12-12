Role: spec author
Commit: bb742ed
Verdict: change doc written

This is a follow-up pass. It adds the skeptic's two boundary cases (`02-skeptic.md`, *Output questions*) to the change doc and the specs, and narrows the statement about blank lines between members. The prompt carried no intended fix, suspected cause, or hoped-for verdict. `Status: Draft` stays.

## Changed requirements

- FMT-BREAK-065 — Every enum member starts its own line — clarified. The sentence "Inserting a line break writes no blank line" now says "The line break this requirement inserts writes no blank line". A new sentence states that a blank line another phase writes is not this requirement's: in `Parse` and `Diagnose`, a documentation comment behind the comma is moved by the documentation-comment phase before the line-break phase runs (FMT-PIPE-001, FMT-DOC-001), and its blank line is FMT-BLANK-012's. The member behind that comment keeps its line. There is a new "other side" example (`A, /** d */ B` → `A,` / blank line / `/** d */ B`). `Uses` gains FMT-BLANK-012, FMT-DOC-001, and FMT-PIPE-001. The non-goal on blank lines between enum members is narrowed to match.
- RH5404-003 — The fix lays out the declaration — new example only: `enum E { A, [Obsolete] B }` → `A,` / `[Obsolete] B`. The unchanged sentence "attribute lists on the member's line stay there" decides it.
- Change doc `sdd/changes/2026-12/enum-members-per-line.md`:
  - The bullet "No blank line is inserted between members" now names only FMT-BREAK-065's own insertion and names the documentation-comment case.
  - The RH5404 paragraph names the attribute-list case.
  - *Visible output changes* has two new entries: the RH5404 attribute-list result, and the documented member behind a comma, which is unchanged before and after.

## Examples for the tests

- FMT-BREAK-065, the new documentation-comment example. It needs the documentation mode `Parse`.
- RH5404-003, the new attribute-list example.

## Examples checked

Fixtures are in `/tmp/sa3`.

- RH5404-003 attribute-list example:
  - `scripts/apply-fix.sh RH5404 /tmp/sa3/fix`, LF and CRLF, gives today's `A, [Obsolete] B` between braces, which is the change doc's "Before".
  - The expected output (`/tmp/sa3/out/a/o1.cs`) compiles.
  - On that output, `--diagnostics-only RH5404` reports nothing. RH5517 reports `[Obsolete] B` on both the input and the output, so the fix creates no new diagnostic.
  - `scripts/format.sh` on the input (`/tmp/sa3/fmt/f1.cs`) gives today's `A, [Obsolete]` / `B`. The expected whole-document output `A,` / `[Obsolete]` / `B` (`o2.cs`) compiles, and formatting it twice changes nothing beyond the final newline.
- FMT-BREAK-065 documentation-comment example:
  - `scripts/format.sh` on `/tmp/sa3/fmt/f2.cs` gives `A,` / blank line / `/** d */ B` today.
  - The expected output (`o3.cs`) compiles, and formatting it twice changes nothing beyond the final newline.
  - The CLI parses documentation comments (Roslyn's default `Parse`).
- `scripts/compile-fixture.sh` on `/tmp/sa3/fmt` and `/tmp/sa3/out`: all files compile.
- `scripts/test.sh --project architecture`: 294 passed and 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BREAK-065 only, which has no test yet. The test implementer adds it. The `Uses` and ID checks pass.

## Output questions

_None._ The change doc's two new entries come from unchanged requirements (RH5404-003, FMT-DOC-001, FMT-BLANK-012). They are shown so the maintainer sees both sides of the layout boundary in the batch.

## Internal choices

- RH5404-003 keeps its sentence "No blank line is inserted between two members" unchanged. I did not narrow it, because the fix's real output does not agree across member kinds (follow-up candidate 1). Narrowing it would write one side of an open question into the spec. The alternative was to narrow it like FMT-BREAK-065.
- The documentation-comment case is written as an example of FMT-BREAK-065, not as a sentence of FMT-DOC-001, which already covers enum members.

## Follow-up candidates

**1 · RH5404 — the fix's blank line in front of a delimited documentation comment written behind a member differs between enums and types**

This happens today (`main` code on this branch) and the run does not change it. RH5404-003 says "No blank line is inserted between two members", but the fix inserts one for an enum.

Inputs (`scripts/apply-fix.sh RH5404`, `/tmp/sa3/fix2`, `/tmp/sa3/fix3`):

```csharp
enum E { A, /** d */ B }

class C { int A; /** d */ int B; }
```

Real output:

```csharp
enum E
{
    A,

    /** d */ B
}

class C
{
    int A;
    /** d */ int B;
}
```

Why it looks wrong: the two member kinds get different results, and the enum result contradicts RH5404-003's sentence. Requirement IDs: RH5404-003, FMT-DOC-001, FMT-BLANK-012.

After, A (recommended): the fix gives both the blank line that whole-document formatting gives (FMT-DOC-001 and FMT-BLANK-012), and RH5404-003 names that exception.

```csharp
class C
{
    int A;

    /** d */ int B;
}
```

After, B: neither gets the blank line, so the enum gives `A,` / `/** d */ B`, and RH5404-003 holds as written.

Why A: the fix formats as the formatter formats in place (RH5404-003's first sentence), and whole-document formatting gives the blank line in both cases.
