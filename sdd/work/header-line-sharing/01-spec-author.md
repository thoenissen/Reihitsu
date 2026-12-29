Role: spec author
Commit: cac73ff
Verdict: change doc written

The change doc of both issues is `sdd/changes/2026-12/header-element-diagnostics.md` (`Draft`). Both issues are the analyzer counterpart of FMT-BREAK-064, so they share it.

## thoenissen/Reihitsu#2252

### Changed requirements

- RH5114-001 — A using directive on the line of the header element in front of it is reported — changed
- RH5114-002 — The diagnostic is on the directive — changed
- RH5114-003 — The fix moves the directive onto its own line — changed
- SHARED-USING-010 — A split-off directive takes the scope's indentation — clarified: it covers the block's first directive
- FMT-USING-003 — One directive per line — clarified: only the `Why:`, which said that RH5114 checks only a using directive behind another one

### Examples for the tests

RH5114-001, RH5114-002, RH5114-003. The test `NoDiagnosticForExternAliasDirectives` pins the silence this change ends for the using directive; the silence for the second extern alias directive stays.

### Examples checked

New behavior is not built, so no example's new diagnostic or fix was run. Commands: `scripts/compile-fixture.sh` on every new `csharp` block with the markup removed, and `scripts/apply-fix.sh RH5114`.

- RH5114-001, block behind extern alias directives: parsed only; CS0430 for `X`, `Y`, and `Z` (extern alias not specified in a /reference option).
- RH5114-001, file-scoped head with a comment, and the brace case: compile; today not reported, which is the expected result of the brace case.
- RH5114-002, `namespace N; using System; using System.Linq;`: compiles; today only the second directive is reported.
- RH5114-003, the file-scoped pair: compiles; the output shown is not reported by today's rule.
- RH5114-003, the extern alias pair: parsed only; CS0430 for `X` and `Y`.
- RH5114-003, `namespace N; /* text */ using System;`: compiles; RH5104 reports the comment and offers its fix.

### Output questions

**1 · RH5114 · Using directives must be placed on separate lines — behind an extern alias directive or a file-scoped namespace**

Input:
```csharp
extern alias X; extern alias Y; using System;

class C
{
}
```
```csharp
namespace N; using System;

class C
{
}
```

Before (`main`): not reported.

After, A (recommended): the using directives are reported, the second extern alias directive is not.
```csharp
extern alias X; extern alias Y; {|RH5114:using System;|}

class C
{
}
```
```csharp
namespace N; {|RH5114:using System;|}

class C
{
}
```
The code fix gives:
```csharp
extern alias X; extern alias Y;
using System;

class C
{
}
```
```csharp
namespace N;
using System;

class C
{
}
```

After, B: unchanged from today; not reported.

The list in A is complete: a using directive behind a namespace's opening brace (`namespace N { using System;`) stays unreported in both options.

Why A: the formatter already puts each of these using directives on its own line, and the rule is about using directives that share a line. An extern alias directive is a different construct and would need a rule of its own.

### Internal choices

- The extern alias directive stays outside RH5114, because `sdd/README.md` (P11) gives a different construct its own rule. Alternative: widen RH5114, which its title does not cover. Question 1 shows the boundary.
- RH5114-001 to RH5114-003 are changed instead of adding requirements, because the decision and its reason are the same. Alternative: a new requirement for each token in front.
- The indentation follows SHARED-USING-010 as it stands. Where the head in front wraps (`namespace⏎    N; using System;`), the moved directive takes the four spaces of the line it stood on, as the second directive behind such a head does on `main`. Alternative: follow the head back to its first line, which is extra code in the fix for a shape people seldom write.
- `documentation/rules/RH5114.md` is unchanged: "checks whether a using directive shares a line" already covers the new reports.

### Follow-up candidates

- A new rule for an extern alias directive that shares its line with the element in front of it (`extern alias X; extern alias Y;`, `namespace N; extern alias X;`). No rule reports it; the formatter splits it (FMT-BREAK-064). It does not damage user code. No hit in this repository's `src/`; `thoenissen/Scruffy` is not in this environment and was not searched.

## thoenissen/Reihitsu#2251

### Changed requirements

- SHARED-ATTR-031 — A list of the file is also compared with the directive in front of it — added
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of a list behind a directive — added
- SHARED-ATTR-005 — A comment or directive after the list blocks the report — changed: it decides only the gap behind the list
- SHARED-ATTR-029 — A comment or directive inside the list does not withhold the placement fix — clarified
- RH5501-001, RH5503-001 — Assembly/Module attribute lists are on their own line — changed
- RH5501-003, RH5503-003 — The fix gives the list a line of its own — changed, retitled

Rule pages: *How to fix it* of RH5501 and RH5503 names the directive in front of the list.

### Examples for the tests

SHARED-ATTR-031, SHARED-ATTR-032, RH5501-001, RH5501-003, RH5503-001, RH5503-003, and SHARED-ATTR-005 for a list reported although a comment or directive stands behind it.

