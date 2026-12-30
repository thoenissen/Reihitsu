using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5517FieldAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5517FieldAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5517FieldAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5517FieldAttributesMustFollowPlacementRulesAnalyzer, RH5517FieldAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of SHARED-ATTR-027: no own attribute list of a lambda is reported, whatever its target, whether it
    /// shares its line with the lambda or starts a line of its own, and however many attributes it holds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyNoDiagnosticForTheOwnAttributeListsOfALambda()
    {
        await Verify(LambdaOwnAttributeListSources.EveryTarget);
    }

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("RH5517-002")]
    [Requirement("RH5517-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal int value;
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    [First]
                                    internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, moves the token
    /// behind the list onto the next line, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5517:[A // c
                                    ]|} int _a;
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     [A // c
                                     ]
                                     int _a;
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>field:</c> attribute on a positional record parameter is left to the parameter rules
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-003")]
    public async Task VerifyNoDiagnosticForFieldTargetedAttributeOnRecordParameter()
    {
        const string testData = """
                                internal sealed record Example([field: First] int Id);
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an explicit field specifier on an accessor of a single-line property is not reported, because the formatter keeps the list inline
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForFieldSpecifierOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { [field: First] get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list of an enum member is checked and the fix indents inside the enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-001")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyDiagnosticAndCodeFixForEnumMember()
    {
        const string testData = """
                                internal enum Example
                                {
                                    {|#0:[First]|} Value,
                                    Other
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal enum Example
                                 {
                                     [First]
                                     Value,
                                     Other
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with the field specifier on a property resolves to the field target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-002")]
    public async Task VerifyDiagnosticAndCodeFixForFieldSpecifierOnProperty()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[field: First]|} internal int Value { get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [field: First]
                                     internal int Value { get; set; }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that for a field in a type whose opening brace is not indented at its depth, the diagnostic is reported
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-021")]
    [Requirement("RH5517-004")]
    public async Task NoFixIsOfferedWhenTheTypesOpeningBraceIsOffItsDepthColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                  {
                                    {|RH5517:[Obsolete]|} int _a;
                                  }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a field whose attribute the fix puts on its own line, and which shares its line with a field
    /// behind it, keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAFieldThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                internal class Example
                                {
                                    {|RH5517:[First]|} internal int value; int _b;
                                }

                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal int value;
                                     int _b;
                                 }

                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the comma between two enum members belongs to no member, so the members do not
    /// share a line, and only the list is placed on its own line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-ATTR-032")]
    public async Task VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine(string endOfLine)
    {
        const string testData = """
                                enum E
                                {
                                    A, {|RH5517:[X]|} B, C
                                }

                                class XAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     A,
                                     [X]
                                     B, C
                                 }

                                 class XAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the field behind the declaration, on a line indented with spaces off the depth, starts its line
    /// with spaces at the depth of the class body, as the declaration does, under LF and CRLF
    /// </summary>
    /// <param name="indentation">Whitespace at the start of the line of the list</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        ", "\n")]
    [DataRow("        ", "\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifyFixIndentsTheFieldBehindTheDeclarationAtTheDepthOnALineIndentedOffTheDepth(string indentation, string endOfLine)
    {
        var testData = $"internal class Example\n{{\n{indentation}{{|RH5517:[First]|}} internal int value; int _b;\n}}\n\nsealed class FirstAttribute : System.Attribute\n{{\n}}";
        var fixedData = $"internal class Example\n{{\n{indentation}[First]\n    internal int value;\n    int _b;\n}}\n\nsealed class FirstAttribute : System.Attribute\n{{\n}}";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the list and the declaration behind a field, on a line indented with spaces off the depth, start
    /// their lines with spaces at the depth of the class body, and the field in front keeps its whitespace, under LF
    /// and CRLF
    /// </summary>
    /// <param name="indentation">Whitespace at the start of the line of the field in front</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        ", "\n")]
    [DataRow("        ", "\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task VerifyFixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth(string indentation, string endOfLine)
    {
        var testData = $"internal class Example\n{{\n{indentation}int _a; {{|RH5517:[First]|}} internal int value;\n}}\n\nsealed class FirstAttribute : System.Attribute\n{{\n}}";
        var fixedData = $"internal class Example\n{{\n{indentation}int _a;\n    [First]\n    internal int value;\n}}\n\nsealed class FirstAttribute : System.Attribute\n{{\n}}";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered for an enum member when the enum that
    /// encloses it is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingEnumIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal enum E
                                {
                                    [Obsolete] A,

                                internal class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<EnumDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                            scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two fields on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoFieldsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5517:[A]|} int _a; {|RH5517:[A]|} int _b;
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     int _a;
                                     [A]
                                     int _b;
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every field, constant, and enum
    /// member that shares its line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5517"));
    }

    /// <summary>
    /// Verifies that Fix All places the <c>param:</c> lists of two fields on one line on lines of their own and separates the
    /// fields, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllSeparatesTwoFieldsWithParamListsOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5517:[param: A]|} int F2; {|RH5517:[param: B]|} int F3;
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [param: A]
                                     int F2;
                                     [param: B]
                                     int F3;
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind an
    /// opening brace, a member, and an enum member with its comma
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-001")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C { {|RH5517:[A]|}
                                    int _a; {|RH5517:[A]|}
                                    int _b;
                                }

                                enum E
                                {
                                    V, {|RH5517:[A]|}
                                    W
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix starts the list on its own line at the indentation of the declaration, and the declaration on
    /// the next one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5517-003")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C { {|RH5517:[A]|} int _a; }

                                enum E
                                {
                                    V, {|RH5517:[A]|} W
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C {
                                     [A]
                                     int _a; }

                                 enum E
                                 {
                                     V,
                                     [A]
                                     W
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5517:[System.Obsolete]|} int _p; /** c\n        d */ int _a;")]
    [DataRow("{|RH5517:[System.Obsolete]|} int _p =\n        1; /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ {|RH5517:[System.Obsolete]|} int _p;")]
    [DataRow("int _a; /* c\n        d */ [System.CLSCompliant(false)]\n    {|RH5517:[System.Obsolete]|} int _p;")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    /// <summary>
    /// Verifies that no fix is offered for the first list of an enum member behind a comma and a comment on several lines, under
    /// LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedForAnEnumMemberBehindACommaAndACommentOnSeveralLines()
    {
        const string source = """
                              using System;

                              enum E
                              {
                                  V, /** c
                                      d */ {|RH5517:[Obsolete]|} W
                              }

                              enum F
                              {
                                  V, /* e
                                      f */ {|RH5517:[Obsolete(
                                          "g")]|} W
                              }

                              enum G
                              {
                                  V
                                  , /** h
                                      i */ {|RH5517:[Obsolete]|} W
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that the fix stays offered for an enum member in front of the comma, one on the line below the comment, and a
    /// later list, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedForAnEnumMemberTheCommentDoesNotSeparate(string endOfLine)
    {
        const string source = """
                              using System;

                              enum E
                              {
                                  {|RH5517:[Obsolete]|} V, /** c
                                      d */ W
                              }

                              enum F
                              {
                                  V, /** e
                                      f */
                                  {|RH5517:[Obsolete]|} W
                              }

                              enum G
                              {
                                  V, /* g
                                      h */ [CLSCompliant(false)]
                                  {|RH5517:[Obsolete]|} W
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   enum E
                                   {
                                       [Obsolete]
                                       V, /** c
                                           d */ W
                                   }

                                   enum F
                                   {
                                       V, /** e
                                           f */
                                       [Obsolete]
                                       W
                                   }

                                   enum G
                                   {
                                       V, /* g
                                           h */ [CLSCompliant(false)]
                                       [Obsolete]
                                       W
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays offered behind a comment on a line of its own, behind the opening brace, and behind a comment
    /// on one line, and in front of an ordinary comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedForAnEnumMemberBehindACommentThatSharesNoLineWithTheMemberInFront(string endOfLine)
    {
        const string source = """
                              using System;

                              enum K
                              {
                                  V,
                                  /** n
                                      o */ {|RH5517:[Obsolete]|} W
                              }

                              enum L
                              { /** p
                                      q */ {|RH5517:[Obsolete]|} V
                              }

                              enum M
                              {
                                  V, /** r */ {|RH5517:[Obsolete]|} W
                              }

                              enum N
                              {
                                  {|RH5517:[Obsolete]|} V =
                                      1, /* s
                                      t */ W
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   enum K
                                   {
                                       V,
                                       /** n
                                           o */ [Obsolete]
                                       W
                                   }

                                   enum L
                                   { /** p
                                           q */ [Obsolete]
                                       V
                                   }

                                   enum M
                                   {
                                       V,
                                       /** r */ [Obsolete]
                                       W
                                   }

                                   enum N
                                   {
                                       [Obsolete]
                                       V =
                                           1, /* s
                                           t */ W
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[First]|} {|#1:[Second]|} internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     [First]
                                     [Second]
                                     internal int value;
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // The two attribute lists already share one line: under WellKnownFixAllProviders.BatchFixer both fixes
        // are computed against the same original document. The second list's own leading trivia is empty there
        // (the intervening whitespace belongs to the first list's close bracket's trailing trivia instead),
        // which used to make its derived indentation zero-width
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5517FieldAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}