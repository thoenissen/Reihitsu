using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for the accessibility groups of <see cref="RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzer"/>
/// and <see cref="RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsCodeFixProvider"/> when a field states no
/// accessibility
/// </summary>
[TestClass]
public class RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsDefaultAccessibilityTests : BatchCodeFixTestsBase<RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzer, RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a field without a modifier is private in a class, so a private readonly field
    /// after it is reported and moved in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7109-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateReadonlyFieldAfterFieldWithoutModifierInAClassIsReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  int _count;
                                  private readonly int {|RH7109:_id|};
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       private readonly int _id;
                                       int _count;
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a field without a modifier is private in every class-like declaration, so a private readonly field
    /// after it is reported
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
    public async Task PrivateReadonlyFieldAfterFieldWithoutModifierIsReportedInEveryClassLikeDeclaration(string declarationKeyword)
    {
        var source = $$"""
                       {{declarationKeyword}} C
                       {
                           int _count;
                           private readonly int {|RH7109:_id|};
                       }
                       """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a static field without a modifier is private in a union, so a private static readonly field after it
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PrivateStaticReadonlyFieldAfterStaticFieldWithoutModifierInAUnionIsReported()
    {
        const string source = """
                              union U(int, string)
                              {
                                  static int _count;
                                  private static readonly int {|RH7109:_id|};
                              }
                              """;

        var unionSupport = await UnionSupport.GetReferenceAsync();

        await Verify(source, test => test.TestState.AdditionalReferences.Add(unionSupport));
    }

    /// <summary>
    /// Verifies the other side of the default in a class: a field without a modifier is private, so a public readonly field
    /// after it is not compared with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7109-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task PublicReadonlyFieldAfterFieldWithoutModifierInAClassIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  int _count;
                                  public readonly int Id;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the change-document example: the first field of the group states <c>private</c> and the moved readonly
    /// field states no accessibility, so it moves in front of <c>_x</c>, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7109-005")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task FixMovesAReadonlyFieldWithoutModifierInFrontOfTheFirstPrivateField(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  private int _x;
                                  int _a;
                                  readonly int {|RH7109:_b|};
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       readonly int _b;
                                       private int _x;
                                       int _a;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an accessibility modifier the analyzed build excludes counts as absent: without <c>DEBUG</c>, the
    /// field is private, so the private readonly field is reported, and the move across the conditional group is
    /// withheld; with <c>DEBUG</c>, the field is public, and nothing is reported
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
                                  private readonly int {|RH7109:_b|};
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
                                    private readonly int {|#0:_b|};
                                    private int _c;
                                    readonly int {|#1:_d|};
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     private readonly int _b;
                                     readonly int _d;
                                     int _a;
                                     private int _c;
                                 }
                                 """;

        // Verifying that Fix All moves a private readonly field and a readonly field without a modifier in front of the first private field, in their written order
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}