Role: skeptic
Commit: f38836a0b0
Verdict: #2585: output question (one sub-class; everything else can proceed); #2586: proceed

How the facts were established. Every fixture is quoted under *Fixtures* (`## Whole run`), once, by its ID.

- **Single-file fixtures:** `scripts/apply-fix.sh RH2005 <dir> --lang-version preview`, 39 fixtures, LF and CRLF alike. `fixed` for all but D01 and E14 (`no fix offered`).
- **All fixtures, the ones with several files or projects included:** a scratch console program outside the repository that loads the built `Reihitsu.Analyzer`, `Reihitsu.Analyzer.CodeFixes`, and `Reihitsu.Core` into an `AdhocWorkspace`. It compiles the input with and without `NEVER`, asks the real provider for its action in the build without `NEVER`, applies it, and compiles the result with and without `NEVER`. Every input below compiles in both builds.
- "Fails" means: the fix is offered today, the result compiles without `NEVER`, and reports the named error with it.

## thoenissen/Reihitsu#2585

### Premise

Real. All four forms fail as the issue says: A01 CS0122, A02 CS0617, A03 CS0617, A04 CS0617. File 2 of form 3, which the issue calls reconstructed and not run, reproduces as written. The caller is the code fix itself, `RH2005FieldsMustBePrivateCodeFixProvider`, single and Fix All. SHARED-FIX-003 (*Build configurations*) and SHARED-FIX-009 demand the withheld fix, so the spec principle is right.

One requirement is not: RH2005-007 says "In a file without a conditional directive, a named argument that sets a member of another attribute class with the field's name does not withhold it either", and its *Why* rests on "a file with a conditional directive". Forms 3 and 4 are inputs of exactly that sentence and break SHARED-FIX-003. The sentence contradicts the shared requirement; it is corrected, not only clarified.

### Mechanism and candidates

**Mechanism.** The fix takes the analyzed build's binding of an active name as its meaning in every build; a conditional directive anywhere in the solution can give the same text another meaning.

The decision is made in `IsPublicAccessNeededAsync`: `SymbolFinder.FindReferencesAsync` binds active code in the analyzed build only, and `CanAnotherBuildSetFieldInAttribute` is the single check of active code for another build. That check looks only inside the type, only in the file of the name, and only below an `AttributeArgumentListSyntax` of the analyzed tree.

Axes: where the name stands (outside the type; inside it, in an attribute argument; inside it, where only another build has the attribute), and where the directive stands (the name's file; another file; another project, also one the field's project depends on).

| Sub-class | Name | Directive | Members, all fail | Error |
|---|---|---|---|---|
| **K1** | outside the type | the name's file | A01 alias; A05 parameter type; A06 local's initializer; A07 `using` of a namespace; A08 a conditional member that hides the field (the excluded side names nothing); A09 base type; A10 object initializer; A11 property pattern; A12 `nameof`; A13 `using static`; A14 attribute argument outside; A15 `@Value` and an escaped spelling; A16 `#elif`; A17 second field of the declaration; A18 `with` on a record | CS0122 |
| **K2** | outside the type | only other files | B01 `global using` alias; B02 base class; B03 hiding member; B04 return type of a method; B05 a project the field's project depends on; B06 two files of a consuming project; B07 `global using` of a namespace | CS0122 |
| **K3** | inside, name of a named attribute argument | any file | A03; A04; C01 hiding member; C02 a project the field's project depends on; C03 argument in another part, directive in a third file | CS0617 |
| **K4** | inside, an attribute argument only in another build | the name's file | A02; D02 `[` excluded, `My(Value = 1)` a call here; D03 nothing but `private int[] _x =` and `;` conditional, `[My(Value = 1)]` a collection expression here; D04, D05, F08 second argument, comma excluded or active; F07 `=` excluded too | CS0617 |

Members that hold: D01 (the whole argument excluded, RH2005-007 already withholds). F02: a `cref` outside the type that another build binds to the private field gives no compile error, so it is not a failing member. The issue names K2 nowhere, though it is the same cause as forms 3 and 4 with a use outside the type.

K4 is not "brackets an excluded branch writes", as the issue's form 2 title reads: in D03 every bracket is active and every conditional piece is balanced. The cause, in terms the tokens decide: a name stands where a named argument stands, behind `(` or `,` and in front of `=`, or a conditional directive hides one of these two neighbours.

### Breaking inputs

Failure classes: FC-001 (the guard inspects one file, the decision is wider), FC-002, FC-003, FC-016, FC-023 (A15), FC-024 (C03), FC-027, FC-044 (any check that asks which type the other build binds models that build), FC-046 (a check of the whole solution runs per reported field; Fix All repeats it).

