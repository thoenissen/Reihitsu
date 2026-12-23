Role: spec author
Commit: 7a7e6d2
Verdict: change doc written

The specs, the change doc, and the ID ledger replace the interrupted draft where it was wrong or silent: the custom-element rule is a requirement of its own, the opening custom element and blank `///` lines are decided, and the detached comment is an example. Every output below rests on the recommended option of its question; none has the maintainer's answer. The verdict is not `shape question`: another answer to a question below deletes or rewrites one separate part (1B or 1C: RH8309-008, with RH8309-009 for 1B; 2B: RH8309-010; 3B or 4B: one sentence and example lines of RH8309-010; 6B: RH8309-009) and leaves the rest standing.

The issue is `agent-filed`. Its prescribed results were treated as proposals and appear as options below.

## Changed requirements

- RH8309-001 — An element out of the prescribed order is reported — changed (`/** */` comments of a declaration)
- RH8309-004 — The fix sorts the elements into the prescribed order — changed (custom elements: see RH8309-010; `///` comments only)
- RH8309-008 — The fix is withheld for a `/** */` comment — added
- RH8309-009 — A `/** */` comment that documents nothing is not reported — added (today's output, no longer following from RH8309-001)
- RH8309-010 — A custom element moves with the element before it — added

Change doc: `sdd/changes/2026-12/rh8309-delimited-comments-and-custom-elements.md`, Draft.

## Examples for the tests

RH8309-001 (second example), RH8309-004 (first example), RH8309-008 (both), RH8309-009, RH8309-010 (both).

Two existing tests of `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzerTests` assert the old place of a custom element, by their summaries: "a non-standard custom element between canonical elements stays pinned while the canonical elements are reordered around it" and "the fix sorts the elements into the prescribed order while a custom element keeps its position". RH8309-010 contradicts both.

## Examples checked

All examples of `RH8309.md` and the change doc, each input and output its own file: `scripts/compile-fixture.sh` compiled 29 of 29; `scripts/apply-fix.sh RH8309`, LF and CRLF, reported no `parse-error` and no `invalid-result`. The change is not built, so:

- RH8309-001, `/** */` example: compiles; `no-diagnostic` today. A build with a documentation file writes the comments behind the code and in front of A and B into the XML file for E, A, and B.
- RH8309-004, first example: compiles; today's result differs from the output only in the place of `<custom>`. Second example: today's result equals the output.
- RH8309-008, first example: compiles; `no-diagnostic` today. Second example: today's result equals the output; the `/** */` comment stays as it is.
- RH8309-009: compiles; `no-diagnostic` today. A build with a documentation file reports CS1587 on all four `/** */` comments the example calls undocumented, and writes only "Documents D" for D.
- RH8309-010, both examples: compile; today's result differs from the output only in the place of the custom elements and, for D and E of the second example, of what moves with or around them. The outputs are `no-diagnostic`. The opening custom element (B) already gives the output today.
- Change doc: both "Before" fix results equal today's results; the first "Before" is `no-diagnostic` today.

`scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers RH8309-008, RH8309-009, and RH8309-010 yet.

## Output questions

Every "Before" was produced with `scripts/apply-fix.sh RH8309`, with the same result under LF and CRLF. The issue reports that 1A and 2A were chosen earlier, but only in agent-written text. Questions 3 and 4 fall away with 2B, question 5 with 1B and 2B together; question 6 falls away with 1B.

**1 · RH8309 · XML documentation elements must follow a prescribed order — `/** */` comments** (RH8309-001, RH8309-008)

Input:
```csharp
class C
{
    /** <remarks>R</remarks>
     * <summary>E</summary> */
    int A;

    /** <remarks>R</remarks> <summary>E</summary> */
    int B;
}
```

Before (`main`): not reported.

After, A (recommended): reported, no fix offered:
```csharp
class C
{
    /** <remarks>R</remarks>
     * {|RH8309:<summary>E</summary>|} */
    int A;

    /** <remarks>R</remarks> {|RH8309:<summary>E</summary>|} */
    int B;
}
```

After, B: not reported, as today.

After, C: reported as in A, and a fix gives:
```csharp
class C
{
    /** <summary>E</summary>
     * <remarks>R</remarks> */
    int A;

    /** <summary>E</summary> <remarks>R</remarks> */
    int B;
}
```

Why A: the order matters to the reader in both comment forms, but no layout is defined that a fix could write for `/** */`.

**2 · RH8309 · XML documentation elements must follow a prescribed order — where the fix puts a custom element** (RH8309-004, RH8309-010)

Input:
```csharp
class C
{
    /// <summary>S</summary>
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    /// <param name="b">B</param>
    /// <param name="a">A</param>
    /// <returns>R</returns>
    int M(int a, int b) => a + b;

    /// <remarks>R</remarks>
    /// <summary>S</summary>
    /// <custom>X</custom>
    int A;
}
```

Before (`main`), the fix gives:
```csharp
class C
{
    /// <summary>S</summary>
    /// <param name="b">B</param>
    /// <custom>X</custom>
    /// <param name="a">A</param>
    /// <returns>R</returns>
    /// <remarks>R</remarks>
    int M(int a, int b) => a + b;

    /// <summary>S</summary>
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int A;
}
```

After, A (recommended): the custom element moves with the element before it; several in a row stay together:
```csharp
class C
{
    /// <summary>S</summary>
    /// <param name="b">B</param>
    /// <param name="a">A</param>
    /// <returns>R</returns>
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int M(int a, int b) => a + b;

    /// <summary>S</summary>
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    int A;
}
```

After, B: the custom element keeps its position, as today.

Why A: the element it was written behind is the only hint where a custom element belongs, and it no longer splits the `<param>` elements.

**3 · RH8309 · XML documentation elements must follow a prescribed order — the fix for a custom element that opens the comment** (RH8309-010; only with 2A)

Input:
```csharp
class C
{
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    /// <summary>S</summary>
    int A;
}
```

Before (`main`), the fix gives:
```csharp
class C
{
    /// <custom>X</custom>
    /// <summary>S</summary>
    /// <remarks>R</remarks>
    int A;
}
```

After, A (recommended): the same as today; it stays at the front.

After, B: it moves with the element behind it:
```csharp
class C
{
    /// <summary>S</summary>
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    int A;
}
```

Why A: no element stands before it, so nothing carries it away from the opening of the comment.

**4 · RH8309 · XML documentation elements must follow a prescribed order — the fix for a blank line next to a custom element** (RH8309-010; only with 2A)

Input:
```csharp
class C
{
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    ///
    /// <summary>S</summary>
    int A;

    /// <remarks>R</remarks>
    ///
    /// <custom>X</custom>
    /// <summary>S</summary>
    int B;
}
```

Before (`main`), the fix gives:
```csharp
class C
{
    /// <summary>S</summary>
    /// <custom>X</custom>
    ///
    /// <remarks>R</remarks>
    int A;

    /// <summary>S</summary>
    ///
    /// <custom>X</custom>
    /// <remarks>R</remarks>
    int B;
}
```

After, A (recommended): a blank line between an element and its custom element moves with them; any other blank line stays between the same two positions:
```csharp
class C
{
    /// <summary>S</summary>
    ///
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int A;

    /// <summary>S</summary>
    /// <remarks>R</remarks>
    ///
    /// <custom>X</custom>
    int B;
}
```

After, B: every blank line keeps its line:
```csharp
class C
{
    /// <summary>S</summary>
    /// <remarks>R</remarks>
    ///
    /// <custom>X</custom>
    int A;

    /// <summary>S</summary>
    ///
    /// <remarks>R</remarks>
    /// <custom>X</custom>
    int B;
}
```

Why A: B puts a blank line between two elements that were written directly behind each other, and removes the one the author wrote.

**5 · Rule page of RH8309 · XML documentation elements must follow a prescribed order — whether it names the two cases** (no requirement; the issue asks for both on the page)

Input: the section "How to fix it" of the page.

Before (`main`):
```text
Reorder the documentation elements so they follow the canonical order shown above. The code fix performs the reordering automatically while preserving each element's content. Several elements of one kind, such as the `<param>` elements, keep the order they are written in; this rule does not check their order among themselves.
```

After, A (recommended): unchanged.

After, B: the same text, followed by:
```text
An element that is not in the list moves with the element before it. In a `/** */` comment, reorder the elements by hand.
```

Why A: rule pages describe the normal case and do not list exceptions or withheld fixes; the page already speaks of every XML documentation comment, and the general notes say that some diagnostics come without a fix.

**6 · RH8309 · XML documentation elements must follow a prescribed order — a `/** */` comment that documents nothing** (RH8309-009; only with 1A or 1C)

Input:
```csharp
using System;

class C
{
    int A
    {
        get
        {
            /** <remarks>R</remarks> <summary>E</summary> */
            return 1;
        }
    }

    [Obsolete]
    /** <remarks>R</remarks> <summary>E</summary> */
    int B;
}
```

Before (`main`): not reported. The same elements in `///` comments at these places are reported today, without a fix; that is outside this issue and planned to end with thoenissen/Reihitsu#1341.

After, A (recommended): not reported.

After, B: reported on both `<summary>` elements, no fix offered.

Why A: the compiler discards such a comment, so it is not documentation, and B would add diagnostics that are planned to disappear again.

## Internal choices

- A requirement of its own for custom elements (RH8309-010) instead of a part of RH8309-004: it has its own reason and its own boundaries. Alternative: keep it in RH8309-004, as the issue names it.
- RH8309-009 states the unreported `/** */` comments by the compiler's verdict (SHARED-COMMENT-001), not by a list of places. Alternative: leave them uncovered, as `///` comments that document nothing are; then the change could add diagnostics nobody decided.
- `///` comments that document nothing stay uncovered by RH8309-001; thoenissen/Reihitsu#1341 (open) decides them.
- The rule page is not touched, pending question 5.
- `Why:` texts and the change doc state the reasons themselves and do not cite the round 8 text as a decision, because it is agent-written.

## Follow-up candidates

_None._
