Role: spec author
Commit: 354ba13fdda52dab93bce5252191ae8c8cc46c43
Verdict: change doc written

Change doc: `sdd/changes/2026-12/doc-comment-line-tabs-and-repeated-spaces.md` (`Status: Draft`). Two output questions are open; neither is a reason to stop before the skeptic, and both belong in the batch before the test implementer.

## Changed requirements

- RH5601-001 — Every tab in the code is reported — changed: a tab in front of a later `///` line
- RH5601-002 — Tabs in literals, comments, and disabled text are not reported — changed: where a comment's text starts on a later line
- RH5601-004 — The fix replaces the tab with four spaces — example only
- RH6004-001 — An indented directive is reported — clarified: a gap behind `#`
- RH6004-002 — Regions, inactive directives, and directive-like text are not reported — changed
- RH6005-001, RH6005-002, RH6005-004 — changed, all three retitled
- RH6021-001 — changed, retitled; RH6021-004 — changed; RH6021-002 — example only
- RH7302-001, RH7302-002 — changed; RH7302-004, RH7302-005 — clarified: the gap behind `#` stays
- SHARED-DIAG-003 — changed: the whitespace in front of a `///` is code
- SHARED-FIX-015, SHARED-FIX-016 — changed: such a tab withholds the fixes, and a copy of it becomes a space
- SHARED-FIX-013, SHARED-FIX-007 — changed: they no longer name such a tab as one that withholds nothing
- RH8304-004 — changed: names SHARED-FIX-016 for a copied tab
- SHARED-REGDESC-001 — clarified: a gap behind `#` is no part of the description; SHARED-GAP-001 — wording

No ID is new or retired, so `requirement-ids.txt` and `sdd/specs/README.md` do not change. `documentation/rules/RH6005.md`: one sentence (output question 2). The other four rule pages and `general-notes.md` already say what now holds. No diagnostic or code-fix text changes.

## Examples for the tests

RH5601-001 (second example; run it also with the documentation mode `None`), RH5601-002, RH5601-004, RH6004-001, RH6004-002, RH6005-001, RH6005-002, RH6005-004, RH6021-001, RH6021-002, RH6021-004, RH7302-001, RH7302-002, RH7302-004, RH7302-005, SHARED-DIAG-003, SHARED-REGDESC-001, SHARED-FIX-013 (RH5404, a tab in a `/* */` comment), SHARED-FIX-015 (RH8304), SHARED-FIX-016 (RH8304).

Existing tests that pin what changes, found by a search for a tab in front of `///`; the list may be incomplete:

- `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests`, lines 832 and 870
- `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests`, line 1141
- `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests`, line 1195
- `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`, lines 1610, 1647, 1682, 1947; the summary at line 1541 says a later line is not reported
- `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests`, the data row at line 392

## Examples checked

Every `csharp` block of RH5601, RH6004, RH6005, RH6021, RH7302 (001, 002, 004, 005), SHARED-FIX-015, SHARED-FIX-016, SHARED-DIAG-003, and SHARED-REGDESC-001 was written to a file without its markup, 65 files.

- `scripts/compile-fixture.sh`: 63 compile. The two others are the second file of the unchanged RH4109 example of SHARED-FIX-015 (CS0246 for `A`, declared in its first file).
- `scripts/apply-fix.sh --diagnostics-only` for the five rules, compared with the markup by position. Today's diagnostics match in every block apart from these, which differ exactly by what this change adds or removes:
  - spec only: RH5601-001 second example (four tabs), RH5601-004 (two tabs), RH6005-001 (four keywords), RH6005-004 (two, and the one of the tab example), RH6021-001 second example (all four colons), RH6021-004 (`I`, `J`, `K`, and `F` of the tab example)
  - today only: RH6004-002 (`# region`, `#→endregion`), RH7302-002 (the last three regions), and the results of RH7302-004 and RH7302-005 (`#  region Members`, `# region Events`)
- `scripts/apply-fix.sh` today: RH7302 already writes `# region Members` and `# endregion // Members`; RH6004 writes `# pragma` in column 0 with its gap; the RH8304 result behind the RH5601 fix and the RH5404 example of SHARED-FIX-013 match. The RH8304 example of SHARED-FIX-016 gives a tab today where the spec gives a space.
- Not run, because it is not built: every fix result that a new diagnostic brings.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