*Matrices for every change:* "Both sides of a removed token" and "Trivia in a gap" do not apply, since the fix's rewrite does not change. "Parents of the handled node" (`FieldDeclarationSyntax`): class and record class, top level and nested, unchanged. "Cost on the analyzer path": list length is the number of documents and of reported fields.

To cover, each `none found` unless a test is named:

- K1: A01; A06 (directive in a method body); A08 (the field's type and the field name are absent from the excluded text); A15; A17.
- K3: A03 and A04 (two documents, as `Sources.Add` does in `VerifyNoFixIsOfferedForANamedArgumentInAnotherFileThatHoldsAConditionalDirective`); C02 (`AdditionalProjects`, as in `VerifyNoFixIsOfferedForAFieldReadFromAnotherProject`, with the field's project as the dependent). `ExcludedCodeUtilities.GetReferringDocuments` lists the declaring project and its dependents only, so it does not reach the directive of B05 and C02.
- K4: A02, D03, D05, F07.
- K2: after the answer to the output question, B01 and B03, and H04 as the harmless neighbour.
- Boundary, offered today and staying so: a named argument of another attribute class in a solution with no conditional directive (`VerifyFixIsOfferedForANamedArgumentOfAnotherAttributeClass`, `...NextToOtherDirectives`); active mentions inside the type that are in no argument position (`VerifyFixIsOfferedForMentionsThatNeitherAnEqualsSignNorADirectiveFollows`, `VerifyFixIsOfferedForAnActiveReadOutsideAnAttributeInFrontOfAConditionalDirective`, `VerifyFixIsOfferedForAConstructorParameterOfItsNameInAFileWithAConditionalDirective`).

Two existing tests assert an offered fix for a harmless member of a refused class and have to flip. I ran the 39 tests of the three RH2005 test classes that assert an offered fix and hold their input as a local literal (data rows with one representative value) against the checks under *Refuse option*; only these two are hit:

- `VerifyFixIsOfferedForANamedArgumentOfItsNameOutsideItsType` (K1): name outside, unrelated `#if` in the same file.
- `VerifyFixIsOfferedForANamedArgumentInAnotherFileWithoutAConditionalDirective` (K3): argument in a file without a directive, `#if` in another file. It pins the RH2005-007 sentence that contradicts SHARED-FIX-003.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must stay: still reported |
| `RH2005FieldsMustBePrivateCodeFixProvider` | must change: registration only; what the fix writes stays |
| Fix All | must stay a batch of the registered fixes; it follows the registration |
| `ExcludedCodeUtilities` | must stay for RH2001 and the casing renames, which share it |
| `Reihitsu.Core`, formatter | not involved; the fix formats nothing |
| Spec | must change: RH2005-004 (its paragraph on active code), RH2005-007 (the "file without a conditional directive" sentences, bullets one and two, *Why*), RH2005-001 (its list of withholding requirements) |
| Rule page | not involved (`general-notes.md` covers a diagnostic without a fix) |
| Tests | must change: two flips above, new cells |

### Refuse option

Withholding is the requested change itself, so the choice is the width of each refusal. Each width below is a token or trivia check; none needs a new type or evaluates a condition.

**Corpus.** RH2005 reports **0** fields in `src/` (1114 files), **0** in `thoenissen/Scruffy` (1062 files, commit 0a4f3f0), and 0 in `tests/`. So every width affects 0 reported fields of the corpus. Conditional directives: no file of `src/`, 4 files of Scruffy (one `#if DEBUG` around a private constant, three in method bodies). Because the corpus holds no reported field, I used Scruffy's public class properties with an accessor list as a stand-in for the names and the spread of uses. 277 of 1301 have no reference outside their type, which are the ones a fix would be offered for. NuGet packages were absent, so some outside uses did not bind; the 166 whose outside names all bound are the reliable base, and the 277 are an upper bound. Share of these that would lose the fix:

| Width | Of 166 (bound) | Of 277 (all) |
|---|---|---|
| K1: name outside the type in a file that holds a conditional directive | 6 (4 %) | 91 (33 %) |
| K1, narrower: the directive outside every method body or in the same member as the name | 4 (2 %) | 43 (16 %) |
| K2: name outside the type anywhere, a conditional directive anywhere in the solution | 79 (48 %) | 190 (69 %) |
| K2, narrower: only directives outside method bodies | 79 (48 %) | 190 (69 %): one private conditional constant is enough |
| K3: named attribute argument with the field's name inside the type, a directive anywhere in the solution | 0 | 0 |

What each costs:

| Refusal | Harmless inputs that lose the fix | Do people write them? | Size |
|---|---|---|---|
| K1, file of the name | the field's name, on any other member, parameter, or local, outside the type in a file with an unrelated `#if` | rare: a reported field, unused outside, plus a same-file `#if`, plus the same name | about 10 lines |
| K3, whole solution | a type with a writable public field whose name is also a named argument of another attribute inside that type, such as `[DataMember(Name = "name")] public string Name;` (H09), in a solution with any `#if` | rare; 0 of 277 | about 5 lines |
| K4, argument position in a file with a directive | inside the type, `Value = 1;` as the first statement behind an `#endif` (H07), the second assignment of an object initializer, `M(Value = 1)` | rare | about 5 lines: it replaces the walk over `AttributeArgumentListSyntax`, so the check gets simpler |
| K2, whole solution | every field whose name occurs anywhere outside its type (`Name`, `Value`, `Id`) in a solution with one `#if` (H03, H04) | **yes, common** | about 5 lines on top of K1, and a syntax walk of every document per reported field |

Two cheaper-looking options do not hold. "The excluded text must name the field's type" misses A08, B03, B05, C01, and C02. "Brackets of excluded text must balance" misses D03.

Simplest of all: withhold whenever the name is used in a file with a conditional directive, inside the type too. It would replace K1, K4, and bullets two and three of RH2005-007, and cover #2586 in part, but it contradicts examples of RH2005-004 to RH2005-008 that show the fix offered (the last example of RH2005-007) and flips at least four more tests, so it is an output question of its own. Not recommended.

Declaring a shape unsupported is no option here: the fix hands nothing to the formatter (SHARED-FIX-010 does not reach it), so a declaration would withhold nothing and delete nothing.

### Output questions

K2 only. The unchanged SHARED-FIX-003 forbids the result, and a refusal withholds the fix for code people commonly write, which `sdd/policy.md`, *Code-fix coverage*, leaves to the maintainer.

**1 · RH2005 · Fields must be private — the field's name outside its type, and `#if` only in another file**

Input 1, where another build breaks:
```csharp
// File 1
public class C
{
    public int Value;
}

public class D
{
    public int Value { get; set; }
}

public class User
{
    public int Read(X x) => x.Value;
}

// File 2
#if NEVER
global using X = C;
#else
global using X = D;
#endif
```

Input 2, harmless: file 1 with `Read(D x)`, and file 2 is any other file of the solution with an `#if`:
```csharp
public class Settings
{
#if DEBUG
    private const int PageSize = 1;
#else
    private const int PageSize = 20;
#endif
}
```

Before (`main`): the fix is offered for both. For input 1, the result does not compile in a build that defines `NEVER`.
```csharp
public class C
{
    private int Value;
}
```

After, A (recommended): as today, the fix is offered for both inputs. The case is written into the rule's spec as a known gap. The fix is withheld when the `#if` stands in the same file as `x.Value`:
```csharp
// one file
#if NEVER
using X = C;
#else
using X = D;
#endif

public class C
{
    public int Value;
}

public class D
{
    public int Value { get; set; }
}

public class User
{
    public int Read(X x) => x.Value;
}
```

After, B: no fix is offered for either input; the diagnostic stays. In a solution with one `#if` anywhere, this holds for every field whose name also occurs outside its type, such as `Name`, `Value`, or `Id`.

Both options withhold the fix for the named attribute argument of the issue's third and fourth form, whichever file holds the `#if`. The list is complete.

Why A: B takes the fix away in most solutions that hold an `#if`, for a shape no known file holds.

Background for the lead, not for the question: SHARED-FIX-012 already states a decided gap on the same ground (the one cheap refusal would hit common code). Under A, the gap needs its statement in RH2005-004 with the cause, so that no audit reports its members B01 to B07 again.

### Internal choices

- **Where K1's directive may stand.** The name's whole file, or only outside method bodies and in the same member. The narrow width keeps about 2 % more and needs a second notion of place. Recommendation: the whole file, the same width RH2005-006 and RH2005-007 use. Both withhold for a rare class.
- **Which names count outside.** Identifier tokens by `ValueText`, including declarations and parameters, or only names in an expression. Recommendation: all tokens. A declaration without any use is rare, and in a file with a directive another build can make the token a use. Names in documentation comments need not count (F02).
- **K3's scope** is the whole solution, the projects the field's project depends on included (C02), not `GetReferringDocuments`.

### Issue goals

- Forms 1 to 4 withheld, each with a test: keep.
- "`RH2005.md` states what is withheld": keep, by the causes K1, K3, K4, and not as the four forms; it also corrects the RH2005-007 sentence above.
- "A check for directives in that file does not see them" (forms 3 and 4): correct for K3; see the output question for K2.

### Architecture findings

None. The refusals extend the one place that decides this rule's registration.

### Follow-up candidates

None.

## thoenissen/Reihitsu#2586

### Premise

Real. All three forms fail with CS0122 (E01, E02, E03), through the same code fix. SHARED-FIX-009 names the case ("a brace that the branch opens or closes for code outside it": withheld), so the code is wrong and the spec principle right.

The title and the stated cause are too narrow in two ways, shown by running:

- The braces need not be in *excluded* code: in E06 and E10 only active branches write them.
- It needs no braces at all when the type is `partial`: in E08, E09, E12, E13, E15, E16, and F05 a directive changes the name, arity, namespace, or outer type of a part.

### Mechanism and candidates

**Mechanism.** The fix takes the type that holds a piece of code in the analyzed build as the type that holds it in every build; conditional braces, or a conditional header of a part or of what encloses it, give that code to another type.

It is decided by `bodies` in `IsPublicAccessNeededAsync` (the spans between the braces of `DeclaringSyntaxReferences`) and by `IsInsideBody`, which judges excluded text by its start. The syntax that decides which type holds a member: the braces, and for one of several parts the identity of each part — name, arity, enclosing types, enclosing namespace.

| Sub-class | Members | Result |
|---|---|---|
| **K5** conditional braces, in a file that holds a part of the type | E01, E02, E03; E04 derived type, simple name; E05 with an `#else`; E06 only active branches write braces; E07 a nested type's end moves; F04 the piece starts in a method body; E10, E11 (also K6) | all fail, CS0122 |
| **K6** another part of a `partial` type is another type in another build | E08 name; E09 file-scoped namespace; E10 conditional namespace braces, active only; E11 reader in a file without a directive, directives in the field's file and a third part; E12 arity; E13 outer type's name; E15 excluded reader; E16 `struct D` instead of `class C`; F05 directive only in the field's file and a third part | all fail, CS0122 |

Member that holds: E14 (the excluded code assigns the field, so RH2005-007 withholds already). A single-part type with a directive in its header but balanced braces does not fail: the field and its readers inside the type move together, and readers outside are K1 and K2 of #2585. H05 (`#if` around a base list) shows the harmless case.

### Breaking inputs

Failure classes: FC-001, FC-002 ("inside"), FC-016, FC-020, FC-024, FC-044. The matrices are decided as under #2585.

To cover, all `none found`:

- K5: E01, E02, E03; E05 (the group has a second branch); E06 (a check of disabled text alone passes E01 to E03 and misses this one); F04.
- K6: E08, E09, E11 (several documents), E15.
- Boundary, offered today and staying so: whole members in a branch (`VerifyFixIsOfferedForConditionalDirectivesAroundTheDeclarationAndAPragmaInsideIt`), whole statements (`VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode`, `VerifyFixIsOfferedForMentionsThatNeitherAnEqualsSignNorADirectiveFollows`), parts without any conditional directive (`VerifyFixIsOfferedForAFieldReadFromAnotherPartAndANestedType`, `...InAnotherDocument`), a base list in a conditional group (H05, none found).

No existing test flips.

### Surfaces

As under #2585. In the spec, RH2005-004 must change (what "inside the type" means for another build), and RH2005-001 (its list). No sentence of RH2005-005, RH2005-006, or RH2005-008 changes.

### Refuse option

Corpus: 0 reported fields, 0 files of Scruffy or `src/` whose conditional groups hold unbalanced braces, 0 of the 277 stand-in properties in a partial class or in a file with a conditional directive.

| Refusal | Harmless inputs that lose the fix | Do people write them? | Size |
|---|---|---|---|
| K5: in a file that holds a part of the type, the text between two consecutive conditional directives of a group opens or closes a brace it does not pair | two alternative statement heads (`if (a) {` in one branch, `if (b) {` in the other, H08); a whole member in a branch whose body holds a nested `#if` (F03) | seldom, and only in a class that also has a writable public field unused outside | about 25 lines; it lexes the text with `SyntaxFactory.ParseTokens`, as `ExcludedCodeUtilities` does |
| K6: another part of the type than the field's names the field, in active or excluded code, and the file of one of the two holds a conditional directive | a `partial` class whose second part uses the field, with an unrelated `#if` in either file (H06) | rare: both, plus a reported field | about 10 lines |
| K6, without the name: the type has several parts and a file of one holds a conditional directive | also every unused field there, and parts a source generator writes | rare, but it costs more and saves little code | about 5 lines |
| Every conditional directive outside a method body in a file of the type | a conditional member next to the field | **yes, common**, and RH2005-008's last example shows the fix offered | about 5 lines |

Recommended: K5 and K6 with the name. K5 stays within what SHARED-FIX-009 permits: it reads braces to withhold, evaluates no condition, and combines no branches. Both sides of a group have to be read, the active one too (E06). No helper in `src/Reihitsu.Core` makes this decision: `DirectivePairSplitScan` answers for a pair of braces a fix inserts, `ConditionalGroupUnitUtilities` lists directives only. Narrowing K6 to directives in a header misses E09, where the directives stand in front of and behind a whole `namespace N;`.

Declaring conditional groups with unbalanced braces unsupported: no option, for the reason under #2585.

### Output questions

None. SHARED-FIX-009 decides the class, and what the recommended refusals cost is rare.

### Internal choices

- **Whether K5 needs a use of the field.** E02 has its only use in excluded code, E03 in active code. Without the condition the check is one step and loses fields nobody uses. Recommendation: without, as RH2005-006 and RH2005-008 decide ("neither does whether anything refers to the field").
- **Where K5 and K6 are stated.** One new requirement with both causes, or an extension of RH2005-004. Recommendation: one new requirement; RH2005-004 stays about references the analyzed build sees.

### Issue goals

- Forms 1 to 3 withheld, each with a test: keep.
- "`RH2005.md` states what is withheld": keep, by the mechanism sentence and not as "excluded braces".
- "`IsInsideBody`, which judges a whole piece of excluded code by where it starts": true of E01, but a repair of `IsInsideBody` alone misses E03 to E13. Read it as a description, not as the place to change.

### Architecture findings

None.

### Follow-up candidates

None.

## Whole run

The five causes K1, K3, K4, K5, K6 cover every failing member found except K2. I checked each as a prototype predicate in the scratch program against all fixtures and the 39 existing test inputs: each failing member outside K2 meets at least one, and only the two tests named under #2585 flip.

Limits: a string or comment that only an excluded branch opens stays the gap SHARED-FIX-012 states; builds that differ by project files or packages instead of directives are not visible to a fix and were not looked at.

Change doc: withholding for K1 and K3 to K6 brings the code back to SHARED-FIX-003 and SHARED-FIX-009, so it stays a bug fix, the corrected RH2005-007 sentence included. Option A of the question keeps today's output and writes a departure from SHARED-FIX-003 into the spec; the lead decides whether that needs one.

The prompt and the two issues carried no verdict. I ignored the issues' *Affected* sections as suspected causes.

### Fixtures

`//@file` starts another file of the same project, `//@project` another project that references the one before it.

**A01-form1**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif

public class C
{
    public int Value;
}

public class D
{
    public int Value { get; set; }
}

public class User
{
    public int Read(X x) => x.Value;
}
```

**A02-form2**

```csharp
using System;

public class MyAttribute : Attribute
{
    public int Value;

    private class Nested
    {
#if NEVER
        [My(
#else
        private int
#endif
        Value = 1
#if NEVER
        )]
#else
        ;
#endif
        public void M()
        {
        }
    }
}
```

**A03-form3**

```csharp
using System;

public class MyAttribute : Attribute
{
    public int Value;

    [Sub(Value = 1)]
    public void M()
    {
    }
}
//@file
#if NEVER
global using Sub = MyAttribute;
#else
global using Sub = OtherAttribute;
#endif

public class OtherAttribute : System.Attribute
{
    public int Value { get; set; }
}
```

**A04-form4**

```csharp
using System;

public class MyAttribute : Attribute
{
    public int Value;

    [Sub(Value = 1)]
    public void M()
    {
    }
}
//@file
using System;

public class SubAttribute :
#if NEVER
    MyAttribute
#else
    Attribute
#endif
{
#if !NEVER
    public int Value { get; set; }
#endif
}
```

**A05-param-type-in-signature**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User
{
    public int Read(
#if NEVER
        C
#else
        D
#endif
        x) => x.Value;
}
```

**A06-local-type-in-body**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User
{
    public int Read()
    {
#if NEVER
        var x = new C();
#else
        var x = new D();
#endif
        return x.Value;
    }
}
```

**A07-namespace-using**

```csharp
#if NEVER
using N1;
#else
using N2;
#endif
namespace N1 { public class C { public int Value; } }
namespace N2 { public class C { public int Value { get; set; } } }
public class User { public int Read(C x) => x.Value; }
```

**A08-conditional-shadow-no-name-excluded**

```csharp
public class C { public int Value; }
public class D : C
{
#if !NEVER
    public new int Value { get; set; }
#endif
}
public class User { public int Read(D x) => x.Value; }
```

**A09-base-same-file**

```csharp
public class C { public int Value; }
public class B { public int Value { get; set; } }
public class D :
#if NEVER
    C
#else
    B
#endif
{
    public int Read() => Value;
}
```

**A10-initializer-pattern-with-nameof**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public object M() => new X { Value = 1 }; }
```

**A11-property-pattern**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public bool M(X x) => x is { Value: 1 }; }
```

**A12-nameof**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public string M() => nameof(X.Value); }
```

**A13-static-using**

```csharp
#if NEVER
using static C;
#else
using static D;
#endif
public class C { public static int Value; }
public class D { public static int Value { get; set; } }
public class User { public int M() => Value; }
```

**A14-outside-attribute-argument**

```csharp
using System;
#if NEVER
using X = MyAttribute;
#else
using X = OtherAttribute;
#endif
public class MyAttribute : Attribute { public int Value; }
public class OtherAttribute : Attribute { public int Value { get; set; } }
public class User { [X(Value = 1)] public void M() { } }
```

**A15-escaped-name**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(X x) => x.@Value + x.\u0056alue; }
```

**A16-nested-group-and-elif**

```csharp
#if OTHER
using X = D;
#elif NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(X x) => x.Value; }
```

**A17-second-field-only**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int A, Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(X x) => x.Value; }
```

