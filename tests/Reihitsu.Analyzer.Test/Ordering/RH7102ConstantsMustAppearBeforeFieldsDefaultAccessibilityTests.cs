using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the accessibility groups of <see cref="RH7102ConstantsMustAppearBeforeFieldsAnalyzer"/> and
/// <see cref="RH7102ConstantsMustAppearBeforeFieldsCodeFixProvider"/> when a field states no accessibility
/// </summary>
[TestClass]
public class RH7102ConstantsMustAppearBeforeFieldsDefaultAccessibilityTests : BatchCodeFixTestsBase<RH7102ConstantsMustAppearBeforeFieldsAnalyzer, RH7102ConstantsMustAppearBeforeFieldsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a field without a modifier is private in a class and public in an interface,
    /// so both constants are reported and moved in front of the field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7102-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task ConstantsAfterFieldsWithoutModifierInAClassAndAnInterfaceAreReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  private const int {|RH7102:K|} = 1;
                              }

                              interface I
                              {
                                  static int Count;
                                  public const int {|RH7102:Max|} = 1;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       private const int K = 1;
                                       int _a;
                                   }

                                   interface I
                                   {
                                       public const int Max = 1;
                                       static int Count;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a field without a modifier is private in every class-like declaration, so a private constant after it
    /// is reported
    /// </summary>
    /// <param name="declarationKeyword">Keyword of the containing declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class")]
    [DataRow("struct")]
    [DataRow("record")]
    [DataRow("record class")]
    [DataRow("record struct")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateConstantAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration(string declarationKeyword)
    {
        var source = $$"""
                       {{declarationKeyword}} C
                       {
                           int _a;
                           private const int {|RH7102:K|} = 1;
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a field without a modifier is private in a union, so a private constant after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateConstantAfterFieldWithoutModifierInAUnionIsReported()
    {
        const string source = """
                              union U(int, string)
                              {
                                  static int S;
                                  private const int {|RH7102:K|} = 1;
                              }
                              """;

        var unionSupport = await UnionSupport.GetReferenceAsync();

        await Verify(source, test => test.TestState.AdditionalReferences.Add(unionSupport));
    }

    /// <summary>
    /// Verifies the other side of the default in a class: a field without a modifier is private, so a public constant after
    /// it is not compared with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7102-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicConstantAfterFieldWithoutModifierInAClassIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  public const int K = 1;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the other side of the default in an interface: a field without a modifier is public, so an internal
    /// constant after it is not compared with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7102-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task InternalConstantAfterFieldWithoutModifierInAnInterfaceIsNotReported()
    {
        const string source = """
                              interface I
                              {
                                  static int Count;
                                  internal const int Max = 1;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the change-document example: the first field of the group states <c>private</c> and the moved constant
    /// states no accessibility, so the constant moves in front of <c>_x</c>, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7102-005")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task FixMovesAConstantWithoutModifierInFrontOfTheFirstPrivateField(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  private int _x;
                                  int _a;
                                  const int {|RH7102:K|} = 1;
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       const int K = 1;
                                       private int _x;
                                       int _a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an accessibility modifier the analyzed build excludes counts as absent: without <c>DEBUG</c>, the
    /// field is private, so the private constant is reported, and the move across the conditional group is withheld;
    /// with <c>DEBUG</c>, the field is public, and nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task AccessibilityModifierInAnExcludedBranchCountsAsAbsent()
    {
        const string source = """
                              public class C
                              {
                              #if DEBUG
                                  public
                              #endif
                                  int _a;
                                  private const int {|RH7102:K|} = 1;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyWithPreprocessorSymbols(RemoveMarkup(source), "DEBUG");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class C
                                {
                                    int _a;
                                    private const int {|#0:K|} = 1;
                                    private int _b;
                                    const int {|#1:L|} = 2;
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     private const int K = 1;
                                     const int L = 2;
                                     int _a;
                                     private int _b;
                                 }
                                 """;

        // Verifying that Fix All moves a private constant and a constant without a modifier in front of the first private field, in their written order
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7102ConstantsMustAppearBeforeFieldsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}