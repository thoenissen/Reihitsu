Role: spec author
Commit: 0db5db2
Verdict: spec written

The amendment of the draft `5d43531`. This handover is complete: it lists every changed requirement of the run, the draft's included, and replaces `02-spec-author.md` for the tests. The change doc is `sdd/changes/2026-12/tabs-withhold-fixes.md` (`Status: Accepted`). `→` stands for one tab, `⏎` for a line break. "The copy" is a clone of the branch outside the repository, used to measure each *after*: SHARED-FIX-015 added to the base class, the tab checks of the fixes switched off, copied tabs written as spaces, and the raw-string comparison made without the floor at column 0. Nothing of it is in the branch.

## Changed requirements

**A** marks what the amendment changed since the draft; the rest is the draft's.

- SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports — added. **A**: the bullet on unreported tabs says only "a tab RH5601 does not report", with RH5202-008 as the one exception; examples of a directive line on both sides
- SHARED-FIX-016 — A fix copies the whitespace at the start of a line without its tabs — added, **A** (answer 4B)
- SHARED-FIX-007 — changed (tab wording; every whitespace character counts as one column)
- SHARED-FIX-013 — changed (*Withholding* is replaced by *A tab in a string or a comment*). **A**: the indentation of a raw string is written as spaces wherever in the construct it stands (answer 3A)
- SHARED-STMT-007 — changed (tab sentence and example removed). **A**: the whitespace is copied as SHARED-FIX-016 states, with an example
- SHARED-ATTR-017 — changed (tab condition removed). **A**: as SHARED-STMT-007, with an example
- SHARED-ATTR-021 — changed. **A**: the brace's indentation is counted in characters (answer 6A), with examples on both sides
- SHARED-TRAIL-003 — clarified, **A**: a closing brace behind the comma takes the comma's place at the start of the line (existing behavior that no requirement stated); its indentation follows SHARED-FIX-016
- RH5402-003, RH8303-006 — changed, **A**: the copied indentation follows SHARED-FIX-016, with an example each
- RH7004-004 — clarified, **A**: the braces take the whitespace at the start of the declaration's line (existing behavior); copied as SHARED-FIX-016 states, with an example
- RH7004-007 — changed (the tab shape is removed; the example is replaced)
- FMT-PIPE-035 — changed (it decides the tab cases it left open). **A**: "This requirement specifies …" replaces the dangling "It"; one sentence and an example for a target whose line starts in column 0, which clarify what the requirement demanded already (decision 5)
- FMT-PIPE-037 — changed (it decides the tab case it left open)
- SHARED-BRACE-003 — changed (tab case and example removed)
- SHARED-ATTR-009, SHARED-ATTR-026 — changed (tab conditions and examples removed); SHARED-ATTR-008 — `Why` only
- RH3004-006, RH3005-009, RH5110-003 — changed (tab refusals removed, examples replaced)
- RH5202-008 — **A**, `Why` only: the kept exception (answer 2A)
- FMT-USING-011 — **A**, wording and one example sentence: no tab is kept, because no fix is offered there; two spaces replace the tab in the example
- Wording only, "spaces and tabs" becomes "spaces": RH3201-005, RH3201-007, RH3201-008, RH5011-006, RH5103-004, RH5104-004
- Examples only, a tab in the input of a fix example becomes a space: SHARED-OPSPACE-004, RH5202-009, RH5602-004, RH6003-004, RH6004-004, RH6006-003, RH6007-003, RH6008-003, RH6011-004, RH6012-004, RH6013-003, RH6014-003, RH6015-004, RH6017-004, RH6018-004, RH6019-004, RH6020-004, RH6021-004, RH6022-003

`documentation/rules/general-notes.md`, "Files with tab characters", has the text of answer 5B. No requirement is retired, and no rule page changes.

## Examples for the tests

- SHARED-FIX-015 (all blocks: another line, a rename, a whitespace removal, RH5601 off, literals and comments, a directive line on both sides, two documents), SHARED-FIX-016, SHARED-FIX-013 (the three tab examples for RH5102 and RH5404, and RH5308)
- SHARED-STMT-007 (last example), SHARED-ATTR-017 (last), SHARED-ATTR-021 (last two), SHARED-TRAIL-003 (last two), RH5402-003 (last), RH8303-006 (last), RH7004-004 (last), RH7004-007 (first)
- RH3004-006, RH3005-009, RH5110-003 (both tab examples), RH5202-009
- FMT-PIPE-035 (last), in both whitespace forms: with `→→` in place of the two spaces, the result is the same. The boundary: inside `namespace N { … }`, in column 4, the literal is laid out under its opening quotes as well

Existing tests that hold a tab in code and expect a fix result now expect none, or need a space instead. Tests with a tab in front of `*/` or behind a string's line start that expect the tab in a line the fix starts now expect one space.

