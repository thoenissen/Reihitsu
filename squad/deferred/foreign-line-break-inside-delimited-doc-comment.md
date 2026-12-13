# A foreign line break inside a `/** */` documentation comment is not reported under `DocumentationMode.None`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5604 analyzer (`RH5604CodeMustNotContainMixedLineEndingsAnalyzer`, plain `RegisterSyntaxTreeAction`), RH5604-001 |

## Input

The file uses LF everywhere except the one CRLF marked `⟨CRLF⟩`:

```csharp
class C
{
    /**
     * <para⟨CRLF⟩     * foo="a">x</para>
     */
    int A;
}
```

## Output today

Under `DocumentationMode.Parse` and `Diagnose` the line break is structured `EndOfLineTrivia` and RH5604 reports it:

```text
Input.cs(4,1): warning RH5604: Code must not contain mixed line endings
```

Under `DocumentationMode.None` the line break is part of the comment's text and RH5604 reports nothing. A `///` line's line breaks stay `EndOfLineTrivia` under every mode. Whole-document formatting parses with `Parse` and rewrites the line break to LF.

Observed on `main` at `e2e198d0` with a scratch program that ran the RH5604 analyzer on the parsed text under each mode (`scripts/apply-fix.sh` normalizes every fixture to one line ending and parses with `Parse`, so it cannot hold this input), and with `scripts/format.sh --dry-run Input.cs`.

Reachability: a command-line build of a project without `GenerateDocumentationFile` parses with `DocumentationMode.None` (the reason the .NET IDE0005 check asks for that property in builds), so the analyzer meets this input there; the IDE parses documentation. Not confirmed in a real build.

## Question

**1 · RH5604 · Code must not contain mixed line endings - a foreign line break inside a `/** */` documentation comment in a build without documentation output**

Input: as above, in a build without `GenerateDocumentationFile`.

Before (`main`): not reported in that build; reported in the IDE and in a build with documentation output.

After, A (recommended): reported in every build, as it is for `///`.

After, B: unchanged from *Before*; in such a build the comment's line break is comment text.

Why A: the formatter rewrites this line break in every build, and the IDE already reports it, so a build should not disagree with both.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-20 | issue #1895 | #1894 |
