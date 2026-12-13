Role: spec author
Commit: ade5593
Verdict: change doc written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 1–3), `01-skeptic.md`, the issue, and the specs.

Change doc: `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md` (`Status: Draft`). It has 11 visible output changes, each measured on `main` with `scripts/apply-fix.sh`.

## Changed requirements

- RH5110-003 — The fix puts each constraint clause on its own line — **changed**.
  - The fix lays out only the gap in front of each `where` and the clause itself.
  - The code in front of the first clause keeps its code and lines.
  - The code behind the last clause keeps its code. It moves with the clause when it starts on the clause's line, and keeps its lines otherwise.
  - The fix does not convert an expression body, does not move a brace, does not remove the semicolon behind `}`, and does not make an empty type a semicolon declaration.
  - Unsupported-shape withholding now names only a shape inside a clause (see Output question 1).
  - New examples: the code around the clause; the code behind the clause on its line; the other side (code on later lines, an empty class, `} // c⏎;`).
  - New non-goal: the rest of the declaration.
- RH5110-005 — retired. Reason: the fix no longer touches the body or the semicolon.
- RH5110-006 — clarified wording only: "lays out the body" and "formats the declaration" are removed. No behavior change.
- RH5403-003 — **changed**.
  - The construct's own tokens are the braces of its own blocks.
  - Every other token belongs to a part: the statements, plus the code in front of the first `{`, between `}` and the next `{`, and behind the last `}`.
  - Examples: `if (a > 0)`, `else`, `else if (b)`, `catch (…)`, and `while (…);` of a `do`.
  - A lambda or anonymous-method block in such code keeps its code with that part.
  - Two examples added. The non-goal is rewritten.
- RH5404-003 — **changed**. The header (everything in front of `{`) is a part and keeps its code, apart from joins. One example added (attribute list, base list, `where` on the header line, enum, empty class → `[Obsolete]  public  class B;`). The non-goal is rewritten.
- RH5417-003 — **changed**.
  - The own tokens are the braces of the member's bodies and of its accessor list.
  - The signature (in front of the first brace, a constructor initializer included) is a part. So is each accessor's code other than its body (keyword/modifiers in front of the body, or the whole accessor without a block body).
  - Two examples added (signature and `private  set`; constructor initializer with a lambda, and `C(string s) :⏎ this()`). The non-goal is rewritten. `Uses` gains SHARED-FIX-006.
- FMT-STRUCT-031 and FMT-STRUCT-018 (`formatter/structural-transforms.md`) — wording only: the RH5110 mentions and RH5110-005 are dropped from the text and from `Uses`. The formatter does not change.
- FMT-PIPE-035 examples (`formatter/pipeline.md`, four examples) — wording only: "as the RH5403/RH5404 fix passes them" now names the header (and `else`) among the parts. The outputs are unchanged, because those headers are already formatted.
- `requirement-ids.txt` — no new IDs. `specs/README.md` — no change (code owners unchanged).
- Rule pages — left alone. The normal-case report and fix ("put the clause / braces / members on their own lines") do not change, and none of the pages mentions header layout.

## Examples for the tests

RH5110-003 (the three new examples, and the retained ones, whose outputs do not change), RH5403-003 (the two new examples), RH5404-003 (the new header example), RH5417-003 (the two new examples). The change doc's sections 1–11 are input/before/after triples the tests can take directly. Section 11 is the new tab withholding (SHARED-FIX-013) for a header that spans lines.

Tests that pin today's wider scope and will change (the skeptic's list, confirmed where I measured):

- **RH5110.** Every test that formats beyond the clauses: `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass`, `VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine`, `VerifyFixOfNestedClassRemovesItsSemicolon`, `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass`, and the expression-body/empty-type results.
- **RH5110-005 tags.** 17 test methods tag the retired RH5110-005 and fail `RequirementCoverageTests.EveryRequirementReferenceNamesAnActiveRequirement`:
  - 14 in `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests`;
  - 1 in `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests`;
  - 2 in `Reihitsu.Core.Test/EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests`.

  Those tests must be retagged (RH5110-003) and their withheld-fix expectations turned into "fix offered, gap kept". This is the only architecture failure; every spec-structure test passes.
- **RH5403.** `VerifyFixJoinsTheNewGapsOfTheStatementsHeader`.
- **RH5417.** `VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere`: the first member's `:` line break now stays; the `where⏎T` join stays as today. `VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt`: now kept as written.
- **`VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine`.** It probably keeps today's output. I read the colon-already-on-its-own-line gap as a join under FMT-PIPE-035 case 2 (no line break is written on the other side of `:`, because one is already there). This is my reading, not a measurement. The test implementer or implementer should confirm it against the built mode, and report it if the mode classifies it as a move.

## Examples checked

All examples were extracted from the spec files into fixtures under `/tmp` (outside the repository).

- **Compile.** `scripts/compile-fixture.sh` on every new input and output block: 16/16 compile. On all 31 C# blocks of the change doc: 31/31 compile.
- **RH5110-003, three new examples.**
  - `apply-fix.sh --diagnostics-only RH5110`: the inputs report exactly the marked spans, (5,34), (3,24)/(7,16), (1,12)/(5,12).
  - The outputs give no RH5110 diagnostic. RH5404 reports the output of example 2 at `C`, as the text says.
  - `apply-fix.sh RH5110` on the inputs: today's clause lines and columns equal the examples' clause lines. Only the code the change keeps differs. Example 3's input is `no-fix-offered` today (RH5110-005), as the change doc states.
