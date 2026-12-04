Role: skeptic
Commit: 5069184
Verdict: #1446: output question (the recommended answer keeps the draft); #1959: output question (escalation 10 named; the recommended answer keeps the draft)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. `00-lead.md` repeats the agent-footer comment on thoenissen/Reihitsu#1959 that says "the early return is narrowed to 'no brace body'". That is a prescribed solution from an `agent-filed` issue, so I read it as a proposal. RH5404-006 states the same boundary on its own merits.

The spec draft holds. I found no conflict with another spec, with `shared/`, or with the formatter. This handover adds two output questions (one per issue), one architecture finding, two corrections for the spec author, and the candidate inputs below.

Fixtures are in `/tmp/sk/` (`in`, `f1`, `f2`, `big`, `lv`, `one`, `cd6`, `iss`). I delete them at the end of the run.

## thoenissen/Reihitsu#1446

### Premise

The analyzer gap is real. Users reach it through the analyzer during build and in the IDE, and through the RH5404 code fix from the lightbulb and Fix All. `RH5404ElementMustNotBeOnSingleLineAnalyzer.OnDeclaration` reports only when `openBraceLine == closeBraceLine`.

`scripts/apply-fix.sh RH5404 /tmp/sk/in` on 17 fixtures (LF and CRLF) gave `2 fixed, 32 no-diagnostic, 0 parse-error`. Every RH5404-005 shape below is `no-diagnostic` today, both opening and closing sides, for every kind (`a`–`f`, `i`, `j`, `l`, `p`, `q`). `scripts/compile-fixture.sh /tmp/sk/in`: 17 of 17 compile.

The formatter goal is already met on `main` (293d967). `scripts/format.sh` on the issue's own sample, plus a class `T` with the same two properties, gives:
```csharp
class J
{
    int _y;
    int _z;
}

static class E
{
    extension(int x)
    {
        public int A => x;
        public int B => x;
    }
}

class T
{
    public int A => 1;
    public int B => 2;
}
```
An extension block gets the same layout as a type, with no blank line between one-line properties. I agree with lead decision 1: drop the goal, and nothing visible changes.

### Mechanism and candidates

_N/A._ This is a behavior change. The analyzer's dispatch is the eight registered kinds: `ClassDeclaration`, `StructDeclaration`, `InterfaceDeclaration`, `RecordDeclaration`, `RecordStructDeclaration`, `UnionDeclaration`, `EnumDeclaration`, and `ExtensionBlockDeclaration`. They give seven `BaseTypeDeclarationSyntax` types, and `VerifyBaseTypeDeclarationTypesAreFullyEnumerated` pins them. The location differs only for `ExtensionBlockDeclarationSyntax`, which is reported on `extension`.

### Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-004/FC-019/FC-021 (trivia in the brace gap), FC-013, FC-016, FC-026, FC-027, FC-007, FC-008, FC-017, FC-028, and FC-030 (see *Output questions*).

**FC-013 holds, but only because the boundary is token-based.** The formatter output of every fixture in `/tmp/sk/in` leaves no token on a line it shares with a brace. I ran `scripts/format.sh` twice (`/tmp/sk/f1`, then `/tmp/sk/f2`). The second run reported `Formatted 0 of 17 file(s).` and `diff -r` was empty. Its output does keep comments behind the opening brace:
```csharp
class P1
{ /* c */
    int _a;
}
```
(input `class P1 { /* c */ int _a;⏎}`)
```csharp
class P2
{ /* a
   b */
    int _a;
}
```
(input `class P2 { /* a⏎   b */ int _a;⏎}`) and `class P3⏎{ // c⏎    int _a;⏎}`. An implementation that reads "anything but whitespace behind `{`" instead of "the first token" would flag this output, which is FC-013. These three outputs must stay unreported, and the RH5404 formatter test class (`RH5404ElementMustNotBeOnSingleLineFormatterTests`) is the place for that check. None found.

**Predicate matrix (RH5404-005).** The rule is reported when either side holds:

| Axis | Members |
|---|---|
| Side | opening only (J); closing only (K); both (`class B { int _a;⏎    int _b; }`, exactly one diagnostic, RH5404-002); neither (M) |
| Position of `{` | header line (J); its own line (L); header line with nothing behind it (N, not reported) |
| Trivia between brace and token | none; `/* */` on the brace line with the token behind it (reported: `class P1 { /* c */ int _a;⏎}`); `/* */` behind the last token on the closing line (reported: `class K1⏎{⏎    int _y; /* c */ }`); `//` end-of-line behind `{` (not reported, P / `l_eol_comment`); a multi-line `/* */` that starts on the brace line with the token on a later line (not reported, `k_ml_comment`); `/** */` behind `{`; a directive (always on its own line, so the token is on a later line: not reported, `class Q {⏎#pragma warning disable CS0169⏎    int _a;⏎}`) |
| Adjacent token | a modifier or type keyword; `[` of an attribute list (`p_attr_open`: `class A1 { [Obsolete] int _a;⏎}`); `class` of a nested type (`q_nested_open`); an enum identifier; an enum comma on the closing line (`enum F1⏎{⏎    A, B, }`, reported, and RH5409 reports it too); a nested type's `}` (`f_nested_close`); the `;` of a member |
| Kind | class, struct, interface, record (with parameter list and body: `record R1(int X) { int _y;⏎}`), record struct, union, enum, and extension block, the last both opening side and closing side (`e_ext_close`: `extension(int value)⏎    {⏎        public int A => value; }`, reported on `extension`) |
| Members | one; two; three or more (the *Picking the last element* matrix: in a three-member body only the first or the last member decides, so `class K⏎{⏎    int _a;⏎    int _b; int _c;⏎}` is not reported) |
| Empty body, braces on two lines | `class Q⏎{⏎}` and `class Q { // c⏎}` (no token between the braces): not reported |
| Nesting (FC-027) | an outer type reported only because the inner type's `}` shares its closing line (`class O1⏎{⏎    class I⏎    {⏎    } }`); an outer type reported only because the inner type's `class` shares its opening line (`class O2 { class I⏎    {⏎        int _a;⏎    }⏎}`, with I not reported); both reported (`class O⏎{⏎    class I⏎    {⏎        int _a; } }`) |

Existing coverage: the spec's RH5404-005 examples (J, K, L, E, F, extension opening side; M, N, P, Q, G) are new, and no test pins them. `VerifyNoDiagnosticsWhenCodeIsClean`, `VerifyMultiLineExtensionBlockIsNotFlagged`, `UnionWithoutBodyOrWithBracesOnDifferentLinesIsNotReported`, and `VerifyAttributeOnOwnLineWithMultiLineBodyIsNotFlagged` already pin bodies that have their braces on their own lines. They stay green and need no new duplicate. Not found anywhere: the extension block on the closing side, the comment cells, the enum trailing comma on the closing line, the three-member boundary, and the nesting cells.

**Fix (RH5404-003 on the new shapes).** The code is unchanged, but the inputs are new:
- FC-028: the spec's fix outputs for J, K, F, and the extension block were checked only by whole-document formatting (`scripts/format.sh`). The fix formats a node in its document. Each fix example needs a code-fix test under LF and CRLF (FC-017). None found.
- FC-007 and FC-008: the nesting cells above with two diagnostics, through one fix and through Fix All (BatchFixer). `class O⏎{⏎    class I⏎    {⏎        int _a; } }` gives two overlapping diagnostics. Fix All must leave neither reported. None found for multi-line shapes. `VerifySingleLineTypeHoldingASingleLineExtensionBlockAndTheBlockBothGetAFix` covers the one-line pair.
- The comment cells: the fix of `class P1 { /* c */ int _a;⏎}` must keep `/* c */` (formatter output above), and the fix of `class K1⏎{⏎    int _y; /* c */ }` must give `int _y; /* c */⏎}`. None found.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH5404ElementMustNotBeOnSingleLineAnalyzer` | Must change: report the RH5404-005 shapes |
| Code fix `RH5404ElementMustNotBeOnSingleLineCodeFixProvider` | Must stay: it already formats any reported `BaseTypeDeclarationSyntax`. Its scope on large bodies is the output question below |
| Fix All | Must stay (BatchFixer); new overlapping inputs above |
| Formatter phases | Not involved: every new shape is already laid out, and both passes are identical |
| `Reihitsu.Core` | Not involved |
| Rule page `documentation/rules/RH5404.md` | Must change (done). One correction: "a member written on the line of the opening brace … is reported" should say the declaration is reported, because the diagnostic is on the type's name or `extension` (RH5404-002). Route this to the spec author |
| Tests | Must change: new tests for RH5404-005. Existing tests stay green (see above) |

### Refuse option

- **Withhold the fix for the RH5404-005 shapes.** The diagnostic stays and formatting the document corrects it. Cost: one condition in the provider. It saves nothing, because the fix needs no change for the new shapes. The requested change is an analyzer predicate of roughly 10–20 lines, with no new type and no new mechanism. The class is uncommon (a member on a brace line of a multi-line body) but not exotic: compact enums like `enum F⏎{⏎    A, B }` are its typical member. Refusing only makes sense as option B of the output question below.
- **Declare a shape unsupported:** not an option. No RH5404-005 shape costs a special case or a refusal anywhere.
- **Simpler option:** none. The predicate reads two token positions, and no Core helper decides "token on a brace line" for types.

### Output questions

**1 · RH5404 · Element must not be on a single line — fixing a multi-line type whose last member shares the closing brace's line**

Input:
```csharp
class K
{
    int  _a;


