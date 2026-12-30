Role: spec author
Commit: 9b4beb6
Verdict: change doc written

Change doc: `sdd/changes/2026-12/comment-tail-member-fixes.md` (Draft). Spec diff: `sdd/specs/shared/code-fixes.md`, `sdd/specs/shared/attribute-targets.md`, `sdd/specs/shared/get-only-expression-bodies.md`, `sdd/specs/analyzer/RH5111.md`, `sdd/specs/requirement-ids.txt`. No rule page changes: the fix is withheld for a corner case, which `general-notes.md` covers.

## Changed requirements

- SHARED-FIX-020 — A member behind the closing line of a documentation comment that spans several lines withholds the fix of the member in front — added
- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out (*Sharing a line*) — changed: points to SHARED-FIX-020
- SHARED-ATTR-026 — The separate-line fix separates the member from the member behind it — changed: points to SHARED-FIX-020
- RH5111-005 — A comment or directive around the operator keeps the report and withholds the fix — changed: its "offered otherwise" now excepts SHARED-FIX-020 for a property declaration
- SHARED-GETONLY-008 — The fix and a member that shares its line — clarified: names SHARED-FIX-020 beside its wider condition; behavior unchanged

## Examples for the tests

SHARED-FIX-020 (six examples). The change doc's sections 1 to 3 hold one input for each affected rule.

## Today's outputs

All runs with `scripts/apply-fix.sh`, LF and CRLF, equal results. "Subject" is `<member> /** c⏎d */ int _b;`.

- The rules the intake check left open, with working fixtures: RH3205, RH3206, RH3207, RH5110, and RH5417 are offered for the subject and leave `int _b;` behind the `*/`. RH5110 needs a body on lines of its own: with `{ }` on the clause's line it offers no fix, also without any comment, as its spec states. RH3208 fixes a local function, which is no member (SHARED-FIX-007), so it is out of scope.
- Also offered for the subject: RH2001, RH3202, RH3203, RH5111 (property), RH5113, RH5401, RH5404, RH5408, RH5412 to RH5416, RH5418, RH5419, and the attribute-placement fixes RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, which the intake check did not list.
- Not offered for the subject: RH3209, RH3210, RH7101.
- Offered with the sibling on the line below the `*/`, and behind `/** c */` on one line: every rule above, RH3209, RH3210, and RH7101 included.
- Offered and out of scope, since they lay out no member: RH5107, RH5111 on a field's declarator, RH6023, RH6024, RH7105.

## Examples checked

Every block was written to its own file outside the repository, without markup. `scripts/compile-fixture.sh` compiles all ten blocks of SHARED-FIX-020 and the inputs and outputs of the change doc's sections 1 to 4 (sections 1 and 2 with `--lang-version preview`, for `union`).

- SHARED-FIX-020, first example (RH3202, RH2001, RH5412, RH5513) — compiles; each rule reports its one diagnostic; today each fix is offered, the change withholds it.
- SHARED-FIX-020, other side (RH3202) — compiles; today's result equals the output block.
- SHARED-FIX-020, RH5110 and RH5417 without a fix — compiles; reported; today offered.
- SHARED-FIX-020, closing brace and member of the list around (RH5110, then RH5417) — compiles; today's result equals the output block.
- SHARED-FIX-020, RH6024 — compiles; today's result equals the output block.
- SHARED-FIX-020, Fix All (RH5417) — compiles; the runner applies single fixes, not Fix All. Its result equals the output block except for `K`, which is fixed today and is withheld after the change.
- RH5111-005, SHARED-FIX-007, SHARED-ATTR-026, SHARED-GETONLY-008 — no example changed. A search of the specs and rule pages for a multi-line `/** */` with code behind it found no example the change makes stale.
- Change doc, sections 1 to 4 — every *before* is the runner's result, applied rule by rule.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers SHARED-FIX-020 yet. It stays red until the test implementer tags a test with that ID.

## Output questions

**1 · Member fixes · a member behind the closing line of an ordinary comment**

