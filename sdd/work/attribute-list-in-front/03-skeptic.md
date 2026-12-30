Role: skeptic
Commit: 15a48dd (production code as on `b670827`)
Verdict: output question

One new output question (3, below). It goes out with the two of 02-spec-author.md, which are sound. Four corrections of the draft put nothing visible in question.

## Premise

Real. The caller is the analyzer itself, in a build or an IDE, on any document with a list behind code on its line. `HasViolationInFrontOfList` (`TargetAttributePlacementAnalyzerBase`) returns early unless the list's parent is the compilation unit, so the twelve rules never compare a declaration's list with the token in front. Not a regression: the limit is the unchanged SHARED-ATTR-031 on `main`.

`scripts/format.sh` was run on 15 files with about 90 attribute lists, most of them behind code: using and extern alias directives, both braces of a namespace, types (all kinds, with a `;` behind the brace too), members, extension blocks, accessors, enum members (leading comma too), statements, `case`/`default`/`when` labels, lambda blocks in fields, arguments, collection expressions and switch arms, interpolations of `$"`, `$@"` and `$"""` strings, and `/* */` and `/** */` comments in the gap. It starts every one on its own line, with three exceptions:

| Kept on the line | Status in the draft |
|---|---|
| the lists of a one-line auto-property | excluded, right |
| the list behind a `goto` label | excluded, right |
| **the list behind an empty statement `;`** | **reported by the draft; finding 1** |

The severity is right: the shape is rare (no file under `src/` holds it), damages nothing, and the maintainer asked for the change.

## Mechanism and candidates

_N/A_ as a bug. The members of the changed decision come from the parents of `AttributeListSyntax` (`AttributeTargetUtilities.GetAttributeLists`) and the token the grammar allows in front of each. They are listed under *Breaking inputs*.

**Finding 1 — the draft reports a layout the formatter keeps (FC-013).** SHARED-ATTR-031 names "the last token of the statement in front", which includes an empty statement. FMT-BREAK-006 leaves an empty statement and the statement next to it as written, and FMT-BREAK-035 does the same for an empty first statement of a `case` section. SHARED-DIAG-010 forbids a layout rule to report what the formatter deliberately keeps. The change doc's *Why* ("The formatter already starts every such list on its own line") is wrong for it. Run twice, stable:

```csharp
// input and formatter output alike
        void K()
        {
            i++;
        }

        ; [A]
        void L()
        {
            i--;
        }
```

Failing members of the class: `; [A]`, `i++; ; [A]`, `case 1: ; [A]`, `{ ; [A]`, and in top-level code `void K() { }; [A] void L()` and `; [A] class C`. Members that hold, because their `;` ends the statement in front and the formatter splits there: `while (x) ; [A]` and `y: ; [A]`. Two precedents of the maintainer point in opposite directions (the `goto` label; RH5103, which reports across an empty statement as a named exception of SHARED-DIAG-010), so it is a question.

**Finding 2 — SHARED-ATTR-031 is stated as a list and misses a member (question 12).** The bullet for a local function names a statement, a `case` colon, and a block's brace. It leaves out a using or extern alias directive in front of a top-level local function:

```csharp
using System; [A]
void L()
{
}

L();
```

The formatter splits it. Answer 1A already decides it (a directive in front counts, for all twelve rules), so it is no question; the spec has to cover it. The stated cause does not fit the list either: a directive in front of a type is not "in the sequence that holds the owner".

**Finding 3 — SHARED-ATTR-033 is narrower than its own reason.** Its reason is that the declaration's first token stands behind code, so its column means nothing. The refusal covers only "a list that SHARED-ATTR-031 reports", which misses every other list of the same declaration. `scripts/apply-fix.sh RH5513` today:

```csharp
// input, inside System.Action[] _a = { ... }
        () =>
        { [A] [B] void L()
            {
            }
        }
```
```csharp
// result
        { [A]
          [B]
          void L()
```

Under the draft, the fix of `[A]` is withheld and the fix of `[B]` is still offered and writes the column the requirement rejects. Same cause, also missed: `{ [A]⏎[B] void L()` for `[B]`, `x: [A] void L()` behind a `goto` label (declaration placed under the `[`), and `; [A] void L()` if question 3 is answered A.

**Finding 4 — the draft contradicts a pinned test of RH5501.** The second bullet of SHARED-ATTR-031 binds every rule "that requires the list on its own line", so RH5501 and RH5503 would report `using System; [assembly: CLSCompliant(true)]⏎class C` inside a namespace. `RH5501…AnalyzerTests.NoDiagnosticForAListInsideANamespaceBehindUsingDirective` asserts that they do not. The handover calls the shape unspecified, but the text decides it. The code does not compile, and the change doc does not list RH5501.

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-004, FC-007, FC-008, FC-013 (finding 1), FC-015, FC-016, FC-019, FC-021, FC-026, FC-027, FC-046. Not reached: directives in the gap in front of a list (a directive ends its line, so the two never share one), renames, unsupported shapes.