    [System.Obsolete, System.Serializable]
    void M() { var x = 1; }

    int P => _a;
    int _y; }
```

Before (`main`): not reported.

After, A (recommended): `K` is reported, and the fix formats the whole type, including members that are already on lines of their own:
```csharp
class K
{
    int _a;

    [System.Obsolete]
    [System.Serializable]
    void M()
    {
        var x = 1;
    }

    int P => _a;
    int _y;
}
```

After, B: `K` is reported, no fix is offered, and formatting the document corrects it.

Why A: the fix already formats everything inside a one-line body today (`class A { int  _x; [System.Obsolete, System.Serializable] void M() { var y = 1; } }` becomes the same laid-out code with `int _x;`, split attributes, and a block body). Narrowing what the fix touches inside a type is tracked for RH5404 as a whole by thoenissen/Reihitsu#1774.

Evidence: the A output is `scripts/format.sh /tmp/sk/big/big.cs`. The fix formats the declaration through the formatter (RH5404-003), and the one-line comparison is `scripts/apply-fix.sh RH5404 /tmp/sk/one` on `main`. I raise this because the maintainer's answer to question 1 was given on two-member examples. Both A and B are consistent with RH5404-003 and SHARED-FIX-006 as one reads "the code the diagnostic is about". The lead may decide that question 1's answer already covers it.

### Internal choices

- How the predicate reads positions ("first token behind `{` starts on `{`'s line, last token in front of `}` ends on `}`'s line", as RH5404-005 words it). Equivalent forms read the same lines. For a type member the adjacent token is never a multi-line token: a member starts with a modifier, a keyword, an identifier, or `[`, and ends with `;` or `}`. For an enum it is an identifier, a literal, `)`, or `,`. So "starts" and "ends" give the same result for every reachable input. No visible difference. I recommend the spec's wording as it is.

### Issue goals

- "FMT-BREAK-002/-007 cover extension blocks … with blank lines between members": drop it. The first half is already met on `main` (293d967), and the blank-line half contradicts what the formatter writes for types (output above). Nothing visible changes (lead decision 1).
- "RH5404 reports every type body with members sharing the opening line": changed by the maintainer's answer 1A to both sides. Nothing further.
- The issue's statements "FMT-BREAK-002/-007 do not cover extension blocks today" and "the formatter keeps the extension block as written" are stale on `main`.

### Architecture findings

_None_ for this issue (see *Whole run*).

### Follow-up candidates

- Members that share a line between braces on lines of their own (M), and a type's opening brace on its header line (N). Both are decided non-goals of RH5404, and the formatter lays out both (P11). No rule reports either: `documentation/rules` has no member-per-line rule for types, and RH5402 excludes the braces of types. They are new-rule candidates and are not filed unless the lead wants them. I found no open issue for them.
- thoenissen/Reihitsu#1774 (fix scope inside RH5404 and other layout fixes): if answer A is taken, add the multi-line RH5404-005 shape to its cases, because it widens how much a single RH5404 fix reformats.

## thoenissen/Reihitsu#1959

### Premise

Real. Users reach it through the analyzer during build and in the IDE. `OnDeclaration` returns early when `typeDeclaration.SemicolonToken.IsKind(SyntaxKind.SemicolonToken)` (line 51–53), which is also true for a semicolon behind `}`.

`scripts/apply-fix.sh RH5404 /tmp/sk/in` reports nothing for `class C2 { int _x; }; // note` / `class C3 { int _y; };` (`h_semi_note`), `extension(int value) { };` / `extension(long value) { public long A => value; };` (`m_ext_semi`), and `class G1 { int _x;⏎};` / `class G2⏎{⏎    int _x; };` (`n_semi_close`). It does report `class H1 { class I1 { int _x; }; }` (H1 only, fixed to the layout without `;`). An enum with `};` is already reported.