Answer 2A names `/** */`. An ordinary `/* */` comment withholds the fix today only where the fix changes the line the comment starts on (SHARED-FIX-017); where the fix edits another line of the member, it is offered.

Input, for RH5110 · Generic type constraints should be on their own line with proper indentation:
```csharp
class C
{
    void M<T>() where T : class
    {
    } /* c
        d */ int _b;
}
```

Before (`main`):
```csharp
class C
{
    void M<T>()
        where T : class
    {
    } /* c
        d */ int _b;
}
```

After, A (recommended): no fix offered; the diagnostic stays.

After, B: unchanged from today.

Neighbours, the same under A and B: with `/* c */ int _b;` on one line, no fix is offered, as today; with `int _b;` on the line below the `*/`, the fix is offered, as today.

Observed for the same shape today: RH2001, RH5110, RH5111 (property), RH5404, RH5408, RH5417, RH5505, RH5513, and RH5517 are offered. The other attribute-placement rules share the code of the last three and were not run on it. The case includes `/** a⏎b */ /* c⏎d */ int _b;`, where the last comment is the ordinary one. Under A, the condition is the one of answer 2A for either kind of comment.

Why A: the result is the same as in answer 2A — the member stays behind the `*/`, and the formatter refuses the file.

Touches: SHARED-FIX-020 (its last condition would cover both kinds of comment), SHARED-FIX-007.

**2 · Member fixes · the fixed member itself stands behind the closing line**

Answer 2A names the member in front of the comment as the fixed one. When the fixed member is the one behind the `*/`, most member fixes are withheld today, because the formatter refuses their code; the fixes that do not use the formatter are offered.

Input, for RH5113 · Declaration semicolon must stay on the declaration line, and RH5513 · Method attributes must be on their own line:
```csharp
using System;

class C
{
    int _a; /** c
        d */ int _p
        ;

    int _b; /** e
        f */ [Obsolete] void M() { }
}
```

Before (`main`):
```csharp
using System;

class C
{
    int _a; /** c
        d */ int _p;

    int _b; /** e
        f */ [Obsolete]
    void M() { }
}
```

After, A (recommended): no fix offered for either; the diagnostics stay.

After, B: unchanged from today.

Neighbour, the same under A and B: where the comment starts a line of its own, so that no other member shares its line, both fixes are offered, as today.

The list of affected fixes is RH5113 and the eleven attribute-placement fixes of the change doc's section 2; observed for RH5113, RH5505, RH5513, RH5515, and RH5517, the others share the code of the last four.

Why A: the two members share the same gap, whichever of them is fixed, and RH3209 and RH3210 are withheld on both sides of it already.

Touches: SHARED-FIX-020, SHARED-ATTR-032, RH5113-005 (which says the fix is offered whatever the declaration holds in front of the semicolon, and would get an exception under A).

If both questions are answered A, SHARED-FIX-020 covers the whole second paragraph of SHARED-GETONLY-008, which then becomes a reference.

## Internal choices

- The attribute-placement fixes are written as covered by answer 2A, because its second sentence takes in every fix that puts a member on lines of its own and SHARED-ATTR-026 separates the member. The intake check did not list these eleven rules, so the lead may want to name them when it confirms the change doc. The alternative is a third output question.
- A type written on one line (change doc, section 3) is written as covered: answer 2A sets no condition on the member's line. The alternative is to limit SHARED-FIX-020 to the lines on which SHARED-FIX-007 separates members.
- A new requirement instead of a further bullet of SHARED-FIX-007: it has its own reason, and SHARED-ATTR-026 needs it too.
- A closing brace, or a member of the list around, behind the comment does not withhold the fix: unchanged SHARED-FIX-007 (*The closing brace of the list*) states that they stay.

## Follow-up candidates

- Spec text only, no visible output: SHARED-ATTR-026 holds its documentation-comment example twice, and the text behind the second one points to an example with `/* c */` and `/* d */` that is no longer there.
