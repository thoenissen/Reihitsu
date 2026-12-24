using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer"/> and <see cref="RH5529GenericParameterAttributeListsMustFollowShapeRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzerTests : BatchCodeFixTestsBase<RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer, RH5529GenericParameterAttributeListsMustFollowShapeRulesCodeFixProvider>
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
    [Requirement("RH5529-001")]
    [Requirement("RH5529-002")]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example<[typevar: First] {|#0:[typevar: Second]|} T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example<[typevar: First, Second] T>
                                 {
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
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-001")]
    [Requirement("SHARED-ATTR-015")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example<[typevar: First, Second] T>
                                {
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
    [Requirement("RH5529-004")]
    [Requirement("SHARED-ATTR-020")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                internal class Example<[typevar: First /* keep */] {|#0:[typevar: Second]|} T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example<[typevar: First /* keep */] [typevar: Second] T>
                                   {
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a second <c>property:</c> attribute list on a type parameter is reported and merged into the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDiagnosticAndCodeFixForPropertyTargetedAttributeListsOnTypeParameter()
    {
        const string testData = """
                                internal class Example<[property: First] {|#0:[property: Second]|} T>
                                {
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
                                """;
        const string fixedData = """
                                 internal class Example<[property: First, Second] T>
                                 {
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
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a <c>property:</c> list and a list without a specifier on one type parameter are not reported, because merging them would move an attribute to another target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForPropertyTargetedAndImplicitAttributeListsOnTypeParameter()
    {
        const string testData = """
                                internal class Example<[property: First] [Second] T>
                                {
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
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a type parameter separated from its merged attribute lists by a blank line is joined onto the merged list's line, leaving no trailing whitespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixJoinsTypeParameterWhenBlankLineFollowsTheGroup()
    {
        const string testData = """
                                internal class Example<[First]
                                                       {|#0:[Second]|}

                                                       T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example<[First, Second] T>
                                 {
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
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a variant type parameter separated from its merged attribute lists by a blank line is joined onto the merged list's line together with its variance keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixJoinsVariantTypeParameterWhenBlankLineFollowsTheGroup()
    {
        const string testData = """
                                internal interface IExample<[First]
                                                            {|#0:[Second]|}

                                                            out T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal interface IExample<[First, Second] out T>
                                 {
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
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that same-target lists followed by a blank line and a pragma directive are still reported without offering a code fix, because joining the type parameter would pull the directive up onto the merged list's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-004")]
    [Requirement("SHARED-ATTR-020")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenPragmaFollowsBlankLineAfterTheGroup()
    {
        const string testData = """
                                internal interface IExample<[First]
                                                            {|#0:[Second]|}

                                #pragma warning disable CS0168
                                                            out T>
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal interface IExample<[First]
                                                               [Second]

                                   #pragma warning disable CS0168
                                                               out T>
                                   {
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .ElementAt(1)
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a list following another list of the same type parameter and target is reported on type, method, and delegate type parameters, while a single merged list is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-001")]
    [Requirement("RH5529-002")]
    [Requirement("SHARED-ATTR-015")]
    [Requirement("SHARED-ATTR-016")]
    public async Task VerifyDiagnosticForEveryFollowingListOfOneTypeParameterAndTarget()
    {
        const string testData = """
                                class C<[A] {|#0:[B]|} T, [typevar: A] {|#1:[B]|} U, [A, B] W>
                                {
                                    void M<[A] {|#2:[B]|} T>()
                                    {
                                    }
                                }

                                delegate void D<[A] {|#3:[B]|} T>();
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that the code fix merges the lists of the type parameter into the first and joins the type parameter onto its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixMergesTypeParameterListsIntoTheFirst()
    {
        const string testData = """
                                interface I<[A]
                                            {|#0:[B]|} out T>
                                {
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 interface I<[A, B] out T>
                                 {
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
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix merges the lists of the type parameter into the first and joins the type parameter onto its line, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    public async Task VerifyCodeFixMergesTypeParameterListsIntoTheFirstWithCarriageReturnLineFeed()
    {
        const string testData = """
                                interface I<[A]
                                            {|#0:[B]|} out T>
                                {
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 interface I<[A, B] out T>
                                 {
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
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a following list is still reported without offering a code fix when the first list of the group holds a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-004")]
    [Requirement("SHARED-ATTR-020")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenFirstListHoldsComment()
    {
        const string testData = """
                                class C<[typevar: A /* c */] {|#0:[typevar: B]|} T>
                                {
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   class C<[typevar: A /* c */] [typevar: B] T>
                                   {
                                   }
                                   sealed class A : System.Attribute
                                   {
                                   }
                                   sealed class B : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        foreach (var index in new[] { 1 })
        {
            var actions = await GetCodeFixActionsAsync(codeFixData,
                                                       RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                       root => root.DescendantNodes()
                                                                   .OfType<AttributeListSyntax>()
                                                                   .ElementAt(index)
                                                                   .GetLocation());

            Assert.IsEmpty(actions, $"A code fix was offered for attribute list {index}.");
        }
    }

    /// <summary>
    /// Verifies that a list behind a conditional directive between the lists of its target is reported without a code fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-020")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenConditionalDirectiveIsBetweenTheLists(string endOfLine)
    {
        const string testData = """
                                class C<[A]
                                #if DEBUG
                                        [B]
                                #endif
                                        {|RH5529:[D]|} T>
                                {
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
                                sealed class D : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the example of RH5529-001: a <c>typevar:</c> list attached to a node that is neither a parameter nor a type
    /// parameter is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-001")]
    public async Task VerifyNoDiagnosticForTheListsOfANodeThatIsNeitherAParameterNorATypeParameter()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                [typevar: A]
                                [typevar: B]
                                class D<T>;

                                class C
                                {
                                    [typevar: A]
                                    [typevar: B]
                                    void M<T>()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: the lists of a parameter and a type parameter are reported, and none
    /// of a method's or a setter's
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifySharedExampleReportsOnlyTheListsOfAParameterAndATypeParameter()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    [param: A]
                                    [param: B]
                                    void M<[typevar: A] {|RH5529:[typevar: B]|} T>([param: A]
                                        int a, [param: A] [param: B] int b)
                                    {
                                    }

                                    [typevar: A]
                                    [typevar: B]
                                    void N<T>()
                                    {
                                    }

                                    int P
                                    {
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no <c>param:</c> or <c>typevar:</c> list is reported on a type, an interface, a delegate, an enum
    /// member, a constructor, a field, a method, a local function, an event and its accessors, an indexer and its setter,
    /// and a setter in an accessor list on the declaration's line and over several lines, whether the list shares its line
    /// with the token behind it or starts a line of its own, however many attributes it holds, and whether another list
    /// of the owner has the same specifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;
                                class F : Attribute;

                                [typevar: A] [typevar: B] class D<T>;

                                [typevar: A, B]
                                [typevar: F]
                                interface I<T>;

                                [param: A, B]
                                [param: F]
                                delegate void E(int x);

                                enum G
                                {
                                    [param: A] [param: B] X,
                                    [param: A]
                                    Y
                                }

                                class C
                                {
                                    private int _v;

                                    [param: A] [param: B] C()
                                    {
                                    }

                                    [param: A]
                                    [param: B]
                                    private int _f;

                                    [typevar: A, B] [typevar: F] void M<T>()
                                    {
                                        [param: A]
                                        [param: B] void L()
                                        {
                                        }
                                    }

                                    [param: A] event Action Ev { [param: A] [param: B] add { } [param: A]
                                        remove { } }

                                    [param: A] int this[int i] { get => i; [param: A] [param: B] set { } }

                                    int P { get; [param: A] [param: B] set; }

                                    int Q
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B] set => _v = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list on a type parameter and a <c>typevar:</c> list on a parameter are not exempted
    /// and keep the diagnostics they had: only the list marked here is reported by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyCrossedSpecifierOnAParameterOrATypeParameterKeepsItsDiagnostic()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C<[param: A] [param: B] T>
                                {
                                    void M([typevar: A] {|RH5529:[typevar: B]|} int a, [typevar: A]
                                        int b)
                                    {
                                    }

                                    void N<[param: A]
                                        U>()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that one Fix All application merges the lists of every target on one type parameter, also where the lists of
    /// the targets alternate, and gives the result of the single fixes applied one after another, under LF and CRLF
    /// </summary>
    /// <param name="lists">Attribute lists, with markup for every expected diagnostic</param>
    /// <param name="fixedLists">Attribute lists after one Fix All application</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("[typevar: A] [field: A] {|RH5529:[typevar: B]|} {|RH5529:[field: B]|}", "[typevar: A, B] [field: A, B]")]
    [DataRow("[typevar: A][field: A]{|RH5529:[typevar: B]|}{|RH5529:[field: B]|}", "[typevar: A, B] [field: A, B]")]
    public async Task VerifyFixAllMergesTheListsOfSeveralTargetsInOneIteration(string lists, string fixedLists)
    {
        const string source = """
                              class C<LISTS T>;

                              sealed class A : System.Attribute
                              {
                              }

                              sealed class B : System.Attribute
                              {
                              }

                              sealed class D : System.Attribute
                              {
                              }

                              sealed class F : System.Attribute
                              {
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source.Replace("LISTS", lists), source.Replace("LISTS", fixedLists), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application merges the alternating lists of two targets on one type parameter when a target
    /// has more than two lists, under LF and CRLF
    /// </summary>
    /// <param name="lists">Attribute lists, with markup for every expected diagnostic</param>
    /// <param name="fixedLists">Attribute lists after one Fix All application</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5529-003")]
    [Requirement("SHARED-ATTR-018")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("[typevar: A] [field: A] {|RH5529:[B]|} {|RH5529:[typevar: D]|} {|RH5529:[field: B]|} {|RH5529:[F]|}", "[typevar: A, B, D, F] [field: A, B]")]
    public async Task VerifyFixAllMergesAlternatingGroupsOfThreeOrMoreListsInOneIteration(string lists, string fixedLists)
    {
        const string source = """
                              class C<LISTS T>;

                              sealed class A : System.Attribute
                              {
                              }

                              sealed class B : System.Attribute
                              {
                              }

                              sealed class D : System.Attribute
                              {
                              }

                              sealed class F : System.Attribute
                              {
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source.Replace("LISTS", lists), endOfLine),
                         ConvertEndOfLine(source.Replace("LISTS", fixedLists), endOfLine),
                         test => test.NumberOfFixAllIterations = 1);
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example<[typevar: First] {|#0:[typevar: Second]|} {|#1:[typevar: Third]|} T>
                                {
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
                                """;

        const string fixedCode = """
                                 internal class Example<[typevar: First, Second, Third] T>
                                 {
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
                                 """;

        // Three single-attribute lists sit on one type parameter: the first sibling is exempt from diagnosis, so
        // both diagnostics land on the second and third lists, and both fixes independently recompute the
        // identical merge of all three lists against the same original document, giving the batch fixer two
        // fully overlapping candidate changes to reconcile
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}