**A18-define-line-only-if-in-same-file-record**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public record C { public int Value; }
public record D { public int Value { get; set; } }
public class User { public X Read(X x) => x with { Value = 1 }; }
```

**B01-global-using-other-file**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(X x) => x.Value; }
//@file
#if NEVER
global using X = C;
#else
global using X = D;
#endif
```

**B02-base-class-other-file**

```csharp
public class C { public int Value; }
public class B { public int Value { get; set; } }
public class User { public int Read(D x) => x.Value; }
//@file
public class D :
#if NEVER
    C
#else
    B
#endif
{ }
```

**B03-shadow-other-file**

```csharp
public class C { public int Value; }
public class User { public int Read(D x) => x.Value; }
//@file
public class D : C
{
#if !NEVER
    public new int Value { get; set; }
#endif
}
```

**B04-factory-return-type-other-file**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read() => Factory.Create().Value; }
//@file
public static class Factory
{
#if NEVER
    public static C Create() => new();
#else
    public static D Create() => new();
#endif
}
```

**B05-directive-in-dependency-project**

```csharp
namespace Lib
{
#if !NEVER
    public class X { public int Value { get; set; } }
#endif
}
//@project
public class C { public int Value; }
public class X : C { }
namespace App
{
    using Lib;
    public class User { public int Read(X x) => x.Value; }
}
```

**B06-directive-in-consumer-other-file**

```csharp
public class C { public int Value; }
//@project
public class D { public int Value { get; set; } }
public class User { public int Read(X x) => x.Value; }
//@file
#if NEVER
global using X = C;
#else
global using X = D;
#endif
```

**B07-global-using-namespace-other-file**

```csharp
namespace N1 { public class C { public int Value; } }
namespace N2 { public class C { public int Value { get; set; } } }
public class User { public int Read(C x) => x.Value; }
//@file
#if NEVER
global using N1;
#else
global using N2;
#endif
```

**C01-attr-conditional-shadow-other-file**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    [Sub(Value = 1)]
    public void M() { }
}
//@file
public class SubAttribute : MyAttribute
{
#if !NEVER
    public new int Value { get; set; }
#endif
}
```

