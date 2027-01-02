# The switch-case brace phase loses its unreachable brace-removal path

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — the brace-removal non-goal of `formatter/switch-case-braces.md` is reworded; FMT-SWITCH-001, FMT-SWITCH-008, and FMT-INDENT-027 stay as they are |

## What

The switch-case brace phase no longer contains a path that removes braces from the sections of a switch, or the guard that kept that path away from braces carrying a comment or a directive. When no section of a switch is multi-line, the phase leaves the switch as written. That is what FMT-SWITCH-001 already requires.

The brace-removal non-goal of `formatter/switch-case-braces.md` stays. Its sentence that said the phase contains a removal path now gives the cause no braces are removed. The line-break phase runs first and puts the braces of a section's block on their own lines (FMT-BREAK-008). So an existing block always makes its section multi-line and the switch braced (FMT-SWITCH-008). The phase-ownership map in `sdd/formatter-architecture.md` drops the removed guard.

The summary of the indentation contributor for switch expressions said the braces align to the `switch` keyword. It now names the anchor the code and FMT-INDENT-027 use: the first token of the governing expression.

## Why

The removal path acted only on a section whose single block had `{` and `}` on one line. The line-break phase leaves no such block in a switch section. The two places it leaves code as written are interpolations before C# 11, which the brace phase skips on the same predicate, and layout-only kept parts. A kept part holds a whole switch whenever it holds a section's block, and the brace phase skips that switch too.

The squad's skeptic checked this before the change was made. It made the path throw when it was reached and ran every formatter, analyzer (code-fix), and CLI test. Only the three tests that ran the phase alone on unformatted input reached it. The path, its guard, and the summaries describing removal claimed behavior that no caller has.

## Visible output changes

None. No output an end user sees changes. The removed path is reached through no entry point: whole-document formatting, node formatting, the code fixes, or the CLI.

## Decisions

### Keep brace removal as a non-goal

The non-goal bullet stays and states its cause, instead of being dropped. Removing braces is a deliberate exclusion, and stating why no block reaches the phase on one line keeps anyone from reintroducing the path.

### Replace the isolated removal tests with one test of the kept state

The three tests that ran the phase alone to assert removal are deleted. One phase-level test now asserts that a switch with no multi-line section is left unchanged, even when a section holds a single-line block. After the removal that branch has no condition left, so the comment variants of the old tests reach the same outcome.

## Alternatives considered

- **Keep the path** — rejected: it is about 60 production lines that no caller runs, plus tests asserting a removal the spec excludes.
- **Correct only the switch-expression summary** — rejected: the stale removal summaries and the dead guard would stay.
