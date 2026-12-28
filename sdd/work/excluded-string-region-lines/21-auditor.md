Role: auditor
Commit: eb0c07d6ac2420c426a571258ca3af3db8f8e018
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against 92dc676b2427873bf06347e5bd094d062677879d: one test file and the change doc, as handovers 17 to 19 describe; no production, spec, or rule-page change. The scope did not grow. Head eb0c07d6ac2420c426a571258ca3af3db8f8e018, tree clean, `origin/main` 5a93487e0556d8d669a7e8ad66ca5cd949fdabec merged. During the audit only handover 20 (bb7b930) was committed on top.

### Findings of handover 16

| # | Status | Evidence |
|---|---|---|
| 4 | closed | Two mutants in a throwaway clone of the head, class `ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests`, 16 cases. Without the arms for `#elif`, `#else`, and `#endif`: the four new cases next to an opening fail, the rest pass. With the arms kept but without the excluded branch in front, so the directive comes back active: the same four fail |
| Hint | closed | *What* and section 12 name the output. Section 12 understates when it occurs, see finding 5 |

### Section 12 against the code

`scripts/apply-fix.sh RH5404` on `main` (5a93487) and on the head, 21 fixtures, LF and CRLF; `int _b;` stands behind `class C {` so that RH5404 reports.

| Statement | Result |
|---|---|
| *Before* and *after* of the example | match `main` and the head |
| With one blank line above and below, already the *after* | holds |
| An `#endregion` line in compiled code stayed behind and now moves, also in a file with an opening; one in uncompiled code of such a file stays | holds |
| Lines above a part (FMT-PIPE-037), which the section does not name | same output on `main` and the head in the four shapes tried, so nothing is missing there |
| It happened "where the formatter would change the blank lines around it" | too narrow, finding 5 |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `sdd/changes/2026-12/excluded-string-directive-lines.md`, section 12, first paragraph: "An `#endregion` line did neither where the formatter would change the blank lines around it." | none in the catalog | – | PR-introduced | The condition is too narrow. The line also stayed behind, and lost the spaces at its end, where the blank lines are right and the formatter would only rewrite a documentation comment below it, see *Finding 5* | Name both: where the formatter would change the blank lines around it or rewrite a documentation comment next to it |

Why text cleanup: the finding is one sentence of the change doc. It reaches no compiled behavior, diagnostic, or rule metadata. The code and its output are right.

### Finding 5

`·` is a space:

```csharp
class C { int _b;
  class D
  {
      #region R···

      int  _c;

      #endregion // R···

      /// <summary>x</summary>
      void M()
      {
      }
  }
}
```

RH5404 on `main` writes `······#endregion // R`; the head writes `········#endregion // R···`. The blank lines need no change, so the section reads as if this file kept its output.

Members tried, all with one blank line on each side, by what stands between that blank line and `M`:

| Below the `#endregion` line | Output differs from `main` |
|---|---|
| `/// <summary>x</summary>` on one line | yes |
| a documentation comment without a space behind `///` | yes |
| a documentation comment the formatter keeps, with or without `<param>` and `<returns>` | no |
| nothing; an attribute; `//x`; `// c···`; a `/* */` comment over two lines | no |

## Guard scope

_N/A — the delta changes no predicate, guard, or exemption._

## Policy ownership

_N/A — the delta changes no policy; the change doc points at FMT-PIPE-035 and FMT-CLEAN-011 as the owners._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NestedConditionalGroupInsideAPartStaysAsWrittenNextToAnOpeningOfAString` | each line of a nested group stays as written inside a part | any changed character; seen with both mutants, one row per arm | `AssertFormatsAroundMembers`: exact text, LF and CRLF, two passes | ok |
| `NestedConditionalGroupInsideAPartLosesWhitespaceAtTheEndOfItsLinesNextToARegularString` | without an opening, the same lines lose the whitespace at their end and keep their column | a kept space, a moved line | same | ok; it pins the other side of the opening, not an arm, as handover 17 says |

Check 10: the expected values follow from FMT-PIPE-044 (maintainer answer 2A) and FMT-CLEAN-011. The output section 12 lists follows from FMT-PIPE-035 and FMT-CLEAN-011; the diff against `main` changes neither for a region line that FMT-PIPE-044 does not keep. No undecided visible output.

## Failure classes dismissed

- FC-001, FC-002, FC-004 to FC-016, FC-018, FC-019, FC-021 to FC-030, FC-036, FC-038 to FC-046: they live in compiled production behavior, which the delta does not change. The dismissals of handover 16 stand on byte-identical production code.
- FC-003, FC-020: both sides of the opening are tested, for every directive of a nested group.
- FC-017: the mutants fail the new cases.
- FC-031: the summaries of the new tests describe them; no `TODO`, no tracker number.
- FC-032, FC-037: process classes; the head's binaries are those of the cleaner's build, and no text-only claim is made.
- FC-033, FC-034: the fixture holds the shape of finding 4, under both line endings.
- FC-035: the values come from the requirements; they pass on the shipped code because the tests pin existing behavior.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None._
