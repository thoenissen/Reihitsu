Role: spec author
Commit: 6969eb6
Verdict: change doc written

One output question is open (below). It blocks no test of a decided case: the case is left out of the specs.

Change doc: `sdd/changes/2026-12/spacing-rules-cover-token-pairs.md`, `Status: Draft`. It stands under `2026-12`; when the run merges in January, it moves to `sdd/changes/2027-01/`, and its two links to `2026-12/` docs change with it.

## Changed requirements

- RH6001-001 — A statement keyword or a `when` glued to its parenthesis is reported — changed (title too)
- RH6001-002 — A separated keyword and other keywords are not reported — changed (`when!b` and `case`, `await`, `is`, `not`, `and`, `or`, `in` stated)
- RH6001-004 — example only
- RH6006-002 — One diagnostic per side of a parenthesis — changed (title too)
- RH6006-003 — changed (covers the front side)
- RH6006-004 — Whitespace in front of an argument list or a parameter list is reported — added
- RH6006-005 — Whitespace between a keyword and the parenthesis it owns is reported — added
- RH6006-006 — Whitespace in front of another parenthesis is not reported — added
- RH6007-002 — One diagnostic per side of a bracket — changed (title too)
- RH6007-003 — changed (covers the front side)
- RH6007-004 — Whitespace in front of a bracket that belongs to what it follows is reported — added
- RH6007-005 — Whitespace in front of another bracket is not reported — added
- RH6009-001, RH6009-002 — wording or examples only; the examples of 001 no longer hold a `{1`
- RH6009-003 — The diagnostic is on the brace — changed (one diagnostic for both sides)
- RH6009-004 — The fix inserts the missing spaces — changed (title too)
- RH6009-005 — An opening brace glued to the character behind it is reported — added
- RH6009-006 — Each side of the brace is decided on its own — added
- RH6016-001 — changed (`::`); RH6016-002, RH6016-004 — examples only
- RH6026-001 to RH6026-004 — added, new rule "Keywords must be preceded by a space"
- RH6027-001 to RH6027-004 — added, new rule "Range operators must be spaced correctly"

Non-goals or pointers only: RH5602, RH6015, RH6024, RH6025, `shared/comment-spacing.md`, `shared/operator-spacing.md`.

Rule pages: RH6001, RH6006, RH6007, RH6009, RH6016 changed; RH6026, RH6027 new.

### Texts

No `<value>` of an existing entry changes. The new rules' entries, for the implementer:

| Rule | Title and message | Code-fix title |
|---|---|---|
| RH6026 | Keywords must be preceded by a space | Fix space in front of keyword |
| RH6027 | Range operators must be spaced correctly | Fix range operator spacing |

### Places that carry a provisional number

Two numbers are needed in total: RH6026 and RH6027. Written by this pass:

- file names: `sdd/specs/analyzer/RH6026.md`, `RH6027.md`; `documentation/rules/RH6026.md`, `RH6027.md`
- inside those four files: title, `ID prefix`, code owner type names, requirement IDs, marks (`{|RH6026:`, `{|RH6027:`), the property table of the pages
- `sdd/specs/requirement-ids.txt`: RH6026-001 to -004, RH6027-001 to -004
- `sdd/specs/README.md`: two rows, with the type names
- `sdd/specs/analyzer/RH6001.md`: non-goal (RH6026)
- `sdd/specs/analyzer/RH6016.md`: non-goal (RH6027)
- `sdd/specs/analyzer/RH6024.md`: non-goal (RH6027)
- `sdd/specs/analyzer/RH6025.md`: non-goal (both)
- `sdd/specs/analyzer/RH5602.md`: non-goal, the range "RH6001 to RH6027"
- `sdd/specs/shared/comment-spacing.md`: non-goal (both)
- `sdd/specs/shared/operator-spacing.md`: non-goal (RH6027)
- `sdd/changes/2026-12/spacing-rules-cover-token-pairs.md`: header, What, marks, texts table, Decisions, Alternatives
- this handover and `01-spec-author.md`, which are deleted with `sdd/work/`

Two of them name a range, "RH6001 to RH6027" (RH5602) and "RH6001 to RH6024, RH6026, and RH6027" (RH6025, `comment-spacing.md`), so numbers that do not follow RH6025 directly change the wording there, not only the digits.

