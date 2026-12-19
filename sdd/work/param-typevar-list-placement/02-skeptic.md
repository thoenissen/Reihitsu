Role: skeptic
Commit: be3ca55
Verdict: #1557: proceed (one rare-shape output question for the lead); #1131: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The lead's *Decisions taken* (row 2, Q1 reading A) were read as a decision to check, not as a premise. Every formatter run below used `scripts/format.sh` on a copy of the fixture, run twice (second pass: "Formatted 0 of N file(s)"). Fixtures are in `/tmp/sk1` … `/tmp/sk8`, outside the repository. The code at be3ca55 is the code of `main` 2aedcbb, because the run's commits touch only `sdd/`.

## thoenissen/Reihitsu#1557

### Premise

The premise holds. Whole-document formatting (the CLI) reaches the case. The issue's own input:

```csharp
class C
{
    int P
    {
        get;
        [param: A]
        set;
    }
}
```

`scripts/format.sh /tmp/sk8/out` gives:

```csharp
class C
{
    int P
    {
        get;
        [param: A] set;
    }
}
```

The second pass changes nothing. The behavior follows from the code, not only from the issue's reading of it:

- `AttributeTargetFormattingShared.UsesParameterLayout` gives every list whose layout target is a parameter or a type parameter the `SingleLine` placement. `AttributeTargetUtilities.TryResolveLayoutTarget` resolves a `param:`/`typevar:` specifier to that target on any owner.
- `AttributeTargetFormattingRewriter.TryApplyPlacementToList` then compares each list's `]` with the token behind it (`TryGetTokenAfterAttributeList`, the next token, whatever it is). It joins that token onto the list's line for `SingleLine` and moves it to a new line for `SeparateLine`.
- Nothing in that path depends on the owner's kind. The only owner distinction is the accessor pass and the one-line-property context.

FMT-STRUCT-029's second paragraph and FMT-BREAK-032 already specify the merged shape on these owners. Only the placement was open, and the spec diff now closes it.

### Mechanism and candidates

_N/A. This is a characterization, not a bug._ The decision is per list: the gap behind a list is decided by that list's own layout target, and the gap in front of it by the list in front. The candidate owners come from the dispatch `AttributeTargetUtilities.GetAttributeLists`: `MemberDeclarationSyntax` (every type, delegate, enum member, field, event field, property, indexer, event, method, constructor, finalizer, operator, and conversion operator), `AccessorDeclarationSyntax`, and `LocalFunctionStatementSyntax`. Parameter, type parameter, and lambda are outside the class. A compilation-unit list cannot hold `param:`; I did not pursue it.

### Breaking inputs

These failure classes reach the specified behavior: FC-019, FC-020, and FC-021 (trivia in the gap the join crosses), FC-027 (multi-line form), FC-013 (analyzer agreement), FC-010 (CRLF), FC-031 (a stale test summary, below), and FC-003 (blank-line boundary). The matrices *Trivia in a gap*, *Parents of the handled node*, and *Documentation-comment ownership* apply, because the specified behavior joins a gap in front of a declaration's first token.

Every cell below is stable on a second pass, and every one I ran meets the requirements as amended. None failed.

