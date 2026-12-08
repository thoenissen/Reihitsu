# Trivia-free formatting — status inventory

Goal under test (maintainer): *the formatter can format C# code that was written entirely without trivia (no line breaks, no indentation, no comments) and decides every gap between tokens by itself.*

Measured on 2026-12-08. Read-only: nothing was committed or pushed.

## 1. What was checked

| | |
|---|---|
| Reihitsu commit | `69c6a114c90ab85efd7d69e16247f6c6fb7b4732` (origin/main, "Put the statement blank-line fixes' blank line behind leading directives (#2165)"), built with `scripts/build.sh` |
| Corpus 1 | `src/` of that commit — 968 `.cs` files |
| Corpus 2 | `thoenissen/Scruffy`, shallow clone at `42aefdfc` — 893 `.cs` files (outside `bin/`, `obj/`) |
| Language version | C# 15 (the CLI's `latest`) |

| | Reihitsu | Scruffy | Total |
|---|---:|---:|---:|
| Files | 968 | 893 | 1861 |
| Skipped as generated (formatter's own check) | 0 | 1 | 1 |
| Excluded: directives other than `#region` (`#pragma`, `#nullable`, `#if`) | 2 | 7 | 9 |
| **Measured** | **966** | **885** | **1851** |
| … of which `#region`/`#endregion` were removed together with the comments | 930 | 824 | 1754 |
| Refused as unsupported (A or B) | 0 | 0 | 0 |
| Formatter errors / crashes | 0 | 0 | 0 |
| Minifier failures | 0 | 0 | 0 |

Deviation from the brief, decided on the data: 94 % of all files carry `#region` directives, so excluding every file with a directive would have left no Reihitsu corpus. Region directives are organizational like comments, so files whose *only* directives are `#region`/`#endregion` had them removed with their lines, in F before both A and M are built. Files with any other directive are excluded as briefed.

Method, per file F (harness in the scratchpad, see the end):

- F′ = F with every comment removed by Roslyn (`//`, `/* */`, `///`, `/** */`); a comment on a line of its own is removed with its line. F′ was verified to parse without errors and to have F's token stream.
- A = format(F′).
- M = F′ re-emitted from its tokens, with nothing between two tokens unless the lexer needs a space (a pairwise `ParseTokens` check, then a re-parse loop that compares the token stream). Every M parsed without errors with F′'s token stream; the loop never had to add a space.
- B = format(M). Formatting goes through `ReihitsuFormatter.FormatSyntaxTree` after `GetDocumentSkipReason`, exactly as `FormatCommandHandler` does; 40 randomly picked M files run through the built `reihitsu-format` CLI gave byte-identical B.
- Pass: B == A (line endings and end-of-file newline normalized). Because A and B always have the same token stream, every difference was recorded **per token gap** (line breaks, blank lines, column, spaces) and classified by the syntax node that owns the gap.

## 2. Pass rate

| | Strict pass (B == A) |
|---|---:|
| Reihitsu `src/` | 5 / 966 = **0.5 %** |
| Scruffy | 5 / 885 = **0.6 %** |
| Total | 10 / 1851 = **0.5 %** |

The 10 passing files are the `GlobalUsings.cs` files and one migration: files with only using directives.

The strict rate is low because three blank-line gaps occur in nearly every file. These are the what-if pass rates, where a file passes when all of its differences fall in the classes fixed so far:

| Assume fixed | Reihitsu | Scruffy | Total |
|---|---:|---:|---:|
| Blank lines after usings and behind the namespace declaration (G1, G2) | 10.9 % | 20.7 % | 15.6 % |
| + blank line between members (G3) | 24.3 % | 41.5 % | 32.5 % |
| + every other GAP class (spacing, enum, using/attribute, stacked using) | 27.2 % | 46.1 % | 36.3 % |
| + every *authored choice kept* class accepted | 100 % | 100 % | 100 % |

So after the GAP classes are fixed, the remaining 64 % of files differ from A only because A keeps an author's wrap or blank line. The section below says how many of those B results are long lines and not acceptable as they stand.

Line volume: A has 124,557 lines and B has 99,961. Lines over 150 characters: 1,959 in A and 4,773 in B. In 636 files B has more lines over 150 characters than A, and in 206 files B has a line over 300 characters (longest: 3,406 in Scruffy and 1,385 in Reihitsu).

## 3. Differences by gap class

The kinds are:

- **GAP**: B is not a canonical layout, and the formatter does not decide the gap.
- **AUTHORED**: authored choice kept. B is a plausible layout and differs only because the formatter keeps a wrap or blank line the author wrote in A. The column *B>150* counts the occurrences whose B line is longer than 150 characters. There "plausible" stops holding, because the formatter has no width-based wrap decision; no spec under `sdd/specs/formatter/` mentions a line length.
- **CONSEQUENCE**: a column difference that follows from another difference.

No gap anywhere had a line break in B that A lacks (`break-extra` = 0). On trivia-free input the formatter never wraps more than the author did. Every statement, block brace, accessor, switch arm, and member starts its own line, and every statement-level blank line rule (FMT-BLANK-001…004) fired: no blank line before `return`, `if`, loops, or around local declarations was missing.

| # | Kind | Class (the gap) | Occurrences | Files | B>150 |
|---|---|---|---:|---:|---:|
| G3 | GAP | Blank line between members not inserted (at least one of the two members is multi-line in B) | 5,608 | 1,350 | – |
| W1 | AUTHORED | Member-access / invocation chain not wrapped | 4,058 | 393 | 2,488 |
| W2 | AUTHORED | `&&` / `\|\|` chain not wrapped | 2,528 | 552 | 1,625 |
| W3 | AUTHORED | Argument list not wrapped | 2,160 | 355 | 1,803 |
| B1 | AUTHORED | Blank line between statements of one kind (author's grouping) | 1,874 | 572 | – |
| G2 | GAP | Blank line behind the file-scoped namespace `;` / between top-level types not inserted | 1,833 | 1,833 | – |
| G1 | GAP | Blank line between the using directives and the namespace / first declaration not inserted | 1,716 | 1,711 | – |
| B2 | AUTHORED | Blank line between single-line members (fields, auto-properties, interface members) | 1,536 | 394 | – |
| C1 | CONSEQUENCE | Column of initializer / anonymous-object / lambda-block lines differs (they are aligned behind an unwrapped chain or argument) | 1,425 | 96 | – |
| W4 | AUTHORED | Conditional `? :` not wrapped | 832 | 215 | 396 |
| C2 | CONSEQUENCE | Other column differences after a wrap that A has and B lacks | 603 | 41 | – |
| W5 | AUTHORED | Parameter list not wrapped | 567 | 84 | 431 |
| W6 | AUTHORED | Collection expression / initializer kept on one line (also with a trailing comma) | 439 | 26 | 433 |
| G4 | GAP | Enum members not placed one per line | 377 | 59 | (one line of 726 chars) |
| W7 | AUTHORED | Pattern combinator `or` / `and` chain not wrapped | 341 | 41 | 307 |
| G5 | GAP | Space missing behind `{` of a property pattern (`{Prop: x }`) | 252 | 119 | – |
| B3 | AUTHORED | Blank line between switch sections | 101 | 32 | – |
| W8 | AUTHORED | Other binary operator not wrapped (`??`, `\|`, `==`, `+`) | 94 | 35 | 67 |
| B4 | AUTHORED | Blank line between switch-expression arms | 74 | 5 | – |
| W9 | AUTHORED | Property pattern kept on one line | 34 | 6 | 34 |
| G6 | GAP | Space missing between a modifier and a tuple return type (`static(int A, int B) M()`) | 25 | 20 | – |
| G7 | GAP | Space missing in front of `switch` behind `)` / `]` (`N(x)switch`) | 19 | 16 | – |
| G8 | GAP | Space missing behind `{` of a one-line array initializer (`{1, 2 }`) | 14 | 8 | – |
| G9 | GAP | Space missing between a catch filter's `when` and `(` | 10 | 7 | – |
| G10 | GAP | Range operator `..` keeps the input's separator (`s[.. 1]`) | 7 | 4 | – |
| G11 | GAP | Using directive and assembly attribute list stay on one line (`using System;[assembly: …]`) | 6 | 6 | – |
| – | AUTHORED | Other blank lines (collection expression, anonymous object), base list not wrapped | 10 | 5 | 3 |
| G12 | GAP | A stacked `using (…)` statement stays on the line of the previous header; its block is indented a level too deep | 1 | 1 | – |

### Examples

Each example shows the M fragment, then B (the formatter on M), then A (the formatter on the commented-out original). G1–G12 are confirmed with minimal files through the built CLI; the input of each is the M line.

**G3 — blank line between members**

```csharp
// M
class C{void A(){}void B(){}}
// B
class C
{
    void A()
    {
    }
    void B()
    {
    }
}
```

From the corpus (Scruffy `LocatedAsyncJob.cs`): `private IServiceScope _scope;~LocatedAsyncJob(){Dispose(false);}` becomes, in B, the field directly followed by the finalizer. A has a blank line between them.

**G1 / G2 — blank lines at file level**

```csharp
// M
using System;namespace N;class C{}class D{}
// B
using System;
namespace N;
class C;
class D;
```

A has a blank line behind `using System;`, behind `namespace N;`, and between the two types.

**G4 — enum members**

```csharp
// M
enum E{A,B,C}
// B
enum E
{
    A, B, C
}
```

Scruffy `DpsReportEncounterTarget.cs` gives a 726-character member line. `sdd/specs/formatter/line-breaks.md` lists enum member lists as keeping the author's line breaks. That is a decision the formatter leaves to the author, which the goal does not allow.

**G5–G10 — spacing.** On trivia-free input the horizontal-spacing phase leaves these gaps as it finds them: for "a token pair no spacing rule covers" it keeps the gap, which here is the empty separator. A keeps the author's space.

```csharp
// M → B
return o is string{Length:1};           → return o is string {Length: 1 };          // A: { Length: 1 }
static(int A,int B)M()=>(1,2);          → static(int A, int B) M()                   // A: static (int A, int B) M()
static(int,int)?N()=>null;              → static(int, int)? N()                      // A: static (int, int)? N()
return N(x)switch{_=>0};                → return N(x)switch                          // A: N(x) switch
return new byte[]{1,2};                 → return new byte[] {1, 2 };                 // A: { 1, 2 }
catch(System.Exception)when(true){}     → catch (System.Exception) when(true)        // A: when (true)
return s[ .. 1];                        → return s[.. 1];                            // A: s[..1]
```

`[ .. 1]` is what the minifier must write, because `..1` alone does not lex back to the same tokens. The formatter removes the space in front of `..` and keeps the one behind it.

**G11 — using directive and assembly attribute**

```csharp
// M
using System;[assembly:CLSCompliant(true)]
// B
using System;[assembly: CLSCompliant(true)]
```

A puts the attribute list on its own line, with a blank line in front of it. The output is still valid C#.

**G12 — stacked using statements**

```csharp
// M
class C{void M(){using(var a=new System.IO.MemoryStream())using(var b=new System.IO.MemoryStream()){}}}
// B
class C
{
    void M()
    {
        using (var a = new System.IO.MemoryStream())using (var b = new System.IO.MemoryStream())
            {
            }
    }
}
```

**W1 — chain (authored choice kept)**

```csharp
// M
await CommandHandler.SelectRoles(Context,configurationId,values).ConfigureAwait(false);
// B
await CommandHandler.SelectRoles(Context, configurationId, values).ConfigureAwait(false);
// A
await CommandHandler.SelectRoles(Context, configurationId, values)
                    .ConfigureAwait(false);
```

The same class at length, from Scruffy `LogBetaCommandHandler.cs`: an embed-builder chain becomes one 782-character line in B.

**W2 — logical chain**

```csharp
// M
return body!=null||expressionBody!=null;
// B
return body != null || expressionBody != null;
// A
return body != null
       || expressionBody != null;
```

**W3 — argument list**

```csharp
// M
migrationBuilder.CreateIndex(name:"IX_LookingForGroupParticipants_UserId",table:"LookingForGroupParticipants",column:"UserId");
// B
migrationBuilder.CreateIndex(name: "IX_LookingForGroupParticipants_UserId", table: "LookingForGroupParticipants", column: "UserId");
// A
migrationBuilder.CreateIndex(name: "IX_LookingForGroupParticipants_UserId",
                             table: "LookingForGroupParticipants",
                             column: "UserId");
```

**B1 — statement grouping**

```csharp
// M
_client=null;_disposed=true;
// B
_client = null;
_disposed = true;
// A
_client = null;

_disposed = true;
```

**B2 — single-line members**

```csharp
// M
private Task _loadTask;private int _userId;
// B
private Task _loadTask;
private int _userId;
// A: the same with a blank line between them
```

**C1 — consequence of an unwrapped chain.** The initializer stays aligned under its `new`, now far to the right:

```csharp
// M
dbFactory.GetRepository<RaidUserRoleRepository>().Add(new RaidUserRoleEntity{UserId=user.Id,RoleId=roleId});
// B
dbFactory.GetRepository<RaidUserRoleRepository>().Add(new RaidUserRoleEntity
                                                      {
                                                          UserId = user.Id,
                                                          RoleId = roleId
                                                      });
// A
dbFactory.GetRepository<RaidUserRoleRepository>()
         .Add(new RaidUserRoleEntity
              {
                  UserId = user.Id,
                  RoleId = roleId
              });
```

Lambda block bodies behave the same way. In Scruffy `LookingForGroupCommandHandler.cs` the statements of a lambda block start in column 101 in B and in column 47 in A.

**W4 — conditional**

```csharp
// M
var bodyStart=hasPrefix?1:0;
// B
var bodyStart = hasPrefix ? 1 : 0;
// A
var bodyStart = hasPrefix
                ? 1
                : 0;
```

**W5 — parameter list**

```csharp
// M
public BracePlacer(TokenGapNormalizer gapNormalizer,string endOfLine){…}
// B
public BracePlacer(TokenGapNormalizer gapNormalizer, string endOfLine)
// A
public BracePlacer(TokenGapNormalizer gapNormalizer,
                   string endOfLine)
```

**W6 — collection expression with a trailing comma**

```csharp
// M
internal IReadOnlyList<IFormattingPhase>SubPhases{get;}=[new TabReplacementPhase(),new LineEndingNormalizationPhase(),];
// B
internal IReadOnlyList<IFormattingPhase> SubPhases { get; } = [new TabReplacementPhase(), new LineEndingNormalizationPhase(),];
// A
internal IReadOnlyList<IFormattingPhase> SubPhases { get; } = [
                                                                  new TabReplacementPhase(),
                                                                  new LineEndingNormalizationPhase(),
                                                              ];
```

**W7 — pattern combinators**

```csharp
// M
if(expressionSyntax is DefaultExpressionSyntax or LiteralExpressionSyntax){return true;}
// B
if (expressionSyntax is DefaultExpressionSyntax or LiteralExpressionSyntax)
// A
if (expressionSyntax is DefaultExpressionSyntax
                        or LiteralExpressionSyntax)
```

**B3 — switch sections.** For `case{TypeKind:TypeKind.Struct}:{return type.IsReadOnly;}default:{return true;}`, B has no blank line between the braced sections and A has one. B also shows G5: `case {TypeKind: TypeKind.Struct }:`.

## 4. Defects

- No crash, no refusal, and no formatter error in 3,702 formatting runs of A and B, plus 3,702 re-format runs for idempotency.
- No non-idempotent result: format(B) == B and format(A) == A for all 1,851 files.
- No invalid output: every B parses without errors and has exactly F′'s token stream.
- These are output defects on trivia-free input; the output is valid but wrong:
  - G5–G10, the spacing gaps. The horizontal-spacing phase keeps the input's gap for these token pairs, so the output depends on the input spacing. The minimal inputs are in section 3.
  - G11: `using System;[assembly:CLSCompliant(true)]` stays on one line.
  - G12: a stacked `using` stays on the line of the previous header, without a space after `)`, and its block is indented one level too deep.

## 5. Verdict

For trivia-free input the formatter is structurally complete. Every statement, brace, block, accessor, switch arm, and member gets its own line. Statement-level blank lines are decided. Indentation is decided. The output is always valid, never refused, and idempotent. It is **not** complete in three respects:

1. **Blank lines outside statements are never inserted.** There is none between usings and the namespace, behind the namespace declaration, between top-level types, or between members, so nearly every file fails (G1–G3). The blank-lines spec has no requirement for these gaps.
2. **The formatter never wraps on its own.** No break-extra occurs. Every chain, argument list, parameter list, logical chain, conditional, pattern chain, enum, and collection stays on one line. B has 2.4 times as many lines over 150 characters as A, with lines up to 3,406 characters. Alignment-based indentation then pushes initializers and lambda blocks far to the right (C1). The specs have no line-width concept, so today these wraps are authored choices by design.
3. **Some spacing pairs have no rule,** so their gap is kept as found (G5–G10), along with the two line-level leftovers G11 and G12.

Candidate "formatter completeness" milestone, in order of impact:

1. Blank line between members whenever one of the two is multi-line (G3: 5,608 occurrences, 1,350 files), and a decision for runs of single-line members (B2: 1,536).
2. Blank line behind the using block and behind a file-scoped namespace declaration, and between top-level types (G1 + G2: 3,549 occurrences, about every file).
3. A width-based wrap decision, with a line-length budget, for member-access chains, argument lists, and parameter lists (W1 + W3 + W5: 6,785 occurrences, 4,722 of them over 150 characters).
4. Width-based wrapping of `&&` / `||`, other binary operators, `? :`, and `or`/`and` pattern chains (W2 + W4 + W7 + W8: 3,795 occurrences, 2,395 over 150 characters).
5. Enum members one per line, or a width rule for them (G4: 377 occurrences in 59 files). This needs the line-breaks spec's non-goal for enum member lists to change.
6. Multi-line layout for collection expressions, initializers, and property patterns over a width (W6 + W9: 473 occurrences, 467 over 150 characters). This also removes most of C1.
7. Spacing rules for the uncovered pairs: property-pattern and array-initializer `{`, modifier → tuple return type, `)switch`, catch `when(`, and range `..` (G5–G10: 327 occurrences).
8. Line breaks for an assembly/module attribute behind a using directive and for stacked `using` statements, including the indentation of the stacked block (G11, G12).
9. Possibly blank lines between switch sections and between groups of statements (B1, B3). These stay authored unless the maintainer wants a rule.

## Reproduction

The scripts are kept in `/tmp/claude-0/-home-user-Reihitsu/5e741a31-cb99-54c4-b7a2-cb5c3d170d3b/scratchpad/trivia-free/`:

| Path | Purpose |
|---|---|
| `harness/TriviaFree.csproj`, `harness/Program.cs` | .NET 11 console app with a project reference to `Reihitsu.Formatter`; the `ReihitsuRoot` property points at a checkout. It removes comments, minifies, formats A and B, checks validity and idempotency, and writes per-gap differences as JSONL |
| `run.sh <reihitsu-checkout> <name>=<dir> ...` | Builds the harness, runs it per corpus, and prints the classification and the what-if table |
| `classify.py`, `cumulative.py`, `examples.py`, `aggregate.py` | Grouping into the classes above, the what-if pass rates, example lookup, and raw keys |
| `out/*.jsonl`, `dump/<corpus>/<file>/{F,M,A,B}.cs`, `minimal/m01–m10.cs` | Raw results, the four texts of every differing file, and the minimal reproductions after CLI formatting |