**C02-attr-directive-in-dependency-project**

```csharp
namespace Lib
{
#if !NEVER
    public class SubAttribute : System.Attribute { public int Value { get; set; } }
#endif
}
//@project
public class SubAttribute : App.MyAttribute { }
namespace App
{
    using Lib;
    public class MyAttribute : System.Attribute
    {
        public int Value;
        [Sub(Value = 1)]
        public void M() { }
    }
}
```

**C03-attr-other-part-directive-third-file**

```csharp
public partial class MyAttribute : System.Attribute { public int Value; }
//@file
public partial class MyAttribute { [Sub(Value = 1)] public void M() { } }
//@file
#if NEVER
global using Sub = MyAttribute;
#else
global using Sub = OtherAttribute;
#endif
//@file
public class OtherAttribute : System.Attribute { public int Value { get; set; } }
```

**D01-excluded-open-bracket-only-name-first**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
#if NEVER
        [My(1, Value = 1)]
        private int
#else
        private int
#endif
        Other = 1;
    }
    public MyAttribute(int i = 0) { }
}
```

**D02-active-call-in-other-build-attribute**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
        private static int Value;
        private static int My(int value) => value;
#if NEVER
        [
#else
        private int _x =
#endif
        My(Value = 1)
#if NEVER
        ]
#else
        ;
#endif
        public void M() { }
    }
}
```

