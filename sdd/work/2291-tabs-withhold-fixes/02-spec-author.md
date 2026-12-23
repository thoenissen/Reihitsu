Role: spec author
Commit: c4cc99e
Verdict: spec written

The change doc is `sdd/changes/2026-12/tabs-withhold-fixes.md` (`Status: Draft`). `→` stands for one tab below. "The copy" is a clone of the branch outside the repository in which the tab checks of the fixes were switched off and SHARED-FIX-015 was added to `ReihitsuCodeFixProviderBase`, to measure each *after*; nothing of it is in the branch.

## Changed requirements

- SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports — added
- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed (tab wording; every whitespace character counts as one column)
- SHARED-FIX-013 — The parts of a construct a fix lays out keep their own code — changed (*Withholding* is replaced by *A tab in a string or a comment*; the tab examples are replaced)
- SHARED-STMT-007 — A moved statement takes the column one level below the line its list opens on — changed (tab sentence and example removed)
- SHARED-BRACE-003 — The fix is withheld where it cannot wrap the body as written — changed (tab case and example removed)
- SHARED-ATTR-009, SHARED-ATTR-017, SHARED-ATTR-021, SHARED-ATTR-026 — changed (tab conditions and tab examples removed); SHARED-ATTR-008 — `Why` only
- RH3004-006 — changed (the tab refusal is removed; a raw-string example is added)
- RH3005-009 — changed (the tab clause is removed)
- RH5110-003 — changed (the tab refusal is removed; the examples are replaced)
- RH7004-007 — changed (the tab shape is removed; the example is replaced)
- FMT-PIPE-035, FMT-PIPE-037 — changed (they decide the tab cases they left open; the formatter's code does not change)
- Wording only, "spaces and tabs" becomes "spaces": RH3201-005, RH3201-007, RH3201-008, RH5011-006, RH5103-004, RH5104-004
- Examples only, a tab in the input of a fix example becomes a space: SHARED-OPSPACE-004, RH5202-009, RH5602-004, RH6003-004, RH6004-004, RH6006-003, RH6007-003, RH6008-003, RH6011-004, RH6012-004, RH6013-003, RH6014-003, RH6015-004, RH6017-004, RH6018-004, RH6019-004, RH6020-004, RH6021-004, RH6022-003

No requirement is retired. `documentation/rules/general-notes.md` gets the section "Files with tab characters". No rule page changes.

## Examples for the tests

SHARED-FIX-015, SHARED-FIX-013, RH3004-006, RH3005-009, RH5110-003, RH5202-009, RH7004-007. Existing tests that hold a tab in code and expect a fix result now expect none, or need a space instead of the tab.

`scripts/test.sh --project architecture` fails in one test, `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-FIX-015 has no test yet. The other 366 pass.

## Examples checked

- SHARED-FIX-015, the RH5103, RH4115, and RH6003 blocks: `scripts/apply-fix.sh` on the branch offers a fix for each and on the copy for the literals-and-comments block alone, with the example's result; `scripts/compile-fixture.sh`: all compile.
- SHARED-FIX-015, the RH4109 block: not run here and not compiled. `apply-fix.sh` holds one file per project; `01-spec-author.md` measured today's result with two files. A test has to cover it.
- SHARED-FIX-013 (RH5102 twice, RH5404, RH5308), RH3004-006, RH3005-009, RH5110-003 (both), RH5202-009, RH7004-007: extracted from the specs and run with `apply-fix.sh` on the copy: each result is the example's text; all compile. RH5308, RH3005, and RH5202 hold no tab in code and do not depend on the change.
- The fix examples of the spacing rules, RH5602-004, and SHARED-OPSPACE-004: extracted and run the same way: each result is the example's text; all compile except RH6020-004, which reports CS9401 (needs `/unsafe`, unchanged by this run).
- LF and CRLF gave the same status and result for every fixture.
- A fixture with a space in place of each unreported tab gave the same result as the tab, the kept text aside, for RH5102, RH5110, RH5305, and RH5404. This is what SHARED-FIX-013 states.

## Output questions

The answers 1A to 4A decide sections 1 to 4 of the change doc. The questions below are not decided by them; the draft is written on each recommendation, and an answer that differs changes the places named.

**1 · RH5404 · Element must not be on a single line, and every other fix that withholds itself for it — a tab in a comment or in disabled text**

Answer 3A names strings only. RH5601 does not report these tabs either.

Input:

```csharp
class K { int _a;
 /// <summary>
→/// x
 /// </summary>
 int _b; }
```

Before (`main`): no fix offered.

After, A (recommended):

```csharp
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;
}
```

After, B: no fix offered.

The other cases:

| Input | Before (`main`) | A | B |
|---|---|---|---|
| RH5404, `→   d */` as a later line of a `/* */` comment, or `→→int x;` in disabled text, inside a member that spans lines | none | offered; the line stays as written | none |
| RH5404, `→   d */` or `→→int x;` above a member | offered; the line stays as written | offered | offered |
| RH5110 (Generic type constraints should be on their own line with proper indentation), a body that opens with `/*→*/ {` | none | offered; the comment stays as written | none |
| RH7004 (Using declarations should not be used) and RH3004 (Use lambda syntax), `→→→/// y` as a later line of a comment inside the moved statements | none | offered; the line moves with the statements and keeps its tabs | none |

The rows are examples; the option covers every fix that withholds itself for such a tab today.

Why A: the tab is the author's text, as in a string, and it is outcome 3 of the issue. B keeps the tab checks this change is meant to delete.

Requirements: SHARED-FIX-013, SHARED-FIX-015, RH5110-003, RH3004-006, RH7004-007, FMT-PIPE-037.

**2 · RH5202 · Raw string literals should be formatted correctly — a tab-indented raw string inside another one**

Input:

```csharp
class C
{
    void M()
    {
        var a = $"""
    Outer {"""
→→inner
→→"""}
    """;
    }
}
```

Before (`main`): the inner string's fix is offered; no fix is offered for the outer string until the inner one is fixed.

After, A (recommended): as today.

After, B: the outer string's fix is offered as well and gives in one step

```csharp
class C
{
    void M()
    {
        var a = $"""
                 Outer {"""
                        inner
                        """}
                 """;
    }
}
```

This is the only fix that would keep a condition about tabs. Neighbour: with spaces in front of `inner` and its closing quotes, the outer fix is offered under either option.

Why A: read word for word, answer 3A covers this fix too, but the way out is one click, the shape is rare, and B needs extra code in this fix to find the inner string's own indentation.

Requirements: RH5202-008, and the exception SHARED-FIX-015 names.

**3 · RH5110 · Generic type constraints should be on their own line with proper indentation — a tab-indented raw string elsewhere in the type**

Input:

```csharp
class E<T> where T : class
{
    string _s = """
→→a
→→""";
}
```

Before (`main`): no fix offered. With spaces in place of the tabs, the fix is offered and leaves the string as written.

After, A (recommended); the value stays `a`:

```csharp
class E<T>
    where T : class
{
    string _s = """
  a
  """;
}
```

After, B: the fix is offered and leaves both tab lines as written.

After, C: no fix offered.

Answer 3A decided "offered" for this rule, but its question showed no output for a string the fix does not move. The same holds for the other fixes that lay out a construct around code they keep, such as RH5404.

Why A: the question for RH5102 showed the indentation written as spaces, and one treatment for moved and unmoved strings needs no further rule. B needs a special case in the formatter.

Requirements: SHARED-FIX-013, RH5110-003, FMT-PIPE-035.

**4 · RH5103 and RH7004 — a fix repeats the start of a line that begins inside a comment or a string with a tab**

Input, RH7004 (Using declarations should not be used):

```csharp
        /* a
→*/ using var s = new MemoryStream();
        s.Flush();
```

Before (`main`): no fix offered.

After, A (recommended):

```csharp
        /* a
→*/ using (var s = new MemoryStream())
→{
            s.Flush();
→}
```

After, B: the same with four spaces in place of the tabs in front of `{` and `}`.

After, C: no fix offered.

Input, RH5103 (Code must not contain multiple statements on one line):

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0; i++;
    });
