Role: spec author
Commit: eedfb8b
Verdict: spec written (repair round 1; wording only, no output changes)

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH2009, *Non-goals*, recursion through more than one member — clarified (finding 1): a member scores only by a call by its own name in its own scored part, not by a call through which another member reaches it again
- RH2009-003 — clarified: the lead-in of the `Fib` example repeated the old rule ("a method that calls itself", "another member that calls it back"); it now names calls by the own name
- PLAY-022, *Which code is generated* — clarified (finding 2): the page also knows the base types that the keyword types and the attribute need, `System.Attribute` and `System.ValueType`
- Change doc, section 5, the lead-in on the `partial` member — clarified: it said that every two spellings of a .NET type go unmatched, which is wrong for the types the page knows (`System.Int32` and `int`); it now has PLAY-022's condition

Checked and left: the `Why` of RH2009-003 ("a member that calls itself has to be read …" gives the reason, and the next sentence says that the own name is only its sign); RH2009-005 and RH2009-007; PLAY-018 and PLAY-021; the retired PLAY-023; the rule page; *Recursion* and the introduction of `documentation/cognitive-complexity.md`. None states either sentence.

## Examples for the tests

None new; no code block changed.

## Examples checked

- Change doc, `System.Int32` and `int`: not run here; read from `KnownTypes` in `PlaygroundComplexityCounter` and the existing test `TypesWithAKeywordAreKnown`. `List<int>` is the block that stands there already.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- PLAY-022 names the two base types instead of saying "and their base types": the attribute's and the keyword types' only ones without a keyword, so the sentence is complete. Alternative: leave them unnamed.

## Follow-up candidates

_None._