**Owner x token in front.** All twelve rules; `none` means no existing test in `tests/Reihitsu.Analyzer.Test/Formatting` was found.

| Owner | Token in front | Existing test |
|---|---|---|
| type | using directive | RH5505 `NoDiagnosticForAListBehindUsingDirective` (asserts the old output) |
| type | extern alias directive; file-scoped namespace head; type; type with `};` | none |
| type | namespace `{`, namespace `}`, top-level statement | none; question 2 |
| nested type, member | type `{`, member `;` and `}`, extension block `{` and `}` | RH5511 `VerifySpecificationExampleOfMembersOfATypeWrittenOnOneLine` (both sides, old output); list alone on the shared line: none |
| enum member | `{`, `,`, a leading `,` (`V⏎, [A] W`) | RH5517 `VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine` (old output); rest none |
| accessor | `{`, `;`, `}`; one-line auto-property and `event` without bodies as the boundary | RH5530 tests named in 02-spec-author.md |
| local function | statement `;` and `}`, `{`, `case` and `default` colon, `goto` label as the boundary | none |
| local function | directive in top-level code (finding 2); empty statement (question 3) next to `while (x) ;` and `y: ;` | none |

**Trivia in a gap** (matrix), gap in front of the list, gap behind the list left alone:

| Cell | Expected | Existing test |
|---|---|---|
| none; no space at all (`;[A]`) | reported, fixed | RH5501 only |
| `/* c */` on the line | reported, no fix | none for the twelve |
| `/** c */` documenting the declaration | reported, fixed, moves with the list | none |
| `/** c */` in front of a local function (documents nothing) | reported, no fix (RH5104 reports it) | none |
| comment with a line break in it | not reported for the front | RH5501 `NoDiagnosticWhenALineBreakSeparatesTheListFromTheDirectiveInFront` |
| `// c` or `/* c */` behind the list | reported for the front, no fix | none |
| text the parser skipped | reported, no fix | RH5501 `SkippedTextInFrontOfTheListWithholdsTheFix` |
| directive, disabled text below or above the list | line untouched | RH5501 `TriviaBelowAListBehindUsingDirectiveStaysAsWritten` |

**Documentation-comment ownership** (matrix): `/** */` in front of the first list; between two lists; between the list and the first modifier — each with `Parse` and with `None`, where the comment belongs to the token in front (RH5511 `VerifyDocumentationCommentsInTheGapStayBehindTheTokenInFrontWithoutDocumentationParsing` pins the member case).

**Picking the first list** (matrix): one, two, three lists; the same list twice (`int _a; [A] [A]`); lists of two rules (`int _a; [return: A] [B]⏎int M()`: RH5527 only).

**Parents of the handled node** (matrix): local function in a block, a switch section, a lambda block (field, argument, collection expression, switch arm), an interpolation before and from C# 11, an initializer (finding 3), a brace off its depth column (fix withheld).

**Fix and Fix All:** several fixes on one line (`{ [A] int _a; [B] int _b; }`), a member behind the declaration (SHARED-ATTR-026), LF and CRLF, `i++; [A] void K()` with RH5103's fix applied before and after.

**FC-007 checked:** the change's *before* and hand-written *after* texts (elements, braces, statements, `case`, a namespace) were run through all 91 rules of RH50xx, RH51xx, RH52xx, and RH54xx with `--diagnostics-only`. *After* gets no diagnostic; *before* gets only the known RH5103 one.

**FC-046:** the new comparison runs once per list; `SyntaxTokenNavigationUtilities.GetPreviousToken` finds the token by position. The cost matrix needs one deep-end cell: a type with many attributed members, nothing to report.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer: the twelve rules | must change |
| Analyzer: RH5501, RH5503 | must stay (finding 4) |
| Analyzer: RH5523, the list-shape rules, RH5103, RH5104, RH5114 | must stay |
| Code fix, Fix All (`TargetAttributePlacementCodeFixProviderBase`) | must change |
| Formatter | must stay; it already writes the layout, apart from finding 1 |
| `Reihitsu.Core` | `EndsHeaderElement` must stay (RH5114 and the formatter use it) |
| Rule pages of the twelve rules | must change (question 1 of 02-spec-author.md); *Description* and *Examples* must stay |
| Resources, CLI, Playground | not involved |
| Tests | must change: those listed in 02-spec-author.md |

## Refuse option

- **Leave the rules silent:** no cost, but the maintainer rejected it in the first batch.
- **Report without a fix for the line break in front:** cheapest fix side, but a list that shares its line on both sides would stay reported after its own fix (SHARED-FIX-001), and the maintainer chose the fixed outputs. Not recommended.
- **Withhold inside an initializer** (decision 2 of `00-lead.md`): right, rare, one syntactic check; widen it to its cause (finding 3), which costs no more.
- **Leave the list behind an empty statement unreported:** one more exclusion next to the `goto` label (question 3, A).
- **Declaring a shape unsupported:** not an option here. No formatter special case exists for a list behind code, so a declaration would delete nothing.

## Output questions

Ready to post as question 3, behind the two of 02-spec-author.md.

