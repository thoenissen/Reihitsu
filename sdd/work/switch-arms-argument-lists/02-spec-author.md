Role: spec author
Commit: e9aab57
Verdict: spec written

The full draft is written on the maintainer's answers 1A–4A, recorded in `00-lead.md`. One new output question came up while drafting, question 5 below. The draft follows its recommendation, and it can wait for the batch before the test implementer.

- Change doc: `sdd/changes/2026-12/switch-arms-argument-lists.md` (Status: Draft). Its `Decisions` section records answers 1–4 and question 5 as open.
- My prompt carried no intended fix, suspected cause, or hoped-for verdict. It only relayed the maintainer's answers, which `00-lead.md` records.
- `scripts/test.sh --project architecture` passes except `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`. That test reports only FMT-BREAK-059 and FMT-BREAK-060 as uncovered, which is expected until the test implementer tags them. `SpecStructureTests` and `SpecConsistencyTests` pass, including the `Uses` rows, the ledger, and the code owners.
- Rule pages are left alone. RH5206's page says "the rule never asks you to split arms apart", which stays true for what is reported, although its fix now splits the arms of a reported switch expression. Neither what is reported nor how to fix it changes in the normal case. Revisit only if the auditor disagrees.
- `sdd/formatter-architecture.md`: the `LineBreakPhase` row now names one arm per line in switch expressions and the `)` join. The phase-ownership architecture test passes.

## Changed requirements

- FMT-BREAK-059 — The closing parenthesis of an argument list joins the last argument — added
- FMT-BREAK-060 — Every switch-expression arm starts its own line — added
- FMT-BREAK-008 — Switch braces start their own line — changed: the sentence "the arms keep the line breaks the author wrote" now points to FMT-BREAK-060
- FMT-BREAK-012 — A list is on one line or one element per line — changed: the `)` of an argument or attribute argument list now points to FMT-BREAK-059 instead of the non-goal, and whether an element spans lines is judged with the joins of FMT-BREAK-059 inside it applied (question 5)
- FMT-BREAK-038 — comma that starts a line — changed: covers the arms of a switch expression (title extended), with a new example
- line-breaks.md non-goals — the two non-goals that named the issue are replaced: tuple expressions keep their `)` line, and the line breaks inside an arm stay with the arm's own constructs; intro sentence names switch-expression arms
- FMT-BLANK-019 — changed: states that an argument list's `)` starts a line only where a comment, directive, or disabled text keeps it, and its "not named" example now holds a `// c` (the old example's output changes)
- FMT-PIPE-014 — changed: drops "the arms of a switch expression keep the line breaks the author wrote" from the list of construct-specific choices
- indentation.md non-goal — the column of a comma that starts a line: switch-expression arms join the constructs where no such line remains (FMT-BREAK-038)
- RH5102-001 — clarified Why: the `)` position is a non-goal of the rule, and the formatter now joins it (FMT-BREAK-059); `Uses` drops SHARED-DIAG-010 and adds FMT-BREAK-059
- RH5102-003 — changed: the fix puts the `)` on the last argument's line; new example
- RH5206-003 — changed: the fix puts every arm on its own line (FMT-BREAK-060); new example; `Uses` adds FMT-BREAK-060

## Examples for the tests

