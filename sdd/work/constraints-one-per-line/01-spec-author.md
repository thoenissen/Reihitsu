Role: spec author
Commit: ee7a2ab
Verdict: change doc written

The full draft, on the maintainer's six answers (`00-lead.md`, batch 1). It replaces the shape questions this file held before (commit 00b202b). RH5128 to RH5130 are provisional numbers. The prompt carried no intended fix and no suspected cause. Four output questions are open for the second batch; the draft is written on the recommended option of each, and the change doc stays `Draft`.

Files:

- `sdd/changes/2027-01/constraint-lines.md`
- `sdd/specs/analyzer/RH5128.md`, `RH5129.md`, `RH5130.md`
- `documentation/rules/RH5128.md`, `RH5129.md`, `RH5130.md`
- rows or wording in `sdd/specs/README.md`, `sdd/specs/requirement-ids.txt`, `src/Reihitsu.Analyzer.Package/README.MD`, the `Why` of FMT-BREAK-037, and the non-goals of RH5107, RH5110, and RH5125

Not written, because they belong to the implementer: the resource entries of the new rules (the texts are in the change doc, *Texts*), `.editorconfig`, and the rule pages' entries in `Reihitsu.sln`.

## Changed requirements

- RH5128-001 to RH5128-005 — first constraint below the colon: what is reported, comment or directive behind the colon, location, fix, syntax error — added
- RH5129-001 to RH5129-006 — constraints sharing a line: what is reported, comments and directives, location, fix, withheld fix, syntax error — added
- RH5130-001 to RH5130-005 — comma below its constraint: what is reported, comment or directive in front of the comma, location, fix, syntax error — added
- FMT-BREAK-037 — only its `Why`, which named the layout a formatter-only decision; no output change — clarified

## Examples for the tests

Every example of RH5128-001, -002, -004, -005; RH5129-001, -002, -004, -005, -006; and RH5130-001, -002, -004, -005. RH5128-003, RH5129-003, and RH5130-003 refer to the examples of their -001. The change doc holds further combined examples.

## Examples checked

The rules do not exist on `main`. To check the examples against a build, a throwaway prototype of the three rules was written in a clone outside the repository, on the existing formatter without any change to it. It is not part of the branch and is no proposal for the implementation.

- Every `csharp` example of the three specs and the change doc (36 examples; an input and its result count as one) was extracted from the written files, with its `{|RH####:…|}` marks as the expected diagnostics.
- `scripts/compile-fixture.sh`: every input and result compiles, except the four syntax-error examples (RH5128-005, RH5129-006, RH5130-005, and the one of the change doc), which do not parse by intent (`int _broken = ;`, CS1525).
- `scripts/apply-fix.sh --diagnostics-only` per rule on the prototype: reported spans equal the marks in every example, and "is not reported" examples give none.
- `scripts/apply-fix.sh` per rule on the prototype, LF and CRLF: every result equals the example's second block (LF compared), and every "no code fix is offered" example gives no fix. The examples of the change doc that mix the rules were checked by applying the three fixes one after the other.
- Rule pages: each *Violation* compiles, and its own rule's fix gives the *Correction*.
- `scripts/test.sh --project architecture` on the branch: 372 passed, 3 failed. All three are about the missing implementation: `EveryCodeOwnerNamesAnExistingType`, `AnalyzerSpecHeaderMatchesItsRule`, and `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

Blocks leave out the surrounding `class C { … }` and the method's `{ }`. Each rule is named by its provisional number.

### 1 · RH5130 · Comma must be on same line as previous constraint — comment or directive in front of the comma

Input:
```csharp
void M<T>()
    where T : class // c
              , new()

void N<T>()
    where T : class
#pragma warning disable CS0168
              , new()
```

Before (`main`): not reported. The formatter leaves the file unchanged and reports it: `unsupported syntax: a comment or directive between a list element and the comma behind it. The file was left unchanged.`

After, A (recommended) — reported, no code fix offered:
```csharp
void M<T>()
    where T : class // c
              {|RH5130:,|} new()

void N<T>()
    where T : class
#pragma warning disable CS0168
              {|RH5130:,|} new()
