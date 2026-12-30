# Limit the data rows of a test method

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-007, RH0001-008; new spec: RH2010 (RH2010-001 to RH2010-006) |

## What

A new Design rule, **RH2010 — Test methods should not exceed the data row limit** (Design, Warning, enabled, no fix), reports a test method that carries more data rows than its limit allows.

- **Data row** (RH2010-002) — an attribute that applies to the method and whose class is, or derives from, MSTest's `DataRowAttribute`, NUnit's `TestCaseAttribute`, or xUnit's `InlineDataAttribute`. Attributes that name a data source, such as `[DynamicData]`, are not counted (RH2010-003).
- **Limit** (RH2010-001) — `design.maximumTestMethodDataRows` in `reihitsu.json`, default 10, in every kind of project. A method is reported when it has more rows than the limit. RH0001 validates the setting like the other limits of the section (RH0001-007, RH0001-008).
- **Methods judged** (RH2010-004) — every method of a type that carries data rows, with or without `[TestMethod]` or `[Theory]`, and nothing but a method declaration.
- **Diagnostic** (RH2010-005, RH2010-006) — one per method, on its name, with the number of rows, the limit, and the data source attribute of the method's test framework; when rows of several frameworks meet, the first row decides. The rows of both parts of a partial method are added up, and those of the part without a body come first.

This repository's own code is not held to the rule in this change: the self-hosting scan exempts RH2010, and `.editorconfig` sets its severity to `none`. Bringing the repository's tests within the limit is a follow-up.

## Why

A long list of rows hides which cases are covered, which are missing, and which are duplicates, and it collects unrelated behaviors in one test method. No rule covers this: RH2008 counts the lines of a method's body, not its attributes.

The rule offers two ways out, splitting the method and moving the cases into a data source. Which one fits, and how the cases divide, is a design decision, so there is no code fix.

## Visible output changes

The attributes in the examples are MSTest's unless a `using` directive says otherwise.

**1. A new diagnostic on a test method with more than 10 data rows.** Without a `reihitsu.json`:

```csharp
// before: not reported
// after: RH2010 on `M`, "This test method has 11 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData]."
[TestMethod]
[DataRow(1)]
[DataRow(2)]
[DataRow(3)]
[DataRow(4)]
[DataRow(5)]
[DataRow(6)]
[DataRow(7)]
[DataRow(8)]
[DataRow(9)]
[DataRow(10)]
[DataRow(11)]
public void {|RH2010:M|}(int value)
{
}
```

The same method with 10 data rows is not reported, before and after.

**2. A new setting, `design.maximumTestMethodDataRows`.**

```json
{ "design": { "maximumTestMethodDataRows": 3 } }
```

Before: RH0001 reports "The reihitsu.json configuration is invalid: Unknown configuration setting 'design.maximumTestMethodDataRows'.". After: the file is valid, and RH2010 reports a method with 4 data rows against the limit of 3. With the value `0`, RH0001 reports "The reihitsu.json configuration is invalid: The 'design.maximumTestMethodDataRows' setting must be a whole number from 1 to 2147483647." and the limit stays 10; a second occurrence of the setting is reported as "The reihitsu.json configuration is invalid: The 'design.maximumTestMethodDataRows' setting appears more than once.".

`reihitsu-format` checks the configuration file by the same rules, so it accepts the setting too. With the file above as `/work/src/reihitsu.json` and `/work/src/A.cs` formatted:

```shell
reihitsu-format --check src/
```

Before, on standard error, with exit code 2 and no file checked:

```text
Error: /work/src/reihitsu.json: Unknown configuration setting 'design.maximumTestMethodDataRows'.
```

After, on standard output, with exit code 0:

```text
0 of 1 file(s) need formatting.
```

An invalid value or a second occurrence of the setting stops the run with exit code 2 and the matching text above, without its prefix "The reihitsu.json configuration is invalid: ". The setting changes nothing about how a file is formatted.

**3. The message names the data source of the test framework.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; before, no method is reported:

```csharp
// after: "This test method has 2 data rows, which exceeds the limit of 1. Split the test method, or supply its cases with [TestCaseSource]."
[NUnit.Framework.TestCase(1)]
[NUnit.Framework.TestCase(2)]
public void {|RH2010:M|}(int value)
{
}

// after: "This test method has 2 data rows, which exceeds the limit of 1. Split the test method, or supply its cases with [MemberData]."
[Xunit.Theory]
[Xunit.InlineData(1)]
[Xunit.InlineData(2)]
public void {|RH2010:N|}(int value)
{
}

// after: "This test method has 2 data rows, which exceeds the limit of 1. Split the test method, or supply its cases with [TestCaseSource].", because the first row is NUnit's
[NUnit.Framework.TestCase(1)]
[Xunit.InlineData(2)]
public void {|RH2010:Mixed|}(int value)
{
}

// after: "This test method has 2 data rows, which exceeds the limit of 1. Split the test method, or supply its cases with [TestCaseSource].", because the row of the part without a body comes first
[Xunit.InlineData(2)]
public partial void Parts(int value)
{
}

[NUnit.Framework.TestCase(1)]
public partial void {|RH2010:Parts|}(int value);
```

**4. Derived attributes and ignored rows count; data sources and other frameworks do not.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; `SpecialRowAttribute` derives from `DataRowAttribute`, `Arguments` is TUnit's attribute, and before, no method is reported:

```csharp
// after: RH2010 on `M`, 2 data rows
[TestMethod]
[DataRow(1)]
[SpecialRow(2)]
public void {|RH2010:M|}(int value)
{
}

// after: RH2010 on `Ignored`, 2 data rows
[TestMethod]
[DataRow(1)]
[DataRow(2, IgnoreMessage = "Not supported yet")]
public void {|RH2010:Ignored|}(int value)
{
}

// after: RH2010 on `Generic`, 2 data rows
[NUnit.Framework.TestCase(1)]
[NUnit.Framework.TestCase<int>(2)]
public void {|RH2010:Generic|}(int value)
{
}

// after: not reported, 1 data row
[TestMethod]
[DataRow(1)]
[DynamicData(nameof(Cases))]
public void N(int value)
{
}

// after: not reported, no data row
[TUnit.Core.Test]
[TUnit.Core.Arguments(1)]
[TUnit.Core.Arguments(2)]
public void Other(int value)
{
}
```

**5. A method is judged without a test attribute; anything that is not a method declaration is not.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; before, nothing is reported:

```csharp
// after: RH2010 on `M`, not on `Local`
[DataRow(1)]
[DataRow(2)]
public void {|RH2010:M|}(int value)
{
    [DataRow(1)]
    [DataRow(2)]
    static void Local(int input)
    {
    }

    Local(value);
}

// after: not reported
[DataRow(1)]
[DataRow(2)]
public static C operator +(C left, C right) => left;
```

The same holds for a lambda expression, an accessor, a finalizer, and every other declaration that is not a method declaration.

**6. The parts of a partial method count together.** With `{ "design": { "maximumTestMethodDataRows": 2 } }`; before, nothing is reported:

```csharp
// after: RH2010 on the defining part, 3 data rows
[TestMethod]
[DataRow(1)]
[DataRow(2)]
public partial void {|RH2010:M|}(int value);

[DataRow(3)]
public partial void M(int value)
{
}
```

**7. The rows of an overridden method do not count for the method that overrides it.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; the same holds for MSTest and NUnit:

```csharp
// before and after: neither method is reported, 1 data row each
public class B
{
    [Xunit.Theory]
    [Xunit.InlineData(1)]
    public virtual void M(int value)
    {
    }
}

public class C : B
{
    [Xunit.InlineData(2)]
    public override void M(int value)
    {
    }
}
```

**8. Every kind of project is judged by the same limit.** Every example above gives the same diagnostics in a test project and in a project that is not one.

**9. A new rule page**, `documentation/rules/RH2010.md`, and a row for the rule in the package's README.

## Decisions

### The rule's basics

