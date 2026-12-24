Role: lead
Commit: 62a9563de
Verdict: behavior-change lane claimed

# Lead record — cognitive-complexity-visualizer

- Issue: thoenissen/Reihitsu#2047 — `agent-filed`; its goals are proposals. The one issue comment carries the agent footer: agent text about milestone order (its two predecessors are closed).
- Branch: `claude/happy-hopper-yb6qbq` (designated by the session). Draft PR: thoenissen/Reihitsu#2481. Base: `62a9563`.
- Lane: `behavior-change` — a new, requested element of a visible surface (the Playground page), so production paths with a change doc.
- Intake check: none — the input is a page control no repository script runs; the skeptic keeps the premise check.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator, and the issue manager when there are candidates marked `issue`. Skipped: none.
- Maintainer clarifications: none.
- Timing log prefix: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/cognitive-complexity-visualizer/timing.log`

## Maintainer answers

The maintainer chose option A for all eight output questions of `01-spec-author.md`; the options stand there as they were asked:

1. 1A — checkbox "Show cognitive complexity" next to "Format", unticked on load; a margin of notes left of the code in the output pane; takes effect at once; notes belong to the shown output; copying gives only the code.
2. 2A — notes name increment, structure, and nesting; the total names the member.
3. 3A — no note for a lambda.
4. 4A — members with total 0 show it.
5. 5A — all .NET types, downloaded only when the box is first ticked. The question told the maintainer that loading them in a browser is untried and that the lead comes back if it does not work.
6. 6A — the line about unknown types only when one can change a total.
7. 7A — the total says what RH2009 reports at the default limit 15.
8. 8A — every row as in option A.

Second batch (questions 1 to 7 of `02-spec-author.md` and 8 of `03-skeptic.md` with its added rows, 9 new). The maintainer took every recommendation. What was shown as recommended:

1. Implicit usings of a .NET console project count as present (the complete list of question 1); a name they make ambiguous (`System.Timers.Timer`) gives `Tick: total 0` with the line about unknown types.
2. A note stands on the line of the operator or word it is for: `&&`, `||`, `and`, `or` at the operator; a wrapped `?:` at its `?`; a `switch` expression at the word `switch`; recursion at the called method's name. Notes on one line follow the same positions, left to right: `return Fib(n - 1) > 0 ? 1 : 0;` shows `+1 recursion, +1 ?:`.
3. B: the margin takes at most 40 % of the pane; a longer note is cut off with `…` and shown in full when it is pointed at, tapped, or reached with the keyboard; the margin stays in place while only the code scrolls sideways; without any note, the code starts at the left edge.
4. A, every row: `~C`, `operator int`, `checked +`, `I.Get`, `I<int>.Get`, `I<int>.Count`, `I<int>.this`, `@default`, `Same` (no type parameters).
5. A: `Load: total 17, not reported: only lambdas nest` (an anonymous method counts as a lambda); points inside an `if` without a nested structure stay `not reported: nothing is nested`.
6. A: the line only where an unbound type or call can change a total; no line for `(order.Flags & 4) != 0`, for a second unresolved self-call when the point is already given, for `Text("a")` with a wrong argument and no unknown type, or for a call in a `partial` type. New text: `Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.`
7. A: with a syntax error or a generated marker, the message box only, also while downloading or after a failure; without any member that could be scored, only `This code has no member that RH2009 scores.`; message box first, line below it. When every member is marked `[GeneratedCode]`, the download line shows first, in every option.
8. A: the page follows RH2009: a marked type with several parts and a marked local function show notes; a marked type with one part and a marked method, property, or field show none.
9. A: the loading line stays until the notes appear; the page stays usable during the download, not during the first count behind it.

Third batch (both raised by `06-implementer.md`). The maintainer took both recommendations:

1. A: no line about unknown types when both sides of the operator are values of the same undeclared type, written as a variable of that type or as `Type.Member`, or when the result is compared with a number. No line for `(kind & Kind.A) != 0`, `(kind & Kind.A) == Kind.A` (both with `Kind kind`), and `Kind.A | Kind.B`; the line for `strict & Settings.Enabled` (with `bool strict`) and `order.IsPaid & strict`. Reason given: this is the usual way to test enum flags, which never counts for an enum; the price is a missing line for a class that acts as a `bool`.
2. A: the margin is one Tab stop; in it, the up and down arrow keys move from one line of notes to the next, and the current line is shown in full. From the input to "Format": 3 presses of Tab, however many lines have notes. Pointing and tapping stay as built. The maintainer was told that this is not tried yet and that the lead comes back if it does not work in the browser.

Fourth batch (raised by `14-spec-checker.md`). The maintainer took both recommendations, which are what is built:

1. A: coming back to the margin with Tab keeps the line that was current; clicking or tapping a line of notes makes it the current one, so an arrow key goes on from it; unticking and ticking the box without "Format" starts at the first line of notes. New notes after "Format" start at the first line, as specified.
2. A: a screen reader says `Cognitive complexity` as the margin's name, together with the current line of notes.

Fifth batch (decision 24). The maintainer took the recommendation, A, the simple rule for the line about unknown types; it replaces "exactly when an unknown name can change a total" of the second batch's answer 6:

- The line appears when the code uses an unknown name and the compiler cannot resolve a `&`, `|`, `^`, or a call by the member's own name. If in doubt, it appears.
- The answered exceptions stay: enum flags (third batch, 1A: both sides values of the same undeclared type, written as a variable of that type or as `Type.Member`), a result compared with a number, an operand that cannot be a `bool` (`order.Flags & 4`), and recursion that already counted (`Find(id - 1) + _order.Find(id)`).
- Shown as the price: the line also appears for `(a & b) & order.IsPaid`, and for `Text("a")` with a wrong argument when an unknown type stands elsewhere in the code. The totals do not change.
- Reason given: an unneeded warning does little harm, a wrong total without one misleads; the model of the compiler is deleted.

Sixth batch (question 1 of `32-spec-author.md`): A. No line at a call on `base`; it is a fifth exception. A self-named call on any other unknown value, `_order.Load(id)` inside `Load`, shows the line.

**Standing answer for the rest of this run:** the maintainer asked not to be asked again and to have it built as recommended. Every further output question of this run is decided by the lead on its recommendation, recorded below, and listed in the PR's review notes and the final report, so that the maintainer can overrule it.

Causes for the final report that show no line (`38-auditor.md`, `27-implementer.md`): another overload is chosen (`Chosen`); a member or overload in another part of a partial type; a missing declaration the code uses without writing a name (an extension `GetAwaiter`, `GetEnumerator`, `Deconstruct`, a conversion to `bool`, an indexer); two `bool` members of one undeclared class (`Settings.Enabled & Settings.Visible`); `#if` symbols; a configured limit.

