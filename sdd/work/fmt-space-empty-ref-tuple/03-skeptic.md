Role: skeptic
Commit: b38fbc6c0296723881731eeecd0d405cae5f479f
Verdict: #1559: proceed; #1550: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I read both issues and their comments through `gh api`. The maintainer answers are the ones `00-lead.md` records. All fixtures below were run with `scripts/format.sh` (twice where stability is claimed), `scripts/apply-fix.sh --diagnostics-only`, or `scripts/compile-fixture.sh` on the commit above. They live under `/tmp/sk*`, outside the repository.

## thoenissen/Reihitsu#1559

### Premise

Real, and whole-document formatting (the CLI) reaches it. `/tmp/sk1`, `/tmp/sk7`, and `/tmp/sk8` show today's output:

- Switch label: `case 1:; break;` and `case int n when n > 9:  ; break;` give `case 1:; break;` and `…n > 9:; break;` (spec example input, `/tmp/sk3/a`).
- Goto label in a block: `K: ;` gives `K:;`.
- Top-level statements: `K:  ;` gives `K:;` and `L:i++;` is kept. The fixture is `/tmp/sk1/b/T.cs`, quoted under *Breaking inputs*, cell 6.
- Behind a goto label, every first-token kind I tried keeps the author's gap, tight or spaced, so no spacing rule decides those pairs today. Tried: `1.ToString()`, `"a".ToString()`, `$"{x}".ToString()`, `this.`, `base.`, `new`, `typeof(…)`, `default(…)`, `global::`, `checked(…)`, `lock`, `x!.`, `return`. This adds to the spec author's sweep (`++`, `--`, `*p`, `(…)`, `await`, `var`, `@o`, `[Obsolete]` local function, `if`, a declaration). The fixture is `/tmp/sk7/a/A.cs`; it compiles.

Severity: rare. Every empty statement behind a label is already reported by RH3102, so that shape is rare by definition. Neither `src/` nor `thoenissen/Scruffy` (shallow clone) holds a goto label on a line with a statement or a label's colon in front of `;`. The maintainer decided the output anyway, so rarity changes nothing here.

The spec relies on four facts. I checked each one:

- `L:{ M(x); }` gives `L:⏎{`, so the block gets its own line.
- `H:⏎M(x);`, `K:⏎;`, and `case 1:⏎; break;` are not joined.
- `case 3: L: ; break;` puts `L:;` on its own line.
- `case 1:{ break; }` moves the brace to its own line.

One fact the spec does not state, which matters for test inputs. The switch-case-braces phase braces every section of a switch once any section is multi-line. `case 2:; break;` next to a multi-line section becomes `case 2:⏎{⏎;⏎}⏎break;` (`/tmp/sk2`). So `case N: ;` stays on the label's line only in a switch whose sections are all single-line. A test fixture must keep every section single-line, or it never reaches the gap.

### Mechanism and candidates

_N/A_ (behavior change). Candidates come from the dispatch:

- The left token is the `ColonToken` of a `SwitchLabelSyntax` (`CaseSwitchLabelSyntax`, `CasePatternSwitchLabelSyntax`, `DefaultSwitchLabelSyntax`) or of a `LabeledStatementSyntax`. That is the complete set of label kinds in C#.
- `SpacingPolicy._rules` is evaluated first-wins. Only `AttributeListCloseBracketSpacingRule` stands before the new position. It decides only a `]` on the left, so it never meets a colon.

### Breaking inputs

Failure classes: FC-003 (both sides of each condition), FC-019, FC-021 (trivia in the gap), FC-010 (second pass, CRLF), FC-013 (RH6003 against formatter output), FC-027 (container of the labeled statement), FC-028 (node-level path through a code fix). I applied the matrix *Trivia in a gap*. *Parents of the handled node* applies as "container of the label".

Candidate inputs. Each is checked under LF and CRLF and over two passes (`AssertRuleResult` does both). Existing coverage is searched per `coverage-first.md`:

