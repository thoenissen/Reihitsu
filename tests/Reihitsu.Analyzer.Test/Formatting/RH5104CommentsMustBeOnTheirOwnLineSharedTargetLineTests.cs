using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the fix of <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> where the code in front of the comment
/// starts on an earlier line that other code or a documentation comment starts: the fix is withheld when the line starts with
/// code outside the member that holds the comment, and offered when it starts with that member or with its documentation
/// </summary>
[TestClass]
public class RH5104CommentsMustBeOnTheirOwnLineSharedTargetLineTests : BatchCodeFixTestsBase<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a declarator that starts on a line that starts with another
    /// member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindADeclaratorOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; int _x =
                                      1, {|RH5104:// d|}
                                      _y = 2;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a declarator that starts on a line that starts with another
    /// member that is documented, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindADeclaratorOnTheLineOfAnotherMemberWithDocumentation(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  // about a
                                  /// <summary>a</summary>
                                  int _a; int _x =
                                      1, {|RH5104:// d|}
                                      _y = 2;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a parameter that starts on a line that starts with another
    /// member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAParameterOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; void M(int x =
                                                     1, {|RH5104:// p|}
                                                 int y = 2)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a parameter that starts on a line that starts with another
    /// member that has documentation and an attribute list, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAParameterOnTheLineOfAnotherMemberWithDocumentationAndAttributes(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /// <summary>a</summary>
                                  [Obsolete]
                                  int _a; void M(int x =
                                                     1, {|RH5104:// p|}
                                                 int y = 2)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a parameter whose attribute list starts on a line that starts
    /// with another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAParameterWithAnAttributeListOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              using System.Runtime.InteropServices;

                              class C
                              {
                                  int _a; void M([In]
                                                 int b, {|RH5104:// p|}
                                                 int d)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a statement that starts on a line that starts with another
    /// member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAStatementOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; void M() { _a =
                                      1; {|RH5104:// s|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a local function whose attribute list starts on a line that
    /// starts with another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindALocalFunctionWithAnAttributeListOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int _a; void M() { [Obsolete]
                                      void L() { } {|RH5104:// l|}
                                      L();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind an accessor that starts on a line that starts with another
    /// member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAnAccessorOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _b; int P { get
                                      => _b; {|RH5104:// g|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind an arm of a switch expression that starts on a line that starts
    /// with another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindASwitchArmOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; int N(int a) => a switch { 1 =>
                                      2, {|RH5104:// arm|}
                                      _ => 3 };
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind an element of an initializer that starts on a line that starts
    /// with another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAnInitializerElementOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a; int[] _b = { 1 +
                                      1, {|RH5104:// e|}
                                      2 };
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind an attribute list that starts on a line that starts with another
    /// member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAnAttributeListOfAMemberOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int _a; [Obsolete(
                                      "x")] {|RH5104:// o|}
                                  void M()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a statement that starts on the line of the header of its own
    /// type, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAStatementOnTheLineOfTheHeaderOfItsType(string endOfLine)
    {
        const string source = """
                              class C { void M(int a) { a =
                                  1; {|RH5104:// s|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a statement that starts on a line that starts with the closing
    /// brace of another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAStatementOnTheLineOfTheClosingBraceOfAnotherMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                  } void N(int a) { a =
                                      1; {|RH5104:// s|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind an enum member that starts on a line that starts with another
    /// enum member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAnEnumMemberOnTheLineOfAnotherEnumMember(string endOfLine)
    {
        const string source = """
                              enum E
                              {
                                  A, B =
                                      1, {|RH5104:// b|}
                                  D
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a base list whose type starts on a line that starts with another
    /// type, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindABaseListOfATypeOnTheLineOfAnotherType(string endOfLine)
    {
        const string source = """
                              class A { } class B
                                  : A {|RH5104:// b|}
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a base list whose type starts on a line that starts with a top-
    /// level statement, because the comment would stand with that statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindABaseListOfATypeOnTheLineOfATopLevelStatement(string endOfLine)
    {
        const string source = """
                              var a = 1; class C
                                  : B {|RH5104:// b|}
                              {
                              }

                              class B
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind the type of a parameter whose attribute list starts on a line
    /// that starts with another member, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindTheTypeOfAParameterWithAnAttributeListOnTheLineOfAnotherMember(string endOfLine)
    {
        const string source = """
                              using System.Runtime.InteropServices;

                              class C
                              {
                                  int _a; void M([In]
                                                 int {|RH5104:/* b */|} b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a wrapped field that starts behind the opening brace of its
    /// type, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAWrappedFieldBehindTheOpeningBraceOfItsType(string endOfLine)
    {
        const string source = """
                              class C
                              { int _b =
                                  1; {|RH5104:// b|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind a wrapped <c>using</c> directive that starts behind another one goes above that line,
    /// because no member holds the directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAUsingDirectiveBehindAnotherUsingDirectiveGoesAboveTheLineOfBoth(string endOfLine)
    {
        const string source = """
                              using System; using Text =
                                  System.String; {|RH5104:// text|}

                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   // text
                                   using System; using Text =
                                       System.String;

                                   class C
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a declarator, a parameter, a statement, an accessor, an arm, or an element of an
    /// initializer goes above the line on which that code starts when the line starts with the member that holds the comment, and
    /// above the documentation of that member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentGoesAboveTheLineThatStartsWithTheMemberThatHoldsIt(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _x =
                                      1, {|RH5104:// d|}
                                      _y = 2;

                                  void M(int x =
                                             1, {|RH5104:// p|}
                                         int y = 2)
                                  {
                                  }

                                  /// <summary>N</summary>
                                  void N(int a) { a =
                                      1; {|RH5104:// s|}
                                  }

                                  int P { get
                                      => _x; {|RH5104:// g|}
                                  }

                                  int Q(int a) => a switch { 1 =>
                                      2, {|RH5104:// arm|}
                                      _ => 3 };

                                  int[] _b = { 1 +
                                      1, {|RH5104:// e|}
                                      2 };
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // d
                                       int _x =
                                           1,
                                           _y = 2;

                                       // p
                                       void M(int x =
                                                  1,
                                              int y = 2)
                                       {
                                       }

                                       // s
                                       /// <summary>N</summary>
                                       void N(int a) { a =
                                           1;
                                       }

                                       // g
                                       int P { get
                                           => _x;
                                       }

                                       // arm
                                       int Q(int a) => a switch { 1 =>
                                           2,
                                           _ => 3 };

                                       // e
                                       int[] _b = { 1 +
                                           1,
                                           2 };
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a top-level block, a wrapped top-level statement, or a top-level local function that starts
    /// behind another top-level statement goes above that line, as it does for the same statements in a method
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindATopLevelStatementThatStartsBehindAnotherStatementGoesAboveTheLineOfBoth(string endOfLine)
    {
        const string source = """
                              using System;

                              int a = 1; { a++;
                                  a++; } {|RH5104:// block|}

                              a++; a =
                                  2; {|RH5104:// wrapped|}

                              a++; [Obsolete]
                              void L() { } {|RH5104:// function|}
                              """;
        const string fixedSource = """
                                   using System;

                                   // block
                                   int a = 1; { a++;
                                       a++; }

                                   // wrapped
                                   a++; a =
                                       2;

                                   // function
                                   a++; [Obsolete]
                                   void L() { }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source,
                                             fixedSource,
                                             endOfLine,
                                             test =>
                                             {
                                                 test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                                 test.FixedState.OutputKind = OutputKind.ConsoleApplication;
                                             });
    }

    /// <summary>
    /// Verifies that a comment behind a wrapped field whose documentation stands on its first line goes above that line, because
    /// the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAWrappedFieldGoesAboveTheDocumentationOnItsFirstLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>b</summary> */ int _b =
                                      1; {|RH5104:// c|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // c
                                       /** <summary>b</summary> */ int _b =
                                           1;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a field whose documentation stands on the line of its attribute list goes above that line,
    /// because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAFieldBelowItsAttributeListGoesAboveTheDocumentationOnTheLineOfTheList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /** <summary>b</summary> */ [Obsolete]
                                  int _b; {|RH5104:// c|}
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       // c
                                       /** <summary>b</summary> */ [Obsolete]
                                       int _b;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a wrapped method whose documentation stands on its first line goes above that line, because
    /// the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAWrappedMethodGoesAboveTheDocumentationOnItsFirstLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>N</summary> */ void N(int a,
                                                                     int b) { } {|RH5104:// c|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // c
                                       /** <summary>N</summary> */ void N(int a,
                                                                          int b) { }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a parameter that starts on a line that starts with the documentation of its method goes
    /// above that line, because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAParameterGoesAboveTheDocumentationOnTheFirstLineOfTheMethod(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>N</summary> */ void N(int a =
                                                                         1, {|RH5104:// c|}
                                                                     int b = 2)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // c
                                       /** <summary>N</summary> */ void N(int a =
                                                                              1,
                                                                          int b = 2)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a statement that starts on a line that starts with the documentation of its method goes
    /// above that line, because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAStatementGoesAboveTheDocumentationOnTheFirstLineOfTheMethod(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>N</summary> */ void N(int a) { a =
                                      1; {|RH5104:// c|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // c
                                       /** <summary>N</summary> */ void N(int a) { a =
                                           1;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a base list whose type has its documentation on its first line goes above that line,
    /// because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindABaseListGoesAboveTheDocumentationOnTheFirstLineOfTheType(string endOfLine)
    {
        const string source = """
                              /** <summary>D</summary> */ class D
                                  : B {|RH5104:// c|}
                              {
                              }

                              class B
                              {
                              }
                              """;
        const string fixedSource = """
                                   // c
                                   /** <summary>D</summary> */ class D
                                       : B
                                   {
                                   }

                                   class B
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a wrapped enum member whose documentation stands on its first line goes above that line,
    /// because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAnEnumMemberGoesAboveTheDocumentationOnItsFirstLine(string endOfLine)
    {
        const string source = """
                              enum E
                              {
                                  /** <summary>A</summary> */ A =
                                      1, {|RH5104:// c|}
                                  B
                              }
                              """;
        const string fixedSource = """
                                   enum E
                                   {
                                       // c
                                       /** <summary>A</summary> */ A =
                                           1,
                                       B
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a wrapped field whose documentation starts on an earlier line and ends on its first line
    /// goes above that line, because the documentation does not stand on the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAWrappedFieldGoesAboveTheDocumentationThatEndsOnItsFirstLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>
                                  b</summary> */ int _b =
                                      1; {|RH5104:// c|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // c
                                       /** <summary>
                                       b</summary> */ int _b =
                                           1;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment that stands on the line of the documentation of its method, because the
    /// comment would pass that documentation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedPastADocumentationCommentOnTheLineOfTheComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>M</summary> */ void M(int a, {|RH5104:// c|}
                                                                     int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered when an ordinary comment stands between the documentation on the first line of a
    /// wrapped field and the comment, because the comment would pass that ordinary comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedPastAnOrdinaryCommentBehindTheDocumentationOfAWrappedField(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>b</summary> */ {|RH5104:/* b */|} int _b =
                                      1; {|RH5104:// c|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a wrapped field that starts on a line that starts with another
    /// member and its documentation, because the comment would stand with that other code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedBehindAFieldOnTheLineOfAnotherMemberWithItsDocumentation(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>a</summary> */ int _a; int _b =
                                      1; {|RH5104:// c|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a wrapped statement when a <c>/** */</c> comment that documents
    /// nothing starts the first line of the statement, because the comment would pass it, while that <c>/** */</c> comment gets
    /// its own fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedPastADocumentationCommentThatDocumentsNothingInFrontOfAWrappedStatement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      {|RH5104:/** x */|} a =
                                          1; {|RH5104:// c|}
                                  }
                              }
                              """;
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

        await Verify(sourceWithEndOfLine);

        var plainSource = RemoveMarkup(sourceWithEndOfLine);
        var documentationCommentActions = await GetCommentActionsAsync("/** x */");
        var lineCommentActions = await GetCommentActionsAsync("// c");

        Assert.IsNotEmpty(documentationCommentActions, "The comment in front of the statement must keep its code fix.");
        Assert.IsEmpty(lineCommentActions, "No code fix may be offered for the comment that would pass the comment in front of the statement.");

        async Task<List<CodeAction>> GetCommentActionsAsync(string comment)
        {
            return await GetCodeFixActionsAsync(plainSource,
                                                RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId,
                                                root => Location.Create(root.SyntaxTree,
                                                                        new TextSpan(plainSource.IndexOf(comment, StringComparison.Ordinal),
                                                                                     comment.Length)));
        }
    }

    /// <summary>
    /// Verifies the example of RH5104-007: no code fix is offered for a comment behind the closing brace of a type when the documentation of a member
    /// inside the type stands between the first line of the type and the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task SpecExampleNoFixIsOfferedPastTheDocumentationOfAMemberInsideTheTypeThatEndsInFrontOfTheComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// First
                                  /// </summary>
                                  int _a; } {|RH5104:// type|}
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a) { a =
                                        1; {|#0:// first|}
                                    }

                                    void N(int a) { a =
                                        2; {|#1:// second|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     // first
                                     void M(int a) { a =
                                         1;
                                     }

                                     // second
                                     void N(int a) { a =
                                         2;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode, fixedCode, Diagnostics(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}