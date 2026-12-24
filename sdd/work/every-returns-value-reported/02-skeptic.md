Role: skeptic
Commit: 9e276a5
Verdict: proceed

The specs hold as drafted. One statement of the change doc is false and needs an amendment (*Findings*, 1), and the Fix All both providers use today cannot give the result the draft requires (*Findings*, 2). Neither is an output question.

How it was settled: in a throwaway worktree, both analyzers reported every element `GetDocumentingTags` returns and the RH8202 fix removed only its own element; `scripts/apply-fix.sh` and a temporary test class ran on it. The worktree is deleted; the probe is evidence for the outputs below, not a proposal.

## Premise

Real, and reachable by an analyzer run and by Fix All.

- `RH8107VoidReturnValueMustNotBeDocumentedAnalyzer` and `RH8202ValueTagMustNotBeUsedAnalyzer` both report `GetFirstDocumentingTag(...)` only. That helper reads nested elements only when no top-level one exists.
- Existing tests pin the one diagnostic: `VerifyOnlyTheFirstOfSeveralReturnsElementsIsReported` (RH8107), `VerifyValueElementOnMethodIsJudgedByItsPlace` (RH8202).
- Severity: low. Repeated fixing reaches a clean state today, and `scripts/apply-fix.sh --diagnostics-only` with the probe reported nothing for either rule on `src/` (1064 files), so the repository gains no warning.

## Mechanism and candidates

RH8107 and RH8202 pick one element of the comment by its position instead of judging each. RH8202's fix compensates by removing all of them; RH8107 has no compensation. No other rule uses `GetFirstDocumentingTag`; RH8204 and RH8106 already report each element.

### Findings

1. **The change doc's "Fix All gives, before and after, the comment without any `<value>` element" is false when elements share a line.** On this commit, `scripts/apply-fix.sh RH8202 <dir> --max-iterations 1` gives, under LF and CRLF:

   | Line | One application today | After the draft (Fix All) |
   |---|---|---|
   | `/// <value>A</value> <value>B</value>` | `/// <value>B</value>` (`not-converged`) | no line |
   | `/// <value>A</value><value>B</value>` | an empty `/// ` line | no line |

   The new output is decided: SHARED-FIX-002 (unchanged) asks for the result of the single fixes one after another, and answer 4A says that Fix All removes all. But it is a visible change that `Visible output changes` does not list and that the sentence denies. The spec author has to add it.
2. **`WellKnownFixAllProviders.BatchFixer`, which both providers return, does not meet SHARED-DOC-018 and SHARED-FIX-002 once each element has its own diagnostic** (FC-008). With the probe, Fix All in one iteration (RH8107):

   | Input | `BatchFixer` |
   |---|---|
   | elements on lines of their own | holds |
   | `<returns>A</returns> <returns>B</returns>` alone on a line (the `Run` example of SHARED-DOC-018) | fails: 2 iterations |
   | `<returns>A</returns><returns>B</returns>` alone on a line | fails: an empty `/// ` line is left |
   | a multi-line element whose last line holds the next element | fails: 2 iterations |
   | both behind `<summary>S</summary>` on one line | holds |
   | one inside another, on one line or several | holds |
   | one in `<remarks>`, one at the top level | holds |
   | both in `/** ... */` on one line | holds |

   For RH8107 this would be a new defect: today its elements are fixed one per iteration, so no two fixes meet. All of them, and the four below, pass in one iteration with the existing `DocumentOrderFixAllProvider`, which RH8204 already uses for the same reason:

   - an outer element with an inner one, and another element behind it on the line;
   - two inner elements side by side in an outer one;
   - `text <returns>A` / `</returns> <returns>B` / `</returns> tail` over three lines, which gives `/// text tail`;
   - two elements on one line that ends in CRLF.

## Breaking inputs

Classes: FC-003, FC-007, FC-008, FC-016, FC-026, FC-027, FC-031 and FC-046. Single fixes gave the specified result for every input run, LF and CRLF, identically for both rules.

