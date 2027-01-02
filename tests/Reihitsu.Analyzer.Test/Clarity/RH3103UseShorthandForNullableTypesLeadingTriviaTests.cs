using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3103UseShorthandForNullableTypesCodeFixProvider"/> on the comments, documentation comments,
/// and directives in front of the replaced type: what stands in front of the replaced name stays as written and does not
/// withhold the fix, and what stands inside it, or documents nothing, does
/// </summary>
[TestClass]
public class RH3103UseShorthandForNullableTypesLeadingTriviaTests : BatchCodeFixTestsBase<RH3103UseShorthandForNullableTypesAnalyzer, RH3103UseShorthandForNullableTypesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix is offered for a field without a modifier, a field with one, and a parameter below a
    /// comment line, and that it keeps every comment line as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixIsOfferedBelowACommentLineWithAndWithoutAModifierInFrontOfTheType(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    // note
                                    {|RH3103:Nullable<int>|} _a;

                                    // note
                                    private {|RH3103:Nullable<int>|} _b;

                                    void M(
                                        // note
                                        {|RH3103:Nullable<int>|} c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     // note
                                     int? _a;

                                     // note
                                     private int? _b;

                                     void M(
                                         // note
                                         int? c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH3103-005: a comment, a documentation comment of the field, or a directive in front of
    /// the name does not withhold the fix, and the lines above stay as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheLinesInFrontOfTheNameOfTheSpecExample(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    // a
                                    {|RH3103:Nullable<int>|} _a;

                                    /// <summary>B</summary>
                                    {|RH3103:Nullable<int>|} _b;

                                #pragma warning disable CS0169
                                    {|RH3103:Nullable<int>|} _c;
                                #pragma warning restore CS0169

                                    void M(
                                        /* d */
                                        {|RH3103:Nullable<int>|} d)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     // a
                                     int? _a;

                                     /// <summary>B</summary>
                                     int? _b;

                                 #pragma warning disable CS0169
                                     int? _c;
                                 #pragma warning restore CS0169

                                     void M(
                                         /* d */
                                         int? d)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an ordinary comment above a field type that starts its line does not withhold the fix and stays as
    /// written, for each kind of comment and each place above the type, with the document's line ending
    /// </summary>
    /// <param name="inFront">Text in front of the type, from the start of its line or an earlier one</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    // line\n    ", "\n", DisplayName = "Single-line comment, LF")]
    [DataRow("    // line\n    ", "\r\n", DisplayName = "Single-line comment, CRLF")]
    [DataRow("    /* block */\n    ", "\n", DisplayName = "Block comment, LF")]
    [DataRow("    /* block */\n    ", "\r\n", DisplayName = "Block comment, CRLF")]
    [DataRow("    /* block\n       lines */\n    ", "\n", DisplayName = "Block comment over several lines, LF")]
    [DataRow("    /* block\n       lines */\n    ", "\r\n", DisplayName = "Block comment over several lines, CRLF")]
    [DataRow("    /* mixed */ // line\n    ", "\n", DisplayName = "Block and single-line comment on one line, LF")]
    [DataRow("    /* mixed */ // line\n    ", "\r\n", DisplayName = "Block and single-line comment on one line, CRLF")]
    [DataRow("    /*** banner ***/\n    ", "\n", DisplayName = "Banner comment, LF")]
    [DataRow("    /*** banner ***/\n    ", "\r\n", DisplayName = "Banner comment, CRLF")]
    [DataRow("    // above\n\n    ", "\n", DisplayName = "Blank line between the comment and the type, LF")]
    [DataRow("    // above\n\n    ", "\r\n", DisplayName = "Blank line between the comment and the type, CRLF")]
    [DataRow("        // wrong column\n    ", "\n", DisplayName = "Comment in another column, LF")]
    [DataRow("        // wrong column\n    ", "\r\n", DisplayName = "Comment in another column, CRLF")]
    [DataRow("    private // behind\n        ", "\n", DisplayName = "Comment behind a modifier, LF")]
    [DataRow("    private // behind\n        ", "\r\n", DisplayName = "Comment behind a modifier, CRLF")]
    [DataRow("    private\n        // below\n        ", "\n", DisplayName = "Comment below a modifier, LF")]
    [DataRow("    private\n        // below\n        ", "\r\n", DisplayName = "Comment below a modifier, CRLF")]
    [DataRow("    [Obsolete]\n    // below\n    ", "\n", DisplayName = "Comment below an attribute list, LF")]
    [DataRow("    [Obsolete]\n    // below\n    ", "\r\n", DisplayName = "Comment below an attribute list, CRLF")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheOrdinaryCommentsInFrontOfAFieldTypeAsWritten(string inFront, string endOfLine)
    {
        await VerifyFixKeepsTheTextInFrontOfAFieldType(inFront, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment that documents the field does not withhold the fix and stays as written,
    /// above the type and on its line, with the document's line ending
    /// </summary>
    /// <param name="inFront">Text in front of the type, from the start of its line or an earlier one</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    /// <summary>\n    /// Doc\n    /// </summary>\n    ", "\n", DisplayName = "Single-line documentation comment, LF")]
    [DataRow("    /// <summary>\n    /// Doc\n    /// </summary>\n    ", "\r\n", DisplayName = "Single-line documentation comment, CRLF")]
    [DataRow("    /** <summary>Doc</summary> */\n    ", "\n", DisplayName = "Delimited documentation comment, LF")]
    [DataRow("    /** <summary>Doc</summary> */\n    ", "\r\n", DisplayName = "Delimited documentation comment, CRLF")]
    [DataRow("    /** <summary>Doc</summary> */ ", "\n", DisplayName = "Delimited documentation comment on the line of the type, LF")]
    [DataRow("    /** <summary>Doc</summary> */ ", "\r\n", DisplayName = "Delimited documentation comment on the line of the type, CRLF")]
    [DataRow("    /** <summary>Doc</summary>\n     */ ", "\n", DisplayName = "Delimited documentation comment that ends on the line of the type, LF")]
    [DataRow("    /** <summary>Doc</summary>\n     */ ", "\r\n", DisplayName = "Delimited documentation comment that ends on the line of the type, CRLF")]
    [DataRow("    int _c; /// <summary>Doc</summary>\n    ", "\n", DisplayName = "Documentation comment behind the code of the line above, LF")]
    [DataRow("    int _c; /// <summary>Doc</summary>\n    ", "\r\n", DisplayName = "Documentation comment behind the code of the line above, CRLF")]
    [DataRow("    /// <summary>Doc</summary>\n    // note\n    ", "\n", DisplayName = "Ordinary comment below the documentation comment, LF")]
    [DataRow("    /// <summary>Doc</summary>\n    // note\n    ", "\r\n", DisplayName = "Ordinary comment below the documentation comment, CRLF")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheDocumentationCommentOfAFieldInFrontOfItsTypeAsWritten(string inFront, string endOfLine)
    {
        await VerifyFixKeepsTheTextInFrontOfAFieldType(inFront, endOfLine);
    }

    /// <summary>
    /// Verifies that a directive, with or without disabled text, above a field type that starts its line does not
    /// withhold the fix and stays as written, with the document's line ending
    /// </summary>
    /// <param name="inFront">Text in front of the type, from the start of its line or an earlier one</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning disable CS0169\n    ", "\n", DisplayName = "#pragma, LF")]
    [DataRow("#pragma warning disable CS0169\n    ", "\r\n", DisplayName = "#pragma, CRLF")]
    [DataRow("#nullable disable\n    ", "\n", DisplayName = "#nullable, LF")]
    [DataRow("#nullable disable\n    ", "\r\n", DisplayName = "#nullable, CRLF")]
    [DataRow("    /// <summary>Doc</summary>\n#pragma warning disable CS0169\n    ", "\n", DisplayName = "#pragma below a documentation comment, LF")]
    [DataRow("    /// <summary>Doc</summary>\n#pragma warning disable CS0169\n    ", "\r\n", DisplayName = "#pragma below a documentation comment, CRLF")]
    [DataRow("    #region Fields\n\n    #endregion\n\n    ", "\n", DisplayName = "#region with its #endregion, LF")]
    [DataRow("    #region Fields\n\n    #endregion\n\n    ", "\r\n", DisplayName = "#region with its #endregion, CRLF")]
    [DataRow("    #region Empty\n    #endregion\n\n    // note\n    ", "\n", DisplayName = "#region and a comment, LF")]
    [DataRow("    #region Empty\n    #endregion\n\n    // note\n    ", "\r\n", DisplayName = "#region and a comment, CRLF")]
    [DataRow("#if NEVER\n    int _never;\n#endif\n    ", "\n", DisplayName = "Disabled text and #endif, LF")]
    [DataRow("#if NEVER\n    int _never;\n#endif\n    ", "\r\n", DisplayName = "Disabled text and #endif, CRLF")]
    [DataRow("    private\n#pragma warning disable CS0169\n        ", "\n", DisplayName = "#pragma below a modifier, LF")]
    [DataRow("    private\n#pragma warning disable CS0169\n        ", "\r\n", DisplayName = "#pragma below a modifier, CRLF")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheDirectivesInFrontOfAFieldTypeAsWritten(string inFront, string endOfLine)
    {
        await VerifyFixKeepsTheTextInFrontOfAFieldType(inFront, endOfLine);
    }

    /// <summary>
    /// Verifies that the opening directive of the region that holds the field does not withhold the fix and stays as
    /// written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheRegionThatHoldsTheFieldAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    #region Fields

                                    {|RH3103:Nullable<int>|} _n;

                                    #endregion // Fields
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     #region Fields

                                     int? _n;

                                     #endregion // Fields
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional directive in front of a field type in the active branch does not withhold the fix,
    /// and that the directives and the disabled branch stay as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheConditionalGroupAroundAFieldTypeInItsActiveBranchAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                #if !NEVER
                                    {|RH3103:Nullable<int>|} _a;
                                #endif

                                    private
                                #if !NEVER
                                        {|RH3103:Nullable<int>|}
                                #else
                                        long
                                #endif
                                        _b;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                 #if !NEVER
                                     int? _a;
                                 #endif

                                     private
                                 #if !NEVER
                                         int?
                                 #else
                                         long
                                 #endif
                                         _b;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in front of each written form of the name does not withhold the fix and stays as
    /// written, with the document's line ending
    /// </summary>
    /// <param name="name">Name under test, with markup</param>
    /// <param name="fixedName">Type the fix writes</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3103:System.Nullable<int>|}", "int?", "\n", DisplayName = "Dotted name, LF")]
    [DataRow("{|RH3103:System.Nullable<int>|}", "int?", "\r\n", DisplayName = "Dotted name, CRLF")]
    [DataRow("{|RH3103:global::System.Nullable<int>|}", "int?", "\n", DisplayName = "Dotted name behind global::, LF")]
    [DataRow("{|RH3103:global::System.Nullable<int>|}", "int?", "\r\n", DisplayName = "Dotted name behind global::, CRLF")]
    [DataRow("S::{|RH3103:Nullable<int>|}", "int?", "\n", DisplayName = "Alias-qualified name, LF")]
    [DataRow("S::{|RH3103:Nullable<int>|}", "int?", "\r\n", DisplayName = "Alias-qualified name, CRLF")]
    [DataRow("{|RH3103:Nullable<int>|}[]", "int?[]", "\n", DisplayName = "Array element type, LF")]
    [DataRow("{|RH3103:Nullable<int>|}[]", "int?[]", "\r\n", DisplayName = "Array element type, CRLF")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheCommentLineInFrontOfEachNameForm(string name, string fixedName, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         using S = System;

                         class C
                         {
                             // c
                             {{name}} _n;
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          using S = System;

                          class C
                          {
                              // c
                              {{fixedName}} _n;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line and a documentation comment in front of the type of an interface property do not
    /// withhold the fix and stay as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheLineInFrontOfAnInterfacePropertyTypeAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                interface I
                                {
                                    // c
                                    {|RH3103:Nullable<int>|} A { get; }

                                    /// <summary>
                                    /// Doc
                                    /// </summary>
                                    {|RH3103:Nullable<int>|} B { get; }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 interface I
                                 {
                                     // c
                                     int? A { get; }

                                     /// <summary>
                                     /// Doc
                                     /// </summary>
                                     int? B { get; }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line and a directive in front of the type of a local variable do not withhold the fix
    /// and stay as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheLineInFrontOfALocalVariableTypeAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        // c
                                        {|RH3103:Nullable<int>|} a = 1;
                                #pragma warning disable CS0219
                                        {|RH3103:Nullable<int>|} b = 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         // c
                                         int? a = 1;
                                 #pragma warning disable CS0219
                                         int? b = 2;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over the first and a later parameter keeps the comment line in front of each type as
    /// written, in one iteration, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllKeepsTheLinesInFrontOfSeveralParameterTypesAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(
                                        /*** a ***/
                                        {|RH3103:Nullable<int>|} a,
                                        // b
                                        {|RH3103:Nullable<int>|} b,
                                        // c
                                        {|RH3103:Nullable<int>|} c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M(
                                         /*** a ***/
                                         int? a,
                                         // b
                                         int? b,
                                         // c
                                         int? c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in front of a type inside <c>typeof</c> does not withhold the fix and stays as
    /// written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheLineInFrontOfATypeInTypeofAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    Type M() => typeof(
                                        // c
                                        {|RH3103:Nullable<int>|});
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     Type M() => typeof(
                                         // c
                                         int?);
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in front of the target of a using alias does not withhold the fix and stays as
    /// written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheLineInFrontOfAUsingAliasTargetAsWritten(string endOfLine)
    {
        const string testData = """
                                using N =
                                    // c
                                    {|RH3103:System.Nullable<int>|};

                                class C
                                {
                                    N _n;
                                }
                                """;
        const string fixedData = """
                                 using N =
                                     // c
                                     int?;

                                 class C
                                 {
                                     N _n;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment line in front of a type argument is in front of the inner name and inside the outer one:
    /// the inner type is fixed, the outer one stays reported without a fix, and the comment stays as written, with the
    /// document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task CommentInFrontOfANestedTypeWithholdsOnlyTheFixOfTheOuterType(string endOfLine)
    {
        const string testData = """
                                using System;

                                struct S<T>
                                {
                                }

                                class C
                                {
                                    {|RH3103:Nullable<S<
                                        // inner
                                        {|RH3103:Nullable<int>|}>>|} _n;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 struct S<T>
                                 {
                                 }

                                 class C
                                 {
                                     {|RH3103:Nullable<S<
                                         // inner
                                         int?>>|} _n;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that a comment line in front of a type in a hole of an interpolated string that spans lines does not
    /// withhold the fix and stays as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheCommentLineInsideAnInterpolatedStringAsWritten(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() => {
                                        // hole
                                        {|RH3103:Nullable<int>|} a = 1; return a.Value; })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $"""
                                         {F(() => {
                                         // hole
                                         int? a = 1; return a.Value; })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that documents nothing, on the line of the name inside an interpolated
    /// string that spans lines, where RH5104 does not report it, withholds the fix where documentation comments are
    /// parsed, and that the fix keeps it where they are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentInFrontOfTheNameInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() => { /** a */ {|RH3103:Nullable<int>|} a = 1; return a.Value; })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $"""
                                         {F(() => { /** a */ int? a = 1; return a.Value; })}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testData);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a documentation comment line in front of a parameter type, which documents nothing, withholds the
    /// fix where documentation comments are parsed, and that the fix keeps it as written where they are not
    /// </summary>
    /// <param name="comment">Comment that documents nothing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// nothing", DisplayName = "Single-line documentation comment")]
    [DataRow("/** nothing */", DisplayName = "Delimited documentation comment")]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentLineInFrontOfAParameterTypeFollowsTheDocumentationMode(string comment)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             void M(
                                 {{comment}}
                                 {|RH3103:Nullable<int>|} a)
                             {
                             }
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          class C
                          {
                              void M(
                                  {{comment}}
                                  int? a)
                              {
                              }
                          }
                          """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testData);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a documentation comment line in front of the type of a local variable, which documents nothing,
    /// withholds the fix where documentation comments are parsed, and that the fix keeps it as written where they are
    /// not
    /// </summary>
    /// <param name="comment">Comment that documents nothing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// nothing", DisplayName = "Single-line documentation comment")]
    [DataRow("/** nothing */", DisplayName = "Delimited documentation comment")]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentLineInFrontOfALocalVariableTypeFollowsTheDocumentationMode(string comment)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             void M()
                             {
                                 {{comment}}
                                 {|RH3103:Nullable<int>|} a = 1;
                             }
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          class C
                          {
                              void M()
                              {
                                  {{comment}}
                                  int? a = 1;
                              }
                          }
                          """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testData);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a field type that does not document the field withholds the
    /// fix, under LF and CRLF
    /// </summary>
    /// <param name="field">Lines of the field, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    [Obsolete]\n    /// nothing\n    {|RH3103:Nullable<int>|} _n;", DisplayName = "Behind an attribute list")]
    [DataRow("    private\n        /** nothing */\n        {|RH3103:Nullable<int>|} _n;", DisplayName = "Behind a modifier")]
    [DataRow("    private /** nothing */\n        {|RH3103:Nullable<int>|} _n;", DisplayName = "Behind a modifier on its line")]
    [DataRow("    /// <summary>Detached</summary>\n    // between\n    /// <summary>Doc</summary>\n    {|RH3103:Nullable<int>|} _n;", DisplayName = "Detached by an ordinary comment")]
    [DataRow("    /// <summary>Detached</summary>\n#pragma warning disable CS0169\n    /// <summary>Doc</summary>\n    {|RH3103:Nullable<int>|} _n;", DisplayName = "Detached by a directive")]
    [DataRow("    private\n        /** nothing */\n        S::{|RH3103:Nullable<int>|} _n;", DisplayName = "In front of an alias")]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentThatDocumentsNothingInFrontOfAFieldTypeWithholdsTheFix(string field)
    {
        await VerifyNoCodeFixIsOfferedForTheField(field);
    }

    /// <summary>
    /// Verifies that a comment or a directive between the qualifier and the generic name is inside the name the fix
    /// replaces and withholds the fix, also where the reported name starts behind it, under LF and CRLF
    /// </summary>
    /// <param name="field">Lines of the field, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    S::\n        // c\n        {|RH3103:Nullable<int>|} _n;", DisplayName = "Comment behind an alias")]
    [DataRow("    {|RH3103:System.\n        // c\n        Nullable<int>|} _n;", DisplayName = "Comment behind a dotted qualifier")]
    [DataRow("    S::\n#pragma warning disable CS0169\n        {|RH3103:Nullable<int>|} _n;", DisplayName = "Directive behind an alias")]
    [DataRow("    {|RH3103:System.\n#pragma warning disable CS0169\n        Nullable<int>|} _n;", DisplayName = "Directive behind a dotted qualifier")]
    [Requirement("RH3103-005")]
    public async Task CommentOrDirectiveInsideTheReplacedNameWithholdsTheFix(string field)
    {
        await VerifyNoCodeFixIsOfferedForTheField(field);
    }

    /// <summary>
    /// Verifies that a comment or a directive inside the name or behind it on its line withholds the fix also where
    /// another one stands on the line above the type, under LF and CRLF
    /// </summary>
    /// <param name="field">Lines of the field, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    // above\n    {|RH3103:Nullable<\n        // inside\n        int>|} _n;", DisplayName = "Comment inside on a line of its own")]
    [DataRow("#pragma warning disable CS0169\n    {|RH3103:Nullable<\n#pragma warning restore CS0169\n        int>|} _n;", DisplayName = "Directive inside")]
    [DataRow("    // above\n    {|RH3103:Nullable<int>|} /* behind */ _n;", DisplayName = "Comment behind")]
    [Requirement("RH3103-005")]
    public async Task CommentOrDirectiveInsideOrBehindTheNameWithholdsTheFixBelowAnotherOne(string field)
    {
        await VerifyNoCodeFixIsOfferedForTheField(field);
    }

    /// <summary>
    /// Verifies that a block comment on the line of the type withholds the fix, in front of the name and, below a
    /// comment line, inside the angle brackets, because the fix would change the line, under LF and CRLF
    /// </summary>
    /// <param name="field">Lines of the field, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    /* c */ {|RH3103:Nullable<int>|} _n;", DisplayName = "In front of the name")]
    [DataRow("    /* lines\n       end */ {|RH3103:Nullable<int>|} _n;", DisplayName = "Over several lines up to the name")]
    [DataRow("    // above\n    {|RH3103:Nullable</* c */ int>|} _n;", DisplayName = "Inside the angle brackets below a comment line")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentThatSharesItsLineWithTheTypeWithholdsTheFix(string field)
    {
        await VerifyNoCodeFixIsOfferedForTheField(field);
    }

    /// <summary>
    /// Verifies the example of RH3103-005: no fix is offered for a comment between the alias and the generic name, nor
    /// for a <c>///</c> comment in front of a parameter type, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task SpecExampleCommentBehindTheAliasOrDocumentingNothingWithholdsTheFix()
    {
        const string testData = """
                                using System;

                                using S = System;

                                class C
                                {
                                    S::
                                        // a
                                        {|RH3103:Nullable<int>|} _a;

                                    void M(
                                        /// b
                                        {|RH3103:Nullable<int>|} b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix of a field type keeps the text in front of the type as written, with the document's line
    /// ending
    /// </summary>
    /// <param name="inFront">Text in front of the type, from the start of its line or an earlier one</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixKeepsTheTextInFrontOfAFieldType(string inFront, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                         {{inFront}}{|RH3103:Nullable<int>|} _n;
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          class C
                          {
                          {{inFront}}int? _n;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the type of a field is reported and no fix is offered where documentation comments are parsed,
    /// under LF and CRLF
    /// </summary>
    /// <param name="field">Lines of the field, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedForTheField(string field)
    {
        var testData = $$"""
                         using System;

                         using S = System;

                         class C
                         {
                         {{field}}
                         }
                         """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testData);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    // above
                                    {|#0:Nullable<int>|} _a;

                                #pragma warning disable CS0169
                                    {|#1:Nullable<int>|} _b;
                                }
                                """;
        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      // above
                                      int? _a;

                                  #pragma warning disable CS0169
                                      int? _b;
                                  }
                                  """;

        // Verifying Fix All replaces both types in one iteration and keeps the lines in front of each type as written
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}