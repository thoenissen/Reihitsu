using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for <see cref="ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync"/>, which organizes the using block of one scope
/// of a document, as the RH7201–RH7207 code fixes pass it
/// </summary>
[TestClass]
public class ReihitsuFormatterUsingDirectivesTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: with a namespace as scope, the directive that shared a line comes first, each directive stands
    /// on a line of its own at the scope's indentation, and the class behind the block is not formatted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    public async Task NamespaceScopeIsOrganizedAndTheCodeBehindTheBlockIsNotFormatted()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq; using System;

                                 class C{ }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    using System;
                                    using System.Linq;

                                    class C{ }
                                }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies that a directive whose name holds a comment next to its <c>.</c>, which formatting a document refuses, is
    /// organized by the value of its name: the method refuses no input, so the directive joins the <c>System</c> group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("SHARED-USING-004")]
    [Requirement("FMT-UNSUP-002")]
    public async Task DirectiveWithACommentNextToTheDotOfItsNameIsOrganizedByItsValue()
    {
        const string input = """
                             using Microsoft.Win32;
                             using System/* x */.IO;
                             using System;

                             class C
                             {
                             }
                             """;

        const string expected = """
                                using System;
                                using System/* x */.IO;

                                using Microsoft.Win32;

                                class C
                                {
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that the using block of a document that the formatter refuses as unsupported is organized: the method runs no
    /// formatting phase but the using phase and refuses no input
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-002")]
    public async Task UsingBlockOfADocumentWithAnUnsupportedShapeIsOrganized()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq; using System;

                                 class C{ int /* c */ _a; }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    using System;
                                    using System.Linq;

                                    class C{ int /* c */ _a; }
                                }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies the spec example: a scope that does not start its line is read where it stands in the document, so the directive
    /// moved onto a line of its own gets the indentation of the line the block's first directive starts on, which is none, and the
    /// code behind the block stays on its line. The input holds no line break, so the formatter writes
    /// <see cref="Environment.NewLine"/> (FMT-PIPE-007), and the test runs under that line ending only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    public async Task ScopeThatDoesNotStartItsLineIsReadWhereItStandsInTheDocument()
    {
        const string input = "namespace A { namespace B { using System.Linq; using System; class C { } } }";
        const string expected = "namespace A { namespace B { using System;\nusing System.Linq; class C { } } }";

        await AssertOrganizes(input,
                              expected,
                              root => root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single(scope => scope.Name.ToString() == "B"),
                              [Environment.NewLine]);
    }

    /// <summary>
    /// Verifies that the compilation unit as scope gets its block organized, and the block of a namespace nested in it is left as it
    /// is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    public async Task CompilationUnitScopeIsOrganizedAndANestedNamespaceIsLeftAsItIs()
    {
        const string input = """
                             using System.Linq;
                             using System;

                             namespace N
                             {
                                 using System.Text; using System.Collections;

                                 class C{ }
                             }
                             """;

        const string expected = """
                                using System;
                                using System.Linq;

                                namespace N
                                {
                                    using System.Text; using System.Collections;

                                    class C{ }
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a file-scoped namespace as scope gets its block organized, each directive on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    public async Task FileScopedNamespaceScopeIsOrganized()
    {
        const string input = """
                             namespace N;

                             using System.Linq; using System;

                             class C{ }
                             """;

        const string expected = """
                                namespace N;

                                using System;
                                using System.Linq;

                                class C{ }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies that the entry point organizes the block of a document that contains a syntax error, which it does not check
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-PIPE-005")]
    public async Task BlockOfADocumentWithASyntaxErrorIsOrganized()
    {
        const string input = """
                             using System.Linq;
                             using System;

                             class C{ void M(){ var a = ; } }
                             """;

        const string expected = """
                                using System;
                                using System.Linq;

                                class C{ void M(){ var a = ; } }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that the entry point organizes the block of a document whose header marks it as generated, which it does not check
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-PIPE-006")]
    public async Task BlockOfADocumentWithAGeneratedHeaderIsOrganized()
    {
        const string input = """
                             // <auto-generated/>
                             using System.Linq;
                             using System;

                             class C{ }
                             """;

        const string expected = """
                                // <auto-generated/>
                                using System;
                                using System.Linq;

                                class C{ }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the spec example: in a namespace with a body, a header with no blank line below it stays at the top, and the
    /// original first directive that moves away from the top keeps the whitespace of its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderWithoutBlankLineChangesNoDirectiveIndentationInANamespaceWithABody()
    {
        const string input = """
                             namespace N
                             {
                                 // Header
                                 using System.Linq;
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header
                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec example: in a namespace with a body, a header with a blank line below it stays at the top, and the
    /// directive that takes the first position starts at the whitespace of the original first directive's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderWithBlankLineChangesNoDirectiveIndentationInANamespaceWithABody()
    {
        const string input = """
                             namespace N
                             {
                                 // Header

                                 using System.Linq;
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header

                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec example: when a comment of its own leads the directive that takes the first position, that comment
    /// starts at the whitespace of the original first directive's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task CommentLeadingTheNewFirstDirectiveStartsAtTheOriginalFirstDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 // Header

                                 using System.Linq;
                                 // About System
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header

                                    // About System
                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec statement: both blocks of the namespace examples without the header are organized with both
    /// directives at the original first directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task BlockWithoutHeaderKeepsItsIndentationInANamespaceWithABody()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq;
                                 // About System
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // About System
                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec statement for a namespace indented with a tab: the tab stays in front of the header and both
    /// directives, without a blank line below the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task TabIsKeptInFrontOfEveryDirectiveBelowAHeaderWithoutBlankLine()
    {
        const string input = """
                             namespace N
                             {
                                 // Header
                                 using System.Linq;
                                 using System;

                                 class C
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header
                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                    }
                                }
                                """;

        await AssertOrganizes(IndentWithTabs(input), IndentWithTabs(expected), SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec statement for a namespace indented with a tab: the tab stays in front of the header and both
    /// directives, with a blank line below the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task TabIsKeptInFrontOfEveryDirectiveBelowAHeaderWithBlankLine()
    {
        const string input = """
                             namespace N
                             {
                                 // Header

                                 using System.Linq;
                                 using System;

                                 class C
                                 {
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header

                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                    }
                                }
                                """;

        await AssertOrganizes(IndentWithTabs(input), IndentWithTabs(expected), SelectNamespace);
    }

    /// <summary>
    /// Verifies the spec example: in a file-scoped namespace whose directives are indented, a header changes no directive's
    /// indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderChangesNoDirectiveIndentationInAnIndentedFileScopedNamespace()
    {
        const string input = """
                             namespace N;

                                 // Header
                                 using System.Linq;
                                 using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                namespace N;

                                    // Header
                                    using System;
                                    using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies the spec statement: in a compilation unit whose directives are indented, a header changes no directive's
    /// indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderChangesNoDirectiveIndentationInAnIndentedCompilationUnit()
    {
        const string input = """
                                 // Header
                                 using System.Linq;
                                 using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                    // Header
                                    using System;
                                    using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a header in a namespace nested in another namespace with a body changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderChangesNoDirectiveIndentationInANestedNamespace()
    {
        const string input = """
                             namespace A
                             {
                                 namespace B
                                 {
                                     // Header
                                     using System.Linq;
                                     using System;

                                     class C
                                     {
                                     }
                                 }
                             }
                             """;

        const string expected = """
                                namespace A
                                {
                                    namespace B
                                    {
                                        // Header
                                        using System;
                                        using System.Linq;

                                        class C
                                        {
                                        }
                                    }
                                }
                                """;

        await AssertOrganizes(input,
                              expected,
                              root => root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single(scope => scope.Name.ToString() == "B"));
    }

    /// <summary>
    /// Verifies that a delimited header on a line of its own changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task DelimitedHeaderChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /* Header */
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /* Header */
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a multi-line delimited header keeps its own lines and changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task MultiLineDelimitedHeaderChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /*
                                  * Header
                                  */
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /*
                                     * Header
                                     */
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a single-line documentation comment as header changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task SingleLineDocumentationHeaderChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /// Header
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /// Header
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment as header changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task DelimitedDocumentationHeaderChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /** Header */
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /** Header */
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a header of two single-line comments changes no directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderOfTwoCommentLinesChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 // Header
                                 // More header
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header
                                    // More header
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a blank line between the namespace's opening brace and the header stays, and the header changes no
    /// directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderBelowABlankLineAfterTheBraceChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {

                                 // Header
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {

                                    // Header
                                    using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that the original first directive keeps the whitespace of its own line when it moves to the last position,
    /// and the directive that keeps its middle position stays where it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task OriginalFirstDirectiveMovedBehindAMiddleDirectiveKeepsItsIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 // Header
                                 using System.Text;
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header
                                    using System;
                                    using System.Linq;
                                    using System.Text;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that the original first directive keeps the whitespace of its own line when it moves into another group,
    /// behind the group's blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task OriginalFirstDirectiveMovedIntoAnotherGroupKeepsItsIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 // Header
                                 using Zeta.Alpha;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header
                                    using System;

                                    using Zeta.Alpha;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that, with a blank line below the header, the comment that moves with the original first directive and that
    /// directive keep the whitespace of their own lines, and the new first directive starts at the original first directive's
    /// indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task CommentMovingWithTheOriginalFirstDirectiveKeepsItsIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 // Header

                                 // About Linq
                                 using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    // Header

                                    using System;

                                    // About Linq
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a comment on the line of the original first directive, which stays at the top (FMT-USING-009), leaves every
    /// directive at the scope's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task CommentOnTheOriginalFirstDirectivesLineChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /* c */ using System.Linq;
                                 using System;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /* c */ using System;
                                    using System.Linq;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a comment leading the second directive, while the first directive keeps its position, changes no
    /// directive's indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task CommentLeadingASecondDirectiveThatMovesChangesNoDirectiveIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 using System;
                                 using System.Text;
                                 // About Linq
                                 using System.Linq;
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    using System;
                                    // About Linq
                                    using System.Linq;
                                    using System.Text;
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a header in a compilation unit whose directives stand in column 0 keeps every directive in column 0, with
    /// and without a blank line below the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderKeepsEveryDirectiveInColumnZeroInACompilationUnit()
    {
        const string input = """
                             // Header
                             using System.Linq;
                             using System;

                             class C
                             {
                             }
                             """;

        const string expected = """
                                // Header
                                using System;
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);

        const string inputWithBlankLine = """
                                          // Header

                                          using System.Linq;
                                          using System;

                                          class C
                                          {
                                          }
                                          """;

        const string expectedWithBlankLine = """
                                             // Header

                                             using System;
                                             using System.Linq;

                                             class C
                                             {
                                             }
                                             """;

        await AssertOrganizes(inputWithBlankLine, expectedWithBlankLine, root => root);
    }

    /// <summary>
    /// Verifies that a header in a file-scoped namespace whose directives stand in column 0 keeps every directive in column 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task HeaderKeepsEveryDirectiveInColumnZeroInAFileScopedNamespace()
    {
        const string input = """
                             namespace N;

                             // Header

                             using System.Linq;
                             using System;

                             class C
                             {
                             }
                             """;

        const string expected = """
                                namespace N;

                                // Header

                                using System;
                                using System.Linq;

                                class C
                                {
                                }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies the specification example: with the compilation unit as scope, a <c>#region</c> in front of the block stays directly above the new first directive, the <c>#endregion</c> behind the block stays directly below the last one, and the region is not framed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-USING-012")]
    public async Task RegionOpeningTheBlockStaysAsWrittenAtTheTopOfTheReorderedBlock()
    {
        const string input = """
                             #region Usings
                             using System.Linq;
                             using System;
                             #endregion

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                #region Usings
                                using System;
                                using System.Linq;
                                #endregion

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment header above a directive: with the compilation unit as scope, the header, its blank line, and the directive stay at the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-USING-012")]
    public async Task HeaderDirectiveBehindAHeaderBlankLineStaysAtTheTopOfTheReorderedBlock()
    {
        const string input = """
                             // Header

                             #nullable enable
                             using System.Linq;
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                // Header

                                #nullable enable
                                using System;
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the change doc's case of a comment behind a blank line below a header directive: with the compilation unit as scope, the directive, the blank line, and the comment stay at the top
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-USING-012")]
    public async Task CommentBehindABlankLineBelowAHeaderDirectiveStaysAtTheTopOfTheReorderedBlock()
    {
        const string input = """
                             #nullable enable

                             // About Linq
                             using System.Linq;
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                #nullable enable

                                // About Linq
                                using System;
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that in a namespace with a body, a header directive stays at the top as written, and the directives keep the whitespace of the original first directive's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-USING-011")]
    [Requirement("FMT-USING-012")]
    public async Task HeaderDirectiveChangesNoDirectiveIndentationInANamespaceWithABody()
    {
        const string input = """
                             namespace N
                             {
                                 #nullable enable
                                 using System.Linq;
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    #nullable enable
                                    using System;
                                    using System.Linq;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies the specification example: with the compilation unit as scope, a block led by a header directive whose order is canonical gets the blank line between its groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("SHARED-USING-009")]
    public async Task HeaderDirectiveBlockGetsItsGroupBlankLine()
    {
        const string input = """
                             #nullable enable
                             using System;
                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                #nullable enable
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that with the compilation unit as scope, a block behind a conditional group is not reordered and only the line two directives share is split
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-030")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockBehindAConditionalGroupIsNotReordered()
    {
        const string input = """
                             #if DEBUG
                             using System.Diagnostics;
                             #endif
                             using System.Linq; using System;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                #if DEBUG
                                using System.Diagnostics;
                                #endif
                                using System.Linq;
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the second example of FMT-CLEAN-010: the spaces between two directives that shared a line are not left at the
    /// end of the line of the directive in front, although no cleanup phase runs on this path
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public async Task SpacesBetweenDirectivesThatSharedALineAreNotLeftAtTheEndOfALine()
    {
        const string input = "using Foo;   using System;\n\nclass C { }";
        const string expected = "using System;\n\nusing Foo;\n\nclass C { }";

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the other order of FMT-CLEAN-010's second example: the spaces behind the directive that stays first, where the
    /// line break the phase writes stands, are not left at the end of its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-010")]
    public async Task SpacesBehindTheFirstOfTwoDirectivesThatSharedALineAreNotLeftAtTheEndOfItsLine()
    {
        const string input = "using System;   using System.Linq;\n\nclass C { }";
        const string expected = "using System;\nusing System.Linq;\n\nclass C { }";

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies the code-fix example of FMT-USING-003: the attribute list that shares a line with the input's last directive stays
    /// behind the block's new last directive, because organizing the block keeps the block's ending and starts no line behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-003")]
    public async Task AttributeListSharingTheLastDirectivesLineStaysBehindTheBlock()
    {
        const string input = """
                             using System.Text;
                             using System;[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Text;[assembly: CLSCompliant(true)]
                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that organizing a block whose first directive shares a line with an extern alias directive keeps that gap as
    /// written: only the gap between two using directives is the block's (FMT-USING-003)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-003")]
    public async Task UsingDirectiveSharingTheExternAliasesLineStaysThere()
    {
        const string input = """
                             extern alias X;using System.Text;
                             using System;
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                extern alias X;using System;
                                using System.Text;
                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a documentation comment placed above the new last directive gets one blank line above it where only a line of whitespace stood above the directive in the source
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public async Task CommentPlacedAboveADirectiveBelowABlankLineGetsOneBlankLine()
    {
        const string whitespace = "    ";

        var input = $$"""
                      namespace N
                      {
                          using System;
                      {{whitespace}}
                          using System.Text; /// t
                          using System.IO;

                          class C
                          {
                              int x;
                          }
                      }
                      """;

        const string expected = """
                                namespace N
                                {
                                    using System;
                                    using System.IO;

                                    /// t
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a documentation comment placed above a directive that shared its line stands with that directive at the scope's indentation, below one blank line, and that the directive in front ends its line without a space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-003")]
    [Requirement("FMT-CLEAN-010")]
    public async Task CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq; using System.Text; /// t
                                 using System.IO;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    using System.IO;
                                    using System.Linq;

                                    /// t
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that the blank line above the comment that already leads the new last directive is kept when a documentation comment is placed below that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    public async Task BlankLineAboveALeadingCommentIsKeptWhenADocumentationCommentIsPlacedBelowIt()
    {
        const string input = """
                             using System.Linq;

                             // About Text
                             using System.Text; /// a
                             using System.IO;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                using System.IO;
                                using System.Linq;

                                // About Text
                                /// a
                                using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that no blank line is written above the comment that already leads the new last directive when a documentation comment is placed below that comment and none stood there in the source
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    public async Task NoBlankLineIsWrittenAboveALeadingCommentWhenADocumentationCommentIsPlacedBelowIt()
    {
        const string input = """
                             using System.Linq;
                             // About Text
                             using System.Text; /// a
                             using System.IO;

                             class C
                             {
                                 int x;
                             }
                             """;

        const string expected = """
                                using System.IO;
                                using System.Linq;
                                // About Text
                                /// a
                                using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a documentation comment placed above its directive stands at that directive's indentation where the block's first directive has another one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    public async Task CommentPlacedAboveADirectiveStandsAtTheIndentationOfThatDirective()
    {
        const string input = """
                             namespace N
                             {
                                 using System.Linq;
                               using System.Text; /// t
                                 using System.IO;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    using System.IO;
                                    using System.Linq;

                                  /// t
                                  using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that a header and the comment that leads the new first directive keep their indentation when they become one comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-011")]
    public async Task HeaderAndLeadThatBecomeOneCommentKeepTheirIndentation()
    {
        const string input = """
                             namespace N
                             {
                                 /// h
                                 using Microsoft.Win32;
                                 /// v
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;

        const string expected = """
                                namespace N
                                {
                                    /// h
                                    /// v
                                    using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, SelectNamespace);
    }

    /// <summary>
    /// Verifies that no blank line is written between a <c>//</c> or <c>/** */</c> comment behind a directive and the <c>///</c> comment that leads the next one
    /// </summary>
    /// <param name="comment">The comment behind the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [DataRow("// l")]
    [DataRow("/** l */")]
    public async Task NoBlankLineIsWrittenBelowAnotherKindOfCommentBehindADirective(string comment)
    {
        var input = $$"""
                      using System.Linq; {{comment}}
                      using System.IO;
                      /// text
                      using System.Text;

                      namespace N;

                      class C
                      {
                          int x;
                      }
                      """;

        var expected = $$"""
                         using System.IO;
                         using System.Linq; {{comment}}
                         /// text
                         using System.Text;

                         namespace N;

                         class C
                         {
                             int x;
                         }
                         """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind the new last directive from the one that leads a namespace where the block ends with whitespace in front of its line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    public async Task CommentsAroundABlockEndingWithWhitespaceAreSeparated()
    {
        const string whitespace = "  ";

        var input = $$"""
                      using System.Linq; /// linq
                      using System.IO;{{whitespace}}
                      /// n
                      namespace N;

                      class C
                      {
                          int x;
                      }
                      """;

        var expected = $$"""
                         using System.IO;{{whitespace}}
                         using System.Linq; /// linq{{whitespace}}

                         /// n
                         namespace N;

                         class C
                         {
                             int x;
                         }
                         """;

        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Verifies that a directive behind the closing <c>*/</c> of a comment that spans several lines and trails the directive in
    /// front stays there: the line break inside the comment separates the two, in a block that a preprocessor directive keeps from
    /// being reordered as well
    /// </summary>
    /// <param name="block">The using block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-005")]
    [DataRow("using System; /* first\n   second */ using System.Linq;", DisplayName = "Comment")]
    [DataRow("using System; /** first\n   second */ using System.Linq;", DisplayName = "Documentation comment")]
    [DataRow("using System; /** first\n   second */ using System.Linq;\n#pragma warning disable CS8019\nusing System.IO;\n#pragma warning restore CS8019", DisplayName = "Block with a directive")]
    public async Task DirectiveBehindACommentOverSeveralLinesStaysBehindIt(string block)
    {
        var input = $"{block}\n\nclass C\n{{\n    int x;\n}}";

        await AssertOrganizes(input, input, root => root);
    }

    /// <summary>
    /// Verifies the spec example: behind the opening brace of a namespace, a comment that spans several lines and ends on the
    /// line of the directive that moves to the top starts its line, with the directive behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public async Task CommentOverSeveralLinesInFrontOfTheNewFirstDirectiveStartsItsLineBehindAnOpeningBrace()
    {
        const string input = """
                             namespace N
                             { using Microsoft.Win32;
                                 /* v1
                                    v2 */ using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    /* v1
                                       v2 */ using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        await AssertOrganizes(input, expected, root => root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single());
    }

    /// <summary>
    /// Verifies that a comment above or in front of the directive that moves to the top starts its line behind a <c>;</c> and
    /// behind a header where the comment or the header spans several lines and code stands behind its closing <c>*/</c>
    /// </summary>
    /// <param name="front">Text in front of the original first directive</param>
    /// <param name="lead">Comment in front of the directive that moves to the top, with the whitespace behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-009")]
    [DataRow("extern alias X;", "/** v1\n    v2 */ ", DisplayName = "Documentation comment behind a semicolon")]
    [DataRow("/* h */", "/* v1\n   v2 */ ", DisplayName = "Comment behind a header")]
    [DataRow("/* h */", "/** v1\n    v2 */ ", DisplayName = "Documentation comment behind a header")]
    [DataRow("/* h1\n   h2 */", "// v\n", DisplayName = "Line comment behind a header over several lines")]
    public async Task CommentInFrontOfTheNewFirstDirectiveStartsItsLineBehindASemicolonOrAHeader(string front, string lead)
    {
        await AssertOrganizes($"{front} using Microsoft.Win32;\n{lead}using System;\n\nclass C\n{{\n    int x;\n}}",
                              $"{front}\n{lead}using System;\n\nusing Microsoft.Win32;\n\nclass C\n{{\n    int x;\n}}",
                              root => root);
    }

    /// <summary>
    /// Verifies that the entry point the RH7201–RH7207 code fixes call writes a line break behind a comment that spans several lines
    /// where it puts a directive or the code behind the block behind the comment, and no blank line there
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The organized text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-USING-005")]
    [Requirement("FMT-USING-007")]
    [DataRow("using System.Linq;\nusing System; /* core\n   types */", "using System; /* core\n   types */\nusing System.Linq;", DisplayName = "Last directive that moves up")]
    [DataRow("using System.Linq; /* queries\n   only */\nusing System; class C;", "using System;\nusing System.Linq; /* queries\n   only */\n class C;", DisplayName = "Directive that becomes the last")]
    [DataRow("using System.Linq;\nusing System; /* core\n   types */ /** d */\nclass C;", "using System; /* core\n   types */\nusing System.Linq; /** d */\nclass C;", DisplayName = "Last directive that moves up in front of the documentation of a type")]
    public async Task CodePutBehindACommentOverSeveralLinesStartsTheNextLine(string input, string expected)
    {
        await AssertOrganizes(input, expected, root => root);
    }

    /// <summary>
    /// Selects the only namespace with a body in the document's root
    /// </summary>
    /// <param name="root">The document's root</param>
    /// <returns>The namespace</returns>
    private static SyntaxNode SelectNamespace(SyntaxNode root)
    {
        return root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single();
    }

    /// <summary>
    /// Replaces every four spaces of indentation at the start of a line with one tab
    /// </summary>
    /// <param name="text">Text indented with spaces</param>
    /// <returns>The text indented with tabs</returns>
    private static string IndentWithTabs(string text)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index];
            var spaces = line.Length - line.TrimStart(' ').Length;

            lines[index] = $"{new string('\t', spaces / 4)}{new string(' ', spaces % 4)}{line[spaces..]}";
        }

        return string.Join("\n", lines);
    }

    /// <summary>
    /// Organizes the using block of the selected scope through <see cref="ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync"/>
    /// under LF and CRLF, and asserts the document's text, written with the document's line ending
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="selectScope">Selects the scope in the document's root</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private Task AssertOrganizes(string inputWithLf, string expectedWithLf, Func<SyntaxNode, SyntaxNode> selectScope)
    {
        return AssertOrganizes(inputWithLf, expectedWithLf, selectScope, _lineEndings);
    }

    /// <summary>
    /// Organizes the using block of the selected scope through <see cref="ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync"/>
    /// under the given line endings, and asserts the document's text, written with the document's line ending
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="selectScope">Selects the scope in the document's root</param>
    /// <param name="lineEndings">The line endings to run under</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertOrganizes(string inputWithLf,
                                       string expectedWithLf,
                                       Func<SyntaxNode, SyntaxNode> selectScope,
                                       IEnumerable<string> lineEndings)
    {
        foreach (var endOfLine in lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(inputWithLf, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                Assert.IsNotNull(root);

                var result = await ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync(document,
                                                                                            selectScope(root),
                                                                                            TestContext.CancellationToken);
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expectedWithLf, endOfLine),
                                text,
                                $"Document output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}