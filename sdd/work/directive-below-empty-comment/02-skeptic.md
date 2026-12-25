Role: skeptic
Commit: 22ffe7532593761f5652ea8d33146aa1510fe814
Verdict: proceed — the bug is real and wider than the issue; RH3201-010 needs an amendment before tests are written

## Premise
Real. Caller: the RH3201 code fix and its Fix All, in `ApplyCodeFixAsync`; no guard in `RegisterCodeFixesCoreAsync` looks at directives. `KeepsTheTokensApart` compares tokens only (`RewriteParseUtilities.ParsesAsWritten` states that trivia is not compared), and `DetachesDocumentationComment` looks at documentation only.

`scripts/apply-fix.sh RH3201` on the issue's input: `invalid-result` under LF and CRLF, with `//` and with `/* */`. The issue's error text is right: the results I compiled give CS1040. No regression is claimed.

The issue's cause ("an ordinary `/* */` comment stands in front of a `///` comment") is only one of two ways to the same error. The second way needs neither a `/* */` nor a `///` comment:

```csharp
class C
{
    void M(int a)
    {
        a++; /** */ #pragma warning disable CS0618
        a--;
    }
}
```

compiles. RH3201 reports `/** */` and offers the fix; the result `a++; #pragma warning disable CS0618` gives `error CS1040` (`apply-fix.sh`: `invalid-result`, LF and CRLF).

`thoenissen/Scruffy` is not in this sandbox, so the issue's statement about it is not checked; a line-based search of `src/` found neither shape.

## Mechanism and candidates
Sentence: the fix removes a comment that is what makes the compiler accept a directive behind it in the same leading trivia, so the directive is no longer the first thing on its line for the compiler (CS1040).

What the runs show about when the compiler accepts a directive: a line break that is trivia of its own starts the acceptance; a `//` or `/* */` comment (one starting with `/***` included) ends it; a `///` or `/** */` comment does not change it, and a line break inside one does not start it. A `/** */` or `///` comment behind code starts the leading trivia of the next token, and there the acceptance starts as well. A comment therefore carries it in two ways:

- **W1, its line goes with it:** the line break behind the comment restored the acceptance, and the fix removes the comment with its line.
- **W2, it separates code from the directive on one line:** the comment is the `/** */` comment behind code with which the next token's leading trivia starts, and the fix removes only the comment.

Dispatch: the three branches of `removalSpan` in `ApplyCodeFixAsync` (whole lines; comment at the start of a line with something behind it; comment behind code or another comment). W1 uses the first branch, W2 the third. In the second branch no failing member was found: the line break behind the comment stays.

## Breaking inputs
Classes: FC-002, FC-003, FC-005, FC-007, FC-008, FC-015, FC-020, FC-021, FC-044, FC-046, FC-017 (LF only).

Everything was run with `scripts/compile-fixture.sh` (every input below compiles) and `scripts/apply-fix.sh RH3201` under LF and CRLF, with the same status in both. "Fails" means `invalid-result` today. Unless a row says otherwise, `P` is `#pragma warning disable CS0618` on a line of its own, the shape stands between `a++;` and `a--;` in a method (rows marked F: in front of a field instead, with CS0169), and `B` is a blank line and the line `/* b */ /// c`. `⏎` is a line break. No existing test pins a failing row; `RH3201EmptyLineBetweenCommentsTests` pins only the offered fix between ordinary comments and a directive (rows "Pragma below", "Pragma above", "Conditional group with disabled text below").

W1 — axes: the comments in front, the removed comment, what stands between the removal and the directive, the directive, the place.

