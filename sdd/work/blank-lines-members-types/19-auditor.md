Role: auditor
Commit: adee848c15602fee927d8630f53ceaa489745a03
Verdict: findings

My prompt named the issues, the slug, the base and head, and the handovers. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: `adee848c` (branch `claude/ecstatic-brown-tgpkwx`, clean tree). Its only change on top of `b5d2344e` is `00-lead.md`.
- Base: `origin/main` at `a315c7b8ed3c51ce1ae40743138fe98f7ae25dda`. `git fetch` returned the same SHA, and `git merge-base --is-ancestor` confirms it is merged.
- Audit depth: full audit of `git diff a315c7b8..adee848c`, 171 files.
  - Production: `BlankLineMemberSpacingRewriter` (new), `BlankLineEditor`, `BlankLineBreakSpacingRewriter`, `BlankLineTokenCleanupRewriter` (the `CollapseLeadingBlankLines` helper is now `internal`), and `BlankLinePhase`.
  - Self-hosting reformat, blank lines only, in five analyzer and code-fix source files.
  - Specs, the change doc, `scripts/README.md`, and about 120 test files.
- The diff is what the handovers 01–18 describe.
- `scripts/lane-check.sh behavior-change --base a315c7b8` gives `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

Evidence was gathered by static tracing, plus these runs. Fixtures live under `/tmp/aud/`, outside the repository.
- `scripts/format.sh`, two passes:
  - 13 probe files in `/tmp/aud/fmt/`: regions, `#if`/`#elif`/`#else`, `#pragma` runs, file attribute lists, top-level statements, field-group comments, multi-line glued comments, every field and event group.
  - A composite file in `/tmp/aud/fmt3/`, under LF and CRLF.
  - The polarity probes and the split-field probe in `/tmp/aud/fmt2/`.
  - The run-across-region probe in `/tmp/aud/fmt4/`.
  - Every file was stable on the second pass. LF and CRLF gave the same output.
- `scripts/apply-fix.sh` (LF and CRLF):
  - RH5110 on a type and on a method. Only the constraint clause changes; the braced switch sections stay as written.
  - RH5404 on a one-line type and on a nested type. No blank line goes between members that keep their code. A member around a nested type that loses its semicolon gets the blank line, as RH5404-003 states. The fix converges in one iteration.
  - RH7101 with a method and with a field on the target's line. The split fields and the members get their own lines, and no blank line is added (SHARED-FIX-007).
  - RH5113 on a record with a semicolon reported nothing.

## thoenissen/Reihitsu#2177

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `tests/Reihitsu.Formatter.Test/Regression/Structural/FieldDeclarationSplitTests.cs`, `SpecExampleOrdinaryCommentInFrontAndCommentInsideTheFirstValueDoNotKeepTheDeclarationUnsplit` (expected value changed, line ~968); `sdd/specs/formatter/structural-transforms.md` FMT-STRUCT-030 example (~line 2137, changed); produced by `BlankLineMemberSpacingRewriter.ApplyFieldGroupSpacing` (line 112, the comment check reads only the post-split first declaration) | check 10 (visible output not decided) | – | undecided output | See *Finding 1 details* below the table | The lead asks it as an output question. (A) Remove the blank line, as the code does now: record it in the change doc's *Visible output changes* and in FMT-BLANK-022. (B) Keep the author's blank line behind the fields that a commented declaration splits into. The blank-line phase cannot tell which fields came from a split, so B needs that fact carried from the structural phase. A new type or a cross-phase prediction for this would fall under *Special cases do not grow the source*. |
| 2 | medium | `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs`, `FindCodeStartLineIndex`, the branch `else if (SyntaxTriviaUtilities.IsRegionDirective(trivia) == false)` (region directives are skipped while the directive run is read) | FC-003, FC-002 | – | PR-introduced | See *Finding 2 details* below the table | Add one formatter test (`AssertRuleResult`) for the shape above, tagged FMT-BLANK-026. |

#### Finding 1 details

Input:
```csharp
class C
{
    // The coordinates
    public int X, Y;

    private int _first = Offset(/* c */ 1), _second;
}
```

The expected output is now `public int Y;` followed directly by `private int _first …`. The author's blank line, which stood behind a declaration with a comment in front of it, is removed. On `main` it was kept.

