Role: skeptic
Commit: 594fe04159d12f34a81aab55639167dbac24fe7a
Verdict: output question

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's answers 1A and 2A in `00-lead.md` are taken as given. Below, `⏎` is a line break. Every fixture is in `/tmp/sk2066` (outside the repository); `in/`, `out/`, and `fmt/` hold the inputs, the outputs SHARED-EMPTY-006 gives as I derived them from its text (no code produces them yet), and the output of whole-document formatting. `h/in` and `h/flip` hold one input in two builds: `flip` is the same text with the `#if` condition negated, so the other branch is the one parsed and compiled.

## Premise

**Real, and a caller reaches it.** The caller is the code fix of RH5412 to RH5416 and RH5418, applied to a document (single fix and Fix All). The path: `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.RegisterCodeFixesCoreAsync` → `EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely` → `HasMeaningfulBodyTrivia` → `HasMeaningfulTriviaInFrontOfSemicolon`, which withholds the fix. All six rules share this one base class.

- `scripts/apply-fix.sh RH5412 /tmp/sk2066/in --lang-version 12` gave `0 fixed, 42 no-fix-offered` over 21 fixtures × LF/CRLF. Each fixture is reported. Each also compiles (`scripts/compile-fixture.sh /tmp/sk2066/in --lang-version 12`: 21/21).
- `scripts/format.sh /tmp/sk2066/fmt`, run twice: `Formatted 19 of 21`. The second pass changed nothing. The two skipped files are `g09.cs` and `g10.cs`, each reported as `error: …(4,1)|(5,1): unsupported syntax: a region directive inside a member. The file was left unchanged.`

**Severity.** This is an enhancement for a rare input class. `sdd/policy.md`, *Formatter completeness*, says trivia in an unusual gap is rare, and *Code-fix coverage* says a diagnostic without a fix is not a defect. The issue frames the withholding as a capability gap. The maintainer still chose to offer the fix (1A), so there is nothing left to argue about the framing.

**One premise does not hold: "the fix follows the formatter".** For a gap that holds a conditional directive or disabled text, the formatter's own output breaks another build configuration (see *Follow-up candidates*). Following the formatter is therefore not safe for every member of the gap.

## Mechanism and candidates

This is a behavior change, so no reported bug needs a mechanism. The spec draft does have a gap of its own. Its mechanism: when the gap holds disabled text, or a conditional directive whose partner lies outside the gap, the code in front of the semicolon differs between builds. The semicolon that the fix removes can then terminate code in another build. SHARED-EMPTY-007 covers only one member of that class: a semicolon inside a group that the gap opens.

The decision depends on two things: the trivia kinds in the brace's trailing trivia and in the semicolon's leading trivia (`IfDirectiveTrivia`, `ElifDirectiveTrivia`, `ElseDirectiveTrivia`, `EndIfDirectiveTrivia`, `DisabledTextTrivia`), and where each directive's partner stands. The class matrix is under *Breaking inputs*.

## Breaking inputs

