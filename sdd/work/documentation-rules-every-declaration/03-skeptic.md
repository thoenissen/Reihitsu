Role: skeptic
Commit: 674614d (spec diff and change doc of 85a4fc1; code as on `origin/main`)
Verdict: output question

The change is right and needs no narrowing. Before the tests are written, both output questions of `02-spec-author.md` need the corrections below, and the draft needs two amendments (*Internal choices* 1 and 2). No prompt or handover carried an intended fix that had to be ignored.

## Premise

Real. All statements were run with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike, and with `dotnet build` of a project outside the repository with `GenerateDocumentationFile` (SDK 11.0.101).

- The causes are two: the registered kinds (`DocumentationAnalysisUtilities.ParameterOwnerKinds`, `TypeParameterOwnerKinds`; RH8202 registers property and indexer itself), and the early return of RH8102 and RH8109 when the declaration has no parameter or type parameter. RH8202 also returns for an explicit implementation (`NeedsDocumentation`).
- Reached by every caller: these are analyzers, so any source file.
- The maintainer's decision exists: the closing comments of thoenissen/Reihitsu#1195 (Q2) and thoenissen/Reihitsu#1199 (Q3) name option A and this issue.
- The boundary of SHARED-DOC-020 holds. The compiler writes an entry for a file-local type and its members, a static constructor, each variable of `public static int A, B;`, a private member, an extension block without a named receiver, and every part of a partial type or member. A comment on a positional record parameter gets CS1587 and has none.
- The compiler agrees with the draft on the member of an extension block: `<typeparam name="T">` and `<param name="values">` on `Reset()` and on a property inside `extension<T>(List<T> values)` get CS1711 and CS1572.
- `union Named(int a, string b)` does not compile (CS1073), so a union never has a named case type. `<param name="circle">` on a union ends the documentation build with CS1569.
- This repository's `src/` holds no shape that the change would newly report (heuristic text search over all `///` blocks), so the self-hosting scan is not expected to change.

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Failure classes: FC-002 and FC-003 (position of `value`, with and without a setter), FC-015 and FC-016 (kind lists and `GetParameters` shared with rules that must not change), FC-024 (partial, explicit, file-local), FC-007 and FC-008 (RH8202 fix on new kinds), FC-031 (XML summaries of `ParameterOwnerKinds` and the analyzers that name "parameter-bearing" declarations). FC-013 and FC-014 do not apply: the content of comments is not judged by the formatter. FC-046: the pairing stays linear.

Matrices: only *Parents of the handled node* applies; its axis here is the declaration kind. *Trivia in a gap* and the token matrices do not: the fix's edit is unchanged.

**Declarations that must newly report** (every kind of SHARED-DOC-020, per rule). None found, unless named:

| Input | Expected | Existing test |
|---|---|---|
| each kind of SHARED-DOC-020 with the elements it was silent on (change doc 1 to 6) | reported | none found |
| `<param>` on a union, RH8102 and RH8103 | reported | `VerifyNoDiagnosticForParamElementOnUnion`, `VerifyNoDiagnosticForParamElementWithoutNameOnUnion` pin the old output |
| a part of a partial union without the case list, `<typeparam name="T">` | RH8109 on each part | none found |
| `file class`, static constructor | reported | none found |
| `/// <param name="z">` and `<value>` on `public static int A, B;` | one diagnostic per element, not one per variable | none found |
| `<param name="wrong">` on two extension blocks `extension(int value)` that the compiler merges | reported on each block (CS1572 on each) | none found |
| partial method: `<param name="q">` on the definition `Two(int a)`, a comment on the implementation too | reported on the definition | none found; already reported today |
| partial method `Run(int a)` / `Run(int b)`, `<param name="a">` on both | reported on the second only | none found; already so today |
| `public partial int Size { get; set; }`, `<param name="value">` on both parts | not reported | none found |
| `private set` | `value` not reported | none found |

**Rules that must stay silent, because they share a list or a helper with a changed rule:**

| Input | Expected | Existing test |
|---|---|---|
| indexer with `set`, documented `index`, no `<param name="value">` | RH8101 not reported | none found (its indexer test is get-only) |
| `<param name="x"></param>` on an interface, a property, an enum member, an extension block, a union | RH8104 not reported | none found |
| `<typeparam name="T"></typeparam>` on a constructor, a property, an enum | RH8111 not reported | none found |
| `<summary></summary>` on an extension block | RH8030 not reported | the RH8030 test "a summary without text on an extension declaration is not reported" |
| `<inheritdoc/>` on an enum member and on an extension block | RH8203 not reported | none found |

