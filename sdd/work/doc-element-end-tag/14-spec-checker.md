Role: spec checker
Commit: e635ab1
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6 (and 2) | `sdd/specs/analyzer/RH8305.md`, RH8305-002 `Why:`; `00-lead.md`, *Follow-up candidates* | With 5A, FMT-DOC-008 counts a summary's lines from the line on which the start tag ends. RH8305 still counts from the line on which it starts, so it is silent on a summary the formatter now rewrites (input A below). RH8305-002 says "A summary on three lines has the required shape, whatever line its content starts on; that layout is RH8307's concern": the formatter no longer keeps that shape for input A, and RH8307 is silent too. This is the RH8305 counterpart of the registered candidate "RH8307 is silent on content beside the end of a start tag that spans lines" and it is recorded nowhere: 5A and the spec handovers name only RH8307. The rule's behaviour matches its normative sentence; what is missing is the candidate (P11, the rule's own gap), and the `Why:` could be narrowed to not claim more than the rule's own count. | spec author |
| 2 | 1 | Change doc, `Visible output changes` | Decision 14 changes output against `main` and the change doc does not list it (input B below): `main` drops a `///` that stands right behind a start tag, the branch keeps it. It is a bug fix under the unchanged FMT-DOC-011, so no maintainer answer is missing, but `sdd/README.md`, *Change docs*, asks for every change of what an end user sees. | spec author |

Input, `scripts/format.sh`:

```csharp
class C
{
    /// <summary
    /// a="1"
    /// >x</summary>
    int A;

    /// <remarks>/// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

`main` (c0c1e29):

```csharp
class C
{
    /// <summary
    /// a="1"
    /// >x</summary>
    int A;

    /// <remarks>
    /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

Branch:

```csharp
class C
{
    /// <summary
    /// a="1"
    /// >
    /// x
    /// </summary>
    int A;

    /// <remarks>
    /// /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

`scripts/apply-fix.sh --diagnostics-only RH8305` on member `A`: no diagnostic, LF and CRLF.

## Checked

1. Change doc: required and present, `Accepted`, no plan; each maintainer answer has a `Decisions` entry. Finding 2.
2. Specs match the diff: ok, apart from the `Why:` in finding 1. The Fix All provider change of RH8305 and RH8307 is what the unchanged SHARED-FIX-002 demands.
3. IDs: ok. FMT-DOC-016 to FMT-DOC-020 are the next free numbers, at their sorted ledger positions; no line removed.
4. Code owners: ok. No type added, renamed, or removed; `SpecConsistencyTests` passes in the run of check 7.
5. User documentation: ok. No rule page changed; the Violation/Correction pairs of RH8304, RH8305, and RH8307 still hold. The RH8307 page does not mention that top-level inline elements are not reported; a note would be a corner-case note, and the change doc states that the page stays.
6. Open questions: all answered (1A to 14A) or listed. Finding 1.
7. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368".
8. Tags: ok. Every test method the diff adds carries the tags the tables of 06 and 11 give it (the utility tests listed as "none" carry none); every requirement under *Examples for the tests* is tagged.
9. `sdd/work/`: only this run's folder.

Additional sweep for check 2: every C# block with a `///` comment under `sdd/specs/` and `documentation/rules/` was formatted with `main` and with the branch. The blocks that differ are inputs, fix results that are meant to differ from whole-document formatting (14A, the entry point), or rule examples whose text claims nothing about the formatter.