| Input | Today | Expected |
|---|---|---|
| `B`, `//` or `/* */`, `P` | fails | withheld |
| `B`, `/** */` on one line or on two, `P` | fails | withheld |
| `/* b⏎*/ /// c`, `//`, `P` (F) | fails | withheld |
| `/*** x ***/ /// c`, `//`, `P` (F) | fails | withheld |
| `/* b */ /** x */ /// c`, `//`, `P` (F) | fails | withheld |
| `/* b */ ///` (empty), `//`, `P` (F) | fails | withheld |
| `/* b */ /// c⏎/* */ /// d`, `//`, `P` (F) | fails | withheld for `//` |
| `a++; /** a */ /* b */ /// c`, `//`, `P` | fails | withheld |
| `B`, `//`, `/** d */ #pragma warning disable CS0618` on one line | fails | withheld |
| `B`, `//`, `/** d⏎*/ #pragma warning disable CS0618` | fails | withheld |
| `B`, `//`, `/** */ #pragma warning disable CS0618` on one line | fails | `//` withheld, `/** */` offered |
| `B`, `/* */ /* */` or `/* */ //` or `/*⏎*/ //` (F) or `/** */ //` on one line, `P` | fails | each offered; Fix All leaves the last one |
| `B`, `//`, `/* */`, `//` on three lines, `P` (F) | fails | each offered; Fix All leaves the last one |
| `B`, `//`, `///`, `P` | fails after two iterations | `///` (the only one reported) offered; `//` is then reported and withheld |
| `/* */ /// c`, `//`, `P` | both removed, compiles | `/* */` offered, `//` withheld on this code; Fix All leaves `//`, whose fix is then offered (SHARED-FIX-002) |
| `a++; /** */ /* b */ /// c`, `//`, `P` | both removed, compiles | as the row above |
| `a++; /* b */ /// c`, `//`, `P` | offered, compiles | offered |
| `/** x */ /// c`, `//`, `P` (F) | offered, compiles | offered |
| `/* b */ /** x */`, `//`, `P` (line break outside the comments) (F) | offered, compiles | offered |
| `B`, a blank line, `//`, `/** d */ #pragma warning disable CS0618` | offered, compiles | offered |
| `B`, `/* */ // d`, `P` (F) | offered, compiles | offered |

Places and directives that fail alike for `B`, `//`: in front of the first token, at the end of the file with and without a last line break, inside an expression (`a +`), before `#else` of an active branch, before `#if` in an enum body, before `#region`; with the Unicode line separator as line break.

W2 — axes: the code in front, the comments beside the reported one, the directive, the comment's form.

| Input | Today | Expected |
|---|---|---|
| `a++; /** */ #pragma warning disable CS0618` | fails | withheld |
| `a++; /**⏎*/ #pragma warning disable CS0618` | fails | withheld |
| `a++;/** */#pragma warning disable CS0618` (nothing between) | fails | withheld |
| the same with `#region r`, `#nullable disable`; `#endif` of an active `#if !NEVER` (also CS1027); `} /** */ #endregion` at the end of the file (also CS1038) | fails | withheld |
| `a++; {⏎} /** */ #pragma …`; `return M(a, /** */ #pragma …⏎b);`; `int _a; /** */ #pragma …` in front of the type's `}` | fails | withheld |
| `a++; /* c */ /** */ #pragma warning disable CS0618` | fails | withheld |
| `a++; /** */ /** */ #pragma warning disable CS0618` | fails | each offered; Fix All leaves the last one |
| `a++; /** */ #if NEVER⏎a--;⏎#endif` | no fix offered | no fix offered |
| `a++; /** x */ /** */ #pragma …`; `a++; /** */ /** x */ #pragma …` | offered, compiles | offered |
| `a++; /* */ /** x */ #pragma …` | offered, compiles | offered |
| `/** */ #pragma …` on a line without code | offered, compiles | offered |
| `a++; /** */⏎P`; `a++; ///⏎P`; `a++; /** */ /// c⏎P` | offered, compiles | offered |

An empty `///` comment as the removed one has no failing member: no line break of its own goes with it.

"Trivia in a gap" is covered by the rows above. "Cost on the analyzer path" applies if the guard parses per diagnostic: registration runs once per diagnostic, and Fix All registers each fix again. `RH3201CommentsMustContainTextAnalysisCostTests` measures the analyzer only, not the fix. Candidate: many empty comments with directives in one document, Fix All, growth compared with today's.

## Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH3201 | must stay |
| Code fix RH3201, Fix All | must change (guard); `DocumentOrderFixAllProvider` must stay, it decides each guard on the changed code already |
| `Reihitsu.Core` | not required; `IsBlankLineRequiredForDirective` must stay for its present callers |
| Formatter | not involved: it removes no comment; its output for six failing shapes compiles |
| Spec RH3201 | must change again (below) |
| Rule page | must stay (`general-notes.md` covers a diagnostic without a fix) |
| Tests | must change |

**RH3201-010 is stated as a list, and the list is incomplete and in two places wrong** (question 12). Its first paragraph gives the cause and decides every row above. The next two do not match it:

