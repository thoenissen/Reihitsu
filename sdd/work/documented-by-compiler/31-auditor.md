Role: auditor
Commit: c636065654bbb10bc73bd0baa59285c75dcd3329
Verdict: pass, text cleanup

## Scope

Repair delta of round 1: `git diff 9a0bdef..c636065`. Base origin/main 2803b10eb20e07e00ac6dc2ada0b1294a8b9a199, which is merged into the branch; `git ls-remote` gives the same SHA. HEAD is the audited SHA and the tree was clean. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The repair stays in the surfaces the first audit covered, so this is no full audit. It reuses the first audit's evidence for everything the diff does not touch.

I ran `scripts/apply-fix.sh` over fixtures outside the repository, each under LF and CRLF, and `scripts/lane-check.sh behavior-change` (confirmed). No repository test was run; the test results are those of 26, 27, and 30.

### Findings of 22-auditor.md

| # | Status | Evidence |
|---|---|---|
| 1 | closed | The plain input is reported twice, and no fix is offered, for RH8107 and RH8202 (run). By reading, the condition covers every other failing member: each has more than one documentation comment, one of them `/** */`. Rows 1 to 5 of `VerifyNoCodeFixNextToIgnoredOrDelimitedComment` pin them. Fix All asks the provider before each fix, so it is withheld as well |
| 2 | closed | `GetTextWithoutElements` and the simulation of the trivia left are gone. The two conditions read a count, a trivia kind, and the characters behind the element |
| 3 | closed | The group is decided once, in `PartialTypeDocumentation.Create`, with the same verdict for every part. Decision 26 accepts the time that remains; see the first hint |
| 4 | closed | SHARED-DOC-026 and SHARED-DOC-019 agree with each other, with RH8030-001, and with the code (run, see *Guard scope*) |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | low | `sdd/changes/2026-12/documentation-as-compiled.md`, header row `Affected requirements` | FC-031 (text of the change doc) | – | PR-introduced | 28 changed the first sentence of SHARED-DOC-019 ("except RH8030"), but the row does not list SHARED-DOC-019. It is the only difference: a script comparing every requirement of HEAD with `origin/main` found 019 as the one changed requirement not listed, and no listed requirement that is unchanged. 27 checked the row before 28 made this edit | Add SHARED-DOC-019 to the row |

Text only: the row is in a change doc and reaches no compiled behavior, diagnostic, or rule metadata.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Another comment (`CanRemoveElement`) | all documentation comments in the leading trivia of the declaration's first token | `GetDocumentingComments`, over the same trivia | yes. The verdict is the same for every reported element of the declaration, so the order of the fixes does not matter | holds |
| Character behind the element (`IsFollowedBySlashOrAsterisk`) | from the element's end to the end of that line, past spaces and tabs | `GetElementRemovalSpan`, which removes at most spaces and tabs behind the element, or whole lines | yes. No removal reaches past the first other character. White space of another kind is kept by both | holds |
| `*` that ends the comment | `*/` behind the element, `/** */` comments only | the lexer, where the first `*/` ends the comment | yes. `**/`, `/*/`, and `*/` in a `///` comment are withheld, as SHARED-DOC-028 states | holds |
| Group of a partial type (`IsPrivate`) | modifiers of all parts, container of the first part | the earlier check for each part with its own container | yes: all parts have the same container, and `parts` is never empty, because the asking declaration is one of them | holds |
| Unjudged union | every part, generated ones included | SHARED-DOC-026, SHARED-DOC-019, RH8030-001 | yes. With `<param>` only in the generated part, RH8035, RH8036, and RH8108 report nothing and RH8030 reports the empty summary. With `<remarks>` there, RH8035, RH8036, and RH8108 report | holds |

Shapes run for the first two rows, RH8107 and RH8202 alike:

- Withheld: every reported element of the second and third example of SHARED-DOC-028 and of entry 11 except `Resume`, and `Stop` of the first example. For RH8107 also an ignored comment above an `#if` block, `/**/` behind the element, and a delegate.
- Offered, with the expected text: the last example of SHARED-DOC-028 and `Resume` of entry 11; `*` or `/` in front of the element and `*/` behind it; an element behind a bare `*` or at the start of a line; several elements on one line; a comment behind code; and a comment in front of an attribute.
- For RH8107 only: an element between `///` and another element with a `/` behind that one. The fix leaves `///<value>B</value>/`, whose RH8202 fix is then withheld by the same condition.

