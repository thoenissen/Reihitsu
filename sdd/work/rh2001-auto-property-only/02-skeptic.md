Role: skeptic
Commit: f364964
Verdict: proceed, with one `shape` output question (partial properties) added to the batch

The prompt gave no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

Fixtures were written to the session scratchpad (`/tmp/claude-0/-home-user-Reihitsu/58a2dc33-11c0-54e5-9415-4d222009b3ac/scratchpad/fx*`), one property per file unless stated, and deleted afterwards. Each was compiled with `scripts/compile-fixture.sh <dir>` (all compile) and run with `scripts/apply-fix.sh RH2001 <dir>`. In the runner's output, `no-fix-offered` means reported without a fix, and `no-diagnostic` means not reported. LF and CRLF agreed in every case.

## Premise

The issue is real, and an analyzer caller reaches it: RH2001 is a symbol action (`RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.OnPropertySymbol`) that runs in every compilation. The analyzer reports when four conditions hold: `DeclaredAccessibility == Private`, `IsAutoProperty()` (some field's `AssociatedSymbol` is the property, so any C# 14 `field` use counts), `GetAttributes().IsEmpty` (attributes that target the property only), and no explicit interface implementation. Both claims follow from that code, and running it confirms them:

| Fixture | Today |
|---|---|
| `private int Value { get => field; set => field = value * 2; }` | no-fix-offered (reported) |
| `private List<int> Items => field ??= new List<int>();` (lazy init, a common C# 14 shape) | no-fix-offered (reported) |
| `[field: NonSerialized] private int Cache { get; set; }` | already pinned as reported by `VerifyPropertiesWithFieldTargetedOrAccessorAttributeAreReportedWithoutFix` |
| `private string P { [return: NotNull] get; set; } = "";` | no-fix-offered (reported) |
| `private int P { [method: ExcludeFromCodeCoverage] get; set; }` | no-fix-offered (reported) |
| `[property: Obsolete] private int P { get; set; }` | no-diagnostic (already exempt) |

Severity: the `field` false positive also covers `field ??= …` lazy initialization, which people commonly write in C# 14. The run is worth doing.

I checked the maintainer answers behind the issue's *Decision* section. Every record of them is agent bookkeeping text: the thoenissen/Reihitsu#1251 comment of 2026-10-20 and the round 7b comment on thoenissen/Reihitsu#912 ("all 23 items answered, option A each, with the wording given for #1251 Q4"). Those records agree with each other and with the question text in thoenissen/Reihitsu#1251. Q5 option A is that thoenissen/Reihitsu#1251 Q5 reading: "the exemption is for any attribute written on the declaration". One discrepancy has no effect on output: the maintainer's own words, quoted in the issue, are "durch ein field … ersetzen" (replace the property *by a field*), but the issue's English rendering says "by an auto-property". I found no input where the two readings report differently. `init` and `[field: …]` would be the candidates, but RH2001-001 and the Q5 answer already decide them. See *Internal choices*.

## Mechanism and candidates

_N/A_ for the behavior change. The bug part (Q5) has a one-sentence mechanism: the exemption reads the attributes the compiler binds to the property symbol, so an attribute list whose target is the backing field or an accessor (`field:`, or no target, `method:`, `return:`, or `param:` on an accessor) is not seen. Every target in that set reports today. `property:` and an attribute list with no target on the property are already exempt.

## Breaking inputs

Failure classes that reach the change: FC-001 (the attribute or logic check looks at the first accessor only), FC-002 (the qualifiers "the `field` keyword", "exactly one statement", "every accessor", and "whatever its target" must each become explicit conditions), FC-003 (both sides of each boundary), FC-016 (sibling exemptions such as extern and explicit implementations must survive a move from a symbol check to a syntax check), FC-020 (directives in the judged span), FC-023 (`@field`, `@value`), FC-024 (partial members, explicit interface implementations, static interface members), and FC-027 (multi-line forms, parents). Matrices for every change that apply: *Parents of the handled node* and *Trivia in a gap* (the logic check inspects accessor bodies). *Both sides of a removed token*, *Documentation-comment ownership*, and *Tokens that touch* do not apply: no fix or phase changes.

Existing pins were found by `rg` over `tests/Reihitsu.Analyzer.Test/Design/RH2001*.cs`. "Today" is the fixture result at f364964. "Spec" is the expected output under c24faf4.

### Attribute lists (RH2001-002)

| # | Input | Today | Spec | Existing test |
|---|---|---|---|---|
| A1 | `[Obsolete]` on the property | not reported | not reported | `AttributedPrivateAutoPropertyIsNotReported`, `VerifyOtherPropertiesAreNotReported` |
| A2 | `[property: Obsolete]` | not reported | not reported | none found |
| A3 | `[field: NonSerialized]` on an auto property | reported | not reported | `VerifyPropertiesWithFieldTargetedOrAccessorAttributeAreReportedWithoutFix` (flip it) |
| A4 | `[ExcludeFromCodeCoverage] get;` (no target) | reported | not reported | same test (flip it) |
| A5 | `[method: ExcludeFromCodeCoverage] get;` | reported | not reported | none found |
| A6 | `[return: NotNull] get;` | reported | not reported | none found |
| A7 | `get; [param: DisallowNull] set;`: the list sits on the second accessor only (FC-001) | reported | not reported | none found |
| A8 | an attribute list on an `init` accessor | reported | not reported | none found |
| A9 | `[field: NonSerialized]` on `{ get => field; set => field = value; }` (a field-keyword shape) | reported | not reported | none found |
| A10 | `#if DEBUG` / `[field: NonSerialized]` / `#endif` in front of `private int P { get; set; }`, with `DEBUG` defined and not defined (FC-020, SHARED-DIAG-008) | not run | exempt only in the build that compiles the list | none found |

### Accessors that add no logic (RH2001-013), C# 14

These axes come from the accessor syntax (`AccessorDeclarationSyntax.Body`/`ExpressionBody`, `PropertyDeclarationSyntax.ExpressionBody`), not from the issue. The accessor axis is `get`, `set`, `init`, and the property's expression body. The form axis is expression body or block. The combination axis is a single accessor, two no-logic accessors, one no-logic accessor with one logic accessor, and a bodiless accessor with a bodied one.

| # | Input | Today | Spec | Existing test |
|---|---|---|---|---|
| L1 | `{ get => field; }`, `=> field;` | reported, no fix | reported, no fix | `VerifyPropertiesUsingFieldKeywordWithoutLogicAreReportedWithoutFix` (add the `RH2001-013`/`RH2001-014` tags; no new test) |
| L2 | `{ get; set => field = value; }` | reported | reported | none found |
| L3 | `{ get { return field; } set { field = value; } }`, multi-line (FC-027) | reported | reported | none found |
| L4 | `{ get => field; init => field = value; } = "";` | reported | reported | none found |
| L5 | `{ get => field; set => field = value * 2; }` | reported | not reported | `VerifyPropertyUsingFieldKeywordWithLogicIsReportedWithoutFix` (flip it) |
| L6 | `=> field ??= new List<int>();` | reported | not reported | none found |
| L7 | `{ get; set { } }`: empty block next to a bodiless accessor | reported | not reported | none found |
| L8 | `{ get { { return field; } } set => field = value; }`: nested block | reported | not reported | none found |
| L9 | a second statement, such as `set { field = value; return; }` | reported | not reported | none found |
| L10 | `{ get => Run(() => field); set => field = value; }`: `field` inside a lambda | reported | not reported | none found |
| L11 | a class with a member `int field;`, and `{ get => @field; set => field = value; }` (FC-023: `@field` names the member, not the keyword) | reported | not reported (the getter reads another member) | none found |
| L12 | same class, `{ get => this.field; set => field = value; }` | reported | not reported | none found |
| L13 | `{ get => field; set => field = @value; }` (FC-023) | reported | not reported under the spec's exact forms. `@value` is the same parameter, so this cell borders the spec author's Q1 (rare, see below) | none found |
| L14 | `{ readonly get => field; set => field = value; }` in a struct: an accessor modifier, not logic | reported | reported (RH2001-013 names bodies only) | none found |
| L15 | a comment in a block body (`// reads` above `return field;`) and in an expression body (`get => /* c */ field;`) | reported | reported (a comment is not logic) | none found |
| L16 | `#if DEBUG return field; #else return field + 1; #endif` in a getter block, with `DEBUG` defined and not defined (FC-020) | reported | per SHARED-DIAG-008: reported in the `DEBUG` build, not reported otherwise | none found |
| L17 | `#pragma warning disable` inside a no-logic block | not run | reported (SHARED-DIAG-008: a `#pragma` alone does not exempt) | none found |

### The C# 13 boundary (FC-002 on "the `field` keyword")

| # | Input | Today | Spec | Existing test |
|---|---|---|---|---|
| V1 | `--lang-version 13`, a class with a member `int field;`, and `private int P { get => field; set => field = value; }` | no-diagnostic | not reported: no backing field, and `field` is an identifier | none found |
| V2 | the same file under C# 14 | no-fix-offered (reported) | reported (RH2001-013) | none found |

A check that compares the token's text instead of its kind (`SyntaxKind.FieldKeyword`) reports V1. A check that drops the backing-field test reports V1 as well.

### Exemptions that must survive a symbol-to-syntax move (FC-016)

| # | Input | Today | Spec | Existing test |
|---|---|---|---|---|
| X1 | `private static extern int P { get; set; }`: bodiless accessors, no backing field | not reported | not reported (RH2001-002, no backing field) | none found |
| X2 | `int I.X { get => field; set => field = value; }` | not reported | not reported | none found; `int I.X { get; set; }` is pinned by `VerifyOtherPropertiesAreNotReported` |
| X3 | a public, protected, or internal property using `field` | not run | not reported | none found for the field shape; the auto shape is pinned by `VerifyOtherPropertiesAreNotReported` |

### Parents (matrix *Parents of the handled node*)

The parent axis is class, struct, record, record struct, interface (`private static`), and a nested type. Each needs one RH2001-013 positive cell (`{ get => field; set => field = value; }`). The interface cell was run (`interface I { private static int P { get => field; set => field = value; } }`) and is reported today. The auto shape in class, struct, record, and interface is pinned by `VerifyPrivateAutoPropertiesOfEveryShapeAreReported`. None found for the field shape or for a record struct.

### Partial properties (FC-024): see the output question

| # | Input | Today |
|---|---|---|
| P1 | defining `{ get; set; }`, implementing `{ get => field; set => field = value; }` | reported, no fix |
| P2 | defining `{ get; set; }`, implementing `{ get => field; set => field = value * 2; }` | reported, no fix |
| P3 | `[Obsolete]` on the defining part, implementing part trivial | not reported |
| P4 | `[Obsolete]` on the implementing part only | not reported |
| P5 | `[ExcludeFromCodeCoverage] get;` on the defining part | reported, no fix |

P3 and P4 are not reported today because `GetAttributes()` merges the attributes of both parts. A syntactic attribute check that reads only one declaration would start reporting P4 (or P3). That would be an unanswered visible change. These cells need a test under every reading.

### Fix All

One document that holds an auto property (fixed) next to an RH2001-013 property (no fix) checks that Fix All fixes the first and leaves the second reported. None found. Low priority: the code fix does not change.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer` | Must change: the attribute-list exemption and the RH2001-013 accessor check. It must keep requiring a real backing field (V1, X1) |
| `PropertySymbolExtensions.IsAutoProperty` | Must stay as a backing-field test, or be replaced by an equivalent one. It is not enough on its own |
| `RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider` | Must stay. `IsSupportedPropertyShape` (around lines 559–572) already refuses property and accessor attribute lists, accessor bodies, and expression bodies, so RH2001-014 holds today, and the Q5 exemption only removes diagnostics the fix already refused |
| Fix All | Must stay |
| `Reihitsu.Core` | Not involved. `SyntaxNodeUtilities.IsAccessorWithoutBody` and `IsAutoPropertyAccessorList` already make the "accessor without a body" decision, so a private copy would be FC-015 |
| Formatter, CLI | Not involved. RH2001 is a design rule that no formatter phase judges, so SHARED-DIAG-010 and FC-014 do not apply |
| Rule page `documentation/rules/RH2001.md` | Changed in c24faf4 (Description). "How to fix it" correctly stays |
| Spec / change doc | Changed in c24faf4, plus the partial outcome once answered |
| Tests | Three characterization tests change or get retagged: `VerifyPropertyUsingFieldKeywordWithLogicIsReportedWithoutFix` (flip), `VerifyPropertiesWithFieldTargetedOrAccessorAttributeAreReportedWithoutFix` (flip), `VerifyPropertiesUsingFieldKeywordWithoutLogicAreReportedWithoutFix` (retag only). The maintainer answers cover every flipped value |

## Refuse option

- **Withhold the fix / leave as written:** not applicable. The code fix already refuses every input the change touches, and no formatter phase is involved.
- **Declare a shape unsupported:** not an option. The change is analyzer-only, no phase or fix carries a special case for these shapes, and the precheck has nothing to delete.
- **No change:** costs no production lines, but it keeps reporting properties whose logic a field cannot hold, the common `field ??= …` lazy initialization included. It also contradicts the answers to thoenissen/Reihitsu#1251 Q4 and Q5. Not available.
- **Narrower option:** report a field-keyword property never, so only bodiless accessors count. That would be a one-condition syntax check, but it drops `Other`/`Plain`, which the maintainer's answer keeps reported. It is a visible departure, so it is not available without asking, and I do not recommend it.
- **Cost of the requested change:** one syntactic check over the property's declaration(s): attribute lists on the property and its accessors, and per accessor one of the exact no-logic forms. That is roughly 40–70 production lines with no new type, well under escalation 9. The input classes it decides are common C# 14 code, not rare.

## Output questions

### 1 · RH2001 · Private auto-implemented properties should not be used — a `partial` property (`shape`)

This one belongs in this run's batch, not in a follow-up. The issue is about every private property that uses `field`, and a partial property's implementing part is exactly that. The run's new check also decides the partial outcome whether or not the spec states it (P1–P5 above). P2 and P5 are already decided by the Q4 and Q5 answers: not reported. Only the trivial case P1 is open.

Input:

```csharp
partial class C
{
    private partial int P { get; set; }

    private partial int P { get => field; set => field = value; }
}
```

Before (`main`): reported once, no fix offered.

After, A (recommended): not reported. The same holds for every partial property, whatever its accessors:

```csharp
partial class C
{
    private partial int P { get; set; }

    private partial int P { get => field; set => field = value; }
}
```

After, B: judged by the implementing part's accessors, like any other property using `field`, and reported once on the defining part, without a fix:

```csharp
partial class C
{
    private partial int {|RH2001:P|} { get; set; }

    private partial int P { get => field; set => field = value; }
}
```

The other side of the boundary is the same under A and B: with `set => field = value * 2;` in the implementing part, or with an attribute on either part, the property is not reported.

Why A: a partial property exists for its other part, often a source generator's, so no field can replace it without removing both declarations.

### The spec author's Q1 (parentheses and `!`)

I agree it is an output question and agree with recommendation A. One more input on the same boundary belongs with it: `set => field = @value;` (L13). `@value` is the same parameter, so under the exact forms it is "logic" and not reported. Showing it next to `(field)` and `field!` keeps the maintainer's answer from being read two ways. Its output under each reading: A, not reported; B, reported without a fix.

## Internal choices

- **The wording of the Q4 answer.** The change doc's *Decisions* section should render the maintainer's own words ("replaced by a field without losing logic") rather than the issue's "by an auto-property". No output differs: `init` shapes stay reported under RH2001-001's existing scope, and `[field: …]` is exempt under Q5. Recommend fixing the wording.
- **Directives in an accessor body (L16).** SHARED-DIAG-008 decides L16 as judged per build, and the spec author wrote nothing new for it. That reading is defensible, and the shape is rare. Recommend keeping it, with a test under both symbol sets so the per-build outcome is pinned.
- **The scope of RH2001-002's attribute wording for a partial property.** "A property whose declaration carries an attribute list" is singular. Whatever the partial answer, P3/P4 (attribute on either part) must stay not reported. Under answer B, recommend "any of its declarations". Under A, the sentence needs no change.

## Issue goals

- Instance 2 (`Other`, `Plain`, "reported only when an auto-property replaces them; actual: reported, no fix") gives today's behavior as its expected result. It is not a defect. Its "regression test" already exists (`VerifyPropertiesUsingFieldKeywordWithoutLogicAreReportedWithoutFix`) and only needs the new requirement tags. This changes no visible output.
- The issue's paraphrase of the Q4 answer says "auto-property" where the maintainer said "field" (see *Internal choices*). This changes no visible output.
- All other goals stand: the two exemptions on the rule page and the spec, the change doc, and a regression test per changed input.

## Architecture findings

_None._ The analyzer decides attributes semantically, and the code fix's shape guard decides them syntactically. Once the change is made, both exempt on syntax, so they agree. Partial properties are the exception, where only the analyzer sees both parts, and that is covered by P3/P4.

## Follow-up candidates

_None_ beyond the spec author's partial-property candidate, which I propose to ask in this run as output question 1 above.