**Failure classes that reach the change:** FC-003, FC-004, FC-005, FC-007, FC-008, FC-015, FC-019, FC-020, FC-021, FC-028, FC-030, FC-031, FC-040, and FC-006 through SHARED-FIX-003, *Build configurations*. These matrices apply: *Both sides of a removed token* (the `;` and the braces), *Trivia in a gap* (the fix's edit and its new guard), *Documentation-comment ownership* (the axes for comment kind and documentation mode), and *Parents of the handled node*.

### Defect class: conditional directives in the gap (SHARED-EMPTY-007 as drafted)

The table enumerates the members. A member fails when its input compiles in both builds and the output SHARED-EMPTY-006 gives does not.

Commands: `scripts/apply-fix.sh RH5412 /tmp/sk2066/h/in --lang-version 12` shows every input reported, `no-fix-offered`. `scripts/compile-fixture.sh /tmp/sk2066/h --lang-version 12` shows every `in` and `flip` input compiling. The `out` outputs compile; the `outflip` outputs do not (h01: CS1513/CS1514, h02: CS1002, h03: CS1513/CS1514, h05: CS1513/CS1514).

| Directive in the gap | Partner | Other branch | Fixture (parsed without `X`) | Fix offered under the draft | Result |
|---|---|---|---|---|---|
| `#if`…`#endif` | both in the gap | empty | `class P⏎{⏎}⏎#if X⏎#endif⏎;` (spec P; maintainer answer 2A) | yes | holds |
| `#if`…`#endif` | both in the gap | disabled text that takes the `;` | h03: `class B⏎{⏎}⏎#if X⏎class D⏎#endif⏎;` | yes | **fails**: the other build reads `class B; class D`, which does not compile |
| `#if`…`#endif` | both in the gap | disabled text with its own `;` | spec Q: `…#if X⏎class R;⏎#endif⏎;` | yes | holds (the input does not compile in the other build anyway) |
| `#if`, `#elif`, `#else` | `#endif` behind the `;` | any | `#if !X⏎;⏎#endif`, `#if X⏎#else⏎;⏎#endif` | no (SHARED-EMPTY-007) | holds |
| `#endif` | `#if` in front of the declaration | disabled text that takes the `;` | h01: `#if X⏎class D⏎#else⏎class B⏎{⏎}⏎#endif⏎;`<br>h02: `class C⏎{⏎#if X⏎    int _x = 1⏎#else⏎    class B⏎    {⏎    }⏎#endif⏎    ;⏎}` | yes | **fails** for both |
| `#else` and `#endif` | `#if` in front of the declaration | disabled text that takes the `;` | h05: `#if !X⏎class B⏎{⏎}⏎#else⏎class D⏎#endif⏎;` | yes | **fails** |
| `#endif` | `#if` in front | empty | `#if !X⏎class B⏎{⏎}⏎#endif⏎;` | yes | holds (the input does not compile in the other build) |

The failing members are h01, h02, h03, and h05. They are reported together.

The cause is cheap to check: the gap holds disabled text, or a conditional directive whose partner is not in the gap. That check covers every failing member and SHARED-EMPTY-007's own members. It keeps P, the case the maintainer answered, offered. It also decides only from where directives stand and whether disabled text is present, so an excluded branch can only withhold the fix (SHARED-FIX-009). See *Internal choices* 1.

### Candidate inputs for the test implementer

Each input is shown with the output SHARED-EMPTY-006 gives and the existing test that covers it, if any. All are RH5412 unless noted, LF and CRLF (SHARED-FIX-008).

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | `class A⏎{⏎} // note⏎;` | `class A; // note` | `VerifySpecificationExampleOfCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` asserts no fix (stale) |
| 2 | `class C⏎{⏎} /* note */;` | `class C; /* note */` | same test (stale) |
| 3 | `class B⏎{⏎}⏎// c⏎;` | `class B;⏎// c` | `VerifyCommentOnItsOwnLineBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` (stale) |
| 4 | g15: `class B⏎{⏎}⏎/* c */ ;⏎class E;` (a delimited comment on its own line, the `;` behind it on the same line) | `class B;⏎/* c */⏎class E;` | none found |
| 5 | `class B⏎{⏎}⏎/* c */⏎;` (a delimited comment that ends its line before the `;`) | `class B;⏎/* c */` | none found |
| 6 | `class M⏎{⏎} /** d */;⏎class O;` in documentation modes None, Parse, Diagnose (FC-040) | `class M; /** d */⏎class O;` in every mode | `VerifyDocumentationCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` (3 modes, stale; see *Output questions* 1) |
| 7 | g05: `class M⏎{⏎} /// d⏎;⏎class O;` in all three modes | `class M; /// d⏎class O;` | none found (see *Output questions* 1) |
| 8 | g06: `class M⏎{⏎}⏎/// d⏎;⏎class O;` | `class M;⏎/// d⏎class O;` | none found |
| 9 | g07: `class M⏎{⏎} /** d */;⏎/// <summary>O</summary>⏎class O;` (the next declaration already documented) | `class M; /** d */⏎/// <summary>O</summary>⏎class O;` | none found |
| 10 | P: `#if X⏎#endif` in the gap | `class P;⏎#if X⏎#endif` | `VerifyDirectiveBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`, class `B` (stale) |
| 11 | spec Q, h01, h02, h03, h05, and SHARED-EMPTY-007's two inputs | no fix (*Internal choices* 1) | `VerifyDisabledTextBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` covers Q (keeps its assertion, changes its tag); none found for the rest |
| 12 | `class A⏎{⏎}⏎#region R⏎#endregion⏎;`, and g09 `…}⏎#region R⏎;⏎#endregion` | expected: no fix, through SHARED-FIX-010, because whole-document formatting refuses both files (observed above). Whether `FindUnsupportedSyntax` refuses the declaration itself is not observable until the guard changes; the test pins it | `VerifyDirectiveBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`, class `A` (keeps "no fix") |
| 13 | g08: `class P⏎{⏎}⏎#pragma warning disable CS0168⏎;` | `class P;⏎#pragma warning disable CS0168` | none found |
| 14 | `class I⏎{⏎} // note⏎; // tail` | `class I; // note⏎// tail` | none found |
| 15 | a blank line in front of the comment and one in front of the `;` (the spec example) | `class B;⏎⏎// c⏎⏎class E;` | none found |
| 16 | g16: three blank lines in front of `// c` | `class B;⏎⏎⏎⏎// c` (as written; formatting the document collapses them) | none found |
| 17 | g14: in `namespace N`, `// c0` at column 0 and `        // c8` at column 8 in the gap | `    class B;⏎// c0⏎        // c8`, columns kept (formatting the document re-indents both to 4 and adds a blank line) | none found |
| 18 | g17: tab-indented `\t// c` in the gap, inside `namespace N` | `\tclass B;⏎\t// c`, both tabs kept (formatting the document writes spaces) | none found |
| 19 | g18: `class B⏎{⏎} /* c */   ⏎;` (whitespace at the end of the comment's line) | `class B; /* c */`, with the whitespace gone as FMT-STRUCT-031 removes it | none found |
| 20 | g25: `class B⏎{⏎} /* a⏎   b */;⏎class E;` (a multi-line delimited comment ending on the `;`'s line) | `class B; /* a⏎   b */⏎class E;` | none found |
| 21 | the next token after the `;`: the next member (E), the parent's `}` (g19: `    class A;⏎    // c⏎}`), end of file, code on the `;`'s line (`} /* note */; class E;` → `class C; /* note */⏎class E;`) | as the spec states | none found |
| 22 | `} // note⏎; class E;` and the same with a directive or a delimited comment ending the gap | pending: the second output question of 02-spec-author.md | none |
| 23 | parents: top level, block namespace, file-scoped namespace (g13 → `namespace N;⏎⏎class A;⏎// c`), nested in a class (g12 → `    class A; // note`) | as the spec states | the nested no-gap case: `VerifyNestedEmptyClassWithSemicolonBehindTheBracesIsFixed`; the gap: none |
| 24 | one cell for each of RH5413, RH5414, RH5415, RH5416, and RH5418 (`} // note⏎;`) | `struct S; // note` and so on | `UnionWithCommentBetweenClosingBraceAndSemicolonIsReportedWithoutFix` (RH5418, stale); none for the others |
| 25 | Fix All (FC-008), g24: `class A⏎{⏎} // a⏎;⏎class B⏎{⏎} // b⏎;` | `class A; // a⏎class B; // b` in one application | none found |
| 26 | RH5404-004 and RH5110-005: their fixes stay withheld for the gap | unchanged | the existing RH5404-004 and RH5110-005 tests |

**Other RH diagnostics on the outputs (FC-007).** Command: `scripts/apply-fix.sh --diagnostics-only <ID> /tmp/sk2066/both --lang-version 12`, where `both/` holds `in/` and `out/`. Rules run: RH5020, RH5023, RH5030, RH5031, RH5032, RH5034, RH8001, RH8030, RH8301, RH8302, RH8303, RH8304, RH5404.

- RH5020 reports the gap comment in cells 3, 4, 17, 18, 23, and g13, both before and after the fix.
- RH5023 reports cell 16 before and after.
- RH8303 reports g06's `/// d` before and after.
- **RH8303 newly reports g05's output** at `out/g05.cs(1,10)-(1,13)`, LF and CRLF. The input `} /// d⏎;` is not reported. This is the only diagnostic the fix newly raises.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5412–RH5416, RH5418 analyzers | Must stay: reporting does not change |
| `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (the fix) | Must change |
| Fix All (`DocumentOrderFixAllProvider`) | Must stay; cell 25 |
| `Reihitsu.Core` `EmptyTypeDeclarationSemicolonAnalysisUtilities` | Shared by three callers: `CanConvertSafely` by the fix and by the formatter's `EmptyTypeDeclarationSemicolonTransform`, and `HasMeaningfulTriviaInFrontOfSemicolon` by the RH5404 and RH5110 fixes. Any change must keep the formatter's and RH5404/RH5110's decisions. Its doc comment becomes stale (FC-031) |
| Formatter phases (FMT-STRUCT-017, -018, -031) | Must stay, per the change doc. The FMT-STRUCT-031 text removal has one owner, `DeclarationClosingBraceSemicolonRemovalTransform`. Restating that rule in another component would be FC-015 (*Internal choices* 2) |
| `ReihitsuFormatter` node-level entry points | The spec leaves open which component carries SHARED-EMPTY-006. Today's node-level path deletes the gap (01-spec-author.md, fact 4). A change to the write-back for a node's last token (FMT-PIPE-010, FMT-PIPE-018) touches every fix that formats through the formatter, so escalation 9 applies if it exceeds about 100 lines or adds a type |
| RH5404, RH5110 fixes | Must stay |
| Rule pages, CLI | Not involved |
| Tests | Stale and to be updated, not duplicated: the RH5412 tests in the table above, the RH5418 test, and the summary of `VerifyFormatterFixesEmptyClassWithCommentBetweenClosingBraceAndSemicolon` ("which the code fix leaves to the author") |

## Refuse option

**Withhold the fix for the whole gap** (today's behavior). It costs nothing, and the class is rare. The maintainer rejected it (option C of question 1).

**The requested change costs more than removing a guard term.** No existing path keeps the gap: with only the guard term dropped, the node-level formatter deletes it (01-spec-author.md, fact 4). Answer 2A is the cheap reading. It leaves the gap as written, so no component has to predict a later phase's layout of the gap. The only rule needed is FMT-STRUCT-031's text removal, which already has an owner. The run must also refuse the class from *Breaking inputs*, by its cause.

**Declare the shape unsupported.** This is escalation 10; it is listed under *Output questions* 2, and I recommend against it.

- Shape: a comment, a directive, or disabled text between the closing brace of a type, an enum, an extension block, or a block-scoped namespace and the semicolon behind it. That means the brace's trailing trivia through the semicolon's leading trivia, excepting nothing.
- Special cases it would delete:
  - the RH5404-004 and RH5110-005 guard terms and clauses;
  - SHARED-EMPTY-007 and its widening;
  - FMT-STRUCT-031's *Inside the formatted node* clause;
  - the SHARED-FIX-003 documentation exception;
  - the formatter's handling of comments and directives in the gap;
  - the formatter defect under *Follow-up candidates*.
- Common code it would refuse: none. It would contradict answer 1A, though, and make the CLI refuse whole files that it converts today.

A narrower shape, only a conditional directive or disabled text in that gap, would delete SHARED-EMPTY-007 and close the formatter defect. Leaving the construct as written in the formatter does the same locally.

**A simpler option for the documentation-comment cells:** withhold the fix when a documentation comment lies in the gap (*Output questions* 1).

## Output questions

### 1 · RH5412 · Empty classes should use semicolon declarations — documentation comment between `}` and `;` (confirmation with new facts)

Answer 2A showed `} /** d */;⏎class O;` → `class M; /** d */⏎class O;`. Two facts were not shown with it:

- With a `///` comment on the brace's line, the result is newly reported by "Element documentation header must be preceded by blank line" (fixture g05, observed). The input is not reported.
- When the next declaration already has documentation, the gap's comment joins that documentation (g07).

The same holds for RH5413 to RH5416 and RH5418.

Input:
```csharp
class M
{
} /// d
;
/// <summary>O</summary>
class O;
```

Before (`main`): no fix offered.

After, A (as answered):
```csharp
class M; /// d
/// <summary>O</summary>
class O;
```
Then reported: "Element documentation header must be preceded by blank line" at `///` on line 1 (observed for the variant without O's own comment, g05).

After, B (recommended): no fix offered when a documentation comment (`///` or `/** */`) lies between the closing brace and the semicolon; the diagnostic stays.

Why B: the fix would hand text that documented nothing to the next declaration, adding to documentation the author wrote there, and leave a new warning behind. Formatting the document still converts the declaration. B also removes the exception written into the shared code-fix safety rule.

### 2 · Escalation 10 · declare unsupported a comment, directive, or disabled text between a type's closing brace and the semicolon behind it

Input:
```csharp
class A
{
} // note
;
```

Before (`main`): formatting gives `class A; // note`; no fix offered.

After, A (recommended): not declared. Formatting is unchanged, and the fix converts as answered (`class A; // note`).

After, B: declared, in this work.
```csharp
class A
{
} // note
;
```
- CLI: `error: <file>(3,3): unsupported syntax: <a comment, directive, or disabled text between a type's closing brace and its semicolon>. The file was left unchanged.`
- No longer offered on this code: the fixes of RH5412 to RH5416, RH5418, RH5404, and RH5110.

After, C: only a conditional directive or disabled text in that place is declared, in a change of its own. `class A; // note` as in A; for `}⏎#if X⏎class D⏎#endif⏎;`, the file is refused and reported.

Why A: the maintainer has just chosen to convert this code, and the conditional members are refused locally anyway (*Internal choices* 1).

Special cases B would delete: the withholding of the RH5404 and RH5110 fixes for this place, the new no-fix rule for a semicolon inside a conditional group, the documentation exception in the fix safety rules, and the formatter's handling of comments and directives there. C would delete the conditional-group rule and the formatter defect below.

### Note on the open 02-spec-author.md question 2

Its principle covers a gap that ends in a `//` comment, a directive, or a delimited comment ending its line. The batch should show the directive and delimited-comment neighbours too ("Both sides of a boundary").

## Internal choices

1. **Widen SHARED-EMPTY-007 by cause.**
   - Recommended condition: withhold the fix when the gap holds disabled text, or a conditional directive (`#if`, `#elif`, `#else`, `#endif`) whose partner is not in the gap.
   - Consequence: P stays offered, as the maintainer answered. Spec example Q (disabled text) moves from SHARED-EMPTY-006 to SHARED-EMPTY-007's negative example. The change doc's visible-output list loses Q.
   - Nothing visible is in question: this withholds a fix for a rare class, and Q was not a maintainer answer.
   - Rejected alternative: withhold for any conditional directive. That also withholds P, which contradicts 2A's neighbour, so it would be an output question.
2. **Ownership of the semicolon's text removal.** FMT-STRUCT-031's text removal is stated in code once, in `DeclarationClosingBraceSemicolonRemovalTransform`. Whatever carries SHARED-EMPTY-006 should use that result and not restate it. A second statement would be FC-015, and under `findings.md` an architecture finding.
   - Under 2A, nothing about the gap needs a later phase's decision: no blank line (FMT-BLANK-011), no column (indentation), no tab replacement, no documentation-comment relocation.
   - Cells 15–18 show whether the gap was laid out by the phases instead of kept as written.
3. **Stale tests are updated, not duplicated** (`coverage-first.md`): the RH5412 and RH5418 no-fix tests and the formatter test's summary listed above.

## Issue goals

The issue is `agent-filed`.

- **"Follows the formatter … gives `class B;⏎⏎// c`" and the preferred example `class A;⏎⏎// note`:** already changed by answer 2A (no blank line).
- **"a comment, directive, or disabled text":** narrowed. Disabled text and conditional directives whose partner lies outside the gap stay without a fix (*Internal choices* 1). Nothing visible is in question: this is withholding for a rare class.
- **Documentation comments:** possibly narrowed, depending on *Output questions* 1. That is visible, so it is asked.
- **"Whole-document formatting already produces the outputs above":** true for the issue's two examples. For a conditional gap, the formatter's output breaks another build (follow-up below), so following the formatter is not a safe target there.

## Architecture findings

The fix (SHARED-EMPTY-007) and the formatter's semicolon removal (FMT-STRUCT-031) decide the same question: whether the semicolon behind a conditional boundary in the gap can be removed. They disagree. The fix withholds for one member of the class. The formatter removes the semicolon in every member and breaks another build (h01, h02, h03, h05, and h04 below).

The run's part is the fix's incomplete condition. That is refused by cause (*Internal choices* 1). The formatter part is pre-existing, and the run's change does not depend on it, so it is a follow-up naming that cause: one statement of the condition for both components.

## Follow-up candidates

- **Formatter: removing the semicolon behind a conditional boundary breaks another build.** Refs FMT-STRUCT-031, FMT-STRUCT-017, FMT-PIPE-003. This extends 02-spec-author.md's formatter follow-up. That follow-up says a type with members is safe, which holds only for its own input.
  - Inputs, parsed without `X`: h01, h02, h03, h05 (above), and h04: `class A⏎{⏎    int _x;⏎}⏎#if X⏎class D⏎#endif⏎;`.
  - Real output of `scripts/format.sh /tmp/sk2066/hfmt`:
    - h01 → `#if X⏎class D⏎#else⏎class B;⏎#endif`
    - h02 → `…#else⏎    class B;⏎#endif⏎}`
    - h03 → `class B;⏎#if X⏎class D⏎#endif`
    - h04 → `class A⏎{⏎    int _x;⏎}⏎#if X⏎class D⏎#endif`
    - h05 → `#if !X⏎class B;⏎#else⏎class D⏎#endif`
  - Every input compiles in both builds. Each output fails in the build that defines `X`. Compiled for h01, h02, h03, and h05 under `/tmp/sk2066/h/outflip` (CS1513/CS1514, CS1002). For h04, `/tmp/sk2066/h4/outflip.cs` gives CS1513/CS1514, and its input `/tmp/sk2066/h4/inflip.cs` compiles.
  - This contradicts FMT-STRUCT-031's Why ("changes nothing the code compiles to … in any configuration").
  - Readings: A, leave the semicolon in place when the gap holds disabled text or a conditional directive whose partner lies outside it (output = input); B, today's output. Recommendation: A, by the same cheap check as *Internal choices* 1. Rare input.
- RH5404-004 and RH5110-005: already recorded in `00-lead.md`.
