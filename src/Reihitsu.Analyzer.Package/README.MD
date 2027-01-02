# Reihitsu.Analyzer

> 麗筆 (reihitsu, [ɾeːçitsɯ]) — beautiful brushwork

A Roslyn-based C# analyzer package that enforces coding rules across multiple categories: Analyzer, Performance, Design, Clarity, Naming, Layout, Spacing, Organization, and Documentation.

## Installation

```shell
dotnet add package Reihitsu.Analyzer
```

## Maximum line length

The Reihitsu formatter (`reihitsu-format`) wraps lines that are longer than the maximum line length, 150 characters by default. Set another length in the `formatting` section of the project's `reihitsu.json`:

```json
{
  "formatting": {
    "maximumLineLength": 120
  }
}
```

`reihitsu-format` takes the length from the nearest `reihitsu.json` in a file's directory or above it. The value is a whole number of `1` or more; [RH0001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH0001.md) reports an invalid one. No rule reports a long line, and the code fixes do not read the setting and never wrap a line because of its length.

## Rules

Behavior that applies to every rule — comments and preprocessor directives, generated code, and turning a rule off — is described in the [general notes](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/general-notes.md).

The **Formatter** column indicates whether running the Reihitsu formatter can automatically correct the rule without relying on an analyzer code fix.

