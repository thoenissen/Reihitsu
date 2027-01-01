using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6026KeywordsMustBePrecededBySpaceAnalyzer"/> and <see cref="RH6026KeywordsMustBePrecededBySpaceCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6026KeywordsMustBePrecededBySpaceAnalyzerTests : BatchCodeFixTestsBase<RH6026KeywordsMustBePrecededBySpaceAnalyzer, RH6026KeywordsMustBePrecededBySpaceCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that a keyword glued to the token in front of it is reported, and that the fix writes one space there
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyGluedKeywordIsReportedAndFixed(string code)
    {
        await Verify(Regex.Replace(code, "@([a-z]+)", "{|RH6026:$1|}", RegexOptions.None, Regex.InfiniteMatchTimeout), code.Replace("@", " "));
    }

    /// <summary>
    /// Verifies that a keyword behind two spaces is reported, and that the fix leaves one space
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyKeywordBehindTwoSpacesIsReportedAndFixed(string code)
    {
        await Verify(Regex.Replace(code, "@([a-z]+)", "  {|RH6026:$1|}", RegexOptions.None, Regex.InfiniteMatchTimeout), code.Replace("@", " "));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the example of the requirement: a <c>switch</c>, a <c>with</c>, and a <c>when</c> that is glued to the token in
    /// front of it, or set off by more than one space or by a tab, is reported on the keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    public async Task SpecExampleEveryGapOtherThanOneSpaceIsReported()
    {
        const string testData = """
                                using System;

                                record P(int X)
                                {
                                    P Q()
                                    {
                                        return this;
                                    }

                                    int M(int[] arr, int i, bool b, Range r)
                                    {
                                        var p = Q(){|RH6026:with|}
                                                    {
                                                        X = 2
                                                    };
                                        var q = p  {|RH6026:with|} { X = 3 };
                                        var s = "x"{|RH6026:switch|} { _ => 1 };
                                        var t = i→{|RH6026:switch|} { _ => 1 };
                                        var u = r.End..{|RH6026:switch|} { _ => 1 };

                                        switch (i)
                                        {
                                            case 1  {|RH6026:when|} b:
                                                return 1;
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception){|RH6026:when|} (b)
                                        {
                                        }

                                        return arr[0]{|RH6026:switch|}
                                               {
                                                   (1){|RH6026:when|} b => p.X,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies the example of the requirement: a keyword behind one space, at the start of its line, or next to a comment is not
    /// reported, and neither are the keywords of a <c>switch</c> statement and a <c>with</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-002")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleOneSpaceALineBreakACommentAndOtherKeywordsAreNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                record P(int X)
                                {
                                    int M(int i, bool b, P p)
                                    {
                                        var a = i switch { 1 when b => 1, _ => 2 };
                                        var c = i
                                            switch { _ => 1 };
                                        var d = i /* c */  switch { _ => 1 };
                                        var e = i/* c */switch { _ => 1 };
                                        List<int> l = [  with(4), 1];

                                        {  switch (i)
                                            {
                                                case 1
                                                    when b:
                                                    break;
                                            }
                                        }

                                        return (p with { X = 1 }).X;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>switch</c> that is glued to the token in front of it is reported on the keyword, whatever that token
    /// is, and that the fix writes one space there
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a) => (a)@switch { _ => 1 }; }", DisplayName = "switch behind a parenthesis")]
    [DataRow("class C { int M(int[] a) => a[0]@switch { _ => 1 }; }", DisplayName = "switch behind a bracket")]
    [DataRow("class C { int M() => \"x\"@switch { _ => 1 }; }", DisplayName = "switch behind a string literal")]
    [DataRow("class C { int M() => 'x'@switch { _ => 1 }; }", DisplayName = "switch behind a character literal")]
    [DataRow("class C { int M(string a) => a!@switch { _ => 1 }; }", DisplayName = "switch behind a null-forgiving operator")]
    [DataRow("class C { int M(int a) => a++@switch { _ => 1 }; }", DisplayName = "switch behind a postfix operator")]
    [DataRow("class C { int M() => new int[] { 1 }@switch { _ => 1 }; }", DisplayName = "switch behind a brace")]
    [DataRow("class C { int M(int a) => a switch { _ => 1 }@switch { _ => 1 }; }", DisplayName = "switch behind another switch expression")]
    [DataRow("class C { int M(System.Range r) => r.End..@switch { _ => 1 }; }", DisplayName = "switch behind a range without a right bound")]
    [DataRow("class C { int M(int a) => typeof(System.Collections.Generic.List<int>)@switch { _ => 1 }; }", DisplayName = "switch behind a typeof expression")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task GluedSwitchIsReportedAndFixed(string code)
    {
        await VerifyGluedKeywordIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that a <c>with</c> that is glued to the token in front of it is reported on the keyword, whatever that token is,
    /// and that the fix writes one space there
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("record R(int X) { R M(R r) => M(r)@with { X = 1 }; }", DisplayName = "with behind a parenthesis")]
    [DataRow("record R(int X) { R M(R r) => r with { X = 2 }@with { X = 1 }; }", DisplayName = "with behind another with expression")]
    [DataRow("record R(int X) { R M(R[] r) => r[0]@with { X = 1 }; }", DisplayName = "with behind a bracket")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task GluedWithIsReportedAndFixed(string code)
    {
        await VerifyGluedKeywordIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that a <c>when</c> that is glued to the token in front of it is reported on the keyword, whatever that token is
    /// and whichever construct it guards, and that the fix writes one space there
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a, bool b) => a switch { (1)@when b => 1, _ => 0 }; }", DisplayName = "when of an arm")]
    [DataRow("class C { int M(string a, bool b) => a switch { \"a\"@when b => 1, _ => 0 }; }", DisplayName = "when behind a string literal")]
    [DataRow("class C { int M(string a, bool b) => a switch { { }@when b => 1, _ => 0 }; }", DisplayName = "when behind a property pattern")]
    [DataRow("class C { int M(int[] a, bool b) => a switch { [1]@when b => 1, _ => 0 }; }", DisplayName = "when behind a list pattern")]
    [DataRow("class C { void M(int a, bool b) { switch (a) { case (1)@when b: break; } } }", DisplayName = "when of a case guard")]
    [DataRow("class C { void M(bool b) { try { } catch (System.Exception)@when (b) { } } }", DisplayName = "when of a catch filter")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task GluedWhenIsReportedAndFixed(string code)
    {
        await VerifyGluedKeywordIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that two spaces between an identifier or a literal and a <c>switch</c> are reported on the keyword, also in an
    /// interpolation, and that the fix leaves one space
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a) => a@switch { _ => 1 }; }", DisplayName = "switch behind an identifier")]
    [DataRow("class C { int M() => \"x\"@switch { _ => 1 }; }", DisplayName = "switch behind a string literal")]
    [DataRow("class C { int M() => 'x'@switch { _ => 1 }; }", DisplayName = "switch behind a character literal")]
    [DataRow("class C { string M(int a) => $\"{a@switch { _ => 1 }}\"; }", DisplayName = "switch in an interpolation")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task SwitchTwoSpacesBehindAnIdentifierOrALiteralIsReportedAndFixed(string code)
    {
        await VerifyKeywordBehindTwoSpacesIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that two spaces between a closing delimiter or an operator and a <c>switch</c> are reported on the keyword, and
    /// that the fix leaves one space
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a) => (a)@switch { _ => 1 }; }", DisplayName = "switch behind a parenthesis")]
    [DataRow("class C { int M(int[] a) => a[0]@switch { _ => 1 }; }", DisplayName = "switch behind a bracket")]
    [DataRow("class C { int M(string a) => a!@switch { _ => 1 }; }", DisplayName = "switch behind a null-forgiving operator")]
    [DataRow("class C { int M(int a) => a++@switch { _ => 1 }; }", DisplayName = "switch behind a postfix operator")]
    [DataRow("class C { int M() => new int[] { 1 }@switch { _ => 1 }; }", DisplayName = "switch behind a brace")]
    [DataRow("class C { int M(int a) => a switch { _ => 1 }@switch { _ => 1 }; }", DisplayName = "switch behind another switch expression")]
    [DataRow("class C { int M(System.Range r) => r.End..@switch { _ => 1 }; }", DisplayName = "switch behind a range without a right bound")]
    [DataRow("class C { int M(int a) => typeof(System.Collections.Generic.List<int>)@switch { _ => 1 }; }", DisplayName = "switch behind a typeof expression")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task SwitchTwoSpacesBehindPunctuationIsReportedAndFixed(string code)
    {
        await VerifyKeywordBehindTwoSpacesIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that two spaces in front of a <c>with</c> are reported on the keyword, whatever token stands in front of them,
    /// and that the fix leaves one space
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("record R(int X) { R M(R r) => r@with { X = 1 }; }", DisplayName = "with behind an identifier")]
    [DataRow("record R(int X) { R M(R r) => M(r)@with { X = 1 }; }", DisplayName = "with behind a parenthesis")]
    [DataRow("record R(int X) { R M(R r) => r with { X = 2 }@with { X = 1 }; }", DisplayName = "with behind another with expression")]
    [DataRow("record R(int X) { R M(R[] r) => r[0]@with { X = 1 }; }", DisplayName = "with behind a bracket")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task WithBehindTwoSpacesIsReportedAndFixed(string code)
    {
        await VerifyKeywordBehindTwoSpacesIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that two spaces in front of a <c>when</c> are reported on the keyword, whatever token stands in front of them
    /// and whichever construct it guards, and that the fix leaves one space
    /// </summary>
    /// <param name="code">The code, with <c>@</c> in the gap in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int M(int a, bool b) => a switch { (1)@when b => 1, _ => 0 }; }", DisplayName = "when of an arm")]
    [DataRow("class C { int M(string a, bool b) => a switch { \"a\"@when b => 1, _ => 0 }; }", DisplayName = "when behind a string literal")]
    [DataRow("class C { int M(string a, bool b) => a switch { { }@when b => 1, _ => 0 }; }", DisplayName = "when behind a property pattern")]
    [DataRow("class C { int M(int[] a, bool b) => a switch { [1]@when b => 1, _ => 0 }; }", DisplayName = "when behind a list pattern")]
    [DataRow("class C { void M(int a, bool b) { switch (a) { case (1)@when b: break; } } }", DisplayName = "when of a case guard")]
    [DataRow("class C { void M(bool b) { try { } catch (System.Exception)@when (b) { } } }", DisplayName = "when of a catch filter")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-003")]
    [Requirement("RH6026-004")]
    public async Task WhenBehindTwoSpacesIsReportedAndFixed(string code)
    {
        await VerifyKeywordBehindTwoSpacesIsReportedAndFixed(code);
    }

    /// <summary>
    /// Verifies that a keyword directly behind a numeric literal, which the parser separates, is reported and that the fix writes
    /// one space there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-004")]
    public async Task WhenGluedToANumericLiteralIsReportedAndFixed()
    {
        await Verify("class C { int M(int a, bool b) => a switch { > 5{|RH6026:when|} b => 1, _ => 0 }; }",
                     "class C { int M(int a, bool b) => a switch { > 5 when b => 1, _ => 0 }; }");
    }

    /// <summary>
    /// Verifies that a gap that holds another whitespace character than a space, alone or next to one, is reported, and that the
    /// fix writes exactly one space for the whole gap, under LF and CRLF
    /// </summary>
    /// <param name="gap">The whitespace in front of the keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\f", DisplayName = "One form feed")]
    [DataRow("\u00A0", DisplayName = "One no-break space")]
    [DataRow("\u2003", DisplayName = "One em space")]
    [DataRow(" \u00A0", DisplayName = "A space and a no-break space")]
    [DataRow("\f ", DisplayName = "A form feed and a space")]
    [DataRow("   ", DisplayName = "Three spaces")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-004")]
    public async Task AGapOfOtherWhitespaceIsReportedAndBecomesOneSpace(string gap)
    {
        var source = $$"""
                       class C
                       {
                           int M(int a) => a{{gap}}{|RH6026:switch|} { _ => 1 };
                       }
                       """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a) => a switch { _ => 1 };
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that a tab in front of the keyword, alone or next to a space, is reported and withholds the fix, and that the fix
    /// leaves one space once the tab is replaced with four spaces
    /// </summary>
    /// <param name="gap">The gap in front of the keyword, with <c>→</c> for a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("→", DisplayName = "One tab")]
    [DataRow(" →", DisplayName = "A space and a tab")]
    [DataRow("→ ", DisplayName = "A tab and a space")]
    [Requirement("RH6026-001")]
    [Requirement("RH6026-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabWithholdsTheFixUntilItIsReplaced(string gap)
    {
        var source = $$"""
                       class C
                       {
                           int M(int a) => a{{gap}}{|RH6026:switch|} { _ => 1 };
                       }
                       """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a) => a switch { _ => 1 };
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
            await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a keyword that starts its line is not reported, whatever whitespace, directive, or comment stands in front
    /// of the line break
    /// </summary>
    /// <param name="gap">The gap in front of each keyword</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n            ", DisplayName = "Line break")]
    [DataRow("  \n            ", DisplayName = "Spaces and a line break")]
    [DataRow("\t\n            ", DisplayName = "Tab and a line break")]
    [DataRow("\n#pragma warning disable CS0168\n            ", DisplayName = "Directive")]
    [DataRow("  \n#if FEATURE\n#endif\n            ", DisplayName = "Conditional directives")]
    [DataRow(" // c\n            ", DisplayName = "Comment that ends the line")]
    [DataRow("/// c\n            ", DisplayName = "Documentation comment that ends the line")]
    [Requirement("RH6026-002")]
    public async Task KeywordThatStartsItsLineIsNotReported(string gap)
    {
        var testData = $$"""
                         record P(int X)
                         {
                             P M(int a, bool b, P p)
                             {
                                 _ = a{{gap}}switch { 1{{gap}}when b => 1, _ => 2 };

                                 return p{{gap}}with { X = 1 };
                             }
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no other keyword is reported for the gap in front of it, and neither are a method and a variable named like
    /// a contextual keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-002")]
    public async Task OtherKeywordsAndIdentifiersAreNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int when(int a) => a;

                                    bool M(int a, object o, List<int> l)
                                    {
                                        var with = 1;

                                        _ = a  + when(1) +  when(with)  +  with;
                                        _ = o  is  not  null  and  not  string;
                                        List<int> m = [ with(1)];

                                        foreach (var x  in  l)
                                        {
                                            {  switch (x)
                                                {
                                                    default:
                                                        break;
                                                }
                                            }
                                        }

                                        return o  as  string == null;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application puts one space in front of every reported keyword and
    /// changes nothing behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6026-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleTheFixPutsOneSpaceInFrontOfTheKeyword(string endOfLine)
    {
        const string source = """
                              record P(int X)
                              {
                                  P Q()
                                  {
                                      return this;
                                  }

                                  int M(int[] arr, int i, bool b)
                                  {
                                      var p = Q(){|RH6026:with|}
                                                  {
                                                      X = 2
                                                  };
                                      var a = i  {|RH6026:switch|} { _ => 1 };

                                      return arr[0]{|RH6026:switch|}
                                             {
                                                 (1){|RH6026:when|} b => p.X,
                                                 _ => a
                                             };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   record P(int X)
                                   {
                                       P Q()
                                       {
                                           return this;
                                       }

                                       int M(int[] arr, int i, bool b)
                                       {
                                           var p = Q() with
                                                       {
                                                           X = 2
                                                       };
                                           var a = i switch { _ => 1 };

                                           return arr[0] switch
                                                  {
                                                      (1) when b => p.X,
                                                      _ => a
                                                  };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects several identical keywords on one line, nested in each other and behind
    /// each other
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6026-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsSeveralKeywordsOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, bool b) => (a){|RH6026:switch|} { (1){|RH6026:when|} b => 1, (1)  {|RH6026:when|} b => 2, _ => 3 }{|RH6026:switch|} { _ => 1 };
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, bool b) => (a) switch { (1) when b => 1, (1) when b => 2, _ => 3 } switch { _ => 1 };
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line of the keyword, outside the gap in front of it, leaves the keyword reported and
    /// withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfTheKeywordWithholdsTheFix()
    {
        await VerifyNoCodeFixIsOffered("class C\n{\n    int M(int a) => (a){|RH6026:switch|} { _ => 1 }; // c\n}");
    }

    /// <summary>
    /// Verifies that a comment behind the keyword or in front of another token does not withhold the fix in an interpolated
    /// string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6026-004")]
    public async Task ACommentOutsideTheGapKeepsTheFixInAMultiLineInterpolation(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(int a) => $"""
                                      {(a){|RH6026:switch|} /* c */ { _ => 1 }}
                                      {(a /* c */)  {|RH6026:switch|} { _ => 1 }}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(int a) => $"""
                                           {(a) switch /* c */ { _ => 1 }}
                                           {(a /* c */) switch { _ => 1 }}
                                           """;
                                   }
                                   """";

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int[] a, bool b)
                                    {
                                        return a[0]{|#0:switch|}
                                               {
                                                   (1){|#1:when|} b => 1,
                                                   2  {|#2:when|} b => 2,
                                                   _ => 3
                                               };
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method(int[] a, bool b)
                                     {
                                         return a[0] switch
                                                {
                                                    (1) when b => 1,
                                                    2 when b => 2,
                                                    _ => 3
                                                };
                                     }
                                 }
                                 """;

        // The keywords of one switch expression each stand behind a gap of their own, two of them empty and one two spaces
        // wide; each fix replaces its own gap only, so the batch fixer converges in one pass
        return new FixAllScenario(testData, fixedData, Diagnostics(RH6026KeywordsMustBePrecededBySpaceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}