Role: skeptic
Commit: d3632eb
Verdict: output question

The change is right and goes on; the spec needs the amendments under *Internal choices* 1 to 4, and three output questions are open. Question 1 is new and is the shape question. Question 3 is the spec author's question 1 with a different recommendation.

No intended fix or hoped-for verdict was given to me.

## Premise

Real. All results below are from `main`'s production code (the branch changes none).

- **Callers.** The formatter half is reached by the CLI and whole-document formatting (`RegionFormattingPhase` runs only when `FormattingContext.FormatsRegionDirectives`), the analyzer half by every analyzer host.
- **Formatter.** `RegionNamingRewriter.CapitalizeFirstLetter` upper-cases the first letter of every paired description; the intake check ran the issue's four inputs.
- **Contradiction.** For `class C : myBase` with the override in a region, `apply-fix.sh --diagnostics-only` gives RH7302 on `#region myBase` and nothing from RH7401; with `#region MyBase` it gives RH7401 on `M` and nothing from RH7302. No name satisfies both.
- **Lower-case interface, explicit implementation** (`#region iFoo` around `void iFoo.N()`): RH7302 reports.
- **RH7306, RH7307.** For types named `implementation` and `member`, each region is reported by RH7302 **and** by RH7306 or RH7307, so the exception is needed in all three at once.
- **Severity.** Types named this way are rare (no `src/` type starts with a lower-case letter or is named `Member`, `Members`, `Implementation`, or like an RH7308 noun). The formatter half affects every lower-case region name.

The recorded decision covers the formatter half and RH7302, RH7306, RH7307. It fixes the boundary as "the type or interface name that RH7401–RH7412 require for a region", which settles visible changes 1, 2, and 4, and `D` in change 2.

## Mechanism and candidates

A behavior change, so no bug mechanism. The class of the reported contradiction: *a rule reports a region, or a member because of its region's name, although a grouping rule requires exactly that name, so no layout is free of diagnostics.* Every rule that reads a region's name:

| Rule | Reports because of a prescribed name | In the draft |
|---|---|---|
| RH7302 | yes (run) | yes |
| RH7306 | yes (run) | yes |
| RH7307 | yes (run) | yes |
| RH7308 | yes: a type named like a member kind, such as `Event` (run) | no, follow-up candidate — output question 1 |
| RH7311 | yes, in one shape: two prescribed names that differ only in casing (run) | no, not mentioned — output question 2 |
| RH7301 | no: it compares the pair, any name works | — |
| RH7309 | no: it orders regions by name and asks for no other name | — |
| RH7303, RH7304, RH7305, RH7305A, RH7310 | no: they do not judge the name | — |

RH7405–RH7408 against RH7409–RH7412 is a contradiction among the grouping rules themselves; see *Follow-up candidates*.

## Breaking inputs

Classes that reach the change: FC-002, FC-003 (boundary of "prescribed"), FC-013 (checked: SHARED-DIAG-010 leaves content rules out, so RH7302 may report what the formatter keeps), FC-015 (second owner of "which names", see *Architecture findings*), FC-020, FC-023, FC-024, FC-031 (comments), FC-046. The change moves or joins no token, so the trivia matrices do not apply. FC-007 holds: RH7302's fix still writes a capital; no fix can now meet a prescribed name.

### Where the directive stands (matrix *Parents of the handled node*)

The directive is trivia of the **next** token, so that token's parent is not always the type whose braces enclose it. Each cell with RH7302 and `class C : myBase` overriding `M`:

| Directive | Expected | Existing test |
|---|---|---|
| in front of the overriding member | not reported | none found |
| in front of a nested type or enum inside `C` (the token belongs to the nested type) | not reported | none found |
| in front of the closing brace of `C` | not reported | none found |
| in front of the closing brace of a nested enum, or of its member | reported | none found |
| in front of `class C` itself, or behind its closing brace | reported | none found |
| inside the parameter list or base list of `C`, before its opening brace | reported | none found for a prescribed name |
| inside a method body, accessor, lambda, or local function of `C` | not reported | none found |
| in a nested class that overrides nothing; in an interface or extension block nested in `C` | reported | none found |
| in an excluded branch inside `C`, the override compiled | not reported | none found |
| in an excluded branch, the override excluded too | output question 3 | none found |
| whole declaration of `C` excluded | reported | none found |

`VerifyLowercaseRegionInFrontOf…` in the RH7302 tests pins these positions for ordinary names only, and that the diagnostic comes once for a primary constructor. Fixture run today (every lower-case region reported by RH7302, at lines 1, 12, 25, 39):

