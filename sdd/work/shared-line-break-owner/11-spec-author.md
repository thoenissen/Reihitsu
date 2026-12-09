Role: spec author
Commit: 83f6e40
Verdict: text written

Repair round 1, worklist item A2 (auditor finding #2). The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond naming the finding; the wording below is my own derivation from SHARED-FIX-007 and RH5110-006 as they stand.

## Changed requirements
RH5110-006 — A declaration directly behind comment text or its own label on its line is not reported — clarified (the *Why* paragraph only; the normative text, the lists, and the examples are unchanged).

The sentence "the fix, which formats the declaration alone, keeps it behind the comment on that line in every case" is replaced by the cells where it still holds:
- the first token owns the comment (a documentation comment where the document is parsed with documentation comments, which SHARED-FIX-007 *A comment in the gap* moves with the declaration);
- the comment starts the line;
- the token in front owns the comment, but the declaration is not a member, that token ends no other member of its list, or the line does not begin with a member (such as a line that begins with the tail of a multi-line comment).

The remaining cell — the token in front owns the comment and ends another member of the list, on a line that begins with a member, as in the requirement's own unreported `int _b; /* e */ void P<U>()` — is now named: the fix would separate it (SHARED-FIX-007), and it stays unreported because the check, which reads only whether comment text stands directly in front, does not tell it apart. The following sentence on what the check reads now carries that reason, so it is not stated twice.

## Examples for the tests
_None._ No example or requirement changed.

## Examples checked
_None run._ No example was added or changed; the cell named in the text is the existing unreported example of RH5110-006, already covered by the run's tests.

## Output questions
_None._

## Internal choices
- Name the remaining cell and keep it unreported, rather than leave the sentence restricted without naming it. Alternative: narrow the exception to report the cell — a visible change, left to the auditor's follow-up candidate in `10-auditor.md`.

## Follow-up candidates
_None new._ The auditor's candidate (report the remaining cell under RH5110-006) stands.