The issue's "Before" output (`};` kept by the formatter) is stale. `scripts/format.sh` on `h_semi_note` gives `class C2⏎{⏎    int _x;⏎} // note`, and FMT-STRUCT-031 removes the semicolon.

### Mechanism and candidates

_N/A_ as a behavior change. Still, the cause is a decidable rule: "the semicolon token is present" is taken to mean "no brace body". The same reading was removed from the empty-type rules (`EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport`, lines 54–58, now tests `OpenBraceToken`). See *Whole run*, *Architecture findings*.

### Breaking inputs

Failure classes: FC-003, FC-004/FC-005/FC-019/FC-020/FC-021, FC-006 (language version), FC-007, FC-008, FC-015, FC-017, and FC-027.

**Body and semicolon.** RH5404-006 must report exactly when RH5404-001 or RH5404-005 does:

| Shape | Expected | Existing test |
|---|---|---|
| `class C { int _x; };` and every other kind with members (struct, interface, record, record struct, union, extension block) | reported; fix → laid out, no `;` | none found (enum: `VerifyFixAllRemovesTheSemicolonBehindOneLineEnums`) |
| empty `class D { };` (and struct, interface, record, record struct, union) | reported; fix → `class D;` (FMT-STRUCT-017) | none found |
| empty `extension(int value) { };` | reported; fix → braces on two lines, no `;` (`m_ext_semi` formatter output) | none found |
| `record R(int X) { };` (parameter list and empty body) | reported; fix → `record R(int X);` | none found |
| `class G { int _x;⏎};` and `class G2⏎{⏎    int _x; };` (RH5404-005 with `;`) | reported once | none found |
| `class S⏎{⏎    int _x;⏎};` and `class S1⏎{⏎    int _x;⏎}⏎;` | not reported | none found |
| `class Q⏎{⏎};` | not reported (RH5412 reports it) | none found |
| `class E;`, `record struct P(int X);`, `union V(int, string);`, `class C<T> where T : class;` | not reported. A narrowed check that tests only `IsMissing` would report these, because a default `OpenBraceToken` is not "missing". The tests listed cover the forms without a constraint clause; the constraint form is none found | `VerifyClassSemicolonBodyDoesNotProduceDiagnostics`, `VerifyStructSemicolonBodyDoesNotProduceDiagnostics`, `VerifyRecordSemicolonBodyDoesNotProduceDiagnostics`, `VerifyRecordStructSemicolonBodyDoesNotProduceDiagnostics`, `VerifyInterfaceSemicolonBodyDoesNotProduceDiagnostics`, `VerifyPrimaryConstructorRecordStructDoesNotProduceDiagnostics`, `UnionWithoutBodyOrWithBracesOnDifferentLinesIsNotReported` |

**Language version (FC-006).** `scripts/format.sh /tmp/sk/lv/lv.cs --lang-version 11` on `class D { };⏎⏎class Q⏎{⏎};` writes `class D⏎{⏎}` and `class Q⏎{⏎}`. So the RH5404 fix of `class D { };` below C# 12 gives braces on two lines, which RH5404 does not report again. RH5412 reports neither under C# 11 (`scripts/apply-fix.sh RH5412 /tmp/sk/lv --lang-version 11`: `no-diagnostic`). Candidate: `class D { };` at C# 11. None found.

**Both sides of the removed `;` (matrix).** The fix removes the semicolon through the formatter.

| Side | Trivia | Line | Expected |
|---|---|---|---|
| trailing trivia of `}` | `/* */`, `/** */`, `//`, `#if…#endif` (and with disabled text), `#pragma` | same line; own line | reported, no fix (RH5404-004) |
| leading trivia of `;` | same members | same line; own line | reported, no fix |
| trailing trivia of `;` | `/* */`, `//` | same line | fix offered; the comment follows `}` (`h_semi_note`: `} // note`) |
| leading trivia of the token behind `;` | a comment or a directive above the next declaration | own line | fix offered; the trivia stays where it is |
| none | – | `;` on the brace's line; `;` on a line of its own | fix offered, `;` removed |