**RH8202 fix**: `/** <value>x</value> */` on one line with the declaration, a `<value>` that is the only element, one spread over lines above an attribute and `#if`, and one behind code. All converge on a property today (5 fixes, LF and CRLF, no other text lost). The fix reads only the comment, so one test on a new kind (RH8202-003, new example) and a Fix All over an enum member, a type, and a method are enough.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8102, RH8103, RH8109, RH8110, RH8202 analyzers | must change |
| RH8101, RH8104, RH8108, RH8111, RH8030, RH8203 | must stay; they share `ParameterOwnerKinds`, `TypeParameterOwnerKinds`, `GetParameters`, `DocumentableDeclarationKinds`, or `SummaryDocumentationKinds` |
| RH8202 code fix and its Fix All | must stay; it already works on any declaration |
| `Reihitsu.Core`, formatter phases, CLI, Playground | not involved |
| Resource texts | must stay; no message names a declaration kind |
| Rule pages of the five rules | must change (output question 2) |
| Tests | must change |

## Refuse option

_None_ that is worth it. Refusing means keeping the kind lists, which thoenissen/Reihitsu#1195 Q2 and thoenissen/Reihitsu#1199 Q3 rejected. The requested change is small (one kind list, two dropped early returns, the receiver of an extension block, the setter's `value`), needs no new type, and only an analysis runs it. No unsupported shape is an option: the formatter does not judge these elements.

## Output questions

Both replace the question of the same number in `02-spec-author.md`.

**1 · RH8102 · Element parameter documentation must match element parameters — `value` that does not stand directly behind the parameters**

The draft's three rows miss three members of the class: a parameter without an element in front of `value` (the shape most likely in real code), `value` twice, and `value` behind an element without a name. Options as in the draft; the rows are now complete.

Input:
```csharp
public class C
{
    /// <summary>
    /// Item
    /// </summary>
    /// <param name="value">New item</param>
    public int this[int index] { get => index; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="value">New item</param>
    /// <param name="index">Index</param>
    public int this[long index] { get => 0; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="x">Column</param>
    /// <param name="value">New item</param>
    public int this[int x, int y] { get => 0; set { } }

    /// <summary>
    /// Size
    /// </summary>
    /// <param name="other">Other</param>
    /// <param name="value">New size</param>
    public int Size { get; set; }

    /// <summary>
    /// Width
    /// </summary>
    /// <param name="value">New width</param>
    /// <param name="value">New width again</param>
    public int Width { get; set; }

    /// <summary>
    /// Height
    /// </summary>
    /// <param>Unnamed</param>
    /// <param name="value">New height</param>
    public int Height { get; set; }
}
```

| Comment | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `this[int index]`: only `value` | RH8102 on `value` | RH8102 on `value` | not reported |
| `this[long index]`: `value`, `index` | RH8102 on both | RH8102 on both | not reported |
| `this[int x, int y]`: `x`, `value` | RH8102 on `value` | RH8102 on `value` | not reported |
| `Size`: `other`, `value` | not reported | RH8102 on both | RH8102 on `other` only |
| `Width`: `value`, `value` | not reported | RH8102 on the second | not reported |
| `Height`: unnamed, `value` | not reported | RH8102 on `value` | RH8102 does not report |

A treats `value` as the last parameter, so its position counts. B never reports `value` where a setter exists and pairs the other elements as if it were not there. The rows are complete. Already decided and the same under both: `index` followed by `value`, and `value` alone on a property, are not reported. RH8103 reports the unnamed element of `Height` under both.

Why A: it is what the rule does for every other parameter; `M(int value)` with `value` twice, and `M(int index, string value)` with only `value`, are reported today.

For the lead: answer 4A as recorded says "`<param name="value">` is not reported on a property with a `set` or `init` accessor". Under A, the last three rows depart from that wording, so the question must be asked, not decided from 4A.

**2 · Rule pages of RH8102, RH8103, RH8109, RH8110, and RH8202 — the wider scope in the text**

Two of the draft's texts are wrong or incomplete, so option A should carry these instead; its other rows stay as in section 9 of the change doc:

| Page | After, draft | After, A (recommended) |
|---|---|---|
| RH8202, *Why is this a problem?* | "On any other declaration, such as a method or a class, the tag describes a value that does not exist." | "On a field, a constant, or an enum member, the tag repeats the summary just the same; on any other declaration, such as a method or a class, it describes a value that does not exist." |
| RH8102, *Description* | "A `<param>` tag on a declaration that has no such parameter, such as a class, a property, or a field, is reported as well." | the same, followed by "The `value` of a `set` or `init` accessor counts as the last parameter of its property or indexer." (under 1B: "A `<param>` tag for the `value` of a `set` or `init` accessor is not reported.") |

After, B: only the page of RH8202 changes, with the text of the first row.

Why A: a constant, a field, and an enum member do have a value, and a page that names a property as having no parameter but not the exception for `value` contradicts what the rule does.

## Internal choices

1. **`__arglist` (SHARED-DOC-015, list instead of cause).** "A parameter without a name, such as the receiver of `extension(string)`, still takes its position, and every name differs from it" also covers `__arglist`. Input: `<param name="a">` and `<param name="__arglist">` on `public static void Named(int a, __arglist)`. Today: not reported, because the token text is compared; the compiler gives CS1572; the new sentence demands RH8102 on the second element, and the change doc does not list that change. Any other name there is already reported. Recommended: keep the sentence, name `__arglist` in it, and list the input in section 1 of the change doc; the reason of thoenissen/Reihitsu#1195 Q2 (the element documents something that does not exist) gives exactly this output, so the case follows an answered pattern and is recorded as such. Alternative: restrict the sentence to the receiver and exclude `__arglist` from the coverage; the output stays as today.
2. **RH8202-001, *Why*.** "On any other declaration it describes a value the declaration does not have" is false for the constant `Limit` in the requirement's own example and for an enum member. Recommended: the wording of output question 2. No diagnostic changes.
3. **SHARED-DOC-020 and merged extension blocks.** Its cause is "a documentation entry of its own". Extension blocks that the compiler merges share one entry (SHARED-DOC-013), as the parts of a partial type do; only the parts are named. Recommended: name merged extension blocks in the same sentence as checked one by one. The output is not in question: answer 2A covers every extension block, and the compiler warns on each.
4. **`<param name="value">` on `extension(string)`** follows answer 2A, as the spec author says (confirmed: CS1572). It is not yet recorded in `00-lead.md` as following an answered pattern. The same holds for the extension-block member that names the receiver (thoenissen/Reihitsu#1195 Q2).
5. **SHARED-DOC-021 and RH8101.** The title "The `value` of a setter is a parameter" can be read as if RH8101 required its description. The text limits it to rules that pair elements. Recommended: one sentence that a missing description of `value` is not reported, which is today's output.

## Issue goals

None to drop. The "Done when" items (tests, rule pages, change doc) serve the purpose. Option B of output question 2 would leave "the rule pages state the scope" unmet for four pages. Extension blocks, enum members, unions, and `value` go beyond the issue's instances and are answered.

## Architecture findings

The pairing of SHARED-DOC-015 is written twice, in `RH8102…Analyzer.OnDeclaration` and `RH8109…Analyzer.OnDeclaration`, with the same loop and comparison; the run changes both the same way (no early return for a declaration without parameters). They agree today. The name filter of SHARED-DOC-016 is likewise written in RH8103 and RH8110. Neither is in `squad/deferred/` (`param-name-matching-copies.md` covers RH8032, RH8033, RH8101, and RH8108). One shared helper would hold the rule once.

## Follow-up candidates

- **RH8104 · an empty description that RH8102 now accepts.** Reached by any source file; damages no user code; no corpus hit in `src/`, `thoenissen/Scruffy` not searched. Input: `<param name="value"></param>` on `public static int Size { get; set; }` and `<param name="values"></param>` on `extension(int values)`. Before (`main`): not reported by RH8101, RH8102, RH8104, or RH8032; `<param name="value"></param>` on `Run(int value)` is reported by RH8104. After, A (recommended): RH8104 on both elements. After, B: unchanged. Why A: the element is as empty as on a method. The change leaves this output as it is; the change doc's reason for not widening RH8104 ("most elements they would newly judge are already reported") does not hold for these two.