Two readings of the maintainer's answers give different outputs:
- **S2 B** keeps it. The change doc records it as "an undocumented field behind a field with a comment in front of it keeps the blank line the author wrote". The reason S2 gives is that without the blank line, the next field reads as part of the commented block. That applies to the source here: `public int X, Y;` has the comment in front of it.
- **FMT-BLANK-022 read per post-split pair** removes it. `Y` has no comment of its own.

No answer names a split declaration, and the change doc does not list this output. The input is rare, since it already violates RH7101, but that does not decide a visible output (`squad/maintainer.md`, *Ask unless an example decides it*).

Class, by the comment in front of the declaration that is split:
- Remove the blank line:
  - `//` on its own line (pinned by the test and the spec example);
  - `/* */` on its own line;
  - `/* */` glued to the first token;
  - `///` and `/** */` when the document is parsed with documentation mode `None`, which splits the declaration.
- Hold: `///` and `/** */` in mode `Parse`. FMT-STRUCT-030 leaves that declaration unsplit, so it keeps its comment and its author's blank line.

Probe: `/tmp/aud/fmt2/d4.cs` gives `public int Y;` directly followed by `private int _z;`.

#### Finding 2 details

This branch has an observable effect in one shape only:
```csharp
    }
#if NEVER
    …
#endif
#pragma warning disable CA1822
    #region R
#pragma warning disable CA1823
    void O()
```

The run reaches across `#region` up to the first `#pragma`. The `#endif` above it then ends what stands above it, so a blank line goes behind the `#endif`. If the branch is changed to `break` on a region directive, the run starts at the second `#pragma`, the line above it is `#region`, which does not end, and no blank line goes behind the `#endif`.

The output today is correct per FMT-BLANK-026 ("blank lines and region directives aside", `/tmp/aud/fmt4/r1.cs`). But no test holds a region directive next to a directive run: `rg` over the formatter and analyzer tests finds such a region only in self-hosting sources with a comment between, which is no run. So the qualifier is tested on neither side.

Every other shape with a region beside a run gives the same output with or without the branch. I traced these:
- `#pragma`/`#region`/member;
- `#region`/`#pragma`/member;
- `#pragma`/`#region`/`#pragma`/member;
- comment/`#pragma`/`#region`/`#pragma`/member.

