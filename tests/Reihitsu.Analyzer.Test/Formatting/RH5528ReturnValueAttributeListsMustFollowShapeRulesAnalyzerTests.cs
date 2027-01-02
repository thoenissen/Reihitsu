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
/// Test methods for <see cref="RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer"/> and <see cref="RH5528ReturnValueAttributeListsMustFollowShapeRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzerTests : BatchCodeFixTestsBase<RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer, RH5528ReturnValueAttributeListsMustFollowShapeRulesCodeFixProvider>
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
    [Requirement("RH5528-001")]
    [Requirement("RH5528-002")]
    [Requirement("RH5528-003")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[return: First, Second]|}
                                    internal int M() => 0;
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
                                     [return: First]
                                     [return: Second]
                                     internal int M() => 0;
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
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-013")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    [return: First]
                                    [return: Second]
                                    internal int M() => 0;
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
    [Requirement("RH5528-004")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[return: First, /* keep */ Second]|}
                                    internal int M() => 0;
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
                                       [return: First, /* keep */ Second]
                                       internal int M() => 0;
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a merged return-specifier list on a single-line property accessor is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForMergedReturnSpecifierListOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Other { [return: First, Second] get; set; }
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
    /// Verifies that a merged return-specifier list on a single-line property accessor is not reported (CRLF)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForMergedReturnSpecifierListOnSingleLinePropertyAccessorCrLf()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Other { [return: First, Second] get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that separate return-specifier lists on a single-line property accessor are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSeparateReturnSpecifierListsOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Other { [return: First] [return: Second] get; set; }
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
    /// Verifies that separate return-specifier lists on a single-line property accessor are not reported (CRLF)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSeparateReturnSpecifierListsOnSingleLinePropertyAccessorCrLf()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Other { [return: First] [return: Second] get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that a merged return-specifier list on the line of the accessor list's opening brace is still reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-004")]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForMergedReturnSpecifierListOnSingleLinePropertyAccessorWithExpressionBody()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { {|#0:[return: First, Second]|} get => 1; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(testData),
                                                   RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First(list => list.Attributes.Count > 1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a merged return-specifier list on an accessor of a multi-line property is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("RH5528-003")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyDiagnosticForMergedReturnSpecifierListOnMultiLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value
                                    {
                                        {|#0:[return: First, Second]|}
                                        get;
                                        set;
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
                                 internal class Example
                                 {
                                     public int Value
                                     {
                                         [return: First]
                                         [return: Second]
                                         get;
                                         set;
                                     }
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
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a merged return-specifier list on an accessor of a single-line auto-property, which the formatter keeps inline and merged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoCodeFixForMergedReturnSpecifierListOnSingleLinePropertyAccessor()
    {
        const string codeFixData = """
                                   internal class Example
                                   {
                                       public int Value { [return: First, Second] get; set; }
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that multi-attribute <c>return:</c> lists of a method, a multi-line accessor list, and a delegate are reported, while the list of an inline auto-property accessor and the list of a lambda are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("RH5528-002")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-014")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyDiagnosticForMultiAttributeReturnValueListsOutsideInlineAutoProperties()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[return: A, B]|}
                                    int M() => 0;

                                    int P { [return: A, B] get; set; }

                                    int Q
                                    {
                                        {|#1:[return: A, B]|}
                                        get;
                                        set;
                                    }

                                    void N()
                                    {
                                        System.Func<int> f = [return: A, B] () => 0;
                                    }
                                }

                                {|#2:[return: A, B]|}
                                delegate int D();
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a multi-attribute accessor list is not reported on an inline auto-property, but is reported once the accessor list spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyDiagnosticForMultiAttributeAccessorListOnlyWhenTheAccessorListSpansSeveralLines()
    {
        const string testData = """
                                class C
                                {
                                    int P { [return: A, B] get; set; }

                                    int R
                                    {
                                        {|#0:[return: A, B]|}
                                        get;
                                        set;
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a multi-attribute accessor list of a one-line property is reported when a comment sits between the accessors
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDiagnosticForMultiAttributeAccessorListWhenCommentSitsBetweenTheAccessors()
    {
        const string testData = """
                                class C
                                {
                                    int S { {|#0:[return: A, B]|} get; /* c */ set; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a property attribute list on its own line and a comment after the accessor list do not make the accessor list of an inline auto-property reportable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForInlineAutoPropertyWithOwnAttributeListAndTrailingComment()
    {
        const string testData = """
                                class C
                                {
                                    [D]
                                    int Q { [return: A, B] get; set; } = 1; // c
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class D : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix replaces the <c>return:</c> list by one list per attribute, each on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-003")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixGivesEachReturnValueAttributeAListOfItsOwn()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[return: A, B]|}
                                    int M() => 0;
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
                                     [return: A]
                                     [return: B]
                                     int M() => 0;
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
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix replaces the <c>return:</c> list by one list per attribute, each on its own line, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-003")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-008")]
    public async Task VerifyCodeFixGivesEachReturnValueAttributeAListOfItsOwnWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[return: A, B]|}
                                    int M() => 0;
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
                                     [return: A]
                                     [return: B]
                                     int M() => 0;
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
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData),
                        await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(RemoveMarkup(testData))),
                        "Every line break the fix inserts must be CRLF.");
    }

    /// <summary>
    /// Verifies the spec example: a return-specifier list on the line of the accessor list's opening brace is still reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-004")]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForReturnSpecifierListOnTheLineOfTheAccessorListBrace()
    {
        const string testData = """
                                class C
                                {
                                    int P { {|#0:[return: A, B]|} get => 1; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(testData),
                                                   RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First(list => list.Attributes.Count > 1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a return-specifier list behind an earlier accessor, on the line of the accessor list's opening brace, is still reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForReturnSpecifierListBehindAnEarlierAccessorOnTheLineOfTheAccessorListBrace()
    {
        const string testData = """
                                class C
                                {
                                    int _p;

                                    int P { get => _p; {|#0:[return: A, B]|} set { _p = value; } }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(testData),
                                                   RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First(list => list.Attributes.Count > 1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a return-specifier list on a line below the accessor list's opening brace is split, and the accessor stays behind the last list, under LF and CRLF line endings, line endings included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCodeFixSplitsAReturnSpecifierListBelowTheLineOfTheAccessorListBrace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        {|RH5528:[return: A, B]|} get => 1;
                                    }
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
                                     int P
                                     {
                                         [return: A]
                                         [return: B] get => 1;
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a return-specifier list of a local function in the block of a lambda in a statement, on the line of the <c>{</c> of the block that holds the statement, is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task VerifyDiagnosticWithoutCodeFixForReturnSpecifierListOfALocalFunctionInALambdaOnTheLineOfTheBraceOfTheBlock()
    {
        const string testData = """
                                class C
                                {
                                    void O() { System.Func<int> f = () => { {|RH5528:[return: A, B]|} int L() => 1; return L(); }; }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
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
                                    {|RH5528:[return: A,
                                    #if DEBUG
                                     B,
                                    #endif
                                     C1]|}
                                    int M() => 0;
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
    /// Verifies that a return-value attribute list with a region directive pair between its attributes is still reported without offering a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-004")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenRegionDirectiveIsBetweenTheAttributes()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5528:[return: A,
                                    #region Attributes
                                     B
                                    #endregion
                                     ]|}
                                    int M() => 0;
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
    /// Verifies the example of the requirement: a return-value list of two attributes on an accessor of a property whose
    /// initializer spans two lines is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5528-001")]
    [Requirement("SHARED-ATTR-014")]
    public async Task VerifyNoDiagnosticForMergedReturnSpecifierListOfPropertyWithInitializerOverTwoLines()
    {
        const string testData = """
                                class C
                                {
                                    int Q { [return: A, B] get; set; } = Compute(1,
                                                                                 2);

                                    static int Compute(int a, int b) => a + b;
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix, applied alone and with Fix All, splits the <c>return:</c> lists of statements, under LF and CRLF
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
        await VerifyEachCodeFixWithEndOfLine(StatementAttributeListSources.CreateReported("RH5528", "return"),
                                             StatementAttributeListSources.CreateFixed("return"),
                                             endOfLine,
                                             test =>
                                             {
                                                 // An attribute list on a statement does not compile
                                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                                 test.NumberOfFixAllIterations = 1;
                                             });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[return: First, Second]|} {|#1:[return: Third, Fourth]|}
                                    internal int M() => 0;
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
                                     [return: First]
                                     [return: Second] [return: Third]
                                     [return: Fourth]
                                     internal int M() => 0;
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

        // Two multi-attribute return-value lists sit back to back on one line of the same declaration: each split
        // changes only its own list, so the second list's first attribute stays on the line on which the first list's
        // last attribute now stands.
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}