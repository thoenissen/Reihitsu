Role: spec author
Commit: 7d3aa642
Verdict: spec written

Repair round 2, finding 1 of `15-auditor.md`, on row 11 of `Decisions taken`. Today's output does not change. The change doc stays `Accepted`.

## Changed requirements

- RH0001-006 — The `copyright` section describes a comment header — clarified: a placeholder in `copyrightText` needs a setting only when its name starts with an ASCII letter or `_` and holds only ASCII letters, ASCII digits, and `_`; every other name needs none. One new example, and a heading for the existing `\u2028` example behind it
- RH8402-002 — The expected header is the configured text with its placeholders filled in — clarified: refers to RH8402-010 for the name of a placeholder and for one without a setting too
- RH8402-010 — A placeholder inside a setting's value is filled in too — clarified: a placeholder without a setting can stand in `copyrightText` only as RH0001-006 allows, in a value under any name; one example extended

The change doc gained a point under `What`, the decision "The characters of its name decide whether a placeholder needs a setting", and one alternative. `Visible output changes` is unchanged, because this changes none.

## Examples for the tests

- RH0001-006: "a placeholder whose name needs a setting, and one whose name does not", both sides. The finding asks at least for `"// {my key}"` without a setting; `"// {company-name}"`, `"// {2026}"`, `"// {é}"`, and `"// {}"` pin the other edges, and `"// {_1}"` the reported side.
- RH8402-010: `"// {my key}"` without a setting gives the header `// {my key}`.

The summary of `_placeholderPattern` calls the name "an identifier"; the pattern is the ASCII form the spec now states (`{é}` is not reported).

## Examples checked

`scripts/apply-fix.sh --diagnostics-only RH0001` and `scripts/apply-fix.sh RH8402`, both with `--config`, on `namespace N;`, LF and CRLF. All match, and every fix result has status `fixed`, which includes the compile check:

- `{my_key}`, `{_1}`, `{{my_key}}` without a setting: RH0001 reports the missing setting for `my_key`, `_1`, `my_key`; RH8402 reports nothing.
- `{my key}`, `{company-name}`, `{2026}`, `{é}`, `{}` without a setting: RH0001 reports nothing; the RH8402 fix writes the text as written.
- The same five with a setting of that name and the value `A\nB`: RH0001 reports that `copyrightText` must be a comment header, so each is filled in.
- `"// {a}"` with `"a": "{my_key} {my key}"`: valid; the header is `// {my_key} {my key}`.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed, before a last rewording of one `Why:` sentence and of the change doc's new decision, which touches no requirement ID.
- `scripts/lane-check.sh behavior-change --head worktree`: confirmed.

## Output questions

_None._

## Internal choices

- The boundary is stated by the characters of the name, not as "identifier": a C# identifier may hold `é`, and the code does not demand a setting for that.
- The boundary stands in RH0001-006, and RH8402-010 keeps the wider definition of a name and points there; the alternative, two kinds of placeholder in RH8402-010, would state RH0001's check in the spec of another rule.
- The rule pages are unchanged: this is a corner case.

## Follow-up candidates

_None._ The former register candidate about this case is decided by row 11.
