Role: issue manager
Commit: 828f709
Verdict: filed

## Issues
| Candidate | Outcome | Issue | Labels | Parent |
|---|---|---|---|---|
| Extend the comment-spacing rule with the maintainer's two exceptions (answers 3 to 5) | extended (body edited; `agent-filed`) | thoenissen/Reihitsu#1160 | unchanged: `enhancement`, `analyzer`, `agent-filed`; milestone 1.10.0 unchanged | none named |

The `register` candidate was not handled (not the issue manager's).

## What changed in #1160

- New section `Exceptions`: a comment directly behind `(`, and a `,` directly behind a comment. Further exceptions (`[`, type-argument `<`, `)`, `;`) are marked open, for the change doc to ask. The maintainer's three error-free examples are quoted.
- Examples changed by the rule: `M(/* c */ 1)` -> `M( /* c */ 1)` is removed from the reported inputs, and `M(/* c */ 1)` is now listed as not reported. `M( /* c */ 1)` stays not reported. `class G :/* c */ B { }`, `int x = 1;// c`, and `a/* c */+ b` are unchanged.
- "Done when": "reports every input above and its fix corrects each" now covers the changed list; "not-reported inputs stay unreported" now includes the two exceptions, left as written by fix and formatter; added that the maintainer has decided about further exceptions.
- Scope and code-fix text: both now except the two cases.
- Added a note on the open pull request thoenissen/Reihitsu#2445 (formatter writes `M(/* c */ a)`; also behind `[` and `<`, where the exceptions are open). Taken from its description and the task, not run here.

## Read by the issue manager, not stated by the maintainer

- Each exception covers one side of the comment only; the other side stays reported.
- Three reported examples added that follow from the issue's scope: `M(/* c */1)`, `M(a/* c */, b)`, `M(a,/* c */b)`. No output was observed by running code; they are expected outputs of a rule not built yet.
