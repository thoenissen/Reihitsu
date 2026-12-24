Role: spec author
Commit: 4cd05908 (production code of the head; the spec and change-doc edits are in the commit that adds this file)
Verdict: change doc written

Repair round 2: findings 1 and 2 of `20-spec-checker.md`, decisions 16 and 17, and one more look over the output changes of the whole run. That look found two classes that were stated nowhere (`Output questions`); both are now in the change doc and the specs. No code change is needed for any of this: the head already gives every output stated.

## Changed requirements

- RH8203-004 — A part of a partial member gets the verdict of a declaration in one part — added (finding 1)
- RH8203-001 — clarified: a pointer to RH8203-004 for the comments it does not cover and for a partial constructor
- SHARED-DOC-020 — changed (finding 2): it covers every documentation comment of a part. Where a rule's own requirements leave the verdict open (XML not well-formed, another form of a tag name or `name` attribute, a malformed included file, a separator), a part is reported exactly when a declaration in one part with the same leading trivia is. This replaces the coverage paragraph and the separator paragraph. Two new examples
- RH8105-001 — clarified: the part-by-part statement is covered as far as SHARED-DOC-020 covers it, as in RH8101-001 and RH8108-001

Change doc: `Affected requirements`, `What`, three new sections under `Visible output changes` (*XML that is not well-formed*, *An element written in a form that the specs leave open*, *RH8203: the implementing part of a constructor*), `Decisions`, `Alternatives considered`. No rule page changes: the normal case is the same.

## Examples for the tests

- SHARED-DOC-020: the last two examples (XML that is not well-formed; `name` attribute and tag name in another form). Tag with SHARED-DOC-020. For decision 16, the rules it reaches are RH8101, RH8105, RH8108, RH8020 to RH8025, RH8028, and RH8029; a direct `<summary>`, `<returns>`, or `<inheritdoc/>` in the first comment counts although the XML is malformed, so the element has to be absent there, or stand in a later comment, to get a report from the summary rules and RH8105
- RH8203-004: both examples. The second one, on a constructor, has no test yet as far as the names of the tests show

### Tags for the RH8203 answer

`RH8203-004` goes on all 13 methods of `PartialMemberInheritdocTests`. The two that have tags keep them. No other tag is needed for the answer.

| Test (without the leading `Verify`) | Tags after the change |
|---|---|
| `IncludedInheritdocInFrontOfSeparatorIsNotReportedOnEitherPart` | RH8203-004 |
| `IncludedInheritdocBehindSeparatorIsReportedOnItsOwnPart` | RH8203-004 |
| `InheritdocOfFirstCommentInFrontOfSeparatorIsReportedOnItsOwnPart` | RH8203-004 |
| `InheritdocOfLaterCommentInFrontOfSeparatorIsNotReportedOnEitherPart` | RH8203-004 |
| `InheritdocBehindSeparatorIsReportedOnItsOwnPart` | RH8203-004 |
| `InheritdocOfLaterCommentNextToIncludeIsReportedOnItsOwnPart` | RH8203-001, RH8203-002, RH8203-004 |
| `InheritdocOfLastCommentInFrontOfSeparatorIsReportedOnItsOwnPart` | RH8203-001, RH8203-002, SHARED-DOC-004, RH8203-004 |
| `InheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt` | RH8203-004 |
| `FirstOfSeveralInheritdocInFirstCommentIsReportedOnEitherPart` | RH8203-004 |
| `FirstOfSeveralInheritdocInLaterCommentIsReportedOnEitherPart` | RH8203-004 |
| `InheritdocBehindOneWithCrefIsNotReportedOnEitherPart` | RH8203-004 |
| `InheritdocOfLaterCommentNextToMalformedXmlIsNotReportedOnEitherPart` | RH8203-004 |
| `InheritdocOfFirstCommentNextToMalformedXmlIsReportedOnEitherPart` | RH8203-004 |

## Examples checked

`scripts/apply-fix.sh --diagnostics-only` for RH8101, RH8108, RH8020, and RH8203, LF and CRLF, on `main` (worktree of `origin/main`, 2ad336e2) and on the head; positions compared with the marks:

