using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer"/> and <see cref="RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5518FieldAttributeListsMustFollowShapeRulesAnalyzerTests : BatchCodeFixTestsBase<RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer, RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Declarations of the attributes the examples use, appended to each example
    /// </summary>
    private const string AttributeDeclarations = """

                                                 sealed class A : System.Attribute
                                                 {
                                                 }
                                                 sealed class B : System.Attribute
                                                 {
                                                 }
                                                 """;

    #endregion // Constants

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
    [Requirement("RH5518-001")]
    [Requirement("RH5518-002")]
    [Requirement("RH5518-003")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First, Second]|}
                                    internal int value;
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

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-001")]
    [Requirement("SHARED-ATTR-013")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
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

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-004")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First, /* keep */ Second]|}
                                    internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example
                                   {
                                       [First, /* keep */ Second]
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
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a <c>field:</c> attribute list with several attributes on a positional record parameter is left to the parameter rules
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-001")]
    public async Task VerifyNoDiagnosticForFieldTargetedAttributeListOnRecordParameter()
    {
        const string testData = """
                                internal sealed record Example([field: First, Second] int Id);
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
    /// Verifies that a merged field-specifier list on an accessor of a single-line property is not reported, because the formatter keeps the list inline and merged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForMergedFieldSpecifierListOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { [field: First, Second] get; set; }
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
    /// Verifies the spec example: a merged field-specifier list on the line of the accessor list's opening brace is still reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-004")]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForMergedFieldSpecifierListOnSingleLinePropertyAccessorWithExpressionBody()
    {
        const string testData = """
                                class C
                                {
                                    public int Value { {|#0:[field: First, Second]|} get => 1; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(testData),
                                                   RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First(list => list.Attributes.Count > 1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the multi-attribute lists of a field, a <c>field:</c> list on a property, and an enum member are reported, while the <c>field:</c> list of a record parameter is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-001")]
    [Requirement("RH5518-002")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-016")]
    public async Task VerifyDiagnosticForMultiAttributeListsOfFieldsAndEnumMembers()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    int _f;

                                    {|#1:[field: A, B]|}
                                    int P { get; set; }
                                }

                                enum E
                                {
                                    {|#2:[A, B]|}
                                    X
                                }

                                record R([field: A, B] int Id);
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the code fix replaces the field attribute list by one list per attribute, each on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-003")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixGivesEachFieldAttributeAListOfItsOwn()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    int _f;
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
                                     [A]
                                     [B]
                                     int _f;
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix replaces the field attribute list by one list per attribute, each on its own line, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-003")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-008")]
    public async Task VerifyCodeFixGivesEachFieldAttributeAListOfItsOwnWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    int _f;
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
                                     [A]
                                     [B]
                                     int _f;
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData),
                        await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(RemoveMarkup(testData))),
                        "Every line break the fix inserts must be CRLF.");
    }

    /// <summary>
    /// Verifies the spec example: a merged field-specifier list below an accessor list whose opening brace stands on a line of its own is split, and the accessor stays behind the last list, under LF and CRLF line endings, line endings included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAFieldSpecifierListBelowAnAccessorListBraceOnItsOwnLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public int Value
                                    {
                                        {|RH5518:[field: First, Second]|} get => 1;
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public int Value
                                     {
                                         [field: First]
                                         [field: Second] get => 1;
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a merged field-specifier list on the line below an accessor list whose opening brace stands behind the property name is split, and the rest of the line stays behind the last list, under LF and CRLF line endings, line endings included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAFieldSpecifierListBelowAnAccessorListBraceBehindThePropertyName(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public int Other {
                                        {|RH5518:[field: First, Second]|} get => 1; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public int Other {
                                         [field: First]
                                         [field: Second] get => 1; }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a list of an enum member on the line of the <c>{</c> of the enum is reported, and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForEnumMemberListOnTheLineOfTheEnumBrace()
    {
        const string testData = """
                                enum E { {|RH5518:[A, B]|} X, Y }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a list of a field on the line of the <c>{</c> of the class is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-004")]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForFieldListOnTheLineOfTheClassBrace()
    {
        const string testData = """
                                class C { {|RH5518:[A, B]|} int _f; }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a line break between the colon of the target specifier and the first attribute withholds
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-004")]
    [Requirement("SHARED-ATTR-023")]
    public async Task VerifyDiagnosticWithoutCodeFixForALineBreakBehindTheColonOfTheTargetSpecifier()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[field:
                                        A, B]|}
                                    int _f;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a line break between the opening bracket and the target name withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    public async Task VerifyDiagnosticWithoutCodeFixForALineBreakInFrontOfTheTargetName()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[
                                        field: A, B]|}
                                    int _f;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a line break between the target name and its colon withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    public async Task VerifyDiagnosticWithoutCodeFixForALineBreakBetweenTheTargetNameAndItsColon()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[field
                                        : A, B]|}
                                    int _f;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a line break between two attributes of a list with a target specifier does not withhold
    /// the fix, and each list keeps the specifier, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAListWithATargetSpecifierAndALineBreakBetweenTwoAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[field: A,
                                        B]|}
                                    int _f;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [field: A]
                                     [field: B]
                                     int _f;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData + AttributeDeclarations, fixedData + AttributeDeclarations, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break behind the opening bracket of a list without a target specifier does not withhold the
    /// fix, and the further list starts a new line in the column of the reported list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAListWithoutATargetSpecifierWhoseFirstAttributeStartsOnTheNextLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[
                                        A, B]|}
                                    int _f;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     int _f;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData + AttributeDeclarations, fixedData + AttributeDeclarations, endOfLine);
    }

    /// <summary>
    /// Verifies that a list with a conditional directive between its attributes is reported without a code fix, with and without the symbol defined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenConditionalDirectiveIsBetweenTheAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[A,
                                    #if DEBUG
                                     B,
                                    #endif
                                     C1]|}
                                    int _f;
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class C1 : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that the attribute list of a field with a region directive pair between its attributes is still reported without offering a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-004")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenRegionDirectiveIsBetweenTheAttributes()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5518:[A,
                                    #region Attributes
                                     B
                                    #endregion
                                     ]|}
                                    int _f;
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class C1 : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every field, constant, and enum
    /// member with several attributes is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5518-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Shape, "RH5518"));
    }

    /// <summary>
    /// Verifies that the fix, applied alone and with Fix All, splits the <c>field:</c> lists of statements, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllSplitsTheListsOfStatements(string endOfLine)
    {
        await VerifyEachCodeFixWithEndOfLine(StatementAttributeListSources.CreateReported("RH5518", "field"),
                                             StatementAttributeListSources.CreateFixed("field"),
                                             endOfLine,
                                             test =>
                                             {
                                                 // An attribute list on a statement does not compile
                                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                                 test.NumberOfFixAllIterations = 1;
                                             });
    }

    /// <summary>
    /// Verifies that the fix, applied alone and with Fix All, splits the <c>field:</c> lists of top-level statements, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllSplitsTheListsOfTopLevelStatements(string endOfLine)
    {
        const string testData = """
                                {|RH5518:[field: A, B]|}
                                int x = 1;

                                {|RH5518:[field: A, B]|}
                                x++;
                                """;
        const string fixedData = """
                                 [field: A]
                                 [field: B]
                                 int x = 1;

                                 [field: A]
                                 [field: B]
                                 x++;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData,
                                             fixedData,
                                             endOfLine,
                                             test =>
                                             {
                                                 // An attribute list on a statement does not compile
                                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                                 test.NumberOfFixAllIterations = 1;
                                             });
    }

    /// <summary>
    /// Verifies that a comment on a line without code between the attributes of a list, which RH5104 does not report, withholds
    /// the code fix, because the split would delete it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenACommentStandsOnItsOwnLineBetweenTheAttributes()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    {|RH5518:[Obsolete,
                                        // between
                                        ThreadStatic]|}
                                    static int _a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[First, Second]|} {|#1:[Third, Fourth]|}
                                    internal int value;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                sealed class FourthAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     [First]
                                     [Second] [Third]
                                     [Fourth]
                                     internal int value;
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 sealed class ThirdAttribute : System.Attribute
                                 {
                                 }
                                 sealed class FourthAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two multi-attribute field lists sit back to back on one line of the same declaration: each split changes only
        // its own list, so the second list's first attribute stays on the line on which the first list's last attribute
        // now stands.
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}