**D03-active-brackets-collection-expression**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
        private static int Value;
        private static int My(int value) => value;
#if !NEVER
        private int[] _x =
#endif
        [My(Value = 1)]
#if !NEVER
        ;
#endif
        public void M() { }
    }
}
```

**D04-second-argument-behind-comma**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    public int Other { get; set; }
    private class Nested
    {
#if NEVER
        [My(Other = 2,
#else
        private int a,
#endif
        Value = 1
#if NEVER
        )]
#else
        ;
#endif
        public void M() { }
    }
}
```

**D05-comma-active**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
#if NEVER
        [My(Other = 2
#else
        private int a
#endif
        , Value = 1
#if NEVER
        )]
#else
        ;
#endif
        public void M() { }
    }
    public int Other { get; set; }
}
```

**E01-form1**

```csharp
public class C
{
    public int Value;
#if NEVER
}

public class User
{
    public int Read(C c) => c.Value;
}
#else
}
#endif
```

**E02-form2**

```csharp
public class C
{
#if NEVER
    public class N
    {
#endif
    public int A;
#if NEVER
    }

    public int Read(N n) => n.A;
#endif
}
```

**E03-form3**

```csharp
public class C
{
    public int A;
#if NEVER
}

public class D
{
#endif
    public int Read(C c) => c.A;
}
```

**E04-closing-then-derived-simple-name**

```csharp
public class C
{
    public int A;
#if NEVER
}
public class D : C
{
#endif
    public int Read() => A;
}
```

**E05-else-branch-balanced-active**

```csharp
public class C
{
    public int A;
#if NEVER
}
public class D
{
#else
    private int _x;
#endif
    public int Read(C c) => c.A;
}
```

**E06-only-active-braces-unbalanced**

```csharp
public class C
{
    public int A;
#if !NEVER
    private class N
    {
#endif
    }
    public class D
    {
        public int Read(C c) => c.A;
    }
#if !NEVER
}
#endif
```

**E07-nested-type-reader-closes-outer**

```csharp
public class O
{
    public class C
    {
        public int A;
#if NEVER
    }
#endif
    public int Read(C c) => c.A;
#if !NEVER
    }
