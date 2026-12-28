Role: spec author
Commit: 12aae7e
Verdict: change doc written

Files: `sdd/changes/2026-12/rh8204-keep-documentation.md` (Draft), `sdd/specs/analyzer/RH8204.md`, `sdd/specs/requirement-ids.txt`.

## Changed requirements

- RH8204-004 — The fix is withheld where the documentation comment would not stay one — added
- RH8204-003 — The fix replaces the element with its content — changed (one sentence refers to RH8204-004; its examples are unchanged)

## Examples for the tests

RH8204-004: seven withheld elements in two blocks, five offered ones in one before/after pair. Conditions the requirement states beyond its examples, with the output of the fix at 12aae7e:

- `///<placeholder/><placeholder/>/ text`: judged alone, the second element meets `>` and `/`, so its fix is offered; once one is removed, the other meets `///` and `/`, so its fix is withheld and `///<placeholder/>/ text` remains, also for Fix All. Today: `//// text`.
- A start tag that spans two lines, `///<placeholder` / `/// a="b">/ text</placeholder>`: withheld. Today: `//// text`.
- `/**<placeholder>*</placeholder>*/`: withheld. Today: `/****/`.
- `///<placeholder><placeholder>/ x</placeholder></placeholder>` ends in `//// x` today. Content that holds another `<placeholder>` is outside RH8204-003, but RH8204-004 still forbids that result.

## Examples checked

Fixtures were run with `scripts/apply-fix.sh RH8204` (LF and CRLF, same result) and `scripts/compile-fixture.sh`. The code blocks of RH8204-004, extracted from the spec without markup, equal the fixtures.

- RH8204-004, withheld in a `///` comment: compiles; three diagnostics. The fix is still offered today and writes `//// text` for `Run` and `Stop`, and `//// text</remarks>` for `Load`. The change is not built.
- RH8204-004, withheld in a `/** */` comment: compiles; four diagnostics. Each method was also run in a file of its own. Today `Run` gives `/***/` and `Stop` gives `/*** text ...`; `Load` and `Save` give `invalid-result`, a `*/` in the middle of the text.
- RH8204-004, offered: input and output compile; the fix result equals the shown output, and nothing is reported on it.
- Change doc, sections 1 to 3: inputs compile, and today's fix gives the *before* blocks. The *before* of section 3 does not compile, as the doc says (CS1003, CS1031, CS1519).
- Claim about the compiler: `csc -doc` (SDK 11.0.101) on both results of the issue writes only `<remarks>` for the method, with CS1587 on the summary; on the input of the `///` case it writes the summary, too.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH8204-004, which has no test yet. Afterwards only prose changed: one sentence in the `Why:` of RH8204-004 and one in the change doc.

## Output questions

_None._ The change doc lists three visible changes. Each withholds the fix for a rare input class, which `squad/maintainer.md` and `sdd/policy.md` (*Code-fix coverage*) do not count as an output in question. No `<placeholder>` element occurs in a `.cs` file of `src/` or `thoenissen/Scruffy` (both searched).

## Internal choices

- The requirement covers a `/** */` comment that would end early, which the issue does not name. Same cause, and the result does not compile. Alternative: only the two inputs of the issue.
- A requirement of its own, RH8204-004, instead of a use or extension of SHARED-DOC-028. That one ignores what is left and skips spaces, because a removal takes them; the RH8204 fix takes the tags alone.
- The check is exact, on the characters that meet at a removed tag, instead of refusing every `/` or `*` next to a tag, which would withhold harmless fixes.
- A change doc is written although SHARED-FIX-003 already forbids such results, because RH8204-003 required the replacement whatever the content.
- The rule page is unchanged: a withheld fix is covered by `general-notes.md`.

## Follow-up candidates

- RH8204 · Do not use placeholder elements — a fix whose result is no longer well-formed XML. Reached through the RH8204 code fix. No corpus hit. Damage: the comment text is kept, but the compiler drops the whole comment from the documentation file (CS1570). Observed with LF and CRLF, and with `csc -doc` for the results. Touches RH8204-003 and SHARED-DOC-025.

  Input:
  ```csharp
  class C
  {
      /// <remarks><placeholder xmlns:x="u"><x:b/></placeholder></remarks>
      void Run()
      {
      }
  }
  ```

  Before (`main`):
  ```csharp
  class C
  {
      /// <remarks><x:b/></remarks>
      void Run()
      {
      }
  }
  ```

  After, A (recommended): reported, no fix offered.

  After, B: unchanged from today.

  Why A: a fix should not take documentation out of the generated file. `a <placeholder>]]</placeholder>> b`, which becomes `a ]]> b`, has the same effect.