The later roles add further places: analyzer, code-fix, and test type and file names, the two `*.resx` files and `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln`, the package `README.MD`, and `RuleSeverityTests`.

## Examples for the tests

RH6001-001, RH6001-002, RH6001-004, RH6006-002 to RH6006-006, RH6007-002 to RH6007-005, RH6009-001 to RH6009-006, RH6016-001, RH6016-002, RH6016-004, RH6026-001 to RH6026-004, RH6027-001 to RH6027-004.

Inputs that are easy to miss: two opening braces next to each other (RH6009-004, one by one and with Fix All); a `when` glued on both sides (RH6026-003); a range in front of `switch` and next to a dot (RH6026-001, RH6027-002); form feed and no-break space in front of a keyword (RH6026-001), which no block shows.

Existing test values the change makes stale: the expected fix results in the RH6009 test class that hold `new int[] {1 }` (it now becomes `new int[] { 1 }`), and inputs there and elsewhere that leave a `{` glued behind or a space in front of a `(` or `[` unmarked while they verify RH6006, RH6007, RH6009, or RH6016. They follow from the decided outputs of questions 1, 3, 7, and 9.

## Examples checked

All fixtures lay outside the repository, one file per code block, marks removed, `→` written as a tab and `·` as a space.

- **Compile** — `scripts/compile-fixture.sh` on all 50 blocks of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, and RH6027: 45 compile. Parsed only:
  - RH6007-004, RH6016-001, RH6016-004 (both blocks): `CS9401` alone, unsafe modifiers without `/unsafe`.
  - RH6027-002, second block: `CS0029` twice (`Range` and `double` to `Index`); the spec says so.
- **Fix results** — for the 11 before/after pairs, the result built from the marks by a throwaway script that inserts or deletes the whitespace each requirement names equals the *after* block byte for byte (RH6001-004, RH6006-003 twice, RH6007-003 twice, RH6009-004, RH6009-006, RH6016-004, RH6016-005, RH6026-004, RH6027-004). This checks the documents, not a code fix.
- **Today's diagnostics** — `scripts/apply-fix.sh --diagnostics-only` for RH6001, RH6006, RH6007, RH6009, RH6016 on the inputs: every span reported today is marked in the spec; the marks beyond them are the change. RH6022 and RH6016 report `new []` and `n? [0]` of RH6007-005, as it says.
- **Formatter** — `scripts/format.sh --force`, twice, on a copy of all blocks: stable. In the *after* blocks it changes no gap between two code tokens on one line; in the inputs it corrects the marked gaps and the ones a requirement leaves unreported by decision (`when!b`, `case(3)`, `[..items]`, `__makeref (a)`, ...). It refused 13 of the 50 blocks as unsupported syntax (a comment in a refused place), so for those it says nothing.
- **RH6009 before C# 11** — `scripts/format.sh --lang-version 10`: `$"{new {X = 1 }.X}"`, a block, and a switch expression in such a hole keep `{X`, `{return`, `{1`; an initializer and a property pattern get the space; the corrected form `{ X = 1 }` is kept too.
- **Change doc** — its 6 inputs and 6 results compile, and each result follows from its marks.
- **Rule pages** — violation and correction of all 7 pages compile, and the formatter leaves the corrections unchanged apart from the final newline.
- **Architecture tests** — the full run has the failures the unbuilt rules and missing tests cause and no other: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType` (RH6026, RH6027), and `EveryRequirementOfAnEnforcedSpecIsCovered` (the 15 new requirements). A fourth, `UsesListsExactlyTheReferencedRequirements`, was a missing `Uses` entry in RH6007, now added and green in a filtered run.
- **Rule-page tests** (`RuleDocumentation*`) — `EveryNonOptedOutDocumentPassesVerification` fails because the pages show fix results that are not built yet.

## Output questions

**1 · RH6006 · Opening parenthesis must be spaced correctly — a space in front of the parenthesis of an anonymous method and of a `new()` constraint**

Input:
```csharp
using System;

class C<T>
    where T : new ()
{
    void M()
    {
        T t = new T();
        Action<int> a = delegate (int x)
                        {
                        };
        Func<int, int> f = static (x) => x;
    }
}
```

Before (`main`): not reported.

After, A (recommended): both are reported.
```csharp
using System;

