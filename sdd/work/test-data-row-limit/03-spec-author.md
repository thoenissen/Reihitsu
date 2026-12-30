Role: spec author
Commit: 6e7229d0c8ea50e0bb157366e7688352241be7ec
Verdict: change doc written

Every maintainer answer and decisions 1 to 3 are in the change doc (`Status: Accepted`) and in `sdd/specs/analyzer/RH2010.md`. One new corner case is open, see *Output questions*; it blocks no other test.

The rule page is unchanged. Its default (10), setting name, attributes, and ways out already are the maintainer's answers; the message is not quoted there, and the cases of question 4 are corner cases a rule page leaves out. `RH0001.md`, `configured-limits.md`, the index, the ledger, and the package README are unchanged too: every answer is the option they were written on, and no ID was added.

## Changed requirements

- RH2010-001 — The limit is `design.maximumTestMethodDataRows` — changed (`Why:` follows the maintainer's reason; a sentence for a project that is not a test project)
- RH2010-002 — A data row is one data-row attribute that applies to the method — changed (title; decision 2, `[return: …]` excluded; an inherited attribute of an overridden method; TUnit named)
- RH2010-004 — Every method with data rows is judged, and nothing else — changed (decision 1: only a method declaration is judged, stated as the cause)
- RH2010-006 — The diagnostic names the data source of the method's test framework — changed (the first data row decides between several frameworks)

RH2010-003 and RH2010-005 are unchanged. In the change doc, decision 3 (full RH0001 texts) is carried out, and escalation 6 is recorded under *This repository's own violations are a follow-up*.

## Examples for the tests

RH2010-001 to RH2010-006, RH0001-007, and RH0001-008 as named in `01-spec-author.md`. New or changed: the xUnit override in RH2010-002, `Returned` in its MSTest example, every declaration kind in RH2010-004, and both orders of two frameworks in RH2010-006.

Without an example of their own, but decided by a statement: `[Arguments]` of TUnit (RH2010-002; an example is in the change doc, item 4), a constructor and a property with a derived attribute of wider `AttributeUsage` (RH2010-004), and a method in an `extension` block, which is one method declaration and gets one diagnostic (RH2010-004, RH2010-005).

## Examples checked

No RH2010 analyzer exists, so no diagnostic was run; spans and counts are derived from the statements. Checked with the markup removed, for all 10 blocks of the spec and the 6 of the change doc (the method fragments inside a class that supplies `Cases`, `SpecialRowAttribute`, and a stand-in for TUnit's attributes):

- `scripts/compile-fixture.sh`: parsed only. Each fails with errors that follow from the missing test frameworks (CS0246, CS0234, CS0616, CS0641, CS1729).
- A throwaway Roslyn program outside the repository, C# preview, MSTest.TestFramework 4.5.3, NUnit 4.4.0, xunit.extensibility.core 2.9.3: no compile error in any of them.

| Example | Attributes on the method symbol, as printed |
|---|---|
| RH2010-001 | `M` 11 rows, `N` 10 |
| RH2010-002, MSTest | `Inherited` 2, `Resolved` 2, `Inherited` in `C` 0, `Returned` 1, `Unrelated` 2 of `Other.DataRowAttribute` |
| RH2010-002, NUnit; xUnit; xUnit override | 2; 2; 1 and 1 |
| RH2010-003 | `M` 0, `N` 2 |
| RH2010-004 | `M` 2; the attributes on the other declarations compile |
| RH2010-005 | `M` and `N` 3 on either part; `#if` 2 (the `SLOW` build was not run) |
| RH2010-006, two frameworks | `M` `TestCase` then `InlineData`, `N` the reverse |
| Change doc, items 1, 3 to 7 | the counts the doc states |

`scripts/test.sh --project architecture`: 365 passed, 3 failed, the same three as before this change: `EveryCodeOwnerNamesAnExistingType` and `AnalyzerSpecHeaderMatchesItsRule` for the missing analyzer, `EveryRequirementOfAnEnforcedSpecIsCovered` for the missing RH2010 tests.

## Output questions

**1 · RH2010 (new) · Test methods should not exceed the data row limit — rows of two frameworks on the two parts of a partial method**

Input, with a limit of 1:
```csharp
public partial class C
{
    [Xunit.InlineData(2)]
    public partial void M(int value)
    {
    }

    [NUnit.Framework.TestCase(1)]
    public partial void M(int value);
}
```

Before (`main`): not reported.

After, A (recommended), on the `M` without a body: "This test method has 2 data rows, which exceeds the limit of 1. Split the test method, or supply its cases with [TestCaseSource]."

After, B, on the same `M`: the same text ending in "[MemberData].".

Why A: the part without a body is the method's declaration and also carries the diagnostic, so the attribute named is the one next to it; the order also stays the same when a part moves to another file.

Why it is open: "the first data row decides" can mean the first in the declaration (A) or the first in the text (B), and the answer's reason does not choose. It touches RH2010-006 and RH2010-005. The spec does not state the case. The compiler lists the attributes of the part without a body first, also in this input (observed), so A needs no code of its own. No test may pin the case until it is answered; it can wait for the batch before the auditor.

## Internal choices

- The three points shown to the maintainer as given (data sources, `TestCase<T>`, method declarations only) are recorded in the change doc as such, apart from the seven answers of question 4.
- "Whatever is not a method declaration" is stated as the cause with the known members as explanation; the alternative was a completed list.

## Follow-up candidates

None beyond the one in `00-lead.md`. For the run itself: `RuleSeverityTests` in `tests/Reihitsu.SelfHosting.Test` checks `.editorconfig` against the shipped rules. An entry for RH2010 with `none` satisfies it by reading; the project was not run.