Request during the run, not a change of its scope: the run's final message reports to the maintainer which types (and other causes) can make a page total differ from the real RH2009 diagnostic. The maintainer holds that cognitive complexity should not depend on types at all and wants to look at that separately, after this run. Facts for it: RH2009 asks the compiler in two places, whether `&`, `|`, `^` is the operator of `bool`, and which method a call binds to (recursion). Other causes: `#if` symbols, members in another part of a partial type, ambiguous implicit usings, a configured limit.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Change doc, PLAY prefix, two non-goals narrowed, rule page left alone | as `01`/`02-spec-author.md`, Internal choices | one page, and what is reported does not change | internal, or follows the answers | – |
| 2 | skeptic | Where the shared counting lives | `Reihitsu.Playground` references `Reihitsu.Analyzer`; nothing moves to Core | the page needs the counting and the decisions about judged members; both live there; 177 KB is within the 0.2 MB the maintainer was told | size as told | – |
| 3 | skeptic | Architecture risk: which members are judged, by which initializer, recursion, when reported, the default limit are private to the analyzer class | one owner that the analyzer and the page both read; the page never decides them again; RH2009's diagnostics stay as they are | `findings.md`, one rule stated twice | RH2009 output unchanged; the page shows what RH2009 decides | – |
| 4 | skeptic | Boundaries stated as lists (PLAY-019 to 022, 024) | restate each by its cause (`03-skeptic.md`, Internal choices 2); PLAY-022 no unconditional equality | a list misses members | answered cases keep their output | – |
| 5 | skeptic | 176 files or one packed file | the implementer's choice, the simpler one that works on the static host | both within the size told | same page behavior | – |
| 6 | skeptic | Issue goal 'totals match the diagnostics' | kept under the condition of PLAY-022; the test also compares with the shared counting | diagnostics exist only for nested members above the limit | the maintainer saw the condition in question 5 | – |
| 7 | spec author | Change doc | accepted | carries both answer batches | every visible change is answered | f5486cf |
| 8 | spec author | Seven cases the answers do not name (table under *Output questions* in `04-spec-author.md`) | as listed there | each follows the stated reason of the answer named in its row | covered by an answered pattern; list them in the PR's review notes | f5486cf |
| 9 | test implementer | Loosened box-structure assertions in nine existing Playground tests | accepted | the answered checkbox and margin need the room; no asserted output text changed | answers 1A and 3B demand the new elements | 773964a |
| 10 | implementer | Eight tests read the notes before the asynchronous count is done | the test helper gets a wait; the asserted outputs stay | running RH2009 itself keeps one owner of what is judged; a copy of the compiler's generated-code rule is FC-044 | no asserted output changes | – |
| 11 | spec author | Cases of the third batch's answers that they do not name (table in `07-spec-author.md`), among them `Settings.Enabled & Settings.Visible` of an undeclared class: no line | as listed there | the answered boundary, "both sides are values of the same undeclared type, written as `Type.Member`", gives it | answered; told to the maintainer in the chat, repeated in the PR's review notes and the final report | 8dc7e3d |
| 12 | spec author | The guide says the page names every total an unknown type can change | the sentence is weakened to what PLAY-024 gives | a document must not promise more than the spec | wording follows the answer | – |
| 13 | implementer | An operator inside a call or lambda within an operand that is compared with a number, `(order.Get(a & order.IsPaid) & order.Mask) != 0` | the line shows; only the compared operator and the operators that are, through parentheses and `~`, themselves its operands are excused | its own result is not compared with a number, and the total can differ | answer 6 ("only where the page can tell that a number is uncertain") and third batch 1A ("the result is compared") give this one output | – |
| 14 | implementer | A test for a `&` of an unknown name and a number without a comparison, `return o.Flags & 4;` | added; it shows no line, as built | PLAY-024 demands it and no test pins it | answer 6, second row | – |
| 15 | implementer | Which line of notes is current after a tap, a return, a new tick | withdrawn as a lead decision: `14-spec-checker.md` shows two readings the answers do not decide, so it is an output question (fourth batch) | `maintainer.md`, *Ask unless an example decides it* | it is in question | – |
| 16 | spec checker | "Format" with an unchanged input: which line of notes is current | the first, as built; PLAY-017 says so and one test pins it | the fourth batch said that new notes after "Format" always start at the first line, and "Format" always replaces the notes | answered | – |
| 17 | spec checker | A third cleaner run and spec check for one sentence and one test | skipped: the test implementer formats its file, the auditor reads the sentence, the validator builds Release | no production code changes | nothing visible changes | – |
| 18 | auditor | Finding 1: two `var` variables whose type cannot be inferred lose the line about unknown types | repair round 1: the line shows; `var` is no name of an undeclared type | PLAY-024 demands it, and `07-spec-author.md` lists a `var` variable from an unknown value as showing the line | unchanged requirement and answer | – |
| 19 | auditor | Hint: `PlaygroundUnknownNames` grows faster than quadratically with the unbound operators of one expression (200 flags: 6.4 s) | taken into repair round 1 as an adjacent fix, when a small change does it | the page freezes meanwhile, and the code is new in this run | same output, sooner | – |
| 20 | auditor | Hint: `_order.IsPaid & _order.IsOpen`, `_order` from an undeclared base class or another part of a partial type: no line | as built, as decision 11 | the text has the same form as `Kind.A` and `Kind.B`; the page cannot tell them apart | same reason as decision 11; named in the PR and the final report | – |
| 21 | auditor | Finding 2 of `25-auditor.md`: a generic call whose type argument cannot be inferred loses the line. Repeat of finding 1's class? | repair round 2, treated by its cause: findings 1 and 2 both take a type the compiler invents for something it could not bind for a real type. One place decides whether a type is such a stand-in, for every reader of a type in the class; the tests cover each stand-in at each reader | the predicates differ, but the mechanism is related; a repair of one predicate would leave the next | PLAY-024 demands the line | – |
| 22 | implementer | An unknown type can make a self-call bind to another overload (`M(Id(o[0].X))` binds to `M(object)`): wrong total, no line | as built, no line | PLAY-024 names only calls that do not bind because of an unknown name; this one binds, and the page has no sign that another overload would win | same as the answered `partial` row ("where the page can tell"); named in the PR and the final report | 27 |
| 23 | implementer | Three results of repair 2 without a test: a recursive generic call as an operand (line), a call of a method with an undeclared return type (line), `var a = null` (no line) | tests added before the audit | PLAY-024 decides each | unchanged requirement | – |
| 24 | auditor | Findings 3 and 4 of `31-auditor.md`: the line about unknown types is again wrong; all four audit findings come from modelling what the compiler would do with declarations it does not have | an architecture finding, not repair round 3: the model is dropped for a cheap check on the cause, an operator or self-call that the compiler does not bind. It shows the line in more cases, so it is an output question (fifth batch); no role runs until the answer | `findings.md`, *Refuse by the cause* (FC-044) | answered: fifth batch, A | 34f1cc2 |
| 25 | implementer | Explicit interface implementation `I.M` that calls `_order.M(i)`: no line | as built | the call can only reach the interface's method, never the explicit implementation itself, so it is no recursion, as with `base` | standing answer; same reason as the sixth batch | 34f1cc2 |
| 26 | implementer | `v.Len()` on `var v = null` is no unknown name | as built | the mistake is in the code itself, which the project has too | PLAY-022's definition | 34f1cc2 |
| 27 | auditor | Finding 5 of `38-auditor.md`: an unknown name after `?.` or behind a known namespace is not seen, so the line is missing | repair round 3: the line shows | PLAY-024 demands it | unchanged requirement | – |
| 28 | auditor | Finding 6: `global::Kind`, an alias of an undeclared type, and `Sub.Kind` in a partly known namespace do not count as "the same undeclared type", so the line shows | as built; PLAY-024 says that the type is the same only where the compiler reports the name as the code writes it | rare forms, and an unneeded line does little harm (fifth batch) | standing answer; same reason as the fifth batch | – |
| 29 | spec checker | The three findings of `37-spec-checker.md`, with `var f = x => x.Foo;` as another member of the second | the spec states decisions 25 and 26 by their cause, the guide's sentence is corrected, a test pins decision 25; no code | the built behavior is right | decided as 25 and 26 | – |
| 30 | implementer | Readings of "unknown name" without a test: an override or explicit implementation without a matching member, an ambiguous call `F(null)` with two fitting `F`, a wrong name in a positional pattern, and an unknown member in `lock` or `using` | unknown, the line shows, as built; tests pin them. The two known limits of `41-implementer.md` (an unneeded line for `lock (value.Foo)` on a value without a type; none for an extension method of another receiver, whose declaration is there) stay | PLAY-022: no declaration is found, or the compiler cannot choose; in doubt the line appears | standing answer; fifth batch | – |
| 31 | auditor | Finding 7 of `45-auditor.md`: the compiler rejects some lambdas only as a whole (right side of `??=` or `??`, in a tuple argument, in a `?:` or `switch` argument) and reports no error for a name in them. When that is the only unknown name of the code, the total can be wrong without the line | narrowed: a limit that PLAY-022 states by its cause, corrected in its reason; no code. Listed in the PR and the final report | no repair round is left; repeats the class of finding 5; the forms are rare | standing answer | – |
| 32 | spec checker, auditor | The two findings of `44-spec-checker.md` and the hints of `45-auditor.md`: the line also shows for some mistakes in the code itself, such as a declared name that does not fit | as built; PLAY-022 states it | in doubt the line appears | standing answer; fifth batch | – |
| 33 | auditor | Findings 8 to 10 of `45-auditor.md` | 8: tests; 9: the two dead arms are deleted; 10: comments corrected | no visible output changes | internal | – |
| 34 | auditor | Findings 11 and 12 of `51-auditor.md` (text only): PLAY-022's "at an access that ends in it" is wider than the code (`T.Item` on a type parameter, `value?.Refresh;` on a value without a type show no line); a comment says the same; the *Why* of PLAY-024 leaves out declarations used without a name | the text is narrowed, no code; decision 33's "no visible output changes" is wrong for `T.Item`, which no project can declare | no total can be wrong through finding 11 | standing answer | – |

## Follow-up candidates

- The limit of decision 31: a name in a lambda that the compiler rejects as a whole is not seen, so the line about unknown types can be missing. The page damages no code; one shape in `src/` (`GenericConstraintLineBreakRewriter`), only with a name taken away: `register`.
- `[GeneratedCode]` on a type with several parts, and on a local function, does not keep RH2009 (perhaps other rules) from reporting, against SHARED-DIAG-001 (`03-skeptic.md`). No user code damaged; `no corpus hit` in `src/`, Scruffy not searched: `register`, unless a corpus hit is found.

## State

- Audited SHA: bab680f4e751cb401db15acf136879f17f983df0 (`51-auditor.md`: pass, text cleanup). Spec check `50`: consistent.
- Last step: text cleanup of decision 34, by the spec author (`52`) and the cleaner (`53`); prove with `scripts/verify-text-only.sh --base bab680f --head worktree`.
- Next: validator (`54`), publish.
- For every role: the user asked that slow commands finish sooner without dropping any check: split slow test runs into independent parts and run them at the same time (build once first; parallel builds of one tree collide), and keep measuring scripts to about a minute.
