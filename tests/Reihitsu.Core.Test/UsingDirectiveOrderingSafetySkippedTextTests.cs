using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="UsingDirectiveOrderingSafety"/> with text the parser skips: in the block, it makes the block unsafe, with or
/// without a preprocessor directive next to it, while text in front of the block or inside a documentation comment does not
/// </summary>
[TestClass]
public class UsingDirectiveOrderingSafetySkippedTextTests
{
    #region Tests

    /// <summary>
    /// Verifies that a directive the parser keeps with skipped text behind a directive of the block makes the block unsafe
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public void DirectiveWithSkippedTextBetweenDirectivesIsUnsafe(string endOfLine)
    {
        const string source = """
                              using System.Linq;
                              #pragma foo
                              )
                              using System;
                              """;

        Assert.IsFalse(CanSafelyReorder(source, endOfLine, DocumentationMode.Parse));
    }

    /// <summary>
    /// Verifies that a directive the parser keeps with skipped text behind the last directive, which it would move with, makes the block unsafe
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public void DirectiveWithSkippedTextBehindTheLastDirectiveIsUnsafe(string endOfLine)
    {
        const string source = """
                              using System.Linq;
                              using System;
                              #pragma foo
                              )
                              class C;
                              """;

        Assert.IsFalse(CanSafelyReorder(source, endOfLine, DocumentationMode.Parse));
    }

    /// <summary>
    /// Verifies that a directive with skipped text in front of the block does not make it unsafe
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public void DirectiveWithSkippedTextInFrontOfTheBlockIsSafe(string endOfLine)
    {
        const string source = """
                              extern alias Foo;
                              #pragma foo
                              )
                              using System.Linq;
                              using System;
                              """;

        Assert.IsTrue(CanSafelyReorder(source, endOfLine, DocumentationMode.Parse));
    }

    /// <summary>
    /// Verifies that text the parser skips makes the block unsafe without a directive next to it, behind any directive of the block, the last one
    /// included, and between the tokens of a directive, whether or not the compiler reports an error about it
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="documentationMode">Documentation mode of the source</param>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow("using System.Text;\n)\nusing System.IO;\nusing System;", DocumentationMode.Parse, DisplayName = "Behind the first directive")]
    [DataRow("using System.Text;\nusing System.IO;\n)\nusing System;", DocumentationMode.Parse, DisplayName = "Behind the middle directive")]
    [DataRow("using System.Text;\nusing System.IO;\nusing System;\n)\nclass C;", DocumentationMode.Parse, DisplayName = "Behind the last directive")]
    [DataRow("using System.Text;\nusing System ) .IO;\nusing System;", DocumentationMode.Parse, DisplayName = "Behind a token that is not the directive's own semicolon")]
    [DataRow("using System.Text;\n/// <see cref=\"A B\"/>\n)\nusing System;", DocumentationMode.Diagnose, DisplayName = "Below a malformed reference, without an error")]
    public void SkippedTextWithoutADirectiveIsUnsafe(string source, DocumentationMode documentationMode)
    {
        Assert.IsFalse(CanSafelyReorder(source, "\n", documentationMode));
        Assert.IsFalse(CanSafelyReorder(source, "\r\n", documentationMode));
    }

    /// <summary>
    /// Verifies the other side: text the parser skips in front of the first directive of the file, with and without a directive next to it, and what
    /// it cannot read inside a documentation comment of the block do not make the block unsafe
    /// </summary>
    /// <param name="source">Source text</param>
    [TestMethod]
    [Requirement("SHARED-USING-009")]
    [DataRow(")\nusing System.Text;\nusing System;", DisplayName = "Text at the start of the file")]
    [DataRow("#pragma foo\n)\nusing System.Text;\nusing System;", DisplayName = "Directive and text at the start of the file")]
    [DataRow("using System.Text;\n/// <see cref=\"A B\"/>\nusing System;", DisplayName = "Malformed reference in a triple-slash comment")]
    [DataRow("using System.Text;\n/** <see cref=\"A B\"/> */\nusing System;", DisplayName = "Malformed reference in a delimited documentation comment")]
    public void SkippedTextOutsideTheBlockOrInsideADocumentationCommentIsSafe(string source)
    {
        Assert.IsTrue(CanSafelyReorder(source, "\n", DocumentationMode.Parse));
        Assert.IsTrue(CanSafelyReorder(source, "\r\n", DocumentationMode.Parse));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Parses the source, which may hold a syntax error, with the given line ending and documentation mode, and checks the using block of the
    /// compilation unit
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <param name="documentationMode">Documentation mode of the source</param>
    /// <returns>The result of <see cref="UsingDirectiveOrderingSafety.CanSafelyReorder"/> for the block</returns>
    private static bool CanSafelyReorder(string source, string endOfLine, DocumentationMode documentationMode)
    {
        var usingDirectives = CSharpSyntaxTree.ParseText(source.Replace("\n", endOfLine),
                                                         new CSharpParseOptions(documentationMode: documentationMode))
                                              .GetCompilationUnitRoot()
                                              .Usings;

        Assert.IsGreaterThanOrEqualTo(2, usingDirectives.Count, "The fixture must hold a block of at least two using directives.");

        return UsingDirectiveOrderingSafety.CanSafelyReorder(usingDirectives);
    }

    #endregion // Methods
}