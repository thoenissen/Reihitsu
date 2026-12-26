Role: spec author
Commit: 3ffa80137f030392c8fa3d07b0d49f0d5502d86c
Verdict: spec written

## Changed requirements

- RH5104-011 — The fix is withheld when a directive would end up behind code on its line — added (clarification: it records what the unchanged SHARED-FIX-003 already demands; no change doc)
- RH5104-004 — its list of the requirements that withhold the fix names RH5104-011 — clarified

No other spec, shared text, code owner, or `Uses` row changed. The rule page `documentation/rules/RH5104.md` is unchanged: a withheld fix does not change it.

## Examples for the tests

- RH5104-011: one block whose four comments get no fix; one before/after pair with three comments that are moved and one that is not.

## Examples checked

Fixtures were kept outside the repository; every block was run under LF and CRLF.

- RH5104-011, withheld block: `scripts/compile-fixture.sh` compiles. `scripts/apply-fix.sh RH5104` gives `invalid-result` today, as expected of the unbuilt change (it stops at the first comment; each shape was also run in a fixture of its own and is `invalid-result` there).
- RH5104-011, offered block: compiles. Today's run ends in `invalid-result`; its steps for `one two`, `three`, and `four` match the shown result line for line, and only the move of `five` differs, which is the change.
- RH5104-011, result block: compiles with `/** five */` in place.

Single-shape fixtures on today's code (`scripts/apply-fix.sh RH5104`, LF and CRLF alike), each with `a++;` or similar code in front:

| Shape | Today |
|---|---|
| `/** x */` or `/** */` + `#pragma`; without spaces around the comment; `#if`, `#endif`, `#region`, `#endregion`, `#nullable`; behind `{`; inside an argument list; behind a wrapped statement | `invalid-result` |
| `/** x */ /** y */ #pragma`, `/* x */ /** y */ #pragma` | first comment moves, then `invalid-result` for the second |
| `/** x` line break `y */ #pragma`; that comment followed by `/** z */ #pragma`; `/** x */` followed by a comment that spans lines and then `#pragma` | `fixed` |
| `/** x */`, `/// x`, or `/* x */ /// y` with `#pragma` on the next line | `fixed` |
| `/* x */ #pragma`, `/*** x */ #pragma`, `/** x */ /* y */ #pragma` | `parse-error`: the input does not compile |
| `/** x */ #pragma` on a line without code; `int _a; /** x */ #pragma` with a member below | no diagnostic |
| `int _a; /** x */ #pragma` with no member below | no fix offered (RH5104-008) |

`scripts/test.sh --project architecture`: 367 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: RH5104-011 has no covering test yet. It stays red until a test tags the ID.

## Output questions

_None._ The withheld fix is demanded by the unchanged SHARED-FIX-003.

## Internal choices

- A requirement of its own (RH5104-011) instead of an extension of RH5104-007. RH5104-007 is about what the comment would pass on its way up; this is about what its removal leaves behind, with another reason.
- The requirement is stated by its cause, a directive that would stand behind a token on its line, not as "a directive follows on the line". The wider wording would also withhold the fix for a comment that spans lines and for a comment with another documentation comment behind it, whose results compile today.
- The fix is withheld; moving the directive to a line of its own as well was not chosen. The shape is rare: no `*/` followed by a directive on its line in any `.cs` file of `src/` or of a fresh clone of `thoenissen/Scruffy`.

## Follow-up candidates

_None._ Also run on the withheld shapes: `scripts/format.sh` leaves compiling code, and the RH8401, RH5601, and RH6025 fixes, which SHARED-FIX-017 excepts, report nothing there.