- **RH5403-003, two new examples.** The inputs report the marked spans (3 and 1). The outputs give no RH5403. RH5417 reports the lambda body in output 1, as stated. Today's fix gives the same braces and columns; only the headers differ.
- **RH5404-003, new example.** The input reports at (3,35), (5,7), and (7,27). The output gives no RH5404. RH5110 reports `A`'s clause, as stated. Today's braces and members are the same; only the headers differ.
- **RH5417-003, two new examples.** The inputs report the marked spans (3 and 2). The outputs give no RH5417. Today's braces and statements are in the same columns; only the signature and accessor code differ.
- **Change doc "before" blocks.** Re-measured by running `apply-fix.sh` on the combined inputs of sections 2, 4, and 9. They match.
- **Not run.** The "after" outputs are not produced by any code yet. The change is not built.
- `scripts/test.sh --project architecture`: 301 passed, 1 failed (the 17 RH5110-005 tags above, which belong to the test implementer).

## Output questions

**1 · RH5110 · Generic type constraints should be on their own line with proper indentation — a shape the formatter refuses outside the clauses**

The old RH5110-003 withheld the fix wherever the formatter refused *the declaration*. SHARED-FIX-010 requires the fix to ask about exactly the node it formats. Decision 3 keeps the body as written. So the fix no longer needs to format the body, and the old sentence either forces formatting the declaration or contradicts SHARED-FIX-010. The new RH5110-003 decides the withholding only for a refused shape inside a clause (FMT-UNSUP-009). The case below is left undecided in the spec.

Input:
```csharp
class C
{
    void M<T>() where T : class
    {
        int /* c */ x = 1;
    }
}
```

Before (`main`, measured): the clause is reported, and no code fix is offered. The formatter refuses the declaration (FMT-UNSUP-004).

After, A (recommended): the fix is offered, and only the clause changes:
```csharp
class C
{
    void M<T>()
        where T : class
    {
        int /* c */ x = 1;
    }
}
```

After, B: as `main`. The fix stays withheld for a refused shape anywhere in the declaration.

Why A: the fix no longer formats the body, so a shape in the body says nothing about what it changes (SHARED-FIX-010: "a wider one would withhold a fix the formatter carries out"). The change doc's P9 reasoning gives the same answer.

Requirement IDs: RH5110-003, SHARED-FIX-010, FMT-UNSUP-004.

Follow-up-filter facts: no damage either way (B withholds; A compiles and changes only the clause). No corpus hit (an FMT-UNSUP shape: a comment inside a variable declaration, which is rare by policy). A rare shape, so it is the lead's to decide.

If A is taken, add to RH5110-003: "A shape the formatter refuses outside the clauses does not withhold the fix." Add this input as its example.

## Internal choices

- **No new requirement IDs.** The narrowing is written into RH5110-003, RH5403-003, RH5404-003, and RH5417-003, because it is the same decision with the same reason as each requirement's parts. The alternative was a new "the header keeps its code" requirement per rule.
- **The parts are defined by cause, not by a list.** The construct's own tokens are the braces of its own blocks or bodies (RH5403, RH5417) or the braces (RH5404). Every other token belongs to a part. Header kinds (`if`, `else if`, `catch`, `do … while`, accessors) are given only as explanation. The alternative was listing header kinds per statement.
- **The new tab withholding for a multi-line header is the shared SHARED-FIX-013 rule, applied as written.** The change doc lists it as visible change 11, a rare class. The alternative was an exception for header parts, which would be a special case for one part kind.
- **RH5110 withholding.** I do not pin "the declaration" as the node RH5110 asks about (see Output question 1).
- **FMT-STRUCT-018's example.** I dropped "as the RH5110 code fix formats it" instead of naming another caller. The example states the formatter's own behavior and stays true.
- **Rule pages.** Unchanged, because the normal-case report and fix do not change for the user.

**A note for the lead about the build (not a spec question).** Decision 3, option A, keeps the gap behind RH5110's last clause as written. Under FMT-PIPE-035, the gap in front of a part is the phases'. So the RH5110 fix cannot be built as "declaration as layout-only target, header and body as parts": FMT-BREAK-002 would move a `{` on the clause's line. The change doc records this under *Alternatives considered*. The implementer has to lay out the clauses without formatting that gap, for example by formatting the clauses only. Whether that stays within escalation 9 is for the implementer and lead to judge. If it does not, the option is to revisit decision 3 for the code behind the clause, which is a visible change.

## Follow-up candidates

- **`EmptyTypeDeclarationSemicolonAnalysisUtilities` in `Reihitsu.Core`.** It may lose its RH5110 caller once RH5110-005 is gone. The cleaner should check for dead code. This is internal and not a filter candidate.
- Otherwise _None._ beyond the two the lead already holds: RH5412–RH5416/RH5418 header respacing, and the RH5301/RH5302/RH5205/RH3004 interiors.
