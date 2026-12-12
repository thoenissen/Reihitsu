Role: spec author
Commit: e6069cc
Verdict: spec written

Worked from `00-lead.md` (*Maintainer answers*, batch 2 Q1 A and Q2 A; *Decisions taken* rows 3–5) and `03-skeptic.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the maintainer's recorded answers. Change doc `sdd/changes/2026-12/chained-members-fix-order.md` is now `Status: Accepted`. Rule pages are left alone, as in `02-spec-author.md`: none states the shared-line condition, and what is reported and how to fix it in the normal case does not change.

## Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed (this pass: one example added, the other side of the comment-tail boundary: the token behind the tail is `P`'s `=>`, so the chain is followed back to `_a`'s line and `Q` is separated in column 4). The normative text is unchanged in this pass; "a line's first token" keeps the reaching-in token wording (internal choice 4).
- SHARED-EMPTY-011 — No fix where the declaration's chain starts on a line that does not begin with a member — changed (this pass: the restated definitions of the chain's line and of "begins with a member" removed; it now refers to SHARED-FIX-007 for both; the `Why:` records the maintainer's decision; one example added, E1 of `03-skeptic.md`, where the chain's line `int _a` (column 8) and the declaration's own line `2); class A` differ, so a change that reaches only one of the two column reads fails it).
- SHARED-FIX-002 — Fix All corrects everything in one application — clarified: the `Why:` no longer claims order independence in general; it states the document-order result and that SHARED-FIX-007 makes every order give it only where the chain starts on a line that begins with a member.
- RH5110-006 — clarified: the two stale `Why:` phrases now read "the line where the declaration's chain starts does not begin with a member, such as a line that begins with the tail of a multi-line comment in front of the declaration" and "the line where the declaration's chain starts begins with a member, such as `int _b; /* e */ void P<U>()`, or `int _a = 1` followed by a line `+ 2; /* e */ void P<U>()` …". No normative change.
- Unchanged from `02-spec-author.md`: SHARED-EMPTY-006, RH3202-002, RH5417-003, SHARED-GETONLY-008, FMT-STRUCT-018.

No requirement ID added or retired; `requirement-ids.txt`, `Uses` rows, and code owners unchanged.

Change doc, this pass:
- `Status: Accepted`; *Affected requirements* names SHARED-FIX-002 among the wording-only ones.
- *Decisions*: the empty-type decision (batch 2 Q1, A) replaces the pending text; new decisions for the comment tail (batch 2 Q2, A) and for the answered pattern of decision 3 (the other shapes follow answer 1B's reason).
- *Visible output changes*: new item 4 holds W2 (statement of a sibling's body) and W3 (verbatim string's closing line in column 0), for RH3202 and RH5417 alike; the old items 4 and 5 become 5 and 6; new item 7 is the other side of question 2, which changes output and so is listed, not put under *Unchanged*.
- *Alternatives considered*: the two batch 2 alternatives recorded as rejected by the maintainer.
- *What*, list of affected fixes: already matched decision 5 (RH2001 and RH5404 in, RH3208 and RH5505 onward out); this pass adds a sentence that says why RH3208 is not affected (a local function is no member). Nothing else to correct.

## Examples for the tests

SHARED-FIX-007 (the five examples of `02-spec-author.md` plus the comment-tail other side), SHARED-EMPTY-011 (the sibling's-brace example, the new wrapped-initializer example E1, and the namespace-header side), RH3202-002 and RH5417-003 (wrapped initializer). Change doc item 4 (W2, W3) gives the new expected outputs of the six existing tests `03-skeptic.md` marks as *flips*; item 7 is the same input as the new SHARED-FIX-007 example.

## Examples checked

All under `/tmp/sa4/`; `scripts/apply-fix.sh` ran LF and CRLF, which agreed in every case. "Simulated" means the line break that the change writes was put into the input by hand and the fix applied with `apply-fix.sh`.

- SHARED-FIX-007, comment tail, other side: today `apply-fix.sh RH3202 /tmp/sa4/tail2` = the change doc's item 7 *before*; simulated (`tail2sim`, `Q` moved to its own line in column 4) = the example output. Input and output compile.
- SHARED-EMPTY-011, E1: today `apply-fix.sh RH5412 /tmp/sa4/e1` = `no-fix-offered`; simulated (`e1sim`, `class A` moved to column 8) = the example output (`class A; // note` and `class E;` in column 8). Input and output compile.
- Change doc item 4, W2 and W3: today `apply-fix.sh RH3202 /tmp/sa4/w` = the *before* blocks (identical to the existing tests' expected outputs); simulated (`wsim`) = the *after* blocks. Inputs and outputs compile.
- `scripts/compile-fixture.sh /tmp/sa4/outs` and `/tmp/sa4/wout`: 8 of 8 compile.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._

## Internal choices

- Decision 4 of `00-lead.md`, internal choices 1–4 of `03-skeptic.md`, taken as recommended: (1) SHARED-EMPTY-011 refers to SHARED-FIX-007 instead of restating it; (2) RH5110-006 `Why:` reworded; (3) SHARED-FIX-002 `Why:` narrowed; (4) the spec keeps "the token that reaches into the line" as a line's first token. Choice 4 leaves the normative text alone; that `GetLineStartToken` takes the token behind and gives the same output belongs in a test name, as the skeptic recommends, not in the spec.
- E1 of `03-skeptic.md` added as a SHARED-EMPTY-011 example (not only a test cell), so the spec itself carries an input where the two column reads disagree; alternative: leave it to the test implementer.
- The other side of question 2 listed as visible output change 7, because its output changes; alternative: only in the spec. Placing it under *Unchanged* would have been wrong.
- O3 (RH5113 chained semicolons) is left open for the test implementer, as `00-lead.md` states; the change doc's claim "every order gives the result of Fix All" is unchanged. If O3 shows another result for RH5113, SHARED-FIX-002's and SHARED-FIX-007's `Why:` and the change doc's *Why* need narrowing.

## Follow-up candidates

_None._
