Role: spec author
Commit: 7291b73
Verdict: spec written

Change doc: `sdd/changes/2026-12/spacing-next-to-comments.md` (`Draft`). New shared spec: `sdd/specs/shared/spacing-next-to-comments.md`.

## Changed requirements

- SHARED-SPACING-001 — A side whose whitespace touches a comment is not reported — added
- SHARED-SPACING-002 — The other side of the token is decided on its own — added
- RH6001-001, RH6005-001, RH6009-001, RH6010-001 — a missing space next to a comment is not reported — changed
- RH6001-002 — the comment form is now SHARED-SPACING-001's — clarified
- RH6001-004, RH6005-004, RH6009-004, RH6010-004 — the fix no longer meets a comment — changed
- RH6002-001, RH6002-002 — point to RH6002-004 for a side with a comment — clarified
- RH6002-004 — A side that holds a comment is not reported (was: A comment next to a comma keeps its place) — changed
- RH6002-006 — the fix changes only a side without a comment — changed (output question 1)
- RH6003-001, RH6006-001, RH6007-001, RH6008-001, RH6011-001, RH6012-001, RH6013-001, RH6014-001, RH6015-001, RH6017-001, RH6018-001, RH6019-001, RH6020-001, RH6022-001 — whitespace that touches a comment is not reported — changed
- RH6003-004, RH6008-003, RH6011-004, RH6012-004 — The fix deletes the whitespace (title and text; the withheld case is not reported any more, SHARED-WS-002 dropped from `Uses`) — changed
- RH6016-001, RH6016-002 — whitespace that touches a comment is not reported — changed
- RH6016-005 — also for a comment on the symbol's line; example extended — changed
- RH6021-001, RH6021-002 — a side with a comment next to the colon is not reported — changed
- RH6021-005 — A comment on a side the fix does not change keeps the fix (was: A comment in a rewritten gap withholds the fix) — changed
- SHARED-WS-002, SHARED-GAP-001 — requirement unchanged; examples and reasons no longer use a case that is not reported — clarified
- FMT-SPACE-014 — only its `Why`, which named analyzer reports that no longer exist — clarified

No rule page changes: the pages describe the normal case, and this is a narrowed report in a corner case. `Code owners` of the new shared spec is `—`; when a shared type implements it, that type and the row in `sdd/specs/README.md` are added.

## Examples for the tests

SHARED-SPACING-001, SHARED-SPACING-002, RH6001-001, RH6002-004, RH6002-006, RH6003-001, RH6005-001, RH6005-004, RH6006-001, RH6007-001, RH6008-001, RH6009-001, RH6010-001, RH6011-001, RH6012-001, RH6013-001, RH6014-001, RH6015-001, RH6016-002, RH6016-005, RH6017-001, RH6018-001, RH6019-001, RH6020-001, RH6021-001, RH6021-002, RH6021-005, RH6022-001, SHARED-GAP-001, SHARED-WS-002.

Existing tests that pin the old reports are tagged with these IDs or with RH6001-004, RH6003-004, RH6008-003, RH6009-004, RH6010-004, RH6011-004, or RH6012-004.

## Examples checked

Every `csharp` block of RH6001 to RH6024, the three shared specs, and the change doc was written to its own file with the marks removed. `scripts/compile-fixture.sh` ran on all of them, and `scripts/apply-fix.sh --diagnostics-only` for each of RH6001 to RH6024; the reported positions were compared with the marks (LF and CRLF).

- **Compile:** all compile except these, whose errors existed before this change:
  - RH6002-006, the two directive blocks: CS1001, CS1026, CS1031 (`FEATURE` not defined, as the text says).
  - RH6016-001, RH6016-004, RH6020-001, RH6020-004, and the first block of the change doc: CS9401 only (needs `/unsafe`, which the command does not set). RH6020-002: CS9401 and CS0211, as its text says.
- **Diagnostics:** the marks match today's reports, apart from two kinds of difference. Each unmarked line with a comment next to the token is reported today, which is this change. In the directive block of RH6002-006, the marked comma is not reported without `FEATURE`.
- **Change doc, before:** the marks match today's reports exactly. `scripts/apply-fix.sh` gives the shown "before" results for RH6001, RH6002, RH6005, RH6009, and RH6010, and `no-fix-offered` for RH6016 and RH6021 and, on the whitespace block, for RH6003, RH6008, RH6013, and RH6015. The other nine rules of that block were not run in fix mode; SHARED-WS-002 withholds their fix today.
- **Not runnable yet:** the "after" fix results of RH6002-006, RH6016-005, RH6021-005, and SHARED-SPACING-002 compile, but no code produces them today.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because SHARED-SPACING-001 and SHARED-SPACING-002 have no test yet. After that run only one sentence of RH6003-001 moved and the change doc's text changed.

## Output questions

### 1 · RH6002 · Commas must be spaced correctly — a comment on one side of the comma, wrong spacing on the other

RH6002 also checks both sides of its token, but answer 2A names RH6016 and RH6021 as a complete list. The diagnostic follows from 1A; what the fix writes next to the comment is open. It is already offered today.

Input:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a ,/* c */b);
        M(a /* c */ ,b);
    }
}
```

Before (`main`): both commas are reported, and the fix writes the spacing on both sides:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */ b);
        M(a /* c */, b);
    }
}
```

After, A (recommended): both commas are still reported, and the fix corrects only the side without the comment:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */b);
        M(a /* c */ , b);
    }
}
```

After, B: both commas are still reported, and the fix writes the spacing on both sides, as today.

Why A: the rule does not report the side with the comment, and RH6016, RH6021, RH6023, and RH6024 leave that side as written.

The other side of the boundary is the same under both: `M(a,/* c */b);` is not reported (1A), and `M(a ,b);` is reported and becomes `M(a, b);`.

The spec and the change doc are written on A. Under B, RH6002-004, RH6002-006, SHARED-SPACING-002, and the RH6002 decision in the change doc change. Under A, that decision still says "Proposed, not yet answered" and needs the answer before the doc is accepted.

## Internal choices

- One shared spec, `shared/spacing-next-to-comments.md`, instead of the sentence in every rule's spec or a section in `token-gap-fixes.md`, which covers fixes only.
- The cause is where the whitespace directly next to the token ends (comment, token, or line break); the alternative, any comment in the gap, would also silence trailing whitespace in front of a comment on the next line.
- Every comment kind counts, `///` and `/** */` included, whether or not documentation comments are parsed.
- RH6021-005 is changed, not retired: its second half, that a comment on an unchanged side keeps the fix, is what 2A asks for.
- RH6023 and RH6024 keep SHARED-OPSPACE-001 and RH6004 is unchanged; the alternative was to list SHARED-SPACING-001 in all three.

## Follow-up candidates

_None._
