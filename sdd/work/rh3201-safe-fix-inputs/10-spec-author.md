Role: spec author
Commit: 1e3c786
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the change decision 11 in `00-lead.md` records. I worked from decision 11, `04-spec-author.md`, finding 3 of `09-auditor.md`, the spec, the change doc, and `scripts/apply-fix.sh` on the code at 1e3c786. Repair round 1. No rule page changes.

## Changed requirements

- RH3201-008 — A comment at the start of a line keeps the line's indentation — clarified (decision 11). The trailing condition now reads "something other than whitespace follows the comment on the line the comment ends on", and the last sentence "Where nothing but whitespace follows the comment on that line". This agrees with RH3201-005 bullet 1 ("the only thing on it") and with the code's `string.IsNullOrWhiteSpace` test. The leading side still says "spaces and tabs" (decision 6), and so does the removal ("the spaces and tabs between it and what follows it").
- Change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`, *What*: "something other than spaces and tabs behind it" is now "something other than whitespace behind it". No other place in the doc repeats the condition. *Why* does not repeat it.

## Examples for the tests

RH3201-008: the code blocks are unchanged, and none of them holds whitespace other than spaces and tabs, so the reworded condition changes none of them. There is no new example to derive a test from.

## Examples checked

- The examples of RH3201-008 are unchanged and the change does not affect them. The checks in `02-spec-author.md` and `04-spec-author.md` still apply.
- To check the reworded condition, I ran `scripts/apply-fix.sh RH3201 /tmp/sa10/a` on `        /**/\f` followed by a line break and `x++;` inside a method. Both LF and CRLF came back `fixed`, and the fix removed the whole line, as RH3201-005 and the reworded last sentence say.
- `scripts/apply-fix.sh RH3201 /tmp/sa10/b` on `        /**/\f x++;` came back `fixed` under LF and CRLF, with result `        \f x++;`. RH3201-008 applies here under both the old and the new wording. See the internal note below.
- I did not rerun `scripts/test.sh --project architecture`, because no requirement ID, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

- I changed only the trailing condition, as decision 11 says. A remaining gap that this change neither introduced nor fixed: when whitespace other than spaces and tabs stands between the comment and the code behind it (`        /**/\f x++;`), the code removes only the comment and keeps `\f `. That makes the sentence "What followed the comment then starts in the column the comment started in" literally untrue for that input. The old wording had the same gap, because `\f` was already "other than spaces and tabs". It is the trailing counterpart of decision 6's undecided indentation. Recommendation: leave it unstated, as decision 6 does for the leading side. The alternative is one sentence in RH3201-008 saying that whitespace other than spaces and tabs between the comment and what follows it stays undecided.

## Follow-up candidates

_None._
