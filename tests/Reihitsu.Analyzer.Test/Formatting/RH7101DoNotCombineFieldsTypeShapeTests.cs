using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7101DoNotCombineFieldsCodeFixProvider"/> on shapes the formatter refuses outside the reported
/// declaration: in a member on lines of its own, which neither withholds the fix nor changes what it writes, in a member that
/// shares a line with the declaration, and among the type's own tokens, which withhold it
/// </summary>
[TestClass]
public class RH7101DoNotCombineFieldsTypeShapeTests : BatchCodeFixTestsBase<RH7101DoNotCombineFieldsAnalyzer, RH7101DoNotCombineFieldsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment behind a binary operator in a method of the type, which the formatter
    /// refuses (FMT-UNSUP-011), does not withhold the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentBehindABinaryOperatorInAMethodDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _a, {|RH7101:_b|};

                                  int M(int x)
                                  {
                                      return x + /* c */ 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _a;
                                       private int _b;

                                       int M(int x)
                                       {
                                           return x + /* c */ 1;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a binary operator in a method of a nested type does not withhold the
    /// fix of a declaration of the outer type, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentBehindABinaryOperatorInANestedTypeDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _a, {|RH7101:_b|};

                                  class D
                                  {
                                      int M(int x)
                                      {
                                          return x + /* c */ 1;
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _a;
                                       private int _b;

                                       class D
                                       {
                                           int M(int x)
                                           {
                                               return x + /* c */ 1;
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a conditional group that holds the declaration and ends in front of a method with a
    /// refused comment does not withhold the fix, and the fix keeps both directives where they stand, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleConditionalGroupThatEndsInFrontOfAMethodWithARefusedCommentDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if !RELEASE
                                  private int _a, {|RH7101:_b|};
                              #endif
                                  int M(int x)
                                  {
                                      return x + /* c */ 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if !RELEASE
                                       private int _a;
                                       private int _b;
                                   #endif
                                       int M(int x)
                                       {
                                           return x + /* c */ 1;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a member in front of the declaration on its line that holds a comment the formatter
    /// refuses withholds the fix, and the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleMemberOnTheDeclarationsLineWithARefusedCommentWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _p = 1 + /* c */ 2; private int _x, {|RH7101:_y|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the same member on a line of its own does not withhold the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleMemberOnALineOfItsOwnWithARefusedCommentDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _p = 1 + /* c */ 2;
                                  private int _x, {|RH7101:_y|};
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _p = 1 + /* c */ 2;
                                       private int _x;
                                       private int _y;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment that the formatter refuses behind the keyword of the type withholds the fix,
    /// and the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleRefusedCommentAmongTheTypesOwnTokensWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class /* c */ C
                              {
                                  private int _a, {|RH7101:_b|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a refused shape among the type's own tokens on another line than the declaration — in an attribute argument
    /// of the type, in a default value of its parameter list, and in an argument of its base list — withholds the fix
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("[System.Obsolete(DiagnosticId = // name\n                 \"X\")]\nclass C\n{\n    private int _a, {|RH7101:_b|};\n}", DisplayName = "Attribute argument of the type")]
    [DataRow("class C(int x = /* c */ 1)\n{\n    private int _a, {|RH7101:_b|};\n\n    public int X => x;\n}", DisplayName = "Default value of the type's parameter")]
    [DataRow("class B(int x)\n{\n    public int X => x;\n}\n\nclass D() : B(1 + /* c */ 2)\n{\n    private int _a, {|RH7101:_b|};\n}", DisplayName = "Argument of the base list")]
    public async Task RefusedShapeAmongTheTypesOwnTokensWithholdsTheFix(string source)
    {
        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a refused shape in a member of any kind that stands on lines of its own does not withhold the fix, which
    /// splits the declaration and leaves the member as it stands, under LF and CRLF
    /// </summary>
    /// <param name="member">The member that holds the refused shape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("    int this[int i] => i + /* c */ 1;", DisplayName = "Indexer")]
    [DataRow("    event System.Action E\n    {\n        add\n        {\n            _a = 1 + /* c */ 2;\n        }\n        remove\n        {\n        }\n    }", DisplayName = "Event with accessors")]
    [DataRow("    C(int x)\n    {\n        _a = x + /* c */ 1;\n    }", DisplayName = "Constructor")]
    [DataRow("    ~C()\n    {\n        _a = 1 + /* c */ 2;\n    }", DisplayName = "Finalizer")]
    [DataRow("    public static int operator +(C c, int b) => b + /* c */ 1;", DisplayName = "Operator")]
    [DataRow("    public static implicit operator int(C c) => c._a + /* c */ 1;", DisplayName = "Conversion operator")]
    [DataRow("    delegate void D(int x = /* c */ 1);", DisplayName = "Delegate")]
    [DataRow("    void M()\n    {\n        #region Body\n        _a = 1;\n        #endregion\n    }", DisplayName = "Region inside a method")]
    [DataRow("    struct S\n    {\n        int M(int x) => x + /* c */ 1;\n    }", DisplayName = "Nested struct")]
    public async Task RefusedShapeInAMemberOfEveryKindOnLinesOfItsOwnDoesNotWithholdTheFix(string member)
    {
        var source = $"class C\n{{\n    private int _a, {{|RH7101:_b|}};\n\n{member}\n}}";
        var fixedSource = $"class C\n{{\n    private int _a;\n    private int _b;\n\n{member}\n}}";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a refused comment in a method on lines of its own does not withhold the fix in every kind of type the fix
    /// splits a declaration of
    /// </summary>
    /// <param name="keyword">The keyword of the type</param>
    /// <param name="modifiers">The modifiers of the declaration and of the method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("struct", "private")]
    [DataRow("record", "private")]
    [DataRow("record struct", "private")]
    [DataRow("interface", "private static")]
    public async Task RefusedCommentInAMethodDoesNotWithholdTheFixInEveryTypeKind(string keyword, string modifiers)
    {
        var source = $$"""
                       {{keyword}} T
                       {
                           {{modifiers}} int _x, {|RH7101:_y|};

                           {{modifiers}} int M(int x)
                           {
                               return x + /* c */ 1;
                           }
                       }
                       """;
        var fixedSource = $$"""
                            {{keyword}} T
                            {
                                {{modifiers}} int _x;
                                {{modifiers}} int _y;

                                {{modifiers}} int M(int x)
                                {
                                    return x + /* c */ 1;
                                }
                            }
                            """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a refused comment in an extension block of a static class does not withhold the fix of a combined static
    /// field of the class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    public async Task RefusedCommentInAnExtensionBlockDoesNotWithholdTheFixOfAStaticField()
    {
        const string source = """
                              static class E
                              {
                                  private static int _a, {|RH7101:_b|};

                                  extension(int i)
                                  {
                                      public int M() => i + /* c */ 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   static class E
                                   {
                                       private static int _a;
                                       private static int _b;

                                       extension(int i)
                                       {
                                           public int M() => i + /* c */ 1;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that in a type written on one line, a method behind the declaration on its line that holds a refused comment
    /// withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    public async Task MethodWithARefusedCommentInATypeOnOneLineWithholdsTheFix()
    {
        await VerifyNoCodeFixIsOffered("class C { private int _a, {|RH7101:_b|}; int M(int x) { return x + /* c */ 1; } }");
    }

    /// <summary>
    /// Verifies that a member with a refused comment that shares the declaration's line withholds the fix whatever stands in the
    /// gap without starting a line: a comment on one line or a comment that spans lines, in front of the declaration or behind
    /// it, or nothing behind it
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("class C\n{\n    private int _p = 1 + /* c */ 2; /* d */ private int _x, {|RH7101:_y|};\n}", DisplayName = "Comment on one line in front")]
    [DataRow("class C\n{\n    private int _p = 1 + /* c */ 2; /* d\n    */ private int _x, {|RH7101:_y|};\n}", DisplayName = "Comment that spans lines in front")]
    [DataRow("class C\n{\n    private int _x, {|RH7101:_y|}; private int _q = 1 + /* c */ 2;\n}", DisplayName = "Nothing behind")]
    [DataRow("class C\n{\n    private int _x, {|RH7101:_y|}; /** d */ private int _q = 1 + /* c */ 2;\n}", DisplayName = "Documentation comment on one line behind")]
    [DataRow("class C\n{\n    private int _x, {|RH7101:_y|}; /* d\n    */ private int _q = 1 + /* c */ 2;\n}", DisplayName = "Comment that spans lines behind")]
    public async Task MemberWithARefusedCommentThatSharesTheDeclarationsLineWithholdsTheFix(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a documentation-style comment on one line in front of the declaration, behind a member on its line that holds
    /// a refused comment, withholds the fix when documentation comments are not parsed: the comment is an ordinary comment that
    /// does not start a line, so the member shares the declaration's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    public async Task DocumentationStyleCommentInFrontBehindAMemberWithARefusedCommentWithholdsTheFixInDocumentationModeNone()
    {
        await VerifyNoCodeFixIsOffered("class C\n{\n    private int _p = 1 + /* c */ 2; /** d */ private int _x, {|RH7101:_y|};\n}",
                                       DocumentationMode.None);
    }

    /// <summary>
    /// Verifies that a line comment behind a member with a refused comment ends the member's line, so the member does not share
    /// the declaration's line and does not withhold the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task LineCommentBehindAMemberWithARefusedCommentInFrontDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _p = 1 + /* c */ 2; // d
                                  private int _x, {|RH7101:_y|};
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _p = 1 + /* c */ 2; // d
                                       private int _x;
                                       private int _y;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a single-line documentation-style comment behind the declaration ends its line, so the member behind it with
    /// a refused comment does not share the declaration's line and does not withhold the fix, in every documentation mode, under
    /// LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    public async Task SingleLineDocumentationStyleCommentBehindTheDeclarationEndsItsLine(DocumentationMode documentationMode)
    {
        const string source = "class C\n{\n    private int _x, _y; /// d\n    private int _q = 1 + /* c */ 2;\n}";
        const string fixedSource = "class C\n{\n    private int _x;\n    private int _y; /// d\n    private int _q = 1 + /* c */ 2;\n}";

        await AssertSingleFixUnderBothLineEndings(source, fixedSource, "_y", documentationMode);
    }

    /// <summary>
    /// Verifies that a member with a refused comment inside a conditional group behind the declaration does not withhold the fix:
    /// the directive starts a line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task MemberWithARefusedCommentInAConditionalGroupBehindTheDeclarationDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _x, {|RH7101:_y|};
                              #if !X
                                  private int _q = 1 + /* c */ 2;
                              #endif
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _x;
                                       private int _y;
                                   #if !X
                                       private int _q = 1 + /* c */ 2;
                                   #endif
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside a method that shares its line with the declaration, with another member between the two,
    /// withholds the fix, which would split the line: a comment that RH5104 reports stands on a line that the fix would change,
    /// so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentInAMemberInFrontOfTheMemberInFrontWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int x) { return x + /* c */ 1; } private int _p; private int _x, {|RH7101:_y|};
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a documentation comment on a line of its own in front of a member with a refused comment behind the
    /// declaration does not withhold the fix and stays in front of the member it documents, in every documentation mode, under
    /// LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    public async Task DocumentationCommentOfAMemberWithARefusedCommentBehindTheDeclarationStaysWithItsMember(DocumentationMode documentationMode)
    {
        const string source = "class C\n{\n    private int _x, _y;\n    /// <summary>q</summary>\n    private int _q = 1 + /* c */ 2;\n}";
        const string fixedSource = "class C\n{\n    private int _x;\n    private int _y;\n    /// <summary>q</summary>\n    private int _q = 1 + /* c */ 2;\n}";

        await AssertSingleFixUnderBothLineEndings(source, fixedSource, "_y", documentationMode);
    }

    /// <summary>
    /// Verifies that directives whose partner stands in a member with a refused comment on lines of its own do not withhold the
    /// fix, and the fix keeps every directive where it stands: an <c>#else</c> with disabled text and an <c>#endif</c> in front of
    /// the member behind, an <c>#endregion</c> in front of the member behind, an <c>#endregion</c> in front of the declaration whose
    /// <c>#region</c> stands in front of the member in front, and a <c>#pragma warning disable</c> in front of the member in front
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <param name="fixedSource">The expected text after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("class C\n{\n#if !RELEASE\n    private int _a, {|RH7101:_b|};\n#else\n    private long _a, _b;\n#endif\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}",
             "class C\n{\n#if !RELEASE\n    private int _a;\n    private int _b;\n#else\n    private long _a, _b;\n#endif\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}",
             DisplayName = "Else and endif in front of the member behind")]
    [DataRow("class C\n{\n    #region Fields\n\n    private int _a, {|RH7101:_b|};\n\n    #endregion\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}",
             "class C\n{\n    #region Fields\n\n    private int _a;\n    private int _b;\n\n    #endregion\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n}",
             DisplayName = "Endregion in front of the member behind")]
    [DataRow("class C\n{\n    #region Methods\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    #endregion\n\n    private int _a, {|RH7101:_b|};\n}",
             "class C\n{\n    #region Methods\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    #endregion\n\n    private int _a;\n    private int _b;\n}",
             DisplayName = "Region in front of the member in front")]
    [DataRow("class C\n{\n#pragma warning disable CS0169\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    private int _a, {|RH7101:_b|};\n#pragma warning restore CS0169\n}",
             "class C\n{\n#pragma warning disable CS0169\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    private int _a;\n    private int _b;\n#pragma warning restore CS0169\n}",
             DisplayName = "Pragma in front of the member in front")]
    public async Task DirectiveWhosePartnerStandsInFrontOfAMemberWithARefusedCommentDoesNotWithholdTheFix(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment in the declaration's leading trivia behind a method with a refused comment, and a comment in front
    /// of the type's closing brace behind such a method, do not withhold the fix
    /// </summary>
    /// <param name="source">The source text with markup</param>
    /// <param name="fixedSource">The expected text after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("class C\n{\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    // c\n    private int _a, {|RH7101:_b|};\n}",
             "class C\n{\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    // c\n    private int _a;\n    private int _b;\n}",
             DisplayName = "Comment in front of the declaration")]
    [DataRow("class C\n{\n    private int _a, {|RH7101:_b|};\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    // end\n}",
             "class C\n{\n    private int _a;\n    private int _b;\n\n    int M(int x)\n    {\n        return x + /* c */ 1;\n    }\n\n    // end\n}",
             DisplayName = "Comment in front of the closing brace")]
    public async Task CommentNextToAMethodWithARefusedCommentDoesNotWithholdTheFix(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that Fix All splits two declarations on one line in a type whose method holds a refused comment, in one iteration,
    /// and that applying the single fixes one after another gives the same result, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllSplitsTwoDeclarationsOnOneLineInATypeWhoseMethodHoldsARefusedComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  private int _a, {|RH7101:_b|}; private int _c, {|RH7101:_d|};

                                  int M(int x)
                                  {
                                      return x + /* c */ 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       private int _a;
                                       private int _b;
                                       private int _c;
                                       private int _d;

                                       int M(int x)
                                       {
                                           return x + /* c */ 1;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the line break behind a comment that spans several lines behind the type's opening brace
    /// belongs to a member on lines of its own, and the comment does not withhold the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleLineBreakOfAMemberBehindACommentOverSeveralLinesDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              { /* p
                                   q */ /** e */
                                  private int _a;
                                  private int _b, {|RH7101:_c|};
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   { /* p
                                        q */ /** e */
                                       private int _a;
                                       private int _b;
                                       private int _c;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a member off the declaration's lines does not withhold the fix when it holds the line break behind a comment
    /// that spans several lines, and that the fix changes nothing in front of the declaration, under LF and CRLF. The last rows hold
    /// no code behind the comment without the member
    /// </summary>
    /// <param name="front">The text between the type's name and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("{ /* p\n   q */ /// <summary>x</summary>\n    int a;\n    ", DisplayName = "Documentation comment that ends its line")]
    [DataRow("{ /* p\n   q */ /* r */ /** e */\n    int a;\n    ", DisplayName = "Another comment between the two")]
    [DataRow("{ /* p\n   q */ int a;\n    ", DisplayName = "Code of the member left out")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    int b;\n    ", DisplayName = "Two members left out")]
    [DataRow("{ /* p\n   q */ /* d */\n    int a;\n    ", DisplayName = "Ordinary comment instead of the documentation comment")]
    [DataRow("{ /* p */ /** e */\n    int a;\n    ", DisplayName = "First comment on one line")]
    [DataRow("{ /** p\n    q */ /** e */\n    int a;\n    ", DisplayName = "Both comments on the member left out")]
    [DataRow("{\n    int a; /* p\n   q */ /** e */\n    int b;\n    ", DisplayName = "Comment of a member left out")]
    public async Task MemberBehindACommentOverSeveralLinesDoesNotWithholdTheFix(string front)
    {
        await VerifyMemberInFrontDoesNotWithholdTheFix(front);
    }

    /// <summary>
    /// Verifies that a member off the declaration's lines and behind a comment that spans several lines does not withhold the fix
    /// when the declaration has a line break of its own in front of it, and that the fix changes nothing in front of the
    /// declaration, under LF and CRLF
    /// </summary>
    /// <param name="front">The text between the type's name and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n\n    ", DisplayName = "Blank line in front of the declaration")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    // k\n    ", DisplayName = "Line comment in front of the declaration")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n#pragma warning disable CS0169\n    ", DisplayName = "Directive in front of the declaration")]
    public async Task MemberBehindACommentOverSeveralLinesInFrontOfALineBreakOfTheDeclarationDoesNotWithholdTheFix(string front)
    {
        await VerifyMemberInFrontDoesNotWithholdTheFix(front);
    }

    /// <summary>
    /// Verifies that a member behind a comment that spans several lines does not withhold the fix when another member shares the
    /// declaration's line, under LF and CRLF
    /// </summary>
    /// <param name="front">The text between the type's name and the member on the declaration's line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    ", DisplayName = "Member in front on a line of its own")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a; ", DisplayName = "Three members on one line")]
    public async Task MemberBehindACommentOverSeveralLinesDoesNotWithholdTheFixBehindAMemberOnTheDeclarationsLine(string front)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine($"class C\n{front}int y; int c, {{|RH7101:d|}};\n}}",
                                             $"class C\n{front}int y;\n    int c;\n    int d;\n}}",
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that Fix All splits every declaration of a type in which a member behind a comment that spans several lines holds the
    /// line break, in one iteration, and that the single fixes, applied one after another, give the same result, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllSplitsEveryDeclarationOfATypeWithAMemberBehindACommentOverSeveralLines(string endOfLine)
    {
        await VerifyFixAllInOneIterationWithEndOfLine("class C\n{ /* p\n   q */ /** e */\n    int a;\n    int c, {|RH7101:d|};\n    int f, {|RH7101:g|};\n}",
                                                      "class C\n{ /* p\n   q */ /** e */\n    int a;\n    int c;\n    int d;\n    int f;\n    int g;\n}",
                                                      endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays withheld for a comment that spans several lines on the last line of the declaration or of a member
    /// behind it on that line, because the fix would change a line on which the comment stands, under LF and CRLF
    /// </summary>
    /// <param name="behind">The text behind the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow(" /* p\n       q */ /** e */\n    int a;\n}", DisplayName = "Behind the declaration")]
    [DataRow(" int z; /* p\n       q */ /** e */\n    int a;\n}", DisplayName = "Behind a member on the declaration's line")]
    public async Task CommentOverSeveralLinesOnTheDeclarationsLastLineWithholdsTheFix(string behind)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine($"class C\n{{\n    int c, {{|RH7101:d|}};{behind}", endOfLine));
        }
    }

    /// <summary>
    /// Verifies the other side: a member that shares a line with the declaration and holds code behind the closing line of a comment
    /// that spans several lines withholds the fix, also behind a member on lines of its own that holds the line break behind another
    /// such comment, under LF and CRLF. Inside the method, the comment stands on no line the fix would change, so the refused shape
    /// alone withholds the fix there
    /// </summary>
    /// <param name="members">The text between the type's name and the end of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7101-008")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    void M()\n    {\n        /* r\n           s */ M();\n    } int c, {|RH7101:d|};\n}", DisplayName = "Inside a method in front")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    int c, {|RH7101:d|}; void M()\n    {\n        /* r\n           s */ M();\n    }\n}", DisplayName = "Inside a method behind")]
    [DataRow("{ /* p\n   q */ /** e */\n    int a;\n    /* r\n       s */ int y; int c, {|RH7101:d|};\n}", DisplayName = "In front of the member in front")]
    public async Task MemberOnTheDeclarationsLineWithCodeBehindACommentOverSeveralLinesWithholdsTheFix(string members)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine($"class C\n{members}", endOfLine));
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Applies the fix of the declaration whose declarator has the given name, under LF and under CRLF, with the syntax tree parsed
    /// in the given documentation mode, and asserts the document's text after the fix, with the document's line ending kept
    /// </summary>
    /// <param name="source">Source text without markup, with LF line endings</param>
    /// <param name="fixedSource">Expected text after the fix, with LF line endings</param>
    /// <param name="reportedDeclaratorName">Name of the declarator the diagnostic is reported on</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertSingleFixUnderBothLineEndings(string source,
                                                                  string fixedSource,
                                                                  string reportedDeclaratorName,
                                                                  DocumentationMode documentationMode)
    {
        Assert.AreEqual(fixedSource,
                        await ApplyFixOfDeclarationAsync(source, reportedDeclaratorName, documentationMode),
                        "Unexpected fix result under LF line endings.");
        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedSource),
                        await ApplyFixOfDeclarationAsync(NormalizeToCarriageReturnLineFeed(source), reportedDeclaratorName, documentationMode),
                        "Unexpected fix result under CRLF line endings.");
    }

    /// <summary>
    /// Applies the one fix offered for the declaration whose declarator has the given name
    /// </summary>
    /// <param name="source">Source text without markup</param>
    /// <param name="reportedDeclaratorName">Name of the declarator the diagnostic is reported on</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>The document's text after the fix</returns>
    private static async Task<string> ApplyFixOfDeclarationAsync(string source, string reportedDeclaratorName, DocumentationMode documentationMode)
    {
        var actions = await GetCodeFixActionsAsync(source,
                                                   RH7101DoNotCombineFieldsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<VariableDeclaratorSyntax>()
                                                               .Single(declarator => declarator.Identifier.ValueText == reportedDeclaratorName)
                                                               .Identifier
                                                               .GetLocation(),
                                                   documentationMode);

        Assert.HasCount(1, actions, "Exactly one fix must be offered for the declaration.");

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var changedDocument = operations.OfType<ApplyChangesOperation>()
                                        .Single()
                                        .ChangedSolution
                                        .Projects
                                        .Single()
                                        .Documents
                                        .Single();

        return (await changedDocument.GetTextAsync(CancellationToken.None)).ToString();
    }

    /// <summary>
    /// Verifies that the text in front of the declaration does not withhold the fix, and that the fix changes nothing in it, under
    /// LF and CRLF
    /// </summary>
    /// <param name="front">The text between the type's name and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyMemberInFrontDoesNotWithholdTheFix(string front)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine($"class C\n{front}int c, {{|RH7101:d|}};\n}}",
                                             $"class C\n{front}int c;\n    int d;\n}}",
                                             endOfLine);
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int firstFieldA, {|#0:secondFieldA|};

                                    private int firstFieldB, {|#1:secondFieldB|};

                                    int M(int x)
                                    {
                                        return x + /* c */ 1;
                                    }
                                }
                                """;

        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private int firstFieldA;
                                     private int secondFieldA;

                                     private int firstFieldB;
                                     private int secondFieldB;

                                     int M(int x)
                                     {
                                         return x + /* c */ 1;
                                     }
                                 }
                                 """;

        // Two combined declarations in a type whose method holds a comment the formatter refuses: the method stands on lines of
        // its own and withholds neither fix, so Fix All splits both declarations in one pass
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7101DoNotCombineFieldsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}