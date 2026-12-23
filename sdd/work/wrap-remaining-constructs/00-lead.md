# Lead — wrap-remaining-constructs

- Issues: thoenissen/Reihitsu#2229 (`agent-filed`), thoenissen/Reihitsu#2230 (`agent-filed`)
- Branch: `claude/admiring-einstein-v82ogk` (designated by the session); PR: thoenissen/Reihitsu#2431 (draft)
- Slug: `wrap-remaining-constructs`
- Lane: **behavior-change** for both. Both ask for new formatter output (new break points of the wrap by width). They share the mechanism: the wrap engine and FMT-BREAK-086.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. Skipped: none.
- Intake check: with `--max-line-length 80`, a long `&&` condition, a long `? :`, and a long collection expression are all unchanged on `main`. Neither goal holds yet.

## Facts for every role

- `AGENTS.md` (*Workflow expectations*) states that the change that wraps operators, patterns, and collections by width also ends the `--max-line-length 2147483647` rule, removes the option there, in `CONTRIBUTING.md`, and in `scripts/README.md`, and rewrites this repository's own files once. This run is that change.
- The accepted change doc of the wrap engine is `sdd/changes/2026-12/wrap-by-width.md`; its `Decisions` hold the maintainer's earlier answers.

## Speed of commands (every role)

Finish slow commands sooner, without dropping or thinning any check your role file asks for, slow ones included:

- Build once with `scripts/build.sh`, then run the test projects of one step with `scripts/test.sh --no-build --project <name>` side by side in **one** tool call (`&` and `wait`, each with its own output file and its own exit code checked), at most three at a time: the machine has 4 cores and 15 GB. A run that covers several projects is split this way.
- Never run two builds of the same tree at once, and never edit files while a `--no-build` run reads them. Two scripts that start the same app (`format.sh`, `apply-fix.sh`, `trivia-free.sh`) build it each time, so run those one after the other, or give one call all paths.
- The cost tests (`TestCategory=Cost`) compare times and need an idle machine: run them alone, never beside another run.
- A script you write to check or measure something finishes in about a minute (a sample of the corpus, one process for all files), unless a longer run is needed for a reliable answer.
- Look at what a directory holds before you delete it when you did not create it.

## Maintainer answers

- Both issues' "Decided output" sections record the maintainer's 1.9.0 question round (questions 3 and 4, answer A): only a line over the limit wraps; outermost construct first and fully; existing columns; the operator leads its line; authored wraps and authored blank lines between collection elements that fit are kept; enum members are not part of this.
- Batch 1 (questions and option texts in `01-spec-author.md`): the maintainer answered `1B 2A 3A 4A 5A 6A`, every one as recommended.
  - 1B: a comparison (`==`, `!=`, `<`, `<=`, `>`, `>=`) whose right side is `null`, `true`, `false`, or a number is no break point; the code in front of it wraps. The list of right sides is complete.
  - 2A: every operator of the same rank breaks together; the groups are `+ -`, `* / %`, `<< >> >>>`, `== !=`, `< <= > >=`; every other operator is a group of its own.
  - 3A: an array initializer over the limit goes one element per line as a whole, rows that fit included; an array whose lines all fit keeps its rows.
  - 4A: a collection, array, or property pattern with a single element does not break by itself; what stands inside it does.
  - 5A: list patterns and positional patterns break one element per line.
  - 6A: tuple types never break because of their length.
