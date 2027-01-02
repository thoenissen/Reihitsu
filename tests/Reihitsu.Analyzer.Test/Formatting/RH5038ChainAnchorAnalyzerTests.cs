using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for comments inside a member-access chain in
/// <see cref="RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer"/>: a comment before a link stays valid once another
/// link stands in front of it
/// </summary>
[TestClass]
public class RH5038ChainAnchorAnalyzerTests : AnalyzerTestsBase<RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer>
{
    #region Methods

    /// <summary>
    /// Puts a statement into a method of a class with a chainable type
    /// </summary>
    /// <param name="statement">Statement, which may hold markup</param>
    /// <returns>The source</returns>
    private static string InMethod(string statement)
    {
        return $$"""
                 using System.Collections.Generic;
                 using System.Linq;

                 namespace N
                 {
                     public enum Color
                     {
                         Red
                     }

                     public class P
                     {
                         public static P Inst;

                         public int Q;

                         public P Next;

                         public P this[int index] => this;

                         public static P Make() => null;

                         public P B() => this;

                         public P G<T>() => this;
                     }
                 }

                 internal class Example
                 {
                     private Example Own() => this;

                     private static void Use(params object[] values)
                     {
                     }

                     private void Run(N.P a, N.P[] list, bool f, int i, object o)
                     {
                         {{statement}}
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example of the links a comment stays valid in front of, and of the positions that are no such
    /// link
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfAnchoredLinks(string endOfLine)
    {
        const string source = """
                              #nullable enable
                              using System.Linq;

                              class P
                              {
                                  public int Q;

                                  public P? Next;

                                  public P B() => this;
                              }

                              class C
                              {
                                  int M(params object?[] values) => 0;

                                  void N(int[] items, P p)
                                  {
                                      M(items
                                          {|RH5038:// only positive|}
                                          .Where(value => value > 0)
                                          // materialize
                                          .ToList()
                                          // size
                                          .Count);
                                      M(p.Next
                                         // next
                                         ?.Next);
                                      M(p.Next
                                         // next
                                         !.B());
                                      M(p.Next
                                         // next
                                         !?.B());
                                      M(p.Next!
                                          {|RH5038:// inside the operator|}
                                          .B());
                                      M(items.Where(value => value > 0).ToArray()
                                          {|RH5038:// first|}
                                          [0]);
                                      M(items?.ToArray()
                                          {|RH5038:// first|}
                                          ?[0]);
                                      M(items?[0]
                                          {|RH5038:// text|}
                                          .ToString());
                                      M({|CS8604:items|}.ToArray()[0]
                                             // text
                                             .ToString());
                                      M(p.B().Q
                                          {|RH5038:// increment|}
                                          ++.ToString());
                                      M(p.B().Q++
                                         // text
                                         .ToString());
                                      M((p.B())
                                          {|RH5038:// next|}
                                          .Next);
                                  }
                              }
                              """;

        // Behind items?, the compiler takes items for possibly null, so the example compiles with one nullable warning
        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of dotted names: the dots of a name in an expression are links, those of a name in a
    /// type position or in a pattern are none
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDottedNames(string endOfLine)
    {
        const string source = """
                              namespace Shapes
                              {
                                  enum Color
                                  {
                                      Red
                                  }
                              }

                              class C
                              {
                                  int M(params object[] values) => 0;

                                  void N(object o, int x)
                                  {
                                      M(System.Math
                                              // absolute
                                              .Abs(x));
                                      M(System
                                          {|RH5038:// first|}
                                          .Math.Abs(x));
                                      M(global::System.Math
                                                      // absolute
                                                      .Abs(x));
                                      M(global::System
                                          {|RH5038:// first|}
                                          .Math.Abs(x));
                                      M(new System.Text
                                          {|RH5038:// type|}
                                          .StringBuilder());
                                      M(typeof(System.Text
                                          {|RH5038:// type|}
                                          .StringBuilder));
                                      M(Shapes.Color
                                              // argument
                                              .Red);
                                      M(o is Shapes.Color
                                          {|RH5038:// after is|}
                                          .Red);
                                      M(o is not Shapes.Color
                                          {|RH5038:// after not|}
                                          .Red);
                                      M(o is null or Shapes.Color
                                          {|RH5038:// after or|}
                                          .Red);
                                      M(x is > System.Int32
                                          {|RH5038:// after an operator|}
                                          .MinValue);
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of links written with <c>-&gt;</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfPointerMemberAccess(string endOfLine)
    {
        const string source = """
                              unsafe struct S
                              {
                                  public S* A() => null;

                                  public S* B() => null;
                              }

                              unsafe class C
                              {
                                  int M(S* value) => 0;

                                  void N(S* p)
                                  {
                                      M(p
                                          {|RH5038:// first|}
                                          ->A());
                                      M(p->A()
                                         // second
                                         ->B());
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine), static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies the positions inside a chain whose verdict changed with the anchor of a chain
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyChangedPositionsInsideAChain(string endOfLine)
    {
        const string source = """
                              class P
                              {
                                  public int Q;

                                  public P Next;

                                  public P B() => this;

                                  public P this[int index] => this;
                              }

                              class C
                              {
                                  object Use(params object[] values) => values;

                                  void M(P a)
                                  {
                                      Use(a.B()
                                          // name
                                          .Next);
                                      Use(a.Next
                                          // call
                                          .B());
                                      Use(a.B()
                                          // null-forgiving
                                          !?.B());
                                      Use(a.B().Q++
                                          // text
                                          .ToString());
                                      Use(System.Math
                                          // type prefix
                                          .Abs(1));
                                      Use(a.B()
                                          {|RH5038:// index|}
                                          ?[0]);
                                      Use(a?[0]
                                          {|RH5038:// link|}
                                          ?.B());
                                      Use(a?[0]
                                          {|RH5038:// link|}
                                          .B());
                                      Use(a.B().Q
                                          {|RH5038:// increment|}
                                          ++.ToString());
                                      Use(a.B()!
                                          {|RH5038:// inside the operator|}
                                          ?.B());
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that a comment directly before a link is not reported when another link of the same chain, a call or not, stands in
    /// front of it
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(a.B() /*c*/ .Next);")]
    [DataRow("Use(a.Next /*c*/ .B());")]
    [DataRow("Use(a.B().Q++ /*c*/ .ToString());")]
    [DataRow("Use(a.B().Q-- /*c*/ .ToString());")]
    [DataRow("Use(a.Next[0] /*c*/ .B());")]
    [DataRow("Use(a.B().Next![0] /*c*/ .Next);")]
    [DataRow("Use((a.B()).Next /*c*/ .B());")]
    [DataRow("Use(a.G<int>() /*c*/ .Next);")]
    public async Task VerifyCommentBeforeAnchoredLinkIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment directly before a link is not reported when another link of the same chain, a call or not, stands in
    /// front of it, in a chain with a conditional access
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(a.B() /*c*/ !?.B());")]
    [DataRow("Use(a?[0]?.B() /*c*/ .Next);")]
    [DataRow("Use(a?.B() /*c*/ .Next);")]
    [DataRow("Use(a?.Next /*c*/ .B());")]
    [DataRow("Use(a.Next?[0] /*c*/ .B());")]
    [DataRow("Use(a?.Next?[0] /*c*/ ?.Next);")]
    [DataRow("Use(a?.Next /*c*/ !?.B());")]
    public async Task VerifyCommentBeforeAnchoredLinkOfAConditionalAccessIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment directly before a link is not reported when another link of the same chain, a call or not, stands in
    /// front of it, in a chain that starts with a dotted name
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(N.P /*c*/ .Make());")]
    [DataRow("Use(N.P.Inst /*c*/ .B());")]
    [DataRow("Use(N.Color /*c*/ .Red);")]
    [DataRow("Use(nameof(System.Text /*c*/ .StringBuilder));")]
    public async Task VerifyCommentBeforeAnchoredLinkOfADottedNameIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment directly before a link is not reported when another link of the same chain, a call or not, stands in
    /// front of it, in a chain inside another expression or a pattern
    /// </summary>
    /// <param name="statement">Statement whose comment is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(f ? a.B() /*c*/ .Next : a);")]
    [DataRow("Use(list.Select(x => a.B() /*c*/ .Next));")]
    [DataRow("Use(o.ToString() /*c*/ .Length switch { _ => 1 });")]
    [DataRow("Use(o switch { N.Color /*c*/ .Red => 1, _ => 2 });")]
    public async Task VerifyCommentBeforeAnchoredLinkInsideAnotherExpressionIsNotReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment is reported before the first link of a chain, whatever its root is
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(a?[0] {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(a?[0] {|RH5038:/*c*/|} ?.B());")]
    [DataRow("Use(a?[0] {|RH5038:/*c*/|} .Next);")]
    [DataRow("Use(a[0] {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(a {|RH5038:/*c*/|} !.B());")]
    [DataRow("Use(a {|RH5038:/*c*/|} !?.B());")]
    [DataRow("Use(this {|RH5038:/*c*/|} .Own());")]
    [DataRow("Use(base {|RH5038:/*c*/|} .ToString());")]
    [DataRow("Use(int {|RH5038:/*c*/|} .Parse(\"1\"));")]
    [DataRow("Use(new N.P() {|RH5038:/*c*/|} .B());")]
    public async Task VerifyCommentBeforeTheFirstLinkIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment before the first link of a chain is reported where a link stands only in the root, an index, or
    /// another chain, and where the chain stands inside another expression
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(list[a.B().Q] {|RH5038:/*c*/|} .Next);")]
    [DataRow("Use((a.B()) {|RH5038:/*c*/|} .Next);")]
    [DataRow("Use((a?.B()) {|RH5038:/*c*/|} .Next);")]
    [DataRow("Use((f ? a : a.B()) {|RH5038:/*c*/|} .Next);")]
    [DataRow("Use(f ? a.B() : a {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(list.Select(x => a {|RH5038:/*c*/|} .Next));")]
    [DataRow("Use(list {|RH5038:/*c*/|} .Length switch { _ => 1 });")]
    public async Task VerifyCommentWithALinkOnlyInAnotherPartIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment behind a link is reported before a part that is no link
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(a.B() {|RH5038:/*c*/|} ?[0]);")]
    [DataRow("Use(a.B()! {|RH5038:/*c*/|} ?[0]);")]
    [DataRow("Use(a.B().Q {|RH5038:/*c*/|} ++.ToString());")]
    [DataRow("Use(a.B() {|RH5038:/*c*/|} ![0]);")]
    [DataRow("Use(a.B() {|RH5038:/*c*/|} !?[0]);")]
    [DataRow("Use(a.B() {|RH5038:/*c*/|} !);")]
    [DataRow("Use(a.B().G {|RH5038:/*c*/|} <int>());")]
    [DataRow("Use(a.B().B {|RH5038:/*c*/|} ());")]
    [DataRow("Use(a.Next.Q {|RH5038:/*c*/|} ++);")]
    public async Task VerifyCommentBeforeAPartThatIsNoLinkIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that a comment is reported inside a link operator
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(a.B()! {|RH5038:/*c*/|} ?.B());")]
    [DataRow("Use(a.B()? {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(a.B()! {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(a? {|RH5038:/*c*/|} .B());")]
    [DataRow("Use(a.B(). {|RH5038:/*c*/|} Next);")]
    public async Task VerifyCommentInsideALinkOperatorIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that the dots of a dotted name are no links behind an alias and where only a type can stand
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(global::N {|RH5038:/*c*/|} .P.Make());")]
    [DataRow("Use(new N {|RH5038:/*c*/|} .P());")]
    [DataRow("Use(typeof(System.Text {|RH5038:/*c*/|} .StringBuilder));")]
    [DataRow("Use((N {|RH5038:/*c*/|} .P)o);")]
    [DataRow("Use(a.G<System {|RH5038:/*c*/|} .Text.StringBuilder>());")]
    public async Task VerifyCommentInsideANameInATypePositionIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    /// <summary>
    /// Verifies that the dots of a dotted name are no links anywhere in a pattern
    /// </summary>
    /// <param name="statement">Statement whose comment is marked when it is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-009")]
    [DataRow("Use(o is N.Color {|RH5038:/*c*/|} .Red);")]
    [DataRow("Use(o is not N.Color {|RH5038:/*c*/|} .Red);")]
    [DataRow("Use(o is null or N.Color {|RH5038:/*c*/|} .Red);")]
    [DataRow("Use(o is not null and N.Color {|RH5038:/*c*/|} .Red);")]
    [DataRow("Use(i is > System.Int32 {|RH5038:/*c*/|} .MinValue);")]
    [DataRow("Use(i is > (System.Int32 {|RH5038:/*c*/|} .MinValue + 1));")]
    [DataRow("Use(o is N {|RH5038:/*c*/|} .P { });")]
    public async Task VerifyCommentInsideANameInAPatternIsReported(string statement)
    {
        await Verify(InMethod(statement));
    }

    #endregion // Tests
}