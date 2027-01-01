Role: spec author
Commit: 610225471fe5
Verdict: change doc written

Two output questions are open (below). Neither blocks the skeptic; both belong in the next batch, before the tests.

Files: `sdd/changes/2027-01/switch-label-own-line.md` (`Status: Draft`), `sdd/specs/analyzer/RH5122.md`, `sdd/specs/analyzer/RH5123.md`, `sdd/specs/analyzer/RH5103.md` (non-goal), `sdd/specs/shared/statement-blank-lines.md`, `sdd/specs/shared/code-fixes.md`, `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, `documentation/rules/RH5122.md`, `documentation/rules/RH5123.md`.

## Numbers needed

- **Rule IDs: 2** — `RH5122` (labels) and `RH5123` (first statement), the next free ones on `main`. **New FMT-* numbers: 0. New SHARED-* numbers: 0.**
- Output question 1, answered A, adds one requirement to an existing spec, `RH5011-010`; no coordinator number is involved unless another run extends RH5011.
- Files that carry `RH5122` or `RH5123`, all to be changed on a renumbering: the two spec files and the two rule pages (file names and content), the change doc, `RH5103.md` (one non-goal), `statement-blank-lines.md` (`Uses`, the introduction, SHARED-STMT-007), `code-fixes.md` (`Uses`, SHARED-FIX-007), `sdd/specs/README.md` (two rows), and `requirement-ids.txt` (14 lines). The code owners' type names start with the IDs, in the spec headers and the README rows. This handover and `01-spec-author.md` name them too.
- For the implementer, per rule, not written here: the row in `src/Reihitsu.Analyzer.Package/README.MD`, the severity line in `.editorconfig`, the page's entry in `Reihitsu.sln`, and the resource entries with their wrappers.

## Changed requirements

- RH5122-001 — A label on the line of the code in front of it is reported — added
- RH5122-002 — The diagnostic is on the whole label — added
- RH5122-003 — The fix moves only the line on which the label starts — added
- RH5122-004 — The label takes the column of the closest label above that starts its line — added
- RH5122-005 — A comment or a stray `;` in front of the label withholds the fix — added
- RH5122-006 — A label inside a non-verbatim interpolation is not reported before C# 11 — added
- RH5122-007 — The fix is withheld inside code that another rule reports for standing on one line — added
- RH5123-001 — A statement on the line of its section's last label is reported — added
- RH5123-002 — An empty statement is not reported, and the statement behind it is — added
- RH5123-003 — The diagnostic is on the whole statement — added
- RH5123-004 — The fix moves only the line on which the statement starts — added
- RH5123-005 — A comment or a stray `;` in front of the statement withholds the fix — added
- RH5123-006 — The fix is withheld while the section's first label stands behind other code on its line — added
- RH5123-007 — A statement inside a non-verbatim interpolation is not reported before C# 11 — added
- SHARED-STMT-007 — changed: the RH5123 fix is one of the fixes that use its column; its reason names RH5122
- SHARED-FIX-007 — changed: the column of the RH5122 fix, and the later lines the RH5123 fix leaves, are no differences it counts

## Examples for the tests

RH5122-001 to RH5122-007 and RH5123-001 to RH5123-007 (002 of RH5122 and 003 of RH5123 through the 001 examples). Texts for the implementer and the tests: item 9 of *Visible output changes*.

## Examples checked

No example could be run through its rule, because neither rule exists yet; the *after* blocks are written by hand.

- All 26 C# blocks of the two specs, without their marks: `scripts/compile-fixture.sh` — all compile. The four RH5122-006 and RH5123-007 blocks without a C# 11 condition also compile with `--lang-version 10`.
- Every before/after pair holds the same code apart from whitespace (compared by script), so no fix example drops or adds a token.
- What the specs say other rules report — RH5204, RH5203, RH5403, RH5405, RH5417, RH5103, RH5011, RH5104, RH3102 — was compared with `scripts/apply-fix.sh --diagnostics-only` over all 26 files: it matches.
- RH5122-005 and RH5123-005: `scripts/apply-fix.sh RH3102` removes each stray `;` and leaves only a space in the gap.
- `scripts/format.sh --force` over the 26 files: it moves every label and every first statement other than `;` onto its own line; the two files with code behind a comment that spans lines are refused as unsupported, as on `main`.
- The change doc's 11 C# blocks, wrapped in a method, and the four blocks of the rule pages: all compile.
- `scripts/test.sh --project architecture`: 372 pass, 3 fail, all because the rules and tests do not exist yet — `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