| # | Input | Expected (spec) | Existing test |
|---|---|---|---|
| 1 | `case 1:; break;` (single label, all sections single-line) | `case 1: ; break;` | none found. The stacked-label form is pinned stale at `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionLineStartTests.cs:1176` (`case 3:; break;`) and must be updated |
| 2 | `case int n:;` / `case int n when n > 9:  ;` | `: ;` | none found |
| 3 | `default:;` | `default: ;` | none found |
| 4 | goto label in a block: `L:;`, `K:  ;` | `L: ;`, `K: ;` | none found |
| 5 | goto label + statement: `J:M(x);`, `K:  M(x);`, tab `L:→M(x);` | `J: M(x);` etc. | none found. `L: void Local<T>()` in `RH5110…FormatterTests` pins only the spaced form |
| 6 | top-level statements: `L:i++;` / `K:  ;` (fixture `/tmp/sk1/b/T.cs`: `int i = 0;⏎L:i++;⏎K:  ;⏎goto L;`) | `L: i++;`, `K: ;` | none found |
| 7 | first-token kinds behind a goto label: `++x`, `(x, y) = …`, `*p` (unsafe), `@o`, `1.ToString()`, `"a".ToString()`, `$"…"`, `[Obsolete]` local function, `int y = x;`, `return x;`, `lock (o) {…}`, `I:if (x > 0) M(x);` | one space each; `if`/`lock` braced by FMT-STRUCT-001 | none found |
| 8 | stacked goto labels `F:E:;` | `F: E: ;` | none found |
| 9 | labeled statement as a section's first statement: `case 3: L: ; break;` | `case 3:⏎L: ;⏎break;` | none found |
| 10 | boundary, line break: `H:⏎M(x);`, `K:⏎;`, `case 1:⏎; break;` | kept, not joined | none found for goto labels; FMT-BREAK-035 tests cover the switch side |
| 11 | boundary, block: `L:{ M(x); }` | `L:⏎{⏎M(x);⏎}` | none found |
| 12 | boundary, next label: `case 1: case 2:;` | `case 2` on its own line (FMT-BREAK-034); `case 2: ;` | FMT-BREAK-034 tests pin the line break |
| 13 | boundary, other colons unchanged: named argument `M(a:1)`, `c ? a:b`, base list, `when`, attribute target | as their own rules give | pinned by each rule's existing test class |
| 14 | boundary, `;` exception is only behind the colon: `L: M(x) ;`, `M(x); ;`, `while (x > 0) ;` | `L: M(x);`, `M(x);;`, `while (x > 0);` | none found for the label form |
| 15 | `/* */` comment in the gap: `G:/* c */M(x);`, `G: /* c */M(x);`, `default:/* c */;` | open, see *Output questions* | none found |
| 16 | `/** */` comment the `;` carries, behind a switch label: `case 2:/** d */; break;` (kept today, `/tmp/sk8`) | `case 2:/** d */ ;` (FMT-SPACE-014) | none found |
| 17 | `/** */` behind a goto label: `J:/** e */;` | today the doc-comment phase moves it: `J:⏎⏎/** e */;`. No one-line gap remains, and the output is unchanged by this run | none found; see *Follow-up candidates* |
| 18 | `//` comment and a directive in the gap (`J: // c⏎M(x);`, `L:⏎#if X⏎#endif⏎M(x);`) | line break, kept | none found |
| 19 | code-fix path (FormatNode): RH5417 on `void M(int x) { goto L; L:M(x); }` | `L: M(x);` inside the laid-out body | none found |
| 20 | FC-013: formatter output `case 1: ;`, `L: ;`, `default:/* c */ ;` is RH6003-clean | no RH6003 | the harness exists (`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests.cs`); no label case found |

RH6003-005 cells (analyzer). Label kinds: `case`, pattern `case`, pattern with `when`, `default`, goto label, stacked goto label. Gap contents: one space, several spaces, a tab, a `/* */` comment.

- Not reported: every combination above.
- Reported, on the other side of each condition: `L: M(x) ;`, `M(x); ;`, `while (x > 0) ;`.
- `RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests` has no label case (none found).

SHARED-DIAG-010 sweep: I ran every RH5### and RH6### analyzer (`apply-fix.sh --diagnostics-only`, LF and CRLF) over the spec's expected output plus `D: int y = x;`, `B: (x, y) = (y, x);`, `A: ++x;`. The fixture is `/tmp/sk6/fx/Labels.cs`; it compiles. Only three rules report:

- RH6003 reports exactly the five label/`;` gaps, which RH6003-005 removes.
- RH5104 reports the two comments that stand behind code. They are reported on the input too.
- RH5603 reports the final newline, an artifact of the heredoc.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, horizontal-spacing phase (`SpacingPolicy` order, new label-colon decision) | must change |
| Formatter, `NoSpaceSpacingRule` (FMT-SPACE-004) | must stay; it loses the label pair through order only |
| Formatter, line-break, switch-case-braces, and doc-comment phases | not involved (verified: no join, no line placement changes) |
| RH6003 analyzer | must change (RH6003-005) |
| RH6003 code fix / Fix All | not involved; it is never offered once the analyzer stops reporting |
| Code fixes that format a body (RH5417, RH5403, others through `ReihitsuFormatter`) | not involved in code; their output changes through the formatter |
| `Reihitsu.Core` | not involved, unless the lead takes the internal choice below |
| Rule page `documentation/rules/RH6003.md` | must stay (an exception, not the normal case) |
| Tests | must change: `SwitchSectionLineStartTests.cs:1176` expected value |