#endif
}
```

**E08-partial-other-part-name**

```csharp
public partial class C { public int A; }
//@file
#if NEVER
public class D
#else
public partial class C
#endif
{
    public int Read(C c) => c.A;
}
```

**E09-partial-other-part-namespace**

```csharp
namespace N { public partial class C { public int A; } }
//@file
#if NEVER
namespace M;
#else
namespace N;
#endif
public partial class C
{
    public int Read(N.C c) => c.A;
}
```

**E10-partial-namespace-active-braces-only**

```csharp
namespace N { public partial class C { public int A; } }
#if !NEVER
namespace N {
#endif
public partial class C
{
    public int Read(N.C c) => c.A;
}
#if !NEVER
}
#endif
```

**E11-partial-field-moved-in-own-file-reader-without-directive**

```csharp
public partial class C
{
#if NEVER
    public partial class N
    {
#endif
    public int A;
#if NEVER
    }
#endif
}
//@file
public partial class C
{
    public int Read(N n) => n.A;
    public partial class N { private int _b; }
}
//@file
public partial class C
{
#if !NEVER
    public partial class N { public int A { get; set; } }
#endif
}
```

**E12-partial-arity**

```csharp
public partial class C { public int A; }
public partial class C
#if NEVER
    <T>
#endif
{
    public int Read(global::C c) => c.A;
}
```

**E13-partial-outer-type-name**

```csharp
public partial class O { public partial class C { public int A; } }
public partial class
#if NEVER
    P
