Role: skeptic
Commit: 1305560
Verdict: proceed

The prompt that started this role carried no intended fix, suspected cause, or hoped-for verdict. The issue's "After, B (recommended)" is a prescribed solution of an `agent-filed` issue, so it was challenged as a proposal (*Issue goals*).

The verdict is `proceed`, with one condition: **the spec diff of d1d20dc must be amended before the test implementer starts.** Two of its new normative statements contradict the code on `main`, and one of them contradicts a test that already passes. Those two statements are the same kind of disagreement as the one the issue reports (*Breaking inputs*, defect 1 and defect 2). Nothing visible is in question: the code's output in every probe follows unchanged requirements (FMT-PIPE-035, FMT-STRUCT-031). The amendment is spec wording only.

## Premise

**The issue is real, and a caller reaches it.** The caller is the RH5404 code fix, offered on `H`'s diagnostic, and its Fix All. The path is `ApplyCodeFixAsync` → `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the members as parts (`GetParts`). `member.Span` of a nested type includes its `SemicolonToken`, so the semicolon belongs to the part. A part that FMT-PIPE-035 does not let keep its code is formatted in the other mode, and FMT-STRUCT-031 *Inside the formatted node* removes the semicolon because `H`'s `}` follows it.

Command: `scripts/apply-fix.sh RH5404 /tmp/sk2274/p --max-iterations 1`. Each result below was observed identically under LF and CRLF.

Fixture `p01_issue.cs`:

```csharp
class H { class I
    {
        int _x;
    }
    ;
}
```

Output: `fixed (1 action(s), 1 iteration(s))`.

```csharp
class H
{
    class I
    {
        int _x;
    }
}
```

This is the issue's "Before". `scripts/format.sh` on a copy of the input gives the same text apart from the final newline. The issue's reasoning ("the spec says A") is only half right, as the spec author found. RH5404-003's sentence says the semicolon stays. The same requirement points to FMT-PIPE-035, and its `class E` example shows the fallback for a method. Severity is low: the shape is rare (the lead's intake scan found no corpus hit), and neither reading damages user code because the semicolon declares nothing.

**The fix equals whole-document formatting in every probe in which the nested type is laid out.** This holds for p01, p02, p03, p08, p11, p12, e1–e4, and h1, each formatted with `scripts/format.sh` on a copy of its fixture and compared with the fix result. So the Why of reading B ("the fix then gives the result formatting the document gives") holds, including the cases where formatting *keeps* the semicolon.

## Mechanism and candidates

_N/A._ No production code changes. The run turns spec wording into a statement of existing behavior. The dispatch that decides the candidates is still worth naming, because the new spec text has to cover all of them:

- `GetParts`: `TypeDeclarationSyntax.Members` and `EnumDeclarationSyntax.Members`. The nested kinds that carry a semicolon behind a closing brace are class, struct, interface, record, record struct, union, enum, and extension block (all `BaseTypeDeclarationSyntax` with `SemicolonToken`).
- FMT-PIPE-035 has **two** triggers that make a part lose its code:
  1. *A part that cannot keep its lines*: a later line would start left of the indentation of the target's first line.
  2. *Joins inside a part*, case 3: a removed line break is neither moved across one token nor joined.
- FMT-STRUCT-031 decides the semicolon of a part that is laid out. It removes the semicolon, except where *Another build* keeps it: a conditional directive inside the declaration, or disabled text or a directive group between the brace and the semicolon that another build reads.

## Breaking inputs

Failure classes that reach the stated behavior:

- FC-002: a qualifier of the requirement left out of the statement.
- FC-003: one side of a boundary only.
- FC-004 and FC-019 to FC-021: trivia around the removed semicolon.
- FC-027: nesting depth and kinds.

The matrices *Both sides of a removed token* and *Trivia in a gap* apply, because the amended spec states that the fix removes a token. The class of the reported defect is "a statement in RH5404-003 about which member keeps its code, or which semicolon goes, that disagrees with the owners FMT-PIPE-035 and FMT-STRUCT-031". Its axes are the trigger (column / join case 3 / none) and the FMT-STRUCT-031 outcome (removed / kept by *Another build*).

### Defect 1 — the spec diff says the semicolon "is removed" unconditionally

