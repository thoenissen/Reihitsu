# Four parameter documentation rules each keep their own copy of the `name` matching of SHARED-DOC-012

| | |
|---|---|
| Kind | cleanup |
| Component | RH8032, RH8033, RH8101, RH8108 (SHARED-DOC-012 has no shared code owner) |

## Input

Each analyzer builds the set of documented names from `XmlDocumentationExpander.GetExpandedElements(expandedDocumentation, "param"|"typeparam")`, keeps the non-blank `name` attribute values in an ordinal `ImmutableHashSet`, and reports every parameter whose `Identifier.ValueText` is not in it:

- `src/Reihitsu.Analyzer/Rules/Documentation/RH8032ExtensionDeclarationParametersMustBeDocumentedAnalyzer.cs` (`param`; also skips a receiver parameter without a name)
- `src/Reihitsu.Analyzer/Rules/Documentation/RH8033ExtensionDeclarationTypeParametersMustBeDocumentedAnalyzer.cs` (`typeparam`)
- `src/Reihitsu.Analyzer/Rules/Documentation/RH8101ElementParametersMustBeDocumentedAnalyzer.cs` (`param`)
- `src/Reihitsu.Analyzer/Rules/Documentation/RH8108GenericTypeParametersMustBeDocumentedAnalyzer.cs` (`typeparam`)

One shared helper would be the code owner of SHARED-DOC-012. The differences to RH8102/RH8109 for `name` values outside SHARED-DOC-012's coverage are tracked in #1153, not here.

## Output today

The four copies agree: the matching expression is the same in all four files, checked by reading them side by side on `main` at `e2e198d0`. The RH8032 receiver filter is outside the matching.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-10-19 | issue #1132 | #1101 |