**3 · RH5513 · Method attributes must be on their own line, and the other own-line rules — behind an empty statement**

You decided that a list behind a statement is reported. An empty statement (`;`) is a special case: the formatter leaves it and the statement next to it on one line.

Input:
```csharp
class C
{
    void M(int i)
    {
        void K()
        {
            i++;
        }

        ; [A]
        void L()
        {
            i--;
        }

        i++; ; [A]
        void N()
        {
            i--;
        }

        while (i > 9) ; [A]
        void O()
        {
            i--;
        }
    }
}
```

Before (`main`): the attribute rules report nothing. RH3102 (Code must not contain empty statements) reports each `;` that stands alone. The formatter keeps the lists of `L` and `N` on the line of the `;` and moves the list of `O` onto its own line.

After, A (recommended): only the list of `O` is reported; its `;` is the body of the loop and ends that statement.
```csharp
        ; [A]
        void L()

        i++; ; [A]
        void N()

        while (i > 9) ; {|RH5513:[A]|}
        void O()
```

After, B: all three are reported, also in code the formatter has just formatted.
```csharp
        ; {|RH5513:[A]|}
        void L()

        i++; ; {|RH5513:[A]|}
        void N()

        while (i > 9) ; {|RH5513:[A]|}
        void O()
```

The code fix for `L` under B, which the formatter then keeps:
```csharp
        ;
        [A]
        void L()
        {
            i--;
        }
```

A function that shares the line as well, `; [A] void P()`, is reported today and stays reported under both. Its fix gives:
```csharp
// before, and after under A
        ; [A]
        void P()
```
```csharp
// after, B
        ;
        [A]
        void P()
```

The answer holds for every empty statement in front of a list, a complete list: in a block, in a `case` section, and in top-level code, there also in front of a type (`; [A]` above `class C`). It concerns RH5513 and RH5527, and in front of a type the rules of question 2.

Why A: the rules then never report what the formatter leaves in place, as with the `goto` label, and RH3102 already asks for the `;` to be removed.

## Internal choices

- **SHARED-ATTR-031, wording.** Recommended: state it by exclusion, as decision 1 of `00-lead.md` says. A declaration's first list is reported when its `[` is on the line of the token in front of it, except behind the closing bracket of another list, behind a label's colon, behind an empty statement (if 3A), and where SHARED-ATTR-006, 024, or 027 exempts it. This covers finding 2, question 2 on A, and `default:` without another bullet. On 2B, add its three places to the exclusions. Alternative: extend the token list; it already missed a member once.
- **RH5501 and RH5503.** Recommended: say that they compare only a list whose parent is the compilation unit, as the pinned test does (finding 4).
- **SHARED-ATTR-033, cause.** Recommended: inside an initializer or anonymous object, withhold the fix for every list of a declaration whose first token stands behind code on its line. It withdraws today's fix for a few more rare inputs, which `sdd/policy.md`, *Code-fix coverage*, lets the lead decide; the change doc's visible output 6 and the PR review notes then name them.
- **Question 2 of 02-spec-author.md.** Its three places are complete and the formatter splits all three. One fact speaks for A: for a type on the same line, today's fix already gives the list its own line behind a namespace's `}` and behind a top-level statement (`scripts/apply-fix.sh RH5505`), so only the `{` differs there, as the question shows. Post it together with question 3, because `i++;` and `;` are the two sides of that boundary.
- **Change doc, *Why*.** "The formatter already starts every such list on its own line" needs the exception of finding 1; under 3A, *Unchanged* gets the empty statement next to the `goto` label.

## Issue goals

- "formatter output is not reported by the rules": keep. It is what finding 1 breaks and what 3A preserves; under 3B it has to be dropped, with a named exception in SHARED-DIAG-010.
- "the rule pages say what is reported": met by the changed *How to fix it*; the descriptions already say "on their own line".
- The issue names RH5527 for accessor attributes; the accessor rule is RH5530. Its token question is settled by the answers and questions 2 and 3.

No goal is dropped.

## Architecture findings

**Two statements of the gap in front of a member's list.** SHARED-ATTR-032 (the fix breaks the gap in front of the list) and SHARED-ATTR-026 with `BlankLineCodeFixUtilities.SeparateMemberAsync` (the same fix breaks the gap between a member and the member in front) decide the same gap when a member stands in front, and with it which side a comment stays on. Input: `int _x; [A] C() { }`, and with documentation mode `None`, `int _x; /** c */ [A] C() { }`, where the spec author's first prototype dropped the comment. Both must give one result; SHARED-FIX-007 (*Shared line*) is the owner the spec already names. Whether to give the gap one owner in the code is the lead's decision; the change stays within the components the run touches.

## Follow-up candidates

- **The formatter leaves a type on the line of an empty top-level statement.** FMT-BREAK-007 demands a line of its own for every member of the file and excepts only the top-level statement next to the `;`, not a type. `scripts/format.sh` on `int i = 0;⏎; class C { int _a; }` keeps `; class C`, and `using System; ; class C { … }` gives `using System;; class C`. Damages no user code; no corpus hit, so `register`.
