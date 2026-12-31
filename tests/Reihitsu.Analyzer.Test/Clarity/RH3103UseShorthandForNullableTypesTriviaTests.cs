using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3103UseShorthandForNullableTypesCodeFixProvider"/> on the code around the replaced type:
/// the lines behind a type that ends its line, the line in front of a type that starts its line, and the gap behind a
/// type that shares its line with the next token, under LF and CRLF
/// </summary>
[TestClass]
public class RH3103UseShorthandForNullableTypesTriviaTests : BatchCodeFixTestsBase<RH3103UseShorthandForNullableTypesAnalyzer, RH3103UseShorthandForNullableTypesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix of a field type that ends its line keeps the whitespace of the misindented field name and
    /// of a whitespace-only line in front of it, with the document's line ending
    /// </summary>
    /// <param name="linesBehind">Lines between the type and the field name, each ending in a line break</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "\n", DisplayName = "Name on the next line, LF")]
    [DataRow("", "\r\n", DisplayName = "Name on the next line, CRLF")]
    [DataRow("        \n", "\n", DisplayName = "Whitespace-only line, LF")]
    [DataRow("        \n", "\r\n", DisplayName = "Whitespace-only line, CRLF")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheWhitespaceBehindAFieldTypeThatEndsItsLineAsWritten(string linesBehind, string endOfLine)
    {
        await VerifyFixKeepsTheLinesBehindAFieldType(linesBehind, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a field type that ends its line keeps the column of a directive between the type and
    /// the field name, with the document's line ending
    /// </summary>
    /// <param name="linesBehind">Lines between the type and the field name, each ending in a line break</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    #pragma warning disable CS0169\n", "\n", DisplayName = "Indented #pragma, LF")]
    [DataRow("    #pragma warning disable CS0169\n", "\r\n", DisplayName = "Indented #pragma, CRLF")]
    [DataRow("    #if false\n    disabled text\n    #endif\n", "\n", DisplayName = "Indented #if false with disabled text, LF")]
    [DataRow("    #if false\n    disabled text\n    #endif\n", "\r\n", DisplayName = "Indented #if false with disabled text, CRLF")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheDirectivesBehindAFieldTypeThatEndsItsLineAsWritten(string linesBehind, string endOfLine)
    {
        await VerifyFixKeepsTheLinesBehindAFieldType(linesBehind, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a field type that ends its line keeps the column of a comment line between the type and
    /// the field name, with the document's line ending: a comment that starts on a later line than the type does not
    /// withhold the fix
    /// </summary>
    /// <param name="linesBehind">Lines between the type and the field name, each ending in a line break</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("          // off depth\n", "\n", DisplayName = "Off-depth comment line, LF")]
    [DataRow("          // off depth\n", "\r\n", DisplayName = "Off-depth comment line, CRLF")]
    [DataRow("      /* off depth */\n", "\n", DisplayName = "Off-depth block comment line, LF")]
    [DataRow("      /* off depth */\n", "\r\n", DisplayName = "Off-depth block comment line, CRLF")]
    [DataRow("      /** off depth */\n", "\n", DisplayName = "Off-depth documentation comment line, LF")]
    [DataRow("      /** off depth */\n", "\r\n", DisplayName = "Off-depth documentation comment line, CRLF")]
    [DataRow("      /// off depth\n", "\n", DisplayName = "Off-depth single-line documentation comment line, LF")]
    [DataRow("      /// off depth\n", "\r\n", DisplayName = "Off-depth single-line documentation comment line, CRLF")]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheCommentLinesBehindAFieldTypeThatEndsItsLineAsWritten(string linesBehind, string endOfLine)
    {
        await VerifyFixKeepsTheLinesBehindAFieldType(linesBehind, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a return type that ends its line keeps an indented directive and an off-depth comment
    /// line between the type and the method name as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesBehindAReturnTypeThatEndsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                namespace N
                                {
                                    public class C
                                    {
                                        public {|RH3103:Nullable<int>|}
                                    #pragma warning disable CS0169
                                              // off depth
                                            Get()
                                        {
                                            return null;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 namespace N
                                 {
                                     public class C
                                     {
                                         public int?
                                     #pragma warning disable CS0169
                                               // off depth
                                             Get()
                                         {
                                             return null;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a parameter type that ends its line keeps an off-depth comment line between the type and
    /// the parameter name as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesBehindAParameterTypeThatEndsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public void Set({|RH3103:Nullable<int>|}
                                  // off depth
                                                    value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 public class C
                                 {
                                     public void Set(int?
                                   // off depth
                                                     value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a local variable type that ends its line keeps an indented <c>#if</c>, <c>#else</c>, and
    /// <c>#endif</c> with their disabled text between the type and the variable name as written, with the document's line
    /// ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsAConditionalDirectiveBehindALocalTypeThatEndsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public int? M()
                                    {
                                        {|RH3103:Nullable<int>|}
                                    #if DEBUG
                                          x = 1;
                                    #else
                                          x = 2;
                                    #endif
                                        x = 3;

                                        return x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 public class C
                                 {
                                     public int? M()
                                     {
                                         int?
                                     #if DEBUG
                                           x = 1;
                                     #else
                                           x = 2;
                                     #endif
                                         x = 3;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a property type that ends its line keeps an off-depth comment line and the misindented
    /// property name behind it as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesBehindAPropertyTypeThatEndsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public {|RH3103:Nullable<int>|}
                                          // off depth
                                      Value { get; set; }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 public class C
                                 {
                                     public int?
                                           // off depth
                                       Value { get; set; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of the type of an <c>as</c> whose <c>??</c> is wrapped onto a later line keeps the lines
    /// between the type and the <c>??</c> and the column of the <c>??</c> as written, with the document's line ending
    /// </summary>
    /// <param name="linesBehind">Lines between the type and the <c>??</c>, each ending in a line break</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "\n", DisplayName = "Nothing between, LF")]
    [DataRow("", "\r\n", DisplayName = "Nothing between, CRLF")]
    [DataRow("              // off depth\n", "\n", DisplayName = "Off-depth comment line, LF")]
    [DataRow("              // off depth\n", "\r\n", DisplayName = "Off-depth comment line, CRLF")]
    [DataRow("    #pragma warning disable CS0168\n", "\n", DisplayName = "Indented #pragma, LF")]
    [DataRow("    #pragma warning disable CS0168\n", "\r\n", DisplayName = "Indented #pragma, CRLF")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesBehindTheTypeOfAnAsWithAWrappedCoalesceAsWritten(string linesBehind, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         public class C
                         {
                             public int M(object o)
                             {
                                 var b = o as {|RH3103:Nullable<int>|}
                         {{linesBehind}}                    ?? 1;

                                 return b;
                             }
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          public class C
                          {
                              public int M(object o)
                              {
                                  var b = o as int?
                          {{linesBehind}}                    ?? 1;

                                  return b;
                              }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a type inside <c>typeof</c> that ends its line keeps an off-depth comment line and the
    /// closing parenthesis behind it as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesBehindATypeInTypeofThatEndsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                public class C
                                {
                                    public Type M()
                                    {
                                        return typeof({|RH3103:Nullable<int>|}
                                                // off depth
                                                    );
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 public class C
                                 {
                                     public Type M()
                                     {
                                         return typeof(int?
                                                 // off depth
                                                     );
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a field type that starts its line keeps the modifier line in front of the type and the
    /// misindented type line as written, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLinesInFrontOfAFieldTypeThatStartsItsLineAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private
                                              {|RH3103:Nullable<int>|} _n;

                                    int? Read() => _n;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     private
                                               int? _n;

                                     int? Read() => _n;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All over two field types that end their lines keeps the lines behind each type as written, with
    /// the document's line ending, in one iteration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixAllKeepsTheLinesBehindSeveralTypesThatEndTheirLinesAsWritten(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private {|RH3103:Nullable<int>|}
                                #pragma warning disable CS0169
                                              _a;
                                    private {|RH3103:Nullable<long>|}
                                          // off depth

                                              _b;
                                    private {|RH3103:Nullable<byte>|}
                                    #pragma warning restore CS0169
                                              _c;

                                    long? Read() => _a + _b + _c;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     private int?
                                 #pragma warning disable CS0169
                                               _a;
                                     private long?
                                           // off depth

                                               _b;
                                     private byte?
                                     #pragma warning restore CS0169
                                               _c;

                                     long? Read() => _a + _b + _c;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a type followed by the name on its line writes one space between the shorthand and the
    /// name, whatever gap stood there, with the document's line ending
    /// </summary>
    /// <param name="gap">Whitespace between the type and the name</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", "\n", DisplayName = "No gap, LF")]
    [DataRow("", "\r\n", DisplayName = "No gap, CRLF")]
    [DataRow(" ", "\n", DisplayName = "One space, LF")]
    [DataRow(" ", "\r\n", DisplayName = "One space, CRLF")]
    [DataRow("  ", "\n", DisplayName = "Two spaces, LF")]
    [DataRow("  ", "\r\n", DisplayName = "Two spaces, CRLF")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixWritesOneSpaceBetweenTheShorthandAndTheNameOnItsLine(string gap, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             private {|RH3103:Nullable<int>|}{{gap}}_n;

                             int? Read() => _n;
                         }
                         """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     private int? _n;

                                     int? Read() => _n;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of the type of an <c>as</c> that touches a <c>??</c> keeps the shorthand's <c>?</c> apart
    /// from the <c>??</c>, so the result compiles, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheShorthandApartFromATouchingCoalesce(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int M(object o) => o as {|RH3103:Nullable<int>|}?? 0;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int M(object o) => o as int? ?? 0;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that starts behind the reported type on its line keeps the diagnostic and withholds the
    /// fix: an ordinary comment in the trailing trivia of the closing <c>&gt;</c> and a documentation comment in the
    /// leading trivia of the name, with the name on the line of the type and with the name on the next line, with the
    /// document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-005")]
    public async Task CommentBehindTheTypeIsReportedWithoutACodeFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private {|RH3103:Nullable<int>|} /* c */ _a;

                                    private {|RH3103:Nullable<int>|} /* c */
                                        _b;

                                    private {|RH3103:Nullable<int>|} /** c */ _c;

                                    private {|RH3103:Nullable<int>|} /** c */
                                        _d;

                                    private {|RH3103:Nullable<int>|} /// c
                                        _e;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an ordinary comment behind the reported type withholds the fix for each kind of comment and each
    /// place of the name, with the document's line ending
    /// </summary>
    /// <param name="behindType">Text behind the type, up to the name</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /* c */ ", "\n", DisplayName = "Block comment, name on the same line, LF")]
    [DataRow(" /* c */ ", "\r\n", DisplayName = "Block comment, name on the same line, CRLF")]
    [DataRow("/* c */", "\n", DisplayName = "Touching block comment, name on the same line, LF")]
    [DataRow("/* c */", "\r\n", DisplayName = "Touching block comment, name on the same line, CRLF")]
    [DataRow(" /* c */\n        ", "\n", DisplayName = "Block comment, name on the next line, LF")]
    [DataRow(" /* c */\n        ", "\r\n", DisplayName = "Block comment, name on the next line, CRLF")]
    [DataRow(" // c\n        ", "\n", DisplayName = "Single-line comment, name on the next line, LF")]
    [DataRow(" // c\n        ", "\r\n", DisplayName = "Single-line comment, name on the next line, CRLF")]
    [Requirement("RH3103-005")]
    public async Task OrdinaryCommentBehindTheTypeIsReportedWithoutACodeFix(string behindType, string endOfLine)
    {
        await VerifyNoCodeFixIsOfferedForAFieldType(behindType, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment behind the reported type withholds the fix for each kind of comment and
    /// each place of the name, with the document's line ending
    /// </summary>
    /// <param name="behindType">Text behind the type, up to the name</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /** c */ ", "\n", DisplayName = "Documentation block comment, name on the same line, LF")]
    [DataRow(" /** c */ ", "\r\n", DisplayName = "Documentation block comment, name on the same line, CRLF")]
    [DataRow("/** c */", "\n", DisplayName = "Touching documentation block comment, name on the same line, LF")]
    [DataRow("/** c */", "\r\n", DisplayName = "Touching documentation block comment, name on the same line, CRLF")]
    [DataRow(" /** c */\n        ", "\n", DisplayName = "Documentation block comment, name on the next line, LF")]
    [DataRow(" /** c */\n        ", "\r\n", DisplayName = "Documentation block comment, name on the next line, CRLF")]
    [DataRow(" /// c\n        ", "\n", DisplayName = "Single-line documentation comment, name on the next line, LF")]
    [DataRow(" /// c\n        ", "\r\n", DisplayName = "Single-line documentation comment, name on the next line, CRLF")]
    [DataRow(" /** c */\n    #pragma warning disable CS0169\n          // off depth\n        ", "\n", DisplayName = "Documentation block comment, then a directive and a comment line in front of the name, LF")]
    [DataRow(" /** c */\n    #pragma warning disable CS0169\n          // off depth\n        ", "\r\n", DisplayName = "Documentation block comment, then a directive and a comment line in front of the name, CRLF")]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentBehindTheTypeIsReportedWithoutACodeFix(string behindType, string endOfLine)
    {
        await VerifyNoCodeFixIsOfferedForAFieldType(behindType, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment that starts behind the reported type on its line withholds the fix whatever
    /// the documentation mode the code is parsed with: without documentation comments it is an ordinary comment in the
    /// trailing trivia of the closing <c>&gt;</c>, with them it is leading trivia of the name, with the document's line
    /// ending
    /// </summary>
    /// <param name="behindType">Text behind the type, up to the name</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /** c */ ", DocumentationMode.None, "\n", DisplayName = "Documentation block comment, name on the same line, mode None, LF")]
    [DataRow(" /** c */ ", DocumentationMode.None, "\r\n", DisplayName = "Documentation block comment, name on the same line, mode None, CRLF")]
    [DataRow(" /** c */\n        ", DocumentationMode.None, "\n", DisplayName = "Documentation block comment, name on the next line, mode None, LF")]
    [DataRow(" /** c */\n        ", DocumentationMode.None, "\r\n", DisplayName = "Documentation block comment, name on the next line, mode None, CRLF")]
    [DataRow(" /// c\n        ", DocumentationMode.None, "\n", DisplayName = "Single-line documentation comment, name on the next line, mode None, LF")]
    [DataRow(" /// c\n        ", DocumentationMode.None, "\r\n", DisplayName = "Single-line documentation comment, name on the next line, mode None, CRLF")]
    [DataRow(" /** c */ ", DocumentationMode.Diagnose, "\n", DisplayName = "Documentation block comment, name on the same line, mode Diagnose, LF")]
    [DataRow(" /** c */ ", DocumentationMode.Diagnose, "\r\n", DisplayName = "Documentation block comment, name on the same line, mode Diagnose, CRLF")]
    [DataRow(" /// c\n        ", DocumentationMode.Diagnose, "\n", DisplayName = "Single-line documentation comment, name on the next line, mode Diagnose, LF")]
    [DataRow(" /// c\n        ", DocumentationMode.Diagnose, "\r\n", DisplayName = "Single-line documentation comment, name on the next line, mode Diagnose, CRLF")]
    [Requirement("RH3103-005")]
    public async Task DocumentationCommentBehindTheTypeWithholdsTheFixInEveryDocumentationMode(string behindType,
                                                                                               DocumentationMode documentationMode,
                                                                                               string endOfLine)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             private {|RH3103:Nullable<int>|}{{behindType}}_n;

                             int? Read() => _n;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies that a block comment in front of the closing <c>&gt;</c>, inside the angle brackets, does not withhold the fix
    /// of a type that ends its line: the comment stays next to the type argument and the name stays on its line, with the
    /// document's line ending, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-005")]
    public async Task FixKeepsACommentInFrontOfTheClosingBracketOfATypeThatEndsItsLine(string endOfLine)
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() =>
                                        {
                                            {|RH3103:Nullable<int /* b */>|}
                                                n = 1;

                                            return n.Value;
                                        })}
                                        """;
                                }
                                """";
        const string fixedData = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M() => $"""
                                         {N(() =>
                                         {
                                             int /* b */?
                                                 n = 1;

                                             return n.Value;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All fixes the types without a comment behind them and leaves the type with a comment behind it as
    /// written and still reported, in one iteration, with the document's line ending
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3103-005")]
    public async Task FixAllLeavesATypeWithACommentBehindItAndFixesTheOthers(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    private {|RH3103:Nullable<int>|} _a;
                                    private {|RH3103:Nullable<int>|} /* c */
                                        _b;
                                    private {|RH3103:Nullable<long>|} _c;

                                    long? Read() => _a + _b + _c;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     private int? _a;
                                     private {|RH3103:Nullable<int>|} /* c */
                                         _b;
                                     private long? _c;

                                     long? Read() => _a + _b + _c;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the example of RH3103-005: no fix is offered for a <c>/** */</c> comment inside the angle brackets or in front of the name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task DelimitedDocumentationCommentInsideTheAngleBracketsOrInFrontOfTheNameWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    private {|RH3103:Nullable</** a */ int>|} _a;

                                    void M(/** b */ {|RH3103:Nullable<int>|} b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment inside the angle brackets or in front of the name withholds the fix in every documentation mode, as a
    /// <c>/* */</c> comment does, because the fix would change the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentNextToTheTypeWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    private {|RH3103:Nullable</** a */ int>|} _a;

                                    void M(/** b */ {|RH3103:Nullable<int>|} b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH3103-005: inside an interpolated string that spans lines, where RH5104 does not report the comment, a <c>/** */</c>
    /// comment inside the angle brackets withholds the fix where documentation comments are parsed, and stays in front of the type where they are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task SpecExampleDocumentationCommentNextToTheTypeInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() => { {|RH3103:Nullable</** a */ int>|} a = 1; return a.Value; })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $"""
                                         {F(() => { /** a */ int? a = 1; return a.Value; })}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a comment behind the type withholds the fix inside an interpolated string that spans lines, where RH5104 does not
    /// report the comment, whichever of the two tokens around it holds it, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="comment">Comment under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* c */")]
    [DataRow("/** c */")]
    [Requirement("RH3103-005")]
    public async Task CommentBehindTheTypeInsideAnInterpolatedStringWithholdsTheFix(string comment)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() => { {|RH3103:Nullable<int>|} COMMENT a = 1; return a.Value; })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode.Replace("COMMENT", comment, StringComparison.Ordinal));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix of a field type that ends its line keeps the lines between the type and the field name as
    /// written, with the document's line ending
    /// </summary>
    /// <param name="linesBehind">Lines between the type and the field name, each ending in a line break</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixKeepsTheLinesBehindAFieldType(string linesBehind, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             private {|RH3103:Nullable<int>|}
                         {{linesBehind}}              _n;

                             int? Read() => _n;
                         }
                         """;
        var fixedData = $$"""
                          using System;

                          class C
                          {
                              private int?
                          {{linesBehind}}              _n;

                              int? Read() => _n;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a field type is reported and no fix is offered, with the document's line ending
    /// </summary>
    /// <param name="behindType">Text behind the type, up to the name</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedForAFieldType(string behindType, string endOfLine)
    {
        var testData = $$"""
                         using System;

                         class C
                         {
                             private {|RH3103:Nullable<int>|}{{behindType}}_n;

                             int? Read() => _n;
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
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
                                    private {|#0:Nullable<int>|}
                                          // off depth
                                        _a;
                                    private {|#1:Nullable<long>|}
                                    #pragma warning disable CS0169
                                        _b;

                                    long? Read() => _a + _b;
                                }
                                """;
        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      private int?
                                            // off depth
                                          _a;
                                      private long?
                                      #pragma warning disable CS0169
                                          _b;

                                      long? Read() => _a + _b;
                                  }
                                  """;

        // Verifying Fix All replaces both types in one iteration and keeps the lines behind each type as written
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}