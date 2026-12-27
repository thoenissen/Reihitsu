Role: spec author
Commit: e64d275
Verdict: change doc written

Repair round 1, finding 1 of `09-auditor.md` as decision 7 settles it. The decision covers the members a to e that the finding names. It does not cover three further members of the same cause; see *Uncovered members*, which needs a decision of the lead before the tests are written.

## Changed requirements

- RH8401-009 — The fix is withheld next to a conditional directive — added (also in `requirement-ids.txt`)
- RH8401-007 — A `///` comment that documents nothing is reported whatever it holds — clarified: "in the analyzed build", and the `Why:` no longer says that no build reads the comment
- RH8401-008 — The fix is withheld when it could change which comments document the declaration — clarified: it decides the analyzed build and points to RH8401-009
- RH8401-004 — clarified: names RH8401-009 among the requirements that withhold the fix

`Uses` gains SHARED-DIAG-008 and SHARED-FIX-009. The change doc has a new entry 6 (the rule-page entry is now 7), the header row, a paragraph under *What*, a decision, and three alternatives. The rule page is unchanged: a withheld fix does not belong there.

## Examples for the tests

RH8401-009, both examples. They need no symbol: `X` is not defined, and the branches use `#if !X` where the analyzed build has to compile them. The comment behind code in `N` covers mode `None` too, where it is trailing trivia of the token in front of it.

## Examples checked

Inputs and outputs of RH8401-009 and of change doc entry 6, markup removed, as fixtures outside the repository, in one run. `scripts/compile-fixture.sh`: all compile. `scripts/apply-fix.sh RH8401`, LF and CRLF: no parse error, no invalid result, all converged.

- RH8401-009, withheld example: the six diagnostics match today. Today every fix is offered (the change).
- RH8401-009, offered example: diagnostics and fix match today; the result is not reported.
- Change doc entry 6, first input: diagnostics match today, both fixes are offered today (the change).
- Change doc entry 6, second input: diagnostic and *Before* output match today.
- Change doc entry 6, third input: diagnostic and fix match today.
- `dotnet build` with `GenerateDocumentationFile`, with and without `X`, on the withheld example before the fix and with every reported comment converted: with `X`, `A`, `B`, `M`, and `F` lose their summary, and the detached summary documents `E`. Without `X`, only the reported remark of `E` is gone.
- Every other example is unchanged, results as in `03-spec-author.md`.

"Before, RH8401 reports nothing" for the first input of entry 6 follows from `main`'s RH8401-002 and the auditor's statement; `main` was not built here.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH8401-009, which the tests of this round have to cover.

## Uncovered members

All three were run: the fix is offered today, stays offered under decision 7, and the documentation files before and after differ in the other build. RH8401-009 does not claim that its rule is complete, but SHARED-FIX-003 forbids these results. In each input, `X` is not defined.

1. A remark without XML that documents nothing here, because an attribute list of the branch stands in front of it, but documents `A` when `X` is defined. After the fix, `First` documents `A` there instead of `Remark`. The fix is offered on `main` too.

   ```csharp
   public class C
   {
       /// <summary>First</summary>
   #if !X
       [System.Obsolete]
   #endif
       {|RH8401:///|} Remark
       public int A;
   }
   ```

2. The same, because a documentation comment of the branch stands behind the remark. After the fix, `Old` documents `A` again when `X` is defined. The fix is offered on `main` too.

   ```csharp
   public class C
   {
       /** <summary>Old</summary> */
       // Reworded
       {|RH8401:///|} Remark
   #if !X
       /// <summary>New</summary>
   #endif
       public int A;
   }
   ```

3. A branch opens the braces around the code, so the directive does not stand next to the comment. After the fix, `b` has no documentation when `X` is defined. PR-introduced.

   ```csharp
   public class C
   {
   #if !X
       void M()
       {
   #endif
           int a;

           {|RH8401:///|} <summary>B</summary>
           int b;
   #if !X
       }
   #endif
   }
   ```

Recommendation for 1 and 2: replace "holds XML or documents a declaration" by "holds XML or does not stand inside a block". It is one syntactic check, includes everything decision 7 withholds except a remark that documents a member of a type declared inside a block, which C# does not allow, and keeps the fix of a remark in a method body. It also gives up the safe fix of a remark next to a conditional directive in other places outside a block, such as a parameter list, an enum body, or in front of a top-level statement; these are rare.

Recommendation for 3: also withhold the fix when the token behind the comment starts a local declaration, a local function, or a top-level statement, which another build can read as a member, and the document holds a conditional directive anywhere. No condition is evaluated. It gives up safe fixes for a comment in front of a local in a file with an `#if`; for a remark without XML that may be too much, so limit it to comments with XML. Alternative: a check of the braces inside the branches, which SHARED-FIX-009 rules out.

Either recommendation changes RH8401-009's normative sentence, its second paragraph, its examples, and entry 6 of the change doc. No condition of the decided rule contradicts another requirement.

## Output questions

_None._ The fix is withheld for a rare class, which `sdd/policy.md` (*Code-fix coverage*) decides, and shared requirements demand it. The same holds for the uncovered members. The pull request names the class under `Review notes`.

## Internal choices

- RH8401-009 is a requirement of its own, not a part of RH8401-008: its reason is another build, not the analyzed one.
- RH8401-009 names the place as "between the last code in front of the reported comment and the next code behind it" and gives the leading trivia of the token as its meaning with parsed documentation comments. "Leading trivia" alone is wrong for a comment behind code in mode `None` (RH8401-006).

## Follow-up candidates

_None._
