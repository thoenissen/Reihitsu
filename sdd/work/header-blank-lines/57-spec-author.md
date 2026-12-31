Role: spec author
Commit: 7be6b6ea17cdbf23a9b90908db698ba037fcdbf8
Verdict: change doc written

Finding 1 of `54-spec-checker.md`, as decision 36 settles it. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that decision.

## Changed requirements
_None._ Only the bullet "The checks of code fixes that also find a directive in trailing trivia" under *Special cases*, *Checked and kept*, in `sdd/changes/2026-12/header-blank-lines.md`: worded by the cause, with the checks as examples.

Every symbol the bullet names was read in the source and exists. RH7501, RH3103, the modifier-ordering fixes, and the statement-braces fixes do not format through the formatter. RH2001 does, so the old reason did not hold for it: `TryCreateFieldDeclaration` asks `KeepsEveryCommentAndDirective` before `FindUnsupportedSyntax` reads the field. The bullet says so.

## Examples for the tests
_None._

## Examples checked
_None._ No example changed.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
