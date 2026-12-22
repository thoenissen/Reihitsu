Role: spec author
Commit: a471127
Verdict: text written

Repair round 1. All five findings of `03-spec-checker.md` were re-derived on fixtures and hold. Only `Why:` text changed; no `Uses` row, normative sentence, or example.

## Changed requirements

- FMT-BREAK-016 — clarified (finding 1): a simple assignment is reported unless it is itself the whole value of a declarator's or a property's initializer; that form joins the compound assignment as what the formatter lays out and the rule does not report.
  - Exact by the analyzer: it returns when the assignment's parent is an `EqualsValueClauseSyntax`. The property initializer has the gap too (`int P { get; } = s⏎= 2;`), as has a field. Parentheses (`var e = (b⏎= 9);`) or a further nesting level (`var d = b = x⏎= 8;`) are reported.
  - Comment or directive in a gap: reported in front of the `=` (enum member, property, assignment; the formatter keeps the line) and behind it (field, assignment, local; the formatter refuses).
- FMT-BREAK-024 — clarified (findings 2 and 3): shorter. It states what RH5408 reports, that a comment or a directive in the declaration can keep it silent, and that the formatter does more than the rule where it joins a list and the rule is silent. It no longer claims that the formatter joins in every such case.
  - RH5408 reported: list over several lines, break in front of the `=`, behind it, in front of the property's `;`, in front of an accessor's `;`. Silent, and joined by the formatter: wrapped signature, value over several lines, comment inside the value, `} // c⏎= 1;`, interface indexer. Silent, and not joined: `get; // c` (kept over several lines); `} = // c`, `} =⏎#pragma`, `int P // c⏎{` (refused). A property attribute list on its own line does not count.
- FMT-BREAK-027 — clarified (finding 4): what the formatter does behind a comment is left out, since SHARED-ATTR-005 states it with its exception; the claim about the formatter now covers the first two lists only. The blocking trivia is named as a comment or a directive.
  - Formatter: type-parameter lists stay inline; `[foo: A]` starts its own line on a method and a field and stays inline on a parameter, a type parameter, and an inline accessor. RH5513, RH5517, RH5523, and RH5530 are silent on all of them. `[A] /* c */ int _x;` and the event field are refused (FMT-UNSUP-004).
- FMT-BREAK-027 — clarified (finding 5): a wrap in front of the accessor list ends the exemption of SHARED-ATTR-006, "also where" the formatter joins the property.
  - RH5530 reports `int⏎V { [A] get; set; }` (joined, list kept inline) and `(int X,⏎int Y) W { [A] get; set; }` (stays wrapped, list laid out over several lines).

Every other statement this PR added to these three `Why:` texts was re-read against RH5111, RH5408, SHARED-ATTR-004 to SHARED-ATTR-006, and the analyzers' source; none needed a change.

## Examples for the tests

_None._

## Examples checked

_None changed._ Fixtures under `/tmp`, all of which compile; diagnostics identical under LF and CRLF.

`LANE CHECK: confirmed — claimed docs, diff needs docs`

`scripts/test.sh --project architecture`: 331 passed, 0 failed.

## For the register entry (RH5111, nested simple assignment)

Compiling fixture, `scripts/apply-fix.sh --diagnostics-only RH5111` and `scripts/format.sh`:

| Input | RH5111 | Formatter |
|---|---|---|
| `y = x⏎= 4;` | one diagnostic, on the inner assignment `x⏎= 4` | `y = x = 4;` |
| `var a = b⏎= 5;` | none | `var a = b = 5;` |

The second row also holds for a value below the inner `=` (`var c = b =⏎6;`) and for a field's or a property's initializer (`int P { get; } = s⏎= 2;`).

## Output questions

_None._

## Internal choices

- FMT-BREAK-024 says that a comment or a directive "in the declaration keeps the rule silent" instead of listing the gaps; the alternative repeats RH5408-003 and has to track it.
- FMT-BREAK-027 leaves the formatter's treatment of a comment behind a list to SHARED-ATTR-005; the alternative repeats it with its exception.

## Follow-up candidates

_None new._ The RH5111 candidates are already in `00-lead.md`; the register facts are above. Neither damages user code; no corpus hit known, corpus not searched here.
