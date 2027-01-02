using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for comments around the delimiters of a construct that lays out its own lines in
/// <see cref="RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer"/>: the construct owns only the comments between them
/// </summary>
[TestClass]
public class RH5038NestedConstructDelimiterAnalyzerTests : AnalyzerTestsBase<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>
{
    #region Methods

    /// <summary>
    /// Puts a statement into a method of a class with the types the statements use
    /// </summary>
    /// <param name="statement">Statement, which may hold markup</param>
    /// <returns>The source</returns>
    private static string InMethod(string statement)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;
                 using System.Linq;

                 internal record Point(int X, int Y);

                 internal class D
                 {
                     public int A;

                     public List<int> L = new();
                 }

                 internal class Outer
                 {
                     internal class Inner;
                 }

                 internal class Example
                 {
                     private static void Use(params object[] values)
                     {
                     }

                     private static void UseSpan(Span<int> values)
                     {
                     }

                     private void Run(object o, int[] items, Point q, int a, int b)
                     {
                         {{statement}}
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example of comments between the delimiters of a nested construct, none of which is reported
    /// for the region around it
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentsBetweenDelimiters(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Linq;

                              class C
                              {
                                  int M(params object[] values) => 0;

                                  void N(object o, int[] items, int[][] jagged)
                                  {
                                      M((Func<int>)(() =>
                                      {
                                          // explanation
                                          return M(
                                              {|RH5038:// inner|}
                                              1);
                                      }));
                                      M((Func<int>)(() =>
                                      {
                                          return items
                                              // inside a statement
                                              .Length;
                                          // end of the block
                                      }));
                                      M(new
                                          {
                                              // first
                                              First = 1,
                                              Second = new
                                                  // in front of an inner construct
                                                  {
                                                      Third = 1
                                                  }
                                              // end of the object
                                          });
                                      M(o switch
                                          {
                                              // text
                                              string => 1,
                                              _ => 2
                                          });
                                      M(o is string
                                          {
                                              // one character
                                              Length: 1
                                          });
                                      M(from item in items
                                          // only positive
                                          where
                                              // inside a clause
                                              item > 0
                                          select item);
                                      M(from item
                                          {|RH5038:// source|}
                                          in items
                                          select item);
                                      M(items ?? [
                                          // first
                                          1]);
                                      M(jagged ?? [
                                          // inner
                                          [1]]);
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of comments in front of the opening delimiter of a nested construct or behind its
    /// closing one, all of which are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentsOutsideDelimiters(string endOfLine)
    {
        const string source = """
                              using System;

                              record Point(int X, int Y);

                              class D
                              {
                                  public int A;
                              }

                              class C
                              {
                                  int M(params object[] values) => 0;

                                  void N(object o, int[] items, D d)
                                  {
                                      M(o ??
                                          {|RH5038:// object|}
                                          new { First = 1 });
                                      M(new
                                          {|RH5038:// members|}
                                          { First = 1 });
                                      M(new D
                                          {|RH5038:// members|}
                                          { A = 1 });
                                      M(new[]
                                          {|RH5038:// numbers|}
                                          { 1 });
                                      M(o
                                          {|RH5038:// classify|}
                                          switch
                                          {|RH5038:// arms|}
                                          { _ => 1 });
                                      M(1, items
                                          {|RH5038:// count|}
                                          .Length switch { _ => 1 });
                                      M(o is
                                          {|RH5038:// type|}
                                          string
                                          {|RH5038:// members|}
                                          { Length: 1 }
                                          {|RH5038:// name|}
                                          text);
                                      M(o is Point
                                          {|RH5038:// positions|}
                                          (1, 2)
                                          {|RH5038:// members|}
                                          { X: 1 });
                                      M(items is
                                          {|RH5038:// list|}
                                          [1]);
                                      M(o is
                                          {|RH5038:// numbers|}
                                          (int or long));
                                      M((Func<int>)(() =>
                                          {|RH5038:// block|}
                                          {
                                              return 1;
                                          }));
                                      M(items ??
                                          {|RH5038:// fallback|}
                                          [1]);
                                      M((Func<int, int>)(value =>
                                          {|RH5038:// projection|}
                                          value));
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the positions in front of the delimiters of a construct or behind them whose verdict changed
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyChangedPositionsAroundDelimiters(string endOfLine)
    {
        const string source = """
                              using System;

                              record Point(int X, int Y);

                              class C
                              {
                                  object Use(params object[] values) => values;

                                  void M(object o, int[] items, Point q)
                                  {
                                      Use(o ??
                                          {|RH5038:// c|}
                                          new { First = 1 });
                                      Use(new
                                          {|RH5038:// c|}
                                          { First = 1 });
                                      Use(new[]
                                          {|RH5038:// c|}
                                          { 1 });
                                      Use(o
                                          {|RH5038:// c|}
                                          switch
                                          {|RH5038:// c|}
                                          { _ => 1 });
                                      Use(1, items
                                          {|RH5038:// c|}
                                          .Length switch { _ => 1 });
                                      Use(o is
                                          {|RH5038:// c|}
                                          string
                                          {|RH5038:// c|}
                                          { Length: 1 }
                                          {|RH5038:// c|}
                                          text);
                                      Use((Func<int>)(() =>
                                          {|RH5038:// c|}
                                          {
                                              return 1;
                                          }));
                                      Use(items is
                                          {|RH5038:// c|}
                                          [1]);
                                      Use(o is
                                          {|RH5038:// c|}
                                          (int or long));
                                      Use(q is Point
                                          {|RH5038:// c|}
                                          (1, 2)
                                          {|RH5038:// c|}
                                          { X: 1 });
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the positions between the delimiters and in the clauses of a query whose verdict did not change
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyUnchangedPositionsBetweenDelimiters(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Linq;

                              class C
                              {
                                  object Use(params object[] values) => values;

                                  void M(object o, int[] items)
                                  {
                                      Use(new
                                      {
                                          // in front of an element
                                          First = 1,
                                          Second = new
                                              // in front of an inner construct
                                              {
                                                  Third = 1
                                              }
                                          // in front of the closing brace
                                      });
                                      Use(o switch
                                      {
                                          // in front of an arm
                                          _ => 1
                                      });
                                      Use((Func<int>)(() =>
                                      {
                                          return items
                                              // inside a statement
                                              .Length;
                                      }));
                                      Use(from i in items
                                          // in front of a clause
                                          where
                                              // inside a clause
                                              i > 0
                                          select i);
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that a comment in front of the opening brace of an initializer or a block is reported
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use(q with {|RH5038:/*c*/|} { X = 1 });")]
    [DataRow("Use(new List<int> {|RH5038:/*c*/|} { 1 });")]
    [DataRow("Use(new List<int>() {|RH5038:/*c*/|} { 1 });")]
    [DataRow("Use(new D {|RH5038:/*c*/|} { A = 1 });")]
    [DataRow("Use(new int[] {|RH5038:/*c*/|} { 1 });")]
    [DataRow("UseSpan(stackalloc int[] {|RH5038:/*c*/|} { 1 });")]
    [DataRow("UseSpan(stackalloc[] {|RH5038:/*c*/|} { 1 });")]
    [DataRow("Use((Action)(delegate {|RH5038:/*c*/|} { }));")]
    [DataRow("Use((Action)(delegate () {|RH5038:/*c*/|} { }));")]
    [DataRow("Use((Func<int, int>)(x => {|RH5038:/*c*/|} { return x; }));")]
    public async Task VerifyCommentInFrontOfTheBracesOfAnInitializerOrABlockIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment on a token of a switch expression outside its delimiters is reported
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use((a + {|RH5038:/*c*/|} b) switch { _ => 1 });")]
    [DataRow("Use(o switch {|RH5038:/*c*/|} { _ => 1 } switch { _ => 2 });")]
    [DataRow("Use(o switch { _ => 1 } {|RH5038:/*c*/|} switch { _ => 2 });")]
    [DataRow("Use(o switch { _ => 1 } switch {|RH5038:/*c*/|} { _ => 2 });")]
    public async Task VerifyCommentOutsideTheDelimitersOfASwitchExpressionIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment on a token of a pattern outside its delimiters is reported
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use(o is {|RH5038:/*c*/|} { });")]
    [DataRow("Use(o is not {|RH5038:/*c*/|} { });")]
    [DataRow("Use(o is { } and {|RH5038:/*c*/|} { });")]
    [DataRow("Use(o is null or {|RH5038:/*c*/|} Point { });")]
    [DataRow("Use(o is null or Point {|RH5038:/*c*/|} { });")]
    [DataRow("Use(items is [1] {|RH5038:/*c*/|} name);")]
    [DataRow("Use(o is Point { } {|RH5038:/*c*/|} name);")]
    [DataRow("Use(o is Outer {|RH5038:/*c*/|} .Inner { });")]
    [DataRow("Use(o is List< {|RH5038:/*c*/|} int> { });")]
    [DataRow("Use(q is Point {|RH5038:/*c*/|} (1, 2));")]
    public async Task VerifyCommentOutsideTheDelimitersOfAPatternIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment on a token of a construct inside a query, a tuple, or a member access outside its delimiters is
    /// reported
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use(from i in new[] {|RH5038:/*c*/|} { 1 } select i);")]
    [DataRow("Use((1, {|RH5038:/*c*/|} new { A = 1 }));")]
    [DataRow("Use(new { A = 1 } {|RH5038:/*c*/|} .A);")]
    public async Task VerifyCommentOutsideTheDelimitersOfAConstructInsideAnotherExpressionIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment on a token next to a construct that the construct never owned is reported
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use(new {|RH5038:/*c*/|} int[] { 1 });")]
    [DataRow("Use((Action)(() => { } {|RH5038:/*c*/|} ));")]
    [DataRow("Use((Action)(() {|RH5038:/*c*/|} => { }));")]
    [DataRow("Use(Math.Max(1, {|RH5038:/*c*/|} 2) switch { _ => 1 });")]
    [DataRow("Use(new D { A = 1 } {|RH5038:/*c*/|} .A);")]
    [DataRow("Use(new { A = 1 }, items is [1] {|RH5038:/*c*/|} );")]
    public async Task VerifyCommentNextToAConstructIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment between the braces of an initializer or a block is not reported
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use((Action)(() => { /*c*/ }));")]
    [DataRow("Use(new List<int> { /*c*/ });")]
    [DataRow("Use(new List<int> { 1 /*c*/ });")]
    [DataRow("Use(new Dictionary<int, int> { { 1, /*c*/ 2 } });")]
    [DataRow("Use(new Dictionary<int, int> { /*c*/ { 1, 2 } });")]
    [DataRow("Use(new D { L = /*c*/ { 1 } });")]
    [DataRow("Use(new { A = new /*c*/ int[] { 1 } });")]
    [DataRow("Use(new { A = new int[] /*c*/ { 1 } });")]
    public async Task VerifyCommentBetweenTheBracesOfAnInitializerOrABlockIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment between the delimiters of a pattern or a collection expression is not reported
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use(items is [1, .. /*c*/ [2]]);")]
    [DataRow("Use(items is [1 /*c*/ ]);")]
    [DataRow("Use(o is Point { X /*c*/ : 1 });")]
    [DataRow("Use(q is Point(1, 2 /*c*/ ));")]
    [DataRow("Use(o is (int /*c*/ or long));")]
    [DataRow("UseSpan([1, 2 /*c*/ ]);")]
    public async Task VerifyCommentBetweenTheDelimitersOfAPatternOrACollectionExpressionIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment in an interpolation hole or in a query clause is not reported
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use($\"{ /*c*/ a }\");")]
    [DataRow("Use($\"{ a /*c*/ }\");")]
    [DataRow("Use(from i in items select new /*c*/ { A = i });")]
    [DataRow("Use(from i in items join j in items /*c*/ on i equals j select i);")]
    public async Task VerifyCommentInAnInterpolationHoleOrAQueryClauseIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment between the braces of a switch expression, or kept valid by a binary operator in its operand, is not
    /// reported
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-006")]
    [DataRow("Use((a /*c*/ + b) switch { _ => 1 });")]
    [DataRow("Use(o switch { _ => 1 /*c*/ });")]
    [DataRow("Use(o switch { string /*c*/ { Length: 1 } => 1, _ => 2 });")]
    public async Task VerifyCommentInASwitchExpressionIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    #endregion // Tests
}