**Owner axis** (`/tmp/sk1/in/Owners.cs`, `TopLevel.cs`, plus the spec author's fixtures):

| Owner | Output | Pinned by |
|---|---|---|
| record, struct, interface, interface method | `[param: A] record R1(int X);`, `[param: A] struct S1;`, `[param: A] interface I1`, `[param: A] void M();` | none found |
| finalizer | `[param: A] ~C()` | none found |
| conversion operator, operator | `[param: A] public static implicit operator int(C c)`, `[param: A] public static C operator +(C a, C b)` | none found |
| event field | `[param: A] event Action E1;` | none found |
| tuple and `ref` return types | `[param: A] (int, int) T()`, `[param: A] ref int RefM()` | none found |
| static local function in a method; top-level local function | `[param: A] static void L()` | none found |
| type, delegate, enum member, method with modifier, local function | spec example `G`, `D`, `X`, `M`, `L` | none found with a line break (the characterization test below has the lists on one line) |
| accessors: set, get, init, indexer set, `typevar:` on set, in front of an initializer; one-line property with a line break | `[param: A] set;` and the like | `AttributedAccessorListInsideJoinTests` (`LineBreakBehindAParamListOfTheSetterLaysTheListOut`, `…OfTheGetter…`, `…OfAnInitAccessor…`, `…OfAnIndexerSetter…`, `LineBreakBehindATypevarListOfTheSetterLaysTheListOut`, `…InFrontOfAnInitializer`, `LineBreakBetweenTwoParamListsTheSetterMergesLaysTheListOut`); all tagged FMT-BREAK-024 only |
| accessor list already over several lines (the issue's input; spec `Q`, `R`) | `[param: A] set;` | none found |
| event `add`/`remove` with block bodies (`/tmp/sk1/in/OneLine.cs`) | `[param: A] add⏎{⏎}` | none found |

**Token-behind axis:**

- The owner's first token. See the table above.
- Another `param:`/`typevar:` list: `[param: A]⏎[typevar: B]⏎void N<T>()` gives `[param: A] [typevar: B] void N<T>()` (spec `N`). None found with a line break.
- A list of another target. This is Q1, decided by the lead as reading A. `[param: A]⏎[return: B]⏎set => _v = value;` gives `[param: A] [return: B]⏎set => _v = value;` (`/tmp/sk1/in/OneLine.cs`). The same-line form is pinned by `AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOnOtherOwnersKeepTheirOutput` (`[param: A, B] [typevar: C, D] [E]⏎[F]⏎void M()`). The line-break form `[param: A]⏎[B]⏎void U()`: none found.

**Token-in-front axis:** a list of another target, `[B] [param: A] void O()`, gives `[B]⏎[param: A] void O()` (spec `O`). None found.

**Gap axis** (*Trivia in a gap*; `/tmp/sk1/in/Owners.cs`, `Directive.cs`, `/tmp/sk2/in/Comments.cs`, `/tmp/sk6/in/Gaps.cs`):

| Gap behind `[param: A]` on a method | Output | Pinned by |
|---|---|---|
| line break | joined | none found (non-accessor) |
| blank line, `[param: A]⏎⏎void Blank()` | `[param: A] void Blank()` (boundary, FC-003) | none found |
| `/* c */` on the list's line, then line break | kept: `[param: A] /* c */⏎void BlockComment()` | none found |
| `//` end-of-line comment | kept (spec `P`) | none found |
| `/* block */` on its own line | kept; FMT-BLANK-011 adds a blank line in front of the comment, as it does behind `[B]` | none found |
| `/** block doc */` on its own line | kept, with the same blank line | none found |
| `/// <summary>` doc comment between the list and `public` | kept; the comment still documents the method (*Documentation-comment ownership*, position "between the attribute lists and the first modifier") | none found |
| `[B]⏎/// doc⏎[param: A]⏎public void DocBetween()` (position "between two attribute lists") | `[B]⏎⏎/// <summary>⏎/// Doc.⏎/// </summary>⏎[param: A] public void DocBetween()`; ownership unchanged | none found |
| `#if false` / disabled text / `#endif` | kept | none found |
| `#pragma warning disable` | kept | none found |
| `[param: A]⏎/* c */ void BlockBeforeToken()` | kept | none found |

All the trivia cells are FMT-BREAK-001's. One test with a comment cell and one with a directive cell covers FC-005; FC-019 asks for both.

**Form axis** (FC-027; `/tmp/sk6/in/Gaps.cs`, `/tmp/sk7/in/M.cs`):

- A list spanning lines through an argument: `[param: A(1,⏎    2)]⏎void MultiLineArgs()` gives `[param: A(1,⏎              2)] void MultiLineArgs()`. The line of `]` counts, as SHARED-ATTR-004 states. None found.
- A list spanning lines through a line break between two attributes. This is the output question below. Do not pin it until it is decided.

**Line endings:** `FormatterTestsBase.AssertRuleResult` runs LF and CRLF and asserts the second pass. It covers FC-010 and FC-017 for any test written with it.

**Analyzer agreement (FC-013, SHARED-DIAG-010):**

- I ran `scripts/apply-fix.sh --diagnostics-only` with RH5501 to RH5531, RH5033, RH6007, RH6008, RH6013, and RH6014 over the formatted `Owners.cs`, `OneLine.cs`, and `TopLevel.cs` (`/tmp/sk3`). Every ID reported 0 diagnostics except RH5033, which gave 4. RH5033 reports the comments between the attribute list and the declaration that the inputs already held, so those inputs are rare by definition.
- `scripts/apply-fix.sh RH5523 /tmp/sk5 --max-iterations 40` gives the same placement as the formatter on every owner: "6 fixed, 0 not-converged". Ten iterations were too few for 16 diagnostics in one file.
- No placement rule reports `[typevar: A]⏎class G<T>` or `[typevar: A]⏎void M<T>()` (`/tmp/sk4`). The formatter joins both. The non-goal of `shared/attribute-targets.md` ("no placement rule checks them") states this, and P11 allows it. It is not a finding.

**Stale test text (FC-031):** the summary of `AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOnOtherOwnersKeepTheirOutput` (line 1644) says "Where these lists stand is not specified (FMT-BREAK-027), so the test is a characterization". After this spec diff that is false. The test should get the FMT-BREAK-027 tag and a corrected summary. I found no other test or source comment that calls this placement unspecified (`rg` over `tests/` and `src/`).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter `LineBreakPhase` (`AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`) | must stay; the spec describes its output |
| Formatter structural transforms (`AttributeListShapeUtilities`, merge/split) | must stay |
| `Reihitsu.Core` (`AttributeTargetUtilities`) | must stay |
| Analyzers RH5523/RH5524 | must stay; they agree with the output (above) |
| Code fix RH5523 | must stay; its output equals the formatter's |
| Fix All | not involved |
| Rule docs | not involved |
| Specs | changed by the spec author; one amendment for Q1 (lead row 2), and possibly one for the output question below |
| Tests | must change: tests of the new FMT-BREAK-027 sentence and example, the FMT-BREAK-027 tag on the existing accessor tests, and the stale summary above |

### Refuse option

- **Refuse the issue** (leave FMT-BREAK-027's clause "unspecified"). It costs nothing in production either way: the requested change is spec text and tests, with 0 production lines. Refusing leaves the issue's purpose, that the spec describes the code, unmet. I do not recommend it.
- **Declare the shape unsupported.** The shape is an attribute list from its `[` through its `]` whose specifier is `param:` or `typevar:` and whose parent is not a `ParameterSyntax`, a `TypeParameterSyntax`, or a lambda. This is **not an option**, because it would delete no special case:
  - Placement and shape of such a list come from the same layout-target predicate (`TryResolveLayoutTarget` → `UsesParameterLayout`) that serves parameters. Analyzers and code fixes share that predicate.
  - Declaring the shape would add a precheck, not remove a branch. `sdd/policy.md` says "A shape that deletes nothing is not declared".
  - It would also refuse every file with a setter annotation such as `[param: DisallowNull] set;`. The repository's own `RH2001PrivateAutoPropertiesShouldNotBeUsedAttributeListTests` writes that shape. There is no corpus hit in `src/` or Scruffy.
- **Simpler option:** none. The spec diff is already the narrow form, and no `Reihitsu.Core` helper is relevant, because nothing is built.

### Output questions

**Shape — a line break between two attributes of a `param:` or `typevar:` list on an owner other than a parameter, type parameter, or lambda.** This is a rare shape, so it is the lead's to decide (`maintainer.md`, *Rare shapes are the lead's*).

FMT-BREAK-068 says that a line break between two attributes "is kept or removed as other requirements state — on a declaration, the split of FMT-STRUCT-028 drops the line breaks between two attributes, while on a parameter they are kept (FMT-BREAK-062)". A `param:` list on a declaration is neither: FMT-STRUCT-028 does not split it (FMT-STRUCT-029), and it is no parameter's list. The new FMT-BREAK-027 sentence decides the line break *behind* the list, but no requirement decides the one *inside* it.

Input (`/tmp/sk7/in/M.cs`, compiles per `scripts/compile-fixture.sh`):

```csharp
using System;

class A : Attribute;
class B : Attribute;

[typevar: A,
    B]
class G<T>;

class C
{
    int _v;

    int P
    {
        get => _v;
        [param: A,
            B]
        set => _v = value;
    }
}
```

Today's output (reading A). It is stable on a second pass and keeps the line break as on a parameter (`void Parameter([A,⏎                    B] int x)` in the same fixture):

```csharp
using System;

class A : Attribute;
class B : Attribute;

[typevar: A,
          B] class G<T>;

class C
{
    int _v;

    int P
    {
        get => _v;
        [param: A,
                B] set => _v = value;
    }
}
```

Reading B joins the list onto one line, so it reads as the shape a merge gives:

```csharp
[typevar: A, B] class G<T>;
...
        [param: A, B] set => _v = value;
```

- Requirement IDs: FMT-BREAK-068, FMT-BREAK-027, and FMT-STRUCT-029 ("keeps that target's shape on any owner").
- Recommendation: reading A. It keeps the parameter target's shape on every owner, as FMT-STRUCT-029's `Why:` argues. That reading also keeps the line break between attributes, as on a parameter, so FMT-BREAK-068's sentence would only need to name this owner next to the parameter. Reading B needs a production change, which is outside the tests lane.
- Analyzers: none reports either form. RH5524 and RH5529 report only repeated lists.
- Follow-up filter facts: the shape damages no user code, because only layout differs. There is no corpus hit: neither `src/` nor `thoenissen/Scruffy` (988 `.cs` files, the clone in `/tmp/sa-corpus/scruffy`) holds any `param:` or `typevar:` list.

On Q1 (lead row 2, reading A): I concur. The code decides each gap by the list in front of it, with no look-ahead, and that matches how the rules compare each list with the token behind it (SHARED-ATTR-004). Reading B would add a dependency on the next list to both.

### Internal choices

- **Per-gap wording.** The sentence "A list of another target in front of such a list starts its own line, as the first sentence states" does not follow from the first sentence once the `param:` list is exempt from it. Starting a line is about the gap in front of a list, and the line break that moves `[param: A]` in `[B] [param: A] void O()` is the gap *behind* `[B]`. The code decides exactly that per gap, by the list in front.
  - Recommended wording, which also carries Q1 reading A in one clause: "the phase writes a line break behind a list of another target and removes one behind a `param:` or `typevar:` list, whatever token follows."
  - The alternative keeps the current wording plus the Q1 clause. Both readings give the same output for every cell above.
- **Token enumeration.** "a modifier, a keyword, a type, or a name" does not cover a finalizer's `~`. `[param: A]⏎~C()` is joined like the rest. I recommend "whatever its first token is, such as a modifier, a keyword, a type, a name, or a finalizer's `~`", or simply dropping the enumeration. No output differs.
- **Tests for the accessor owner.** `AttributedAccessorListInsideJoinTests` already asserts the accessor placement through the full pipeline with the second-pass check (`AssertRuleResult`), tagged FMT-BREAK-024. Adding the FMT-BREAK-027 tag to those tests covers the issue's "accessor owner + second pass" ask without duplicating them. The new FMT-BREAK-027 example test covers the issue's literal input (`R`) and the non-accessor owners.

### Issue goals

The issue is `agent-filed`. None of the changes below alters visible output.

- "Spec: `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-027)" is stale. FMT-BREAK-027 now lives in `line-breaks-attributes-accessors.md`, so the goal should name that file.
- "…and the lists merged": already specified by FMT-STRUCT-029 (second paragraph) and FMT-BREAK-032. Only the placement was missing. Keep the goal as "met by the existing requirement".
- "A full-pipeline formatter test … for an accessor owner and its stability on a second pass": the existing FMT-BREAK-024 tests largely meet it (see *Internal choices*). Keep it, met by tagging plus the example test.

### Architecture findings

_None._ Placement and shape on every owner come from one predicate (`TryResolveLayoutTarget` in `Reihitsu.Core`) shared by the formatter, the analyzers, and the code fixes.

### Follow-up candidates

- The spec gap the spec author found, with more members. The lead already routes it to the register; this only adds evidence.
  - SHARED-ATTR-002 does not say that a `param:`/`typevar:` list off a parameter resolves to the parameter or type-parameter target, and RH5523-001 and RH5524-001 name only a parameter's lists.
  - Yet `scripts/apply-fix.sh --diagnostics-only RH5523 /tmp/sk4` also reports `[param: A]⏎~C()` and `[param: A]⏎event Action E1;`, at `Typevar.cs(20,5)` and `(25,5)`, "Parameter attributes must stay inline".
  - This is consistent behavior and no damage, with no corpus hit, so it goes to the register.

## thoenissen/Reihitsu#1131

### Premise

The issue is partly stale and partly real.

- **Stale:**
  - The issue's call list is out of date. Today the line-break code owners call only these from `AttributeTargetUtilities`: `GetAttributeLists` and `TryGetTokenAfterAttributeList` (`AttributeTargetFormattingRewriter`), and `IsLambdaAttributeList` and `TryResolveLayoutTarget` (`AttributeTargetFormattingShared`).
  - `TryResolveTarget`, `HaveSameTarget`, `CanMergeAttributeListGroup`, `MergeAttributeListGroup`, and `WithAttributeLists` are now called from `AttributeListShapeUtilities`. That type is a code owner of `structural-transforms.md` (FMT-STRUCT-028/-029), and the line-break rewriter reaches it only for an accessor's lists (FMT-BREAK-032).
  - The restated text "lists of different targets are never merged" is gone from FMT-BREAK-027.
  - Q1 (FMT-BREAK-012) was done per the issue's 2026-11-16 comment.
  - Q2's output (a line break behind a lambda's `[Obsolete]`) is superseded. The accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md` keeps a lambda's own lists on its line, and that question was asked of the maintainer, not decided as a rare shape. The comments carry the agent footer, so they are proposals (`sdd/policy.md`, *Issue intake*).
- **Real:** the `Uses` row of the line-break spec listed no shared requirement that FMT-BREAK-027's `Why:` relies on, and the `Why:` said "The RH55xx attribute placement rules report the same shapes" without an ID.

No caller question arises, because the issue is about spec text.

### Mechanism and candidates

_N/A._

### Breaking inputs

_N/A._ The changes are a `Why:` and `Uses` rows, enforced by the architecture tests. The spec author reports `scripts/test.sh --project architecture` at 302/302. I did not re-run it.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Specs (`line-breaks-attributes-accessors.md`, `structural-transforms.md`) | changed by the spec author |
| Code, analyzers, code fixes, rule docs | not involved |
| Tests | not involved; the architecture tests check `Uses` |

### Refuse option

Refusing means leaving the `Why:` without IDs. That costs nothing, but it leaves the issue's purpose unmet. The spec author's change is already the narrow option: it cites four IDs instead of the six the issue proposes. _No simpler option._

### Output questions

_None._

### Internal choices

- **Which shared IDs to cite.** I agree with the spec author on SHARED-ATTR-003, -004, -006, and -015.
  - I checked each cited text, and each says what the `Why:` attributes to it.
  - SHARED-ATTR-002 is correctly left out. It does not cover `param:`/`typevar:` off a parameter (the follow-up above), so citing it for the new placement would claim a backing that is missing.
  - SHARED-ATTR-020 and SHARED-ATTR-018 are phrased for the code fixes' merge.
- **One rule in two places.** FMT-STRUCT-029 and SHARED-ATTR-015 each state target identity, and one implementation backs both (`HaveSameTarget`, including the ignored `type:` list). They agree today within FMT-STRUCT-029's scope, so this is no defect of the run. I did not raise it as a cleanup, because the two texts have different scopes (a rule's report versus the formatter's merge), as the spec author argued.

### Issue goals

The issue is `agent-filed`. None of the changes below alters visible output.

- "Determine which SHARED-ATTR requirements … by tracing the calls above": the call list is stale (see *Premise*). The goal is met against today's callers.
- The issue's proposal to also cite SHARED-ATTR-001, -002, and -020: drop it, for the reasons under *Internal choices*.
- The comment's Q2 ("line break after `[Obsolete]`", SHARED-ATTR-001 reference): drop it. It is superseded by the accepted change doc.
- The comment's Q1: already met on `main`.

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond the one under #1557.

## Whole run

- No `scripts/build.sh` or `scripts/test.sh` run was made, so `timing.log` gains no entry. Only `scripts/format.sh`, `scripts/apply-fix.sh`, and `scripts/compile-fixture.sh` were used.
- Fixtures: `/tmp/sk1` (owners, one-line and accessor cases, top level, directive), `/tmp/sk2` (comments), `/tmp/sk3` (formatted output for the analyzer sweep), `/tmp/sk4` (typevar and finalizer diagnostics), `/tmp/sk5` (RH5523 fix), `/tmp/sk6` (gap trivia, multi-line list), `/tmp/sk7` (line break between attributes), `/tmp/sk8` (the issue's input).
