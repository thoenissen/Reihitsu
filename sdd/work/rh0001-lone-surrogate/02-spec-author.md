Role: spec author
Commit: b8d4556
Verdict: spec written

Written on the maintainer's answers 1A and 2A (`00-lead.md`, *Maintainer answers*). One output question remains (below). It does not block the tests of RH0001-010, because RH0001-010 covers only files that are otherwise valid JSON syntax.

Files:

- `sdd/changes/2026-12/rh0001-unpaired-surrogate-escape.md`: the change doc, `Status: Draft`.
- `sdd/specs/analyzer/RH0001.md`: RH0001-003 changed, RH0001-010 added.
- `sdd/specs/requirement-ids.txt`: RH0001-010 added.

The rule page `documentation/rules/RH0001.md` is left alone. It already asks for valid JSON, and this case is a corner of it, not the normal case. The specs of RH2008, RH2009, RH2111, RH4009, RH8402, and SHARED-LIMIT need no edit. They state their behavior for a file that "cannot be parsed" or "is not valid JSON (RH0001-003)", or "any problem in the configuration" (RH8402-002). RH0001-003 now names the unpaired escape, so they cover it through that reference.

## Changed requirements

- RH0001-003 — An empty or malformed file is one problem — changed: a file holding an unpaired surrogate escape (RH0001-010) is among the files that are not valid JSON.
- RH0001-010 — An unpaired surrogate escape is invalid JSON syntax — added.

## Examples for the tests

RH0001-010 (every example block). RH0001-003 through the RH0001-010 examples.

Each column in the examples is a 1-based character column on line 1, which is where the zero-length diagnostic sits. The test implementer also needs one test showing that RH2008 (or RH2009, RH2111, RH4009, RH8402) no longer fails with AD0001 and uses its default. The RH0001-010 example with `"maximumMethodLines": 40, "maximumMethodLines": "\uD800"` and RH2008's default of 60 is the seed for that test.

`scripts/test.sh --project architecture` fails exactly one test, `EveryRequirementOfAnEnforcedSpecIsCovered`, with "RH0001-010: no test covers it". This is expected until the test implementer tags a test `[Requirement("RH0001-010")]`. Everything else passed (281 of 282).

## Examples checked

`apply-fix.sh` reads only `*.cs` fixtures and RH0001 has no code fix, so I checked the configuration examples with a throwaway harness outside the repository (`/tmp/rh1harness/run.cs`). It runs the built `Reihitsu.Analyzer.dll` (`scripts/build.sh`, commit b8d4556) with the C# source `namespace A; class C { }` and each JSON as the `reihitsu.json` additional file. The change is not built, so the harness shows today's output; the *after* columns were counted from the input text, which is ASCII except `Ä`. The C# source passes `scripts/compile-fixture.sh /tmp/rh1fx`: "1 compiled, 0 with errors".

- RH0001-010, `["\uD800"]`, `{ "naming": { "x\uD800": 1 } }`, `copyrightText "// \uD800"`, `["\uDC00\uD800"]`: today AD0001 from RH0001, RH2008, RH2009, RH2111, RH4009, and RH8402 (InvalidOperationException). This confirms the crash the spec replaces. After-columns counted: 49, 17, 39, 49.
- RH0001-010, `{ "Copyright": "\uD800" }`: today "Unknown configuration section 'Copyright'." at 1:4. After: column 17.
- RH0001-010, `{ "formatting": 1, "Copyright": { "\ud800": 1 } }`: today two unknown sections, at 1:4 and 1:21. After: column 36.
- RH0001-010, `{ "design": { "maximumMethodLines": "\uD800" } }`: today the whole-number problem at 1:38. After: column 38.
- RH0001-010, the repeated `maximumMethodLines` with `"\uD800"`: today the repeated setting at 1:42. After: column 64.
- RH0001-010, `[ "\uD800" ]`: today "The configuration root must be a JSON object." at 1:1. After: column 4.
- RH0001-010, `{ "Copyright": "😀" }` and `{ "Copyright": "\\uD800" }`: today only the unknown section at 1:4, which matches the spec, unchanged. `["😀"]` and `["😀"]`: no RH0001 diagnostic, which matches "is valid".
- RH0001-010, `["A\uD800B"]` → 50, `["Ä\uD800"]` → 50 (a character position), `["\uD800𐀀"]` → 49, `["😀\uD800"]` → 61: counted only, not run. They crash today, like the first line above.

## Output questions

**1 · RH0001 · Configuration file must be valid — an unpaired surrogate escape and a syntax error in the same file**

Input, `reihitsu.json` (the escape comes before the syntax error):

```json
{ "Copyright": "\uD800",, }
```

and the reverse order:

```json
{ "formatting": 1,, "Copyright": "\uD800" }
```

with any source file:

```csharp
namespace A;

class C
{
}
```

Before (`main`): "The configuration file contains invalid JSON syntax." at the syntax error in both files: line 1, column 25 (the second `,`) in the first, and column 19 in the second. No crash, because RH0001 does not read the unknown section's value.

After, A (recommended): unchanged. A file with a syntax error is reported at the syntax error, whether an unpaired escape stands before it or after it: column 25 and column 19.

After, B: the diagnostic sits at whichever comes first in the file. The first file is reported at column 17, the `\` of `\uD800`, and the second at column 19, the syntax error.

Why A: it is today's output, and the file gets one diagnostic either way. Showing the user the syntax error first leaves the escape for the next round, as for any second problem in a file that cannot be parsed.

Until this is answered, the spec decides neither reading. RH0001-010 applies only to a file that is otherwise valid JSON syntax, and RH0001-003 gives no example of the mixed case. The answer adds one sentence and an example to RH0001-010 and a `Decisions` entry to the change doc.

## Internal choices

- The new behavior is one new requirement, RH0001-010, plus a reference to it in RH0001-003. The alternative was to fold it into RH0001-003. Keeping it separate gives the tests one ID to tag, and the dependent specs still reach it through RH0001-003.
- The definition of a pair is a high-surrogate escape directly followed by a low-surrogate escape. A literal (unescaped) surrogate character is not covered: the file reaches the analyzer as decoded text, and encoding it to UTF-8 replaces an unpaired surrogate with U+FFFD, so no crash or problem arises from it. A raw non-BMP character such as 😀 is not an escape and is valid.

## Follow-up candidates

_None._