FMT-BREAK-059 (six examples: invocation/object creation/constructor initializer, comment/directive/blank line, attribute argument lists, primary-constructor base and multi-line last arguments, the tuple negative, the nested-parenthesis case of question 5), FMT-BREAK-060 (three: arms, comments between arms, C# 10 vs C# 11 interpolation), FMT-BREAK-038 (new switch-arm example), FMT-BLANK-019 (changed "not named" example), RH5102-003 (new example), RH5206-003 (new example). Code-fix results that change for existing tests, by rule: RH5101, RH5102, and RH5206 (change doc, *Code fix* sections).

## Examples checked

All blocks were extracted from the spec text into `/tmp/s956/x/` (analyzer markup stripped). `scripts/compile-fixture.sh /tmp/s956/x`: 24 of 24 compile. Outputs were checked with `scripts/format.sh`, run twice on a copy. Inputs were checked by formatting them with today's formatter and diffing the result against the example's output.

- FMT-BREAK-059, all six examples: inputs and outputs compile. Every output, the unchanged tuple example included, is left unchanged by today's formatter, twice. Today's output of each input differs from the example's output only in the `)` joins, and in the outer list of the nested case.
- FMT-BREAK-060, all three examples: compile. The outputs and the C# 11 output are unchanged by today's formatter, twice. The C# 10 example is unchanged under `scripts/format.sh --lang-version 10` and compiles with `--lang-version 10`. Today's output of each input differs from the example's output only in the arm line breaks.
- FMT-BREAK-038, switch-arm example: compiles. The output is unchanged by today's formatter. Today's output of the input differs only in the moved commas and the arm line breaks.
- FMT-BLANK-019, changed example: compiles, and today's formatter leaves it unchanged.
- RH5102-003, new example: compiles. `scripts/apply-fix.sh RH5102` reports it, and today's fix gives `M(1,⏎2,⏎3⏎)`. The example's result differs from that only in the `)`.
- RH5206-003, new example: compiles. `scripts/apply-fix.sh RH5206` reports it, and today's fix gives `0 => "Idle", _ => "Other"` on one line. The example's result differs from that only in the arm split.
- RH5101, change doc only: `scripts/apply-fix.sh RH5101` on `M(⏎1, 2⏎)` gives `M(1, 2⏎)` today. The change doc shows `M(1, 2);` after the change.

## Output questions

**5 · Formatter — an argument that spans lines only because of a nested argument list's `)` on its own line**

Input:
```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1
            ), 2);
    }

    void Foo(params object[] values)
    {
    }
}
```

Today's output (`main` e9aab57): the argument `Bar(1⏎)` spans two lines, so the outer list becomes one element per line (FMT-BREAK-012, FMT-BREAK-013):
```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1
                ),
            2);
    }

    void Foo(params object[] values)
    {
    }
}
```

Why it is a question: FMT-BREAK-059 now joins the inner `)`. The two readings below differ in whether the outer list is judged before or after that join, and both are idempotent. Requirement IDs: FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-059.

A (recommended, and what the draft specifies): the argument is judged with its nested `)` joined, so it no longer spans lines, and the outer list stays on one line:
```csharp
        Foo(Bar(1), 2);
```

B: the argument is judged as written, so the outer list still becomes one element per line:
```csharp
        Foo(Bar(1),
            2);
```

Why A: the outer list already treats the join of a nested argument list's `(` this way. Today `Foo(Bar⏎(1), 2)` becomes `Foo(Bar(1), 2)`, which I checked with `scripts/format.sh`. FMT-BREAK-012 already judges elements after the joins of FMT-BREAK-015 and FMT-BREAK-016. Under B, a line break the same run removes would split the list. The same reading applies to an attribute argument list. If B is answered, the FMT-BREAK-012 sentence and the last FMT-BREAK-059 example change.

## Internal choices

- The scope is every parenthesized argument list, the one `ArgumentListSyntax` kind, plus attribute argument lists, as decision 1 in `00-lead.md` records. The tuple expression is the counter-example for the qualifier, and it is checked unchanged today. The other parenthesized constructs are covered by a coverage sentence, not listed.
- The comma placement between arms is written into FMT-BREAK-038, extended to switch-expression arms, rather than into a new requirement, because it is the same decision. FMT-BREAK-060 owns where each arm starts. The alternative was a third new requirement.
- A block comment behind the last argument on its line (`Foo(a, b /* c */⏎)`) keeps the `)` on its own line. This is not an option: FMT-BREAK-001 refuses every join across a comment, and today's output already does this.
- Whether a collection expression or a conditional that holds an argument with its `)` on its own line counts as wrapped is left unspecified. FMT-BREAK-059 states its reach only for argument and attribute argument lists, and the other constructs decide by their own requirements. Today the collection expression judges an element before the `(` join (`[Bar⏎(1), 2]` stays wrapped), so the implementer's natural result keeps its current behavior. Tests should not lock that case in.
- FMT-BREAK-044 already takes precedence over every requirement of the spec, so FMT-BREAK-060 only refers to it, and its C# 10 example shows it.

## Follow-up candidates

_None._ The issue asks for no analyzer rule, and the comma rule was split to thoenissen/Reihitsu#1739. A rule for a `)` on its own line or for arms that share a line is not proposed: P11 lets the formatter do more than the rules.
