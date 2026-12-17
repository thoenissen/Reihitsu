Role: spec author
Commit: 80e9e20
Verdict: #2117: spec written; #2118: spec written

The prompt carried no intended fix. The maintainer's answers ("1a 2a") and the lead's *Decisions taken* rows 1–4 in `00-lead.md` decide the shape. The draft follows them. The first pass's fixtures under `/tmp/sa-dhj/` were gone, so every example was measured again under `/tmp/sa2/` (outside the repository).

Files written:
- change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md` (`Status: Draft`). The name `declaration-head-joins.md` was already taken by the earlier change for FMT-BREAK-056/057.
- `sdd/specs/formatter/line-breaks-joins.md`: FMT-BREAK-066 and FMT-BREAK-067 added at the end; FMT-BREAK-056's boundary sentences and its stale second example changed.
- `sdd/specs/formatter/unsupported-syntax.md`: FMT-UNSUP-017 changed (intro, three rows, *These gaps only*, *Why*, three examples); `Uses` row updated.
- `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-031 and FMT-BREAK-063 lists), `line-breaks-lists-expressions.md` (FMT-BREAK-015's ownership sentence), `indentation.md` (FMT-INDENT-034's list and `Uses`), `sdd/specs/requirement-ids.txt`, `sdd/formatter-architecture.md` (precheck row and `LineBreakPhase` row).
- No rule page changes. These are formatter-only joins and refusals; no rule's report or fix description changes in the normal case.

## thoenissen/Reihitsu#2117

### Changed requirements

- FMT-BREAK-066 — The keywords of a type, a namespace, and a using declaration, and of a `ref` or `scoped` type, join the token behind them — added
- FMT-UNSUP-017 — Comments and directives in a gap the line-break phase joins are unsupported — changed. New rows *A type declaration's keyword* (`class`, `struct`, `interface`, `enum`, `record`, `union`, and a record's `class`/`struct`) and *A namespace's keyword*, plus their examples.
- FMT-BREAK-056 — clarified. Boundary sentences now point at FMT-BREAK-066/067. Its second example lost the `o is { }⏎r` case, which was stale.
- FMT-BREAK-015, FMT-BREAK-031, FMT-BREAK-063, FMT-INDENT-034 — clarified. Their lists of joins name the new requirements.

### Examples for the tests

- FMT-BREAK-066: all three examples. The third is the other side: `class C⏎<T>`, the `using` statement, and a conditional group behind a using declaration's `using`.
- FMT-UNSUP-017: the first new example (types, a record with a conditional group, location `/* c1 */` at 3,11), the namespace example (1,11), and the other-side example.
- The change doc's *Code-fix results*. These are derived, not measured: RH5412 (and RH5413–RH5418 through the shared base), RH5110, RH7101, RH5417, and RH5111 (unchanged). Also the withheld RH5412 fix on `class /* c */ C⏎{⏎}`, and the region-reason change (*Visible output changes* 7).

### Examples checked

- FMT-BREAK-066 examples 1–3: `scripts/compile-fixture.sh` compiles every input and output. On `scripts/format.sh`, every input is unchanged today (Before = input). Every output is a fixed point under two runs.
- FMT-BREAK-056's changed example: compiles. Today's output already equals the example's output.
- FMT-UNSUP-017's new examples: all three compile. Today `scripts/format.sh` formats the refused inputs without a change. The namespace input `namespace // c⏎N { class C { } }` was first written with braces, and the formatter turned the class into `class C;`, so the example uses `class C;`. The other-side example is a fixed point. A first draft with `class C /* c */ <T>` was dropped: today the formatter turns it into `/* c */<T>`, a spacing matter outside this run.
- Change doc *Visible output changes* 4 (`ref⏎(int, int) r`): unchanged today. `ref(int, int) r = ref s_t;` is a fixed point. Both compile.
- Change doc 6 and 7: the CLI line format and exit code 2 were measured on `main` for an existing reason (`behind a modifier`). The region input of 7 gives `(5,1): … a region directive inside a member` today. The new texts are derived.
- Code fixes: the *Before* of RH5412, RH5110, RH7101, RH5111, and RH5417 was measured with `scripts/apply-fix.sh` (LF arm shown; status `fixed` in each). Every derived *After* was checked as a fixed point of `scripts/format.sh` in a whole document, and each compiles. One exception: RH5110's empty class becomes `class C<T> where T : class;` under whole-document formatting (FMT-STRUCT-017), which the fix did not do on `main`, so the *After* shows the braces, as the fix's own *Before* does.

