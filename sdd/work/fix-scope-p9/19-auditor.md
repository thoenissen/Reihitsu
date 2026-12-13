Role: auditor
Commit: 822bd3b99a8b2fb6511c01c4325e7b990d8331b3
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 23–26), `13-auditor.md`, handovers `14`–`18`, the change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`, the specs, the repair diff `372f745..822bd3b`, and the measurements below.

## Scope

Repair delta against `372f745` (repair round 1), head `822bd3b99a8b2fb6511c01c4325e7b990d8331b3`. The checkout is the head; `git ls-remote origin refs/heads/main` gives `035a71bff6497bed704cf8154265d90e425deb8b`, which is the base and an ancestor of the head. The diff is what handovers 14–18 describe: RH5110 provider (tab withholding), RH5417 provider (initializer part), `KeptParts.KeepsLineBreaksIn` and the `LineBreakListRewriter` guard removed (that file is byte-identical to `origin/main` again), the specs RH5110-003, RH5417-003, FMT-PIPE-035 (citation), FMT-PIPE-038 (*The rest of the mode* and a new "does not decide" paragraph), the change doc, eleven new analyzer tests, and one deleted formatter test. `scripts/lane-check.sh behavior-change --head 822bd3b`: confirmed.

The repair changed the spec, but only the requirements the round-0 findings named, so scope did not grow into an unrelated surface. I audited every changed requirement in full — each new sentence and example against the code, the class of inputs it reaches, and the counterparts — and reused the round-0 evidence for unchanged requirements and code, which are byte-identical.

Measurements: `scripts/apply-fix.sh` on fixtures under `/tmp/aud19` (outside the repository). Throwaway worktrees of `372f745` and `035a71b` gave the comparison columns. LF and CRLF were identical in every arm.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Each cell the finding listed is now withheld. Tests pin three of them: body with the target in column 0 (`VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember`), header with the target in column 0 (`…CodeInFrontOfTheClauseWithATabInFrontOfALine`), and block body with the target in column 4 (`…AMethodBodyWithATabInFrontOfAStatement`). Measured on head as `no-fix-offered`: the header with the target in column 4 (`void P<T>(int a,⏎→→→  int b)`), the expression body (`=> Foo(1,⏎→…2);`), a local function's body, a nested type's member, and the shared-line path (`int a; class D<T> …⏎→T _x;`, checked on the original document; the separated member's part lines are the same text). The other side holds: a tab on a blank line, a trailing tab, a tab between tokens, a `#pragma` line, and a comment line above the declaration are all offered. A line with a tab inside a verbatim string, a block comment, or disabled text is withheld, as SHARED-FIX-013 (*Withholding*) classifies it: such a line holds text and is not one of the two kinds that keep their column. |
| 2 | closed | RH5110-003 *Code that cannot keep its lines* and change doc section 2 state the fallback, and two tests pin both sides. I also measured the exact boundary, which no RH5110 test pins (see *Hints*). With `2);` landing in exactly column 4 the code is kept. One column further left, it falls back to the block body. A column-0 comment line between the two lines does not count. All three match the bullet. |
| 3 | closed | RH5417 `GetParts` adds `GetTokenRunPart(member, accessorList.CloseBraceToken, default)`. This run is empty where nothing follows `}` (an indexer, an event, a property without an initializer); I measured an indexer and an event. Measured outputs: `} =  5;`, `} /* c */ =  5;`, `} =  5;  // trailing`, `} // c⏎        =  5;`, and a multi-line initializer moved as one piece when its later lines stay right of the member's line. One further left falls back, as on `372f745`. Every case took one iteration. |
| 4 | closed | The guard and `KeptParts.KeepsLineBreaksIn` are removed, and `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` with its helper is deleted. `_keepsLineBreaks` is still read by `KeepAfterLineBreakRewriter`. `IsKeptToken` keeps two readers (`EmptyTypeDeclarationSemicolonTransform`, `DeclarationClosingBraceSemicolonRemovalTransform`). `rg` finds no stale reference to the removed member, the removed test, or "on the part as written" outside `sdd/work/`. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `RH5417…CodeFixProvider.GetParts` (new initializer part) and `RegisterCodeFixesCoreAsync` (its `HoldsTabInFrontOfALineOfAPart` call now reads that part); `RH5417…SignatureTests`; change doc *What* ("New withholding for a rare class") and section 15 | FC-003, FC-017 | – | PR-introduced | Making the initializer a part also sends it through RH5417's existing SHARED-FIX-013 tab check, which `keepsLinesAboveParts: true` applies to the part and to the lines above it. That adds two withheld cells that `main` and `372f745` both fix. Neither cell is listed as a visible change or pinned by a test. **(a)** A multi-line initializer with a tab in front of a moving line: `public List<int> P { get { return field; } } = new List<int>⏎    {⏎→1,  2⏎    };` now gives `no-fix-offered`; on `372f745` it was fixed (with `1,` / `2` laid out). **(b)** A tab in front of a comment line above the initializer: `public int P { get { return field; } }⏎→// c⏎    =  5;` now gives `no-fix-offered`; on `035a71b` it was fixed. Holding: a tab in front of a one-line initializer on its own line (`}⏎→=  5;`) is offered and gives `} =  5;`. The behavior follows RH5417-003 together with SHARED-FIX-013 (*Withholding*), and it is a rare class, since RH5601 reports the tab. The defect is coverage and record. The change doc's *What* bullet still names only "a header that spans lines" and RH5110's code. Section 15 shows only the one-line initializer. The only new RH5417 test pins the one-line, tab-free initializer, so a regression in either withheld cell would stay green. The test implementer's own coverage rule, "a tab in each part", was applied to RH5110's header and body but not to this new part (`15-test-implementer.md`) | Test implementer: pin cell (a) as `VerifyNoCodeFixIsOffered`, and the one-line other side, which is offered. Cell (b) optionally, since the shared helper owns the lines-above arm. Spec author: name the RH5417 initializer in the change doc's "New withholding for a rare class" bullet and in section 11 or 15. The lead records it as a rare-class withholding, as in decision 5 |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5110 withheld for a tab in a part | `HoldsTabInFrontOfALineOfAPart(root, text, declaration, GetParts, keepsLinesAboveParts: false)`. It reads every line of the header run (first token through the token in front of the first `where`) and the body run (behind the last clause through the last token), and the first line only where the run starts it. Lines above the parts are not read | FMT-PIPE-035/038 through `FormatAroundPartsAsync(…, keepsLinesAboveParts: false, keepsLineBreaksInParts: true)`. The same `GetParts` and the same `false` as `ApplyCodeFixAsync`, on both the direct path and the separated-member path | Agree. The check reads the original document. The separated member's part lines are the same text, and its first line is written in spaces. Where the header part spans lines, the target's own first line is read too, as SHARED-FIX-013 states ("its first line included where the part starts that line") and as for RH5403/RH5404/RH5417 headers | holds |
| RH5110 fallback (code that cannot keep its lines) | FMT-PIPE-035 *A part that cannot keep its lines*, unchanged code | RH5110-003 bullet | Agree at the boundary: exactly at the indentation is kept, one column left falls back, and a column-0 comment line is not counted | holds |
| RH5417 initializer part | `GetTokenRunPart(member, accessorList.CloseBraceToken, default)`: from `=` through `;`, and empty where `}` is the member's last token | RH5417-003 ("from its `=` through the semicolon"). The same `GetParts` serves the tab check and the fix | Agree. An indexer, an event, and a property without an initializer get no part | holds; the new withholding arm is finding 5 |
| `IsMultiLineAfterChainLayout` | back to `main` (`LineBreakDetection.IsMultiLine` of the chain-formatted element) | FMT-PIPE-038's new "does not decide that case" paragraph | Agree. RH5110's own tokens are its clauses. Every list lies in a part or a clause, and `KeepAfterLineBreakRewriter` restores every part gap | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Tab withholding for a layout-only caller | `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (one owner). RH5110 is now a caller beside RH3005, RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417, and the parameter-list helper | one owner |
| Token-run part span | `ConstructPartsCodeFixUtilities.GetTokenRunPart`. RH5417 reuses it for the initializer. The private RH5303 copy is unchanged (round-0 cleanup) | one owner, plus the known cleanup |
| Part line-break keeping (FMT-PIPE-038) | `KeptParts._keepsLineBreaks`, read only in `KeepAfterLineBreakRewriter`. The second reader (`KeepsLineBreaksIn`) is gone | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine`, `…ForABodyWithATabInFrontOfAMember`, `…ForAMethodBodyWithATabInFrontOfAStatement` | diagnostic reported, no action | an action registered. No other withholding applies to these inputs: no brace on the clause line, no refused shape, and each failed before the build | `VerifyNoCodeFixIsOffered` (exact diagnostics, no action), LF and CRLF | adequate |
| `VerifySpecificationExampleOfATabInFrontOfAPragmaLineIsKept`, `VerifyATabBetweenTwoTokensWithholdsNothingAndIsKept`, `VerifyATabInFrontOfACommentLineAboveTheDeclarationWithholdsNothingAndIsKept` | fix offered; exact output with the tab kept | tab replaced, line moved, or fix withheld | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifySpecificationExampleOfAnExpressionBodyThatCannotKeepItsLinesIsLaidOut` / `…ThatKeepsItsLinesMovesWithTheClause` / `VerifyAHeaderLineWrittenLeftOfTheDeclarationsLineIsLaidOutAndTheBodyKeepsItsCode` | both sides of the fallback, and the header arm | wrong side taken; the body laid out with the header | `VerifyCodeFixWithEndOfLine` | adequate; exact boundary only in *Hints* |
| `VerifySpecificationExampleOfAPropertyInitializerBehindTheAccessorListIsKept` | initializer kept, gap laid out, two diagnostics in one fix | `} = 5;` | `VerifyCodeFixWithEndOfLine` | adequate for what it pins; the new withholding arm is unpinned (finding 5) |
| Deleted `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` | — | — | — | correct deletion; FMT-PIPE-038 is still covered by six tagged tests (architecture 302/302, per 18) |

## Failure classes dismissed

Round-0 dismissals stand for unchanged code. Delta for the repair:

- FC-005, FC-019, FC-020, FC-021: no rewrite changed. The RH5417 initializer gap was measured with `/* c */`, `// c` at the end of the line, a comment line above, `#if`/`#else`/`#endif` in the gap, and a trailing `//` comment. Each output equals `372f745` apart from the kept initializer spacing.
- FC-007, FC-008: every fixture converged in one iteration. Fix All goes through `RegisterCodeFixesAsync` (`DocumentOrderFixAllProvider.GetFirstMatchingActionAsync`), so it honours the new withholding.
- FC-009, FC-043: the tab check and `FindUnsupportedSyntax` read the node the fix formats, or its original before separation, with the same text.
- FC-010, FC-011, FC-012: the formatter change is a removal back to `main`'s code.
- FC-013, FC-014: no analyzer changed.
- FC-016: the class of finding 1 is closed across all its cells (see *Previous findings*). RH5417's new part reaches the shared check automatically (finding 5 is about coverage only).
- FC-031: RH5417 `GetParts` summary updated and accurate. `IsMultiLineAfterChainLayout` summary is back to `main`'s text. RH5110 `RegisterCodeFixesCoreAsync` is `<inheritdoc/>`. `KeptParts` field and method summaries still match.
- FC-038–FC-042: no shape declared unsupported.
- FC-046: the RH5110 tab check is linear in the declaration's lines, short-circuits on lines without a tab, and runs once per diagnostic. `GetTokenRunPart` is O(1).
- *Tab width across formatter phases*: the tab in front of the target's own line (`→class C<T> where T : class` with a spaces-indented body) is counted as one column by FMT-PIPE-017. The output is identical on `035a71b` and the repair does not touch it.

## Architecture findings

_None._ Finding 5 is a missing test and a gap in the change doc's record. The shared check behaves as SHARED-FIX-013 states.

## Hints

- The exact column boundary of RH5110's fallback under FMT-PIPE-038 is not pinned by an RH5110 test. I measured it holding (`2);` landing exactly in column 4 is kept, column 3 falls back). The predicate is FMT-PIPE-035's and is unchanged. The mode without FMT-PIPE-038 pins it in `RH5102…FixKeepsAnArgumentWhoseLaterLineLandsInTheColumnOfTheListsLine` and `RH5107…FixKeepsTheCodeOfAParameterWhoseLaterLineLandsInTheColumnOfTheListsLine`.
- RH5417 with a multi-line initializer that cannot keep its lines falls back to `main`'s layout (`1,  2` split into `1,` / `2`), as FMT-PIPE-035 states. RH5417-003 inherits that fallback by citation, as RH5403-003 does (round-0 hint). Section 15 of the change doc shows only the one-line form.

## Follow-up candidates

_None._