```

Before (`main`): offered; `i++;` starts with `→    `. A: as today. B: `i++;` starts with eight spaces. C: no fix offered.

Under A, the tab the fix writes is code: RH5601 reports it, and until its fix has run, no other fix is offered in the file.

Why A: it needs no code and leaves RH5103 as it is; the shape is very rare. B and C keep a tab check in every fix that repeats the start of a line.

Requirements: SHARED-STMT-007 (its first sentence demands A for RH5103), RH7004-007.

**5 · General notes of the rule documentation — a section about tabs**

Before (`main`): the page does not say why no fix is offered in a file with tabs.

After, A (recommended): a section "Files with tab characters" in front of "Turning a rule off":

```text
While a file contains a tab character in its code, no code fix is offered in it, except the one of RH5601, which replaces the tabs with spaces. Apply that fix to the whole file first; the other code fixes are then offered. This also applies when RH5601 is turned off. A tab inside a string or a comment does not matter.
```

After, B: the page stays as it is.

Why A: the rule concerns every fix in every tab-indented file, and nothing else tells the user the way out.

## Internal choices

- The rule is one new requirement, SHARED-FIX-015, stated by RH5601's own definition of a reported tab. Alternative: a sentence in each rule's spec.
- A Fix All leaves the diagnostics of a file that holds such a tab uncorrected; it does not leave the file unchanged, because a rename from another file still changes it (answer 4A). Alternative: SHARED-FIX-012's wording, which would contradict 4A.
- SHARED-ATTR-021 counts a tab in the indentation of a brace's line as one character instead of four. Only a line that begins inside a comment or a string reaches it, and there only the offer changes, for a rare class. It is listed in the change doc.
- "Spaces and tabs" becomes "spaces" only where the gap is code. RH8304, RH8308, and the ordering move keep their wording, because a `///` line can hold an unreported tab.
- The node-level formatter requirements that count a tab in front of their target (FMT-PIPE-017, FMT-PIPE-018, FMT-PIPE-036, FMT-PIPE-041) stay. They are still true, and a tab in a comment in front of the target still reaches them.
- RH5601's rule page is left alone; the general notes hold the rule.
- `SHARED-FIX-015` names no code owner yet. If the implementer adds a type for it, the type goes into the header of `shared/code-fixes.md` and into `sdd/specs/README.md`.