| ID| Description| Analyzer| Code Fix| Formatter|
|--------|-----------------------------------------------------------------------|:--------:|:--------:|:--------:|
|| **Analyzer**||||
| [RH0001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH0001.md)| reihitsu.json configuration must be valid.| ✔| ❌| ❌|
| [RH0002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH0002.md)| Documentation rules are not active for this project.| ✔| ❌| ❌|
|| **Performance**||||
| [RH1001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH1001.md)| Types used as dictionary keys or in hash sets must implement equality members.| ✔| ❌| ❌|
| [RH1002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH1002.md)| Types used for equality comparison must implement equality members.| ✔| ❌| ❌|
| [RH1003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH1003.md)| Use string interpolation instead of string concatenation.| ✔| ❌| ❌|
|| **Design**||||
| [RH2001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2001.md)| Private auto-implemented properties should not be used.| ✔| ✔| ❌|
| [RH2002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2002.md)| Async void methods should not be used.| ✔| ❌| ❌|
| [RH2003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2003.md)| NotImplementedException should not be used.| ✔| ❌| ❌|
| [RH2004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2004.md)| Access modifier must be declared.| ✔| ✔| ❌|
| [RH2005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2005.md)| Fields must be private.| ✔| ✔| ❌|
| [RH2006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2006.md)| Debug.Assert must provide message text.| ✔| ❌| ❌|
| [RH2007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2007.md)| Debug.Fail must provide message text.| ✔| ❌| ❌|
| [RH2008](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2008.md)| Methods should not exceed the line limit.| ✔| ❌| ❌|
| [RH2009](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2009.md)| Methods should not exceed the complexity limit.| ✔| ❌| ❌|
| [RH2010](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2010.md)| Test methods should not exceed the data row limit.| ✔| ❌| ❌|
| [RH2011](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2011.md)| Tests should not use the system's temporary directory.| ✔| ❌| ❌|
| [RH2101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2101.md)| Nested classes should not be used.| ✔| ❌| ❌|
| [RH2102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2102.md)| Classes should not use parameterized primary constructors.| ✔| ❌| ❌|
| [RH2103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2103.md)| Structs should not use parameterized primary constructors.| ✔| ❌| ❌|
| [RH2104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2104.md)| Nested structs should not be used.| ✔| ❌| ❌|
| [RH2105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2105.md)| Nested interfaces should not be used.| ✔| ❌| ❌|
| [RH2106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2106.md)| Nested records should not be used.| ✔| ❌| ❌|
| [RH2107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2107.md)| Nested enums should not be used.| ✔| ❌| ❌|
| [RH2108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2108.md)| Nested delegates should not be used.| ✔| ❌| ❌|
| [RH2109](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2109.md)| Razor @code and @functions blocks should not be used.| ✔| ❌| ❌|
| [RH2110](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2110.md)| Nested unions should not be used.| ✔| ❌| ❌|
| [RH2111](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2111.md)| Types should not exceed the line limit.| ✔| ❌| ❌|
| [RH2112](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH2112.md)| Types with extension blocks should only expose extensions.| ✔| ❌| ❌|
|| **Clarity**||||
| [RH3001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3001.md)| Not operator should not be used.| ✔| ✔| ❌|
| [RH3002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3002.md)| Statement must not use unnecessary parentheses.| ✔| ✔| ❌|
| [RH3003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3003.md)| Use `string.Empty` for empty strings.| ✔| ✔| ❌|
| [RH3004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3004.md)| Use lambda syntax.| ✔| ✔| ❌|
| [RH3005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3005.md)| Use readable conditions.| ✔| ✔| ❌|
| [RH3006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3006.md)| Conditional expressions must declare precedence.| ✔| ✔| ❌|
| [RH3007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3007.md)| Do not use query syntax.| ✔| ❌| ❌|
| [RH3101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3101.md)| Do not prefix calls with `base.` unless a local implementation exists.| ✔| ✔| ❌|
| [RH3102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3102.md)| Code must not contain empty statements.| ✔| ✔| ❌|
| [RH3103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3103.md)| Use shorthand for nullable types.| ✔| ✔| ❌|
| [RH3104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3104.md)| Do not use default value type constructor.| ✔| ✔| ❌|
| [RH3105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3105.md)| Do not prefix local members with `this.`.| ✔| ✔| ❌|
| [RH3106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3106.md)| Unnecessary delegate parentheses should be removed.| ✔| ✔| ❌|
| [RH3107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3107.md)| Unnecessary attribute constructor parentheses should be removed.| ✔| ✔| ❌|
| [RH3108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3108.md)| Declarations must not have a semicolon behind their closing brace.| ✔| ✔| ✔|
| [RH3201](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3201.md)| Comments must contain text.| ✔| ✔| ❌|
| [RH3202](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3202.md)| Expression style methods should not be used.| ✔| ✔| ✔|
| [RH3203](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3203.md)| Expression style constructors should not be used.| ✔| ✔| ✔|
| [RH3204](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3204.md)| Interpolated strings without interpolation should not use the dollar marker.| ✔| ✔| ❌|
| [RH3205](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3205.md)| Expression style operators should not be used.| ✔| ✔| ✔|
| [RH3206](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3206.md)| Expression style conversion operators should not be used.| ✔| ✔| ✔|
| [RH3207](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3207.md)| Expression style finalizers should not be used.| ✔| ✔| ✔|
| [RH3208](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3208.md)| Expression style local functions should not be used.| ✔| ✔| ✔|
| [RH3209](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3209.md)| Get-only properties should use an expression body.| ✔| ✔| ✔|
| [RH3210](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH3210.md)| Get-only indexers should use an expression body.| ✔| ✔| ✔|
|| **Naming**||||
| [RH4001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4001.md)| The name of the type should match the filename.| ✔| ✔| ❌|
| [RH4002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4002.md)| Class names should be in PascalCase.| ✔| ✔| ❌|
| [RH4003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4003.md)| Struct names should be in PascalCase.| ✔| ✔| ❌|
| [RH4004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4004.md)| Enum names should be in PascalCase.| ✔| ✔| ❌|
| [RH4005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4005.md)| Interface names should use the I prefix and PascalCase.| ✔| ✔| ❌|
| [RH4006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4006.md)| Delegate names should be in PascalCase.| ✔| ✔| ❌|
| [RH4007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4007.md)| File scoped namespace declarations should be in PascalCase.| ✔| ❌| ❌|
| [RH4008](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4008.md)| Namespace declarations should be in PascalCase.| ✔| ❌| ❌|
| [RH4009](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4009.md)| The given namespace is not allowed.| ✔| ❌| ❌|
| [RH4010](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4010.md)| Record names should be in PascalCase.| ✔| ✔| ❌|
| [RH4011](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4011.md)| Record struct names should be in PascalCase.| ✔| ✔| ❌|
| [RH4012](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4012.md)| Union names should be in PascalCase.| ✔| ✔| ❌|
| [RH4101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4101.md)| Enum member names should be in PascalCase.| ✔| ✔| ❌|
| [RH4102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4102.md)| Event names should be in PascalCase.| ✔| ✔| ❌|
| [RH4103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4103.md)| Method names should be in PascalCase.| ✔| ✔| ❌|
| [RH4104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4104.md)| Local function names should be in PascalCase.| ✔| ✔| ❌|
| [RH4105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4105.md)| Parameter and query range variable names should be in camelCase.| ✔| ✔| ❌|
| [RH4106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4106.md)| Private field names should be in _camelCase.| ✔| ✔| ❌|
| [RH4107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4107.md)| Protected field names should be in _camelCase.| ✔| ✔| ❌|
| [RH4108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4108.md)| Internal field names should be in PascalCase.| ✔| ✔| ❌|
| [RH4109](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4109.md)| Public field names should be in PascalCase.| ✔| ✔| ❌|
| [RH4110](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4110.md)| Const field names should be in PascalCase.| ✔| ✔| ❌|
| [RH4111](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4111.md)| Private property names should be in PascalCase.| ✔| ✔| ❌|
| [RH4112](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4112.md)| Protected property names should be in PascalCase.| ✔| ✔| ❌|
| [RH4113](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4113.md)| Internal property names should be in PascalCase.| ✔| ✔| ❌|
| [RH4114](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4114.md)| Public property names should be in PascalCase.| ✔| ✔| ❌|
| [RH4115](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4115.md)| Local variable names should be in camelCase.| ✔| ✔| ❌|
| [RH4116](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4116.md)| Named tuple elements should be in PascalCase.| ✔| ❌| ❌|
| [RH4117](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4117.md)| Deconstruction variable names should be in camelCase.| ✔| ✔| ❌|
| [RH4118](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4118.md)| Named tuple argument names should be in PascalCase.| ✔| ❌| ❌|
| [RH4120](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4120.md)| Record primary constructor parameter names should be in PascalCase.| ✔| ✔| ❌|
| [RH4121](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4121.md)| Type parameter names should start with an uppercase 'T'.| ✔| ✔| ❌|
| [RH4122](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4122.md)| Single-letter parameter names should not be used.| ✔| ❌| ❌|
| [RH4123](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4123.md)| Single-letter local function parameter names should not be used.| ✔| ❌| ❌|
| [RH4124](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4124.md)| Single-letter lambda, anonymous method, and query range variable names should not be used.| ✔| ❌| ❌|
| [RH4125](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4125.md)| Single-letter local variable names should not be used.| ✔| ❌| ❌|
| [RH4126](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4126.md)| Single-letter foreach iteration variable names should not be used.| ✔| ❌| ❌|
| [RH4127](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4127.md)| Single-letter catch exception variable names should not be used.| ✔| ❌| ❌|
| [RH4128](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH4128.md)| Local constant names should be in camelCase.| ✔| ✔| ❌|
|| **Layout**||||
| [RH5001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5001.md)| try-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5002.md)| if-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5003.md)| while-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5004.md)| do-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5005.md)| using-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5006.md)| foreach-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5007.md)| for-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5008](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5008.md)| return-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5009](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5009.md)| goto-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5010](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5010.md)| break-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5011](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5011.md)| break-Statement should be followed by a blank line.| ✔| ✔| ✔|
| [RH5012](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5012.md)| continue-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5013](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5013.md)| throw-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5014](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5014.md)| switch-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5015](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5015.md)| checked-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5016](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5016.md)| unchecked-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5017](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5017.md)| fixed-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5018](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5018.md)| lock-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5019](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5019.md)| yield-Statement should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5020](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5020.md)| Comments should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5021](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5021.md)| Local declarations should be followed by a blank line.| ✔| ✔| ✔|
| [RH5022](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5022.md)| Opening brace must not be followed by blank line.| ✔| ✔| ✔|
| [RH5023](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5023.md)| Code must not contain multiple blank lines in a row.| ✔| ✔| ✔|
| [RH5024](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5024.md)| Closing brace must not be preceded by blank line.| ✔| ✔| ✔|
| [RH5025](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5025.md)| Opening brace must not be preceded by blank line.| ✔| ✔| ✔|
| [RH5026](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5026.md)| Chained statement blocks must not be preceded by blank line.| ✔| ✔| ✔|
| [RH5027](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5027.md)| While-do footer must not be preceded by blank line.| ✔| ✔| ✔|
| [RH5028](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5028.md)| Code must not contain blank lines at the start of the file.| ✔| ✔| ✔|
| [RH5029](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5029.md)| Local declarations should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5030](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5030.md)| Blank line after closing brace.| ✔| ✔| ✔|
| [RH5031](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5031.md)| Region directives should be preceded by a blank line.| ✔| ✔| ✔|
| [RH5032](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5032.md)| Region directives should be followed by a blank line.| ✔| ✔| ✔|
| [RH5033](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5033.md)| Comments must not be placed between attributes and the declaration.| ✔| ❌| ❌|
| [RH5034](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5034.md)| Comments must not be placed between a documentation comment and its declaration.| ✔| ❌| ❌|
| [RH5035](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5035.md)| Comments must not be placed inside a parameter list.| ✔| ❌| ❌|
| [RH5036](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5036.md)| Comments must not be placed between a statement header and its body.| ✔| ❌| ❌|
| [RH5037](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5037.md)| Comments must not be placed before a continuation clause.| ✔| ❌| ❌|
| [RH5038](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5038.md)| Comments must not be placed inside an argument list.| ✔| ❌| ❌|
| [RH5039](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5039.md)| Comments must not be placed inside a statement header.| ✔| ❌| ❌|
| [RH5040](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5040.md)| Comments must not be placed around the arrow of an expression-bodied member.| ✔| ❌| ❌|
| [RH5041](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5041.md)| Comments must not be placed inside a declarator list.| ✔| ❌| ❌|
| [RH5042](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5042.md)| Comments must not be placed around an assignment operator.| ✔| ❌| ❌|
| [RH5043](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5043.md)| Comments must not be placed inside a base list.| ✔| ❌| ❌|
| [RH5044](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5044.md)| Comments must not be placed inside an attribute list.| ✔| ❌| ❌|
| [RH5045](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5045.md)| Comments must not be placed inside a conditional expression.| ✔| ❌| ❌|
| [RH5046](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5046.md)| Comments must not be placed inside a type parameter, type argument or tuple list.| ✔| ❌| ❌|
| [RH5047](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5047.md)| Comments must not be placed inside an auto-property accessor list.| ✔| ❌| ❌|
| [RH5048](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5048.md)| Comments must not be placed before the first member access of a wrapped chain.| ✔| ❌| ❌|
| [RH5049](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5049.md)| Comments must not be placed after a binary operator.| ✔| ❌| ❌|
| [RH5050](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5050.md)| Extern alias directives should be followed by a blank line.| ✔| ✔| ✔|
| [RH5051](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5051.md)| Using directives should be followed by a blank line.| ✔| ✔| ✔|
| [RH5052](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5052.md)| Assembly and module attributes should be followed by a blank line.| ✔| ✔| ✔|
| [RH5053](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5053.md)| File-scoped namespace declarations should be followed by a blank line.| ✔| ✔| ✔|
| [RH5101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5101.md)| The first argument should be on the same line as the opening parenthesis.| ✔| ✔| ✔|
| [RH5102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5102.md)| Arguments should either all be on one line or each on its own line.| ✔| ✔| ✔|
| [RH5103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5103.md)| Code must not contain multiple statements on one line.| ✔| ✔| ✔|
| [RH5104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5104.md)| Comments must be on their own line.| ✔| ✔| ✔|
| [RH5105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5105.md)| Opening parenthesis or bracket must be on declaration line.| ✔| ✔| ✔|
| [RH5106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5106.md)| Closing parenthesis or bracket must be on line of last parameter.| ✔| ✔| ✔|
| [RH5107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5107.md)| Comma must be on same line as previous parameter.| ✔| ✔| ✔|
| [RH5108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5108.md)| Parameter list must follow declaration.| ✔| ✔| ✔|
| [RH5109](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5109.md)| Parameters must be on same line or separate lines.| ✔| ✔| ✔|
| [RH5110](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5110.md)| Generic type constraints should be on their own line with proper indentation.| ✔| ✔| ✔|
| [RH5111](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5111.md)| Assignments must have proper line breaks.| ✔| ✔| ✔|
| [RH5112](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5112.md)| Wrapped chains should keep the first member access on the original line.| ✔| ✔| ✔|
| [RH5113](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5113.md)| Declaration semicolon must stay on the declaration line.| ✔| ✔| ✔|
| [RH5114](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5114.md)| Using directives must be placed on separate lines.| ✔| ✔| ✔|
| [RH5115](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5115.md)| Index access must stay on the line of its expression.| ✔| ✔| ✔|
| [RH5116](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5116.md)| Null-forgiving operator must stay on the line of its expression.| ✔| ✔| ✔|
| [RH5117](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5117.md)| Switch expression arms must be placed on separate lines.| ✔| ✔| ✔|
| [RH5118](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5118.md)| Closing parenthesis must be on line of last argument.| ✔| ✔| ✔|
| [RH5119](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5119.md)| Extern alias directives must be placed on separate lines.| ✔| ✔| ✔|
| [RH5120](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5120.md)| Embedded statements must start on their own line.| ✔| ✔| ✔|
| [RH5121](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5121.md)| An else must start on its own line.| ✔| ✔| ✔|
| [RH5122](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5122.md)| Switch labels must start on their own line.| ✔| ✔| ✔|
| [RH5123](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5123.md)| The first statement of a switch section must start on its own line.| ✔| ✔| ✔|
| [RH5124](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5124.md)| Opening parenthesis of an argument list must not start a line.| ✔| ✔| ✔|
| [RH5125](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5125.md)| Comma must be on same line as previous argument.| ✔| ✔| ✔|
| [RH5126](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5126.md)| The first attribute argument should be on the same line as the opening parenthesis.| ✔| ✔| ✔|
| [RH5127](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5127.md)| Attribute arguments should either all be on one line or each on its own line.| ✔| ✔| ✔|
| [RH5128](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5128.md)| The first constraint should be on the same line as the colon.| ✔| ✔| ✔|
| [RH5129](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5129.md)| Constraints should either all be on one line or each on its own line.| ✔| ✔| ✔|
| [RH5130](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5130.md)| Comma must be on same line as previous constraint.| ✔| ✔| ✔|
| [RH5201](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5201.md)| Member-access chains should be aligned.| ✔| ✔| ✔|
| [RH5202](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5202.md)| Raw string literals should be formatted correctly.| ✔| ✔| ✔|
| [RH5203](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5203.md)| Multi-line arguments should be aligned.| ✔| ✔| ✔|
| [RH5204](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5204.md)| Indentation must use 4 spaces per scope level.| ✔| ✔| ✔|
| [RH5205](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5205.md)| Statement lambda opening braces should be aligned.| ✔| ✔| ✔|
| [RH5206](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5206.md)| Switch expression braces should be anchored.| ✔| ✔| ✔|
| [RH5207](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5207.md)| Anonymous method opening braces should be aligned.| ✔| ✔| ✔|
| [RH5301](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5301.md)| Object initializer should be formatted correctly.| ✔| ✔| ✔|
| [RH5302](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5302.md)| Logical expressions should be formatted correctly.| ✔| ✔| ✔|
| [RH5303](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5303.md)| Collection initializer should be formatted correctly.| ✔| ✔| ✔|
| [RH5304](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5304.md)| Nested collection initializer assignments should be formatted correctly.| ✔| ✔| ✔|
| [RH5305](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5305.md)| Collection expressions should be formatted correctly.| ✔| ✔| ✔|
| [RH5306](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5306.md)| List patterns should be formatted correctly.| ✔| ✔| ✔|
| [RH5307](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5307.md)| Indexer bracketed arguments should be single lined.| ✔| ✔| ✔|
| [RH5308](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5308.md)| Conditional expressions should be formatted correctly.| ✔| ✔| ✔|
| [RH5309](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5309.md)| Pattern combinators should be formatted correctly.| ✔| ✔| ✔|
| [RH5310](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5310.md)| Braces of multi-line array initializers should be on their own lines.| ✔| ✔| ✔|
| [RH5401](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5401.md)| Expression style get-only properties should be single lined.| ✔| ✔| ✔|
| [RH5402](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5402.md)| Braces for multi-line statements must not share line.| ✔| ✔| ✔|
| [RH5403](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5403.md)| Statement must not be on a single line.| ✔| ✔| ✔|
| [RH5404](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5404.md)| Element must not be on a single line.| ✔| ✔| ✔|
| [RH5405](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5405.md)| Braces must not be omitted.| ✔| ✔| ✔|
| [RH5406](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5406.md)| Braces must not be omitted from multi-line child statements.| ✔| ✔| ✔|
| [RH5407](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5407.md)| Use braces consistently.| ✔| ✔| ✔|
| [RH5408](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5408.md)| Simple auto-properties should be single lined.| ✔| ✔| ✔|
| [RH5409](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5409.md)| Final enum members must not have trailing commas.| ✔| ✔| ✔|
| [RH5410](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5410.md)| Final array initializer items must not have trailing commas.| ✔| ✔| ✔|
| [RH5411](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5411.md)| Final collection initializer items must not have trailing commas.| ✔| ✔| ✔|
| [RH5412](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5412.md)| Empty classes should use semicolon declarations.| ✔| ✔| ✔|
| [RH5413](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5413.md)| Empty structs should use semicolon declarations.| ✔| ✔| ✔|
| [RH5414](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5414.md)| Empty interfaces should use semicolon declarations.| ✔| ✔| ✔|
| [RH5415](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5415.md)| Empty records should use semicolon declarations.| ✔| ✔| ✔|
| [RH5416](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5416.md)| Empty record structs should use semicolon declarations.| ✔| ✔| ✔|
| [RH5417](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5417.md)| Function and accessor body braces must not share a line.| ✔| ✔| ✔|
| [RH5418](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5418.md)| Empty unions should use semicolon declarations.| ✔| ✔| ✔|
| [RH5419](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5419.md)| Expression style get-only indexers should be single lined.| ✔| ✔| ✔|
| [RH5501](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5501.md)| Assembly attributes must be on their own line.| ✔| ✔| ✔|
| [RH5502](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5502.md)| Assembly attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5503](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5503.md)| Module attributes must be on their own line.| ✔| ✔| ✔|
| [RH5504](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5504.md)| Module attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5505](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5505.md)| Class attributes must be on their own line.| ✔| ✔| ✔|
| [RH5506](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5506.md)| Class attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5507](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5507.md)| Struct attributes must be on their own line.| ✔| ✔| ✔|
| [RH5508](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5508.md)| Struct attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5509](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5509.md)| Enum attributes must be on their own line.| ✔| ✔| ✔|
| [RH5510](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5510.md)| Enum attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5511](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5511.md)| Constructor attributes must be on their own line.| ✔| ✔| ✔|
| [RH5512](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5512.md)| Constructor attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5513](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5513.md)| Method attributes must be on their own line.| ✔| ✔| ✔|
| [RH5514](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5514.md)| Method attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5515](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5515.md)| Property attributes must be on their own line.| ✔| ✔| ✔|
| [RH5516](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5516.md)| Property attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5517](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5517.md)| Field attributes must be on their own line.| ✔| ✔| ✔|
| [RH5518](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5518.md)| Field attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5519](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5519.md)| Event attributes must be on their own line.| ✔| ✔| ✔|
| [RH5520](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5520.md)| Event attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5521](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5521.md)| Interface attributes must be on their own line.| ✔| ✔| ✔|
| [RH5522](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5522.md)| Interface attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5523](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5523.md)| Parameter attributes must stay inline.| ✔| ✔| ✔|
| [RH5524](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5524.md)| Parameter attributes must use merged attribute lists.| ✔| ✔| ✔|
| [RH5525](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5525.md)| Delegate attributes must be on their own line.| ✔| ✔| ✔|
| [RH5526](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5526.md)| Delegate attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5527](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5527.md)| Return value attributes must be on their own line.| ✔| ✔| ✔|
| [RH5528](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5528.md)| Return value attribute lists must use one attribute per list.| ✔| ✔| ✔|
| [RH5529](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5529.md)| Generic parameter attributes must use merged attribute lists.| ✔| ✔| ✔|
| [RH5530](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5530.md)| Accessor attributes must follow placement rules.| ✔| ✔| ✔|
| [RH5531](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5531.md)| Accessor attribute lists must follow shape rules.| ✔| ✔| ✔|
| [RH5601](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5601.md)| Tab characters must not be used.| ✔| ✔| ✔|
| [RH5602](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5602.md)| Code must not contain trailing whitespace.| ✔| ✔| ✔|
| [RH5603](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5603.md)| File must not end with a newline.| ✔| ✔| ✔|
| [RH5604](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH5604.md)| Code must not contain mixed line endings.| ✔| ✔| ✔|
|| **Spacing**||||
| [RH6001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6001.md)| Keywords must be spaced correctly.| ✔| ✔| ✔|
| [RH6002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6002.md)| Commas must be spaced correctly.| ✔| ✔| ✔|
| [RH6003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6003.md)| Semicolons must be spaced correctly.| ✔| ✔| ✔|
| [RH6004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6004.md)| Preprocessor keywords must not be preceded by space.| ✔| ✔| ✔|
| [RH6005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6005.md)| Operator keyword must be followed by exactly one space.| ✔| ✔| ✔|
| [RH6006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6006.md)| Opening parenthesis must be spaced correctly.| ✔| ✔| ✔|
| [RH6007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6007.md)| Opening square brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6008](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6008.md)| Closing square brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6009](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6009.md)| Opening braces must be spaced correctly.| ✔| ✔| ✔|
| [RH6010](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6010.md)| Closing braces must be spaced correctly.| ✔| ✔| ✔|
| [RH6011](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6011.md)| Opening generic brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6012](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6012.md)| Closing generic brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6013](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6013.md)| Opening attribute brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6014](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6014.md)| Closing attribute brackets must be spaced correctly.| ✔| ✔| ✔|
| [RH6015](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6015.md)| Nullable type symbols must not be preceded by space.| ✔| ✔| ✔|
| [RH6016](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6016.md)| Member access symbols must be spaced correctly.| ✔| ✔| ✔|
| [RH6017](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6017.md)| Increment/decrement symbols must be spaced correctly.| ✔| ✔| ✔|
| [RH6018](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6018.md)| Negative signs must be spaced correctly.| ✔| ✔| ✔|
| [RH6019](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6019.md)| Positive signs must be spaced correctly.| ✔| ✔| ✔|
| [RH6020](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6020.md)| Dereference and access-of symbols must be spaced correctly.| ✔| ✔| ✔|
| [RH6021](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6021.md)| Colons must be spaced correctly.| ✔| ✔| ✔|
| [RH6022](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6022.md)| No space after new for implicitly typed arrays.| ✔| ✔| ✔|
| [RH6023](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6023.md)| Assignment operators must be spaced correctly.| ✔| ✔| ✔|
| [RH6024](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6024.md)| Binary operators must be spaced correctly.| ✔| ✔| ✔|
| [RH6025](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6025.md)| Comments must not touch code.| ✔| ✔| ✔|
| [RH6026](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6026.md)| Keywords must be preceded by exactly one space.| ✔| ✔| ✔|
| [RH6027](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6027.md)| Range operators must be spaced correctly.| ✔| ✔| ✔|
| [RH6028](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH6028.md)| Generic type constraint colons must be spaced correctly.| ✔| ✔| ✔|
|| **Organization**||||
| [RH7001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7001.md)| File may only contain a single namespace.| ✔| ❌| ❌|
| [RH7002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7002.md)| File may only contain a single top-level type.| ✔| ❌| ❌|
| [RH7003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7003.md)| File-scoped namespaces should be used.| ✔| ❌| ❌|
| [RH7004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7004.md)| Using declarations should not be used.| ✔| ✔| ❌|
| [RH7101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7101.md)| Do not combine fields.| ✔| ✔| ✔|
| [RH7102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7102.md)| Constants must appear before fields.| ✔| ✔| ❌|
| [RH7103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7103.md)| Static elements must appear before instance elements.| ✔| ✔| ❌|
| [RH7104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7104.md)| Partial elements must declare access modifier.| ✔| ✔| ❌|
| [RH7105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7105.md)| Declaration keywords must follow order.| ✔| ✔| ❌|
| [RH7106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7106.md)| Protected must come before internal.| ✔| ✔| ❌|
| [RH7107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7107.md)| Property accessors must follow order.| ✔| ✔| ❌|
| [RH7108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7108.md)| Event accessors must follow order.| ✔| ✔| ❌|
| [RH7109](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7109.md)| Readonly elements must appear before non-readonly elements.| ✔| ✔| ❌|
| [RH7110](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7110.md)| Members must be ordered by accessibility.| ✔| ❌| ❌|
| [RH7201](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7201.md)| System using directives must be placed before other using directives.| ✔| ✔| ❌|
| [RH7202](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7202.md)| Using alias directives must be placed after other using directives.| ✔| ✔| ❌|
| [RH7203](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7203.md)| Using directives must be ordered alphabetically by namespace.| ✔| ✔| ❌|
| [RH7204](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7204.md)| Using alias directives must be ordered alphabetically by alias name.| ✔| ✔| ❌|
| [RH7205](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7205.md)| Using static directives must be placed at correct position.| ✔| ✔| ❌|
| [RH7206](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7206.md)| Using static directives must be ordered alphabetically.| ✔| ✔| ❌|
| [RH7207](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7207.md)| Using directives should be organized into groups.| ✔| ✔| ✔|
| [RH7301](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7301.md)| #region and #endregion descriptions should match.| ✔| ✔| ✔|
| [RH7302](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7302.md)| #region description should start with an uppercase letter.| ✔| ✔| ❌|
| [RH7303](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7303.md)| Do not place regions within elements.| ✔| ✔| ❌|
| [RH7304](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7304.md)| Region directives must use consistent indentation with containing code.| ✔| ✔| ✔|
| [RH7305](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7305.md)| Types should be organized with regions.| ✔| ❌| ❌|
| [RH7305A](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7305A.md)| Types with multiple member kinds should be organized with regions.| ✔| ❌| ❌|
| [RH7306](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7306.md)| Region descriptions should not end with implementation.| ✔| ✔| ❌|
| [RH7307](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7307.md)| Region descriptions should not be Member or Members.| ✔| ❌| ❌|
| [RH7308](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7308.md)| Standard regions should contain only their matching member kind.| ✔| ❌| ❌|
| [RH7309](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7309.md)| Regions should follow a fixed category order.| ✔| ✔| ❌|
| [RH7310](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7310.md)| Empty regions should be removed.| ✔| ✔| ❌|
| [RH7311](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7311.md)| Region descriptions must be unique within a type.| ✔| ❌| ❌|
| [RH7401](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7401.md)| Override methods should be grouped by base type regions.| ✔| ❌| ❌|
| [RH7402](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7402.md)| Override properties should be grouped by base type regions.| ✔| ❌| ❌|
| [RH7403](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7403.md)| Override events should be grouped by base type regions.| ✔| ❌| ❌|
| [RH7404](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7404.md)| Override indexers should be grouped by base type regions.| ✔| ❌| ❌|
| [RH7405](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7405.md)| Non-override methods should not be placed in override regions.| ✔| ❌| ❌|
| [RH7406](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7406.md)| Non-override properties should not be placed in override regions.| ✔| ❌| ❌|
| [RH7407](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7407.md)| Non-override events should not be placed in override regions.| ✔| ❌| ❌|
| [RH7408](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7408.md)| Non-override indexers should not be placed in override regions.| ✔| ❌| ❌|
| [RH7409](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7409.md)| Interface implementation methods should be grouped by interface regions.| ✔| ❌| ❌|
| [RH7410](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7410.md)| Interface implementation properties should be grouped by interface regions.| ✔| ❌| ❌|
| [RH7411](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7411.md)| Interface implementation events should be grouped by interface regions.| ✔| ❌| ❌|
| [RH7412](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7412.md)| Interface implementation indexers should be grouped by interface regions.| ✔| ❌| ❌|
| [RH7501](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH7501.md)| Break statements should not be inside explicit switch case blocks.| ✔| ✔| ❌|
|| **Documentation**||||
| [RH8001](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8001.md)| Non-private classes must be documented.| ✔| ❌| ❌|
| [RH8002](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8002.md)| Private classes must be documented.| ✔| ❌| ❌|
| [RH8003](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8003.md)| Non-private structs must be documented.| ✔| ❌| ❌|
| [RH8004](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8004.md)| Private structs must be documented.| ✔| ❌| ❌|
| [RH8005](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8005.md)| Non-private interfaces must be documented.| ✔| ❌| ❌|
| [RH8006](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8006.md)| Private interfaces must be documented.| ✔| ❌| ❌|
| [RH8007](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8007.md)| Non-private records must be documented.| ✔| ❌| ❌|
| [RH8008](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8008.md)| Private records must be documented.| ✔| ❌| ❌|
| [RH8009](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8009.md)| Non-private record structs must be documented.| ✔| ❌| ❌|
| [RH8010](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8010.md)| Private record structs must be documented.| ✔| ❌| ❌|
| [RH8011](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8011.md)| Non-private enums must be documented.| ✔| ❌| ❌|
| [RH8012](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8012.md)| Private enums must be documented.| ✔| ❌| ❌|
| [RH8013](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8013.md)| Enum members in non-private enums must be documented.| ✔| ❌| ❌|
| [RH8014](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8014.md)| Enum members in private enums must be documented.| ✔| ❌| ❌|
| [RH8015](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8015.md)| Non-private delegates must be documented.| ✔| ❌| ❌|
| [RH8016](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8016.md)| Private delegates must be documented.| ✔| ❌| ❌|
| [RH8017](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8017.md)| Non-private constructors must be documented.| ✔| ❌| ❌|
| [RH8018](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8018.md)| Private constructors must be documented.| ✔| ❌| ❌|
| [RH8019](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8019.md)| Destructors must be documented.| ✔| ❌| ❌|
| [RH8020](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8020.md)| Non-private methods must be documented.| ✔| ❌| ❌|
| [RH8021](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8021.md)| Private methods must be documented.| ✔| ❌| ❌|
| [RH8022](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8022.md)| Non-private properties must be documented.| ✔| ❌| ❌|
| [RH8023](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8023.md)| Private properties must be documented.| ✔| ❌| ❌|
| [RH8024](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8024.md)| Non-private indexers must be documented.| ✔| ❌| ❌|
| [RH8025](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8025.md)| Private indexers must be documented.| ✔| ❌| ❌|
| [RH8026](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8026.md)| Non-private fields must be documented.| ✔| ❌| ❌|
| [RH8027](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8027.md)| Private fields must be documented.| ✔| ❌| ❌|
| [RH8028](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8028.md)| Non-private events must be documented.| ✔| ❌| ❌|
| [RH8029](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8029.md)| Private events must be documented.| ✔| ❌| ❌|
| [RH8030](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8030.md)| Element documentation must have summary text.| ✔| ❌| ❌|
| [RH8031](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8031.md)| Extension declarations must have summary text.| ✔| ❌| ❌|
| [RH8032](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8032.md)| Extension declaration parameters must be documented.| ✔| ❌| ❌|
| [RH8033](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8033.md)| Extension declaration type parameters must be documented.| ✔| ❌| ❌|
| [RH8034](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8034.md)| Operators must be documented.| ✔| ❌| ❌|
| [RH8035](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8035.md)| Non-private unions must be documented.| ✔| ❌| ❌|
| [RH8036](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8036.md)| Private unions must be documented.| ✔| ❌| ❌|
| [RH8101](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8101.md)| Element parameters must be documented.| ✔| ❌| ❌|
| [RH8102](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8102.md)| Element parameter documentation must match element parameters.| ✔| ❌| ❌|
| [RH8103](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8103.md)| Element parameter documentation must declare parameter name.| ✔| ❌| ❌|
| [RH8104](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8104.md)| Element parameter documentation must have text.| ✔| ❌| ❌|
| [RH8105](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8105.md)| Element return value must be documented.| ✔| ❌| ❌|
| [RH8106](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8106.md)| Element return value documentation must have text.| ✔| ❌| ❌|
| [RH8107](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8107.md)| Void return value must not be documented.| ✔| ✔| ❌|
| [RH8108](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8108.md)| Generic type parameters must be documented.| ✔| ❌| ❌|
| [RH8109](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8109.md)| Generic type parameter documentation must match type parameters.| ✔| ❌| ❌|
| [RH8110](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8110.md)| Generic type parameter documentation must declare parameter name.| ✔| ❌| ❌|
| [RH8111](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8111.md)| Generic type parameter documentation must have text.| ✔| ❌| ❌|
| [RH8201](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8201.md)| The inheritdoc tag should be used if possible.| ✔| ✔| ❌|
| [RH8202](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8202.md)| `<value>` tag must not be used.| ✔| ✔| ❌|
| [RH8203](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8203.md)| `<inheritdoc>` must be used with inheriting class.| ✔| ❌| ❌|
| [RH8204](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8204.md)| Do not use placeholder elements.| ✔| ✔| ❌|
| [RH8205](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8205.md)| XML documentation tags must be written in lower case.| ✔| ✔| ❌|
| [RH8301](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8301.md)| Documentation lines must begin with single space.| ✔| ✔| ✔|
| [RH8302](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8302.md)| Element documentation headers must not be followed by blank line.| ✔| ✔| ✔|
| [RH8303](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8303.md)| Element documentation header must be preceded by blank line.| ✔| ✔| ✔|
| [RH8304](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8304.md)| XML documentation elements must be on separate lines.| ✔| ✔| ❌|
| [RH8305](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8305.md)| Summary element must span at least three lines.| ✔| ✔| ✔|
| [RH8306](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8306.md)| Property or indexer summary must use a noun phrase instead of a sentence.| ✔| ❌| ❌|
| [RH8307](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8307.md)| Content after opening XML tag must be on same line as closing tag.| ✔| ✔| ✔|
| [RH8308](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8308.md)| No content should appear after closing XML tags.| ✔| ✔| ❌|
| [RH8309](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8309.md)| XML documentation elements must follow a prescribed order.| ✔| ✔| ❌|
| [RH8310](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8310.md)| Content after opening tag of nested XML element must be on same line as closing tag.| ✔| ✔| ✔|
| [RH8401](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8401.md)| Single-line comments must not use documentation style slashes.| ✔| ✔| ❌|
| [RH8402](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8402.md)| Files must start with configured copyright header.| ✔| ✔| ❌|
| [RH8501](https://github.com/thoenissen/Reihitsu/blob/main/documentation/rules/RH8501.md)| Code analysis suppressions must have a justification.| ✔| ❌| ❌|