#else
    O
#endif
{
    public partial class C { public int Read(O.C c) => c.A; }
}
```

**E14-method-level-braces**

```csharp
public class C
{
    public int A;
    public void M()
    {
#if NEVER
    }
}
public class D
{
    public void N(C c)
    {
        c.A = 1;
#endif
    }
}
```

**E15-partial-other-part-excluded-read**

```csharp
public partial class C { public int A; }
//@file
#if NEVER
public class D
#else
public partial class C
#endif
{
#if NEVER
    public int Read(C c) => c.A;
#endif
}
```

**E16-partial-header-other-part-named-attr**

```csharp
public partial class C { public int A; }
public partial
#if NEVER
    struct D
#else
    class C
#endif
{
    public int Read(C c) => c.A;
}
```

**H01-pinned-outside-attr-and-unrelated-if**

```csharp
using System;
public class C
{
    public int Value;
#if NEVER
    private int _count;
#endif
}
public class User { [Other(Value = 1)] public void M() { } }
public class OtherAttribute : Attribute { public int Value { get; set; } }
```

**H02-pinned-inside-mentions**

```csharp
using System;
public class C
{
    public int Value;
    [Obsolete(nameof(Value))]
    public int Read()
    {
        Value = 1;
#if NEVER
        if (Value == 1)
        {
            return Value;
        }
#endif
        return 0;
    }
}
```

**H03-body-if-other-file-same-name-elsewhere**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(D x) => x.Value; }
//@file
public class E
{
    public void M()
    {
#if NEVER
        System.Console.WriteLine();
#endif
    }
}
```

