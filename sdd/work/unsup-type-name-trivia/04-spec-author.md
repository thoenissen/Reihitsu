Role: spec author
Commit: 9d59b34
Verdict: spec written

This pass amends the full draft (02-spec-author.md, 18cab49) after the maintainer's batch-2 answers and the skeptic (03-skeptic.md, 5584d82). It follows the lead's reading of the answers, 1A, 2B, 3B, 4B, and 5A in the maintainer's numbering, and lead decisions 4 and 5. My prompt carried those answers and decisions and no intended fix or hoped-for verdict.

Production code on the branch is still `main` dc12bb4: `git diff dc12bb4 HEAD -- src tests` is empty. Every *before* was measured on it.

One case the answers do not name had to be decided for the draft: a comment between a lambda's attribute list and its `(`. It is asked under *Output questions*, and the draft follows the recommendation. **The change doc stays `Status: Draft`.** That question is open, and lead.md has the lead accept the doc only after the fresh skeptic (decision 6). Once the question is answered and the skeptic has run, a status-only follow-up can set `Accepted`. If the answer is A, that follow-up also removes the case from the row.

## Changed requirements

- **FMT-UNSUP-017 — changed (amended).**
  - New table row "A parameter list's `(`". The token in front of the `(` belongs to the list's owner and is no modifier: a method, constructor, finalizer, operator, conversion operator, delegate, local function, anonymous method, type with a primary constructor, union, extension block, or parenthesized lambda. That token is the name, the `>` of a type parameter list, the operator's token, the last token of a conversion operator's type or of a lambda's return type, an anonymous method's `delegate`, `extension`, or the `]` of a lambda's attribute list. Reason: `a comment or directive in front of the ( of a parameter list`.
  - The intro is extended.
  - *These gaps only* is updated. `int Get /* c */ (int a)` and `delegate /* c */ (int x)` move to the refused side. These are added to the other side: the name–type-parameter-list gap, behind a parameter list's `(`, a lambda's `(` as its first token, and a modifier in front of a lambda's `(` (the modifier row's reason).
  - Precedence paragraph: skeptic defect 3. It now names every variable declaration FMT-UNSUP-004 covers, including `for`, `using`, and `fixed`.
  - *Why* is updated for the parameter-list gap and the lambda-attribute gap.
  - New refused example for the `(` gap with eight owners, location (5,7).
  - The last other-side example is replaced.
- **FMT-UNSUP-024 — changed (amended).**
  - The types are now a list:
    - the declarations of FMT-BREAK-056;
    - every parameter's type;
    - a lambda's explicit return type;
    - a conversion operator's type;
    - the name of an explicit interface specifier, in front of its closing `.`.
  - *These types only* lists the other side: expression types, type and recursive patterns, a nameless `catch`, a base type, a constraint, and a using alias. A lambda's parameters and return type count wherever the lambda stands.
  - Node-level sentence: the input must hold the owner node.
  - Precedence:
    - skeptic defect 1: FMT-UNSUP-023 is excepted, and a region directive gives this requirement's reason;
    - skeptic defect 2: the function-pointer parameter modifier meeting is named;
    - the list is marked "for example";
    - FMT-UNSUP-009 gains a parameter-type case.
  - *Why* is updated.
  - New refused example (parameter, lambda return type, conversion operator, explicit interface name), location (6,21).
  - The other-side example now uses a base type and a constraint instead of a parameter.
