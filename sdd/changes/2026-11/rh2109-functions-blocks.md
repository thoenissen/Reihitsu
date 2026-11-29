# RH2109 reports `@functions` blocks like `@code` blocks

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH2109-001, RH2109-002, RH2109-003, RH2109-004 |

## What

- RH2109-001 reported `@code` directives only. It now reports a `@functions` directive followed by `{` under exactly the same reading: it starts a line, it is not text (SHARED-DIAG-003 — a Razor or HTML comment, an escaped `@@functions`, an `@` behind a letter or digit), and a `@functions` behind other characters on its line is not reported.
- RH2109-002 does not report a `.razor` file that has neither block.
- RH2109-003 locates the diagnostic on the directive's name: `@code` or `@functions`.
- RH2109-004 reads a line inside a multi-line C# comment or literal like markup for `@functions` as it does for `@code`.
- A new non-goal: Razor code blocks `@{ }`, control-flow blocks, and every other directive.
- The diagnostic's title and message, the rule page, and the package README name both directives.

## Why

`@functions` is the older spelling of `@code` in a Razor component and puts the same logic into the markup file, so it carries the same reason to move the logic to a code-behind file. Decided as option A of thoenissen/Reihitsu#1256 Q4, in question round 7b of thoenissen/Reihitsu#912 (relayed in thoenissen/Reihitsu#1452).

## Visible output changes

### RH2109 · Razor @code blocks should not be used — `@functions` block

Input — `Counter.razor`:

```razor
@functions {
    private int CurrentCount;
}
@functions
{
}
<!-- @functions { -->
<p>@@functions { }</p>
<div>@functions { }</div>
```

Before (`main`): not reported.

After: the `@functions` on lines 1 and 4 is reported, each on the ten characters `@functions`; the one in the HTML comment, the escaped one, and the one behind `<div>` are not.

### RH2109 · title and message

Before: title "Razor @code blocks should not be used.", message "Razor @code blocks should not be used. Move component logic to a partial class in a matching .razor.cs file."

After: title "Razor @code and @functions blocks should not be used.", message "Razor @code and @functions blocks should not be used. Move component logic to a partial class in a matching .razor.cs file."

The title is repeated by the rule page's heading and the package README row, which change with it.

### Rule page of RH2109

Before: heading "RH2109 — Razor @code blocks should not be used"; "Do not use `@code { ... }` blocks in Razor component files."; "Move logic from the `@code` block into …".

After: heading "RH2109 — Razor @code and @functions blocks should not be used"; "Do not use `@code { ... }` or `@functions { ... }` blocks in Razor component files."; "Move logic from the `@code` or `@functions` block into …".

## Decisions

### `@functions` is reported like `@code`

Option A of thoenissen/Reihitsu#1256 Q4, round 7b of thoenissen/Reihitsu#912, confirmed by the maintainer in this run (answer 8A of the output-question batch): `@functions` is reported like `@code`, on the ten characters `@functions`, with the visible output changes listed above.

### The texts name both directives

Decided by the maintainer in this run (answer 9A of the output-question batch, option A): the title becomes "Razor @code and @functions blocks should not be used.", the message the same followed by the unchanged " Move component logic to a partial class in a matching .razor.cs file.", and the rule page heading and the package README row follow the title. thoenissen/Reihitsu#1452 proposed the same message for both; the message "Razor @code blocks should not be used." would then name the wrong directive on a `@functions` block.

### RH2109-001 is widened, not joined by a new requirement

The reason is the same as for `@code`, so the existing requirements name both directives.

## Alternatives considered

- **Keep `@functions` unreported** — rejected by the maintainer's decision.
- **Keep the title and message** — rejected by the maintainer (option B of the run's title question, answer 9A chose A).
- **Title "Razor code blocks should not be used."** — rejected: it reads as if `@{ }` blocks were reported as well.
- **A message with the directive as a placeholder** — rejected: the title cannot carry a placeholder, so it would still have to name both.
