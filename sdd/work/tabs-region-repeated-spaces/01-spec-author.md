Role: spec author
Commit: 2da9f3aa10c2db62a7790380d5b24fb48c7e93dd
Verdict: shape question

No spec, change doc, or documentation is written yet: the full draft waits for the answers below.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository, one per case below; `scripts/compile-fixture.sh`: all 12 compile. "Before" is the output of `scripts/apply-fix.sh`, with and without `--diagnostics-only`; the formatter facts are from `scripts/format.sh`. Every "After" is derived, not run: nothing is built.

## Output questions

Question 1 decides the shape of the draft, and 2 and 3 ask how far the two spacing rules reach. `→` marks a tab character. The other visible changes of the issue (`# region` for RH6004 and RH7302, repeated spaces after `operator`) do not change the shape; the change doc will list them.

### 1 · RH5601 · Tab characters must not be used — a tab in front of a later line of a `///` comment

Input:

```csharp
class C
{
    /// <summary>
→/// Stops</summary><remarks>Remarks</remarks>
    void N()
    {
    }
}
```

Before (`main`): RH5601 does not report the tab. Every other fix is offered in the file, such as the one of RH8304 (XML documentation elements must be on separate lines), which copies the tab to the line it writes:

```csharp
class C
{
    /// <summary>
→/// Stops</summary>
→/// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

After, A (recommended): the tab is reported and its fix writes four spaces. As with every tab RH5601 reports, no other code fix is offered anywhere in the file until the tab is replaced, also when RH5601 is turned off:

```csharp
class C
{
    /// <summary>
    /// Stops</summary><remarks>Remarks</remarks>
    void N()
    {
    }
}
```

The RH8304 fix is then offered and gives:

```csharp
class C
{
    /// <summary>
    /// Stops</summary>
    /// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

After, B: the tab is reported and fixed as in A, but the other fixes stay offered while it stands there. The RH8304 fix gives the result shown under *Before*, in which RH5601 then reports two tabs.

After, C: unchanged from today; the tab is not reported.

The boundary, the same under A, B, and C: tabs inside a comment's text stay unreported and withhold nothing, also at the start of a later line of a `/** */` or `/* */` comment. The formatter keeps these too:

```csharp
class C
{
    /** <summary>
→ * Doc.
→ </summary> */
    void M()
    {
    }

    /// a→b
    int _x;
}
```

Why A: the tab is indentation, as in front of the first `///` line, and one meaning of "a tab RH5601 reports" keeps a fix from writing a tab that is reported at once.

What the answer changes: A and B reverse or bend an answer of December 2026 (`sdd/changes/2026-12/tabs-withhold-fixes.md`, sections 6 and 8): a tab in front of a later `///` line withholds no fix, and RH8304, RH8305, and RH8307 copy it as a tab. That answer rested on RH5601 not reporting the tab. The answer that the tab is to be reported (October 2026, thoenissen/Reihitsu#1038) is older and is recorded only in a comment with the agent footer.

### 2 · RH6005 · Operator keyword must be followed by space — a tab behind `operator`

Input:

```csharp
class C
{
    public static C operator→-(C a, C b) => a;
}
```

Before (`main`): not reported by RH6005. RH5601 reports the tab.

After, A (recommended): reported by both. The RH6005 fix is offered once the RH5601 fix has replaced the tab, and leaves one space:

```csharp
class C
{
    public static C operator -(C a, C b) => a;
}
```

After, B: RH6005 reports repeated spaces only and is silent on the tab. The RH5601 fix gives `operator    -`, which RH6005 then reports.

The boundary, the same under A and B: `operator  -` (two spaces) is reported; `operator -`, a line break behind `operator`, and a comment behind it (`operator  /* c */ -`) are not.

Why A: the rule page asks for exactly one space, and RH6021 already reports a tab next to its colon.

### 3 · RH6021 · Colons must be spaced correctly — more than one space, or a tab further from the colon

Input:

```csharp
class B
{
}

class E  :  B
{
}

class F→ : B
{
}

class G
    :  B
{
}
```

Before (`main`): not reported. Only the character next to the colon is checked.

After, A (recommended): the three colons are reported, and the fix leaves one space on each wrong side. For `F`, no fix is offered in the file until the RH5601 fix has replaced the tab. The result:

```csharp
class B
{
}

class E : B
{
}

class F : B
{
}

class G
    : B
{
}
```

After, B: unchanged from today.

The boundary, the same under A and B: a side with a line break, such as the one in front of the colon of `G`, or with a comment next to the colon is not reported and not changed.

Why A: the rule page asks for one space on each side, and the formatter writes it.

## Internal choices

- Question 1 is raised before the full draft, although SHARED-FIX-015 alone would give A once RH5601 reports the tab: the answer decides SHARED-FIX-015, SHARED-FIX-016, SHARED-FIX-013, RH5601-001 and -002, and existing tests, and the consequence contradicts a recorded maintainer answer. Alternative: draft on A at once.
- RH6004 and RH7302 will be drafted as the issue proposes: any whitespace between `#` and the keyword, tabs included, leaves the directive a region directive. Other directives with a gap, such as `# if`, stay reported by RH6004-001.

## Facts for the next draft

- Specs that build on the unreported tab, all to change under A: the explanation in SHARED-FIX-015; the last two paragraphs and the RH8304 example of SHARED-FIX-016; the RH5404 example of SHARED-FIX-013 (*A tab in front of a later line of a documentation comment above a member*), whose fix is withheld under A; and the bullet *A tab in a string or a comment* of SHARED-FIX-013.
- Tests that pin it, found by search: `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests`, `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests`, `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests`, `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`, `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests`. The list may be incomplete.
- `FormattingTextAnalysisUtilities.GetReportedTabs`, called on trees parsed in each documentation mode: with `None` it already returns the tabs in front of later `///` lines, with `Parse` and `Diagnose` it does not. `sdd/policy.md` (*Supported inputs*) states that a `dotnet build` without a documentation file uses `None`, so today the verdict depends on the project; under A it would not. An actual build was not run successfully (the analyzer assembly needs a newer compiler).
- The formatter replaces the tab in front of a later `///` line, also in a comment that documents nothing.
- The formatter now writes `# region` as `#region` (`# if` and `# pragma` keep the gap). The issue's remark that it keeps the whitespace is out of date.
- RH7302 reports `# region`, `#  region Members`, and `# region 1st` as well, and offers no fix for them. `# region members` gets a fix whose result is still reported. `# region myBase`, a prescribed name, is not reported today.
- Corpus: no file in `src/` holds any of the five shapes, and none in `thoenissen/Scruffy`, by a text search.

## Follow-up candidates

_None._
