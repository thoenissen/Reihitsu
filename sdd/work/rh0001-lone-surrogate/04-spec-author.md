Role: spec author
Commit: d0c5908
Verdict: spec written

The follow-up amendment of `02-spec-author.md`, made on `03-skeptic.md` (*Internal choices* 1–4, *Issue goals*) and the lead's decisions 1–3 in `00-lead.md`. The prompt asked for the amendments the skeptic listed and named no fix, cause, or verdict beyond them. The open output question (an escape and a syntax error in one file) was not touched, and the change doc stays `Status: Draft`.

Every JSON escape in the spec, the change doc, and this file was written through a placeholder that Python replaced with `chr(92)`. The written bytes were checked with `rg -o` over both files: every escaped pair now appears as `\uD83D\uDE00` (or its lower- and mixed-case forms). The only raw non-BMP characters left are the two the spec explicitly describes as raw characters (`["😀\uD800"]` at column 51, and `["😀"]`).

Files:

- `sdd/specs/analyzer/RH0001.md`: RH0001-010 amended.
- `sdd/changes/2026-12/rh0001-unpaired-surrogate-escape.md`: amended, `Status: Draft`.

The rule page `documentation/rules/RH0001.md` is still left alone, for the reason in `02-spec-author.md`. No other spec needs an edit.

## Changed requirements

- RH0001-010 — An unpaired surrogate escape is invalid JSON syntax — changed (amended within this run, not yet accepted):
  - Case wording: "four hexadecimal digits, each in upper or lower case", with the mixed-case `["\uDbFf"]` (column 49) and the mixed-case pair `["\uDbFf\uDc00"]` (valid) as examples.
  - The wrong example at the old line 330 is replaced by `["\uD800\uD800\uDC00"]` → column 49 and `["\uD83D\uDE00\uD800"]` → column 61. Added: `["\uD800\u0041"]` and `["\uD800\\uDC00"]` → column 49, the other side of "directly followed".
  - Added: a raw 😀 before `\uD800` → column 51, stated in UTF-16 code units.
  - New example on backslash parity: `["\\\uD800"]` → column 51, and four backslashes followed by `uD800` → valid.
  - New example of a root value that is a string: `"\uD800"` → column 2. The wording "including the root value" now reads "including a root value that is a string".
  - New example of a valid limit before the escape: `{ "design": { "maximumMethodLines": 40 }, "Copyright": [ { "a": "\uD800" } ] }` → column 66, and RH2008 uses 60, not 40. It states why SHARED-LIMIT-001's "a problem elsewhere" rule does not apply: the file cannot be parsed (RH0001-003).
  - Valid side of each boundary: `{ "Copyright": "\uD83D\uDE00" }` (unknown section only), `["\uD83D\uDE00"]`, `["\ud83d\ude00"]`, `["\uDbFf\uDc00"]`, `["\uDBFF\uDFFF"]`, and `["\uD7FF", "\uE000"]` are valid. A raw `["😀"]` holds no escape and is valid.

Change doc:
- *What* now names all six analyzers (RH0001, RH2008, RH2009, RH2111, RH4009, RH8402) as no longer failing with AD0001 (decision 1), and says the RH8402 code fix needs no change. *Why* already named the six.
- The paired-escape examples are now `"\uD83D\uDE00"`.
- *Visible output changes* gains the root-string case and the valid-limit case, each with its before and after.

## Examples for the tests

RH0001-010, every example. The consumer seeds are the repeated-setting example and the valid-limit-before example: RH2008 uses 60 in both. Test literals must carry the backslash (`"\\uD800"` in a regular C# literal, or a raw string literal). A regular `"\uD800"` is a real lone surrogate, which UTF-8 encoding turns into U+FFFD (the skeptic's trap).

`scripts/test.sh --project architecture`: 281 of 282 passed. The only failure is the expected `EveryRequirementOfAnEnforcedSpecIsCovered`, with "RH0001-010: no test covers it (analyzer/RH0001.md:310)".

## Examples checked

The examples are configuration files, not C#, so I used the throwaway harness `/tmp/rh1harness/run.cs` (described in `02-spec-author.md`). It ran on the Release `Reihitsu.Analyzer.dll` already built at b8d4556; only Markdown has changed since. The fixtures are in `/tmp/sa04/cases.txt`, written from `chr(92)`, and `cat -A` confirmed their bytes. The change is not built, so the harness shows today's output. I computed the *after* columns with a script (`/tmp/sa04`) that scans the escapes with backslash parity and counts UTF-16 units. They match the skeptic's columns.

- `["\uD800\uD800\uDC00"]`, `["\uD83D\uDE00\uD800"]`, raw 😀 + `\uD800`, `["\uD800\u0041"]`, `["\uD800\\uDC00"]`, `["\uDbFf"]`, and `["\\\uD800"]`: today, AD0001 from all six analyzers. After: 49, 61, 51, 49, 49, 49, and 51.
- Four backslashes followed by `uD800`, `["\uD83D\uDE00"]`, `["\uDbFf\uDc00"]`, `["\uDBFF\uDFFF"]`, and `["\uD7FF", "\uE000"]`: today, no RH0001 diagnostic, and RH4009 runs. Matches "valid", unchanged.
- `{ "Copyright": "\uD83D\uDE00" }`: today, only the unknown section at 1:4. Matches, unchanged.
- `"\uD800"`: today, "root must be a JSON object" at 1:2, length 6. After: column 2.
- The valid-limit-before case: today, the unknown section at 1:44. After: column 66. "RH2008 uses 40 today, 60 after" is derived from SHARED-LIMIT-001 and RH0001-003, not run: the harness source has no method to count.
- The UTF-16 column claim: `{ "naming": { "allowedNamespaceDeclarations": ["😀", 1] } }` reports today at 1:54, which counts the raw 😀 as two units. The column of 51 for the escape case follows the same counting.
- `["\ud83d\ude00"]`: not rerun by me. The skeptic ran it on `main`: valid.

## Output questions

_None new._ The question on an escape and a syntax error in one file is still with the maintainer and was not touched.

## Internal choices

- The raw non-BMP column is stated as "UTF-16 code units", which today's output confirms. The alternative was to drop the raw-character example. I kept it because it is the one place where a column counts two units for one character.
- The valid-limit example names SHARED-LIMIT-001 inside RH0001-010 instead of editing SHARED-LIMIT-001. That spec already lists "cannot be parsed (RH0001-003)" among the default cases, so it is not wrong and needs no edit.

## Follow-up candidates

_None._

## Follow-up: batch 2 answer and acceptance

The maintainer answered batch 2 with A (`00-lead.md`, *Maintainer answers*), and the lead accepted the change doc. Changes in this commit:

- RH0001-010 gains one sentence: a file that is not valid JSON syntax MUST be reported where parsing failed (RH0001-003), whether an unpaired escape stands before or after that position. It also gains an example. `{ "Copyright": "\uD800",, }` reports at column 25, not at column 17. `{ "formatting": 1,, "Copyright": "\uD800" }` reports at column 19.
- Change doc: a new `Decisions` entry, "A syntax error comes first, wherever the escape stands", with the rejected alternative. Status is now `Accepted`.
- Checked: I wrote both inputs byte-exact (`/tmp/sa04/mixed.txt`, verified with `cat -A` and with `rg` over the spec and the change doc). I ran them with `/tmp/rh1harness/run.cs`. Today's output is invalid JSON syntax at 1:25 and 1:19, zero-length, which matches the example, because the outcome is unchanged.
