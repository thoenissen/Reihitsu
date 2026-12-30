using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of <see cref="RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer"/> and its code fix for an attribute list that shares its line with
/// the code in front of it
/// </summary>
[TestClass]
public class RH5530AccessorAttributesMustFollowPlacementRulesListBehindCodeTests : BatchCodeFixTestsBase<RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer, RH5530AccessorAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the examples for accessors: a list behind an accessor and behind the opening brace of the accessor list is reported, and the lists
    /// of an auto-property on one line are not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListOfAnAccessorBehindCodeIsReported(string endOfLine)
    {
        const string testCode = """
                                class D {
                                    int _a;

                                    int P
                                    {
                                        get => 1; {|RH5530:[A]|}
                                        set
                                        {
                                        }
                                    }

                                    int Q { {|RH5530:[A]|}
                                        get => 1;
                                    }

                                    int R { [A] get; [A] set; }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a list behind the closing brace of an accessor is reported, on a property, an indexer, and an event
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListOfAnAccessorBehindTheClosingBraceOfAnotherIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    {
                                        get { return 1; } {|RH5530:[A]|}
                                        set { }
                                    }

                                    int this[int i]
                                    {
                                        get { return i; } {|RH5530:[A]|}
                                        set { }
                                    }

                                    event System.Action E
                                    {
                                        add { } {|RH5530:[A]|}
                                        remove { }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of the fix behind an accessor and behind an opening brace; the brace stays where it is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesTheListsOfAccessorsALineOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    int P
                                    {
                                        get => 1; {|RH5530:[A]|}
                                        set
                                        {
                                        }
                                    }

                                    int Q { {|RH5530:[A]|}
                                        get => 1;
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class D
                                 {
                                     int P
                                     {
                                         get => 1;
                                         [A]
                                         set
                                         {
                                         }
                                     }

                                     int Q {
                                         [A]
                                         get => 1;
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between an accessor and the list of the next one, which documents nothing, keeps the list reported
    /// and withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task DocumentationCommentInFrontOfAnAccessorWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    {
                                        get => 1; /** c */ {|RH5530:[A]|}
                                        set
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int P
                                    { {|#0:[A]|}
                                        get => 1; {|#1:[A]|}
                                        set
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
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

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}