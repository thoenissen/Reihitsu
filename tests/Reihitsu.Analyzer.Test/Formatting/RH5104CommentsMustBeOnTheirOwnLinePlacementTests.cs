using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the line above which <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> puts a comment: the line on
/// which the whole code in front of the comment starts, above its attribute lists and documentation, or the comment's own line,
/// and the places for which the fix is withheld
/// </summary>
[TestClass]
public class RH5104CommentsMustBeOnTheirOwnLinePlacementTests : BatchCodeFixTestsBase<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment behind the last line of a field, a member, a base list, or an arm of a
    /// switch expression that spans lines goes above the line on which that code starts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    [Requirement("RH5104-004")]
    public async Task ACommentBehindAMemberABaseListOrAnArmGoesAboveItsFirstLine(string endOfLine)
    {
        const string source = """
                              class Base
                              {
                              }

                              class Derived
                                  : Base {|RH5104:// base|}
                              {
                                  private readonly int _a =
                                      1; {|RH5104:// field|}

                                  int M(int a)
                                      => a; {|RH5104:// member|}

                                  int N(int a)
                                  {
                                      return a switch
                                             {
                                                 1 =>
                                                     2, {|RH5104:// arm|}
                                                 _ =>
                                                     0 {|RH5104:// last arm|}
                                             };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class Base
                                   {
                                   }

                                   // base
                                   class Derived
                                       : Base
                                   {
                                       // field
                                       private readonly int _a =
                                           1;

                                       // member
                                       int M(int a)
                                           => a;

                                       int N(int a)
                                       {
                                           return a switch
                                                  {
                                                      // arm
                                                      1 =>
                                                          2,
                                                      // last arm
                                                      _ =>
                                                          0
                                                  };
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind another token of a statement, and one on a line that starts with a
    /// closing brace, goes above its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentInsideAStatementOrBehindAClosingBraceGoesAboveItsOwnLine(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      M(a, {|RH5104:// inside|}
                                        b);

                                      if (a > 0)
                                      {
                                          a++;
                                      } {|RH5104:// brace|}

                                      Action f = () =>
                                                 {
                                                     a++;
                                                 }; {|RH5104:// body|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           // inside
                                           M(a,
                                             b);

                                           if (a > 0)
                                           {
                                               a++;
                                           // brace
                                           }

                                           Action f = () =>
                                                      {
                                                          a++;
                                                      // body
                                                      };
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a <c>using</c> directive, a member with an attribute list, an enum
    /// member, or a member with other code behind the comment goes above the code in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAUsingDirectiveAnEnumMemberOrInFrontOfOtherCodeGoesAboveTheCodeInFrontOfIt(string endOfLine)
    {
        const string source = """
                              using System;
                              using Text =
                                  System.String; {|RH5104:// alias|}

                              class C
                              {
                                  [Obsolete]
                                  private Text _a; {|RH5104:// attributed|}

                                  private int _b =
                                      1; {|RH5104:/* two */|} private int _c;
                              }

                              enum E
                              {
                                  A =
                                      1, {|RH5104:// first|}
                                  B
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   // alias
                                   using Text =
                                       System.String;

                                   class C
                                   {
                                       // attributed
                                       [Obsolete]
                                       private Text _a;

                                       /* two */
                                       private int _b =
                                           1; private int _c;
                                   }

                                   enum E
                                   {
                                       // first
                                       A =
                                           1,
                                       B
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind an accessor, an argument, or an initializer member that spans lines
    /// goes above its first line, and one in front of the last token goes above its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAnAccessorOrAListElementGoesAboveItsFirstLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;
                                  int _b =
                                      1 {|RH5104:/* one */|};

                                  public int X { get; set; }

                                  int P
                                  {
                                      get
                                          => _a; {|RH5104:// getter|}
                                      set { _a = value; }
                                  }

                                  C M(int a, int b)
                                  {
                                      M(a, {|RH5104:// inside|}
                                        b);
                                      M(a +
                                            1, {|RH5104:// argument|}
                                        b);

                                      return new C
                                             {
                                                 X =
                                                     1, {|RH5104:// value|}
                                             };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _a;
                                       int _b =
                                           /* one */
                                           1 ;

                                       public int X { get; set; }

                                       int P
                                       {
                                           // getter
                                           get
                                               => _a;
                                           set { _a = value; }
                                       }

                                       C M(int a, int b)
                                       {
                                           // inside
                                           M(a,
                                             b);
                                           // argument
                                           M(a +
                                                 1,
                                             b);

                                           return new C
                                                  {
                                                      // value
                                                      X =
                                                          1,
                                                  };
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: where several statements end at the same token, the comment goes above the innermost
    /// one, and behind a <c>catch</c> clause above that clause
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAnEmbeddedStatementGoesAboveTheInnermostStatement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      if (a > 0)
                                          b = 1; {|RH5104:// one|}

                                      if (a > 1)
                                          b = 2;
                                      else
                                          b =
                                              3; {|RH5104:// two|}

                                      if (a > 2)
                                      { b = 4; } {|RH5104:// block|}

                                      try
                                      {
                                          b++;
                                      }
                                      catch { } {|RH5104:// ignored|}

                                      x:
                                      b =
                                          5; {|RH5104:// label|}

                                      goto x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           if (a > 0)
                                               // one
                                               b = 1;

                                           if (a > 1)
                                               b = 2;
                                           else
                                               // two
                                               b =
                                                   3;

                                           if (a > 2)
                                           // block
                                           { b = 4; }

                                           try
                                           {
                                               b++;
                                           }
                                           // ignored
                                           catch { }

                                           x:
                                           // label
                                           b =
                                               5;

                                           goto x;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a member with documentation or attribute lists goes above both, and
    /// one behind the closing brace of its body stays with that brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAMemberGoesAboveItsDocumentationAndAttributeLists(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /// <summary>
                                  /// Number of items
                                  /// </summary>
                                  private int _a; {|RH5104:// documented|}

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  [Obsolete]
                                  void M() { } {|RH5104:// both|}

                                  // note
                                  /// <summary>B</summary>
                                  private int _b =
                                      1; {|RH5104:// wrapped|}

                                  /// <summary>
                                  /// Ends
                                  /// </summary>
                                  void N()
                                  {
                                  } {|RH5104:// brace|}
                              }

                              enum E
                              {
                                  /// <summary>
                                  /// First
                                  /// </summary>
                                  A, {|RH5104:// first|}
                                  B
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       // documented
                                       /// <summary>
                                       /// Number of items
                                       /// </summary>
                                       private int _a;

                                       // both
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       [Obsolete]
                                       void M() { }

                                       // note
                                       // wrapped
                                       /// <summary>B</summary>
                                       private int _b =
                                           1;

                                       /// <summary>
                                       /// Ends
                                       /// </summary>
                                       void N()
                                       {
                                       // brace
                                       }
                                   }

                                   enum E
                                   {
                                       // first
                                       /// <summary>
                                       /// First
                                       /// </summary>
                                       A,
                                       B
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the first line of a declaration, behind one of its attribute lists,
    /// or in front of its first line goes above its documentation and attribute lists, and one behind a later line or behind an
    /// attribute list of the assembly above its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindTheFirstLineOfAMemberOrBehindAnAttributeListGoesAboveItsDocumentationAndAttributeLists(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Reflection;

                              [assembly: AssemblyTitle("x")]
                              [assembly: AssemblyVersion("1.0")] {|RH5104:// version|}

                              /// <summary>
                              /// Items
                              /// </summary>
                              class C {|RH5104:// type|}
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  [Obsolete]
                                  void M(int a, {|RH5104:// first|}
                                         int b) {|RH5104:// second|}
                                  {
                                  }

                                  [Obsolete]
                                  void N() {|RH5104:// header|}
                                  {
                                  }

                                  /// <summary>
                                  /// Ends
                                  /// </summary>
                                  [Obsolete] {|RH5104:// list|}
                                  void O()
                                  {
                                  }

                                  [Obsolete]
                                  {|RH5104:/* lead */|} void P()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Reflection;

                                   [assembly: AssemblyTitle("x")]
                                   // version
                                   [assembly: AssemblyVersion("1.0")]

                                   // type
                                   /// <summary>
                                   /// Items
                                   /// </summary>
                                   class C
                                   {
                                       // first
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       [Obsolete]
                                       void M(int a,
                                              // second
                                              int b)
                                       {
                                       }

                                       // header
                                       [Obsolete]
                                       void N()
                                       {
                                       }

                                       // list
                                       /// <summary>
                                       /// Ends
                                       /// </summary>
                                       [Obsolete]
                                       void O()
                                       {
                                       }

                                       /* lead */
                                       [Obsolete]
                                       void P()
                                       {
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered where the target line begins inside a literal or a comment,
    /// or where the comment stands directly behind the literal its line begins in
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-006")]
    public async Task NoFixIsOfferedWhereTheTargetLineBeginsInsideALiteralOrDirectlyBehindIt(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  /** <summary>
                                  M</summary> */ void M() { } {|RH5104:// c|}

                                  void N(int x)
                                  {
                                      var a = @"a
                              b" + {|RH5104:/* c */|} x;
                                      var b = """
                                          a
                                          """ + {|RH5104:/* c */|} x;
                                      var c = $"""
                                          {x}
                                          """ + {|RH5104:/* c */|} x;
                                      var d = """
                                          a
                                          """u8.Length + {|RH5104:/* c */|} x;
                                      var e = $@"a
                              {x}b" + {|RH5104:/* c */|} x;
                                      var g = @$"a
                              {x}b" + {|RH5104:/* c */|} x;
                                      var f = $"{
                                          x}" + {|RH5104:/* c */|} x;
                                      var h = $"""
                                          {x}
                                          """ {|RH5104:/* c */|};
                                      var i = @"a
                              b"; var j =
                                          1; {|RH5104:// c|}
                                      string.Concat("a", """
                                          b
                                          """ {|RH5104:/* c */|});
                                  }
                              }
                              """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the last token of a statement or an argument that ends with a
    /// string or an interpolated string over several lines goes above the line on which that code starts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-006")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindCodeThatEndsWithAStringOverSeveralLinesGoesAboveThatCode(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(int x)
                                  {
                                      var s = """
                                              a
                                              """; {|RH5104:// text|}
                                      var t = $"{
                                          x
                                      }"; {|RH5104:// hole|}
                                      N("""
                                        a
                                        """, {|RH5104:// argument|}
                                        x);

                                      return s;
                                  }

                                  void N(string s, int x)
                                  {
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(int x)
                                       {
                                           // text
                                           var s = """
                                                   a
                                                   """;
                                           // hole
                                           var t = $"{
                                               x
                                           }";
                                           // argument
                                           N("""
                                             a
                                             """,
                                             x);

                                           return s;
                                       }

                                       void N(string s, int x)
                                       {
                                       }
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered where the documentation, the attribute list, or the first
    /// token of the member in front of the comment stands behind another member on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedWhereTheMemberStartsBehindAnotherMember(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int _a; /// Number of items.
                                  int _b; {|RH5104:// items|}

                                  int _c; [Obsolete]
                                  int _d; {|RH5104:// attributed|}

                                  int _e; int _f =
                                      1; {|RH5104:// wrapped|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is offered when the local function or the wrapped statement in front of the comment starts behind
    /// another statement on its line, and that the comment goes above that line: only a member that starts behind other code
    /// withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAStatementThatStartsBehindAnotherStatementGoesAboveTheLineOfBoth(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; [Obsolete]
                                      void L() { } {|RH5104:// l|}

                                      L();
                                  }

                                  void N(int a, int b)
                                  {
                                      a++; b =
                                          1; {|RH5104:// c|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(int a)
                                       {
                                           // l
                                           a++; [Obsolete]
                                           void L() { }

                                           L();
                                       }

                                       void N(int a, int b)
                                       {
                                           // c
                                           a++; b =
                                               1;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a <c>///</c> or <c>/** */</c> comment that would document a declaration above
    /// its target line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedWhereTheCommentWouldBecomeDocumentation(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int _a; {|RH5104:/// detached|}
                                  // note
                                  /// <summary>B</summary>
                                  int _b;

                                  [Obsolete] {|RH5104:/** behind the attribute */|}
                                  void M(
                                      int x)
                                  {
                                  }

                                  [Obsolete]
                                  {|RH5104:/** in front of the method */|} void P()
                                  {
                                  }

                                  [Obsolete]
                                  void O() { } {|RH5104:/// behind an attributed member|}
                              }

                              class D
                              {
                                  int _c =
                                      1; {|RH5104:/// behind the last line|}
                              }

                              class F
                              {
                                  void N() { } {|RH5104:/// last|}
                              }

                              enum E
                              {
                                  A {|RH5104:/// last|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a <c>///</c> comment above a later line of a declaration or above a closing brace,
    /// and a <c>//</c> comment above a member, are moved
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-008")]
    public async Task ACommentThatDocumentsNothingAboveItsTargetLineIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a,
                                         int b) {|RH5104:/// parameters|}
                                  {
                                  }
                              }

                              class D
                              {
                                  void M()
                                  {
                                  } {|RH5104:/// brace|}
                              }

                              class E
                              {
                                  void M() { } {|RH5104:// ordinary|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a,
                                              /// parameters
                                              int b)
                                       {
                                       }
                                   }

                                   class D
                                   {
                                       void M()
                                       {
                                       /// brace
                                       }
                                   }

                                   class E
                                   {
                                       // ordinary
                                       void M() { }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind an attribute list that spans lines goes above the line on which the first attribute list
    /// of the member starts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAWrappedAttributeListGoesAboveTheFirstLineOfTheList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete(
                                      "x")] {|RH5104:// c|}
                                  void M()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       // c
                                       [Obsolete(
                                           "x")]
                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a base list on a line below its documented type goes above the documentation of the type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindTheWrappedBaseListOfADocumentedTypeGoesAboveTheDocumentation(string endOfLine)
    {
        const string source = """
                              class B
                              {
                              }

                              /// <summary>
                              /// Items
                              /// </summary>
                              class D
                                  : B {|RH5104:// base|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class B
                                   {
                                   }

                                   // base
                                   /// <summary>
                                   /// Items
                                   /// </summary>
                                   class D
                                       : B
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a local function, or behind its header, goes above the attribute lists of the local
    /// function
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindALocalFunctionWithAttributesGoesAboveTheAttributes(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      [Obsolete]
                                      void K() { } {|RH5104:// whole|}

                                      [Obsolete]
                                      void L() {|RH5104:// header|}
                                      {
                                      }

                                      K();
                                      L();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           // whole
                                           [Obsolete]
                                           void K() { }

                                           // header
                                           [Obsolete]
                                           void L()
                                           {
                                           }

                                           K();
                                           L();
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a modifier of a member with an attribute list goes above the attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAModifierGoesAboveTheAttributes(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete]
                                  public {|RH5104:/* c */|} void M()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       /* c */
                                       [Obsolete]
                                       public void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on a line that starts with a documented member goes above the documentation of that member, also
    /// behind another member on the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindASecondMemberOnTheFirstLineOfADocumentedMemberGoesAboveTheDocumentation(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>S</summary>
                                  int _s; int _t; {|RH5104:// t|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // t
                                       /// <summary>S</summary>
                                       int _s; int _t;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a parameter whose attribute list stands on the line above goes above the attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindAParameterGoesAboveTheAttributesOfTheParameter(string endOfLine)
    {
        const string source = """
                              using System.Runtime.InteropServices;

                              class C
                              {
                                  void M(
                                      [In]
                                      int a {|RH5104:// p|}
                                  )
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System.Runtime.InteropServices;

                                   class C
                                   {
                                       void M(
                                           // p
                                           [In]
                                           int a
                                       )
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the block of a <c>finally</c>, a <c>checked</c>, or an <c>unsafe</c> statement goes above
    /// the line of the block, not above the whole statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindTheBodyOfAFinallyCheckedOrUnsafeStaysWithThatBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  unsafe void M(int a)
                                  {
                                      try
                                      {
                                          a++;
                                      }
                                      finally
                                      { a++; } {|RH5104:// finally|}

                                      checked
                                      { a++; } {|RH5104:// checked|}

                                      unsafe
                                      { a++; } {|RH5104:// unsafe|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       unsafe void M(int a)
                                       {
                                           try
                                           {
                                               a++;
                                           }
                                           finally
                                           // finally
                                           { a++; }

                                           checked
                                           // checked
                                           { a++; }

                                           unsafe
                                           // unsafe
                                           { a++; }
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the embedded statement of a loop, a <c>using</c>, a <c>lock</c>, or a <c>fixed</c>
    /// statement goes above that statement, below the header
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindTheBodyOfALoopOrAScopeGoesAboveThatBody(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  unsafe void M(int[] v, IDisposable d, object o, int b)
                                  {
                                      while (b > 0)
                                          b +=
                                              1; {|RH5104:// while|}

                                      for (var i = 0; i < b; i++)
                                          b +=
                                              2; {|RH5104:// for|}

                                      foreach (var x in v)
                                          b +=
                                              x; {|RH5104:// foreach|}

                                      using (d)
                                          b +=
                                              4; {|RH5104:// using|}

                                      lock (o)
                                          b +=
                                              5; {|RH5104:// lock|}

                                      fixed (int* p = v)
                                          b +=
                                              *p; {|RH5104:// fixed|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       unsafe void M(int[] v, IDisposable d, object o, int b)
                                       {
                                           while (b > 0)
                                               // while
                                               b +=
                                                   1;

                                           for (var i = 0; i < b; i++)
                                               // for
                                               b +=
                                                   2;

                                           foreach (var x in v)
                                               // foreach
                                               b +=
                                                   x;

                                           using (d)
                                               // using
                                               b +=
                                                   4;

                                           lock (o)
                                               // lock
                                               b +=
                                                   5;

                                           fixed (int* p = v)
                                               // fixed
                                               b +=
                                                   *p;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the body of a method that stands on one line below the header goes above the method,
    /// because the body is not a statement of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindABodyOnItsOwnLineGoesAboveTheMember(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _b;

                                  void M()
                                  { _b = 1; } {|RH5104:// c|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _b;

                                       // c
                                       void M()
                                       { _b = 1; }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a call whose last line starts with the closing brace of a lambda body goes above that
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindACallThatEndsWithALambdaBodyGoesAboveTheClosingBrace(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Action a, int b)
                                  {
                                      M(() =>
                                        {
                                            b++;
                                        }, b); {|RH5104:// body|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Action a, int b)
                                       {
                                           M(() =>
                                             {
                                                 b++;
                                             // body
                                             }, b);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a <c>/** */</c> comment behind a modifier of a member with an attribute list
    /// and for a <c>///</c> comment behind the last declarator of a wrapped field, which would document the member above its
    /// first line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-008")]
    public async Task NoFixIsOfferedForADocumentationCommentBehindAModifierOrTheLastDeclarator(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete]
                                  public {|RH5104:/** c */|} void M()
                                  {
                                  }

                                  int _x = 1,
                                      _y = 2; {|RH5104:/// declarator|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment between a string over several lines and the closing bracket of its
    /// list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-006")]
    public async Task NoFixIsOfferedForACommentDirectlyBehindAStringThatIsTheLastElement(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  void M(string s)
                                  {
                                      M("""
                                        a
                                        """ {|RH5104:/* c */|});
                                  }
                              }
                              """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above the comment and keeps the one that stands above the target line, where
    /// the target line is not the comment's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-005")]
    [Requirement("RH5104-010")]
    public async Task ABlankLineAboveTheTargetLineStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      a++;
                                      a = M(a +
                                            1); {|RH5104:// first|}

                                      a = M(a +
                                            2); {|RH5104:// second|}

                                      return a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           a++;
                                           // first
                                           a = M(a +
                                                 1);

                                           // second
                                           a = M(a +
                                                 2);

                                           return a;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment is written in the indentation of the target line, not in that of its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-010")]
    public async Task TheMovedCommentIsIndentedLikeTheTargetLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a
                                          = 1; {|RH5104:// a|}

                                int _b
                                      = 2; {|RH5104:/* b */|}
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       // a
                                       int _a
                                               = 1;

                                     /* b */
                                     int _b
                                           = 2;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive between the target line and the comment withholds the fix,
    /// and the fix of a second comment is offered once the first one stands above the statement; the two comments then stand
    /// above it in the order they were written, and the comments behind an own-line comment and behind a directive stay
    /// reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-010")]
    public async Task ACommentIsMovedOnceTheCommentInFrontOfItStandsAboveTheTargetLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int a, int b)
                                  {
                                      N(a, {|RH5104:// first|}
                                        b); {|RH5104:// second|}
                                      N(a,
                                        // about b
                                        b); {|RH5104:// third|}
                                      a =
                              #if X
                                          2;
                              #else
                                          1; {|RH5104:// fourth|}
                              #endif
                                  }
                              }
                              """;
        const string firstFixedSource = """
                                        class C
                                        {
                                            void N(int a, int b)
                                            {
                                                // first
                                                N(a,
                                                  b); // second
                                                N(a,
                                                  // about b
                                                  b); // third
                                                a =
                                        #if X
                                                    2;
                                        #else
                                                    1; // fourth
                                        #endif
                                            }
                                        }
                                        """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int a, int b)
                                       {
                                           // first
                                           // second
                                           N(a,
                                             b);
                                           N(a,
                                             // about b
                                             b); {|RH5104:// third|}
                                           a =
                                   #if X
                                               2;
                                   #else
                                               1; {|RH5104:// fourth|}
                                   #endif
                                       }
                                   }
                                   """;

        Assert.AreEqual(ConvertEndOfLine(firstFixedSource, endOfLine), await ApplyCodeFixAsync(ConvertEndOfLine(RemoveMarkup(source), endOfLine)));

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;

                         // The first pass moves the first comment, and the second pass the one behind it
                         test.NumberOfFixAllIterations = 2;
                         test.NumberOfFixAllInDocumentIterations = 2;
                         test.NumberOfFixAllInProjectIterations = 2;
                     });
    }

    /// <summary>
    /// Verifies that a comment behind the first, the second, or the last of three elements that each span lines goes above the
    /// first line of the element it stands behind, the last one in front of the closing bracket of the list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-010")]
    public async Task ACommentBehindOneOfThreeWrappedElementsGoesAboveTheFirstLineOfThatElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b, int c)
                                  {
                                      return M(
                                          a +
                                              1, {|RH5104:// first|}
                                          b +
                                              2, {|RH5104:// second|}
                                          c +
                                              3 {|RH5104:// third|}
                                      );
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b, int c)
                                       {
                                           return M(
                                               // first
                                               a +
                                                   1,
                                               // second
                                               b +
                                                   2,
                                               // third
                                               c +
                                                   3
                                           );
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a comment behind a member with a <c>///</c> or <c>/** */</c> comment behind its
    /// first attribute list, which documents nothing there, because the comment would go above that other comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5104-007")]
    public async Task NoFixIsOfferedPastADocumentationCommentThatStandsBehindAnAttributeList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete]
                                  /// <summary>A</summary>
                                  [CLSCompliant(false)]
                                  void M() { } {|RH5104:// a|}

                                  [Obsolete]
                                  /** <summary>B</summary> */
                                  void N() { } {|RH5104:// b|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    [Obsolete]
                                    private int _a =
                                        1; {|#0:// field|}

                                    int M(int a)
                                    {
                                        return M(a +
                                                 1); {|#1:// statement|}
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     // field
                                     [Obsolete]
                                     private int _a =
                                         1;

                                     int M(int a)
                                     {
                                         // statement
                                         return M(a +
                                                  1);
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode, fixedCode, Diagnostics(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}