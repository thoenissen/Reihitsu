Role: spec author
Commit: 6b39009
Verdict: change doc written

Change doc `sdd/changes/2027-01/type-closing-brace-semicolon.md` (Draft), spec `sdd/specs/analyzer/RH3108.md`, rule page `documentation/rules/RH3108.md`. `RH3108` is the next free number on `main`; the final number is the lead's to request.

## Changed requirements

- RH3108-001 — A semicolon behind a declaration's closing brace is reported — added
- RH3108-002 — The semicolon of an empty declaration is reported beside other rules — added
- RH3108-003 — A semicolon that another build can read differently is not reported — added
- RH3108-004 — The diagnostic is on the semicolon — added
- RH3108-005 — The fix removes the semicolon — added
- RH3108-006 — What stands behind the semicolon on its line follows the closing brace — added
- RH3108-007 — No fix where a comment or a directive stands in front of the semicolon — added
- FMT-STRUCT-031 — one sentence of its Why (no rule reports the semicolon) — wording only, output unchanged
- RH3102 — second non-goal points to RH3108 — wording only

## Examples for the tests

RH3108-001, RH3108-002, RH3108-003, RH3108-005, RH3108-006, RH3108-007. RH3108-004 refers to the example of RH3108-001. RH3108-002 needs a run with C# 11 and one with C# 12 or later.

## Examples checked

Every `csharp` block of the spec and the change doc, marks stripped, in a fixture directory outside the repository. The rule does not exist, so no diagnostic or fix of it was run.

- All blocks: `scripts/compile-fixture.sh` — 25 of 25 compile. The empty types of RH3108-002 also compile with `--lang-version 11`; that RH5412 is silent there was observed for `01-spec-author.md`.
- RH3108-003, RH3108-007, and the two change-doc blocks with conditional directives: also compile with `X` and `DEBUG` defined.
- RH3108-001, RH3108-003, RH3108-007: `scripts/format.sh` removes exactly the semicolons the examples mark and keeps the ones they say are not reported.
- RH3108-005, RH3108-006, RH3108-007: removing each marked semicolon with the whitespace in front of it, by a script, gives the "after" blocks exactly. Whole-document formatting of the same inputs differs as the spec says: blank line in front of `int _y;`, `class D;`, and a line of its own for `class B`.
- RH3108-007: `scripts/apply-fix.sh --diagnostics-only RH5104` reports `// c` behind `B`'s brace and not the comment below `F`.
- Non-goal: `void M() { };` and `int P { get; set; };` give CS1597.
- Rule page: `RuleDocumentationExampleTests` fails for it with `NoMatchingAnalyzer` only.

`scripts/test.sh --project architecture`: 372 pass, 3 fail, each only because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._ Every visible output change in the change doc carries a maintainer answer. One case is derived from the answers and is for the lead to confirm and record as covered: a semicolon that starts its line, with a declaration behind it.

```csharp
class A
{
    int _x;
}
; class B
{
    int _x;
}
```

gives (RH3108-006):

```csharp
class A
{
    int _x;
} class B
{
    int _x;
}
```

Answer 1A removes the semicolon "with the line break in front of it", question 4 states that the fix is offered whenever only whitespace and line breaks stand there, and 5A gives the following declaration no line of its own. Together they give this output only. Question 5 showed only the semicolon on the brace's line. If the lead does not read the answers as covering this case, it is an output question with the alternative that the line break stays and `class B` keeps its own line; only the second example of RH3108-006 and the matching change-doc entry would change.

## Internal choices

- RH3108-003 refers to FMT-STRUCT-031 (*Another build*) for the boundary instead of stating it again. Alternative: an own list of directive positions, which could drift apart.
- RH3108-003 relies on the last sentence of SHARED-DIAG-008's first paragraph (a rule may leave a shape with a directive unreported for a reason that holds in every build configuration). Alternative: name RH3108 there as an exception; not needed, so SHARED-DIAG-008 is unchanged.
- RH3108-007 states its condition as "anything but whitespace and line breaks", not as a list of comment and directive kinds. A `#region` in front of the semicolon is therefore reported without a fix, as any directive is (answer 4A), although the formatter refuses such a file (FMT-UNSUP-023).
- `}; // note` is left to SHARED-FIX-017; RH3108-007 only points to it.
- The type names in `Code owners` are proposals: `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer` and `…CodeFixProvider`.
- The package README row, the `.editorconfig` severity, the `Reihitsu.sln` entry, and the resource strings of the new rule are left to the implementer (`squad/roles/implementer.md`). The texts are in the change doc.

## Architecture findings

_None._

## Follow-up candidates

_None._