```csharp
#region myBase
class myBase
{
    public virtual void M()
    {
    }
}
#endregion

class C : myBase
{
    #region myBase

    enum E
    {
        A
    }

    public override void M()
    {
    }

    #endregion

    #region myBase

    int _a;

    #endregion
}

interface iFoo
{
    void N();
}

class X : iFoo
{
    #region iFoo

    void iFoo.N()
    {
    }

    #endregion
}
```

After the change: only line 1 is reported by RH7302. RH7311 reports line 25 today and must keep doing so.

### What prescribes a name

| Source | Expected | Existing test |
|---|---|---|
| override: method, property, indexer, custom event, field-like event (a later declarator too) | prescribes | grouping rules only |
| override of an override | prescribes the introducing type's name; the intermediate type's name stays reported | grouping rules only |
| implicit implementation; explicit implementation as the **only** source; static interface method | prescribes | grouping rules only |
| implementation of two interfaces at once | prescribes both names | grouping rules only |
| override that also implements an interface member | prescribes the base type only | grouping rules only |
| generic type, `@`-spelled type, member in another part of a `partial` type (other file) | prescribes the simple name | grouping rules only |
| struct, record, record struct, union | prescribes | none found |
| **operator** that implements a `static abstract` operator | does not prescribe | `VerifyNoDiagnosticsForOperatorImplementingStaticAbstractOperator` pins RH7409's side |
| **positional record parameter** whose property implements an interface property | does not prescribe | none found |
| **synthesized record member** (a derived record's own `Equals`, `PrintMembers`, `EqualityContract`) | does not prescribe | none found |

The last three are members of the type that no grouping rule checks. Run today: with

```csharp
interface iFoo
{
    int P { get; }
}

record R(int P) : iFoo
{
    #region iFoo

    #endregion // iFoo
}

record myBase
{
    public int Q { get; set; }
}

record D : myBase
{
    #region myBase

    public int A { get; set; }

    #endregion // myBase
}
```

RH7302 reports both regions and RH7410 nothing; both must stay reported by RH7302. For the operator:

```csharp
interface iAdd<T> where T : iAdd<T>
{
    static abstract T operator +(T a, T b);
}

class C : iAdd<C>
{
    #region iAdd

    public static C operator +(C a, C b) => a;

    #endregion // iAdd
}
```

RH7302 reports, RH7409 does not; RH7302 must keep reporting.

### Name comparison and rule combinations

- Type `Implementation`, `#region Implementation`, `#endregion // implementation`: the `#region` is not reported, the `#endregion` still is by RH7306, without a fix (today: both reported, no fix offered, run). The same for `Member` and `// member` with RH7307.
- `#region Foo implementation` closed by `#endregion // Implementation` with the prescribed name `Implementation`: RH7306 reports only the `#region`, without a fix (RH7306-004).
- Types named `implementation`, `member`, `members`: silent in RH7302 and in RH7306 or RH7307.
- A non-prescribed name next to a prescribed one in one type; Fix All changes only the former.
- `#region myBase` with more text stays reported (in the draft's example).

### Formatter

Lower-case name with a bare, matching, and differently cased `#endregion`; nested; straddling; excluded branch; `# region fields` (becomes `#region fields`); a tab behind the keyword; LF and CRLF, twice. Existing tests that hold a lower-case region name, and so may pin the capitalized output, are **updated** rather than added to (found by `rg` for `#region [a-z]` and for the requirement tag; not read one by one): `RegionFormattingTests`, `RegionFormattingRequirementTests`, `RegionLineFormTests`, `StraddlingRegionPairTests`, `DisabledRegionLayoutTests`, `RegionFormattingFullPipelineTests`, `TabReplacementTests`, `IdempotencyTests`, `RegionFormattingPhaseTests`, `RegionNamingRewriterTests`, `ReihitsuFormatterTests`, and `RH7301RegionsShouldMatchFormatterTests` (its second test expects a capitalized pair).

`VerifyRegionNamedAfterLowerCaseTypeMatchesOnlyTheExactName` in the RH7401 tests already pins SHARED-REGGROUP-002's new example; it needs the requirement tag and a summary that no longer mentions the formatter's capitalization, not a new test.

### Cost (matrix *Cost on the analyzer path*)

Which names are prescribed takes a walk over all members of the type, with an interface lookup per member. Axis list length: many reported-looking regions in one type with many members must not repeat that walk per directive in a way that grows with regions times members. The recursion axes do not apply.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, region phase | must change: no capitalization; everything else stays |
| Node-level entry points, code fixes that format | must stay (FMT-PIPE-028) |
| RH7302, RH7306, RH7307 analyzers | must change |
| RH7308, RH7311 analyzers | output questions 1 and 2 |
| RH7301, RH7303–RH7305A, RH7309, RH7310, RH7401–RH7412 | must stay |
| RH7302 and RH7306 code fixes, Fix All | must stay |
| `Reihitsu.Core` | not involved |
| **`src/Reihitsu.Analyzer.Package/README.MD`** | **must change, missing in the draft**: the RH7302 row says ✔ under *Formatter*, "can automatically correct the rule"; it becomes ❌ |
| **`RH7302RegionsShouldStartWithAUpperCaseLetterFormatterTests`** | **must go**: it asserts that the formatter clears RH7302, and `PackageReadmeFormatterColumnMatchesDiscoveredFormatterCoverage` ties the README column to that class. Its input moves to the formatter tests with the kept casing |
| Comments | `RegionNamingRewriter` (summary and remark: RH7302 is no longer a diagnostic the phase clears) and `DisabledRegionLayoutTests` (the same reason in its summary) |
| Rule pages | output question 4 |

## Refuse option

- **Formatter half:** none; the maintainer decided it, and it only deletes code.
- **Analyzer half, refuse:** leave RH7302, RH7306, and RH7307 as they are and keep the contradiction for a rare class. It costs nothing, but contradicts the recorded decision.
- **Analyzer half, simpler:** except every region that has the name of any base type or interface of the type. `RegionCategoryUtilities.GetRegionCategory` in `Reihitsu.Core` already makes exactly that decision for RH7309: about 10 to 20 lines and no new type, against roughly 60 to 80 lines and one new type for the draft. It would also silence `D` in visible change 2, which the recorded decision keeps reported ("every other description"). Not recommended for that reason. The size is no argument here: the code runs only in an analyzer's analysis, which `sdd/policy.md`, *Special cases do not grow the source*, leaves out, and it implements the issue's own change, so escalation 9 does not apply.
- **Declaring a shape unsupported:** not an option; nothing in the formatter handles a special case for these names.

## Output questions

**1 · `shape` · RH7308 · Standard regions should contain only their matching member kind — a base type named like a member kind**

Is "prescribed names are ignored by the rules" a principle for every rule that reads a region's name, or only for the rules that judge the wording of the name? RH7308 is not among the three rules the change covers. The draft hands it over as a follow-up; the reported contradiction is the same, and `Event`, `Method`, or `Operator` is a more likely type name than `Implementation`.

Input:
```csharp
abstract class Event
{
    public abstract string Name { get; }
}

class Created : Event
{
    #region Event

    public override string Name => "";

    #endregion // Event
}

abstract class Moved : Event
{
    #region Event

    public string Path => "";

    #endregion // Event
}
```

Before (`main`): RH7308 reports `Name` in `Created` and `Path` in `Moved`: "The standard region 'Event' should contain only event declarations." With `Name` in a region `Properties` instead, RH7402 reports it and asks for `Event`.

After, A (recommended): `Name` is not reported, `Path` still is, because `Moved` overrides nothing of `Event`. The rules that ignore a prescribed name are then RH7302, RH7306, RH7307, RH7308, and, as question 2 decides, RH7311; this list is complete.

After, B: as before; both are reported.

Why A: no region name satisfies both rules, which is what the decision on region names removes. Nothing gets lost: RH7406 still reports a non-override property in an override region.

**2 · RH7311 · Region descriptions must be unique within a type — two required names that differ only in casing**

Input:
```csharp
class myBase
{
    public virtual void M()
    {
    }
}

interface MyBase
{
    void N();
}

class C : myBase, MyBase
{
    #region MyBase

    public void N()
    {
    }

    #endregion // MyBase

    #region myBase

    public override void M()
    {
    }

    #endregion // myBase
}
```

Before (`main`): RH7311 reports `#region myBase`: "The region description 'myBase' is already used by another region in this type. Give each region a distinct description or merge the blocks."

After, A (recommended): not reported.

After, B: as before.

Neighbour, the same under A and B: `#region myBase` written twice in one type is still reported, also when the name is required.

Why A: the rule asks to rename or merge the regions, and either makes RH7401 or RH7409 report a member.

**3 · RH7302 · #region description should start with an uppercase letter — region and override in a branch the build does not compile**

This replaces question 1 of 01-spec-author.md; the recommendation changes.

Input:
```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
#if FEATURE
    #region myBase

    public override void M()
    {
    }

    #endregion // myBase
#endif
}
```

Before (`main`), in a build without `FEATURE`: RH7302 reports `#region myBase`; the fix writes `#region MyBase`.

After, A (recommended): not reported. In a branch the build does not compile, a region with the name of any base type or interface of the type is ignored.

After, B: as before in a build without `FEATURE`; not reported in a build with it.

Neighbours, the same under A and B: `#region fields` in that branch is reported; when `C` also overrides a member of `myBase` in code the build compiles, `#region myBase` in the branch is not reported.

Why A: under B, a project built with and without `FEATURE`, such as one with several target frameworks, has no name without a warning — `myBase` is reported in one build, `MyBase` makes RH7401 report `M` in the other.

(For the lead: both halves of *Why A* are run. A does not work out another build; it is the name check of `RegionCategoryUtilities.GetRegionCategory`, and only for a directive that is not active. The spec author's reason for B, that a rule judges the code of the current build, does not carry far here: the reported directive is itself not in that build.)

**4 · RH7302 · the rule page** — question 2 of 01-spec-author.md, unchanged, with the same recommendation A (page unchanged). `create-rule-doc.md` keeps exceptions and corner cases off rule pages, so B would depart from it.

The visible changes the change doc lists should gain the consequence that running the formatter no longer clears RH7302 (README row, *Surfaces*).

## Internal choices

1. **SHARED-REGGROUP-007 states the source of a name as a list of member kinds; the cause is "a member that a grouping rule checks".** "A method, property, indexer, or event that any declaration declares" leaves open the positional record parameter's property, the synthesized record members, and the operator (which the compiler also treats as a method). By the decision's words, a name is prescribed when RH7401–RH7412 *require* it, and they check none of the three (run), so all three stay reported as today. Recommend stating the cause and adding the record example.
2. **A member in a generated part.** RH7401–RH7412 report nothing in generated code, yet the draft's "any declaration" counts an override that only a generated part of a `partial` type declares, as SHARED-REGGROUP-006 does for override regions. Recommend keeping the draft and saying so in the requirement: one definition of whose overrides count for a type. It only makes the rules more silent; show it with visible change 3, whose principle it follows (where the member lies does not matter).
3. **SHARED-REGGROUP-007's second paragraph is too broad.** "A rule about region names MUST NOT report a directive whose description is a prescribed region name" contradicts RH7311-001 for a required name written twice, and `shared/type-regions.md` counts RH7311 among the rules about "the names of the regions". Recommend naming the rules (complete list, after questions 1 and 2).
4. **Missing in the change doc:** the README row and the removed formatter validation test. The README is text, so it belongs to the spec author; row and test have to change in the same run, but the README test fails between the two commits.
5. **Alternative "any base type or interface":** see *Refuse option*; keep the draft's boundary for compiled code.
6. FMT-REGION-001 retired and FMT-REGION-008 added: agreed.
7. FMT-REGION-006 and FMT-REGION-008 are stated by cause; no list found there.

## Issue goals

- "FMT-REGION-001/-002 … state it": met by retiring FMT-REGION-001; no visible difference.
- "RH7302-004 changes": drop; the fix writes what it wrote before. No visible difference.
- "RH7302's … rule page states it": would drop; it is visible, so it is question 4.
- "each input above has a regression test (analyzer and formatter)": keep, but most formatter inputs are updates of existing tests.
- "any other region-naming rule" is not enumerated in the issue; questions 1 and 2 settle it.

## Architecture findings

**Which types a type's members come from would get a second owner.** `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase.GetOverrideRegionNames` (private) already walks a type's members, leaves out synthesized members and special methods, and collects the names of the types its overrides come from (SHARED-REGGROUP-006). SHARED-REGGROUP-007 needs the same set plus the interface names. A private copy next to it can drift (FC-015). The shared decision lies in components the run's specs already cover. One difference to observe between the two uses: that walk keeps only ordinary methods, which is right for overrides, while an explicit interface implementation is not an ordinary method but does prescribe a name.

## Follow-up candidates

- **RH7308** — asked here as question 1 instead; if the maintainer picks B, nothing is left to register.
- **RH7405 against RH7409 — a base type and an interface with the same simple name.** With `class C : A.Foo, B.Foo` (class `A.Foo`, interface `B.Foo`), RH7405 reports the implementation `N` of `B.Foo` inside `#region Foo` ("Non-override methods should not be placed in the top-level override region named 'Foo'."), while RH7409 accepts it there and accepts it nowhere else. A contradiction among the grouping rules, not about a region's name; no damage to user code; `no corpus hit` (searched `src/`; `thoenissen/Scruffy` not searched).

  ```csharp
  namespace A
  {
      class Foo
      {
          public virtual void M()
          {
          }
      }
  }

  namespace B
  {
      interface Foo
      {
          void N();
      }
  }

  class C : A.Foo, B.Foo
  {
      #region Foo

      public override void M()
      {
      }

      public void N()
      {
      }

      #endregion // Foo
  }
  ```

  Before (`main`): RH7405 reports `N`. After, A (recommended): not reported, because `N` lies in the region of its interface. After, B: as before. Why A: no other region satisfies RH7409.
- `# region Fields`, written with a space behind the `#`, is reported by RH7302 although it starts with a capital (run). Already tracked in thoenissen/Reihitsu#1444; no new candidate. Until then, `# region myBase` with a prescribed name follows SHARED-REGGROUP-007 and is not reported.