In each, the region line above the code start neither ends nor starts.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Two declarations form one field group (FMT-BLANK-022) | Both declarations' kind (`OrderingDeclarationUtilities.GetMemberKind`: `Field` or `EventField`), `IsConst`, and `IsStatic` (the `static` modifier via `DeclarationModifierUtilities.GetModifiers`) | FMT-BLANK-022's five groups and C1 A | Agree. `const` never carries `static`, so constants, static fields, and instance fields are three groups. A fixed buffer is an instance field. `EventDeclarationSyntax` (event with accessors) is `Event`, not `EventField`, so it is separated (`/tmp/aud/fmt/c20.cs`). | holds |
| Field-group gap holds a directive or disabled text → as written | Leading trivia of the second declaration's first token | The gap: the first declaration's last-token trailing trivia plus that leading trivia | Agree. A directive or disabled text cannot stand in trailing trivia. | holds |
| A comment stands in front of the second declaration | `ReadGapLines` lines 1..n, first non-whitespace trivia of each line | FMT-BLANK-022 ("a comment in front of the second declaration") with FMT-BLANK-011 and FMT-BLANK-018 | Agree for comments that start their line. A documentation comment continuing the first declaration's line is excluded, as the summary and FMT-BLANK-012 state. `CollapseLeadingBlankLines` then finds no leading blank-line run, so nothing is removed. | holds |
| A comment stands in front of the first declaration → author's blank lines kept | All leading trivia of the first declaration's first token | FMT-BLANK-022 ("in front of its first token") | Agree for the declaration the phase sees. Finding #1 is the split case, where source and phase see different declarations. | holds; see #1 |
| Separation point (FMT-BLANK-026) | Gap lines from the code in front (index -1) to the code behind (index `Count`), blank lines aside. *Ends*: an active `#endif`, or an active non-conditional, non-region directive. *Starts*: an active `#if`, a comment, or the code-start line. | FMT-BLANK-026 bullets | Agree. Inactive directives and disabled text neither end nor start. `#elif`/`#else` neither end nor start (`c34.cs`). Region directives neither end nor start (`c05`, `c06`, `c14`, `c15`). | holds |
| Directive run / gap left as written | Lines above the code start while they are non-conditional directives, region lines skipped. Returns -1 when only the run (and regions) stand above. | FMT-BLANK-026 directive-run paragraphs, O1 C, P1–P3 | Agree (`c09`, `c35`, `e1`, `r1`). The region-skip side is untested (#2). | holds; see #2 |
| Using block: last point only; namespace head: first point only | `FindSeparationPoints` trimmed to its last or first element | FMT-BLANK-023/024 with FMT-BLANK-026 bullets 2 and 3 | Agree. The decided `#if NET using …; #endif` tail and P2 A give the same output in both build configurations. | holds |
| A switch section behind a section that ends with `}` | Last token of the previous section's last statement | FMT-BLANK-025, after FMT-BLANK-004's `break` case | Agree. `EndsInBreak` is checked first. A section without statements cannot occur. | holds |
| Members of a list | Compilation unit, block and file-scoped namespace, class, struct, interface, record and record struct, union, extension block; enum not visited | FMT-BLANK-021 member lists (FMT-BREAK-007) | Agree. Two `GlobalStatementSyntax` are left to the statement rules, so a local function behind a statement gets no blank line from this rule (`c12.cs`). | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Field group for blank lines | `BlankLineMemberSpacingRewriter.AreOfOneFieldGroup`, built on the Core owners `OrderingDeclarationUtilities.GetMemberKind`/`IsConst`/`IsStatic`. `rg "OrderingMemberKindGroup.Field\b\|EventField"` finds no other grouping for blank lines. | one owner |
| Blank-line placement in a gap with a directive, for members, the header, and `}`-ending switch sections | `BlankLineEditor.FindSeparationPoints`/`FindCodeStartLineIndex`, the only owners. `rg -l "SeparationPoint"` finds `BlankLineEditor`, `BlankLineMemberSpacingRewriter`, and `BlankLineBreakSpacingRewriter`. | one owner |
| Blank line in front of a switch section | Two owners: `EnsureBlankLineBeforeSection` for the `break` case (FMT-BLANK-004/006) and `EnsureBlankLinesAtSeparationPoints` for the `}` case (FMT-BLANK-025/026) | Justified: the spec gives the two cases different directive placements on purpose ("The statement rules keep their own placement"). The divergence is follow-up F3 in `00-lead.md`. |
| Collapse of a leading blank-line run | `BlankLineTokenCleanupRewriter.CollapseLeadingBlankLines`, widened to `internal` and reused, not copied (decision 4) | one owner |
| Reading the lines of a gap | `BlankLineEditor.ReadGapLines` (new), next to `TokenGapAnalysis` and `HasBlankLineBeforeIndex` | The new reader needs a line list with each line's content index, and directives carry their own line break, which `TokenGapAnalysis` treats as ordinary content (see the remark at `HasBlankLineBeforeIndex`). It is a different query, not a copy of a policy. |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FieldGroupBlankLineTests`, `MemberBlankLineTests`, `HeaderBlankLineTests`, `MemberGapDirectiveBlankLineTests`, `SwitchSectionBehindClosingBraceBlankLineTests` (all new methods) | Exact output per FMT-BLANK-021–026 | Any differing byte, a second-pass change, or a phase alone changing the output, under LF or CRLF | `AssertRuleResult` (exact output, two passes, LF and CRLF, per-phase stability) | adequate; the region-aside cell is missing (#2) |
| `ReihitsuFormatterNodeBlankLineTests`: `SeparatesMembersInsideTypeTargetButNotTheTargetFromItsNeighbours`, `WritesNoBlankLineAroundMemberTarget`, `SeparatesSwitchSectionsInsideMethodTarget` | Node-level interior gets the blank lines; the target's surroundings do not (FMT-PIPE-010) | A blank line in front of or behind the target, or missing inside it | `AssertFormatsTarget` (exact document text) | adequate |
| `FormatNodeSeparatesMembersOfTypeTargetAsInItsDocument` | `FormatNode` gives the same interior as document formatting (FC-028) | Differing output for a detached type | Exact `Assert.AreEqual`, LF and CRLF, one pass | adequate for parity; idempotency is pinned by the document-level tests |
| `LongExpressionCostTests.ClassMethodsWithoutBlankLinesGrowLinearly`, `BracedSwitchSectionsWithoutBlankLinesGrowLinearly` | Linear cost (FC-046) | Superlinear growth | `AssertCostGrowsLinearly` | adequate; one `ReplaceToken` per member or section on that node only, and one list rebuild |
| RH3004, RH3202, RH3203, RH3208, RH5205 tests (S6), `RH5404…NestedTypeSemicolonTests.VerifySpecificationExampleOf…` | The fix writes the formatter's blank lines inside the node it lays out | A missing or extra blank line in the fix result | `VerifyCodeFix*`/`VerifyEachCodeFixWithEndOfLine`, LF and CRLF | adequate |
| `RH5020…FormatterTests`, `RH8303…FormatterTests` additions | Formatter output stays analyzer-clean (FC-013) | A diagnostic on the formatted text | Formatter-test base, exact output | adequate |
| `FieldDeclarationSplitTests.SpecExampleOrdinaryCommentInFront…` (changed) | — | — | `AssertRuleResult` | the helper is strong, but the expected value is undecided (#1) |

### Failure classes dismissed
- FC-001 — none of the new guards was narrowed from a wider decision; each inspects the span its requirement names (*Guard scope*).
- FC-004, FC-005, FC-019, FC-020, FC-021:
  - The phase inserts only `EndOfLine` trivia at line starts, before indentation, and never deletes a comment, directive, or disabled text. The field-group collapse removes only a leading run of blank-line trivia, and only when the gap holds no directive or disabled text.
  - Traced and probed every cell of *Trivia in a gap*:
    - none;
    - `/* */` on one line, on its own line, and glued;
    - `/** */` and `///`;
    - an active and a disabled `#if … #endif`, also with `#elif`/`#else`;
    - `#pragma` alone, in a run, after `#endif`, and before `#if`;
    - `#region`;
    - an end-of-line `//` on the line in front.
  - Every probe kept all trivia, matched the spec, and was stable on the second pass.
  - Hint 1 records how a disabled versus active group behind the using block is placed.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026 (rewrites), FC-029, FC-036, FC-045 — no token, literal, or name changes. Only blank lines are added or removed.
- FC-007, FC-008, FC-009, FC-018, FC-030:
  - No code-fix code changed.
  - The fixes that format through the formatter were re-checked with `apply-fix.sh`: RH5110, RH5404, and RH7101 converge in one or two iterations and stay within their target, as RH5110-003, RH5404-003, and SHARED-FIX-007 state.
  - The S6 whole-node fixes write FMT-BLANK-025 as decided.
- FC-010, FC-011, FC-012:
  - There is no loop-until-stable.
  - `BlankLineMemberSpacingRewriter` runs after the token cleanup, the comment boundary, and the region rewriter, and before the statement, break, and collapse rewriters.
  - No later sub-phase or phase removes a blank line it inserts (FMT-BLANK-009 covers only braces and brackets). On a second pass every separation point already holds its blank line.
  - Second-pass and CRLF probes were stable, and `AssertRuleResult` checks per-phase stability.
- FC-013 — the new blank lines satisfy RH5020, RH8303, RH5031, and RH5032. No analyzer reports a blank line between members. S1 resolved the glued-comment field case, and the RH5020/RH8303 formatter tests pin it.
- FC-014 — no new rule.
- FC-015, FC-016, FC-027:
  - Every member-list parent is visited: compilation unit, both namespace kinds, the five type kinds, union, and extension block.
  - Nesting is handled by visiting the children first.
  - Owners are in *Policy ownership*.
- FC-017 — *Assertion adequacy*.
- FC-028 — `FormatNodeSeparatesMembersOfTypeTargetAsInItsDocument` and `SeparatesMembersInsideTypeTargetButNotTheTargetFromItsNeighbours`. A member root has no sibling, so FMT-PIPE-010 holds.
- FC-031 — the summaries of `BlankLinePhase`, `BlankLineBreakSpacingRewriter`, its switch loop, `BlankLineMemberSpacingRewriter` with its methods, and the new `BlankLineEditor` methods describe the new code. The unchanged `EnsureBlankLineBeforeSection` summary still names only FMT-BLANK-004/006, which is now its only use.
- FC-032 — 17-test-implementer ran all projects after the last merge. The last compiled change, `0cd260fe`, changed no code, and the lead reports a green Release build on `b5d2344e`.
- FC-033, FC-034, FC-035:
  - Tests run under LF and CRLF.
  - `DecidedExampleIsSeparatedAtEveryHeaderMemberAndSwitchSectionGap` pins the maintainer's exact example.
  - The expected values came from spec examples checked before the implementation (03–06).
- FC-037 — no text-only claim in this run.
- FC-038 to FC-043 — no shape is declared or produced. Inserting blank lines moves no comment into a declared span, and no guard serves a declared shape.
- FC-040 — `IsCommentTrivia` covers both documentation modes. A `///` that is structured trivia carries its own line break, which `ReadGapLines` reads through `EndsWithLineBreak`. Both modes give the same placement. The split case under mode `None` is a member of #1.
- FC-044 — the separation points read the directives, never which code an `#if` excludes. Hint 1 notes the one place the parse still shows through.
- FC-046 — linear (*Assertion adequacy*); `ReadGapLines` and `FindSeparationPoints` are linear in the gap's trivia.

### Architecture findings
_None._ The two switch-section placement owners differ by spec (*Policy ownership*), and #1 is an output question, not a structural defect.

### Hints
1. **Disabled versus active group behind the using block.** A conditional group that holds a *type* directly behind the using block is placed by its condition's polarity on the CLI, which defines no preprocessor symbols (`rg PreprocessorSymbol src` finds none):
   - `using System;` / `#if X` / `class D…` / `#endif` / `class C` (group disabled): no blank line in front of `#if`, one behind `#endif`.
   - The same layout with `#if !X` (group active): blank lines in front of `#if` and behind `#endif`.

   Probes: `/tmp/aud/fmt2/d1.cs` and `/tmp/aud/fmt2/d2.cs`. Both outputs follow FMT-BLANK-026 as written: the last separation point of the gap behind the using block, and the formatter does not read disabled text. So this is not a finding. The maintainer may want to know that "a conditional group at the end of the block stays with the block" also catches a disabled group that holds a type or a file attribute list (`d3.cs`).
2. `BlankLineMemberSpacingRewriter.EndsLine` and the inline `previousSection.GetLastToken().TrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine)` in `BlankLineBreakSpacingRewriter` state the same one-line fact twice. This is cosmetic and not a finding.

### Follow-up candidates
_None new._ F1–F4 in `00-lead.md` stand. Hint 1 is decided behavior under FMT-BLANK-026, not a defect.

## thoenissen/Reihitsu#2065

The type-declaration gaps (top-level, nested, in block and file-scoped namespaces, behind top-level statements, with comments and directives) are the same mechanism, FMT-BLANK-021 in `BlankLineMemberSpacingRewriter.SeparateMembers`. They are audited above. No finding is specific to this issue, and #1 and #2 apply to the shared phase.

## Whole run

- Check 1:
  - Every goal of both issues is specified and implemented with tests: the decided example, members, types, the using block, the namespace head, `}`-ending switch sections, the field-group exception, enum members unchanged, and no blank line next to braces.
  - Excluded by decision 2: extern aliases and file attribute lists.
- Checks 8 and 9:
  - No `TODO` and no tracker number in the added source or test lines (`rg` over `git diff … src tests`).
  - The edits outside the formatter are the self-hosting reformat the change requires, plus test and spec expectations.
- Check 10: every changed expected value I sampled follows an answer, except #1. The sample covered the removals in `CommentBeforeBraceBlankLineTests`, `GluedCommentBlankLineTests`, `TrailingTriviaCleanupTests`, `MemberAccessInsideListElementTests`, `ModifierTupleTypeSpacingTests`, `MultiLineCommentGapSpacingTests`, and `StructuralTransformRequirementTests`, plus `HeaderElementLineStartTests`, `CliLanguageVersionEndToEndTests`, `CommentBelowMultiLineTrailingBlockCommentTests`, RH5404, RH7101, and the trivia-free tooling tests. The answers they follow are Q6 A, C1 A, S1 A, C2, and decisions 2 and 9.
- Check 11: no guard serves only a rare class or a declared shape. The directive-run handling is the maintainer's O1 C, P1–P3.
- `scripts/README.md`'s new sentence holds. With comments and directives removed, every gap between two members of a type is inserted, or removed between fields of one group, in both outputs.
- No build or test was run: none of the findings turns on one.
