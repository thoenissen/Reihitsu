Role: spec author
Commit: 5566d148 (production code as on `b670827`)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/attribute-list-in-front.md` (`Status: Draft`). The draft is written on 1A, 2A, 3A. Two output questions are left, below; neither blocks the skeptic. Question 2 changes SHARED-ATTR-031 if it is answered A.

## Changed requirements

- SHARED-ATTR-031 — The first list is also compared with the token in front of it — changed (was: lists of the file only)
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of the list — changed
- SHARED-ATTR-033 — Inside an initializer, the fix is withheld for a list behind code on its line — added (ledger updated; it is the only new ID)
- SHARED-ATTR-005, SHARED-ATTR-024 — name the token in front as well — changed
- SHARED-ATTR-026 — changed: two example outputs (the class `D` on one line, the enum) and one new example
- SHARED-ATTR-008, SHARED-ATTR-029, FMT-BREAK-027, FMT-BREAK-069 — clarified (references only)
- RH5505-001, RH5507-001, RH5509-001, RH5511-001, RH5513-001, RH5515-001, RH5517-001, RH5519-001, RH5521-001, RH5525-001, RH5527-001, RH5530-001 — changed
- RH5505-003, RH5507-003, RH5509-003, RH5511-003, RH5513-004, RH5515-003, RH5517-003, RH5519-003, RH5521-003, RH5525-003, RH5527-003, RH5530-004 — The fix gives the list a line of its own — changed, retitled
- RH5513-005, RH5527-004 — also name SHARED-ATTR-033 — changed
- Rule pages of the twelve rules: *How to fix it*, on the recommendation of question 1.

No diagnostic or code-fix text in the resources changes: the titles already say "on their own line".

## Examples for the tests

SHARED-ATTR-026, SHARED-ATTR-031, SHARED-ATTR-032, SHARED-ATTR-033, and the `-001` and fix requirements of the twelve rules.

Existing tests that assert the old output, found by running the RH55xx tests against the prototype below:

- RH5505: `NoDiagnosticForAListBehindUsingDirective`
- RH5511: `VerifySpecificationExampleOfMembersOfATypeWrittenOnOneLine`
- RH5517: `VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine`
- RH5527: `VerifyDiagnosticForReturnSpecifierOnSingleLinePropertyAccessorWithExpressionBody`, and one of RH5527 or RH5530: `VerifyDiagnosticForEveryConditionThatEndsTheExemptionOfAPropertyOnOneLine`
- RH5530: `VerifyDiagnosticAndCodeFixForSingleLineIndexerAccessorAttributeWithPropertyAttribute`, `VerifyDiagnosticAndCodeFixForSingleLineEventAccessorAttributeWithPropertyAttribute`, `VerifyFixAllPlacesListsOfBothAccessorsOfADeclarationOnOneLine`, `VerifyFixAllPlacesListsOfDeclarationsOnOneLineThatAreNoInlineAutoProperties`

RH5511's `VerifyDocumentationCommentsInTheGapStayBehindTheTokenInFrontWithoutDocumentationParsing` must keep passing: a comment the token in front owns stays behind it. It failed on the first prototype, which dropped that comment.

## Examples checked

The change is not built, so the examples were run on a **throwaway prototype** in a clone outside the repository (two base classes changed, not committed, not a proposal for the implementer), and the "before" outputs on the branch.

- `scripts/apply-fix.sh` and `--diagnostics-only` on the prototype, for all fourteen own-line rules, over every block of the fourteen rule specs and of SHARED-ATTR-001, 002, 004 to 006, 008, 009, 012, 021, 024, 026, 028, 029, 031 to 033 (141 fixtures, attribute classes added): every reported span of an own-line rule and every fix result matches the spec, LF compared; the exceptions follow.
- Not runnable, unchanged examples: the skipped `)` of SHARED-ATTR-008 and SHARED-ATTR-032 and the missing brace of SHARED-ATTR-012 (`parse-error`). The same-line examples of RH5523 and the list-shape examples of RH5514 are not own-line rules and are unchanged. SHARED-ATTR-024 was run with the newest language version only.
- `scripts/compile-fixture.sh`: 131 of the 141 compile. The other ten hold no new example: undeclared names (`Compute`, `D`), the extern alias `X` (CS0430), `A` made ambiguous by my added class, and the syntax errors above.
- Change doc: the inputs of changes 1 to 3 are the examples of SHARED-ATTR-031 and 032; changes 4 to 6 were run on the branch (before) and the prototype (after). The three shape questions' inputs were run in the first handover.
- `scripts/format.sh` on every shape in front of a list, those of question 2 included: the list starts its own line, apart from the `goto` label and the auto-property on one line, which the rules exempt.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered` for SHARED-ATTR-033, which has no test yet.

## Output questions

**1 · Rule pages of RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530 · *How to fix it***

