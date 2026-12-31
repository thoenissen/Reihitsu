Role: spec checker
Commit: 7c0003e4
Verdict: consistent

Check after the findings of `17-spec-checker.md` were repaired. The prompt carried no intended fix or hoped-for verdict. Diff checked against `origin/main`, the repair against `2001bae1`, `sdd/work/` excluded. The tests for the two new examples of FMT-BLANK-026 (`24-test-implementer.md`, in progress during this check) are not judged.

## Findings
_None._

The three findings of `17-spec-checker.md` are repaired: SHARED-HEADER-006 states decision 14; the change doc and the *Why* name the blank lines that are withheld; FMT-BLANK-011 and FMT-BLANK-026 allow the missing blank line above a comment and except the gap between two using directives.

## Checked
1. Change doc: ok. `Accepted`; visible output change 15 and the decision "A gap with text the parser skips is left as written" agree with FMT-BLANK-026. No maintainer answer for change 15, as in `17` (rare input class left as written).
2. Specs match the diff: ok. Run with `scripts/format.sh` on comments next to skipped text: between an extern alias and a using directive, between a using directive and a file attribute list, in front of the first using directive, and between two fields, no blank line; between two using directives, one. SHARED-HEADER-006's new sentence: a disposable program found no next-element error on the token behind the gap that would silence a rule for a using directive, extern alias, or attribute list.
3. IDs: ok. The repair adds and removes none.
4. Code owners: ok. The repair adds and renames no type.
5. User documentation: ok. No rule page changed by the repair, and none states anything about skipped text.
6. Open questions: ok. None open in `18` to `22`; their follow-up candidates are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. The tests added since `2001bae1` carry the requirements of the table in `19`.
9. Left behind: ok. `sdd/work/` holds this run's folder only.

Also run: `scripts/lane-check.sh behavior-change` (confirmed).

## Note, not a finding

Change doc, visible output change 15: the sentence "Between two using directives, the output does not change:" introduces, with its colon, an example of the gap behind the using block. The example is right for the sentence before it.

## Follow-up candidates

- FMT-BLANK-011 between two enum members: `enum E { A,` / `#pragma foo` / `)` / `// c` / `B }` gets no blank line above `// c` (run). The repair's check does not reach this gap (`EnumMemberDeclarationSyntax` is excluded, read). No code damaged; no corpus hit known. Mark: `register`, with the statement-gap entry of `18-spec-author.md`.
