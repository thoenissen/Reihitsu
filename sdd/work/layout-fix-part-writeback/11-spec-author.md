Role: spec author
Commit: 36221ec6
Verdict: spec written

Decision 19 (00-lead.md): the parts of the layout-only mode are worded as runs of whole tokens, not as nodes. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decision 19, which I carried out.

## Changed requirements

- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. The normative sentence now says the parts are runs of whole tokens inside the target, each from its first through its last token with every token between, no two sharing a token; a part may be one node (an argument, a statement, a member) or a run that is no single node (the RH5303 head, `new` through the token in front of the initializer's opening brace). The *Why* states the reason (RH5303-005). No output changes; no example changed.
- SHARED-FIX-013 — unchanged: it never calls a part a node; it speaks of "the construct and its parts" and defers to FMT-PIPE-035.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, *The construct and its parts for each rule*: "the subtrees whose layout the rule does not check" became "the runs of tokens …", with the RH5303 head as the case that is no single node.

## Examples for the tests

_None._ The change is wording; no example and no visible output changed.

## Examples checked

_None run._ No example was added or changed; per the prompt I neither built nor ran tests. No requirement-ID reference, `Uses` row, or code owner was added or removed.

## Output questions

_None._

## Internal choices

- The spec names no API type (`TextSpan`): it states the part as a run of whole tokens, which is what `KeptParts.Mark` takes from each span (the tokens whose spans lie inside it). Alternative: name `TextSpan` in the requirement — rejected, it is an implementation detail.
- Overlap is stated as "no two of which share a token" instead of the former "none of which lies inside another", which only fit nodes.

## Follow-up candidates

_None._