### Output questions

**1 · Formatter · a conditional group between a using declaration's `using` and its type (escalation 10: declare the shape unsupported)**

I found this while writing the draft. The earlier pass covered only comments, which FMT-UNSUP-004 refuses already. No requirement refuses a directive or disabled text here, so the new join needs a refusal of its own (FMT-BREAK-001, the existing `WouldJoinAcrossUnjoinableTrivia` check, as for a statement's `;`). The draft is written on option B, the local refusal.

Input:
```csharp
class C
{
    void M()
    {
        using
#if X
#endif
            var w = new System.IO.MemoryStream();
    }
}
```

Before (`main`): unchanged.

After, A (recommended): unchanged, and the file is refused:
```text
error: <path>(6,1): unsupported syntax: a comment or directive between using and its declaration's type. The file was left unchanged.
```
No code fix whose formatted node holds this using declaration is then offered on that code. Declared in this work, as a new row of FMT-UNSUP-017. A comment there keeps FMT-UNSUP-004's reason.

After, B: unchanged. The type stays on its continuation line, and the join skips the gap.

Why A: it is the same choice as answers 1a and 2a, a gap of a declaration's head refused so that the join needs no refusal of its own. Q3's stated reason ("this matches every other head gap … the join needs no refusal of its own") arguably gives this case one output, so the lead may treat it as an answered pattern. Declaring it deletes no existing special case; it only avoids one guard arm.

If A: FMT-BREAK-066's comment paragraph and third example, FMT-INDENT-034's added clause, the last sentence added to FMT-UNSUP-017's *Why*, the change doc (*What*, *Visible output changes* 3, *Special cases*, the matching decision), and a new row with an example change.

Facts for the follow-up filter: no damage (the break is kept). No corpus hit (`rg` over this repository's `src/` found no `using` ending a line in front of a directive; `thoenissen/Scruffy` was not searched for this shape).

**2 · Formatter · a `ref` in front of a tuple type (rare shape, the lead's)**

Input:
```csharp
class C
{
    static (int, int) s_t;

    void M()
    {
        ref
            (int, int) r = ref s_t;
    }
}
```

Before (`main`): unchanged.

After, A (recommended, the draft):
```csharp
class C
{
    static (int, int) s_t;

    void M()
    {
        ref(int, int) r = ref s_t;
    }
}
```

After, B: unchanged. This needs an exception in the join for a tuple type behind `ref` or `readonly`.

Why A: the gap is a `ref` type's gap like the others. The space behind it is FMT-SPACE's, and today the formatter keeps `ref(int, int) r` written on one line. Note for the lead: the open issue thoenissen/Reihitsu#1550 asks both about that space and whether a wrapped `ref` is joined. Under A, this run delivers the join part of #1550 and leaves its space question open. The PR's Review notes should say so. The spec examples show no tuple case, so they write nothing #1550 still has to decide. The case appears only in the change doc (*Visible output changes* 4 and a proposed decision).

Facts: no damage; no corpus hit (`rg` over `src/` for `ref` ending a line in front of `(`; Scruffy not searched).

**3 · CLI · the reason text for a comment behind `namespace` (rare shape, the lead's)**

Input: `namespace // c⏎    N⏎{⏎    class C;⏎}`

Before (`main`): formatted, unchanged; exit code 0.

After, A (recommended, the draft): `error: <path>(1,11): unsupported syntax: a comment or directive between namespace and its name. The file was left unchanged.`; exit code 2.

After, B: the type text shown with the maintainer's question, `… between a type declaration's keyword and its name …`; exit code 2.

Why A: a namespace is not a type declaration, and the answer covered the namespace gap without showing a text for it.

**Answered-pattern cases for the lead to record.** `union⏎U(int, string);` joins (`union U(int, string);`), and a comment behind `union` is refused with the type row's reason. `await using⏎var w` joins. Neither was named in the questions; both fall under decision row 1's reason and answer 1a ("a type declaration's keyword"). They appear in FMT-BREAK-066's second example and are proposed in the change doc's *Decisions*.

### Internal choices

- One new requirement per issue, as decision row 4 says. FMT-BREAK-066 holds all four gap groups of #2117 under one *Why* (the last unowned head gaps). The alternative was one requirement per group, rejected because the groups share one decision.
- The `ref`/`scoped` gaps are stated by node: behind the `ref` and `readonly` of a `ref` type, and behind the `scoped` of a `scoped` type, wherever the type stands. They are not restricted to FMT-UNSUP-024's list of declaration types. The alternative was restricting them to that list, which would need an exception for a nested case no caller distinguishes.
- FMT-BREAK-066 and FMT-BREAK-067 are the one owners of their gaps inside a list element, as FMT-BREAK-056 is. FMT-BREAK-015 already joins `(ref⏎int () => …, 1)` in a tuple today (measured on a fixture that parses but does not compile), but it does not join `N(o is { }⏎r)` (a braced construct), so the designation join inside an argument is new output. FMT-BREAK-067's second example shows it.
- FMT-BREAK-067 states that the removed line break lies outside the brackets FMT-BREAK-022 judges, so `[1, 2]⏎l` does not explode into one element per line. This was measured: today `[1, 2]⏎l` is kept and is not exploded, and the joined `[1, 2] l` is a fixed point.
- `Special cases`: *Deleted* is "None". A `rg` of `Reihitsu.Formatter` for code reading a designation or a type keyword's trivia found only `DeclaredNameSpacingRule` (no trivia). The change doc says plainly that the maintainer declared shapes that delete nothing, as FMT-UNSUP-024's change did.

### Follow-up candidates

**Formatter · `extension⏎<T>(…)` keeps its line break, while `extension⏎(…)` joins**

Input:
```csharp
static class X
{
    extension
        <TA>(TA a)
    {
    }
}
```

Before (`main`): unchanged, `<TA>` on a continuation line.

After, A: `extension<TA>(TA a)`.

After, B: unchanged.

This is outside the run. Decision row 2's list was complete, an extension block has no name, and FMT-BREAK-066 says its head's gaps are not its own. Facts: no damage; no corpus hit (not searched in Scruffy; `rg` of `src/` found none). It is a rare shape, so it goes to the deferred register.

## thoenissen/Reihitsu#2118

### Changed requirements

- FMT-BREAK-067 — A designation joins the recursive or list pattern in front of it — added
- FMT-UNSUP-017 — changed: new row *A pattern's designation*, in the same refused example as #2117's types (`// c2`, `/* c3 */`).
- FMT-BREAK-056 — clarified (see #2117): the `o is { }⏎r` boundary now names FMT-BREAK-067, and the stale example case is removed.

### Examples for the tests

- FMT-BREAK-067: both examples. They cover the property, list, positional, and multi-line property patterns, a `case` label, a switch arm, a typed recursive pattern, a two-element list pattern, and the gap inside an argument.
- FMT-UNSUP-017: the first new example (`// c2` on its own line, `/* c3 */` on one line) and the other side (`{ /* c4 */ } r) // c5`).
- Change doc: designation location (5,22), RH5302 and RH5306 *Code-fix results* (derived).

### Examples checked

- FMT-BREAK-067 examples 1–2: both compile. On today's `scripts/format.sh`, the inputs are unchanged except for the multi-line property pattern, which FMT-INDENT already re-indents; the change doc's *Before* shows that. Both outputs are fixed points under two runs.
- RH5302 and RH5306: *Before* measured with `scripts/apply-fix.sh`. The derived *After* in a whole document is a fixed point and compiles.

### Output questions

_None._ Questions 4 and 5 of the first pass are decided (row 3; answer 2a). The reason text `a comment or directive in front of the designation of a pattern` is the one shown with Q5.

### Internal choices

- A positional pattern's last token is its `)` only where it has no property pattern clause (`R(1) { X: 1 } p` ends in `}`). That follows the syntax tree, not a new decision.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 301 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, which reports FMT-BREAK-066 and FMT-BREAK-067 as uncovered. That is expected until the test implementer tags their tests. Spec structure, `Uses`, ledger, and work-folder-pointer checks pass.
- Corpus facts for the change doc's *Why* ("no file of `src/` or Scruffy holds one") come from the first pass's search for the issues' own shapes. This pass searched only `src/` for the two new shapes (questions 1 and 2).
