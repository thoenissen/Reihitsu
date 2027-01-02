using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the line breaks inside an attribute list's brackets (FMT-BREAK-068): a line break behind the
/// <c>[</c>, between the target name and its colon, behind the colon, and in front of the <c>]</c> is joined on every owner of
/// an attribute list, while a comment, a directive, or disabled text in such a gap keeps its line break, and a line break
/// between two attributes is left to other requirements
/// </summary>
[TestClass]
public class AttributeListBracketJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The declarations every fixture of a member uses
    /// </summary>
    private const string Prefix = """
                                  using System;

                                  class A : Attribute;

                                  class B : Attribute;

                                  class C
                                  {

                                  """;

    /// <summary>
    /// The end of every fixture of a member
    /// </summary>
    private const string Suffix = """

                                  }
                                  """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the example of the requirement: a line break around the target's colon, behind <c>[</c>, and in front of
    /// <c>]</c> is joined on a method, a parameter, an accessor on its property's line, and a lambda's own list, and a list with a
    /// line break in its target specifier is split into lists that each hold the joined specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleLineBreaksInsideTheBracketsAreJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 [return
                                     : A]
                                 int M() => 1;

                                 [return:
                                     A]
                                 int N() => 1;

                                 [A
                                 ]
                                 void K()
                                 {
                                 }

                                 [
                                     A]
                                 void L()
                                 {
                                 }

                                 [method:
                                     A, B]
                                 void U()
                                 {
                                 }

                                 void P([
                                     A] int a, int b)
                                 {
                                 }

                                 int S { [return:
                                     A] get; set; }

                                 void T()
                                 {
                                     Func<int, int> f = [param:
                                         A] (int x) => x;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    [return: A]
                                    int M()
                                    {
                                        return 1;
                                    }

                                    [return: A]
                                    int N()
                                    {
                                        return 1;
                                    }

                                    [A]
                                    void K()
                                    {
                                    }

                                    [A]
                                    void L()
                                    {
                                    }

                                    [method: A]
                                    [method: B]
                                    void U()
                                    {
                                    }

                                    void P([A] int a, int b)
                                    {
                                    }

                                    int S { [return: A] get; set; }

                                    void T()
                                    {
                                        Func<int, int> f = [param: A] (int x) => x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of the other side of the requirement: a comment behind the colon keeps its line break, and a line
    /// break between two attributes of a parameter's list stays, so that parameter list keeps one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-062")]
    public void SpecExampleCommentAndLineBreakBetweenTwoAttributesKeepTheirLineBreaks()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 [method: // c
                                     A]
                                 void O()
                                 {
                                 }

                                 void Q([A,
                                     B] int a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    [method: // c
                                        A]
                                    void O()
                                    {
                                    }

                                    void Q([A,
                                            B] int a,
                                           int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the four gaps are joined on the lists of the compilation unit, a type, a delegate, an enum member, a record's
    /// primary-constructor parameter, and a type parameter, and that a blank line in a gap is removed with the line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    public void GapsAreJoinedOnTheCompilationUnitTypesEnumMembersAndTypeParameters()
    {
        // Arrange
        const string input = """
                             using System;

                             [assembly:
                                 A]
                             [module
                                 : A]

                             [

                                 A]
                             class K
                             {
                             }

                             [A
                             ]
                             delegate void D();

                             enum E
                             {
                                 [
                                     A]
                                 X,
                             }

                             record R([property:
                                 A] int X, int Y);

                             class G<[
                                 A] T, U>
                             {
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: A]
                                [module: A]

                                [A]
                                class K;

                                [A]
                                delegate void D();

                                enum E
                                {
                                    [A]
                                    X
                                }

                                record R([property: A] int X, int Y);

                                class G<[A] T, U>;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the four gaps are joined on the lists of an indexer's parameter, an accessor of a property laid out over
    /// several lines, a local function, a lambda's parameter, and a lambda's own lists of every target, and that the lists around
    /// them return to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-027")]
    public void GapsAreJoinedOnIndexerParametersAccessorsLocalFunctionsAndLambdas()
    {
        // Arrange
        const string input = Prefix
                             + """
                                   int this[[A
                                       ] int i, int j] => i;

                                   int P
                                   {
                                       [
                                           A]
                                       get
                                       {
                                           return 1;
                                       }
                                   }

                                   void F()
                                   {
                                       [method
                                           :
                                           A]
                                       void L()
                                       {
                                       }

                                       Func<int, int> f = [
                                           A] (int x) => x;
                                       Func<int, int> g = [return:
                                           A
                                           ] (int x) => x;
                                       Func<int, int, int> h = (int x, [A
                                           ] int y) => x;
                                       Func<int, int> k = [param
                                           : A] (int x) => x;
                                   }
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                      int this[[A] int i, int j] => i;

                                      int P
                                      {
                                          [A]
                                          get => 1;
                                      }

                                      void F()
                                      {
                                          [method: A]
                                          void L()
                                          {
                                          }

                                          Func<int, int> f = [A] (int x) => x;
                                          Func<int, int> g = [return: A] (int x) => x;
                                          Func<int, int, int> h = (int x, [A] int y) => x;
                                          Func<int, int> k = [param: A] (int x) => x;
                                      }
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break in front of the <c>]</c> behind a trailing comma is joined on a method's list and on a
    /// parameter's list, and that the parameter list returns to one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakInFrontOfTheClosingBracketBehindATrailingCommaIsJoined()
    {
        // Arrange
        const string input = Prefix
                             + """
                                   [A,
                                   ]
                                   void V()
                                   {
                                   }

                                   void W([A,
                                       ] int a, int b)
                                   {
                                   }
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                      [A,]
                                      void V()
                                      {
                                      }

                                      void W([A,] int a, int b)
                                      {
                                      }
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list the structural transforms split, whose target specifier is wrapped behind the <c>[</c> or in front
    /// of the colon, gives every created list the joined specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-STRUCT-028")]
    public void SplitListWithAWrappedSpecifierGivesEveryCreatedListTheJoinedSpecifier()
    {
        // Arrange
        const string input = Prefix
                             + """
                                   [
                                       method: A, B]
                                   void M()
                                   {
                                   }

                                   [method
                                       : A, B]
                                   void N()
                                   {
                                   }
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                      [method: A]
                                      [method: B]
                                      void M()
                                      {
                                      }

                                      [method: A]
                                      [method: B]
                                      void N()
                                      {
                                      }
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a list whose specifier holds a line break, written <c>///</c> and
    /// <c>/** */</c>, stays in front of the first list and keeps documenting the method, once the list is split and joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    public void DocumentationCommentInFrontOfAJoinedListKeepsDocumentingTheMethod()
    {
        // Arrange
        const string input = Prefix
                             + """
                                   /// <summary>
                                   /// M
                                   /// </summary>
                                   [method:
                                       A, B]
                                   void M()
                                   {
                                   }

                                   /** <summary>N</summary> */
                                   [
                                       A, B]
                                   void N()
                                   {
                                   }
                               """
                             + Suffix;
        const string expected = Prefix
                                + """
                                      /// <summary>
                                      /// M
                                      /// </summary>
                                      [method: A]
                                      [method: B]
                                      void M()
                                      {
                                      }

                                      /** <summary>N</summary> */
                                      [A]
                                      [B]
                                      void N()
                                      {
                                      }
                                  """
                                + Suffix;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in one of the four gaps keeps its line break, whether it stands on
    /// the line in front of the line break or on a line of its own, and that the output is a fixed point
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="front">The text at the end of the line in front of the kept line break</param>
    /// <param name="behind">The text at the start of the line behind the kept line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("    [ /* c */\n        A]\n    void M()\n    {\n    }", "[ /* c */", "A]", DisplayName = "Block comment behind the opening bracket")]
    [DataRow("    [\n        /* c */ A]\n    void M()\n    {\n    }", "[", "/* c */ A]", DisplayName = "Block comment on its own line behind the opening bracket")]
    [DataRow("    [\n        /** d */ A]\n    void M()\n    {\n    }", "[", "/** d */ A]", DisplayName = "Delimited documentation comment behind the opening bracket")]
    [DataRow("    [\n#pragma warning disable CS0618\n        A]\n    void M()\n    {\n    }", "#pragma warning disable CS0618", "A]", DisplayName = "Pragma directive behind the opening bracket")]
    [DataRow("    [\n#if NEVER\n        B,\n#endif\n        A]\n    void M()\n    {\n    }", "#endif", "A]", DisplayName = "Disabled text behind the opening bracket")]
    [DataRow("    [A // c\n    ]\n    void M()\n    {\n    }", "[A // c", "]", DisplayName = "End-of-line comment in front of the closing bracket")]
    [DataRow("    [return: // c\n        A]\n    int M()\n    {\n        return 1;\n    }", "[return: // c", "A]", DisplayName = "End-of-line comment behind the colon")]
    [DataRow("    [return /* c */\n        : A]\n    int M()\n    {\n        return 1;\n    }", "[return /* c */", ": A]", DisplayName = "Block comment in front of the colon")]
    public void TriviaInAGapKeepsItsLineBreak(string member, string front, string behind)
    {
        // Arrange
        var input = $"{Prefix}{member}{Suffix}";

        // Act & Assert
        AssertLineBreakIsKept(input, front, behind);
    }

    /// <summary>
    /// Verifies the case of FMT-BREAK-062 that a comment behind the opening bracket of a parameter's list keeps its line break,
    /// which counts, so the parameter list gets one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-062")]
    public void CommentBehindTheOpeningBracketOfAParameterListKeepsOneParameterPerLine()
    {
        // Arrange
        const string input = Prefix
                             + """
                                   void P([ // c
                                       A] int a, int b)
                                   {
                                   }
                               """
                             + Suffix;

        // Act & Assert
        AssertLineBreakIsKept(input, "[ // c", "A] int a,");
        AssertLineBreakIsKept(input, "A] int a,", "int b)");
    }

    #endregion // Methods
}