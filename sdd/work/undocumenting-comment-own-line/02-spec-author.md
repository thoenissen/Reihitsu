Role: spec author
Commit: 176a545fb3f8522ccfdc00e7942b8611de6721db
Verdict: change doc written

The change doc, the spec diff, and one rule-page sentence are written on answers 1 to 5. Four cases within the issue that no answer covers are below; the spec leaves each of them uncovered, so nothing in the draft depends on them.

Change doc: `sdd/changes/2026-12/comment-that-documents-nothing.md` (Draft).

## Changed requirements

- FMT-DOC-003 — a comment that documents nothing keeps its text wherever it stands, and its place behind code — changed
- FMT-DOC-004 — no longer covers a comment that sorting puts on a line of its own — changed
- FMT-DOC-013 — covers only comments that document a declaration — changed
- FMT-DOC-014 — the ordinary comment's layout holds on a line of its own too — changed
- FMT-BLANK-010 — now "No blank line after a comment that documents a declaration" — changed
- FMT-BLANK-011, FMT-BLANK-018, FMT-BLANK-020 — a comment that documents nothing is an ordinary comment — changed
- FMT-BLANK-012 — wording — clarified
- FMT-CLEAN-006 — whitespace behind a last `///` stays — changed
- FMT-SWITCH-007 — the blank line behind a leading `///` or `/** */` comment stays — changed
- FMT-USING-006, FMT-USING-010 — the text of a sorted or joined comment stays as written — changed
- SHARED-BLANK-011 — the blank line below `/* b */` and `/// c` goes only when `/// c` documents a declaration — changed
- RH3201-001 to RH3201-005 — empty `///` and `/** */` comments that document nothing — changed
- RH5020-001, RH5020-002, RH5020-004, RH5020-005 — the same comments, reported and fixed — changed
- RH8301-001/-002, RH8302-001/-002, RH8303-001/-002, RH8304-001/-002, RH8305-001/-002, RH8307-001/-002 — such a comment is not reported, instead of "not covered" — changed
- RH8304-004 — wording — clarified
- RH5114-003 — the example has the `/** */` case — clarified

Documentation: `documentation/rules/RH5020.md` gets one sentence, because its description named only `//` and `/* */`. The pages of RH3201, RH8301 to RH8305, and RH8307 still hold and are unchanged. No resource text changes.

## Examples for the tests

FMT-DOC-003, FMT-DOC-014, FMT-BLANK-010, FMT-BLANK-011, FMT-BLANK-018, FMT-CLEAN-006 (no code block, stated in prose), FMT-USING-010, SHARED-BLANK-011, RH3201-001, RH3201-002, RH3201-004, RH3201-005, RH5020-001, RH5020-002, RH5020-005, RH5114-003, RH8301-002, RH8302-002, RH8303-001, RH8303-002, RH8304-002, RH8305-002, RH8307-002; the change doc's entry 6 for code fixes that format the code around the comment.

Existing tests that pin the old behavior are the test implementer's to find; `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` (RH5114) is one.

## Examples checked

- `scripts/compile-fixture.sh` on every C# block that is new or changed, in the specs and the change doc: 55 of 55 compile.
- Formatter examples: the changed behavior is not implemented, so each expected output was compared with the real formatter output of the same input whose comments that document nothing are written with `//` or `/* */`. All new and changed pairs match and are stable in a second run, with one exception by design: the sorting example of FMT-DOC-003, where a `//` stays behind its directive. Its output is the output on `main` with the text as written.
- FMT-CLEAN-006: a file whose last line is `///` and three spaces loses them on `main`; as `//` it keeps them.
- Analyzer examples (RH3201, RH5020, RH5114, RH8301 to RH8305, RH8307): every block of the nine specs was run with the rule on the same rewriting, and the marked locations match in all of them.
- Fix examples of RH3201, RH5020, and RH5114: `scripts/apply-fix.sh` on the rewritten input gives the stated output. RH5114 with `/** */` gives no fix on `main`.
- Change doc entry 6: *Before* is `scripts/apply-fix.sh` on the input (RH3202, RH5303), *After* the same on the rewritten input. I ran only these two and RH7501 (unchanged) of the fixes the entry lists; the list is taken from entry 12 of `documentation-comments-behind-code.md`.
- All formatter examples of the specs were compared once more; no other output example is stale.
- Architecture tests: 368 passed.

What the earlier author did not run:

- **All 356 rules, RH0xxx to RH8xxx,** ran with documentation mode `Parse` on 1072 spec examples in which ordinary comments were rewritten to `///` or `/** */`, each against its ordinary twin. Only RH5020, RH8302, RH8303, RH8401 (no twin), and RH5306 differ. A fixture with XML text in the comments adds RH8301, RH8304, RH8305, RH8307, and RH8308. RH5306 and RH8308 were not known; see questions 1 and 4.
- **Documentation mode `None`:** the same examples, against mode `Parse`. Only RH0002, the RH80xx and RH83xx rules (silent there by SHARED-DOC-008), RH5020, and RH5306 differ; see questions 2 and 4.
- `src/`, `tests/`, and `scripts/` hold no `///` or `/** */` comment that documents nothing, so formatting the repository changes nothing. This reads the `.cs` files, not the code inside string literals of the tests.

## Output questions

Every *Before* was observed on `main`: the reports by running the rule, the fixed code with `scripts/apply-fix.sh`. The outputs of option A in questions 1, 2, and 4 are composed from them.

### 1 · RH8308 · No content should appear after closing XML tags — a `///` comment that documents nothing