| Candidate | Result with the probe | Existing test |
|---|---|---|
| Two and three top-level elements, with text and empty | each reported | RH8107: `VerifyOnlyTheFirstOfSeveralReturnsElementsIsReported` (expects one; change it). RH8202: `VerifyValueElementOnMethodIsJudgedByItsPlace`, `VerifyCodeFixRemovesTwoTopLevelValueElementsInOneApplication` (same) |
| Nested next to top-level; nested in two different elements | each reported | RH8202: `VerifyCodeFixRemovesNestedAndTopLevelValueElementsInOneApplication`, `VerifyCodeFixRemovesValueElementsNestedInDifferentElementsInOneApplication` (expect one; change them). RH8107: none found |
| Three levels of the same kind, `<returns>O <returns>M <returns>I</returns></returns></returns>` | 3 diagnostics | none found |
| A sample inside a reported element next to a real one, `<returns>O <code><returns>S</returns></code> <returns>I</returns></returns>`; `<EXAMPLE>` in upper case | outer and `I` reported, `S` not; the sample in `<EXAMPLE>` not | samples beside a top-level element are pinned; this nesting: none found |
| Closed element inside an unclosed one, and inside two unclosed ones | each reported; only the closed one has a fix | none found |
| `<returns>O <remarks><returns>I</remarks></returns>` followed by `<returns/>` | 3 diagnostics; only `<returns/>` has a fix | none found |
| Inner element closed by an end tag that differs in case, `<returns>O <returns>I</Returns></returns>` | both reported; only the outer has a fix, which removes both | none found |
| Fix of one element leaves the others: first, middle, and last of three | holds for the first of the remaining elements, applied one after another; the fix of the middle and of the last one alone was not run | none found |
| Every Fix All input of finding 2, with exactly one iteration, for both rules | see finding 2 | none found; `GetFixAllScenario` has one element per member |
| Elements in `/** */`: one line, one per line, first on the `/**` line | holds | one element: `...FromDelimitedDocumentationComment`; several: none found |
| Nesting depth (FC-046), `<value>` nested 250, 500, 1000, 2000 deep | whole command 4.3 s, 4.4 s, 4.8 s for 500 to 2000; no failure. The ancestor walk per element (`IsInsideSample`) grows with the square of the depth, but does not show at this size | none found |

The RH8202 examples in `VerifySpecificationExampleRemovesSeveralValueElementsInOneApplication` and its CRLF twin also expect one diagnostic and have to change.

Other matrices: *Parents of the handled node* and *Picking the last element* are covered by the rows above. *Both sides of a removed token*, *Trivia in a gap*, and *Documentation-comment ownership* do not apply: a fix removes text inside one documentation comment, which holds no directive and no other comment, and the comment stays where it is.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH8107, RH8202 | Must change |
| RH8202 code fix | Must change: removes its own element only |
| Fix All of RH8107 and RH8202 | Must change (finding 2) |
| RH8107 single fix | Must stay |
| RH8106 | Must stay (RH8106-003 holds for every count) |
| `DirectDocumentationSyntaxChecker` | `GetFirstDocumentingTag` loses both callers; the remarks on `GetDocumentingTags` and on RH8202's `ApplyCodeFixAsync` describe the old behavior (FC-031) |
| `Reihitsu.Core`, formatter, CLI, Playground | Not involved. No formatter phase judges these elements; both are content rules, so FC-013 and FC-014 do not apply |
| Rule pages, package README, resources | Must stay: they name the tag, not a count |
| Tests | Must change, see *Breaking inputs* |

## Refuse option

Refusing means 1B, 2B, 3B, and 4B, which the maintainer rejected. The requested change is not larger: it removes RH8202's collection of removable elements and needs no new type. Refusing only shared lines (keeping `BatchFixer`) would leave Fix All incomplete against SHARED-FIX-002, for a rare shape (RH8304 reports it), and saves nothing, because the existing Fix All provider handles it. No unsupported shape is an option: no formatter phase or guard has a special case for these elements.

## Output questions

_None._ Change 4 was not shown to the maintainer, but it is decided: 3A names an element inside another one of the same kind, and the unchanged SHARED-DOC-017 withholds a fix only for an element without an end tag of its own. Finding 1 is decided as stated there.

## Internal choices

- Fix All: `DocumentOrderFixAllProvider` for both rules, or a mechanism of their own. Recommended: the existing provider.
- RH8202-003 repeats SHARED-DOC-018's new rule ("Every other `<value>` element of the comment stays ..."), while RH8107-006 only points to it. Recommended: let RH8202-003 point to it too, so the rule is stated once.
- `GetFirstDocumentingTag`: delete it with its last caller, or keep it unused. Recommended: delete.
- Boundaries as lists: "inside `<code>` or `<example>`" is the complete list 3A names; "no end tag of its own" is stated by its cause. Nothing to restate.

## Issue goals

- "RH8107 and RH8202 are the remaining rules with the old behavior" holds for the rules that report each element they find.
- "Each input has the stated diagnostics", the specs state the count, a regression test per input, and a change doc: keep all. The issue is silent on nested elements, on the RH8202 fix, and on Fix All; 3A, 4A, and SHARED-FIX-002 decide them. No goal is dropped.

## Architecture findings

_None._

## Follow-up candidates

**RH8107 and RH8202 · an element in a second documentation comment of the same declaration.** Damages no user code: a missing diagnostic. Corpus: no declaration in `src/` has a second documentation comment (text search); `thoenissen/Scruffy` was not checked. RH8107-001 (unchanged) reads the first comment only, and RH8202-001 does not cover the shape; RH8204 reports elements in later comments too.

Input:
```csharp
public class C
{
    /// <returns>A</returns>

    /** <returns>B</returns> */
    public void Run()
    {
    }
}
```

Before (`main`): only `<returns>A</returns>` is reported; `B` is reported once `A` is removed.

After, A (recommended): both are reported.

After, B: as today.

Why A: the compiler joins both comments into one documentation, so `B` has to be removed too.
