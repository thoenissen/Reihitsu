Role: spec author
Commit: e70e3a3
Verdict: #1552: change doc written, text written; #2059: change doc written

This is the amendment pass the lead asked for, covering decisions 7, 9, 2, 10 and 3-5 of `00-lead.md`, with `Status: Accepted` set on `sdd/changes/2026-12/attributed-accessor-list.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the recorded decisions. The spec diff under `sdd/specs/` is unchanged in this pass. FMT-BREAK-024's list of joins is introduced with "such as", so it stays open, and it already covers the late joins. I did not add FMT-BREAK-019/-061 to it. Every *before* below is `scripts/format.sh` or `scripts/apply-fix.sh` on e70e3a3. Fixtures are under `/tmp/sa4/`, outside the repository.

## thoenissen/Reihitsu#1552

### Changed requirements

_None in this pass._ Change doc and rule page only:

- Change doc *What*, first bullet: the bullet now names what can make the initializer span lines, stated by cause: everything behind the list's closing brace. The members named are a value laid out or written over lines, a verbatim or raw string literal, and a comment or directive between `}` and `=`.
- Change doc *Visible output changes*: new subsection *Formatter — a raw string, and trivia in front of the initializer's `=`*. It covers a raw string, a `/* */` comment on its own line, `/* */` on the `}` line with a value over two lines, `#pragma`, and `#if`/`#else`/`#endif` with disabled text. Each is shown with input, before and after.
- Change doc *Analyzer diagnostics*: the intro now says that the second input, written as its *After*, is reported by RH5530 today (`R`, `G`, `K`, `H`, `D`) and is not reported after the change.
- Change doc *Decisions*, *The initializer never counts*: the cases of decisions 2, 10 and 3-5 are recorded as answered patterns the lead recorded, beside answer 1A. The cases are: the `//`-kept line break in front of `=`; any other trivia in the `}`→`=` gap (`/* */`, `/** */`, `#pragma`, `#if` with disabled text); the raw string; RH5527/RH5528 and every SHARED-ATTR-006/-014 rule following; RH5531 reporting `[A] [B]`; and the RH5111 fix result.
- `documentation/rules/RH5531.md` (decision 9): *Description* and *How to fix it* now judge the declaration "through the closing brace of its accessor list". The page states that an initializer after the list, however many lines it spans, does not change the merged shape, with an example sentence. The *Examples* are unchanged. `RH5530.md` is unchanged.

### Examples for the tests

No new requirement examples. The new change-doc subsection, *Formatter — a raw string, and trivia in front of the initializer's `=`*, can seed tests for the gap and raw-string cells (FMT-BREAK-024, *The initializer does not count*).

### Examples checked

- Raw-string and trivia subsection: the input (`/tmp/sa4/g/in`) and the after (`/tmp/sa4/g/after`) compile with `AAttribute` appended (`scripts/compile-fixture.sh`). As written in the doc they are parsed only, because `A` is undeclared (CS0246).
  - *Before* is `scripts/format.sh` today, verbatim.
  - *After* is today's output for the same members without `[A]`, with each name padded by 4 characters, then renamed back (the padding method of 02-spec-author.md). This includes the blank line in front of `/* g */`, which is today's unattributed output.
  - Not built, so I did not compare a second run.
- `scripts/apply-fix.sh --diagnostics-only RH5530 /tmp/sa4/g/cafter`: 5 diagnostics, one per member, under LF and CRLF. That matches the changed intro sentence.
- `RH5531.md`: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"` passed 7 of 7. The examples are unchanged, so `RuleDocumentationExampleTests` is unaffected.
- `scripts/test.sh --project architecture`: 302 passed.

### Output questions

_None._

### Internal choices

- **Where the new cells go in the change doc.** I put the gap and raw-string cells in a subsection of their own, so the first formatter block stays verbatim from the question the maintainer answered. The alternative was to append them to that block.
- **The blank line in front of `G`'s comment.** The *after* shows it, because "as without the attribute" gives it. The doc says that it is today's unattributed output and that the change does not touch it. It is the registered follow-up candidate of 03-skeptic.md, which I did not file again.

### Follow-up candidates

_None_ new.

## thoenissen/Reihitsu#2059

### Changed requirements

_None in this pass._ Change doc only (decision 7):

- *What*, second bullet: the class is now stated by its cause. Before the change, a declaration kept its list on the line only for a join the phase makes before it decides the list's layout (FMT-BREAK-056, -011, -058). A line break joined after that decision left the list laid out. The bullet names the members of that class:
  - a line break behind a parameter's attribute list (FMT-BREAK-027), in one parameter or in several, and with a comment behind the list's `}`;
  - a line break in a member access in a parameter's default value, with the dot leading or trailing (FMT-BREAK-019, -061);
  - a line break in a member access in a parameter attribute's argument (FMT-BREAK-019, -061).
- *Visible output changes*, *Formatter — a declaration the phase joins*: the members `ulong`/`char`, `byte` (`// e` behind the list), `uint` (`uint.⏎MaxValue`), `sbyte` (`sbyte⏎.MaxValue`) and `ushort` (`[A(int.⏎MaxValue)]`) are added. The types differ from the skeptic's fixture so that no two indexers share a signature. The closing sentence now names which members change and why.
- *Decisions*, *A declaration is judged on the lines the formatter gives it*: the late joins are recorded as answered patterns of 2A. The *Alternatives considered* entry now reads "for the joins it makes before the accessor-list layout" instead of "all but one kind".

### Examples for the tests

The extended change-doc example under *Formatter — a declaration the phase joins*. The `ulong`/`char`, `byte`, `uint`, `sbyte` and `ushort` members are the late-join cells. One or two per joining requirement are enough.

### Examples checked

- `/tmp/sa4/k/in/k.cs` (the doc's input) compiles with `AAttribute(int)` and `BAttribute` appended (`/tmp/sa4/k/cin`). As written it is parsed only, with CS0246 for `A` and `B`.
- `scripts/format.sh` on it gives the doc's *Before* verbatim.
- The *After* (`/tmp/sa4/k/after`) compiles with the same declarations appended. `scripts/format.sh` today leaves it unchanged apart from the final newline. So the members written on one line keep their list today, and only joined-ness separates them from the inputs.
- The skeptic's own `m.cs`/`n.cs` members (`/tmp/sa4/j`) reproduce 03-skeptic.md's *Today* output exactly.

### Output questions

_None._

### Internal choices

- **The cause, in behavior terms.** I stated it as "a line break the phase joins after it decides the list's layout", with each member's requirement ID. I did not name the rewriter types, because the change doc describes behavior.
- **FMT-BREAK-024 left unchanged.** Its open "such as" list already covers the late joins. Adding FMT-BREAK-061 is optional per 03-skeptic.md.

### Follow-up candidates

_None._

## Whole run

- Change doc `sdd/changes/2026-12/attributed-accessor-list.md` is now `Status: Accepted`, as the lead instructed.
- Decision 8 (one owner of the layout decision) is a code-structure decision. Nothing in the change doc or the specs states a mechanism, so this pass did not touch it.
- Files changed: `sdd/changes/2026-12/attributed-accessor-list.md`, `documentation/rules/RH5531.md`, and this handover.