**1 · RH5011 · break-Statement should be followed by a blank line — the column its fix gives a label behind the `break`**

Input:
```csharp
switch (x)
{
    case 1:
        A();
        break; case 2:
        return 2;
    case 3: break; case 4:
        return 4;
}
```

Before (`main`): the label goes under the start of the line of the `break`. RH5204 then reports `case 2:`, and its fix moves it.
```csharp
switch (x)
{
    case 1:
        A();
        break;

        case 2:
        return 2;
    case 3: break;

    case 4:
        return 4;
}
```

After, A (recommended): the label goes where the fix of the new label rule puts it, under the closest label above that starts its line; only `case 2:` changes:
```csharp
switch (x)
{
    case 1:
        A();
        break;

    case 2:
        return 2;
    case 3: break;

    case 4:
        return 4;
}
```

After, B: unchanged from today.

Why A: the new label rule reports the same label, so its place would otherwise depend on which of the two fixes runs first.

Not in the spec draft, because no requirement states this column today. With answer A, `RH5011.md` gains this requirement, `RH5122-004` in its `Uses`, the example above, and `RH5011-010` in the ledger; the change doc gains the requirement ID, a visible output change, and the decision, and drops "nor does any existing diagnostic or code fix" from *What*:

> ### RH5011-010 — A label on the `break` line is moved below a blank line
>
> When a `case` or `default` label starts on the line of the `break` statement, the code fix MUST replace the whitespace between the semicolon and the label with two line breaks, in the line ending SHARED-FIX-008 specifies, followed by the indentation RH5122-004 states for a moved label.

**2 · RH5123 · The first statement of a switch section must start on its own line — a statement behind a stray `;` below the label**

Input:
```csharp
switch (x)
{
    case 1: ; break;
    case 2:
        ; break;
}
```

Before (`main`): only the two `;` are reported, by RH3102.

After, A (recommended): only the statement on the label's line is reported:
```csharp
switch (x)
{
    case 1: ; {|RH5123:break;|}
    case 2:
        ; break;
}
```

After, B: every first statement behind other code is reported, without a fix while the `;` stands there:
```csharp
switch (x)
{
    case 1: ; {|RH5123:break;|}
    case 2:
        ; {|RH5123:break;|}
}
```

Why A: RH5103 does not report `; break;` at the start of a block either, and once the `;` is removed, `break;` starts its line.

RH5123-001 and RH5123-002 are worded as in A. Answer B changes their conditions from "the line of the label" to "the line on which the token in front ends".

## Internal choices

- The RH5122 fix is withheld when the section in front ends with an empty statement, as in `return 1; ; case 2:` — the questions stated that a stray `;` withholds both fixes. Alternative: none the answer allows.
- The RH5122 fix is withheld inside the code RH5120-008 names (RH5122-007). Alternative: offer it, which ends the other rule's report.
- The RH5123 fix has no such condition: in code on one line, every section's first label stands behind other code, so RH5123-006 withholds the fix already. This drops a guard that `01-spec-author.md` proposed for both fixes.
- RH5123-006 is decided by the position RH5122-001 names, not by whether RH5122 reports there, so turning RH5122 off does not change it. Alternative: always follow SHARED-STMT-007, which puts the statement where its label belongs.
- For stacked labels, the statement's column comes from the section's first label — SHARED-STMT-007 unchanged, and the reason of answer 4A (the RH5103 fix does the same).
- A local function with an attribute list behind a label, `case 1: [A] void L() { }`, is reported by RH5513 and by RH5123, as RH5103 and RH5513 both report one behind a statement (SHARED-ATTR-031). Nothing in the draft excepts it. Alternative: an exception in RH5123, which answer 3A speaks against.
- The reason of SHARED-STMT-007 no longer says that RH5103 does not report a label in the middle of a line; it names RH5122 instead.
- RH5103-001 and its rule page keep their wording.

## Follow-up candidates

- **RH3102 fix on a `;` that starts a line with code behind it.** For
  ```csharp
  case 1:
      ; break;
  ```
  the fix of RH3102 writes `break;` in the first column of the file instead of in the column of the `;` (`scripts/apply-fix.sh RH3102`, LF). It looks wrong because the line loses its indentation. Requirement: RH3102-003, which does not decide it. A: `break;` takes the column of the `;` (recommended, since the line keeps its place); B: as today, and RH5204 corrects it. It damages no user code; no corpus hit, so it is a case for the deferred register.
- `squad/deferred/rh5011-label-behind-break-on-one-line.md` holds the neighbouring input of output question 1. Answer A specifies it, so the entry can then go; answer B makes this run a sighting.