- The second paragraph ("The compiler rejects the directive when …") gives one shape. It leaves out W2, and W1 with a `/** */` comment on the directive's line.
- The third paragraph says the fix stays offered "when the `/* */` comment follows code on its line". `a++; /** a */ /* b */ /// c` with `//` and a `#pragma` below fails.
- The third paragraph says so also "when a line break outside a `///` comment still stands between". A line break inside a `/** */` comment is one, and `B`, `//`, `/** d⏎*/ #pragma …` fails.
- Its rule for several empty comments names only those between a `///` comment and the directive; `a++; /** */ /** */ #pragma …` behaves the same without one.
- RH3201-005 ("unless RH3201-006 or RH3201-009 withholds it") and RH3201-007 ("RH3201-006 and RH3201-009 decide whether the fix is offered") name the withholding requirements. `a++;/** */#pragma …` is such an input, so both must name RH3201-010.

The cause in the terms the compiler decides by is under *Mechanism and candidates*. All outputs follow from SHARED-FIX-003, so the restatement puts nothing visible in question.

## Refuse option
The change already is the refuse option: the fix is withheld for a rare class. Three ways to state it:

- **Read the parser's answer:** withhold when the code without the comment has a CS1040 the code did not have. Covers W1 and W2 in one check, needs no list of shapes and no new type (FC-044). The provider already asks the parser about the tokens for each diagnostic; that check does not see directives.
- **Reuse `IsBlankLineRequiredForDirective` (SHARED-BLANK-011):** covers W1's shapes only when the removed line directly follows the `///` comment, misses W2 completely, and withholds fixes that compile today (01, *Internal choices*). Not sufficient alone.
- **Withhold for every reported comment with a directive behind it in the same leading trivia:** cheapest, but would refuse the plain `//` above a `#pragma` or `#region`, which people write and which existing tests pin as fixed. Not acceptable.

Unsupported shape:
- `/* b */ /// c` with a blank line and a directive below: the maintainer has already answered no (`squad/notes/2026-12-25-rh8302-directive-below-comment.md`), so it is not raised again.
- A `/** */` comment between code and a directive on one line: not declarable. RH3201's fix edits text and formats no node, so SHARED-FIX-010 would not replace its guard, and I found no special case the declaration would delete.

## Output questions
_None._ Every changed output is demanded by SHARED-FIX-003 and SHARED-FIX-002.

## Internal choices
- Parser's answer against a trivia check: recommend the parser's answer. A trivia check has to replay the acceptance rule above, which is where the issue, the helper, and the draft each missed members. A cheap pre-check, that a directive stands behind the comment at all, may bound its cost.
- Several empty comments, each withheld only when its own removal breaks the directive (decision 3): confirmed for W2 as well.
- Compare errors with the code before the fix, not with zero: an input that already holds another CS1040 is not compiling code, and SHARED-FIX-003 speaks of an error the code did not have.

## Issue goals
- "The fix is not offered for this input … under LF and CRLF", "a regression test", "still offered where the result compiles", "the spec records it": keep.
- Widen the first goal to the whole class (W1 and W2). Fixing only the `/* */ ///` shape would leave the same error in the same fix. This changes visible output only where SHARED-FIX-003 demands it.
- The pointer to `IsBlankLineRequiredForDirective` is a prescribed solution: drop it.
- Severity: right for the class (code stops compiling), but every member is a rare shape.

## Architecture findings
_None._ The guard is missing, not duplicated. Copying the acceptance rule into the provider would create a second statement beside SHARED-BLANK-011 (FC-015).

## Follow-up candidates
- **RH5104: the fix is offered where moving a comment leaves a directive behind code.** Same mechanism as W2 in another fix. `scripts/apply-fix.sh RH5104` on

  ```csharp
  class C
  {
      void M(int a)
      {
          a++; /** x */ #pragma warning disable CS0618
          a--;
      }
  }
  ```

  gives `invalid-result` under LF and CRLF:

  ```csharp
          /** x */
          a++; #pragma warning disable CS0618
  ```

  `#if`, `#endif`, `#region`, `#endregion`, and `#nullable` in its place fail alike, and so does an empty `/** */`. SHARED-FIX-003 demands the withheld fix, so it carries no output question; RH5104-007 covers only a directive in front of the comment. Damages user code: yes, the result does not compile. Corpus: no hit in `src/`; Scruffy not checked. It is another component, so it is not an adjacent fix. A search of the tracker for `CS1040` and for `RH5104 directive` found no issue about it.
- The same fixtures through RH5020, RH5023, RH5024, RH5031, RH5032, RH5103, RH6025, RH7303, RH7310, RH8303, and RH8401: no `invalid-result`.