## Examples checked

Added or changed by the amendment; extracted from the specs, run with `scripts/apply-fix.sh`, LF and CRLF, on the branch and on the copy; `scripts/compile-fixture.sh` on every input and output:

| Example | Copy | Branch |
|---|---|---|
| SHARED-FIX-015, `#endregion // A→B` | none, as the example | offered |
| SHARED-FIX-015, the other side | the example's result | the same |
| SHARED-FIX-016 (RH5103), SHARED-STMT-007 (RH5002), SHARED-ATTR-017 (RH5506), RH8303-006, SHARED-TRAIL-003 tab example (RH5410) | the example's result | offered, with the tab in the new line |
| SHARED-TRAIL-003, comma in front of the brace (RH5410) | the example's result | the same |
| RH5402-003 | the example's result, run from a hand-copied fixture, because the marker around `{` defeats the extraction | offered, with the tab in the new line |
| RH7004-004 | the example's result | none |
| SHARED-ATTR-021 (RH5513), three spaces and a tab; one tab | offered with the example's result; none | none; offered |
| FMT-PIPE-035 (RH5404) | the example's result, which `scripts/format.sh` gives as well | the literal loses content columns |
| FMT-USING-011, two spaces (RH7203) | as the sentence states | the same |

All of them compile. RH5409, RH5011, and RH5103 on a `case` label's line were run too and give the space, as RH5402 does. The two-document block of SHARED-FIX-015 (RH4109) is still neither run nor compiled, because `apply-fix.sh` holds one file per project; a test has to cover it. The unchanged examples of the draft were checked in the draft's round and not again; RH6020-004 needs `/unsafe` (CS9401).

Checked, and no copy of a tab into code: RH3004, RH3208, RH5114, RH5405 (no fix behind a comment's end), RH7101, RH7102, RH7203, RH7304.

`scripts/test.sh --project architecture` fails in one test, `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-FIX-015 and SHARED-FIX-016 have no test yet. The other 366 pass.

## Output questions

**1 · RH8304 · XML documentation elements must be on separate lines, and RH8305 and RH8307 — a new `///` line below a `///` line that stands behind a tab**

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

Before (`main`): the fix is offered and gives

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

After, A (recommended): as today.

After, B: the copied tab is written as one space:

```csharp
class C
{
    /// <summary>
→/// Stops</summary>
 /// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

The other rules, whose fix writes the element's further lines:

| Input | Before (`main`) | A | B |
|---|---|---|---|
| RH8305 (Summary element must span at least three lines), `→/// <summary>Stops</summary>` as a later line of the comment | offered; `/// Stops` and `/// </summary>` each behind a tab | as today | both behind one space |
| RH8307 (Content after opening XML tag must be on same line as closing tag), `→/// <remarks>Stops⏎→/// it</remarks>` as later lines | offered; every new line behind a tab | as today | every new line behind one space |
| RH8304, `→*/ /// <summary>S</summary><remarks>R</remarks>` behind a line `/* a` | offered; `→/// <remarks>R</remarks>` | as today | one space, `/// <remarks>R</remarks>` |

The list of rules is complete as far as the callers of the two helpers that write such lines show. All outputs were run. The neighbour: a new line that is code, or the first line of a `///` comment (RH8303), gets one space, as already answered.

Why it is open: answer 4B says "for every such fix", which read word for word gives B. Its reason does not reach the case: RH5601 does not report a tab in front of a later `///` line (run on each result), so the fix writes no tab into the code and blocks no other fix. The unchanged RH8304-004 and FMT-PIPE-032 demand A.

Why A: the new line lines up with the line above it, and nothing has to change.

Requirements: SHARED-FIX-016, RH8304-004, FMT-PIPE-032. The specs are written on A: SHARED-FIX-016 covers a copied tab that RH5601 would report. B would change all three and the change doc's section 8. The question blocks no test of another case.

## Internal choices

- SHARED-FIX-016 is a requirement of its own, because its reason differs from that of SHARED-FIX-015. Alternative: a bullet in SHARED-FIX-007.
- The change doc lists the repair of the raw string in column 0 (section 9) although FMT-PIPE-035 already demands the output, because users see it. Alternative: only the pull request names it.
- SHARED-TRAIL-003 and RH7004-004 gain a sentence for existing behavior, because the copied whitespace of answer 4B had no requirement to attach to.
- The draft's choices stand as decision 4 accepted them. SHARED-FIX-015 names no code owner yet; a type added for it goes into the header of `shared/code-fixes.md` and into `sdd/specs/README.md`.

No new architecture finding.

## Follow-up candidates

- RH7501, already in `00-lead.md`: with `→*/ }` as the block's last line, the fix gives `→*/ break;`, which does not compile (run on `main` and on the copy). SHARED-FIX-016 does not repair it, because the fix copies the comment as well.
