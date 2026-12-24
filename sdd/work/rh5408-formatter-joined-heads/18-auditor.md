Role: auditor
Commit: 3b5466eb00e799c069ffe30975f096710621258c
Verdict: pass, text cleanup

## Scope

Repair delta against fca97f27d0d90d15e5254e7e6accf788ae14fb7b (11-auditor.md). Head 3b5466eb00e799c069ffe30975f096710621258c, base 2ad336e23ba83049e94fafbe83ddb0c38e549046; `origin/main` and `git ls-remote` agree, and it is merged. The delta outside `sdd/work/` is what 12, 14, 15, and 16 describe: two XML summaries in `PrecheckPhase.JoinedGap.cs`, one tooling test file, one README sentence, and section 7 of the change doc. It changes no spec and grew into no other surface. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

No product code changed: `scripts/verify-text-only.sh` gives `TEXT-ONLY PROOF: PASS` for fca97f27 to a69f72a0 and for ad320137 to 3b5466eb; between them only the test file changed. The evidence of 11 on the formatter, the analyzers, and the code fixes therefore stands.

The delta belongs to both issues alike, so its evidence stands under *Whole run*.

## thoenissen/Reihitsu#2120

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Both summaries now name the gaps without a reason. The `JoinedGap` members that `GetJoinedGapReason` maps to `null` are `TypeTest`, `RefTypeKeyword`, `FunctionPointerType`, and `ArrayBrackets` (and `None`), exactly the ones the summaries name. The new wording on where such a comment is refused holds, see finding 2. |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs`, summary of the enum; `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs`, summary of the class; `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, summary of the class | FC-031 | #1 | PR-introduced | All three say that the precheck refuses a comment in the gaps of FMT-BREAK-102 "only inside the type of a declaration or a parameter". FMT-UNSUP-004 covers the whole span of a variable declaration, its attribute lists included. `[A(typeof(int[ // c⏎]))] private int _x;` is refused ("a comment between a variable declaration's own tokens"), and so is the field with `delegate* // c⏎<int, void>` there, although neither type is the type of a declaration or a parameter. The two summaries repaired for finding 1 state it correctly, so the five statements now disagree. | Use the wording of `GetJoinedGapReason(JoinedGap)` in the three summaries: refused only by a requirement about the code around them, such as FMT-UNSUP-004 and FMT-UNSUP-024. |

Finding 2 is confined to three XML summaries of internal types. The behavior is the specified one, and the finding reaches no compiled behavior, diagnostic, or rule metadata. The first audit missed it: it took the enum's summary as correct and suggested the same narrow wording.

Members of the class, every statement of where the precheck refuses a comment in these gaps: the three above fail; the two in `PrecheckPhase.JoinedGap.cs` hold, and so does FMT-BREAK-102, which names the type of a declaration or a parameter without an "only". Run through `scripts/format.sh` with `int[ // c⏎]`: refused in a field's attribute, in an `out` declaration, a declaration pattern, a `foreach` variable, and a named `catch`; formatted in the attribute of a method, a property, and a parameter, in an argument, inside an initializer value, a cast, a type test, a base type, a constraint, and a using alias.

### Guard scope

_N/A — the delta changes no predicate, guard, or exemption._

### Policy ownership

_N/A — the delta changes no policy; the statements of finding 2 are listed there._

### Assertion adequacy

_N/A — see *Whole run*._

### Architecture findings

Finding 2 has the structural cause "one rule is stated in more than one place": five XML summaries restate which requirements refuse a comment in the gaps of FMT-BREAK-102. The components are `JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, and the two summaries in `PrecheckPhase.JoinedGap.cs`. Only text drifted; the decision itself has one owner, the precheck.

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2124

No finding of its own: the delta touches nothing that only RH5408 or this issue's inputs reach.

## Whole run

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit`, 6 rows | A `break-missing` gap is accepted when the joined line has at most 150 characters, and fails the file above that | 150 rejected, 151 accepted, no gap at all, or another gap class | `TriviaFreeCommand` on a real directory; exact totals and the first lines of both class lists, LF and CRLF | adequate |

The new input isolates the condition under test. The joined line has 82 characters plus the right operand, so the length constant is right. The written lines have at most 73 and 123 characters in every row, so only the joined line can cause the rejection. FMT-BREAK-101 states both properties the test needs: an authored line break in front of an operator in an index stays, and none is written because of the length. No row was dropped, and no assertion got weaker. The class passes in a separate worktree at the audited SHA (34 passed, 0 failed). The renamed helper and constants have no leftover references.

### Documentation

- README sentence: it follows FMT-BREAK-100. `scripts/format.sh` joined `(string Name,⏎string Owner)` as a return type and as a local's type, and gave one element per line to a tuple type with a comment inside a type argument. The same paragraph's "tuple types … are not wrapped" is about length and stays true (FMT-BREAK-097). No other user documentation describes the layout of a tuple.
- Change doc, section 7: heading and sentence match the README.

### Visible output is decided

The delta changes no expected value of a visible surface; the test measures the tooling, and its class name follows from the new input. The README sentence follows the maintainer's tuple rule (decision 25). Undecided visible output: none.

### Special cases and scope

No production code changed, so no special case was added. No edit outside the run.

### Failure classes dismissed

- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the limit and its boundary come from `scripts/README.md`, *The trivia-free measurement*, not from the output.
- FC-031 — finding 2; the test's changed summaries describe the new input.
- FC-032 — the changed test ran on the final compiled code; no compiled product change came after the first audit.
- FC-037 — proven by the script, quoted under *Scope*.
- All others — the delta changes no compiled product code, so they cannot reach it; the dismissals of 11 stand.
