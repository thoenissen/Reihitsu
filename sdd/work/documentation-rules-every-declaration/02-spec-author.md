Role: spec author
Commit: ea68da0 (specs and code the statements were derived from)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/documentation-rules-every-declaration.md` (`Status: Draft`). Two output questions are open below; neither blocks the skeptic. Question 1 has to be answered before the test implementer finishes the tests of SHARED-DOC-021.

## Changed requirements

- SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented — added
- SHARED-DOC-021 — The `value` of a setter is a parameter — added
- SHARED-DOC-015 — Parameter descriptions follow the order of the parameters — changed (declarations without parameters, partial parts, unions, unnamed receivers)
- SHARED-DIAG-004 — A partial declaration is one declaration — changed (second paragraph names the elements of one part's documentation comment)
- RH8102-001 — changed; the union non-goal is removed
- RH8103-001 — changed; the union non-goal is removed
- RH8109-001 — changed
- RH8110-001 — changed
- RH8202-001 — A `<value>` element is reported — changed, retitled (was "… on a property or indexer is reported")
- RH8202-003 — clarified by an example (the fix on a method and an enum member)

Rule pages RH8102, RH8103, RH8109, RH8110, and RH8202 are updated. No resource text changes.

## Visible output changes and the answers that cover them

| Change doc section | Covered by |
|---|---|
| 1 RH8102, RH8109 without parameters | thoenissen/Reihitsu#1195 Q2, option A (before the run). This includes the member of an extension block that names the receiver or the block's type parameter: such a member does not declare them, the compiler warns (CS1572, CS1711), and RH8102 already reports it on a method that has a parameter |
| 2 RH8103, RH8110 on further kinds | thoenissen/Reihitsu#1195 Q2, option A |
| 3 RH8202 on every declaration | thoenissen/Reihitsu#1199 Q3, option A; explicit implementations by thoenissen/Reihitsu#1199 Q1 |
| 4 Enum member | answer 1A |
| 5 Extension block | answer 2A; `<param name="value">` on `extension(string)`, whose receiver has no name, is not in the question's input and follows its reason: it describes nothing the block has, and the compiler warns (CS1572) |
| 6 Union | answer 3A for RH8102 and RH8103; RH8109 and RH8202 by thoenissen/Reihitsu#1195 Q2 and thoenissen/Reihitsu#1199 Q3 |
| 7 `<param name="value">` | answer 4A; the indexer row by thoenissen/Reihitsu#1449 (P8b) and decision 1 |
| 8 Part of a partial type | answer 5A |
| 9 Rule pages | **not covered** — output question 2. The answers decide what is reported, not the wording |

Not listed in the change doc because undecided: `value` in another position — output question 1.

## Examples for the tests

SHARED-DOC-015, SHARED-DOC-020, SHARED-DOC-021, RH8102-001, RH8103-001, RH8109-001, RH8110-001, RH8202-001, RH8202-003.

Existing tests that pin the reversed union output: `VerifyNoDiagnosticForParamElementOnUnion` (RH8102) and `VerifyNoDiagnosticForParamElementWithoutNameOnUnion` (RH8103); answer 3A decides their new values.

## Examples checked

Every `csharp` block of SHARED-DOC-015, -020, and -021, of the five rule specs, and of the change doc (47 blocks, markers stripped, one file each, outside the repository):

- `scripts/compile-fixture.sh --lang-version preview`: 47 compiled, 0 with errors.
- `scripts/apply-fix.sh --diagnostics-only` for each of the five rules, LF and CRLF: no parse error, no analyzer failure. Every diagnostic reported today is marked in its example, except RH8102 on `value` behind `index` on the indexer with a setter (SHARED-DOC-021, change doc 7), which the change removes. Every input block of change doc sections 1 to 6 and 8 is not reported today.
- `dotnet build` with `GenerateDocumentationFile`, each block on its own: every named element marked RH8102 or RH8109 gets CS1572 or CS1711, and no unmarked one does, apart from differences that are intended: the unmarked input blocks of the change doc, elements in the wrong order (the compiler does not check order), a nested `<param>`, `<typeparam name="">` (RH8110), and a union, where a named `<param>` ends the build with CS1569 instead.
- The unreported comments of SHARED-DOC-020 (namespace, accessor, parameter, local function): CS1587 for each.
- RH8202-003, new example, and change doc 3: the fix output is the input without the `<value>` lines and compiles. The fix cannot be run there before the diagnostic exists.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed as expected until the tests exist: `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-DOC-020 and SHARED-DOC-021. The rule-page tests (`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`): 7 passed.

## Output questions

**1 · RH8102 · Element parameter documentation must match element parameters — `value` that does not stand directly behind the parameters**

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
    /// Size
    /// </summary>
    /// <param name="other">Other</param>
    /// <param name="value">New size</param>
    public int Size { get; set; }
}
```

| Comment | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| indexer, only `value` | RH8102 on `value` | RH8102 on `value` | not reported |
| indexer, `value` before `index` | RH8102 on both | RH8102 on both | not reported |
| property, `other` before `value` | not reported | RH8102 on both | RH8102 on `other` only |

A treats `value` as the last parameter, so its position counts. B never reports `value` where a setter exists and pairs the other elements as if it were not there. The rows stand for every comment in which `value` is anywhere but directly behind the parameters.

Why A: it is what the rule does for every other parameter; `SetSize(int value)` with the elements `other` and `value` is reported on both today.

For the lead: touches SHARED-DOC-015 and SHARED-DOC-021, whose coverage sentence leaves these comments out until the answer. Answer 4A shows only a lone `value` on a property, and thoenissen/Reihitsu#1449 only says that the element is not surplus, so neither decides it.

**2 · Rule pages of RH8102, RH8103, RH8109, RH8110, and RH8202 — the wider scope in the text**

Before and after: the table in section 9 of the change doc, which is complete.

After, A (recommended): the texts of that table.

After, B: only the page of RH8202 changes, because its "properties and indexers" becomes wrong; the other four pages stay as they are.

Why A: on a declaration without parameters, the advice to rename or reorder the tag, or to add a name, does not help; the reader has to remove it.

## Internal choices

- One shared requirement (SHARED-DOC-020) names the declarations by the compiler's documentation entry, and the five rules reference it. Alternative: a list of kinds in each rule spec.
- The setter's `value` is a requirement of its own (SHARED-DOC-021), because its reason differs from that of the pairing. Alternative: a paragraph in SHARED-DOC-015.
- SHARED-DIAG-004 names the elements of one part's documentation comment as independently written text, so answer 5A does not contradict its first paragraph. Alternative: state it only in SHARED-DOC-020.

## Follow-up candidates

_None._ For the issue manager: this change carries out two items of thoenissen/Reihitsu#1449, `<param name="value">` on an indexer with a setter and RH8202 on explicit interface implementations.
