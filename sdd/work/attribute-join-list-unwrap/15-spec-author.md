Role: spec author
Commit: 83a2a7a
Verdict: spec written

Repair round 2: auditor finding 1 (14-auditor.md) as the maintainer answered it with 3A (00-lead.md, decision 21). My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-BREAK-027 — Attribute lists of declarations start their own line — clarified. An attribute list of a parenthesized lambda itself, in front of its parameter list, whose target is `param:` or `typevar:` MUST stay on the lambda's line (`Func<int, int> f = [param: A]⏎(int a) => a;` → `... = [param: A] (int a) => a;`), and the line break this removes does not wrap a list around the lambda (FMT-BREAK-062). The "left unspecified" sentence now covers a `param:`/`typevar:` list on an owner other than a parameter, a type parameter, or a parenthesized lambda, and a lambda's own list of another target. This is today's behavior (`AttributeTargetFormattingShared` gives these targets the parameter layout on every owner); answer 3A makes it intended for the lambda.
- FMT-BREAK-012 — A list is on one line or one element per line — changed. The join that does not count is now stated by its cause: "the line breaks behind an attribute list that FMT-BREAK-027 keeps on its owner's line — a parameter's list, or a lambda's own list whose target is `param:` or `typevar:` — and so joins (FMT-BREAK-062)".
- FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list — changed. The last sentence of the lambda paragraph ("this requirement does not decide the line break behind it") is replaced by a paragraph with two bullets, one on each side of the qualifier: an own list with target `param:`/`typevar:` is kept on the lambda's line by FMT-BREAK-027, and the line break that join removes (in front of the parameter list or the return type) counts for nothing, with the same comment/directive condition; an own list of any other target (none, `return:`, `method:`, unknown specifier) is not kept there, this requirement does not decide its line break, the phase keeps it, and FMT-BREAK-013 gives one element per line. `Why:` names the 3A decision. A new third example covers `param:`, `typevar:`, explicit return type, a later argument, and the `[A]`/`return:` neighbours. Title unchanged.
- Change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md`: *What* gains a paragraph on the lambda's own `param:`/`typevar:` list and names the FMT-BREAK-027 clarification; the *Unchanged* bullet on the lambda's own list is corrected to the other targets only; new *Visible output changes* subsection "a lambda's own `param:` or `typevar:` list" (input, before, after, the neighbours, the index list already one line on `main`); new decision "A lambda's own `param:` or `typevar:` list follows the same join" recording 3A. Status stays Accepted.

No rule page changes (no diagnostic or fix text changes). No requirement ID, `Uses` row, or code owner added or removed, so the architecture tests are not affected; not run (no build or test in this round).

## Examples for the tests

- FMT-BREAK-062, third example (lambda's own list): `param:`, `typevar:`, `param:` with explicit return type, `param:` as a later argument → one line; `[A]` and `[return: A]` → one argument per line.
- FMT-BREAK-062, own-list bullet: a comment in the gap keeps the line break — `M([param: A] // c⏎(int a) => a, y)` and `M([param: A]⏎/* c */ (int a) => a, y)` give one argument per line (checked, see below).
- FMT-BREAK-027: `Func<int, int> f = [param: A]⏎(int a) => a;` → `Func<int, int> f = [param: A] (int a) => a;` (inline example).

## Examples checked

No build was allowed, so I ran the head CLI already built at 18:23 (after the last `src/` commit e736c65), copied to `/tmp/sa15/cli`, as `dotnet Reihitsu.Cli.dll <file>` — the same entry `scripts/format.sh` runs.
- FMT-BREAK-062 third example (`/tmp/sa15/ex/In.cs`, `Out.cs`): pass 1 equals the example output except for the final newline; pass 2 "Formatted 0 of 1". Formatting `Out.cs` changes only the final newline. `scripts/compile-fixture.sh /tmp/sa15/ex --no-install`: both compile.
- Comment-in-gap cells (`/tmp/sa15/run/Cm.cs`): one argument per line, stable on pass 2.
- FMT-BREAK-027 inline example: in a fixture with the variable initializer, the list joins as stated, stable.
- Change doc *before*: not run on `main` in this round (no build). The first three lines are the auditor's `main` results (14-auditor.md); the later-argument line `N(y,⏎  [param: A] (int a) => a);` is derived from FMT-BREAK-012 and is marked as not run in the change doc. The validator or auditor can confirm it on a `main` worktree.

## Output questions

_None._ Answer 3A decides every case; the neighbours (`[A]`, `return:`, `method:`, unknown specifier) are stated as "stays as on `main`" per 3A.

## Internal choices

- I stated the lambda's own-list placement in FMT-BREAK-027 (narrowing its "unspecified" sentence), not only in FMT-BREAK-062, because FMT-BREAK-062 and FMT-BREAK-012 cite the join as FMT-BREAK-027's. The alternative was stating the join only in FMT-BREAK-062 and leaving FMT-BREAK-027 saying the placement is unspecified, which would contradict it.
- I kept the placement of a `param:`/`typevar:` list on other owners (method, type, local function, ...) unspecified, since 3A covers the lambda only and no other owner of such a list can be a list element.
- I kept FMT-BREAK-062's title (parameter's attribute lists). The alternative was a broader title; the lambda's own-list case is a paragraph inside it.

## Follow-up candidates

_None_ beyond those in 00-lead.md.