- Batch 2 (questions in `03-skeptic.md`; the numbers are the batch's: 1 shape, 2 `for` header, 3 `case` label, 4 deconstruction):
  - 1: B. A construct is on one line or stacked, never a mix, so the whole construct breaks as soon as any of its lines is too long.
  - 2: a rule of the maintainer's own: nothing in a `for` header is ever wrapped. Confirmed: 2.1 A (calls, chains, and operators in the header included; it holds for `for` only, `foreach`, `while`, and `if` still wrap); 2.2 B (a header the author wrapped is always joined onto one line).
  - 3: B. In a `case` label the pattern breaks before its `when` guard.
  - 4: a rule of the maintainer's own: a deconstruction is never multi-line. To 4.1 the maintainer answered that the input does not change at all and tuples stay on a single line, so a tuple on the right side does not break either (the inputs shown had only a tuple or a call with one argument there; other right sides are asked as question 5). This departs from #2230's goal for tuples. Its reach was asked back and answered `4.2 A, 4.3 A, 4.4 A`:
    - 4.2 A: a tuple or a deconstruction the author wrapped (existing variables, declared variables, `var (…)`) is always joined onto one line, even when that line becomes too long.
    - 4.3 A: no tuple ever breaks between its elements because of its length, wherever it stands.
    - 4.4 A: nothing inside a tuple wraps because of its length, a call included.
  - The inputs and outputs of the confirmations, at 80 characters:
    - 2.1 A, all unchanged: `for (var line = text.GetLine(module.Start, 0); line.IsActive; line = text.GetLine(line, 1))`; `for (var line = text.GetLine(0); line < module.End && line < module.Last; line = line.Next)`.
    - 2.2 B: `for (var index = 0; index < module.Count⏎&& module.IsActive; index++)` becomes `for (var index = 0; index < module.Count && module.IsActive; index++)`.
    - 4.1, all unchanged: `(_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);`; the same with `string repository, string owner, int revision`; `(_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);`.
    - 4.2 A: `(_repository,⏎_owner,⏎_revision) = access.Load();` and `var other = (module.Repository,⏎module.Owner);` each become one line.
    - 4.3 A, unchanged: `var entry = (module.Repository, module.Owner, module.Revision, module.DisplayName);`.
    - 4.4 A, unchanged: `var found = (module.Owner, access.Find(module.Name, module.Owner, module.Id), 1);`.
- Batch 3 (questions 1 to 4 of `04-spec-author.md`, asked as 5 to 8):
  - 5: A. The left side of a deconstruction stays on one line; a right side that is no tuple is laid out as in any other assignment.
  - 6: C. A tuple that cannot stand on one line gets one element per line.
  - 7: a rule of the maintainer's own: when a part of a `for` header has to be multi-line, each part of the header starts a line of its own. Answered `7.1 A` (code between the braces wraps as anywhere else, also inside a tuple), and extended: **a `for` header that is too long is wrapped after all**, first its three parts, each on a line of its own, and only then what stands inside a part whose line is still too long; when any part is multi-line, all three parts start their own line. This replaces 2.1 A. The maintainer asked for more examples to see the whole picture; they are batch 4 below.
  - 8: B. When something breaks anyway, the construct around it is stacked too: a too-long line between braces counts as a line of the operator chain, array, or base list around them. The maintainer worded it as a question back; the reply says it is taken as B unless they object.
- Batch 4 (the whole rule for `for` headers; the maintainer answered `Examples fit, 6A`). This is the final rule; it replaces 2.1 A and keeps 2.2 B in the form of example 6. At 80 characters, statements at column 8:
  - A header that fits on one line stands on one line. Example 1, unchanged: `for (var index = 0; index < module.Count && module.IsActive; index++)`.
  - A header that is too long gets its three parts on a line each. Example 2:
    ```csharp
    for (var line = text.GetLine(module.Start, 0); line.IsActive; line = text.GetLine(line, 1))
    ```
    ```csharp
    for (var line = text.GetLine(module.Start, 0);
         line.IsActive;
         line = text.GetLine(line, 1))
    ```
  - Only when the line of a part is still too long, what stands inside that part wraps, as anywhere else. Examples 3 and 4:
    ```csharp
    for (var position = text.Start; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
    for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id); line.IsActive; line = line.Next)
    ```
    ```csharp
    for (var position = text.Start;
         position < module.EndPosition
         && access.Permits(module.DisplayName, position);
         position++)
    for (var line = access.Find(module.DisplayName,
                                module.Owner.DisplayName,
                                module.Id);
         line.IsActive;
         line = line.Next)
    ```
  - When a part has to be multi-line (a lambda with a block, an object initializer, a switch expression, a nested `? :`, a string over several lines, or a comment that forces a line break), all three parts start their own line, however short the lines are; the code between the braces wraps as anywhere else. Example 5:
    ```csharp
    for (var section = create(() => { return access.Find(1); }); section.IsActive; section = section.Next)
    ```
    ```csharp
    for (var section = create(() =>
                              {
                                  return access.Find(1);
                              });
         section.IsActive;
         section = section.Next)
    ```
  - Example 6, answer A: a header the author wrapped, between the parts or inside one, is joined onto one line when it fits there.
  - `foreach`, `while`, and `if` headers wrap as before, and the tuple answers stay as they are.
- Batch 5 (questions 1 and 2 of `05-spec-author.md`, asked as 10 and 11), answered `10C 11A`:
  - 10: C, not as recommended. In a header that does not stand on one line, every part gets its own line, an empty one too; option C of `05-spec-author.md` shows the outputs of all shapes. A header with empty parts that fits stays on one line.
  - 11: A. A method chain around a line that is too long is stacked too; when every line fits, it stays as written.
- Batch 6 (options and outputs in *State*, asked as 12 and 13), answered `12A 13B`:
  - 12: A. An operator directly in an index `[ ]` never breaks because of length; a call inside an index still wraps. At 80, `tokens[tokens.Count - 1] = previousToken.WithTrailingTriviaOfTheModuleAndItsOwner;` and `var entry = values[module.FirstPosition + module.Owner.Offset + module.Owner.Width + column];` stay as they are.
  - 13: B, not as recommended. Outside an index an operator with a number on its right breaks like any other (`… + 1`, `….Length - 1`); operators break anyway, and a line that starts with the operator shows better what still follows. Comparisons keep answer 1B.
- Batch 7, question 14, answered A: an operator directly in the size of an array (`new int[…]`, `stackalloc int[…]`, a fixed buffer; the list is complete) never breaks because of length, as in an index; a call inside the size still wraps. At 80, `var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];` and `var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];` stay as they are. Decisions 17 and 18 hold for a size as well.
- Batch 8, question 15, answered A: an operator chain, a method chain, or an array initializer (complete list; the other constructs already behave so) in a `for` header that cannot stand on one line, because of code between braces or a comment that keeps a line break, is stacked completely, however short its lines are. `if`, `while`, `foreach`, and statements are unchanged. Inputs and outputs at 80, statements at column 8:
  - `for (var index = 0; index < limit && orders.Skip(index).Any(order => { return access.Permits(order.Owner, module.Owner, module.Name); }); index++)`, `for (var index = 0; index < limit && orders.Any(order => { return order.IsActive; }); index++)`, and `for (var index = 0; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++)` become
    ```csharp
    for (var index = 0;
         index < limit
         && orders.Skip(index)
                  .Any(order =>
                       {
                           return access.Permits(order.Owner,
                                                 module.Owner,
                                                 module.Name);
                       });
         index++)
    for (var index = 0;
         index < limit
         && orders.Any(order =>
                       {
                           return order.IsActive;
                       });
         index++)
    for (var index = 0;
         module.IsActive /* c */
         && access.Permits(module.Name)
         && module.IsKnown;
         index++)
    ```

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Does `AGENTS.md`'s one-time rewrite of the repository's files belong to this run? | Yes, as a step of its own after the implementer: production and test code whose methods or types the rewrite pushes over RH2008 or RH2111 is split by its owning role, never suppressed | `AGENTS.md` names this change as the one that does it; without it the format rule and the self-hosting test disagree | The files are the repository's own; no output of the tool changes | – |
| 2 | Spec author | Do list patterns, positional patterns, and `{ value }` elements with a single element follow answer 4A? | Yes, they do not break by themselves | Answered pattern 4A: its reason (one element is no reason to break) gives one output. Listed in the PR | Covered by answer 4A | – |
| 3 | Skeptic | Is a number with a sign (`>= -1`) "a number" of answer 1B? | Yes; recorded as a case that follows 1B, not as the maintainer's words. Listed in the PR | Answered pattern 1B: the operator with a short literal alone on a line shortens nothing | Covered by answer 1B | – |
| 4 | Skeptic | Wording of FMT-BREAK-097 | By its cause: the parenthesized names behind a `var`, in a deconstruction, a `foreach`, or a pattern | Refuse by the cause, not by the cells | Same output | – |
| 5 | Skeptic | Example for a `case Section {` label in FMT-BREAK-093; one sentence on the braces a wrapped operator gives a switch section | Add both | FMT-BREAK-022 and FMT-PIPE-042 already demand the outputs | Unchanged requirements decide them | – |
| 6 | Skeptic | #2230 names object initializers | Goal dropped: they always stand on several lines (FMT-BREAK-021). Stated in the PR | Nothing to break | No output changes | – |
| 7 | Lead | #2230's goal that a tuple breaks one element per line | Dropped; the PR states it | The maintainer's answers 4.1 to 4.4 | The maintainer decided the output | – |
| 8 | Lead | A second skeptic for the rules the answers added after the first one? | No | The spec authors ran every example and the corpus through a prototype, twice stable; the auditor reads the final tree unanchored | Every output is decided by an answer | – |
| 9 | Test implementer | FMT-BREAK-100 says the later names behind a `var` stand "under the first one" and also cites FMT-INDENT-034, which gives another column | FMT-INDENT-034 decides, as today; the sentence is corrected by a spec author before the spec checker | Only reachable with a comment between the names; an unchanged requirement gives the column | The unchanged requirement demands today's output | – |
| 10 | Test implementer | FMT-BREAK-095 does not name an array row the author wrote over two lines when the array around it breaks | The row keeps its break: the wrap never removes a line break (FMT-BREAK-077), and FMT-BREAK-046 keeps rows that fit; one sentence is added with decision 9 | Follows from the requirements | Unchanged requirements decide it | – |
| 11 | Implementer | Eleven disputed test cases (disputes 1 to 6 of `08-implementer.md`) | The tests are corrected, the code stays | Two lines have exactly 40 characters and fit; the other expectations contradict FMT-BREAK-031, 077, 078, or 096, or need a construct that never wraps | Unchanged requirements and the answered rules decide every output; no output changes | – |
| 12 | Test implementer | The wrap by width takes 21 s instead of 0.6 s at nesting 400, and `TraceScriptDeepNestingTests` never finishes | Repaired before the rewrite; the test stays as it is, and a cost test for nested code is added | FC-046; the full tooling project cannot finish otherwise | Speed only; no output may change | – |
| 13 | Implementer 11 | About 1,000 more lines in `src` (415 of them code) and three internal types for the cost of nested code | Kept; stated in the PR | The change itself caused the cost for every new construct, and an existing test hung. It is code of the issues' own change, so not escalation 9 | Output identical on the corpus and 5500 generated files | 6c8141a |
| 14 | Implementer 11 | FMT-PIPE-042 forbids a length computed ahead of the phases; the wrap now concludes from a measured line that a piece of it stays too long in every column | The requirement gets a clause that allows this lower bound and nothing more | A bound that decides only what is certain cannot differ from the later phases' result | No output changes | – |
| 15 | Implementer 11 | `NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` fails because its control became cheaper | The test gets another control or a growth measure, not merely a higher bound; the older join stays | The wrapped input itself became cheaper (204 to 111 MB) | Speed only | – |
| 16 | Implementer 11 | The CLI reports "Insufficient stack" for the trace fixture from a nesting of about 5000 instead of about 6500 | Accepted | Only generated code nests that deep; the file is reported and left unchanged | Same report as before, at another depth of generated code | – |
| 17 | Lead | Reach of answer 12A | "Operator" is every operator construct of the change: binary chains, `? :`, and pattern chains; "directly in an index" also through parentheses, a unary operator, or a range. It covers element accesses, conditional ones (`?[ ]`), and the index of an object initializer (`[a + b] = …`). What stands in a call's arguments or between braces inside the index wraps as anywhere else. A collection expression is no index. Listed in the PR | Answered pattern 12A: breaking an index tears it apart and hardly shortens the line | Covered by answer 12A | – |
| 18 | Spec author 16 | A call inside a `? :` in an index | The call wraps, and `?` and `:` then stand on lines of their own (option A of `16-spec-author.md`, question 2). Listed in the PR | Answer 12A wraps a call in an index; FMT-BREAK-018 is unchanged | The answer and an unchanged requirement decide it | – |
| 19 | Auditor 24 | The architecture finding on FMT-BREAK-099 and 077 | Structure stays; one rule by its cause (answer 15A) makes the layout of a header independent of the breaks an earlier run wrote | In a joined header only the syntax and the breaks that must stay may decide | The maintainer chose the output | – |
| 20 | Spec author 25 | Does 15A also hold when a nested `? :` or a string over several lines, and not a block or a comment, keeps the construct off one line; and for an `or`/`and` pattern chain with a line break inside one of its patterns, which question 15 wrongly said already behaves so? | Yes to both, and for a chain in a tuple inside a header. Listed in the PR | Answered pattern 15A: its reason, one line or stacked and never a mix, gives one output | Covered by answer 15A | 3dfad7d |
| 21 | Spec author 25 | A second cause of finding 1: a break the wrap writes next to a comment stays, so the next run lays the header out differently | The wrap joins and lays out the header again once it wrote such a break (FMT-BREAK-099, FMT-PIPE-042); part of repair round 1 | Without it the output of a second run still differs | Only the output of the first run changes to the stable one | 3dfad7d |
| 22 | Implementer 27 | FMT-BREAK-099 looks for a line break between the first and the last token of a construct. A plain string over several lines that ends the construct is its last token, so `text != @"first⏎second"` keeps its line; an interpolated one has several tokens, so in `text != $@"first⏎second"` the `!=` starts a line | Both as implemented; the requirement names the difference and a test holds it. Listed in the PR | The committed text and its example decide the first, its literal reading the second; a second reading would be a special case for a shape without a corpus hit | Covered by answer 15A and the committed requirement | – |
| 23 | Implementer 27 | FMT-BREAK-099 and FMT-PIPE-042 name only a line break the wrap itself writes next to a comment, not one a phase writes because of the wrap (`new[] /* c */ {`) | Both causes are named; a test is added for the second | The cause is the line break that stays, whoever wrote it | The implemented output stays | – |
| 24 | Implementer 27 | A node-level target that is a fragment of a stacked construct can come out differently than in the whole document | Yes, two fixes do (findings 2 and 3 of `32-auditor.md`); repaired by decisions 25 and 26 | The audit checked every fix that reaches the formatter | – | – |
| 25 | Auditor 32, finding 2 | RH5308's fix joins a parenthesized `? :` that is a branch of another one in a `for` header or a tuple, and the formatter spreads it | The fix is withheld for this class: a conditional in parentheses that is a branch of another one and stands in a `for` header or a tuple. No new fact in FMT-PIPE-024. Recorded in RH5308's spec and listed in the PR | Rare and already reported; the fix of the outer conditional stays, and the check is one of the syntax alone | `sdd/policy.md`, *Code-fix coverage*: withholding a fix for a rare class | – |
| 26 | Auditor 32, finding 3 | RH5111's fix keeps wraps in a `for` header or a tuple that the formatter joins, because a formatting context gets no facts | A context gets the same facts as a target (FMT-PIPE-024) | The facts are flags the existing helper computes from any node; no special case and no new type | RH5111-004 demands the output | – |

## Follow-up candidates

- `deferred` (rare, no corpus hit): blank line written in front of nested parenthesized patterns when the author's `((` starts in column 1 (`11-implementer.md`); also on `main`.
- `deferred` (rare, no corpus hit): cost of queries nested in each other's `select` with a wrapped `orderby` clause (`11-implementer.md`); also on `main`. Add a sighting to `deep-lambda-argument-list-nesting-cost.md` and its related entry when their numbers changed.
- `deferred` (rare, no corpus hit): RH6009 reports the `{` in a pattern `({ A: 1 })`, which the formatter leaves (`24-auditor.md`); also on `main`.
- `deferred` (cleanup/cost): `LineBreakListRewriter` joins nested type argument lists level by level (99 MB, `11-implementer.md`).
- `deferred` (rare, no corpus hit): `f(a, b)(a, b)…` in a `for` header or a line with an `orderby` clause costs the square of the calls (`keepsBreakPointsInFront` in `WidthWrapper`, `27-implementer.md`).

## State

- Spec author 01: `shape question`. Six output questions (labels as in `01-spec-author.md`) asked as batch 1 and answered.
- Spec author 02 (d1ccfe6): change doc written; one open output question (comparison as the whole condition of a `for` header) for batch 2.
- Skeptic 03 (a860c8a): both premises real. Batch 2 asked: 1 constructs the author broke in part, 2 comparison in a `for` header, 3 `case` pattern before its `when` guard, 4 deconstruction with declared types. 1 and 3 answered; 2 and 4 answered with rules of the maintainer's own, asked back in two rounds and confirmed. Nothing is open with the maintainer.
- Spec author 04 (20ccef8): amended; change doc still Draft. Batch 3 asked, numbered 5 to 8 (= questions 1 to 4 of 04): 5 right side of a deconstruction, 6 tuple that cannot stand on one line, 7 code inside a block or initializer in a tuple or `for` header, 8 a long line inside such a block in an operator chain or array. All answered; the rule for `for` headers confirmed as batch 4. Nothing is open with the maintainer.
- Spec author 05 (7667fb9): answers of batches 3 and 4 written; change doc still Draft. Batch 5 asked, numbered 10 (a `for` header with an empty part) and 11 (a method chain around a line that is too long), questions 1 and 2 of 05; answered.
- Spec author 06 (9362e23): change doc `Status: Accepted`. No output question is open.
- Order from here: test implementer (07), implementer (08), then the rewrite of the repository's own files (decision 1) as a step of its own with the splits it needs, one full default test run after it, cleaner, spec checker, merge of `main` when behind, auditor, validator, issue manager when needed, publish.
- Test implementer 07 (f2df5d6): tests written, failing as expected; `FormatterSelfHostingTests` stays red until the rewrite.
- Implementer 08 (46c3725): implemented; eleven disputed test cases (decision 11); one missing test for `KeptParts`.
- `origin/main` (1787428) merged after 08, before the rewrite.
- Test implementer 09 (66b282c): disputes corrected, `KeptParts` and array rows tested; formatter project green. Spec author 10 (b5e37cd): decisions 9 and 10 written.
- Implementer 11 (6c8141a): slowdown repaired, tooling project complete (629 passed), one disputed cost test (decision 15).
- Test implementer 12 (d54d8c6): cost test of decision 15 corrected (same control, nesting 100 instead of 400, bounds unchanged; it still fails when the old cost is modelled), `WrapByWidthNestingCostTests` counts phase runs. Accepted. Known gap: no test catches only the cost of one single run at deep nesting.
- Spec author 13 (64d41fc): FMT-PIPE-042 and FMT-BREAK-077 clauses for decision 14.
- Implementer 14 (19ae016 pure formatter output of `scripts/format.sh --force src tests scripts`, 872 files; 7f76f4f production splits; ae80a26 handover). Debug tests green; Release red only for RH2111 of the RH3202 test class.
- Test implementer 15 (95dedc4): class split, full default run in Release and cost tests green; the only failure is `WorkingDocumentsDirectoryContainsNoFiles` (this run's documents).
- Batch 6, answered `12A 13B`. As asked, at 80 characters:
  - 12: an operator directly in an index `[ ]` when the line is too long. A (recommended): it never breaks because of length, the line stays (`tokens[tokens.Count - 1] = previousToken.With…;` and `values[a + b + c + column]` unchanged); a call inside an index still wraps, as on `main`. B: it breaks as now (`tokens[tokens.Count⏎- 1] = …`).
  - 13: one operator with a number on its right (`… + 1`, `….Length - 1`, `… ?? 0`; every operator, the list is complete), outside an index. A (recommended): no break point, the code in front wraps, as answer 1B for comparisons; a chain of several operators such as `a + b + 1` still breaks at each. B: it breaks as now, `+ 1` on a line of its own.
- Spec author 16 (bfee3a2): FMT-BREAK-101 written. Internal choices of 16 accepted.
- Batch 7, asked in the chat, waiting for the answer: 14, an operator directly in an array size (`new int[a + b + c]`, `stackalloc`, fixed buffer; the list is complete). A (recommended): the line stays, as in an index. B: it breaks as now. Options as in question 1 of `16-spec-author.md`.
- Test implementer 17 (ecedae9): tests of FMT-BREAK-101 and 13B written. The row `Size of an array` in `WrapByWidthOperatorTests` changes when 14 is answered with A.
- Implementer 18 (562469f, 34d98c5, 53e1c97, ecce73a), spec author 19 (393efe0), test implementer 20 (fcc0d13): answers 12A and 14A are in spec, tests, and code; the broken indexes of the repository are joined. `origin/main` (1787428) has not moved.
- Cleaner 21: clean, nothing to format, Release build without warnings.
- Spec checker 22: one finding (two CLI README sentences), repaired by spec author 23 (b12ca8f).
- Auditor 24 (8827730, audited cee1aa1): one finding, high, FC-010: a second run changes some `for` headers with code between braces or a `/* */` in them (operator chain, method chain, array initializer). Everything else holds; 19ae016 and 34d98c5 confirmed mechanically. The auditor's files stay in `/tmp/aud`: the permission check denied their removal, so nobody deletes them.
- Repair round 1 (answer 15A). Spec author 25 (3dfad7d): done, decisions 20 and 21. Test implementer 26: tests written, 176 fail before the repair. Two gaps no requirement decides (a comment between `new[]` and `{`; a `/* */` that starts a line in front of an operator) are rare: the output only has to be stable. Implementer 27 (5f0bbed): repaired, formatter project 13083 passed, no output outside `for` headers changed. Spec author 28 (207861b) and test implementer 29 (c94a57f, 14 cases, green): decisions 22 and 23 done. Cleaner 30: clean, Release build 0 warnings (no code changed since). Spec checker 31: one change-doc finding, repaired (ba35f40). Auditor 32 (audited 2b8f569): finding 1 of 24 is closed; three new findings (two medium on code fixes, one README sentence), no repeated class, no architecture finding.
- Repair round 2 (decisions 25 and 26, and the README sentence, finding 4). Spec author 33 (9ba7bc3): done, RH5308-007 new; decision 26 also changes the RH5111 fix for a `?.` assignment inside an argument (`First(module?.Value⏎= (⏎limit));` gives `First(module?.Value = (limit));`), demanded by RH5111-004, for the PR. Test implementer 34 (1339fba): 43 tests red until the repair; found a wrong mark in the first example of RH5308-007. Mark corrected (9b50b69). Implementer 35 (597479b, 4 files, +35/-9): green, whole-document output unchanged on 2,444 files at 150 and 60. Cleaner 36: clean, 0 warnings. Spec checker 37: three wording findings, repaired (932d90b). Auditor 38 (a61caa8): pass, text cleanup; its one sentence in RH5308-007 is deleted (557eebb, proven text-only). Running: validator 39. Then lane check, publish. No question is open. The auditor's files in `/tmp/aud32` stay.
- For the PR: joined tuples now stand on lines of up to about 460 characters in the RH8402 tests (answers 4.2 A, 4.4 A).