### Examples checked

Same commands, with `scripts/apply-fix.sh` for RH5501 and RH5503. New behavior is not built.

- RH5501-001, RH5503-001: compile; not reported today.
- RH5501-003, RH5503-003, and the two-sided example of SHARED-ATTR-032: compile; today's fix breaks only the line behind the list, as the change doc's *before* shows; the outputs shown are not reported by today's rules.
- SHARED-ATTR-031, extern alias block: parsed only; CS0430 for `X`. Every other block compiles. In the block with two lists behind the `using` line break, RH5501 reports the first list and RH5503 nothing, as shown.
- SHARED-ATTR-032, every other block: compiles; the outputs shown are not reported today.
- RH5104 reports and fixes `/* c */` and `/** c */` between `using System;` and the list, and `// c` and `/* c */` behind the list.

### Output questions

**2 · RH5501 · Assembly attributes must be on their own line, and RH5503 · Module attributes must be on their own line — behind a directive**

Input:
```csharp
using System; [assembly: CLSCompliant(true)]
class C
{
}
```
```csharp
using System; [assembly: CLSCompliant(true)] class C
{
}
```

Before (`main`): the first list is not reported. The second is reported, and its fix leaves the directive and the list on one line:
```csharp
using System; [assembly: CLSCompliant(true)]
class C
{
}
```

After, A (recommended): both lists are reported once, and the fix gives this for both:
```csharp
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

After, B: unchanged from today.

`module:` gives the same under RH5503, and so does an extern alias directive in front. That list is complete: in `[assembly: A] [module: B]`, only the first list is reported, as today.

Why A: the rules ask for a line of its own, and the formatter already gives the list one.

**3 · RH5501, RH5503 · the same, with a comment on the line**

Input:
```csharp
using System; /* a */ [assembly: CLSCompliant(true)]
class C
{
}
```
```csharp
using System; [assembly: CLSCompliant(true)] // b
class C
{
}
```

Before (`main`): not reported.

After, A (recommended): both lists are reported, and no fix is offered until the comment is moved, which the fix of RH5104 (comments must be on their own line) does.
```csharp
using System; /* a */ {|RH5501:[assembly: CLSCompliant(true)]|}
class C
{
}
```
```csharp
using System; {|RH5501:[assembly: CLSCompliant(true)]|} // b
class C
{
}
```

After, B: not reported, as for a comment between a list and the class behind it (`[assembly: A] /* c */ class C`), which stays unreported in both options.

Why A: RH5114 treats a comment between two using directives the same way, and the user sees both problems at once.

**4 · RH5501, RH5503 · the fix for a list that spans lines**

Input:
```csharp
using System.Reflection; [assembly: AssemblyMetadata("a",
                                                     "b")]
class C
{
}
```

Before (`main`): not reported.

After, A (recommended): the later lines stay as written; the formatter aligns them.
```csharp
using System.Reflection;
[assembly: AssemblyMetadata("a",
                                                     "b")]
class C
{
}
```

After, B: the later lines move with the first.
```csharp
using System.Reflection;
[assembly: AssemblyMetadata("a",
                            "b")]
class C
{
}
```

Why A: the fix changes only the line break that is missing, as the RH5114 fix does for a using directive that spans lines.

**5 · Rule pages of RH5501 and RH5503 · How to fix it**

Before (`main`):
```text
Move the declaration that follows onto the line after the attribute list, leaving the attribute alone on its own line. A code fix is offered and performs that edit for you.
```

After, A (recommended):
```text
Move the declaration that follows onto the line after the attribute list. If a `using` or `extern alias` directive stands in front of the attribute list on its line, move the list onto the line after the directive. A code fix is offered and performs these edits for you.
```

After, B: unchanged from today.

Why A: under 2 A, the page would otherwise leave out half of the fix.

### Internal choices

- The issue's proposal that the fix keeps a comment on the directive's line is dropped: SHARED-FIX-017, an unchanged requirement, withholds a fix that splits a line a comment shares with code.
- The new behavior stands in `shared/attribute-targets.md`, because RH5501 and RH5503 share it. Alternative: repeat it in both rule specs.
- SHARED-ATTR-031 covers only a list whose parent is the compilation unit. An `assembly:` list inside a namespace is a list of a declaration, is a compile error, and is judged only by the code behind it, as today.
- The gap between two lists stays with the first list. Alternative: report both, which names one shared line twice.
- `using System; [assembly: A( // c⏎1)] class C` loses the fix it has today, because the fix now also splits the comment's line (SHARED-FIX-017); the change doc states it.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: every test passes except `EveryRequirementOfAnEnforcedSpecIsCovered`, which names SHARED-ATTR-031 and SHARED-ATTR-032 until their tests exist.
- No diagnostic or code-fix text changes: the messages and titles already fit the new reports.
- Neither shape needs a special case or a refusal in the formatter, so declaring a shape unsupported is not an option here.
- The formatter's output does not change; both issues' statements about it are outdated, as `00-lead.md` records.