The maintainer decided the rule's title, "Test methods should not exceed the data row limit", its severity Warning, that it is enabled by default and has no code fix, that a method gets one diagnostic on its name, and that the rule gets a rule page and a row in the package's README. All of it follows RH2008 and RH2009.

### Default limit of 10

The maintainer decided the default of 10, after seeing real tests with 10, 15, and 20 rows: a list within the limit should be easy to survey. A default of 15 or 20 would report fewer methods in existing code — of the 5,348 methods with data rows in this repository's tests, 287 have more than 10, 110 more than 15, and 56 more than 20 — but the default need not fit this repository right away.

### The setting is `maximumTestMethodDataRows`

The maintainer decided the name. It reads like the existing `maximumTestMethodLines` and says what the rows belong to. The maintainer was shown, as a consequence of the setting, that `reihitsu-format` accepts it instead of stopping.

### The message names the data source of the method's framework

The maintainer decided that the message names `[DynamicData]`, `[TestCaseSource]`, or `[MemberData]`, by the framework of the method's data rows, and that the first data row decides when a method carries rows of several frameworks. `[DynamicData]` does not exist in NUnit or xUnit, so naming it there would send the user to an attribute they cannot use.

For a partial method with rows of two frameworks on its two parts, the maintainer decided that the first data row is the first one of the part without a body, wherever the parts stand. That part is the method's declaration, and the text stays the same when a part moves.

### What counts, and where

The maintainer decided each of these points as recommended, for the reason that every row a reader has to survey in the attribute list of a method counts, wherever the method stands, for the three frameworks the issue names:

- An attribute of a project's own that derives from one of the three classes counts.
- A row that is ignored, such as with `IgnoreMessage`, counts.
- A method that carries data rows but no test attribute is judged.
- The data rows of both parts of a partial method are added up, and the method is reported once.
- The rule judges every kind of project.
- The rows of an overridden method do not count for the method that overrides it, also in xUnit, whose attribute is declared as inherited.
- TUnit's `[Arguments]` does not count.

With them stand three points the maintainer was shown as given: an attribute that names a data source never counts, NUnit's generic `[TestCase<T>]` counts, and rows on anything but a method declaration are ignored.

### This repository's own violations are a follow-up

The maintainer decided that RH2010 is exempted for this repository's own code in this change, in the self-hosting scan and in `.editorconfig`. A follow-up issue brings the test methods within the limit and removes the exemption. A higher limit of the repository's own was no option: the root `reihitsu.json` sets limits only below the shipped defaults ([This repository judges its own code by the line-count rules](../2026-11/enable-line-count-rules.md)). Nothing a user of the package sees changes by this.

### The attribute's class decides, not its name

A data row is recognized by the class the compiler resolves the attribute to. A name check would miss an alias and a derived attribute, and would report an unrelated attribute that shares the name.

### One limit for every project

RH2008 and RH2111 tell test code from production code by the project. A data row marks a test method wherever it is declared, such as in a library of shared test base classes, so the rule needs no such distinction and has one setting.

## Alternatives considered

- **A default of 15 or 20** — rejected by the maintainer: a list within the limit should be easy to survey.
- **The name `maximumDataRows`** — rejected by the maintainer.
- **`[DynamicData]` in the message for every framework**, as the issue proposed, **or a message without an attribute** — rejected by the maintainer.
- **The first data row in the text of a partial method decides**, whichever part it stands on — rejected by the maintainer.
- **Bringing this repository's tests within the limit in this change** — rejected by the maintainer in favor of the exemption and a follow-up.
- **Extend RH2008 to count attributes** — rejected: RH2008 counts the lines of code of a body, and its message and its limits speak of lines; a list of cases calls for another remedy than a long body.
- **Count the cases a data source supplies** — rejected: they are known only when the source runs, and moving the cases there is a remedy the rule recommends.
- **Report each surplus row** — rejected: it repeats one finding, and the last rows are not the wrong ones.
- **Offer a code fix** — rejected: only the author knows which cases belong together.
