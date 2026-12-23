Role: spec author
Commit: 9373353 (the branch before this amendment)
Verdict: spec written

An amendment of the draft in `02-spec-author.md`, for `03-skeptic.md`, findings 1 and 2 (`00-lead.md`, *Decisions taken*, rows 3, 4, and 6). It changes no visible output and no example; everything else in `02-spec-author.md` still holds.

## thoenissen/Reihitsu#1349

Nothing to do: neither finding concerns indexers as such. The status of the shared change doc is under *Whole run*.

## thoenissen/Reihitsu#1710

### Changed requirements

- RH8306-001 — The summary of a property or indexer is checked — clarified: the last sentence of its second paragraph no longer says that the type is the same for both parts, only that whether it is `bool` or `bool?` is, because parts that differ in it do not compile.
- SHARED-DIAG-004 — A partial declaration is one declaration — clarified: the second paragraph says that the rules it names are examples, not a complete list.

### Examples for the tests

Unchanged; see `02-spec-author.md`.

### Examples checked

No example changed. The new sentence of RH8306-001 was checked with `scripts/compile-fixture.sh` on a partial property and a partial indexer, defining type / implementing type:

- `bool` / `int`, `bool` / `bool?`, `bool?` / `bool`, `bool` / `dynamic`, `object` / `bool`: CS9255 for both members.
- `dynamic` / `object`, `bool` / `bool`, `bool?` / `System.Nullable<bool>`: compile.

### Output questions

_None._

### Internal choices

- SHARED-DIAG-004: one sentence covers every rule the paragraph names, instead of "such as" in front of the three documentation rules only, because RH7104 to RH7106 can be misread in the same way.

### Follow-up candidates

_None._

## Whole run

- Change doc `sdd/changes/2026-12/rh8306-indexers-partial-parts.md`: `Status: Accepted`; every listed visible change has a maintainer answer (1A, 2A, 3A). It did not repeat the statement about the type. In *Why*, RH8201 and RH8203 are now named as examples of the rules that judge each part.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