No offered fix left an ordinary comment next to other documentation or ended a comment early.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether the removal fix is offered | `CanRemoveElement`, one call in each of the two providers | one owner |
| Which comments document a declaration | `DocumentingCommentUtilities`; its remaining callers are unchanged | one owner |
| Private group | `IsPurePrivateDeclaration`, called from `Create` and `MatchesAccessibilityGroup` | one owner, moved without a change of its body |
| Text an element's removal leaves | `GetElementRemovalSpan` | one owner; the second statement of finding 2 is gone |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoCodeFixNextToIgnoredOrDelimitedComment` (both rules) | no fix next to an ignored or a `/** */` comment, wherever the element stands | an action is registered for any reported element | `VerifyNoCodeFixIsOffered`, exact locations | adequate; holds the members of finding 1 |
| `VerifyCodeFixWithoutDelimitedOrIgnoredCommentBesideTheReportedOne` (both) | the fix stays offered on the other side of that condition | a withheld fix or another text | `Verify`, single fixes and Fix All | adequate |
| `VerifyNoCodeFixInFrontOfSlashOrAsterisk` (both) | no fix in front of `/` or `*` | an action is registered | `VerifyNoCodeFixIsOffered` | adequate: both characters, both comment kinds, spaces and tabs, elements over several lines |
| `VerifyCodeFixInFrontOfCommentEndNextLineOrOtherText` (both) | the fix stays offered for `*/`, a next line, and other text | a withheld fix or another text | `Verify` | adequate; the other side of the boundary (FC-003) |
| `VerifyFixAllKeepsTheAdjacentElementInFrontOfSlashOrAsterisk` (both) | Fix All removes the first element and keeps the second | the second is removed, or no longer reported | `Verify` with markup in the fixed state | adequate |
| `VerifyNoCodeFixBehindIgnoredCommentWhenADocumentationCommentWouldBeLeft` (both), `VerifyNoCodeFixWhenTheDocumentingCommentsWouldStayTheSame` (RH8107) | withheld also where the removal would be harmless | an action is registered | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifyUnionWithParameterElementInGeneratedPartIsNotJudged` | a parameter element in a generated part leaves the union unjudged | a report on `Shape` or `OtherFile`, or none on the other two | `VerifyRule` | adequate for RH8035. RH8036 and RH8108 have no such row, but share `IsUnjudgedUnion`, and both hold when run |

Every example of the spec text of 28 is in these tests or in the runs above, and code, tests, and text agree.

Check 10: every changed expected value withholds a fix for one of the two rare classes of decisions 22 and 27, which `sdd/policy.md`, *Code-fix coverage*, decides without a question. The change doc shows both classes before and after. The union test pins the output of `main`. No rule page changed in this round.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-007, FC-008, FC-009, FC-015, FC-017, FC-020, FC-031, FC-044 — checked against the repair as above; only finding 5 came of it.
- FC-004, FC-005, FC-010, FC-035 — the removal itself is unchanged; the repair only withholds it more often.
- FC-046 — the scan of all modifiers for each part is gone. By reading, `CanRemoveElement` walks the leading trivia once for each reported element, as its version before the repair did.
- FC-016 — the same hazard exists in the RH8204 fix, on `main` too; see *Follow-up candidates*.
- FC-037 — no comment-only proof is claimed.
- Every class of formatter phases, unsupported shapes, renames, converted types, and ordering moves — the repair touches none of that code.

## Architecture findings

_None._ The one of 22-auditor.md is closed: nothing predicts the text a removal leaves or how the compiler reads it.

## Hints

- By reading, most of the remaining cost of finding 3 can sit in `PartialTypeDocumentation.Get`: it reads `DeclaringSyntaxReferences`, whose length grows with the number of parts, before it looks into the cache, and an undocumented part calls `Get` several times. Looking into the cache first would leave that read to the first part. Not measured. Decision 26 covers it, and it matters only with thousands of parts.
- `scripts/apply-fix.sh` ends with `not-converged` after 10 iterations on a file with more than 10 reported elements. With `--max-iterations 40` the same fixture converges.

## Follow-up candidates

- **The RH8204 fix can turn a documentation comment into an ordinary one.** It unwraps `<placeholder>` without looking at the characters around it. Exists on `main`: the fix provider is unchanged, and by reading `main` reports the same elements. Input:

  ```csharp
  class P
  {
      /// <summary>Waits</summary>

      ///<placeholder>/ text</placeholder>

      /// <remarks>Slow</remarks>
      void Wait() { }
  }
  ```

  The fix writes `//// text`, so the summary no longer documents the method. `/**<placeholder></placeholder>*/` between two `///` comments becomes `/***/` with the same result (both run, LF and CRLF). It damages user code in this sense: the summary stays in the file but leaves the documentation. No corpus hit in `src/`, which holds no `<placeholder>` element; Scruffy was not searched. No structural cause. Outside the run, because the run neither changes this fix nor reports more elements to it.
