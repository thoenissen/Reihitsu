using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5530AccessorAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter resolves accessor placement violations by moving the attribute onto its own
    /// line, and that the resulting multi-line property stays exactly there on a second pass. RH5408 no longer
    /// collapses this property afterward, because an attributed accessor is no longer simple — before that
    /// change, RH5408 additionally collapsed the whole declaration onto one line here, which masked RH5530's
    /// own fix as a mere intermediate state
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesAccessorAttributePlacement()
    {
        const string input = """
                             sealed class FirstAttribute : System.Attribute;
                             internal class Example
                             {
                                 internal int Value
                                 {
                                     {|#0:[First]|} get;
                                     set;
                                 }
                             }
                             """;
        const string fixedData = """
                                 sealed class FirstAttribute : System.Attribute;

                                 internal class Example
                                 {
                                     internal int Value
                                     {
                                         [First]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter keeps an attributed accessor list on the property's line behind an initializer over
    /// several lines, and that the analyzer does not report the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsAttributedAccessorListOfPropertyWithMultiLineInitializerOnItsLine()
    {
        const string input = """
                             sealed class AAttribute : System.Attribute;

                             class X
                             {
                                 public int A { get; set; }
                             }

                             class C
                             {
                                 X P { [A] get; set; } = new X
                                                         {
                                                             A = 1
                                                         };

                                 int U { [A] get; set; } = Compute(1,
                                                                   2);

                                 private static int Compute(int a, int b)
                                 {
                                     return a + b;
                                 }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter joins a member access wrapped inside an accessor attribute's argument, keeps the attributed
    /// accessor list on the property's line, and that the analyzer does not report the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterJoinsMemberAccessWrappedInAccessorAttributeArgumentAndKeepsTheListOnItsLine()
    {
        const string input = """
                             sealed class AAttribute : System.Attribute
                             {
                                 public AAttribute(int value)
                                 {
                                 }
                             }
                             class C
                             {
                                 int P { {|#0:[A(int.
                                     MaxValue)]|} get; set; }
                             }
                             """;
        const string fixedData = """
                                 sealed class AAttribute : System.Attribute
                                 {
                                     public AAttribute(int value)
                                     {
                                     }
                                 }

                                 class C
                                 {
                                     int P { [A(int.MaxValue)] get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter lays an accessor list out over several lines when an accessor's attribute list holds a
    /// comment between its brackets, places that list on a line of its own, and that the analyzer reports the input
    /// and nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public async Task VerifyFormatterPlacesAnAccessorsListWithACommentBetweenItsBracketsOnALineOfItsOwn()
    {
        const string input = """
                             class C
                             {
                                 public int Value { {|RH5530:[System.Obsolete /* c */]|} get; set; }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     public int Value
                                     {
                                         [System.Obsolete /* c */]
                                         get;
                                         set;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter places the accessor lists of a property and an event on one line whose accessors have
    /// bodies on lines of their own, also a <c>param:</c> list, and that the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5530-001")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterClearsTheDiagnosticsOfDeclarationsOnOneLineWithAccessorBodies()
    {
        const string input = """
                             sealed class A : System.Attribute;

                             sealed class B : System.Attribute;

                             class C
                             {
                                 int S { {|RH5530:[A]|} {|RH5530:[B]|} get => 1; }

                                 int T { get => 1; {|RH5530:[param: A]|} set { } }

                                 event System.Action E { {|RH5530:[A]|} add { } remove { } }
                             }
                             """;
        const string fixedData = """
                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;

                                 class C
                                 {
                                     int S
                                     {
                                         [A]
                                         [B]
                                         get => 1;
                                     }

                                     int T
                                     {
                                         get => 1;
                                         [param: A]
                                         set
                                         {
                                         }
                                     }

                                     event System.Action E
                                     {
                                         [A]
                                         add
                                         {
                                         }
                                         remove
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter starts the list of an accessor behind another accessor and behind an opening brace on its own line, which clears
    /// the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("FMT-BREAK-027")]
    public async Task FormatterStartsAListBehindCodeOnItsOwnLineAndClearsTheDiagnostic()
    {
        const string input = """
                             class C
                             {
                                 int P
                                 { {|RH5530:[A]|}
                                     get => 1; {|RH5530:[A]|}
                                     set
                                     {
                                     }
                                 }
                             }

                             sealed class A : System.Attribute;
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int P
                                     {
                                         [A]
                                         get => 1;
                                         [A]
                                         set
                                         {
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}