### Refuse option

- Withhold / leave as written (keep `case 1:;`, `L:;`, `J:M(x);`): the maintainer rejected it explicitly (answers 1B and the confirmed rule). Choosing it now would be a departure on visible output.
- Cost of the requested change: one spacing decision and one analyzer condition, both cheap token checks. No new mechanism, no prediction.
- Declaring a shape unsupported: not an option. A comment in the label gap is handled by the generic FMT-SPACE-013/014 placement, with no special case to delete. A shape that deletes nothing is not declared.

_No simpler option._

### Output questions

The lead already holds this one open (`00-lead.md`, *State*). It is restated in the asking format, with the facts I established.

**1 · Formatter — a comment between a label's colon and the statement on its line**

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:/* c */; break;
        }

        goto G;
        G:/* c */M(x);
        F: /* c */M(x);
    }
}
```

Before (`main`): unchanged (all three gaps kept as written).

After, A (recommended):
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:/* c */ ; break;
        }

        goto G;
        G:/* c */ M(x);
        F: /* c */ M(x);
    }
}
```

After, B:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /* c */; break;
        }

        goto G;
        G: /* c */M(x);
        F: /* c */M(x);
    }
}
```

Why A: every other spacing rule puts its space between the comment and the next token and leaves the whitespace in front of a comment as written, so the label gap behaves like every other gap.

Facts for the lead:

- A is what the unchanged FMT-SPACE-013/014 give once the label pair is decided.
- B would need a rule-specific exception to FMT-SPACE-013/014.
- Under B, RH6003-005's comment clause has nothing to except.
- RH5104 (comments must be on their own line) reports each of these comments on input and output, so the shape is rare by definition.
- The list of three inputs is complete for this question. Both sides are shown: the comment tight against the colon, and the comment behind a space.

### Internal choices

- **One owner for "a label's colon".** FMT-SPACE-042 (formatter) and RH6003-005 (analyzer) decide the same token, the colon of a switch label or a labeled statement. No helper in `src/Reihitsu.Core` makes that decision today (`rg SwitchLabelSyntax|LabeledStatementSyntax`). `src/Reihitsu.Formatter/Data/PrecedingTokenFacts.cs:132` holds a switch-label-only inline check, `IsKind(ColonToken) && Parent is SwitchLabelSyntax`, which serves another decision.
  - Option a: one shared predicate that both consumers read.
  - Option b: a private check in each.
  - Option b is FC-015's shape (two copies that can drift, for example one forgetting `LabeledStatementSyntax`). Recommend a. No visible output differs.

### Issue goals

The issue is `agent-filed`. Its one goal (option A) is the maintainer's recorded answer. The run widens it on the maintainer's confirmed answers: every label kind, and goto labels in front of any statement. Nothing to drop. Its "Additional Context" holds, with one qualifier: the empty statement stays on the label's line only while the switch-case-braces phase leaves the section unbraced (see *Premise*). This changes no output the issue asks for.

### Architecture findings

_None._ The analyzer/formatter pair on the same token is FC-013 territory, and it is consistent once RH6003-005 is in. The shared-predicate choice above is internal.

### Follow-up candidates

- **Formatter — the gap in front of a label's colon is kept as written.**
  - `K :M(x);` and `case 3 :;` keep the space in front of the colon (`/tmp/sk1`). No rule decides the pair (label value or name, label colon), and RH6021's non-goals exclude label colons.
  - It is outside both issues, which are about the gap behind the colon.
  - Does not damage user code. No corpus hit (`src/`, `thoenissen/Scruffy`). Goes to the register.
  - Output question it carries. Input: `case 3 :; break;`, `K :M(x);`. Before: kept. A: `case 3: ; break;`, `K: M(x);` (no space in front, as a named argument's colon). B: kept.
- **Formatter — a `/** */` comment behind a goto label's colon is moved to its own line, behind a blank line.**
  - `J:/** e */;` and `I:/** d */M(x);` become `J:⏎⏎/** e */;` and `I:⏎⏎/** d */M(x);`, while `case 2:/** d */; break;` is kept (`/tmp/sk1`, `/tmp/sk8`). This is the doc-comment phase, outside this run.
  - The comment is kept, so no damage. No corpus hit. Goes to the register.
- **New-rule candidate (P11) — no analyzer reports a missing space behind a label's colon** (`J:M(x);`, `case 1:;`).
  - RH6021 names base-list and constructor-initializer colons only, and its non-goals exclude `case` colons. Label colons are a different construct, so this is a new-rule candidate, not an RH6021 gap.
  - No damage. No corpus hit. Goes to the register.

## thoenissen/Reihitsu#1550

### Premise

Real, and whole-document formatting reaches it. Today the author's gap behind `ref` / `readonly` in front of a declaration's tuple type is kept. `/tmp/sk4/a/A.cs` covers:

- an interface property and method;
- explicit interface implementations;
- a field;
- `ref readonly(int, int)[] N()`;
- a `for`-initializer local;
- `foreach (ref readonly(…) e …)`;
- a switch-section local;
- top-level statements (`/tmp/sk4/a/T.cs`);
- a joined `ref⏎(int, int) _f;` field, which gives `ref(int, int) _f;`.

The join (FMT-BREAK-066) already covers every wrapped form I tried:

- `ref readonly⏎(int, int) _g;` gives `ref readonly(int, int) _g;`;
- `ref⏎readonly (int, int) O()` gives `ref readonly (int, int) O()`;
- `foreach (ref⏎(int, int) e …)` gives `foreach (ref(int, int) e …)`.

So no line-break change is needed. Every one of these takes its output from the single spacing decision. The second format pass is stable.

`PrefixKeywordSpacingRule.IsPrefixKeyword` (`src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/PrefixKeywordSpacingRule.cs:31`) is the one dispatch point: `RefTypeSyntax refType => IsRefOfALambdaReturnType(…)`. Both the tight and the spaced forms are kept in every declaration context today, so no rule earlier in the order decides the pair (`ref`/`readonly`, `(`).

An operator cannot return by `ref` (`compile-fixture`: CS0106, CS8149), so no compiling input holds that case.

Severity: rare. Neither `src/` nor `thoenissen/Scruffy` holds a `ref` tuple type in a declaration. `src/` holds only `ref (…)` parameters, which are already spaced.

### Mechanism and candidates

_N/A_ (behavior change). Candidates are the parents of `RefTypeSyntax` that compiling code reaches:

- `VariableDeclarationSyntax` (local, `for` initializer, switch-section local, top-level local, field);
- `PropertyDeclarationSyntax` (also explicit interface implementations and interface members);
- `IndexerDeclarationSyntax`;
- `MethodDeclarationSyntax` (also interface and explicit);
- `LocalFunctionStatementSyntax`;
- `DelegateDeclarationSyntax`;
- `ForEachStatementSyntax`;
- `ScopedTypeSyntax`;
- `ParenthesizedLambdaExpressionSyntax.ReturnType` (already decided).

A parameter's and a function-pointer parameter's `ref` are modifiers, already spaced. The right token is the tuple type's `(`, also when the tuple type is built into an array, nullable, or pointer type. In front of a word or `readonly`, the gap is one space anyway.

### Breaking inputs

Failure classes: FC-003, FC-010, FC-016 (sibling parents), FC-027. *Trivia in a gap* is moot: a comment, directive, or disabled text inside a `ref` type refuses the input (FMT-UNSUP-024), and FMT-UNSUP-024 is unchanged.

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | spec example 3 of FMT-SPACE-024 (field, property, indexer, method, local, `scoped` local, `foreach`, local function, delegate, `[]`, wrapped `ref`) | spaced | stale: `tests/Reihitsu.Formatter.Test/Regression/Spacing/PrefixKeywordSpacingTests.cs` 1116–1147 |
| 2 | spec example 2, local `r` | `ref (int, int) r` | stale: `HorizontalSpacingRequirementTests.cs` 1644/1671 |
| 3 | `public ref(int, int) M()` and `public ref readonly(int, int) N()` | spaced | stale: `tests/Reihitsu.Formatter.Test/Regression/Spacing/ModifierTupleTypeSpacingTests.cs` **221 and 226** (the spec author named only 226). The test `TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap` asserts the input is kept, so both lines change |
| 4 | wrapped `ref readonly⏎(int, int) M()` in the full-pipeline join test | `ref readonly (int, int) M()` | stale, **not in the spec author's list**: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationKeywordJoinTests.cs:332` |
| 5 | wrapped `ref⏎(int, int) r = ref s_t;` | `ref (int, int) r = ref s_t;` | stale, **not in the spec author's list**: `DeclarationKeywordJoinTests.cs:374`. Its test name `RefKeywordJoinsATupleTypeWithoutASpace` and its summary ("with the minimal separator") state the old output too (FC-031) |
| 6 | interface members and explicit interface implementations: `ref (int, int) P { get; }`, `ref(int, int) I.P => …`, `ref(int, int) I.M()` | spaced | none found |
| 7 | `for (ref(int, int) r = ref s_t; …)`, a switch-section local, top-level `ref(int, int) r = ref t;` / `ref readonly(int, int) q = ref t;` | spaced | none found |
| 8 | `ref readonly(int, int)[] N()`, nullable `ref (int, int)? n` | spaced | none found |
| 9 | wrapped `ref readonly⏎(int, int) _g;` field, wrapped `foreach (ref⏎(int, int) e …)` | spaced, joined | none found (join pinned only for a local and a method) |
| 10 | boundary: `ref int r`, `ref readonly int M()`, `public ref (…)` (the modifier is not this rule's) | unchanged | existing FMT-SPACE-038 / FMT-BREAK-066 tests |
| 11 | lambda return type and function-pointer parameter (already spaced) | unchanged | pinned (`PrefixKeywordSpacingTests.cs` 865–884, 999–1017) |
| 12 | code fix through the formatter: RH3202 on `ref(int, int) M() => ref s_t;` | `ref (int, int) M()` + block | none found (`RH3202…FormatterTests` has no ref case) |

SHARED-DIAG-010 sweep: every RH5### and RH6### analyzer reports nothing on the spaced output of cases 1, 6, 7, and 8 (`/tmp/sk6/fx/RefTypes.cs`, compiles), apart from the RH5603 heredoc artifact. The change doc checked only RH6001/6003/6006/6021. My sweep confirms its claim across both categories.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `PrefixKeywordSpacingRule` (the `RefTypeSyntax` arm and its XML summary, which states the old scope) | must change |
| `ModifierTupleTypeSpacingRule` | must stay |
| Line-break phase, FMT-BREAK-066 join | must stay (verified: already joins every wrapped form) |
| Precheck, FMT-UNSUP-024 | must stay |
| Analyzers (RH6001, RH6006, others) | not involved (no rule reports either form) |
| Code fixes formatting through `ReihitsuFormatter` (RH3202 and others) | not involved in code; output changes through the formatter |
| Rule pages | not involved |
| Tests | must change: the five stale places above |

### Refuse option

Keep the author's gap (reading A). The maintainer rejected it, so choosing it now would be a departure on visible output. The requested change widens one arm of an existing dispatch and removes a restriction, so its cost is below the refusal's. No unsupported-shape option: trivia inside a `ref` type is already unsupported (FMT-UNSUP-024). _No simpler option._

### Output questions

_None._ Every candidate above follows the answer "as for a parameter", which gives one output each.

### Internal choices

- *Boundary stated as a list* (question 12): the new FMT-SPACE-024 bullet states its cause first ("the `ref` and the `readonly` of a `ref` type … wherever the type stands"). The declaration kinds behind it are examples. Members the examples leave out are covered by the cause and get the same output: interface members, explicit implementations, a `for` initializer, a switch-section local, a top-level local, and a nullable tuple type. Recommend keeping the wording. Optionally write "such as" in front of the list so it does not read as complete. Nothing visible differs.

### Issue goals

The issue is `agent-filed`.

- **Change:** the goal "wrapped `ref` is joined" and the *Affected Surface* entry "`LineBreakPhase` for the join" are already met on `main`, as the issue's own update says. The run delivers only the space. The PR should say that the join came earlier. No visible output changes.
- **Drop:** the context note about `scoped(int, int) s = t;`. It does not compile, holds no `ref` type, and the new bullet does not cover it. No visible output changes.

### Architecture findings

_None._

### Follow-up candidates

- **New-rule candidate (P11) — no analyzer reports `ref(int, int) F;`.** RH6001 names control-flow keywords followed by `(`, and `ref` of a type is a different construct. No damage. No corpus hit. Goes to the register.

## Whole run

- The two issues touch disjoint token pairs in one phase: a label's colon on the left, and the `ref`/`readonly` of a `ref` type on the left. No pair falls under both decisions, and neither decision changes the order position of the other.
- No `scripts/build.sh` or `scripts/test.sh` runs (the format, apply-fix, and compile-fixture scripts only).
