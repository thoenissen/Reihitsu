Role: skeptic
Commit: 06bea28 (production code as on `main` at c0c1e29)
Verdict: output question (the general rule itself: proceed)

"Prototype" below is the spec author's throwaway copy in `/tmp/w/proto`; it was used only to run the drafted requirement, never as evidence for what `main` does. Every fixture result is the same under LF and CRLF.

## Premise

Real, as a behavior change. `scripts/apply-fix.sh` reaches every case through the code fixes themselves: on `main`, the fixes of RH3202, RH5111, RH7101, RH5404, and RH5602 rewrite lines that hold a comment RH5104 reports. `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` decides general refusals from the document alone; nothing there reads comments.

Two claims the draft rests on do not hold as written:

1. **"After the RH5104 fix has moved the comment, the fix is offered"** (issue, Motivation; change doc, line 28; `general-notes.md`, "the other code fixes are then offered"). It is false when the comment stands behind the last line of a wrapped statement or member. The RH5104 fix puts it above that last line, so inside the construct. There the target fix is withheld for the comment, a rule without a fix reports the comment, and the formatter refuses the file. See question 1; this is the main finding.
2. **"The change deletes the comment special cases"** (issue). Only the one of RH7004-004 goes. See *Issue goals*.

Severity: RH5104 reports nothing in either corpus (spec author's run), and an input that violates a rule is rare by `sdd/policy.md`, *Code-fix coverage*. In a project that only starts to use the rules, such comments are common; the maintainer decided with 1A that they withhold the fixes there too.

## Mechanism and candidates

_N/A for a bug._ The mechanism of finding 1: the RH5104 fix inserts the comment above the *line* it stands on (`ApplyCodeFixAsync`, `affectedLine.Start`), and does not ask whether that line starts inside a statement or member. The class is every comment behind the last token of a construct whose last line does not start the construct. All 21 cells were run: RH5104 applied, then `scripts/format.sh --check` and the comment-placement rules on the result. No cell is refused by the formatter before the move.

| Comment behind the last line of … | Formatter after the RH5104 fix | Reported without a fix by |
|---|---|---|
| `int M(int a)` / `=> a; // c` | refuses the file | RH5040 |
| field, local, or property initializer below `=` | refuses the file | RH5042 |
| assignment, value below `=` | refuses the file | RH5042 |
| `_x,` / `_y; // c` | refuses the file | RH5041 |
| `a +` / `b; // c` | refuses the file | RH5049 |
| `return` / `a; // c` | refuses the file | none |
| switch arm, value below `=>` | refuses the file | none |
| lambda body below `=>` | refuses the file | none |
| base list, `: I // c` | refuses the file | none found (RH5043 does not report it) |
| `;` on a line of its own | refuses the file | none |
| attribute above, then `int _a; // c` | refuses the file | RH5033 |
| arguments, `M(a,` / `b); // c` | formats it | RH5038 |
| parameters, `M(int a,` / `int b); // c` | formats it | RH5035 |
| conditional, `: 1; // c` | formats it | RH5045 |
| documentation comment above, then `int _a; // c` | formats it | RH5034 |
| leading operator, chain link, object initializer, constraint, `if` header, closing brace | formats it | none |

(The attribute and documentation rows are two more runs; field, local, and property initializer are three cells.)

Dead ends, measured on `main`: before the move, the RH3202 fix (arrow), the RH5111 fix (field, local, property, assignment), and the RH7101 fix (declarators) are offered; after it, none is. On the prototype they are withheld before the move as well, so no code fix leads on. Where the fix is still offered after the move: RH3202 with `=> a` / `+ b; // c`, RH5201 (re-indented line, offered before and after), RH2005 on the attributed and the documented field.

## Breaking inputs

Failure classes that reach the change: FC-001 (the lines checked against the lines changed), FC-003, FC-004, FC-007 (finding 1), FC-008, FC-015 (one definition of a reported comment), FC-021, FC-022, FC-026 (equal lines), FC-032, FC-033, FC-044 (see *Internal choices*, 1), FC-046.

*Both sides of a removed token* and *Trivia in a gap* apply to no edit of this change, since it adds no edit; they apply to its guard: a `//`, a `/* */`, and a `/** */` or `///` that documents nothing count; a `/** */` or `///` that documents, a directive, and disabled text do not. *Cost on the analyzer path* applies.

Candidates beyond the examples of SHARED-FIX-017. No existing test pins the withholding for any of them ("none found" unless named):

| # | Input | Expected | Measured |
|---|---|---|---|
| 1 | Two equal lines, one of them changed: `int M(int a) => a; // same` in `C` and again in a nested class `D`, RH3202 | no fix for either | `main` offers both; the prototype, which counts equal lines, withholds both |
| 2 | A comment that holds blank lines, and two blank lines elsewhere, RH5023: `int _a; /* x`, two empty lines, `y */ int _b;`, two empty lines, `int _c; // c` | offered; removes one blank line below `_b` | offered on both |
| 3 | A fix that replaces the document instead of its text: `class Other // note` in `A.cs`, RH4001 | offered: no line changes | `main` offers it; the prototype crashes, because the document's ID is gone from the result |
| 4 | Only the tail line of a multi-line comment is changed: `int _a; /* a` / `b */ int Get() => _a;`, RH3202 | no fix | as expected on the prototype |
| 5 | Joined line, `var x =` / `a; // c`, RH5111; and the line that only moves left or right, `M(` / `a,` / `b); // c`, RH5101, and `.Trim(); // c`, RH5201 | RH5111 no fix; RH5101 and RH5201 offered | as expected on the prototype |
| 6 | A body line the formatter would respace, `b ++; // one` in a `delegate () { … }`, RH3004 | offered, line only indented | offered on both |
| 7 | `}; // tail` behind the closing brace of a `delegate` block, RH3004 | offered | offered on both |
| 8 | Several lines with comments that change places: `using Abc; // a` / `using System; // s`, RH7201; members, RH7103 | offered | offered on the prototype |
| 9 | Trailing whitespace, RH5602: `int _a; // c··` and `int _c /* d */;··`, next to `int _b;··` | only `_b` is corrected, alone and with Fix All | prototype: ends in `no-fix-offered` with the comments left |
| 10 | Two diagnostics of one rule, one withheld and one offered, with Fix All of each kind: registering through `DocumentOrderFixAllProvider`, `CreateFixAllProvider`, the casing Fix All, and the solution-scoped one of RH2001 | the withheld one stays, the other is corrected | not run |
| 11 | RH5603 and RH5604 with a comment behind the last or the mixed line | as answered to the spec author's question | RH5603 on `main`: offered. RH5604: `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests` already holds `internal int /* a */ X;` with a corrected line ending and pins its option A |
| 12 | Cost: a long document with many comments behind code and many diagnostics of one rule, single registration and Fix All; a rename with many references | grows no faster than the fix itself | not run |

For question 1, whatever the answer: `CommentsOnALaterLineOfADeclarationAreMoved` and `FixMovesACommentBehindTheSecondOfTwoStatementsAboveItWithoutABlankLine` (RH5104 comment-kind tests) pin today's place next to the class; no test shows a wrapped statement or member with the comment behind its last line.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Code-fix base (`ReihitsuCodeFixProviderBase`), registration and `CreateFixAllProvider` | must change |
| Casing Fix All, `DocumentOrderFixAllProvider` | must follow; the second registers through the provider, so it needs no check of its own |
| Fixes of RH3201, RH5601, RH6025, RH8401 | must stay |
| RH5104 code fix | must stay under 1B, must change under 1A |
| RH5104 analyzer | diagnostics must stay; its decision becomes shared |
| Formatter, CLI, Playground | not involved |
| `general-notes.md`, RH5409 to RH5411 pages | must change (question 2) |
| Tests | must change: the spec author measured 862 failing tests over about 107 rules |

Conflicts with other specs: none with the formatter (FC-013, FC-014 do not apply, no report changes). The relation bullet of SHARED-FIX-017 settles the requirements that say a comment does not withhold a fix.

## Refuse option

The requested change is itself the refusal, and the input class violates RH5104. Its cost lies in the check before the offer and in the tests, not in the fixes.

- **No change.** Every rewrite works today and its comment handling is written and tested. Rejected by 1A.
- **Refuse comments inside an interpolated string that spans lines as well.** That class is the only one that still reaches the third bullet of SHARED-STMT-004, SHARED-AFTERBRACE-002, and the comment cases of RH3001-005; the draft had to move their examples into such strings. It is rare (no corpus hit known). But the maintainer saw this row in question 4 (`/* f */`, "offered") and took 4A because no diagnostic would explain the refusal, so it is resolved. The gain is small too: the code is a few lines of `BlankLineCodeFixUtilities.InsertBlankLineBefore`, which statements on one line without a comment need as well. Not recommended.
- **Declare a shape unsupported.** (a) A comment between the first and the last token of an interpolated string that spans lines: deletes nothing found here, because the statement fixes do not format the string, so it fails the policy's condition for a declaration. (b) A comment that shares a line with code, from any token to the next line break: would delete many comment guards, but refuses every file with `int _count; // number`, which people commonly write. Not recommended; named because the policy asks for it.

## Output questions

The spec author's question on RH5604 and RH5603 stands; A is right, and a test already pins it for RH5604.

**1 · RH5104 · Comments must be on their own line — a comment behind the last line of a wrapped statement or member**

Input:
```csharp
class C
{
    private readonly int _a =
        1; // field

    int M(int a)
        => a; // member

    void N(int a, int b)
    {
        N(a, // inside
          b);

        if (a > 0)
        {
            a++;
        } // brace
    }
}
```

Before (`main`): the fixes of RH5111 (Assignments must have proper line breaks) for `_a` and RH3202 (Expression style methods should not be used) for `M` are offered and keep the comments. The RH5104 fix gives
```csharp
class C
{
    private readonly int _a =
        // field
        1;

    int M(int a)
        // member
        => a;

    void N(int a, int b)
    {
        // inside
        N(a,
          b);

        if (a > 0)
        {
            a++;
        // brace
        }
    }
}
```
In that result, neither the RH5111 nor the RH3202 fix is offered, and `reihitsu-format` leaves the file unchanged: `unsupported syntax: a comment between a variable declaration's own tokens`. With the rule already decided, the two fixes are not offered before the move either, so only moving the comment by hand leads on.

After, A (recommended) — a comment behind the last token of a statement or member goes above the line on which that statement or member starts, when its last line starts inside it and not with a closing brace:
```csharp
    // field
    private readonly int _a =
        1;

    // member
    int M(int a)
        => a;
```
Then the RH5111 and the RH3202 fix are offered (run on `main` with this code), and the formatter accepts the file. `// inside` and `// brace` go where they go today. The boundary is complete: a comment behind a line in the middle of a construct, behind a base list, or behind a switch arm also goes where it goes today, so the formatter still refuses a file after a move behind a base list or a switch arm whose value stands below `=>`.

After, B: the RH5104 fix stays as it is. The comment is moved by hand in these cases, and the rule page text says so (question 2).

Why A: the RH5104 fix is meant to be the step that brings the other fixes back, and here it takes them away for good and makes the file unformattable; the comment also ends up where RH5040 and RH5042 tell the user to move it from.

**2 · General notes — the new section "Comments that share a line with code"**

Before (draft):
```text
Apply the fix of RH5104 first, which moves the comment above the line, or move the comment by hand where that rule offers no fix; the other code fixes are then offered. A code fix that only moves the line as a whole or changes its indentation stays offered. This also applies when RH5104 is turned off.
```

After, A (recommended):
```text
Apply the fix of RH5104 first, which moves the comment onto a line of its own, or move the comment by hand where that rule offers no fix. The other code fixes are then offered, unless the comment now stands inside the code they change, such as inside an argument list; move it above the statement or the declaration in that case. A code fix that only moves the line as a whole or changes its indentation stays offered. This also applies when RH5104 is turned off: turn it on, or move the comments by hand.
```

After, B: the draft's text.

Why A: the draft promises a fix that is not offered for a comment inside an argument list, under both options of question 1, and does not say what to do where RH5104 is off, as the section on tabs does.

## Internal choices

1. **How the changed lines are found.** Compare the document with the result of the fix the provider registers, or let each fix name its lines. Recommend the comparison: the second is a prediction in every provider (FC-044, FC-015). The comparison runs each fix once more per registration, only in a document that holds a reported comment, so the cheap check for such a comment comes first; a rename then runs before it is offered.
2. **"Holds the whole text of that line" is ambiguous for equal lines.** Read literally, candidate 1 counts as unchanged, because the result still holds the text of the other line; a count of equal texts instead withholds candidate 2 wrongly, the error the spec author's first prototype had. Recommend stating the cause: a line is judged by what happens to that line, not by an equal line elsewhere, and a line that holds nothing but text of the comment is unchanged as long as the comment is. No visible output is in question: 1A and 3A decide both cells.
3. **A fix that changes no text.** SHARED-FIX-017 does not mention the RH4001 fix, which renames the file. "Changes a line" already gives "offered". Recommend a test, and no new wording.
4. **The change doc's sentence at line 28** and "Once it stands above the line, its place is clear, and the fixes are offered" under *Why* need the restriction of question 1, whichever option is taken.
5. **Boundaries stated as a list.** "Which comments count" refers to RH5104 by its cause and is fine. "Every fix but five" is a list the maintainer took as complete (6A). Checked against its cause, a fix that corrects the comment itself or clears the way for RH5104: the only further members are RH5602, for whitespace at the end of the comment, which question 2 named as withheld, and RH8402, which entry 8 names. No member is missing.

## Issue goals

- **"The change deletes the comment special cases in the fixes, including RH5001–RH5021, RH5029, RH3208, RH5103, RH5011"** — change to "deletes the cases no input reaches any more". Comments on lines of their own, comments in multi-line interpolated strings, and directives still reach these fixes; confirmed for SHARED-STMT-004, SHARED-AFTERBRACE-002, RH5103-004, RH5011-006, and RH5011-007. No visible output changes. The pull request should say so.
- **"RH5104's own fix is the way out"** — holds only in part (question 1).
- **Scope A against B** — answered (1A).
- **Before output of each input through `scripts/apply-fix.sh`** — done.

With question 1 answered, the purpose is met, so `Closes #2290` fits.

## Architecture findings

_None._ The definition of a reported comment has to have one owner that the analyzer and the check read; the spec author already recommends that.

## Follow-up candidates

- Only if the answer to question 1 is B, or for the cells A leaves: the RH5104 fix writes a comment into a gap that the formatter refuses. It relocates a comment into another construct, which the filter counts as damage; no corpus hit. Inputs and results are in the table above.
- The RH5104 fix puts a comment behind a documented or attributed member between the documentation comment or the attribute and the member, where RH5034 or RH5033 reports it without a fix; with an attribute, the formatter also refuses the file (`[Obsolete]` / `public int _count; // number`). Same mechanism, other side: the line starts the declaration's modifiers, not the member. No corpus hit. It can go into the run with 1A if the lead widens the place to "above the documentation comment and the attributes", which is then part of question 1's output.
