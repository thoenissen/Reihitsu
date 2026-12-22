Role: spec author
Commit: 1080149d2db675b9626f05c27499e21dad3e762d
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh5022-comment-behind-brace.md` (Draft). Spec: `sdd/specs/analyzer/RH5022.md`.

## Changed requirements

- RH5022-001 — A blank line below an opening brace is reported — changed (a comment behind the brace no longer hides the line)
- RH5022-003 — One diagnostic per brace, on the first blank line — clarified (points to RH5022-001 for "directly below")
- RH5022-004 — The fix deletes the run of blank lines — clarified (new example with a comment; the statement is unchanged). Its older "run of two blank lines" example held three; one line removed.
- RH5022-005 — Behind a brace with a comment, the blank line in front of a region directive is not reported — added

`Uses` gains SHARED-BLANK-005; the ledger gains RH5022-005. `sdd/specs/README.md` needs no change (same code owners).

## Examples for the tests

- RH5022-001: both new examples, the reported one and the not-reported one.
- RH5022-004: the new example, under LF and CRLF; plus a run of two blank lines below `{ // note` in one application.
- RH5022-005: its example with `C`, `D`, and `E`. An `#endregion` behind the blank line is stated by the requirement but has no block.

Cases for the implementer to keep in mind: an empty line inside `{ /* a⏎⏎ b */` is comment text, not a blank line; `GetLineIndicesEndingWithToken` also feeds RH5031 and its code fix, which must keep treating `{ // note` as a content line (SHARED-BLANK-005).

## Examples checked

`scripts/compile-fixture.sh` on every block of the spec and the change doc: 15 of 15 compile.

- RH5022-001, new reported example — `apply-fix.sh --diagnostics-only RH5022`: not reported today, as expected for a change not built yet. The formatter deletes the blank line in the same shapes (own fixtures).
- RH5022-001, new not-reported example — not reported today; stays so.
- RH5022-004, new example — before block not reported today; the after block is what `format.sh` writes for it.
- RH5022-005 — `E` is reported and fixed today, `C` is not reported; `D` is not reported today (change not built). RH5031 reports nothing in the example. The formatter keeps the blank line in `C` and removes those in `D` and `E`.
- RH5022-001, -002, -004, older examples — unchanged diagnostics and fixes.
- Further `format.sh` fixtures, stable on the second pass: the formatter also removes the line behind a brace with a comment for a namespace, an enum, an accessor list, an initializer, a switch statement and a switch expression, a property pattern, a lambda, an interpolation hole, an empty body, and in front of `#if` and `#pragma`.
- Fixed code with a statement, a comment, or a documentation header directly below `{ // note`: RH5001 to RH5049 and RH8302 to RH8304 report nothing, so no other rule asks for the deleted line back.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because RH5022-005 has no test yet. The test implementer's test resolves it. The run preceded the one-line correction of the older RH5022-004 example, which touches no ID.

## Output questions

The decision that the issue quotes is recorded only in agent-written text (the issue body, and a comment on thoenissen/Reihitsu#1064 that carries the agent footer), so the question is asked.

**1 · RH5022 · Opening brace must not be followed by blank line — comment behind the brace**

Input:
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note

        a++;
    }

    void N(int a)
    { /* a
         b */

        a++;
    }
}
```

Before (`main`): nothing is reported.

After, A (recommended): the blank lines below the braces of `M` and `N` are reported; the one in front of `#region` is not.
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note
{|RH5022:
|}        a++;
    }

    void N(int a)
    { /* a
         b */
{|RH5022:
|}        a++;
    }
}
```
The code fix deletes the reported lines and keeps each comment where it is:
```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note
        a++;
    }

    void N(int a)
    { /* a
         b */
        a++;
    }
}
```

After, B: nothing is reported, as today.

The list is complete: A covers every comment that ends the brace's line (`//`, `/* */`, `///`, `/** */`, or several), and the only blank line it leaves unreported is the one in front of `#region` or `#endregion`.

Why A: the formatter already removes exactly these lines and keeps the one in front of a region directive, which RH5031 asks for.

## Internal choices

- The region exception is not a second question: SHARED-BLANK-005, unchanged, requires the line (its own example shows it). Alternative: exempt `{ // note` in SHARED-BLANK-005 — it would change RH5031 and the formatter.
- The region exception is its own requirement, RH5022-005, because its reason differs. Alternative: a condition inside RH5022-001.
- "Ends its line" is stated by the first line break outside a comment's text, so documentation comments and comments that span lines need no list. Behind a documentation comment, RH8302 reports the same line as well; both fixes delete the same run.
- The rule page stays unchanged: a comment behind the brace is a corner case, and the page's text already covers it.
- FMT-BLANK-007 and SHARED-BLANK-005 stay unchanged; the former's "mirrors RH5022" becomes accurate.

## Follow-up candidates

_None._
