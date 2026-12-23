using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Design;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer"/> on attribute lists: an attribute list
/// anywhere on the property's declaration, whatever its target, exempts the property
/// </summary>
[TestClass]
public class RH2001PrivateAutoPropertiesShouldNotBeUsedAttributeListTests : BatchCodeFixTestsBase<RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer, RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of an attribute list on the backing field and on an accessor: none of the
    /// properties is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifySpecificationExampleOfFieldAndAccessorAttributesIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    [field: NonSerialized]
                                    private int Cache { get; set; }

                                    private int Covered { [ExcludeFromCodeCoverage] get; set; }

                                    private string Name { [return: NotNull] get; set; } = "";

                                    private string Text { get; [param: DisallowNull] set; } = "";

                                    [field: NonSerialized]
                                    private int Plain { get => field; set => field = value; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with the <c>property:</c> target exempts the property, next to the same property
    /// without it, which is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyPropertyTargetedAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    [property: Obsolete]
                                    private int Attributed { get; set; }

                                    private int {|RH2001:Plain|} { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with the <c>field:</c> target exempts the property, next to the same property
    /// without it, which is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyFieldTargetedAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    [field: NonSerialized]
                                    private int Attributed { get; set; }

                                    private int {|RH2001:Plain|} { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with no target on the getter exempts the property, next to the same property
    /// without it, which is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyUntargetedGetterAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    private int Attributed { [ExcludeFromCodeCoverage] get; set; }

                                    private int {|RH2001:Plain|} { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with the <c>method:</c> target on the getter exempts the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyMethodTargetedGetterAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    private int Attributed { [method: ExcludeFromCodeCoverage] get; set; }

                                    private int {|RH2001:Plain|} { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list with the <c>return:</c> target on the getter exempts the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyReturnTargetedGetterAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    private string Attributed { [return: NotNull] get; set; } = "";

                                    private string {|RH2001:Plain|} { get; set; } = "";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list on the second accessor only, with the <c>param:</c> target on the setter, exempts
    /// the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyParamTargetedSetterAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    private string Attributed { get; [param: DisallowNull] set; } = "";

                                    private string {|RH2001:Plain|} { get; set; } = "";
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list on an <see langword="init"/> accessor exempts the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    public async Task VerifyInitAccessorAttributeExemptsTheProperty()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    private int Attributed { get; [ExcludeFromCodeCoverage] init; }

                                    private int {|RH2001:Plain|} { get; init; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list exempts a property whose accessors only read and write <see langword="field"/>,
    /// whether it stands on the property or on an accessor with a body, next to the same property without it, which is
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    [Requirement("RH2001-013")]
    public async Task VerifyAttributeExemptsAPropertyUsingFieldKeyword()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    [field: NonSerialized]
                                    private int OnProperty { get => field; set => field = value; }

                                    private int OnAccessor { [ExcludeFromCodeCoverage] get => field; set => field = value; }

                                    [property: Obsolete]
                                    private int OnExpressionBody => field;

                                    private int {|RH2001:Plain|} { get => field; set => field = value; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>field:</c>-targeted attribute list in a conditional branch exempts the property in the build that
    /// compiles the branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalFieldTargetedAttributeExemptsThePropertyInTheBuildThatCompilesIt()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    [field: System.NonSerialized]
                                #endif
                                    private int Value { get; set; }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData, "DEBUG");
    }

    /// <summary>
    /// Verifies that a <c>field:</c>-targeted attribute list in a conditional branch does not exempt the property in the
    /// build that excludes the branch: the excluded attribute list counts as absent
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2001-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalFieldTargetedAttributeDoesNotExemptThePropertyInTheBuildThatExcludesIt()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    [field: System.NonSerialized]
                                #endif
                                    private int {|RH2001:Value|} { get; set; }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData);
    }

    /// <summary>
    /// Verifies that an accessor attribute list in a conditional branch exempts the property only in the build that
    /// compiles the branch
    /// </summary>
    /// <param name="preprocessorSymbol">Preprocessor symbol defined for the build, or <see langword="null"/> for none</param>
    /// <param name="isReported">Whether the property is reported in that build</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("DEBUG", false)]
    [DataRow(null, true)]
    [Requirement("RH2001-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyConditionalAccessorAttributeExemptsThePropertyOnlyInTheBuildThatCompilesIt(string preprocessorSymbol, bool isReported)
    {
        var name = isReported ? "{|RH2001:Value|}" : "Value";
        var testData = $$"""
                         class C
                         {
                             private int {{name}}
                             {
                         #if DEBUG
                                 [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
                         #endif
                                 get;
                                 set;
                             }
                         }
                         """;

        if (preprocessorSymbol == null)
        {
            await VerifyWithPreprocessorSymbols(testData);
        }
        else
        {
            await VerifyWithPreprocessorSymbols(testData, preprocessorSymbol);
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private int {|#0:Alpha|} { get; set; }

                                    [field: NonSerialized]
                                    private int Cache { get; set; }

                                    private int {|#1:Beta|} { get; set; }

                                    int Sum() => Alpha + Cache + Beta;
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      private int _alpha;

                                      [field: NonSerialized]
                                      private int Cache { get; set; }

                                      private int _beta;

                                      int Sum() => _alpha + Cache + _beta;
                                  }
                                  """;

        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}