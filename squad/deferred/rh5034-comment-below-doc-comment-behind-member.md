# RH5034 misses a comment between a documentation comment behind the member in front and its declaration in mode `None`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5034 |

## Input

```csharp
class C
{
    int _a; /// b
    /* n */
    int M() => 1;
}
```

## Output today

RH5034 reports `/* n */` where documentation comments are parsed (`scripts/apply-fix.sh --diagnostics-only RH5034 <fixture-dir>`, LF and CRLF). In the documentation mode `None` it reports nothing, observed with a program that ran the analyzer in that mode. SHARED-COMMENT-001 asks for one verdict in every mode; the analyzer looks for the documentation only in the declaration's leading trivia. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.


## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
