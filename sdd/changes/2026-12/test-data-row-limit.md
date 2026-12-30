# Limit the data rows of a test method

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH0001-007, RH0001-008; new spec: RH2010 (RH2010-001 to RH2010-006) |

## What

A new Design rule, **RH2010 — Test methods should not exceed the data row limit** (Design, Warning, enabled, no fix), reports a test method that carries more data rows than its limit allows.

- **Data row** (RH2010-002) — an attribute written on the method whose class is, or derives from, MSTest's `DataRowAttribute`, NUnit's `TestCaseAttribute`, or xUnit's `InlineDataAttribute`. Attributes that name a data source, such as `[DynamicData]`, are not counted (RH2010-003).
- **Limit** (RH2010-001) — `design.maximumTestMethodDataRows` in `reihitsu.json`, default 10, in every kind of project. A method is reported when it has more rows than the limit. RH0001 validates the setting like the other limits of the section (RH0001-007, RH0001-008).
- **Methods judged** (RH2010-004) — every method of a type that carries data rows, with or without `[TestMethod]` or `[Theory]`; no local function, lambda expression, operator, or accessor.
- **Diagnostic** (RH2010-005, RH2010-006) — one per method, on its name, with the number of rows, the limit, and the data source attribute of the method's test framework. The rows of both parts of a partial method are added up.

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

Before: RH0001 reports "Unknown configuration setting 'design.maximumTestMethodDataRows'.". After: the file is valid, and RH2010 reports a method with 4 data rows against the limit of 3. With the value `0`, RH0001 reports "The 'design.maximumTestMethodDataRows' setting must be a whole number from 1 to 2147483647." and the limit stays 10; a second occurrence of the setting is reported as "The 'design.maximumTestMethodDataRows' setting appears more than once.".

**3. The message names the data source of the test framework.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; before, neither method is reported:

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
```

**4. Derived attributes count, data sources do not.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; `SpecialRowAttribute` derives from `DataRowAttribute`, and before, neither method is reported:

```csharp
// after: RH2010 on `M`, 2 data rows
[TestMethod]
[DataRow(1)]
[SpecialRow(2)]
public void {|RH2010:M|}(int value)
{
}

// after: not reported, 1 data row
[TestMethod]
[DataRow(1)]
[DynamicData(nameof(Cases))]
public void N(int value)
{
}
```

**5. A method is judged without a test attribute; a local function is not.** With `{ "design": { "maximumTestMethodDataRows": 1 } }`; before, nothing is reported:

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
```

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

**7. A new rule page**, `documentation/rules/RH2010.md`, and a row for the rule in the package's README.

## Decisions

### The attribute's class decides, not its name

A data row is recognized by the class the compiler resolves the attribute to. A name check would miss an alias and a derived attribute, and would report an unrelated attribute that shares the name.

### One limit for every project

RH2008 and RH2111 tell test code from production code by the project. A data row marks a test method wherever it is declared, such as in a library of shared test base classes, so the rule needs no such distinction and has one setting.

## Alternatives considered

- **Extend RH2008 to count attributes** — rejected: RH2008 counts the lines of code of a body, and its message and its limits speak of lines; a list of cases calls for another remedy than a long body.
- **Count the cases a data source supplies** — rejected: they are known only when the source runs, and moving the cases there is a remedy the rule recommends.
- **Report each surplus row** — rejected: it repeats one finding, and the last rows are not the wrong ones.
- **Offer a code fix** — rejected: only the author knows which cases belong together.