Before (`main`), on the page of RH5505:
```text
Move the class declaration onto the line after the attribute list, leaving the attribute alone on its own line. A code fix is offered and performs that edit for you.
```

After, A (recommended):
```text
Put the attribute list on a line of its own: move the class declaration onto the line after it, and if other code stands in front of the list on its line, move the list onto the line after that code. A code fix is offered and performs these edits for you.
```

After, B: the pages stay as they are.

The other eleven pages get the same text and differ only in what moves, a complete list: the struct, enum, constructor, method (RH5513 and RH5527), property, field, event, interface, and delegate declaration, and the accessor keyword (RH5530).

Why A: it is the text you chose for RH5501 and RH5503, with "other code" in place of the directive; B would leave out half of the fix.

**2 · RH5505 · Class attributes must be on their own line, and the other own-line rules for types — behind a namespace's braces and behind a top-level statement**

The lists of elements and braces you confirmed do not name a namespace or a top-level statement in front of a type.

Input:
```csharp
namespace N { [A]
    class C
    {
    }
}

namespace M
{
} [A]
class D
{
}
```

and, in a file with top-level statements:
```csharp
int i = 0;
i++; [A]
class C
{
}
```

Before (`main`): the attribute rules report none of them.

After, A (recommended): all three are reported.
```csharp
namespace N { {|RH5505:[A]|}
    class C
    {
    }
}

namespace M
{
} {|RH5505:[A]|}
class D
{
}
```
```csharp
int i = 0;
i++; {|RH5505:[A]|}
class C
{
}
```

The code fix gives:
```csharp
namespace N {
    [A]
    class C
    {
    }
}

namespace M
{
}
[A]
class D
{
}
```
```csharp
int i = 0;
i++;
[A]
class C
{
}
```

After, B: unchanged from today; none is reported.

The answer also decides the fix for a type that shares the line as well, which is reported today:
```csharp
namespace O { {|RH5505:[A]|} class E
    {
    }
}
```
```csharp
// before, and after under B: the code fix
namespace O { [A]
    class E
    {
    }
}
```
```csharp
// after, A: the code fix
namespace O {
    [A]
    class E
    {
    }
}
```

The three places are complete, and they concern RH5505, RH5507, RH5509, RH5521, RH5525, and, for a `return:` list of a delegate, RH5527. For comparison, the brace of a type and a member in front of the list are reported, as you decided.

Why A: the list has no line of its own here either, and every place in front of a declaration then gets the same answer.

## Internal choices

- **Spec for question 2.** SHARED-ATTR-031 names only the tokens the answers name and leaves every other one unspecified. On 2A, add to its second bullet the last token of a namespace and of a top-level statement, and the opening brace of a namespace, and add the outputs to the change doc. On 2B, state the exclusion.
- **Recommendation 2A is argued, not settled.** RH5114-001 keeps a using directive behind a namespace's opening brace unreported, as a question of the brace's placement; the maintainer already decided otherwise for these rules with 2A of the first batch.
- **A separate requirement for the withheld fix inside an initializer** (SHARED-ATTR-033), because it has a reason of its own. Alternative: a paragraph in SHARED-ATTR-009.
- **SHARED-ATTR-026 also applies to the newly reported lists.** `int _x; [A]⏎int M() { return 1; } int _y;` gets `_y` on its own line, because the unchanged statement demands it for every fixed list of a member. Alternative: break only the line in front, which would need a new exception.
- **A list the maintainer's answers cover without naming it:** `return:` lists of a method, accessor, or local function (RH5527), and `default:` next to `case`, follow the same reasons.

Visible changes the three answers do not name, and what decides them; none is a question:

| Change | Decided by |
|---|---|
| a comment on the line: reported, no fix until it is moved | the maintainer's question 3 in `header-element-diagnostics.md`, and SHARED-FIX-017 |
| a documentation comment that documents the declaration: the fix is offered and moves it with the list | SHARED-FIX-007 and SHARED-FIX-017, unchanged |
| the fix is lost for a list that spans lines, shares the line of its `[` with a comment, and has its declaration behind it | the same doc, *Decisions*; rare class — PR review notes |
| the fix is lost inside an initializer | decision 2 of `00-lead.md`; rare class — PR review notes |
| the later lines of a list stay as written | the maintainer's question 4 in the same doc |
| `_y` above | SHARED-ATTR-026, unchanged statement |

Code that does not compile: an `assembly:` list on a type (CS1730) and a local function as an embedded statement (CS1023) stay unspecified.

## Follow-up candidates

- `squad/deferred/rh5517-attributed-enum-member-behind-another.md`: this change makes its *Output today* stale. `A, [X] B, C` now gives `A,` / `[X]` / `B, C`; only the question about `C` is left. Whoever maintains the register updates the entry; it does not damage user code, no corpus hit.