The new sentence in RH5404-003 says: "A nested type declaration laid out this way gets its own body laid out, and a semicolon behind its closing brace is removed (FMT-STRUCT-031)". The code keeps the semicolon of a nested type that is laid out wherever FMT-STRUCT-031 *Another build* keeps it.

- `p03_directive_inside.cs`. `I` is laid out (its `{` would land in column -2), and the semicolon **stays**. Whole-document formatting gives the same result.
  ```csharp
  class H { class I
      {
  #if DEBUG
          int _x;
  #endif
      }
      ;
  }
  ```
  Fix output: `class H⏎{⏎    class I⏎    {⏎#if DEBUG⏎        int _x;⏎#endif⏎    }⏎    ;⏎}`.
- `e3_disabled_text_before_semi.cs`: `}⏎#if false⏎    int _z;⏎#endif⏎    ;`. The semicolon **stays**, and so does the formatter's.
- The existing test `RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyKeptSemicolonOfANestedClassStaysInTheFix` already pins this. Its nested `class A` is laid out (shift -6), and its semicolon stays behind `#if X⏎    class D⏎#endif`. As the spec diff reads now, that passing test contradicts RH5404-003.
- The one-branch group that holds the active semicolon is consistent. In `h1_if_not_x_semi.cs` (`}⏎#if !X⏎    ;⏎#endif`), the fix removes the semicolon and keeps the empty group, as FMT-STRUCT-031 and the formatter do.

### Defect 2 — the spec diff says a nested type that stays in the column "keeps its code, its semicolon included"

The new sentence: "a nested type whose later lines start in that column or right of it keeps its code, its semicolon included". It names only trigger 1. Trigger 2 lays out a nested type whose lines all stay right of the column.

`d1_case3.cs`. Every later line of `I` stays at column 4 or further right after the shift of -6. The semicolon is still **removed** and `I` is laid out, because the line break behind `?.` is FMT-PIPE-035 case 3:

```csharp
using System.Linq;

class H { class I
          {
              object M(string[] l)
              {
                  var r = l
                      .Where(x => x != null)
                      .FirstOrDefault()?.
                      ToString();
                  return  r;
              }
          }
          ;
}
```

Fix output (LF and CRLF):

```csharp
using System.Linq;

class H
{
    class I
    {
        object M(string[] l)
        {
            var r = l.Where(x => x != null)
                     .FirstOrDefault()
                     ?.ToString();

            return r;
        }
    }
}
```

The same false converse is in three other places, and each needs the same correction:

- the change doc's *What* and *Why* ("A nested type whose later lines stay in that column or right of it keeps its code and its semicolon");
- its second *Decisions* heading and text;
- `00-lead.md` Decisions taken row 1 ("kept when the nested type keeps its lines").

Joins that are moves or plain joins do not trigger it. In `c1_case3_join.cs` (`"a".Trim()?.⏎ToString()` alone) and `c2_plain_dot.cs`, the line break is joined, `I` keeps its code, and the semicolon stays.

### Cells that hold (for the test implementer's matrix)

Every cell below was observed under LF and CRLF, with `fixed` in 1 iteration, and equals whole-document formatting where checked:

| Cell | Fixture (input) | Result | Existing test that pins it |
|---|---|---|---|
| Issue input, `;` on its own line | p01 (above) | `I` laid out, `;` removed | none found |
| `};` on the brace's line | lead's intake probe | removed | none found |
| blank line in front of `;` | p17: `    }⏎⏎    ;` | removed with the blank line | none found |
| `/* c */ ;` on its own line | p11 | `;` removed; `    }⏎⏎    /* c */` (blank line by FMT-BLANK-011), same as `format.sh` | none found |
| `/** d */` on its own line in front of `;` | e2 | as p11 | none found |
| `// c` behind `;` | p10: `    }⏎    ; // c` | `    } // c` | none found |
| `// c` behind the brace, `;` on the next line | e1 | `    } // c`, `;` removed | none found |
| `/* t */` behind `};` | e4 | `    } /* t */` | none found |
| `/* c */` between brace and `;` on two lines | spec author's probe | removed, comment stays behind the brace | `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` covers only the one-line nested type that keeps its code |
| `#pragma` line in front of `;` | p12 | removed, `#pragma` line stays | none found |
| `#if !X⏎;⏎#endif` | h1 | removed, empty group stays | none found |
| conditional directive inside the nested type | p03 | **kept** (defect 1) | none found |
| disabled text between brace and `;` | e3 | **kept** (defect 1) | `VerifyKeptSemicolonOfANestedClassStaysInTheFix` (`#if X class D #endif`) |
| join case 3 inside a nested type that stays right of the column | d1 | **laid out, removed** (defect 2) | none found |
| column boundary: later line exactly at column 0 | b1: `class H { class I⏎      {⏎          int _x;⏎      }⏎      ;⏎}` | `I` keeps its code and its `;`: `    class I⏎{⏎    int _x;⏎}⏎;` | none found |
| column boundary: one column left | b2 (indent 5/9) | laid out, `;` removed | none found |
| right of the column | spec example `J`/`K` | kept | none found (`VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` covers only a one-line nested type) |
| kinds: struct, interface, record, record struct, enum, union, extension block | p04–p08, g1, g2 | laid out, `;` removed; enum also loses its trailing comma, and the extension block's expression body becomes a block, as formatting does | none found |
| empty nested type `{⏎}` + `;` | p02 | becomes `class I;` (FMT-STRUCT-017), as formatting does | `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration` covers only the one-line form |
| doubly nested, both with `;` | p15 | both semicolons removed | none found |
| reported declaration inside a namespace | p14 | removed | none found |
| member behind the `;` | p16 | removed, `int _y;` stays | none found |