- Change doc, the three new sections: the `Before` blocks equal `main`, the `After` blocks the head
- SHARED-DOC-020, the two new examples: equal the head
- RH8203-004, both examples: RH8203 equals the head. In the first one, RH8020 also reports `Close` and both parts of `Open`, because malformed XML holds no `<inheritdoc>`; the example marks RH8203 only
- `scripts/compile-fixture.sh`: all of them compile

`scripts/test.sh --project architecture`: 366 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for RH8203-004 alone; it stays until the test implementer sets the tags above.

## The output changes of the whole run

A harness outside the repository ran `main`'s and the head's analyzer on the same generated sources, with a resolver for included files. It compared, for every cell, both builds, and each part on the head with a declaration in one part carrying the same comment.

Varied:

- 148 comment shapes: complete, incomplete, empty, `/** */`, a comment behind code; elements in a later comment; `<include>` of complete, partial, malformed, missing, empty, and nested content; 7 separators (`//`, `/* */`, `////`, `#pragma`, `#region`, `#nullable`, disabled text) with the element on either side; about 30 shapes with malformed XML (bare `&`, missing or wrong end tag, duplicate attribute, unknown entity, undeclared prefix, open CDATA, first or later comment); other letter case, prefix, and namespace of a tag; other forms of the `name` attribute; one or two `<inheritdoc>`, with and without `cref`, in both orders
- 11 comments on the other part, among them none, malformed, and the same one
- method (non-private, private, `void`, override, interface implementation), property, indexer, event, field-like event with two events, constructor (four shapes)
- either part first in the file; LF and CRLF; documentation mode `Parse`, and `Diagnose` and `None` on a part of the matrix; the event with two events and a constructor with a matching base constructor under LF only

Results:

- No declaration in one part changes, and nothing changes in the mode `None`
- Only RH8020, RH8021, RH8022, RH8024, RH8028, RH8101, RH8105, RH8108, and RH8203 change; RH8023, RH8025, and RH8029 were not in the matrix (they share the path). A second run with all 353 analyzers (documentation mode `Diagnose`, a complete comment on the other part) shows no other rule
- On the head, each part equals the declaration in one part in every cell. The one exception is the defining part of a constructor, never reported (SHARED-DIAG-013)
- The rules that require an element change on the defining part only; RH8203 on both parts, and on the implementing part of a constructor

Every changed cell falls into a class that the change doc now states. Not varied: a `#line` directive, on which my harness gave unusable results (`02-skeptic.md` ran it), and members that do not compile.

## Output questions

None for the maintainer, on my reading. Two classes need the lead's record, because decision 16 and the record of batch 2 do not name them:

1. **An element in another form.** Beyond malformed XML, the defining part also changes for a tag name or `name` attribute that the specs leave open, in both directions. Example: `<param name=" value ">` on the defining part next to a complete implementing part is now reported by RH8101; `<Param name="value">` next to an incomplete one no longer is. The cause and the reason are those of decision 16, and they give one output, so I read it as the same answered pattern of 1A and 2A
2. **RH8203 on the implementing part of a constructor.** It changes like a part of a method: `<inheritdoc/>` followed by a second comment with `<inheritdoc cref="…"/>` is now reported, and one in a later comment in front of `// Note` no longer is. The batch 2 answer says "every part"; its table shows methods only. The neighbour "a partial constructor stays as it is" belongs to the questions of batch 1, on other rules. So I read the answer as covering it

Both belong in the PR as Before and After, with decision 16; the blocks are in the change doc. The other direction of decision 16 is there too: a complete defining part next to a malformed implementing part is no longer reported.

## Internal choices

- RH8203 gets a requirement of its own instead of a wider SHARED-DOC-020. That one is about rules that report a missing element; RH8203 reports a present one, has the location as part of its verdict, and no part without a comment. SHARED-DIAG-004 is about every rule on text of one part and says nothing on documentation the compiler ignores. A separate ID also lets the tests tag exactly the answer; alternative: a paragraph in RH8203-001, whose coverage limits it would contradict
- SHARED-DOC-020 states the uncovered forms by the cause, the rule's own requirements leave the verdict open, and lists forms only as examples; alternative: a list, which would have missed class 1 above
- Neither requirement decides the verdict on such a comment itself, only that a part and a declaration in one part agree

## Follow-up candidates

_None._