The helper's decision for classes is pinned per trivia member by `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests.HasMeaningfulTriviaInFrontOfSemicolonReturnsTrueForTriviaBetweenClosingBraceAndSemicolon` and `…ReturnsFalseWithoutTriviaBetweenAClosingBraceAndItsSemicolon`. These cover comments on their own line and behind the brace, a block comment, a directive, disabled text, a record with a body, a comment behind the semicolon, and only whitespace. Under coverage-first, the provider needs only its wiring per kind: `class C { int _x; } /* c */;` and the extension block with `} /* c */;` reported without a fix (spec examples), and `class C { int _x; }; // note` fixed. None found for a non-enum kind. The enum cells are pinned by `VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix`, `…OwnLineComment…`, `VerifyDirectiveInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix`, `VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed`, and `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindAnEnum`. `/** */` and `#pragma` are covered by neither suite. They are low priority, because the helper's check is "anything but whitespace or end of line".

**Nesting (FC-027, FC-008).** `class H { class I { int _x; }; }` now carries two diagnostics. Fix All must leave neither. Today H alone is fixed in one iteration to `class H⏎{⏎    class I⏎    {⏎        int _x;⏎    }⏎}` (`o_nested_semi`). None found for the pair. Two existing tests must gain `{|RH5404:I|}` in their markup: `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration` (`class {|RH5404:H|} { class I { }; }`) and `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`. `VerifySingleLineExtensionBlockFollowedByASemicolonIsNotReported` flips to reported (RH5404-004's new example).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change: the early return becomes "no brace body" |
| Code fix | Must stay. The guard `HasMeaningfulTriviaInFrontOfSemicolon(declaration)` (provider line 74) already takes any `BaseTypeDeclarationSyntax`, and `IsSemicolonBehindClosingBrace` accepts every kind with a present `}`. The formatter already removes the semicolon |
| Fix All | Must stay; the nested pair above |
| Formatter | Not involved (FMT-STRUCT-017 and FMT-STRUCT-031 already apply; outputs above) |
| `Reihitsu.Core` | Not involved, unless the lead takes the helper option under *Architecture findings* |
| RH5412–RH5416, RH5418, RH5110 | Not involved. `class D { };` keeps its RH5412 diagnostic, and both fixes give `class D;` |
| Rule page | Not involved for #1959: the page names no semicolon exemption |
| Tests | Must change as listed above |

### Refuse option

- **Keep the exemption.** This is option C, and the maintainer rejected it (answer 2A).
- **Report but withhold the fix for every type with `};`.** It saves nothing, because the fix needs no change. The requested change is about two production lines.
- **Declare a shape unsupported (escalation 10).**
  - **Shape:** a comment, a directive, or disabled text between the closing brace of a type, enum, extension block, or block-scoped namespace and the semicolon that declaration owns behind that brace. It covers the brace's trailing trivia through the semicolon's leading trivia, and it excepts trivia behind the semicolon.
  - **Special cases it would delete:** the RH5404-004 guard in the RH5404 provider, the RH5110-005 guard (`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider`, line 103), the semicolon branch of `HasMeaningfulBodyTrivia` behind SHARED-EMPTY-005 in the RH5412–RH5416 and RH5418 fixes, and FMT-STRUCT-031's carry-over of trivia "whatever lies between the brace and the semicolon".
  - **What it would refuse:** nothing people commonly write, since a stray semicolon with a comment in front of it is rare. But it would make the CLI refuse whole files that it formats correctly today.
  - **Recommendation:** do not declare. Each guard is one call to one shared Core helper, and the formatter already handles the gap. The shape is not what this run is about.
- **Simpler option:** reuse the existing reading. The empty-type helper already tests `OpenBraceToken.IsKind(SyntaxKind.OpenBraceToken)`, and `RH2111TypesShouldNotExceedTheLineLimitAnalyzer` (line 64) and `OrderingDeclarationUtilities` (line 631) do the same. Use the same expression; see *Architecture findings*.

### Output questions

**2 · RH5404 · Element must not be on a single line — declaring a comment between a type's closing brace and a semicolon behind it unsupported**

Input:
```csharp
class C { int _x; } /* c */;
```

Before (`main`): RH5404 does not report it. `reihitsu-format` writes
```csharp
class C
{
    int _x;
} /* c */
```

After, A (recommended), not declared (the draft): RH5404 reports `C` and offers no fix, and `reihitsu-format` writes the output above.

After, B, declared unsupported:
```csharp
class C { int _x; } /* c */;
```
`error: <path>(1,21): unsupported syntax: <reason>. The file was left unchanged.` (column 21 is the comment; the reason text would be written by the change that declares the shape)
No fix is offered on this code for RH5404, RH5110, or RH5412 to RH5416 and RH5418.
It would be declared in a change of its own.

Why A: the formatter already handles this code correctly, and the code fixes need only one shared cheap check to stay safe.
Special cases it would delete: the code-fix checks for a comment in front of such a semicolon in four groups of rules, and the formatter's carry-over of that comment when it removes the semicolon.

### Internal choices

- The narrowed early return can be written as `OpenBraceToken.IsKind(SyntaxKind.OpenBraceToken) == false` (the form the empty-type helper and RH2111 use), or as "semicolon present and not `IsSemicolonBehindClosingBrace`". Both give the same output. I recommend the first, because it states the spec's boundary ("has a brace body") directly and matches the other places that read it.

### Issue goals

- "Done when … reported and fixed under LF and CRLF": keep it. The tests above cover it.
- The issue's "Before" output with `};` is stale (now `}`), and its later footer comment says the same. Nothing visible depends on the issue text.
- "RH5404 holds the second copy of that check": correct; see *Whole run*.

### Architecture findings

See *Whole run*.

### Follow-up candidates

_None._ thoenissen/Reihitsu#2064 ("Analyzer: report a semicolon behind a type's closing brace") already tracks a rule for the stray semicolon itself, such as `class S1⏎{⏎    int _x;⏎}⏎;`, which RH5404 does not report.

## Whole run

### Architecture findings

**"Has a brace body" is stated in several places, and RH5404's copy drifted (FC-015).** The components are `RH5404ElementMustNotBeOnSingleLineAnalyzer` (lines 51–53, reads `SemicolonToken`) and `EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport` (lines 54–58, reads `OpenBraceToken`). The same decision is also read in `RH2111TypesShouldNotExceedTheLineLimitAnalyzer` line 64 and `OrderingDeclarationUtilities` line 631. Input that shows the drift: `class C { int _x; };`. The empty-type helper treats it as a brace body, and RH5404 treats it as "no body". `rg` found no other analyzer that reads a type's `SemicolonToken` as "no body", so no other sibling copy exists.

Recommendation: fix narrowly. Each place reads one Roslyn token kind, which is a property of the tree, not a policy. Once RH5404 uses the same expression, the copies agree. A shared helper would add a member for a one-liner. The lead decides.

### Corrections for the spec author

1. Change doc, *Visible output changes* §6, says "Before: not reported." for both inputs. That is wrong for `H`: on `main`, `H` in `class H { class I { int _x; } /* c */; }` is reported and fixed. `scripts/apply-fix.sh RH5404 /tmp/sk/cd6` gives `fixed (1 action(s), 1 iteration(s))` with the H/I layout of the spec. Only `C` and `I` are new.
2. The rule page sentence "a member written on the line of the opening brace, or on the line of the closing brace, is reported" names the wrong element. The declaration is reported, on its name or on `extension` (RH5404-002).

### Commands run

- `scripts/compile-fixture.sh /tmp/sk/in`: `17 fixture(s) — 17 compiled, 0 with errors`.
- `scripts/apply-fix.sh RH5404 /tmp/sk/in`: `2 fixed, 0 no-fix-offered, 32 no-diagnostic, 0 not-converged, 0 parse-error, 0 line-ending-drift`. The two fixed results are `o_nested_semi` under LF and CRLF.
- `scripts/format.sh` on `/tmp/sk/f1`, then on a copy in `/tmp/sk/f2`: `Formatted 17 of 17`, then `Formatted 0 of 17`. `diff -r` was empty.
- `scripts/format.sh /tmp/sk/lv/lv.cs --lang-version 11` and `scripts/apply-fix.sh RH5412 /tmp/sk/lv --lang-version 11`: the outputs quoted above.
- `scripts/format.sh /tmp/sk/big/big.cs`, `scripts/apply-fix.sh RH5404 /tmp/sk/one`, and `scripts/apply-fix.sh RH5404 /tmp/sk/cd6`: the outputs quoted above.
