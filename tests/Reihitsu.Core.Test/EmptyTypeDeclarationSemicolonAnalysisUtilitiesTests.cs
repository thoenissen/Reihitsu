using System.Linq;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities"/>
/// </summary>
[TestClass]
public class EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that an empty declaration reports when the kind and language version match
    /// </summary>
    [TestMethod]
    public void ShouldReportReturnsTrueForEmptyMatchingDeclaration()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport(classDeclaration,
                                                                                 SyntaxKind.ClassDeclaration,
                                                                                 LanguageVersion.CSharp1);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that declarations with members are ignored
    /// </summary>
    [TestMethod]
    public void ShouldReportReturnsFalseWhenDeclarationContainsMembers()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                              private int _value;
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport(classDeclaration,
                                                                                 SyntaxKind.ClassDeclaration,
                                                                                 LanguageVersion.CSharp1);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that unsupported language versions are ignored
    /// </summary>
    [TestMethod]
    public void ShouldReportReturnsFalseWhenLanguageVersionIsTooOld()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport(classDeclaration,
                                                                                 SyntaxKind.ClassDeclaration,
                                                                                 LanguageVersion.CSharp2);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that comments inside the declaration body prevent safe conversion
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyReturnsFalseWhenBodyContainsCommentTrivia()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          { /* keep */ }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(classDeclaration,
                                                                                     SyntaxKind.ClassDeclaration,
                                                                                     LanguageVersion.CSharp1);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a comment between the type header and the open brace prevents safe conversion
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyReturnsFalseWhenCommentPrecedesOpenBrace()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          // why this type is empty
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(classDeclaration,
                                                                                     SyntaxKind.ClassDeclaration,
                                                                                     LanguageVersion.CSharp1);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a comment between the type header and the open brace is treated as meaningful body trivia
    /// </summary>
    [TestMethod]
    public void HasMeaningfulBodyTriviaReturnsTrueWhenCommentPrecedesOpenBrace()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          // why this type is empty
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulBodyTrivia(classDeclaration);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a comment trailing the type header line prevents safe conversion
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyReturnsFalseWhenCommentTrailsHeaderLine()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample // why this type is empty
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(classDeclaration,
                                                                                     SyntaxKind.ClassDeclaration,
                                                                                     LanguageVersion.CSharp1);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that a comment trailing the type header line is treated as meaningful body trivia
    /// </summary>
    [TestMethod]
    public void HasMeaningfulBodyTriviaReturnsTrueWhenCommentTrailsHeaderLine()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample // why this type is empty
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp1);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulBodyTrivia(classDeclaration);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that an explicit language version below the minimum wins over a syntax tree that supports the conversion
    /// </summary>
    [TestMethod]
    public void ShouldReportWithExplicitVersionReturnsFalseBelowMinimumEvenWhenTreeSupportsIt()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp12);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport(classDeclaration,
                                                                                 SyntaxKind.ClassDeclaration,
                                                                                 LanguageVersion.CSharp12,
                                                                                 LanguageVersion.CSharp11);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that an explicit language version at the minimum wins over a syntax tree that predates the conversion
    /// </summary>
    [TestMethod]
    public void ShouldReportWithExplicitVersionReturnsTrueAtMinimumEvenWhenTreePredatesIt()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp11);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.ShouldReport(classDeclaration,
                                                                                 SyntaxKind.ClassDeclaration,
                                                                                 LanguageVersion.CSharp12,
                                                                                 LanguageVersion.CSharp12);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that an explicit language version below the record minimum prevents the conversion
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyWithExplicitVersionReturnsFalseBelowRecordMinimum()
    {
        var recordDeclaration = CoreSyntaxTestHelper.GetSingleNode<RecordDeclarationSyntax>("""
                                                                                            record Sample
                                                                                            {
                                                                                            }
                                                                                            """,
                                                                                            LanguageVersion.CSharp9);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(recordDeclaration,
                                                                                     SyntaxKind.RecordDeclaration,
                                                                                     LanguageVersion.CSharp9,
                                                                                     LanguageVersion.CSharp8);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that an explicit language version at the minimum still honors the meaningful-trivia guard
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyWithExplicitVersionReturnsFalseWhenBodyContainsCommentTrivia()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                              // keep
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp12);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(classDeclaration,
                                                                                     SyntaxKind.ClassDeclaration,
                                                                                     LanguageVersion.CSharp12,
                                                                                     LanguageVersion.CSharp12);

        Assert.IsFalse(result);
    }

    /// <summary>
    /// Verifies that an explicit language version at the minimum converts an empty declaration without trivia
    /// </summary>
    [TestMethod]
    public void CanConvertSafelyWithExplicitVersionReturnsTrueAtMinimum()
    {
        var classDeclaration = CoreSyntaxTestHelper.GetSingleNode<ClassDeclarationSyntax>("""
                                                                                          class Sample
                                                                                          {
                                                                                          }
                                                                                          """,
                                                                                          LanguageVersion.CSharp12);

        var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(classDeclaration,
                                                                                     SyntaxKind.ClassDeclaration,
                                                                                     LanguageVersion.CSharp12,
                                                                                     LanguageVersion.CSharp12);

        Assert.IsTrue(result);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text between a declaration's closing brace and its own semicolon, in
    /// the brace's trailing trivia or the semicolon's leading trivia, is found, under LF and CRLF line endings
    /// </summary>
    /// <param name="source">The declaration with trivia between its closing brace and its semicolon</param>
    [TestMethod]
    [Requirement("RH5110-005")]
    [Requirement("RH5404-004")]
    [DataRow("class C\n{\n    int _x;\n}\n// c\n;", DisplayName = "class, comment on a line of its own")]
    [DataRow("class C\n{\n    int _x;\n} // c\n;", DisplayName = "class, line comment behind the brace")]
    [DataRow("class C\n{\n    int _x;\n} /* c */;", DisplayName = "class, block comment in front of the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\n#endif\n;", DisplayName = "class, directive")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\nint _y;\n#endif\n;", DisplayName = "class, disabled text")]
    [DataRow("record R<T>(T A)\n{\n    int _x;\n}\n// c\n;", DisplayName = "record with a body")]
    [DataRow("enum E\n{\n    A,\n}\n// c\n;", DisplayName = "enum")]
    public void HasMeaningfulTriviaInFrontOfSemicolonReturnsTrueForTriviaBetweenClosingBraceAndSemicolon(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var declaration = GetSingleBaseTypeDeclaration(source.Replace("\n", endOfLine));

            var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon(declaration);

            Assert.IsTrue(result, $"Line ending: {(endOfLine == "\n" ? "LF" : "CRLF")}");
        }
    }

    /// <summary>
    /// Verifies the other side of the condition: a declaration without braces, whose semicolon is no semicolon behind a closing
    /// brace, is not matched even with a comment, a directive, or disabled text in front of its semicolon; neither is a braced
    /// declaration with only whitespace and line breaks in front of its semicolon, with a comment behind its semicolon, or
    /// without a semicolon. Checked under LF and CRLF line endings
    /// </summary>
    /// <param name="source">The declaration</param>
    [TestMethod]
    [Requirement("RH5110-005")]
    [Requirement("RH5404-004")]
    [DataRow("class C<T> where T : class\n// c\n;", DisplayName = "class without braces, comment on a line of its own")]
    [DataRow("class C<T> where T : class\n/* c */\n;", DisplayName = "class without braces, block comment on a line of its own")]
    [DataRow("record R<T>(T A) where T : class\n#if X\n#endif\n;", DisplayName = "record without braces, directive")]
    [DataRow("struct S<T> where T : class\n#if X\nint _y;\n#endif\n;", DisplayName = "struct without braces, disabled text")]
    [DataRow("interface I<T> where T : class\n// c\n;", DisplayName = "interface without braces, comment")]
    [DataRow("record struct Q<T>(T A) where T : class\n// c\n;", DisplayName = "record struct without braces, comment")]
    [DataRow("class C<T> where T : class\n;", DisplayName = "class without braces, no trivia")]
    [DataRow("class C\n{\n    int _x;\n}\n\n   ;", DisplayName = "class, only whitespace and line breaks in front of the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}; // c", DisplayName = "class, comment behind the semicolon")]
    [DataRow("class C\n{\n    int _x;\n} // c", DisplayName = "class without a semicolon")]
    public void HasMeaningfulTriviaInFrontOfSemicolonReturnsFalseWithoutTriviaBetweenAClosingBraceAndItsSemicolon(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var declaration = GetSingleBaseTypeDeclaration(source.Replace("\n", endOfLine));

            var result = EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon(declaration);

            Assert.IsFalse(result, $"Line ending: {(endOfLine == "\n" ? "LF" : "CRLF")}");
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the single type declaration, enum, or extension block from the source
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The declaration</returns>
    private static BaseTypeDeclarationSyntax GetSingleBaseTypeDeclaration(string source)
    {
        return CoreSyntaxTestHelper.ParseCompilationUnit(source)
                                   .DescendantNodes()
                                   .OfType<BaseTypeDeclarationSyntax>()
                                   .Single();
    }

    #endregion // Methods
}