Architecture findings, for the lead:

- The analyzer and the fix of RH5601 each combine the same two checks (`FormattingTextAnalysisUtilities.IsInsideLiteralText`, `SyntaxTriviaUtilities.IsInsideCommentOrDisabledText`). SHARED-FIX-015 is a third user and needs one owner of "a tab RH5601 reports". `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` already holds the two other whole-document conditions, computed once per tree.
- The casing Fix All and the RH2001 fix ask `HoldsHidingCarrierAsync` about each document they change. The new condition must not be added there (answer 4A), and the casing Fix All has to check the diagnostic's own document instead.
- `squad/deferred/tab-refusal-for-kept-parts-stated-twice.md` describes two checks this change deletes, so its entry is settled by the run.

## Follow-up candidates

- **RH5110 and the other fixes that keep the code of a part — the later lines of a `///` comment inside the part.** Input, with spaces only: `class E<T> where T : class` with a member whose comment has its markers in columns 4, 3, and 2. Output on `main` (run): the fix moves the two later markers to column 4, although the part does not move. FMT-PIPE-035 (*The later lines of a part*) says such a line moves by the part's shift, which is zero. A: the spec states that the later markers follow the first; B: the fix leaves them in their columns. Recommendation: A, since formatting the file gives the same. It does not damage user code; no corpus hit was searched for or found. Kind: difference between spec and code.
