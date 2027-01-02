using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Tests where <see cref="RH3201CommentsMustContainTextCodeFixProvider"/> withholds the fix of an empty comment without which the compiler
/// no longer accepts a directive, and where it offers the fix next to a directive
/// </summary>
[TestClass]
public class RH3201DirectiveBehindCommentTests : BatchCodeFixTestsBase<RH3201CommentsMustContainTextAnalyzer, RH3201CommentsMustContainTextCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies an empty comment on the line between a <c>/* */</c> and a <c>///</c> comment and a directive is reported without a
    /// code fix, because the directive is an error without that line, under LF and CRLF
    /// </summary>
    /// <param name="emptyComment">The empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("//")]
    [DataRow("/* */")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task EmptyCommentAboveADirectiveBelowATripleSlashCommentIsReportedWithoutACodeFix(string emptyComment)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    {|RH3201:COMMENT|}
                                #pragma warning disable CS0169
                                    int _x;
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode.Replace("COMMENT", emptyComment));
    }

    /// <summary>
    /// Verifies the specification example: empty comments that each keep a directive valid are reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task EmptyCommentsThatKeepADirectiveValidAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    int _b;

                                    /* b */ /// c
                                    /// d
                                    {|RH3201:/* */|}
                                #pragma warning disable CS0169
                                    int _c;

                                    /* b */ /// c
                                    {|RH3201:/*
                                    */|}
                                #if NEVER
                                    int _d;
                                #endif
                                    int _e;

                                    void M(int a)
                                    {
                                        a++;

                                        /* b */ /// c
                                        {|RH3201:/*
                                        */|}
                                        /// d
                                #pragma warning disable CS0618
                                        a--;

                                        a++; {|RH3201:/** */|} #pragma warning disable CS0618
                                        a--;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies the fix is withheld for every form of an empty comment whose line break keeps the directive below valid
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Slash comment")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201:/* */|}\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Block comment")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201:/** */|}\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Delimited documentation comment")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201:/**\n*/|}\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Delimited documentation comment on two lines")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldForEveryFormOfAnEmptyCommentWhoseLineKeepsTheDirectiveBelowValid(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n{members}\n}}");
    }

    /// <summary>
    /// Verifies the fix is withheld for an empty comment whose line break keeps the directive below valid, behind every
    /// kind of comment that makes the line break necessary
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* b\n*/ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", DisplayName = "Block comment on two lines in front")]
    [DataRow("/*** x ***/ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", DisplayName = "Comment that starts with three stars in front")]
    [DataRow("/* b */ /** x */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", DisplayName = "Delimited documentation comment between the two comments in front")]
    [DataRow("/* b */ ///\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", DisplayName = "Triple-slash comment without text in front")]
    [DataRow("void M(int a)\n{\na++;\na++; /** a */ /* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Documentation comment, block comment, and triple-slash comment behind code")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldBehindEveryCommentThatMakesTheLineBreakInFrontOfTheDirectiveNecessary(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n{members}\n}}");
    }

    /// <summary>
    /// Verifies the fix is withheld for an empty comment whose line break keeps the directive below valid when a
    /// documentation comment ends on the line of the directive
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n/** d */ #pragma warning disable CS0618\na--;\n}", DisplayName = "Documentation comment on the line of the directive")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n/** d\n*/ #pragma warning disable CS0618\na--;\n}", DisplayName = "Documentation comment that ends on the line of the directive")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldAboveADirectiveBehindADocumentationComment(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n{members}\n}}");
    }

    /// <summary>
    /// Verifies the fix is withheld wherever the comments stand in the file, and whichever directive follows
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nclass C\n{\n}", DisplayName = "In front of the first token")]
    [DataRow("class C\n{\n}\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\n", DisplayName = "At the end of the file with a last line break")]
    [DataRow("class C\n{\n}\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169", DisplayName = "At the end of the file without a last line break")]
    [DataRow("class C\n{\nint M(int a)\n{\nreturn a +\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na;\n}\n}", DisplayName = "Inside an expression")]
    [DataRow("class C\n{\nvoid M(int a)\n{\na++;\n#if !NEVER\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#else\na--;\n#endif\na--;\n}\n}", DisplayName = "Else of an active branch")]
    [DataRow("enum E\n{\nA,\n\n/* b */ /// c\n{|RH3201://|}\n#if NEVER\nB,\n#endif\nC\n}", DisplayName = "If in an enum")]
    [DataRow("class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#region r\na++;\n#endregion\na--;\n}\n}", DisplayName = "Region")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldInEveryPlaceAndAboveEveryDirective(string source)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the fix is withheld for an empty <c>/** */</c> comment that separates code from a directive on the same line
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", DisplayName = "Pragma")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/**\n*/|} #pragma warning disable CS0618\na--;\n}", DisplayName = "Comment on two lines")]
    [DataRow("void M(int a)\n{\na++;\na++;{|RH3201:/** */|}#pragma warning disable CS0618\na--;\n}", DisplayName = "No whitespace around the comment")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} #region r\na++;\n#endregion\na--;\n}", DisplayName = "Region")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} #nullable disable\na--;\n}", DisplayName = "Nullable directive")]
    [DataRow("void M(int a)\n{\na++;\n#if !NEVER\na++; {|RH3201:/** */|} #endif\na--;\n}", DisplayName = "End of an active conditional group")]
    [DataRow("void M(int a)\n{\na++;\na++; {\n} {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", DisplayName = "Behind a closing brace")]
    [DataRow("int M(int a, int b)\n{\nreturn M(a, {|RH3201:/** */|} #pragma warning disable CS0618\nb);\n}", DisplayName = "Inside an argument list")]
    [DataRow("int _a; {|RH3201:/** */|} #pragma warning disable CS0169", DisplayName = "In front of the closing brace of the type")]
    [DataRow("void M(int a)\n{\na++;\na++; /* c */ {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", DisplayName = "Block comment in front")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldForAnEmptyCommentBetweenCodeAndADirective(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n{members}\n}}");
    }

    /// <summary>
    /// Verifies the fix is withheld for an empty <c>/** */</c> comment that separates code from the <c>#endregion</c> at the end of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldBetweenCodeAndTheEndOfARegionAtTheEndOfTheFile()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed("#region r\nclass C\n{\n} {|RH3201:/** */|} #endregion");
    }

    /// <summary>
    /// Verifies the fix is withheld for an empty <c>/** */</c> comment that separates code from the start of a conditional group with disabled
    /// text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldBetweenCodeAndAConditionalGroupWithDisabledText()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed("class C\n{\nvoid M(int a)\n{\na++;\na++; {|RH3201:/** */|} #if NEVER\na--;\n#endif\na--;\n}\n}");
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered for any comment between two tokens where the comments together keep a
    /// conditional directive valid that excludes code, although one of them would keep it valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    public async Task EmptyCommentsThatTogetherKeepCodeExcludedAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3201:/** */|} {|RH3201:/** */|} #if NEVER
                                        a--;
                                #endif
                                        a--;

                                        a++; /** x */ {|RH3201:/** */|} #if NEVER
                                        a--;
                                #endif
                                        a--;

                                        a++; {|RH3201:/** */|} {|RH3201:/** */|} #pragma warning disable CS0618
                                #if NEVER
                                        a--;
                                #endif
                                        a--;

                                        a++; /** x */ #if NEVER
                                        a--;
                                #endif
                                        {|RH3201://|}
                                        a--;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies the fix is withheld for each empty documentation comment between two tokens where these comments
    /// together keep excluded code excluded, and that Fix All leaves all of them while it removes an empty comment
    /// elsewhere in the file, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Two documentation comments")]
    [DataRow("void M(int a)\n{\na++;\na++;{|RH3201:/** */|}{|RH3201:/** */|}#if NEVER\na--;\n#endif\na--;\n}", DisplayName = "No whitespace around the comments")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} {|RH3201:/** */|} #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Three documentation comments")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} #if NEVER\na--;\n#else\na++;\n#endif\na--;\n}", DisplayName = "Active else branch behind the disabled code")]
    [DataRow("void M(int a)\n{\na++;\n#if !NEVER\na++; {|RH3201:/** */|} {|RH3201:/** */|} #else\na--;\n#endif\na--;\n}", DisplayName = "Else of an active branch")]
    [DataRow("void M(int a)\n{\na++;\n#if !NEVER\na++; {|RH3201:/** */|} {|RH3201:/** */|} #elif X\na--;\n#endif\na--;\n}", DisplayName = "Elif of an active branch")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} #pragma warning disable CS0618\n#if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Pragma above the conditional group")]
    [Requirement("RH3201-010")]
    public async Task FixIsWithheldForEmptyDocumentationCommentsThatTogetherKeepCodeExcluded(string members)
    {
        await VerifyFixIsWithheldWhereCodeStaysExcluded(members);
    }

    /// <summary>
    /// Verifies the fix is withheld for the empty comments next to a block comment or a documentation comment with text
    /// where the comments together keep excluded code excluded, and that Fix All leaves all of them while it removes an
    /// empty comment elsewhere in the file, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/* */|} {|RH3201:/** */|} #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Block comment in front of the documentation comment")]
    [DataRow("void M(int a)\n{\na++;\na++; /** x */ {|RH3201:/** */|} #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Documentation comment with text in front")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} /** x */ #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Documentation comment with text behind")]
    [DataRow("void M(int a)\n{\na++;\na++; /** x */ #if NEVER\na--;\n#endif\n{|RH3201://|}\na--;\n}", DisplayName = "Comment behind the conditional group")]
    [Requirement("RH3201-010")]
    public async Task FixIsWithheldNextToAnotherCommentThatKeepsCodeExcluded(string members)
    {
        await VerifyFixIsWithheldWhereCodeStaysExcluded(members);
    }

    /// <summary>
    /// Verifies the specification example: where the conditional directive excludes no code, the fix is offered for both empty comments, Fix
    /// All removes the first, and the fix of the remaining one is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task LastOfTwoEmptyCommentsInFrontOfAGroupWithoutCodeStays(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|RH3201:/** */|} {|RH3201:/** */|} #if NEVER
                                #endif
                                        a--;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; {|RH3201:/** */|} #if NEVER
                                 #endif
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyFixAllLeavesTheLastComment(testCode, fixedCode, 1, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is withheld where the lines end with the Unicode line separator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixIsWithheldWithTheUnicodeLineSeparatorAsLineBreak()
    {
        const string testCode = "class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}\n}";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\u2028"));
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered where the directive stays valid without the empty comment, and where no
    /// directive follows, with single fixes and with Fix All
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentThatNoDirectiveNeedsIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    {|RH3201://|}

                                #pragma warning disable CS0169
                                    int _b;

                                    /* b */ /// c

                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    int _c;

                                    /* b */ /// c
                                    {|RH3201://|}
                                    // d
                                #pragma warning disable CS0169
                                    int _d;

                                    /* b */
                                    /// c
                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    int _e;

                                    int _f; /* b */ /// c
                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    int _g;

                                    /* b */ /// c
                                    {|RH3201://|}
                                    int _h;

                                    void M(int a)
                                    {
                                        a++; /** x */ {|RH3201:/** */|} #pragma warning disable CS0618
                                        a--;

                                        {|RH3201:/** */|} #pragma warning disable CS0618
                                        a++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /* b */ /// c

                                 #pragma warning disable CS0169
                                     int _b;

                                     /* b */ /// c

                                 #pragma warning disable CS0169
                                     int _c;

                                     /* b */ /// c
                                     // d
                                 #pragma warning disable CS0169
                                     int _d;

                                     /* b */
                                     /// c
                                 #pragma warning disable CS0169
                                     int _e;

                                     int _f; /* b */ /// c
                                 #pragma warning disable CS0169
                                     int _g;

                                     /* b */ /// c
                                     int _h;

                                     void M(int a)
                                     {
                                         a++; /** x */ #pragma warning disable CS0618
                                         a--;

                                         #pragma warning disable CS0618
                                         a++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is offered for an empty comment at the start of its line next to a directive that the compiler
    /// accepts with and without the empty comment, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="fixedMembers">Members of the class without the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\na++; /* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /* b */ /// c\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Block comment and triple-slash comment behind code")]
    [DataRow("/** x */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", "/** x */ /// c\n#pragma warning disable CS0169\nint _a;", DisplayName = "Documentation comments only")]
    [DataRow("/* b */ /** x */\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", "/* b */ /** x */\n#pragma warning disable CS0169\nint _a;", DisplayName = "Line break outside the comments")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n\n{|RH3201://|}\n/** d */ #pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\n\n/* b */ /// c\n\n/** d */ #pragma warning disable CS0618\na--;\n}", DisplayName = "Blank line above a documentation comment on the line of the directive")]
    [DataRow("\n/* b */ /// c\n{|RH3201:/* */|} // d\n#pragma warning disable CS0169\nint _a;", "\n/* b */ /// c\n// d\n#pragma warning disable CS0169\nint _a;", DisplayName = "Comment with text behind the empty comment")]
    [DataRow("void M(int a)\n{\na++;\n/** x */ #if NEVER\na--;\n#endif\n{|RH3201://|}\na--;\n}", "void M(int a)\n{\na++;\n/** x */ #if NEVER\na--;\n#endif\na--;\n}", DisplayName = "Comment behind a conditional group whose directive stands on a line without code")]
    [Requirement("RH3201-010")]
    public async Task FixIsOfferedAtTheStartOfALineWhereTheDirectiveStaysValid(string members, string fixedMembers)
    {
        await VerifyFixIsOfferedInAClass(members, fixedMembers);
    }

    /// <summary>
    /// Verifies the fix is offered for an empty comment behind code next to a directive that the compiler accepts with
    /// and without the empty comment, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="fixedMembers">Members of the class without the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} /** x */ #pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /** x */ #pragma warning disable CS0618\na--;\n}", DisplayName = "Documentation comment with text behind the empty comment")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/* */|} /** x */ #pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /** x */ #pragma warning disable CS0618\na--;\n}", DisplayName = "Empty block comment in front of a documentation comment")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++;\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Delimited comment above the directive")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:///|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++;\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Triple-slash comment above the directive")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} /// c\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /// c\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Delimited comment in front of a triple-slash comment above the directive")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} /** x */ #if NEVER\n// d\n#endif\na--;\n}", "void M(int a)\n{\na++;\na++; /** x */ #if NEVER\n// d\n#endif\na--;\n}", DisplayName = "Conditional group with only a comment as disabled text")]
    [Requirement("RH3201-010")]
    public async Task FixIsOfferedBehindCodeWhereTheDirectiveStaysValid(string members, string fixedMembers)
    {
        await VerifyFixIsOfferedInAClass(members, fixedMembers);
    }

    /// <summary>
    /// Verifies the specification example: of two empty comments that each keep the directive valid, the fix is offered for both, Fix All
    /// removes the first, and the fix of the remaining one is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task LastOfTwoEmptyCommentsThatKeepADirectiveValidStays(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /* b */ /// c
                                    {|RH3201:/* */|}
                                    {|RH3201://|}
                                #pragma warning disable CS0169
                                    int _b;

                                    void M(int a)
                                    {
                                        a++; {|RH3201:/** */|} {|RH3201:/** */|} #pragma warning disable CS0618
                                        a--;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     /* b */ /// c
                                     {|RH3201://|}
                                 #pragma warning disable CS0169
                                     int _b;

                                     void M(int a)
                                     {
                                         a++; {|RH3201:/** */|} #pragma warning disable CS0618
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyFixAllLeavesTheLastComment(testCode, fixedCode, 2, endOfLine);
    }

    /// <summary>
    /// Verifies the fix is offered for each of several empty comments of which one is enough to keep the directive valid, and that Fix All
    /// leaves the last one, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="fixedMembers">Members of the class after Fix All</param>
    /// <param name="fixCount">Number of comments that Fix All removes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n/* b */ /// c\n{|RH3201:/* */|} {|RH3201:/* */|}\n#pragma warning disable CS0169\nint _a;", "\n/* b */ /// c\n{|RH3201:/* */|}\n#pragma warning disable CS0169\nint _a;", 1, DisplayName = "Two block comments on one line")]
    [DataRow("\n/* b */ /// c\n{|RH3201:/* */|} {|RH3201://|}\n#pragma warning disable CS0169\nint _a;", "\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", 1, DisplayName = "Block comment and slash comment on one line")]
    [DataRow("\n/* b */ /// c\n{|RH3201:/*\n*/|} {|RH3201://|}\n#pragma warning disable CS0169\nint _a;", "\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", 1, DisplayName = "Block comment on two lines and slash comment")]
    [DataRow("void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201:/** */|} {|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", 1, DisplayName = "Documentation comment and slash comment on one line")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", 2, DisplayName = "Three documentation comments between code and the directive")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} {|RH3201:/** */|} #if !NEVER\na++;\n#endif\na--;\n}", "void M(int a)\n{\na++;\na++; {|RH3201:/** */|} #if !NEVER\na++;\n#endif\na--;\n}", 1, DisplayName = "Conditional directive of an active group")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task LastOfSeveralEmptyCommentsStays(string members, string fixedMembers, int fixCount)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllLeavesTheLastComment($"class C\n{{\n{members}\n}}", $"class C\n{{\n{fixedMembers}\n}}", fixCount, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the first of two empty comments is withheld in its turn once the fix of the second one has run, so the rule holds for
    /// either order of the single fixes
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="remainingMembers">Members of the class once the second comment is gone</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n/* b */ /// c\n{|RH3201:/* */|}\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;", "\n/* b */ /// c\n{|RH3201:/* */|}\n#pragma warning disable CS0169\nint _a;", DisplayName = "Comments on lines of their own")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/**\n*/|} {|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; {|RH3201:/**\n*/|} #pragma warning disable CS0618\na--;\n}", DisplayName = "Comments between code and the directive")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task FirstOfTwoEmptyCommentsStaysWhenTheSecondIsFixedFirst(string members, string remainingMembers)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = ConvertEndOfLine($"class C\n{{\n{members}\n}}", endOfLine);
            var remainingSource = ConvertEndOfLine($"class C\n{{\n{remainingMembers}\n}}", endOfLine);
            var secondSpan = GetDiagnosticSpans(source)[1];

            var result = await TryApplyCodeFixAtAsync(RemoveMarkup(source),
                                                      RH3201CommentsMustContainTextAnalyzer.DiagnosticId,
                                                      root => Location.Create(root.SyntaxTree, secondSpan));

            Assert.AreEqual(RemoveMarkup(remainingSource), result);

            await VerifyNoCodeFixIsOffered(remainingSource, DocumentationMode.Parse);
        }
    }

    /// <summary>
    /// Verifies that the fix is withheld for the empty comment above, and offered for the empty <c>/** */</c> comment at the start of the
    /// directive's line, which the directive does not need, and that Fix All removes only the latter
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task OnlyTheCommentOnTheLineOfTheDirectiveIsFixed(string endOfLine)
    {
        const string testCode = "class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n{|RH3201:/** */|} #pragma warning disable CS0618\na--;\n}\n}";
        const string fixedCode = "class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}\n}";

        await VerifyOfferedFixes(ConvertEndOfLine(testCode, endOfLine), [false, true]);
        await VerifyFixAll(testCode, fixedCode, 1, endOfLine);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(fixedCode, endOfLine), DocumentationMode.Parse);
    }

    /// <summary>
    /// Verifies that the fix of an empty <c>///</c> comment below an empty <c>//</c> comment is offered, and that the <c>//</c> comment, which
    /// is reported once the other one is gone, is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task CommentThatIsReportedOnlyAfterAnEarlierFixIsWithheld(string endOfLine)
    {
        const string testCode = "class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n//\n{|RH3201:///|}\n#pragma warning disable CS0618\na--;\n}\n}";
        const string fixedCode = "class C\n{\nvoid M(int a)\n{\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}\n}";

        await VerifyEachFixAllApplicationWithEndOfLine([testCode, fixedCode], endOfLine);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(fixedCode, endOfLine), DocumentationMode.Parse);
    }

    /// <summary>
    /// Verifies that the empty comment that also detaches a documentation comment and the one that keeps the directive below valid are both
    /// withheld
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-009")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task DetachingCommentAndCommentAboveTheDirectiveAreBothWithheld()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed("class C\n{\n/* b */ /// c\n{|RH3201:/* */|} /// d\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;\n}");
    }

    /// <summary>
    /// Verifies that the fix of the empty comment above the directive is withheld on the code Fix All starts from, stays unapplied, and is
    /// offered on the result, where the directive no longer needs the comment, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="intermediateMembers">Members of the class after the first Fix All</param>
    /// <param name="fixedMembers">Members of the class after the second Fix All</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{\na++;\n\n{|RH3201:/* */|} /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\n\n/// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\n\n/// c\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Empty block comment in front of the triple-slash comment")]
    [DataRow("void M(int a)\n{\na++;\na++; {|RH3201:/** */|} /* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}", "void M(int a)\n{\na++;\na++; /* b */ /// c\n#pragma warning disable CS0618\na--;\n}", DisplayName = "Empty documentation comment between code and the block comment")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixIsOfferedOnceTheDirectiveNoLongerNeedsTheComment(string members, string intermediateMembers, string fixedMembers)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = $"class C\n{{\n{members}\n}}";

            await VerifyOfferedFixes(ConvertEndOfLine(source, endOfLine), [true, false]);
            await VerifyEachFixAllApplicationWithEndOfLine([
                                                               source,
                                                               $"class C\n{{\n{intermediateMembers}\n}}",
                                                               $"class C\n{{\n{fixedMembers}\n}}"
                                                           ],
                                                           endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a directive that is an error already, behind code in front of another token than the empty comments, does not decide
    /// about the fixes: the fix is offered for the comment above a directive that stays valid, and withheld for the one that keeps a
    /// directive valid
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    public async Task DirectiveThatIsAnErrorAlreadyDoesNotDecideAboutTheFix(string endOfLine)
    {
        const string testCode = "class C\n{\nvoid M(int a)\n{\na++; #pragma warning disable CS0618\na++;\n{|RH3201://|}\n#pragma warning disable CS0618\na++;\n\n/* b */ /// c\n{|RH3201://|}\n#pragma warning disable CS0618\na--;\n}\n}";

        await VerifyOfferedFixes(ConvertEndOfLine(testCode, endOfLine), [true, false], CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that of three empty comments on lines of their own, the outer two are reported and offered the fix, that Fix All removes both,
    /// and that the one between them, which is an empty line of the comments until then and keeps the directive valid now, is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3201-010")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-003")]
    public async Task CommentBetweenTwoRemovedCommentsStays(string endOfLine)
    {
        const string testCode = "class C\n{\n\n/* b */ /// c\n{|RH3201://|}\n/* */\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;\n}";
        const string singleFixedCode = "class C\n{\n\n/* b */ /// c\n{|RH3201:/* */|}\n{|RH3201://|}\n#pragma warning disable CS0169\nint _a;\n}";
        const string batchFixedCode = "class C\n{\n\n/* b */ /// c\n{|RH3201:/* */|}\n#pragma warning disable CS0169\nint _a;\n}";

        await VerifyOfferedFixes(ConvertEndOfLine(testCode, endOfLine), [true, true]);
        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(singleFixedCode, endOfLine),
                     test =>
                     {
                         test.BatchFixedCode = ConvertEndOfLine(batchFixedCode, endOfLine);
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.CodeFixTestBehaviors = CodeFixTestBehaviors.FixOne;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(batchFixedCode, endOfLine), DocumentationMode.Parse);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Returns the spans of the diagnostics marked in the source, in document order
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <returns>The spans on the source without its markup</returns>
    private static List<TextSpan> GetDiagnosticSpans(string source)
    {
        TestFileMarkupParser.GetSpans(source, out var _, out ImmutableDictionary<string, ImmutableArray<TextSpan>> spans);

        return spans[RH3201CommentsMustContainTextAnalyzer.DiagnosticId].OrderBy(span => span.Start)
                                                                        .ToList();
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and for each of them whether the code fix is offered
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="expected">Whether the fix of each diagnostic is offered, in document order</param>
    /// <param name="compilerDiagnostics">Compiler diagnostics the source must not have</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOfferedFixes(string source, bool[] expected, CompilerDiagnostics compilerDiagnostics = CompilerDiagnostics.Errors)
    {
        await Verify(source, test => test.CompilerDiagnostics = compilerDiagnostics);

        var offered = new List<bool>();

        foreach (var span in GetDiagnosticSpans(source))
        {
            var actions = await GetCodeFixActionsAsync(RemoveMarkup(source),
                                                       RH3201CommentsMustContainTextAnalyzer.DiagnosticId,
                                                       root => Location.Create(root.SyntaxTree, span));

            offered.Add(actions.Count > 0);
        }

        Assert.AreSequenceEqual(expected, offered, "Offered code fixes, in document order.");
    }

    /// <summary>
    /// Verifies the result of one Fix All application and of the single fixes applied one after another, with every line break of both
    /// texts written as <paramref name="endOfLine"/>
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="fixedSource">Expected result, with markup for the diagnostics that stay</param>
    /// <param name="fixCount">Number of single fixes that give the expected result</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAll(string source, string fixedSource, int fixCount, string endOfLine)
    {
        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = fixCount;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix is offered for every diagnostic marked in the source, that one Fix All application and the single fixes applied
    /// one after another give the expected result, and that no fix is offered for the diagnostics that stay
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="fixedSource">Expected result, with markup for the diagnostics that stay</param>
    /// <param name="fixCount">Number of single fixes that give the expected result</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAllLeavesTheLastComment(string source, string fixedSource, int fixCount, string endOfLine)
    {
        await VerifyOfferedFixes(ConvertEndOfLine(source, endOfLine), Enumerable.Repeat(true, GetDiagnosticSpans(source).Count).ToArray());
        await VerifyFixAll(source, fixedSource, fixCount, endOfLine);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(fixedSource, endOfLine), DocumentationMode.Parse);
    }

    /// <summary>
    /// Verifies that no fix is offered for the comments of a class, and that Fix All leaves all of them while it
    /// removes an empty comment elsewhere in the file, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsWithheldWhereCodeStaysExcluded(string members)
    {
        var fixedCode = $"class C\n{{\n{members}\n\nint _a;\n}}";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedCode);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAll($"class C\n{{\n{members}\n\n{{|RH3201://|}}\nint _a;\n}}", fixedCode, 1, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the fix is offered for an empty comment in a class, under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the class</param>
    /// <param name="fixedMembers">Members of the class without the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsOfferedInAClass(string members, string fixedMembers)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine($"class C\n{{\n{members}\n}}", $"class C\n{{\n{fixedMembers}\n}}", endOfLine);
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    // a
                                    {|#0://|}
                                #pragma warning disable CS0169
                                    int _a;

                                    void M(int a)
                                    {
                                        a++; /** x */ {|#1:/** */|} #pragma warning disable CS0618
                                        a--;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // a
                                 #pragma warning disable CS0169
                                     int _a;

                                     void M(int a)
                                     {
                                         a++; /** x */ #pragma warning disable CS0618
                                         a--;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}