```

After, B — not reported, as the issue proposes.

The neighbours are the same under both options: `class /* c */, new()` is not reported, and a comma with only a line break in front of it is reported and fixed.

Why A: RH5125 reports the same comma of an argument list, and the diagnostic tells the author which comma makes the formatter refuse the file. RH5107 stays silent for parameters.

### 2 · RH5129 · Constraints should either all be on one line or each on its own line — constraints on one line below a comment or a directive

Input:
```csharp
void M<T>()
    where T : // c
              class, new()

void N<T>()
    where T // c
        : class, new()
```

Before (`main`): not reported. The formatter puts `new()` on its own line in both.

After, A (recommended) — not reported.

After, B — reported on `class, new()`, and the fix writes:
```csharp
void M<T>()
    where T : // c
              class,
              new()

void N<T>()
    where T // c
        : class,
          new()
```

The neighbour is the same under both options: `where T : // c⏎ class, IDisposable,⏎ new()` is reported and fixed, because its constraints themselves are only partly wrapped.

Why A: all constraints stand on one line, as the title asks; RH5127, RH5102, and RH5109 treat their lists the same way.

### 3 · RH5128, RH5129, and RH5130 · A file with a syntax error

Input:
```csharp
int _broken = ;

void M<T>()
    where T :
        class, IDisposable
        , new()
```

Before (`main`): only the compiler error.

After, A (recommended) — only the compiler error; the three rules report once the error is gone.

After, B — the three rules report here as well, without a code fix:
```csharp
void M<T>()
    where T :
        {|RH5129:{|RH5128:class|}, IDisposable
        {|RH5130:,|} new()|}
```

Why A: an error can make the parser end a list at the wrong place; RH5125, RH5126, and RH5127 stay silent there, while RH5101 and RH5102 report.

### 4 · RH5128, RH5129, and RH5130 · Texts

| Text | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| RH5128 title and message | none | `The first constraint should be on the same line as the colon` | as A |
| RH5128 code fix | none | `Move the first constraint to the same line` | `Normalize constraint layout` |
| RH5129 title and message | none | `Constraints should either all be on one line or each on its own line` | as A |
| RH5129 code fix | none | `Place each constraint on its own line` | `Normalize constraint layout` |
| RH5130 title and message | none | `Comma must be on same line as previous constraint` | as A |
| RH5130 code fix | none | `Move comma` | `Normalize constraint layout` |

The table is complete.

Why A: the wording is that of the rules for arguments (RH5125 to RH5127) with the word exchanged. B says instead that every fix lays out the whole clause.

## Internal choices

- RH5129 states the layout (RH5129-004) and the withheld fix (RH5129-005) for all three rules; RH5128-004 and RH5130-004 refer to it. Alternative: a new `shared/` spec. RH5126 and RH5127 are written the same way.
- The construct of the fix is the `where` clause, not the declaration, so the `where` keyword and the other clauses keep their place. Alternative: lay out the whole declaration, as RH5110 does, which would change code no diagnostic of these rules is about.
- Listed in the change doc and decided by the answers, in my reading; the lead checks that:
  - A conditional directive does not withhold the fix (answer 6): its line and the excluded code stay, and only whitespace changes.
  - `where T :⏎ // c⏎ class, IDisposable,⏎ new()` gets a blank line between the colon's line and the comment (answer 6). Whole-document formatting writes the same.
  - A constraint that has no room when moved as one piece is formatted (answer 5). This is the existing FMT-PIPE-035 behavior of the fixes for parameters and arguments; it needs a comment or a directive inside the constraint, so it is rare.
- `class, /* c⏎ d */ new()` is not reported, because SHARED-COMMENT-012 puts `new()` on the line on which the comment starts.

## Follow-up candidates

- **A wrapped type parameter list is reported by no rule** (new-rule candidate, P11; outside the issue). Input `class B<T,⏎        U, V>`; the formatter joins it to `class B<T, U, V>`, and RH5107, RH5108, and RH5109 stay silent. It damages no user code; no corpus hit. By the follow-up filter: deferred register.
- **The column of a wrapped constraint is reported by no rule** (new-rule candidate, P11; a non-goal of the three specs). `where T : class,⏎    new()` keeps its column without a diagnostic; the formatter aligns `new()` under `class`. RH5203 reports the same mistake in a call, and the deferred register already holds it for attribute arguments (`wrapped-attribute-argument-column-unreported.md`). It damages no user code; no corpus hit. By the follow-up filter: deferred register.