**H04-member-if-other-file-same-name-elsewhere**

```csharp
public class C { public int Value; }
public class D { public int Value { get; set; } }
public class User { public int Read(D x) => x.Value; }
//@file
public class E
{
#if NEVER
    private const int Size = 1;
#else
    private const int Size = 2;
#endif
}
```

**H05-base-list-if-no-use**

```csharp
public sealed class C
#if NEVER
    : System.IDisposable
#endif
{
    public int Value;
#if NEVER
    public void Dispose() { }
#endif
    public int Read() => Value;
}
```

**H06-partial-two-parts-if-in-other-body**

```csharp
public partial class C { public int Value; }
public partial class C
{
    public int Read()
    {
#if NEVER
        System.Console.WriteLine();
#endif
        return Value;
    }
}
```

**H07-assignment-behind-directive-and-second-initializer**

```csharp
public class C
{
    public int Value;
    private int _a;
    public void M()
    {
#if NEVER
        _a = 1;
#endif
        Value = 1;
    }
}
```

**H08-if-else-split-statement**

```csharp
public class C
{
    public int Value;
    public int M(bool a, bool b)
    {
#if NEVER
        if (a)
        {
#else
        if (b)
        {
#endif
            return Value;
        }
        return 0;
    }
}
```

**H09-data-member-name**

```csharp
public class C
{
    [System.Runtime.Serialization.DataMember(Name = "name")]
    public string Name;
}
//@file
public class E
{
#if NEVER
    private int _a;
#endif
}
```

**F02-cref-outside**

```csharp
#if NEVER
using X = C;
#else
using X = D;
#endif
public class C { public int Value; }
public class D { public int Value { get; set; } }
/// <summary><see cref="X.Value"/></summary>
public class User { }
```

**F03-balanced-nested-group-unbalanced-segment**

```csharp
public class C
{
    public int Value;
#if NEVER
    public void M()
    {
#if OTHER
        Foo();
#endif
    }
#endif
    public int Read() => Value;
}
```

**F04-method-braces-closes-type-read**

```csharp
public class C
{
    public int A;
    public void M()
    {
#if NEVER
    }
}
public class D
{
    public int N(C c)
    {
        return c.A;
#endif
    }
}
```

**F05-field-file-directive-reader-part-no-directive**

```csharp
#if NEVER
namespace M;
#else
namespace N;
#endif
public partial class C { public int A; }
//@file
namespace N
{
    public partial class C { public int Read(C c) => 0; public string S() => nameof(M.C.A); }
}
//@file
namespace M
{
    public partial class C
    {
#if !NEVER
        public int A { get; set; }
#endif
    }
}
```

**F06-parenthesis-hidden-by-directive-in-front**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
        private const int Value = 2;
#if NEVER
        [My
#else
        private int _x = Foo
#endif
        (
#if NEVER
        Value = 1
#else
        Value
#endif
        )
#if NEVER
        ]
#else
        ;
#endif
        private static int Foo(int a) => a;
    }
}
```

**F07-active-name-equals-excluded-open**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
        private const int Value = 2;
        private static int Foo(int a) => a;
#if NEVER
        [My
#else
        private int _x = Foo
#endif
        (Value
#if NEVER
        = 1)]
#else
        );
#endif
        public void M() { }
    }
}
```

**F08-directive-field-initializer-of-nested-static-bool**

```csharp
using System;
public class MyAttribute : Attribute
{
    public int Value;
    private class Nested
    {
        private static int Value;
#if NEVER
        [My(Other = 2,
#else
        private int a =
#endif
        Value = 1
#if NEVER
        )]
#else
        ;
#endif
        public void M() { }
    }
    public int Other { get; set; }
}
```
