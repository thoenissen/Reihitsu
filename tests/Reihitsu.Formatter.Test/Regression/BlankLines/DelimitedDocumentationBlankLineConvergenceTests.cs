using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Regression tests for the line and the blank line of a delimited documentation comment that the author wrote behind
/// code. Roslyn files such a comment as the leading trivia of the following construct's first token. In front of a
/// declaration the boundary is short of two line breaks: the first ends the line the author filled and the second is
/// the blank line itself, and inserting only one of them would spread the layout over two passes. Everywhere else the
/// comment documents nothing and stays behind the code, without a blank line above it
/// </summary>
[TestClass]
public class DelimitedDocumentationBlankLineConvergenceTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a delimited documentation comment behind a local declaration stays on that line and gets no blank line
    /// above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingStatement()
    {
        const string input = """
                             internal class TestClass
                             {
                                 public void Method()
                                 {
                                     var x = 1; /** doc */
                                     var y = 2;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind an enum member is separated from it in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-012")]
    public void SeparatesDelimitedDocumentationFromPrecedingEnumMemberInOnePass()
    {
        const string input = """
                             internal enum TestEnum
                             {
                                 First, /** doc */
                                 Second
                             }
                             """;
        const string expected = """
                                internal enum TestEnum
                                {
                                    First,

                                    /** doc */
                                    Second
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a type declaration's closing brace is separated from
    /// it in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-012")]
    public void SeparatesDelimitedDocumentationFromPrecedingTypeDeclarationInOnePass()
    {
        const string input = """
                             internal class First
                             {
                                 private int _x;
                             } /** doc */
                             internal class Second
                             {
                                 private int _y;
                             }
                             """;
        const string expected = """
                                internal class First
                                {
                                    private int _x;
                                }

                                /** doc */
                                internal class Second
                                {
                                    private int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a using directive stays on that line and gets no blank line
    /// above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingUsingDirective()
    {
        const string input = """
                             using System; /** doc */
                             using System.Text;

                             internal class TestClass
                             {
                                 private int _x;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a parameter stays on that line and gets no blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingParameter()
    {
        const string input = """
                             internal class TestClass
                             {
                                 public void Method(int first, /** doc */
                                                    int second)
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind an argument stays on that line and gets no blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingArgument()
    {
        const string input = """
                             internal class TestClass
                             {
                                 public void Method()
                                 {
                                     Other(1, /** doc */
                                           2);
                                 }

                                 public void Other(int first, int second)
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a collection element stays on that line and gets no blank line
    /// above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingCollectionElement()
    {
        const string input = """
                             internal class TestClass
                             {
                                 private int[] _values =
                                 [
                                     1, /** doc */
                                     2
                                 ];
                             }
                             """;
        const string expected = """
                                internal class TestClass
                                {
                                    private int[] _values = [
                                                                1, /** doc */
                                                                2
                                                            ];
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind a statement inside a switch section stays on that line and gets
    /// no blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-012")]
    public void KeepsDelimitedDocumentationBehindPrecedingSwitchSectionStatement()
    {
        const string input = """
                             internal class TestClass
                             {
                                 public void Method(int value)
                                 {
                                     switch (value)
                                     {
                                         case 1:
                                             Other(); /** doc */
                                             break;
                                     }
                                 }

                                 public void Other()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the separation stays inside the owning conditional-compilation branch and completes in one pass
    /// </summary>
    [TestMethod]
    public void SeparatesDelimitedDocumentationInsideActiveDirectiveBranchInOnePass()
    {
        const string input = """
                             internal class TestClass
                             {
                             #if DEBUG
                                 private int _x; /** doc */
                                 private int _y;
                             #endif
                             }
                             """;
        const string expected = """
                                internal class TestClass
                                {
                                #if DEBUG
                                    private int _x;

                                    /** doc */
                                    private int _y;
                                #endif
                                }
                                """;
        var parseOptions = new CSharpParseOptions(preprocessorSymbols: ["DEBUG"]);

        AssertRuleResult(input, expected, parseOptions);
    }

    /// <summary>
    /// Verifies that the separation happens at the nested type's own indentation in one pass
    /// </summary>
    [TestMethod]
    public void SeparatesDelimitedDocumentationInsideNestedTypeInOnePass()
    {
        const string input = """
                             internal class TestClass
                             {
                                 internal class Inner
                                 {
                                     private int _x; /** doc */
                                     private int _y;
                                 }
                             }
                             """;
        const string expected = """
                                internal class TestClass
                                {
                                    internal class Inner
                                    {
                                        private int _x;

                                        /** doc */
                                        private int _y;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a following region directive does not change the separation and that it still completes in one pass
    /// </summary>
    [TestMethod]
    public void SeparatesDelimitedDocumentationFollowedByRegionInOnePass()
    {
        const string input = """
                             internal class TestClass
                             {
                                 private int _x; /** doc */

                                 #region Members

                                 private int _y;

                                 #endregion // Members
                             }
                             """;
        const string expected = """
                                internal class TestClass
                                {
                                    private int _x;

                                    /** doc */

                                    #region Members

                                    private int _y;

                                    #endregion // Members
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}