- **FMT-BREAK-011 — changed.** A comment, directive, or disabled text between the `(` and the declaration's token in front of it refuses the input (FMT-UNSUP-017), as between `this` and `[`.
- **FMT-BREAK-045 — changed.** A comment, directive, or disabled text in the gap refuses the input. It no longer keeps the line breaks. The example "a comment in the gap keeps the line break" is reduced to the lambda without a return type.
- **FMT-UNSUP-014 — example only.** `int Foo /* c10 */ (int x)` becomes `int Foo(int x)`. The boundary bullet notes that FMT-UNSUP-017 refuses a comment in front of a parameter list's `(`.
- **`sdd/formatter-architecture.md`.** The `PrecheckPhase` row names the `(` gap (eleventh) and the widened FMT-UNSUP-024 (seventeenth).
- **`unsupported-syntax.md` `Uses`.** Gains FMT-BREAK-045.
- **Change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md`.**
  - Header: FMT-BREAK-011, FMT-BREAK-045, FMT-UNSUP-014.
  - *What*: six places, the region reason, and the not-refused list.
  - *Why*: a batch-2 paragraph.
  - *Visible output changes*: new sections 4 (parameter type, lambda return type, conversion type, explicit interface name), 5 (the `(` gap, plus the lambda-attribute input), 6 (the region reason change), and 7 (neighbours, rewritten). Section 8 holds the code fixes, with RH3202 added.
  - *Special cases*: deleted the refusal in `CollapseOwnedOpenParenToDeclarationLine`; checked and kept the refusal in `CollapseOpenParenToDeclarationLine`; the type-list guard reason is updated.
  - *Decisions*: batch-2 sections 1A, 2B, 3B, 4B, and 5A, which replace "The reasons name the places".
  - *Alternatives*: four rejected options added.
  - The CLI prefix is corrected from `Error:` to `error:` (see *Internal choices*).
  - `Status: Draft`.

No rule page changes. The rules lose their fix only for the refused shapes.

## Examples for the tests

- FMT-UNSUP-017: the new `(` example, the new table row's examples including `[A] /* c */ (int x) => x`, and the rewritten other side.
- FMT-UNSUP-024: the new parameter/lambda/conversion/explicit-interface example, the rewritten other side, and the precedence cells (region directive inside the type gives FMT-UNSUP-024's reason; `delegate*<ref // c⏎int, void>` gives FMT-UNSUP-017's modifier reason; `void M(Dictionary<int // c⏎, int> a)` gives FMT-UNSUP-009's).
- FMT-BREAK-045 and FMT-BREAK-011: refusal replaces the kept line.
- Change doc sections 4–6 and 8: RH3202 is now withheld on both new inputs, while RH5107 and RH5109 keep their fix for a comment in front of the list's `(`, because their input is the parameter list (FMT-UNSUP-003).

## Examples checked

Fixtures are under `/tmp/sa4/`, outside the repository.

- **FMT-UNSUP-017 `(` example** (`paren.o`): `compile-fixture.sh` compiles it. On `main`, `format.sh` formats it, which is the change. Location (5,7) counted by hand. Not built yet.
- **FMT-UNSUP-017 other side** (`u17o`): compiles. `format.sh` leaves it unchanged; only the final newline is removed.
- **FMT-UNSUP-024 refused example** (`u24r`): compiles. `format.sh` formats it on `main`. Location (6,21) counted by hand. Not built yet.
- **FMT-UNSUP-024 other side** (`u24o`): compiles. `format.sh` leaves it unchanged.
- **FMT-BREAK-045 example** (`ex45`): compiles and is unchanged.
- **FMT-UNSUP-014 other-side example without `c10`** (`ex14`): compiles. `format.sh` formats it and does not refuse it, as the example states.
- **Change doc §4** (`param`, `eis`), **§5** (`paren`, `oq`), and **§7** (`nb`, run twice, idempotent): each compiles. The *before* blocks are the `format.sh` outputs quoted.
- **Change doc §6** (`reg`, `reg2`): refused today with `error: …(6,1)` and `error: …(4,1): unsupported syntax: a region directive inside a member.`
- **`oq`**: `apply-fix.sh --diagnostics-only RH5035` reports (9,32)-(9,39) under LF and CRLF.
- **Change doc §8, RH3202** (`r3202`): `apply-fix.sh RH3202` gives fixed for both inputs under LF and CRLF on `main`.
- **RH5107 and RH5109**: `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` passes the parameter list as the node, so the examples RH5107 l.521/536 and RH5109 l.501 keep their fix. Their spec text is unchanged.
- **Spec-wide scan** (`/tmp/scan4/scan.cs`, a Roslyn scan for the new places over every `csharp` block in `sdd/specs` and `documentation`). After the edits, the only hits are:
  - the two new refused examples;
  - RH5035 and SHARED-JOIN-001, which are analyzer-only;
  - RH5107 and RH5109, whose fixes format only the list.
- **`scripts/test.sh --project architecture`**: 294 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, "FMT-UNSUP-024: no test covers it", which is expected until the test implementer adds one. The first run also flagged FMT-BREAK-045 missing from `Uses`, which is now fixed.

## Output questions

**1 · Formatter, CLI — a comment between a lambda's attribute list and its parameter list**

Answer 4B declared the gap in front of the `(` of a parameter list. The owners shown were constructors, methods, local functions, delegates, operators, records, and lambdas with a return type. A lambda whose attribute list stands directly in front of its `(` was not shown. RH5035 reports a comment there. No join of the line-break phase owns that gap.

Input:
```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A] /* c */ (int x) => x;
    }
}
```

Before (`main`):
```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A] /* c */
            (int x) => x;
    }
}
```

After, A: formatted as today (output as in *Before*). Not declared.

After, B (recommended): the input unchanged, and the CLI reports `error: <path>(9,32): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.` Code fixes that format such a lambda, or the member around it, are no longer offered there. Declared in this change, together with the other parameter lists.

Why B: it is the same place RH5035 reports and the maintainer named as the reason, and today the formatter breaks the line behind the comment.
Special cases B would delete: none.

Neighbours, both decided:
- `Use(/* c */ (int x) => x)`, where the `(` is the lambda's first token, stays formatted. RH5035 does not report it, and the code around the lambda owns the gap.
- `static /* c */ (int x) => x` is already refused under the modifier row.

If A is chosen, the line break inserted behind the comment becomes a follow-up candidate.

## Internal choices

- **Answered patterns for the lead to confirm and record (maintainer.md, *answered pattern*):**
  - **4B.** The `(` gap is declared for every owner of the join FMT-BREAK-011 and FMT-BREAK-045 describe, not only those shown: a finalizer, a conversion operator, a class, struct, or interface primary constructor, a union, an extension block, and an anonymous method (`delegate /* c */ (int x)`). The anonymous method was on the draft's other side as "no declaration's keyword". Reasons:
    - the answer's place is "in front of the ( of a parameter list";
    - RH5035 reports a comment there for every one of them;
    - the refusal in `CollapseOwnedOpenParenToDeclarationLine` goes only if every owner is declared.
  - **2B.** "A parameter's type" covers the parameters of every parameter list, including an anonymous method's, a lambda's, an indexer's, a primary constructor's, a union's, and an extension block's, because the answer names parameters without a condition. A lambda's parameters and return type count wherever the lambda stands, although a lambda is an expression.
  - **3B.** The explicit interface specifier's name takes FMT-UNSUP-024 and its reason (the skeptic's option B text). Gaps next to its `.` stay FMT-UNSUP-017's.
- **Types no answer names stay formatted:** a base type, a constraint's type, a type or recursive pattern's type, a nameless `catch` type, a using alias's type, and an attribute's name. Their output does not change, and declaring them would delete nothing (`sdd/policy.md`), so no question is raised.
- **The gap between a parameter's type and its name stays supported,** per batch 1 2A, although the inside of the parameter's type is now refused.
- **Skeptic defects (lead decisions 4 and 5) are repaired as recommended.**
  - FMT-UNSUP-024's precedence sentence excepts FMT-UNSUP-023, and the region reason change is listed in *Visible output changes* §6, which answer 5A covers.
  - The meeting lists are marked as examples, and the missing meetings are named.
- **CLI prefix corrected.** The draft and the batch questions showed the CLI line as `Error: <path>…`. The CLI prints `error: <path>…` (`FormatCommandHandler.ReportUnsupported`; measured), and `warning:` with `--suppress-unsupported`. The change doc now shows `error:`. The reason texts the maintainer accepted are unchanged.
- **No new requirement.** The `(` gap is a row of FMT-UNSUP-017 (lead decision 2's pattern). The lambda-attribute gap is in that row although no join owns it; the *Why* says so.
- **FMT-INDENT-034's list of joined gaps** is not extended to FMT-BREAK-011 and FMT-BREAK-045. Its sentence is unchanged and stays true.
- **For the implementer, not spec:**
  - The refusal in `CollapseOpenParenToDeclarationLine` stays, because it serves the RH5107 and RH5109 node-level input.
  - The doc comments of `CollapseOwnedOpenParenToDeclarationLine` and `LineBreakListRewriter` mention the refusal and must follow (FC-031).

## Follow-up candidates

_None new._ The skeptic's two candidates in 00-lead.md stand. The line break inserted behind a comment in front of a lambda's `(` (question 1) becomes one only if the answer is A.
