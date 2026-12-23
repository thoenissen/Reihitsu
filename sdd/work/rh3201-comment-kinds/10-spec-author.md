Role: spec author
Commit: 172c0d3
Verdict: change doc written

Repair round 1, finding 1 of `09-auditor.md`. Answer A of the third batch is written into `sdd/specs/analyzer/RH3201.md` and `sdd/changes/2026-12/rh3201-empty-line-between-comments.md`. One member of the class is not settled by the words of the answer (*Output questions*); the spec and the change doc are written on the recommendation, and the tests can be written unless the lead decides otherwise.

The change doc is back to `Status: Draft`, because it lists that member (`_e` of the new entry). The lead sets `Accepted` with its decision.

## Changed requirements

- RH3201-002 — An empty line inside a block of comments is not reported — changed: lines that empty comments join are taken together; the empty comments behind the last one that spans several lines are not reported when the lines above and below the joined lines are comment lines of the block. The comments that span several lines, and those in front of the last of them, are reported.
- RH3201-001 — An empty comment is reported — changed: the sentence above the block of shared lines no longer says that a comment is reported because another comment on its line spans several lines, but only when that comment starts behind it; a new block shows the boundary of the answer.
- The header lists SHARED-FIX-002 under `Uses`, because RH3201-002 gives it as a reason.

No ID is added or retired. No diagnostic or code-fix text changes.

Checked and unchanged:

- RH3201-003 to RH3201-008: an unterminated comment is not empty, and RH3201-008 already writes the shown fix results.
- The rule page: its sentence is about an empty comment line, and this is a corner case. The maintainer's sentence of the second batch still holds.
- The other entries of the change doc, and the mentions of RH3201 in `sdd/specs/shared/diagnostics.md`.

## Examples for the tests

- RH3201-002, last block (`_a` to `_e`); RH3201-001, block 4 (`_a` to `_f`), the other side of each condition.
- Change doc, *empty comments behind an empty comment that spans several lines*: the result, equal for the single fixes and Fix All (SHARED-FIX-002).
- Existing expected values that change: every row or test that marks an empty comment behind an empty multi-line comment between comment lines, among them rows of `EmptyCommentThatIsNoEmptyLineIsReportedBetweenCommentLines`.
- Further members without a spec example: the three empty comments `/*` break `*/ /* */ /*` break `*/`, all reported; `/* a */` between two empty multi-line comments, with an empty comment behind them, all empty ones reported.

## Examples checked

Every `csharp` block of the spec and the change doc was extracted without its marks (60 files, outside the repository). The branch does not have answer A, so the diagnostics ran on a throwaway copy of the branch with RH3201-002 as now written; nothing of it is in the repository.

- `scripts/compile-fixture.sh`: 59 compile. The other is the unchanged example of RH3201-003, whose unterminated comment gives CS1035 by design.
- `scripts/apply-fix.sh --diagnostics-only RH3201`, copy: every marked block of the spec, and every "After" block of the change doc, equals the diagnostics.
- The same on `main` (1787428): the "Before" block of the new entry equals the diagnostics.
- `scripts/apply-fix.sh RH3201`, LF and CRLF, copy and `main`: every fixture converges, no invalid result. Single fixes: the copy gives the "After" result of the new entry, `main` the "Before" result. Fix All was not run on `main` or the copy; the result shown for it is all reported comments removed, which `09-auditor.md` ran for `_a`.
- SHARED-FIX-002: a model of the rule and its fix, over 94,618 arrangements of up to six pieces (`//`, `/* */`, and `/*` break `*/`, each with and without text; code; line breaks) between two comment lines. The single fixes from the top and Fix All agree in all of them with the new wording and differ in 1,534 with the old one. The model leaves out directives and documentation comments, which only end a run of empty comments.
- SHARED-FIX-001: each fix silences its own diagnostic. An exempt comment that an earlier fix leaves next to code needs a second application, as decision 6 of `00-lead.md` settles for the edge of a block.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

### 1 — An empty comment in front of the multi-line one, and another behind it (RH3201-002, SHARED-FIX-002)

```csharp
class C
{
    // First.
    /* */ /*
    */ /* */
    // Second.
    int _a;
}
```

Today, on `main` and on the branch, all three are reported. On the branch, the single fixes from the top leave the last `/* */`, and Fix All removes it: the difference of finding 1. The answer reads both ways: "the comments behind it are the paragraph break that is left once it is gone" covers the last comment, while its boundary "`/* */` in front of the multi-line comment on its first line" lists all empty comments as reported and does not say whether one also stands behind.

**A (recommended, written):** the last comment is not reported.

```csharp
class C
{
    // First.
    {|RH3201:/* */|} {|RH3201:/*
    */|} /* */
    // Second.
    int _a;
}
```

The single fixes and Fix All both give:

```csharp
class C
{
    // First.
    /* */
    // Second.
    int _a;
}
```

**B:** all three are reported.

```csharp
class C
{
    // First.
    {|RH3201:/* */|} {|RH3201:/*
    */|} {|RH3201:/* */|}
    // Second.
    int _a;
}
```

The single fixes give the result of A, but Fix All removes all three:

```csharp
class C
{
    // First.
    // Second.
    int _a;
}
```

Recommendation: A. The reason of the answer covers it, the boundary still holds for the comment in front, and B contradicts SHARED-FIX-002. For B, `_e` goes from the last block of RH3201-002 and from the change doc's entry, with the last paragraph of its decision.

## Internal choices

- Several empty multi-line comments in a row (`_d`) follow the answer: each is "gone" in turn, so its reason gives exactly one output. The lead records it as an answered pattern.
- The boundary is stated by the joined lines, not by the shapes found, so the members above need no cases of their own.
- The new block in RH3201-001 and the one in RH3201-002 stay separate, one on each side of the boundary.

## Follow-up candidates

_None._

## Architecture findings

_None._
