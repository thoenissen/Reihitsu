# Lead — rh2005-required-field

- **Issue:** thoenissen/Reihitsu#2577 (`agent-filed`: its goals are proposals)
- **Slug:** `rh2005-required-field`
- **Branch:** `claude/issue-2577-rh2005-required-field`; **PR:** #2581 (draft)
- **Base at the claim:** `80f77a3d0`
- **Intake check:** the goal does not hold yet. `scripts/apply-fix.sh RH2005` on the issue's input reports `invalid-result` under LF and CRLF, with the result `private required int Y;`.
- **Lane:** bug-fix. A reported observed-versus-expected difference; SHARED-FIX-003, unchanged, already demands that the fix is withheld when its result has a new compile error.
- **Roles:** skeptic, spec author (clarification, decision 3), test implementer, implementer, cleaner, spec checker, auditor, validator.  Issue manager only when a follow-up candidate is marked `issue`.
- **Maintainer's clarifications:** none. The one issue comment carries the agent footer; it places the issue in 1.12.0 as a run of its own.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Which `required` fields lose the fix? | Every one, whatever the accessibility of the containing type | `private required` reports CS9032 in every containing type compiled (`01-skeptic.md`, *Premise*) | SHARED-FIX-003, unchanged, demands it | pending |
| 2 | Skeptic | How is a `required` that an `#if` excludes recognized? | Option A of `01-skeptic.md`, *Internal choices* 1: disabled text in the gaps of the declaration's modifiers that holds the word `required` withholds the fix; the rare safe shapes it also refuses are accepted | One cheap check on the cause, for every position | SHARED-FIX-003 holds in every build configuration; the safe shapes refused with it are a rare input class | pending |
| 3 | Skeptic | Is the spec clarified? | Yes, in `sdd/specs/analyzer/RH2005.md`; the spec author joins the run | The class left to manual correction is recorded in the rule's spec (`sdd/policy.md`, *Code-fix coverage*), and RH2005-005 reads as if it decided the directive line in front of the first modifier alone | No demanded output changes | pending |
| 4 | Skeptic | Is the named attribute argument (CS0617) taken in as an adjacent fix? | No, a follow-up issue | Another mechanism with semantic cases of its own, among them derived attributes and excluded code; not a few lines | Nothing changes in this run | – |
| 5 | Spec author | Which excluded `required` counts (replaces decision 2)? | Every one in code that a directive excludes between the first and the last token of the declaration of the containing type that holds the field (that part alone for a `partial` type, the innermost type for a nested one), outside comments and literals. No condition on which `#if` block reaches the field | Decision 2 missed four shapes, and the block rule of `02-spec-author.md` still leaves one whose fix does not compile, a safety-rail defect. This check is on the cause, needs no model of `#if` blocks, and covers all of them | The demanded outputs follow from SHARED-FIX-003. The harmless fields refused with them, a reportable public field in a type that also holds a conditionally `required` member, are a rare input class; the PR names it | pending |
| 6 | Spec author, amendment | Which `required` outside the analyzed declaration counts (replaces decision 5)? | In the file that holds the field: (a) the whole word `required` anywhere in code a conditional directive excludes, comments and literals included; (b) an active `required` modifier of another member that has a conditional directive between its first and its last token. Nothing else, and no boundary at a type | Decision 5 left two shapes whose fix does not compile, and a comment opened in one excluded piece and closed in the next. For another build to make the field `required`, the word is either excluded here (a), or active here on a member that build cuts short, which takes a directive inside that member (b). Both are cheap checks and need no model of blocks, types, or comments | The demanded outputs follow from SHARED-FIX-003. The harmless fields refused with them, a reportable public field in a file that holds such a `required`, are a rare input class; the PR names it | pending |
| 7 | Spec author, second amendment | What about an active `required` that is a name here and a modifier in another build (amends decision 6 (b))? | (b) becomes: an active token written `required`, modifier or name, anywhere in a file that holds a conditional directive anywhere. `@required` is a different token text and does not count. (a) stays | One condition for the modifier and every name position (`03-spec-author.md`, uncovered shape 1), simpler than the directive-inside-the-member test. A file without a conditional directive has one build, so an active `required` there withholds nothing | As decision 6: the refused harmless fields are a rare input class; the PR names it | pending |
| 8 | Spec author, second amendment | What about the uncovered shapes 2 and 3 of `03-spec-author.md` (an excluded `/*` or `@"` hides the word's surroundings)? | Left as they are, no follow-up | SHARED-FIX-012 records a string or comment that only an excluded branch opens as a decided gap, for every fix | The output does not change | – |
| 9 | Implementer | Is `VerifyFixAllSkipsTheRequiredField` wrong? | Yes, in how it verifies: the raw-text loop of its helper applies the fix of the first diagnostic and cannot pass a withheld one in the middle. Its input and its expected output stay. An active interpolated string text `required` next to a conditional directive gets a test too | `05-implementer.md`, *Open*; `scripts/apply-fix.sh` gives the expected text | The expected output is RH2005-006's example and does not change | pending |
| 10 | Validator | How does the default set run? | Every project of the default set after one Release build, in two lanes at the same time through `scripts/test.sh --no-build --project <name>`, instead of one serial run | The session was told to split long test runs into independent parts; the cost tests, which need an idle machine, are not in the default set. Departs from `squad/roles/validator.md`, *Run* ("never split it") | The same tests run | – |

## Follow-up candidates

1. `issue` (damages user code: the fix result does not compile, CS0617) — RH2005 offers the fix for a field that its own attribute class names as an attribute argument. `01-skeptic.md`, *Follow-up candidates* 1.
2. `register` (compiles, alters no user code, no corpus hit) — RH2005's fix on a base record's field lets a derived record's positional parameter of the same name declare a property, which changes its run-time behavior. `01-skeptic.md`, *Follow-up candidates* 2.

## State

- Audited SHA: `8b86eadbdfcdde8c89d80769b6e5ed51b4cff9c2` (full audit, pass, text cleanup)
- Open worklist: the PR states why there is no change doc and names the refused rare class
- Last step finished: spec author, `b62fd7366` (finding 1), `TEXT-ONLY PROOF: PASS` against the audited SHA
- Next step: validator and issue manager (both running), then publish
