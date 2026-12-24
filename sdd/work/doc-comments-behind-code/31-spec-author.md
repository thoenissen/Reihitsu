Role: spec author
Commit: merge of 62a9563 (origin/main) into ae2b937, committed together with this file
Verdict: spec written

The task text carried no intended fix. It gave the resolution of the conflict, which was checked against both sides.

## thoenissen/Reihitsu#962, thoenissen/Reihitsu#1533, thoenissen/Reihitsu#2111

### Changed requirements

_None._ Only the header table of `sdd/specs/formatter/pipeline.md` conflicted: `Code owners` is main's row (`RootConstructs`, `RootConstructsExtensions`), and `Uses` is the run's row, which is main's plus `FMT-USING-006`.

### Checked

- **Names.** Main renames two types, `RootConstruct` and `RootConstructExtensions`; neither old name is left in `sdd/specs/`, `sdd/changes/`, `sdd/formatter-architecture.md`, or `documentation/`. The property `FormattingContext.RootConstruct` keeps its name. No spec names a method whose declaration main removed and that `src` no longer holds.
- **`static-constructor-private-group.md`** (SHARED-DOC-002, RH8017-001, RH8018-001): decides which rule asks for the documentation of a static constructor. The run decides where a documentation comment stands and changes none of these requirements. No contradiction.
- **`rh5308-parenthesized-nested-conditional.md`** (RH5308-001 to RH5308-005, RH5308-008; RH5308-007 retired): the formatter's output does not change. The fix still takes its layout from the formatter and is withheld for any comment behind `?` or `:` (FMT-UNSUP-008), whatever its kind, which agrees with FMT-DOC-014. The run's texts do not use RH5308-007. No contradiction.

This was a reading of the texts; no example was run, and nothing was built or tested.

### Examples for the tests

_None._

### Examples checked

_None._ No example changed.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._