class C<T>
    where T : new{|RH6006: |}()
{
    void M()
    {
        T t = new T();
        Action<int> a = delegate{|RH6006: |}(int x)
                        {
                        };
        Func<int, int> f = static (x) => x;
    }
}
```

The code fix deletes the reported whitespace:
```csharp
using System;

class C<T>
    where T : new()
{
    void M()
    {
        T t = new T();
        Action<int> a = delegate(int x)
                        {
                        };
        Func<int, int> f = static (x) => x;
    }
}
```

After, B: only the `new ()` constraint is reported; `delegate (int x)` is not.
```csharp
using System;

class C<T>
    where T : new{|RH6006: |}()
{
    void M()
    {
        T t = new T();
        Action<int> a = delegate (int x)
                        {
                        };
        Func<int, int> f = static (x) => x;
    }
}
```

After, C: neither is reported.

In every option, a delegate declaration (`delegate void D (int x);`) and an object creation (`new ()`) are reported, and a lambda's parameter list is not. With these two, the list of question 1 of the first batch is complete.

Why A: the formatter writes `new()` and `delegate(int x)`, and an anonymous method's parameters belong to its `delegate` as a method's belong to its name.

For the lead, not part of the message:

- Why it looks open: the first batch's list names "the arguments of an object creation" and "the parameters of a type or member, but not of a lambda". A constraint's `new()` is neither, and an anonymous method is neither a member nor a lambda, so its words give two readings.
- Requirement IDs: RH6006-004 and RH6006-006, which name neither case now. A adds the two to the list of RH6006-004; B adds the constraint there and the anonymous method to RH6006-006; C adds both to RH6006-006. FMT-SPACE-012 and FMT-SPACE-043 state the formatter's output. The change doc then gets the case in its RH6006 entry and the answer in `Decisions`.
- Evidence: `src/` holds neither shape in any spelling. Under `tests/`, `delegate (` is written on 248 lines and `delegate(` on 65, nearly all inside test inputs. Scruffy was not checked.
- The input and the results of A compile, and RH6006 reports nothing on the input today.

## Internal choices

- **Cases I read as covered by an answer; please record them, or ask where you disagree.** Each is in the change doc under *Cases that follow these answers*:
  - A local function's parameter list is reported (RH6006-004): question 1's reason, that `void N ()` is as wrong as `N ()`, holds word for word. The question's text said "a type or member". Alternative: add it to the question above.
  - A side of a range's `..` without a bound is not RH6027's: question 8's reason is that a range joins two bounds. The question's text said "whitespace on either side", which cannot hold as written, because `= ..5` needs its space. `[ ..2]` and `[1.. ]` therefore keep the one diagnostic of RH6007 and RH6008. Alternative: report these two by RH6027 as well.
- **Two opening braces next to each other** (`{{1, 2 }`): both are reported for their one gap, and the fixes together write one space (RH6009-004). Alternative: withhold one of the two fixes; rejected, because the shape is a usual rectangular array.
- **RH6009 reports formatted code in a one-line interpolation before C# 11** (`$"{new {X = 1 }.X}"`). Question 9's answer names every brace except an interpolation's, so it is decided; the spec no longer says that formatted code raises no RH6009. A deferred entry, `one-line-interpolation-block-brace-spacing.md`, is about the formatter side of the same shape.
- **RH6009-006 is a requirement of its own**: the rule now checks two sides, which brings in SHARED-SPACING-002.
- **"Anything but exactly one space" for RH6026** uses the wording of RH6005 and RH6021, so form feeds and no-break spaces count. RH6027 follows RH6016, which looks at spaces and tabs.
- **No shared spec for the two new rules**: RH6026 checks one side and RH6027 differs from RH6016 in the sides it leaves out. Alternative: a shared spec for two-sided tight tokens.
- **No formatter output changes**, so no code fix that formats a node changes its result.

## Deferred register

- `space-in-front-of-declaration-bracket-not-reported.md`: settled in full by questions 1 and 3, against its recommendation. `void N ()` is reported by RH6006 (RH6006-004) and `int [] a` by RH6007 (RH6007-004), each with a fix. The entry can go once the change is merged.
- `tight-spread-operator-not-reported.md`: its question is settled by question 8, as it recommended: a tight `..` of a spread or a slice is not reported, now a non-goal of RH6027. That the RH3002 fix keeps `[..xs]` stays as described and is not decided by an answer; as no rule reports the result, nothing of the entry remains open.

## Follow-up candidates

_None._
