Role: spec author
Commit: a3a1262
Verdict: spec written

A clarification was needed. SHARED-DOC-017 said that an empty element "ends where it is written, so removing it touches nothing else", and RH8204-003 said that an empty element "is removed". Both are untrue for an element whose `/>` is not written, where SHARED-FIX-003 forbids the fix. No change doc: the new requirement only applies SHARED-FIX-003 to this input.

## Changed requirements

- SHARED-DOC-029 — An element whose closing `>` is not written is not removed or unwrapped — added
- SHARED-DOC-017 — clarified: an empty element ends at its written `/>`; points to SHARED-DOC-029. What counts as an end tag of its own is unchanged, so RH8205, RH8309, and FMT-DOC-013 are not affected.
- SHARED-DOC-018 — clarified: names SHARED-DOC-029 as a reason the fix is withheld
- RH8204-003 — clarified: covers elements whose closing `/>` or `>` is written
- RH8202-003, RH8107-006 — clarified: SHARED-DOC-029 withholds the fix as well
- RH8202-004, RH8107-007 — clarified: a closed inner element keeps its fix only when the `>` of its end tag is written

Rule pages are unchanged: a withheld fix does not change them.

## Examples for the tests

SHARED-DOC-029 (all six examples).

## What the code does today

`scripts/apply-fix.sh`, LF and CRLF, on 20 shapes for each of the three rules, inside a multi-line `<summary>`. Results are the same for all three apart from the content RH8204 keeps. `T` is the rule's tag:

| Input | Today |
|---|---|
| `<T / the file` and `<T the file` with text on the next line, and the first also on one line; `<T x="1" the file` on one line | fix offered; text up to the next `<` is dropped |
| `<T the file</T>` | fix offered; the text is dropped and `</T>` stays |
| `<T>text</T the file`, and `<T>text</T` with text on the next line | fix offered; the text behind the end tag is dropped |
| `<T x="1 the file` (quote not closed) | fix offered; the rest of the comment is dropped and the declaration's line is joined to the comment; status `invalid-result` |
| `<T /`, `<T`, with nothing or another tag behind | fix offered; only the tag is removed |
| `<T/> the file`, and `/>` on the next line | fix offered; the text stays |
| `<T / > the file` | no fix offered (no end tag of its own) |
| `<T / the file>text</T>`, `<T the file/>`, `<T>text</T the file>` | fix offered; the words between `<` and `>` go with the tag |

`/** */` comments, RH8204 only: `<placeholder / the file` and `<placeholder>a</placeholder the file` drop the text too.

In the syntax tree, the closing token (`SlashGreaterThanToken` of the empty element, `GreaterThanToken` of the end tag) is missing in exactly the first five rows and written in the last three (RH8204 fixtures).

## Examples checked

All inputs and the one output of SHARED-DOC-029: `scripts/compile-fixture.sh`, 7 of 7 compile. `scripts/apply-fix.sh --diagnostics-only`: every reported span matches the example, LF and CRLF.

- The five examples with no fix offered are not met by today's code.
- Last example (RH8204): today's fix gives the shown output except for the last element, `<placeholder / text`, which it removes and the example keeps.

`scripts/test.sh --project architecture`: 367 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test is tagged SHARED-DOC-029 yet.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix where text is lost. For the shapes that lose nothing, withholding is for a rare input class (`squad/maintainer.md`, *What reaches the maintainer*).

## Internal choices

- The requirement is keyed on the missing closing token alone, so the fix is also withheld for `<T /` with nothing behind it, where today's fix loses nothing. This is wider than the issue's "would take text with it". Alternative: withhold only when text is taken along, which needs a check of what the tag holds.
- The `>` of an end tag is included, although the issue names only the empty-element tag: same cause, same loss, same three fixes. Alternative: a follow-up.
- A requirement of its own instead of a wider SHARED-DOC-017, because RH8205, RH8309, and FMT-DOC-013 use that definition.
- Words inside a tag whose `>` is written (`<T the file/>`) are not covered: the author wrote them inside the tag, which the fix removes.

## Follow-up candidates

- **RH8309 can put a declaration into a comment.** Reached through the RH8309 code fix. Damages user code: the result does not compile (`invalid-result`, LF and CRLF). It touches SHARED-FIX-003.

  ```csharp
  class C
  {
      /// <returns>R</returns>
      /// <summary x="1 the text
      int Run()
      {
          return 1;
      }
  }
  ```

  Today's fix gives

  ```csharp
  class C
  {
      /// <summary x="1 the text

      /// <returns>R</returns>    int Run()
      {
          return 1;
      }
  }
  ```

  Expected: reported, and no code fix offered. With a missing `>` but no open quote (`<summary / the file`, `<returns>R</returns`), the RH8309 fix moved the text together with its element and lost nothing in the four shapes run. Corpus: no hit in `src/`, where no `///` line leaves a tag open at its end; `thoenissen/Scruffy` was not searched.