The test implementer picks from this matrix. The rows that state the run's decision are p01 (the issue), the `J` side, b1/b2 (FC-003), d1 and p03 (the two defects), and one trivia cell on each side of the `;`. The other rows are evidence that the general statement "laid out as formatting the document lays it out" holds.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5404 analyzer | not involved |
| RH5404 code fix | must stay (its output on `main` follows FMT-PIPE-035 and FMT-STRUCT-031 in every probe) |
| Fix All (`DocumentOrderFixAllProvider`) | must stay |
| Formatter (FMT-PIPE-035 layout-only mode, FMT-STRUCT-031) | must stay |
| `Reihitsu.Core` | not involved |
| `sdd/specs/analyzer/RH5404.md` | must change: the spec diff, amended as *Internal choices* 1 states |
| Change doc `sdd/changes/2026-12/rh5404-nested-type-semicolon.md` | must change: the same two corrections in *What*, *Why*, and *Decisions* |
| Rule page `documentation/rules/RH5404.md` | not involved (it says nothing about a nested type's semicolon) |
| Tests | must change: new tests for the issue input and the cells above that no test pins |

## Refuse option

- **Withhold the RH5404 fix** for a declaration with a nested type that has a semicolon and cannot keep its code. The guard would have to predict FMT-PIPE-035's decision, which includes the join-case-3 decision of the line-break phase. That is a prediction of a later phase, not a cheap check (FC-044, `sdd/policy.md`, *Special cases do not grow the source*). It costs a production change and a visible output change (a fix withheld where it is offered today) to save nothing, since the current output already equals formatting. Rejected.
- **Declare the shape unsupported.** The shape would be a semicolon token directly behind the closing brace of a type declaration nested in another type, from that `}` through that `;`, excepting nothing. It would delete no special case: neither the fix nor the formatter holds code for this shape, because FMT-STRUCT-031 and FMT-PIPE-035 handle it generically. A shape that deletes nothing is not declared (`sdd/policy.md`), so this is not an option, and there is nothing to escalate under escalation 10. It would refuse no common code, since the shape is rare.
- **Leave the code as written.** That is what the run does. The input class is rare (no corpus hit), and no user code is damaged.
- **Simpler option: clarification instead of a change doc.** The spec author named this. The code's output already follows from FMT-PIPE-035, FMT-STRUCT-031, and RH5404-003's own `class E` example. A spec edit that writes down existing behavior is a clarification (`sdd/README.md`, *When a change doc is required*). This is internal, and the lead decided it in row 2a.

## Output questions

_None._ Every output in the probes is demanded by an unchanged requirement (FMT-PIPE-035, FMT-STRUCT-031) or falls under the lead's rare-shape decision row 1. The d1 case (laid out by join case 3 → semicolon removed) gives exactly one output under row 1's reason ("the fix gives the result formatting the document gives"). The facts for the follow-up filter: no damage to user code, and no corpus hit (lead's intake scan; I did not scan again).

## Internal choices

1. **How to amend RH5404-003. Recommended: refer, do not restate.** The new sentences restate FMT-PIPE-035 (one trigger of two) and FMT-STRUCT-031 (without *Another build*), and both restatements are already wrong (defects 1 and 2). RH3005 states the same fallback by reference: "An operand that FMT-PIPE-035 (*A part that cannot keep its lines*) does not let keep its code MUST be laid out as formatting the document lays it out". A wording of that kind fixes both defects and cannot drift. For example: "A member that FMT-PIPE-035 does not let keep its code (*A part that cannot keep its lines*; *Joins inside a part*, case 3) is laid out as formatting the document lays it out; for a nested type declaration that includes its body, and its semicolon goes or stays as FMT-STRUCT-031 decides." Drop the converse "a nested type whose later lines start in that column or right of it keeps its code, its semicolon included", or state it as "a nested type that keeps its code keeps its semicolon". The older sentence "a member's body stays as written, a nested type declaration included, with a semicolon behind its closing brace" should get the same qualifier or a pointer to the next sentence. Otherwise the requirement still opens with the unconditional statement the issue complained about.
   - **Consequence:** RH5404-004's amended clause ("unless it cannot keep its lines") should say "unless FMT-PIPE-035 does not let it keep its code" for the same reason. The Why sentence ("also for a nested type's semicolon, which formatting removes") should say "removes or keeps".
   - **Alternative:** keep restating, and add the join trigger and the *Another build* exception. That makes three statements of one rule. Not recommended.
2. **The new example's closing sentence** ("`class K` moves six columns to the left as well … so `K` keeps its code") is correct as written, because `K` has no case-3 line break. It needs no change.
3. **Lead decision row 1** should be reworded to cover the members FMT-PIPE-035 lays out (both triggers), with FMT-STRUCT-031's exceptions, instead of "kept when the nested type keeps its lines".

## Issue goals

- **"Lane: docs" and "the work is a spec edit"** (issue text). The lead already changed this to behavior-change with a change doc. Agreed that tests are needed, because the goal asks for one. No visible change.
- **"Principle: SHARED-FIX-003"** is a stale or misapplied reference. SHARED-FIX-003 concerns comments, directives, disabled text, and literals that a fix drops or relocates. A semicolon that declares nothing is none of these, and every trivia cell above keeps its comment or directive. The PR should not cite SHARED-FIX-003 as the principle; FMT-PIPE-035 and FMT-STRUCT-031 are. No visible change.
- **"The spec and the fix agree about the nested type's semicolon"**: keep. It is not met by d1d20dc as it stands (defects 1 and 2).
- **"A test covers the chosen output"**: keep. No existing test pins the issue's input (*Breaking inputs*).

## Architecture findings

**One rule stated in more than one place (`squad/findings.md`, third bullet).**

- **Components:** RH5404-003 (and RH5404-004's clause) on one side; FMT-PIPE-035 (*A part that cannot keep its lines*, *Joins inside a part* case 3) and FMT-STRUCT-031 (*Another build*) on the other.
- **Shared decision:** which member of the reported declaration keeps its code, and whether a laid-out nested type's semicolon goes.
- **Inputs that show the drift:** the issue's input against RH5404-003's original sentence (the reported defect itself); d1 and p03/e3 against the spec diff's new sentences; and the passing test `VerifyKeptSemicolonOfANestedClassStaysInTheFix` against the new sentence.

The spec diff introduces the second drift, so it reaches the run. The narrow fix is *Internal choices* 1 (refer instead of restate), inside the run's own spec file. No code changes.

## Follow-up candidates

- **Cleanup (deferred register, not the tracker):** RH5107-002 (line 79) and RH5109 (line 127) restate FMT-PIPE-035's fallback with the column trigger only ("A parameter whose later lines would start left of …"), without join case 3. RH3005 refers instead of restating. This is a rule stated in more than one place, with no observed wrong output: I did not probe whether join case 3 can occur inside a parameter of those fixes. It is handled under `findings.md`, *Cleanups are not follow-up issues*.
- No code-behavior candidates.

Fixtures used: `/tmp/sk2274/{p,b,c,d,e,g,h}` (inputs) and `/tmp/sk2274/{f,ef,hf}` (formatted copies), deleted after this handover. Every fixture was compiled with `scripts/compile-fixture.sh` (all compile) and run with `scripts/apply-fix.sh RH5404 <dir> --max-iterations 1`. In every run the summary line was `0 no-fix-offered … 0 invalid-result, 0 line-ending-drift`.
