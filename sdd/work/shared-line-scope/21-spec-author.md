Role: spec author
Commit: c8700405
Verdict: #1773: spec written (no change in this pass); #1443: spec written

This pass carries out `00-lead.md`, *Decisions taken*, row 13, which replaces the gate and column of rows 11 and 12. It is a refusal after the audit, not a repair round. My prompt asked only for row 13. It carried no other intended fix, suspected cause, or hoped-for verdict. I touched no test file and no production file. The parallel test implementer committed c6a7bd20 while I worked, and my commit holds only my own files.

## thoenissen/Reihitsu#1773

### Changed requirements

_None._ Row 13 concerns only the closing brace (#1443).

### Examples for the tests

_None new._

### Examples checked

_None new._

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Changed requirements

- **SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed.** In *The closing brace of the list*:
  - The declaration that owns a brace (type, extension block, namespace) is a member of the list around it.
  - Its chain starts on the line that *The line begins with a member* finds with that declaration in place of the changed member.
  - The brace moves only where that line begins with a member, and it takes that line's whitespace. That is now the one column rule; the owner-line-as-it-stands rule and "not followed to an earlier line" are deleted.
  - Otherwise the brace stays, the braces behind it stay with it, and inner moved braces keep their lines.
  - The cause list (explanation only) now puts these on the moving side: a sibling's continuation, a statement or closing brace of a sibling's body, a token of a member nested in a sibling, and a sibling's verbatim tail.
  - It puts these on the staying side: a one-line enclosing header, a comment tail, and a `using` directive or assembly attribute in front of a namespace.
- **SHARED-FIX-007 `Why` — changed.** The brace's column is found as a member's, from its owner's chain. Reading the owner's line as it stands made the result depend on the order of the single fixes. Following the chain gives one result in any order, with no second column rule. The sentence "The declaration's line is checked as it stands…" is removed.
- **SHARED-FIX-007 examples:**
  - Block *the line on which the owner of a moved brace starts*: the second case (continuation of `_a`'s initializer) now moves. The brace of `D` goes to column 4 and the brace of `C` to column 0. The explanatory paragraph is rewritten.
  - New block *the order of the single fixes on a chain, for RH5417*: the auditor's `void K(⏎ int a) { } class D … void N() { } } }` with two diagnostics, one result for every order.
  - The sentence under the *several closing braces* example now names the owner's chain line.
- **SHARED-FIX-002 — clarified (`Why` only).** The order claim now covers "members on shared lines and the closing braces behind them", where the chain of the changed member, and of the declaration that owns each brace, starts on a line that begins with a member. The normative text is unchanged.
- **RH5417-003 — clarified.** The brace moves where the chain of its owner starts on a line that begins with a member, in that line's column. It points to SHARED-FIX-007.
- **SHARED-EMPTY-006 and SHARED-EMPTY-009 — unchanged.** They do not repeat the condition; they defer to SHARED-FIX-007 by reference.
- **Change doc `sdd/changes/2026-12/shared-line-scope.md` — Status stays Accepted.**
  - *Affected requirements*: adds SHARED-FIX-002 (clarified).
  - *What*: the chain condition.
  - *Why*: the column is found from the owner's chain.
  - *Visible output changes*: two new examples, the continuation case and the two-diagnostic order case. The *before* of each is `main`'s measured output.
  - *Unchanged*: now shows the one-line header case instead of the continuation case, and names the comment tail and code in front of a namespace. The mixed inner-moves/outer-stays case is kept, since it is still refused by the namespace header.
  - *Decisions*: the subsection is renamed *A brace moves only where its owner's chain starts on a line that begins with a member*. It records row 13 and says it replaces rows 11 and 12. The `} class D` paragraph of row 12 is removed, and the column bullet under *Several braces…* points to the renamed subsection.
  - *Alternatives*: "follow the owner's chain" was rejected and is removed. Two options are now rejected: "owner's line read as it stands" (order dependence, second column rule) and "keep it and state the order dependence as accepted". The "owner's line whitespace wherever it stands" entry is kept, as rejected after the first audit.
  - A duplicated "Examples under *Visible output changes*." line is removed.
- **Rule pages — left alone.** This is a corner-case refusal and its reversal.

### Examples for the tests

These are for SHARED-FIX-007, under LF and CRLF:

- the continuation case (now moving);
- the order block, with Fix All, document order, and the reverse order (N first, K suppressed, then K);
- the unchanged one-line-header case and the `namespace N { class C` case.

The test implementer's c6a7bd20 appears to cover these. I did not audit it.

### Examples checked

Fixtures are in `/tmp/sa21/in` (inputs) and `/tmp/sa21/out` (expected outputs under row 13), outside the repository. Runs were on a worktree of `main` e9b2395 (now removed) and on the branch at c8700405 (rows 11/12 code). Each run had 8 fixed, 0 invalid-result, and 0 line-ending-drift, and LF and CRLF agreed.

- **`cont.cs`** (SHARED-FIX-007 second case; change doc visible change): `apply-fix.sh RH5417` on `main` and on the branch gives `        } } }`, which is the change doc's *before*. The row-13 output (`out/cont.cs`) is not built yet. Its unchanged parts match today's output.
- **`order.cs`** (order block; change doc visible change):
  - On the branch, document order gives the example's output exactly. This is measured, and it is the row-13 result for every order.
  - On `main`, the same layout with `        } } }` is the change doc's *before*.
  - Reverse order under row 13 is derived from the text, not built.
- **`header.cs`** (SHARED-FIX-007 third case; change doc *Unchanged*): output on `main` and on the branch equals the example.
- **`sibbrace.cs`** (`} class D`; named in the explanation and in the change doc, not as its own spec block): `main` and the branch give `} } }`. Under row 13 it moves like `cont.cs`, which is derived, not built.
- **Compilation:** `scripts/compile-fixture.sh` compiles all 4 inputs and all 4 outputs.
- **Formatter:** not run on the refused output (`header.cs`). It is not formatter-stable by design, like the other *On the other side* examples.
- **Architecture tests:** `scripts/test.sh --project architecture` passed, 302/302.

### Output questions

_None._ Row 13 is the lead's rare-shape decision. The newly moving cells (continuation, sibling's `}`, statement, verbatim tail, nested member) are listed in the change doc under *Visible output changes*, decided as rare shapes with no corpus hit and no damage.

### Internal choices

- **SHARED-FIX-002 `Why`.** I extended the order claim to the braces with the same qualifier, a chain that starts on a line that begins with a member, rather than claiming order independence for every brace.
  - Alternative: leave SHARED-FIX-002 alone.
  - I rejected it because the prompt asks that the claim hold again, and the old wording said nothing about braces.
- **The `using` directive / assembly attribute in front of a namespace.** I named it in the explanation list as a refused cause, following row 13 ("code in front of a namespace stay").
  - It has no spec example. It is derived from `TryGetMemberColumn`: no member of the compilation unit's list contains a `using` directive or an attribute list.

### Follow-up candidates

_None._
