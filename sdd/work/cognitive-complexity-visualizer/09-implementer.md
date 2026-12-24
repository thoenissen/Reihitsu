Role: implementer
Commit: 0eb7aa5 (base of this stage; the production changes and this handover are the commit on top of it)
Verdict: tests pass

All 365 Playground tests pass, no assertion changed. The keyboard works in Chromium as PLAY-017 states it: 3 presses of Tab from the input to "Format". No intended fix or suspected cause was handed to me.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `PlaygroundUnknownNames.cs` | An operator that is part of a comparison with a number is left out. One on two values of the same undeclared type counts only together with the operator it is an operand of, so it never causes the line itself | PLAY-024 |
| `CognitiveComplexityWalker.cs` | `StripNullable` taken out of `IsBooleanOrNullableBoolean`, so the page does not unwrap `T?` itself; RH2009 unchanged | – |
| `PlaygroundComplexityMargin.razor`, `.razor.cs` | The current line of notes is the one tab stop; the arrow keys move the focus to the next or previous line, which scrolls it into view; a tapped or clicked line becomes the current one | PLAY-017 |
| `Home.razor` | `@key`: new notes get a new margin, which starts at its first line | PLAY-017 |
| `wwwroot/index.html` | A script of a few lines keeps the browser from scrolling the pane at the up and down arrow keys in the margin | PLAY-017 |
| `app.css` | A name longer than the pane breaks in the note shown in full | PLAY-017 |

The script is needed: without it, 60 of 174 arrow presses in the 700-line walker scrolled the pane by 40 px although the next line was in view. Blazor can prevent the default action only of all keys, Tab included.

The `app.css` line repairs a defect from the first stage: on the phone, a 59-character name ran out of the pane when tapped.

## Policy owners

- `rg "System_Nullable_T" src/Reihitsu.Playground src/Reihitsu.Core src/Reihitsu.Analyzer/Core`: `T?` is unwrapped only in the walker's `StripNullable`; other rules have uses of their own that this change does not touch.
- `rg "preventDefault" src/Reihitsu.Playground`: only `index.html`. The two keys are named there and in the margin component.

## Production diff size

`git diff --shortstat origin/main -- src`: 19 files changed, 1906 insertions(+), 111 deletions(-). This stage: 7 files, 261 insertions(+), 41 deletions(-). No new type.

## Deleted special cases

The run declares no shape unsupported. Existing code in `PlaygroundUnknownNames`:

- Deleted: the case for `T?` of an unknown type in `CanOperandBeBoolean`, replaced by the shared `StripNullable`.
- Nothing else became unnecessary. The check that a number is never a `bool` looks so, because every committed test of it now compares with a number, but `order.Flags & 4` without a comparison still needs it. I replaced the check by `true`: all committed tests passed, and two temporary ones failed (see *Disputed tests or scope*, 1).
- Deleted in the margin: the comparison of the rows in `ShouldRender`.

## Tests run

| Command | Result |
|---|---|
| `--project playground --filter "FullyQualifiedName~Complexity"`, Debug, before the change | 40 failed, 146 passed, as handed over |
| the same, after it | 186 passed of 186 |
| `--project playground`, Release, final code | 365 passed of 365 |
| `--project analyzer --filter "FullyQualifiedName~RH2009|FullyQualifiedName~RH2008"`, Release | 343 passed of 343 |
| `--project architecture`, Release | 368 passed of 368 |
| 18 temporary rows on the boundaries of PLAY-024, removed | all passed |

The temporary rows: constant by name, `is not (0)`, `is int`, `int?`, `global::`, nested types, a type in `System`, `order.Kind.A \| order.Kind.B`, array element, generic type, `~` in an operand, recursion inside a comparison, members missing from a declared type, a flag operator next to a counted sequence, and others.

## Checked in the browser

Published in Release, served with gzip under `/Reihitsu/`, headless Chromium; desktop 1280 x 900, phone 390 x 844 with touch.

| Point | Measured | Result |
|---|---|---|
| Tab from the input | output pane, margin, "Format": 3 presses, desktop and phone; from the margin 1 press, also after the arrow keys | holds |
| Shift+Tab from "Format" | margin (the line that was current), output pane, input | holds |
| Arrow keys, `Sum` example | all 7 lines in order; at the last line nothing changes | holds |
| Scrolling, 88 lines of notes, down and up | the pane scrolled only when the next line was outside it (39 and 38 times) and put it in the middle; never sideways, the page never moved; at both ends no scroll | holds |
| Pane scrolled sideways by 200 px | still 200 px after 12 arrow presses | holds |
| 30 key events without a pause | current line and focus 30 lines on | holds |
| Current line | every character on top and inside the pane at all 88 lines, both ways; 2 px outline in the accent colour; cut off again when the focus leaves | holds |
| Pointing | the cut line in full, only that one; margin width unchanged | holds |
| Tap (phone), click (desktop) | the tapped line in full, only that one, and it becomes the current line; the arrow keys go on from it | holds, with the `app.css` line |
| Sideways scroll | code moves by up to 583 px (phone 719), margin by 0; right arrow key scrolls the focused pane | holds |
| Copying | whole pane is exactly the code; Ctrl+A holds no note; a drag that ends in the margin copies code only | holds |
| Row beside its line | offset 0 px | holds |
| Typing in the input, then "Format" | current line stays while typing; new notes start at the first line | holds |

Not checked: a real screen reader (the focus moves to the line itself, and Chromium's accessibility tree shows it as the focused note), Firefox, Safari, a real phone.

Screenshots, outside the repository: `/tmp/squad-shots/desktop-sum.png` and `/tmp/squad-shots/phone-sum.png`.

## Disputed tests or scope

1. **Missing test, no wrong one**: no committed test holds a `&` of an unknown name and a number without a comparison, such as `object M(Order o) { return o.Flags & 4; }` or `int M() { return 4 & (S.A | S.B); }`. Both must show no line; they pass today.
2. **No committed test** for the `app.css` line either: only a browser shows the effect.
3. "The operators in its operands" (PLAY-024) is built literally: in `(order.Get(a & order.IsPaid) & order.Mask) != 0`, the operator inside the call causes no line. The alternative leaves out only operators that are operands themselves.
4. A `char` is not taken as a number: `(order.Flags & order.Mask) == 'a'` shows the line.
5. Choices the spec leaves open: a tap or click makes the line the current one; it stays current when the user returns to the same notes; a new tick starts at the first line; the arrow keys act the same with Ctrl, Shift, or Alt held.

## Architecture findings

_None._

## Follow-up candidates

_None._
