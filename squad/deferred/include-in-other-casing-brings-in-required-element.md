# `<Include>` in another casing brings in the summary or `<param>` a rule requires

| | |
|---|---|
| Kind | rare shape |
| Component | RH8001, seen there; every rule that requires a summary or a parameter element (SHARED-DOC-005, SHARED-DOC-007, SHARED-DOC-012, SHARED-DOC-024) |

## Input

With `docs.xml` holding `<doc><filled><summary>From the file</summary></filled></doc>`:

```csharp
/// <Include file='docs.xml' path='doc/filled/*'/>
public class B { }
```

## Output today

Run with a program that compiles the input with an XML resolver for `docs.xml`: RH8001 reports nothing, and RH8205 reports the tag `Include`. The same holds for RH8031 and a summary, and for RH8032 and a `<param>` element. `scripts/apply-fix.sh` does not show this: it reads no included file, so RH8001 reports `B` there, also with `<include>` in lower case. No file of the corpus holds an `<include>` element.

## Question

SHARED-DOC-007 names `<include>` elements only, and SHARED-DOC-024 compares the name exactly, which reads as if RH8001 should report `B`.

- A (recommended): unchanged. The compiler expands the element, the reader sees the text, and RH8205 reports the casing.
- B: RH8001 on `B`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | documentation-as-bound-and-rendered | #2524 |