Answer 3 lists RH8301, RH8304, RH8305, and RH8307 and does not name this rule. Input:

```csharp
class C
{
    void M(int a)
    {
        a++; /// <remarks>x</remarks> tail
        a--;

        /// <remarks>x</remarks> tail
        a--;

        /** <remarks>x</remarks> tail */
        a--;
    }

    int _a; /// <remarks>x</remarks> tail
    int _b;
}
```

Before (`main`): RH8308 reports the three `///` comments, not the `/** */` one, and its fix deletes `tail`:

```csharp
class C
{
    void M(int a)
    {
        a++; /// <remarks>x</remarks>
        a--;

        /// <remarks>x</remarks>
        a--;

        /** <remarks>x</remarks> tail */
        a--;
    }

    int _a; /// <remarks>x</remarks>
    int _b;
}
```

- **A (recommended):** RH8308 reports only the comment that documents `_b`. The fix leaves both `tail` in `M`:

```csharp
class C
{
    void M(int a)
    {
        a++; /// <remarks>x</remarks> tail
        a--;

        /// <remarks>x</remarks> tail
        a--;

        /** <remarks>x</remarks> tail */
        a--;
    }

    int _a; /// <remarks>x</remarks>
    int _b;
}
```

- **B:** unchanged: all three are reported, and the fix deletes the text.

Why A: the text is a remark, not documentation, and the fix deletes words of it.

### 2 · RH5020 · Comments should be preceded by a blank line — comments that document a declaration, in a build that does not parse documentation

A project without `GenerateDocumentationFile` is built in documentation mode `None`. Input, with the reports on `main` in that build:

```csharp
class C
{
    int _a;
    {|RH5020:/** documents _b */|}
    int _b;

    void M(int a)
    {
        a++;
        {|RH5020:/** y */|}
        a--;
    }
}
```

With documentation parsed, RH8303 reports the comment of `_b` instead, and answer 4 gives `/** y */` to RH5020 there. In mode `None`, RH8303 is silent (SHARED-DOC-008).

- **A (recommended):** RH5020 does not report the comment of `_b` in that build either:

```csharp
class C
{
    int _a;
    /** documents _b */
    int _b;

    void M(int a)
    {
        a++;
        {|RH5020:/** y */|}
        a--;
    }
}
```

- **B:** unchanged: both are reported in that build, and only `/** y */` where documentation is parsed.

Why A: the rule then gives the same verdict in every build. The cost: in such a build no rule asks for the blank line above the documentation of `_b`. RH0002 reports that mode.

### 3 · RH5020 · Comments should be preceded by a blank line — a later line of a `///` comment that starts behind code

Input:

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

Before (`main`): nothing is reported where documentation is parsed; in mode `None`, `/// two` is reported. The formatter leaves the two lines as they are, because they are one comment. Two `//` lines are two comments there: RH5020 reports `// two`, and the formatter puts a blank line above it.

- **A (recommended):** `/// two` is not reported, in any build. The code stays as above.
- **B:** `/// two` is reported, as answer 4 reads literally:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
             {|RH5020:/// two|}
        a--;
    }
}
```

Why A: with B, the rule asks for a blank line that the formatter never writes (SHARED-DIAG-010).

### 4 · RH5306 · List patterns should be formatted correctly — a `///` or `/** */` comment inside the list pattern

Such a comment always documents nothing. Input:

```csharp
class C
{
    bool M(int[] v)
    {
        return v is [
            /// first
            1,
            2
        ];
    }

    bool N(int[] v)
    {
        return v is [
            // first
            1,
            2
        ];
    }
}
```

Before (`main`): RH5306 reports the list pattern in `M`, not the one in `N`, and its fix gives:

```csharp
class C
{
    bool M(int[] v)
    {
        return v is [
                        /// first
                        1,
                        2
                    ];
    }

    bool N(int[] v)
    {
        return v is [
            // first
            1,
            2
        ];
    }
}
```

- **A (recommended):** neither is reported. The input stays as it is; formatting the document still lays out both.
- **B:** unchanged: only the one in `M` is reported and fixed. RH5306-001 then names the exception.

Why A: RH5306-001 already says that a list pattern with a comment inside is not reported, without an exception. I ask because two tests of the rule expect the report on purpose (`VerifyDiagnosticForListPatternWithDocumentationComment`, `VerifyCodeFixForListPatternWithDocumentationCommentPreservesTheComment`), and A takes away a fix that works. In mode `None`, `main` already behaves as A.

## Internal choices

- **FMT-USING-010 joins two `///` comments only in the tree now.** The joined comment documents nothing, so its text stays. Alternative: keep laying out an element that spans both, against answer 3.
- **`/** */` with a `*` on a later line is not empty (RH3201-001).** It follows the `/* */` comment, which is not reported there either. Alternative: ignore a leading `*`, for `/** */` only.
- **A line of empty `///` or `/** */` comments between two comment lines is a paragraph break (RH3201-002),** as for `//`. Alternative: report it, which would treat the two forms differently.
- **RH5020-001 says that it specifies `///` and `/** */` comments in modes `Parse` and `Diagnose`, and a run whose first line starts its line.** This keeps questions 2 and 3 out of the spec without answering them. The sentence goes or changes with the answers.
- **`sdd/formatter-architecture.md` is unchanged.** Its paragraph on `KeptDocumentationComments` describes the code, which still handles only comments behind code. The implementer updates it together with the code. Alternative: describe a mechanism that does not exist yet.
- The prompt carried no intended fix or hoped-for verdict. Its decisions 1 to 3 are followed.

## Follow-up candidates

_None._