`→` marks a tab character.

### 1 · RH5601 and the formatter — a tab in front of a later line of a `///` comment that starts behind code and documents nothing

Input:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
→/// two
        a--;
    }
}
```

Before (`main`): the formatter leaves it unchanged, the tab included. RH5601 does not report the tab where the project parses documentation comments; where it does not, each `///` line is an ordinary comment and the tab is expected to be reported (read from the code, not run).

After, A (recommended): RH5601 reports the tab, as in front of every other `///` line, and its fix writes four spaces. The formatter writes them too:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two
        a--;
    }
}
```

After, B: RH5601 does not report this tab, and it withholds no other fix. The formatter leaves the input unchanged.

After, C: RH5601 reports the tab and fixes it as in A. The formatter leaves it unchanged, so a formatted file can hold a tab that RH5601 reports.

The boundary, the same under A, B, and C: a comment that starts its line, and one behind code that documents the declaration below it, are decided (RH5601 reports the tab, and the formatter already writes spaces):

```csharp
class C
{
    int _a; /// <summary>S</summary>
→/// <remarks>R</remarks>
    int _b;
}
```

Why A: one rule for every `///` line, and formatted code raises no RH5601.

Why it is in question: answer 1A covers "a later line of a `///` comment", but its question showed only a comment on lines of its own. FMT-DOC-003 has the formatter keep these lines as written, and SHARED-DIAG-010 forbids a layout rule to report what the formatter keeps. Touches RH5601-001, SHARED-DIAG-003, FMT-DOC-003, FMT-TAB-003, FMT-PIPE-019. The specs state nothing about the case. No corpus hit is known. Seen as well for a comment behind a `/* */` or `/** */` comment on its line, in an argument or parameter list, and behind the last brace of a file.

### 2 · The rule page of RH6005 · Operator keyword must be followed by space — *How to fix it*

Before (`main`):

```text
Insert a space between the `operator` keyword and the operator symbol. The code fix applies this change automatically.
```

After, A (recommended; written in the draft):

```text
Leave exactly one space between the `operator` keyword and the operator symbol. The code fix applies this change automatically.
```

After, B: unchanged.

Why A: the rule now also reports repeated spaces, for which inserting a space is the wrong advice.

## Internal choices

- RH5601-001 names the comments it covers (those that start their line or document a declaration) instead of every `///` line, so output question 1 is not decided by the draft. Alternative: write it for every line and narrow it on answer B.
- The RH8304 copy of a tab in front of a new `///` line below a line such as `→*/ /// …` becomes one space. SHARED-FIX-016's unchanged first sentence demands it once RH5601 reports the tab, and the maintainer decided that rule in the earlier change, so it is listed in the change doc (section 2) but not asked. Alternative: ask it.
- "Anything other than exactly one space" also covers whitespace that is neither a space nor a tab, such as one no-break space behind `operator`. RH6021 already reports it; RH6005 newly would. It follows from the reason of answer 2A, "exactly one space". Alternative: name spaces and tabs only.
- The existing requirements are changed in place, with new titles for RH6005-001, -002, -004 and RH6021-001. Alternative: new IDs and retired ones; the decisions are the same ones, only wider.
- The RH5404 example of SHARED-FIX-013 is replaced by one with a tab in a `/* */` comment, because its old input now gets no fix.
- `general-notes.md` stays: "A tab inside a string or a comment does not matter" is about a comment's text, and indentation in front of `///` is the normal reading of "in its code".

## Follow-up candidates

- Formatter: the CLI reports `startIndex cannot be larger than length of string` and leaves the file unchanged for a `///` comment of two lines behind code in a hole of a raw string literal. Damages no user code; no corpus hit. The deferred entry `doc-comment-in-lambda-in-nested-interpolation-hole.md` holds a more involved input with the same error, so this is a second, independent sighting with a simpler one. With one `///` line, or with `//` in place of the first, the file is formatted.

  ```csharp
  class C
  {
      string M(int a)
      {
          return $"""
              {a /// k
              /// l
              }
              """;
      }
  }
  ```
