using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Tests for gaps that two spacing rules could judge: every test runs all spacing rules at once and expects exactly the
/// marked diagnostics, so a gap reported twice or by the wrong rule fails, and the tests of the fixes apply the code fixes of
/// all spacing rules until none is left
/// </summary>
[TestClass]
public class SpacingRulesTogetherTests
{
    #region Tests

    /// <summary>
    /// Verifies that a <c>when</c> that is glued on both sides is reported by RH6001 and by RH6026, each for its own side, and by
    /// no other spacing rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-003")]
    [Requirement("RH6001-001")]
    public async Task WhenGluedOnBothSidesIsReportedOncePerSide()
    {
        const string source = """
                              class C
                              {
                                  int M(int i, bool b)
                                  {
                                      return i switch
                                             {
                                                 (1){|RH6001:{|RH6026:when|}|}(b) => 1,
                                                 _ => 0
                                             };
                                  }
                              }
                              """;

        await VerifyReports(source);
    }

    /// <summary>
    /// Verifies that whitespace next to a range on a side without a bound is reported by the rule of the bracket or the comma
    /// there and not a second time by RH6027
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-002")]
    public async Task SideOfARangeWithoutABoundIsReportedByTheNeighboringTokenOnly()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  static int N(Range r)
                                  {
                                      return 1;
                                  }

                                  void M(int[] a, bool b)
                                  {
                                      var c = a[{|RH6007: |}..2];
                                      var d = a[1..{|RH6008: |}];
                                      var e = N({|RH6006: |}..2);
                                      var f = N(1.. );
                                      var g = (1.. {|RH6002:,|} 2);
                                      var h = b ? 1.. : ..2;
                                      var i = a[{|RH6007: |}{|RH6027:..|} 2];
                                  }
                              }
                              """;

        await VerifyReports(source);
    }

    /// <summary>
    /// Verifies the example of the change: the fixes of all spacing rules together tighten a range in brackets and in a tuple and
    /// leave the spaces no rule reports
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6027-002")]
    [Requirement("RH6027-004")]
    public async Task FixesOfEveryRuleTightenTheRanges(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  static int N(Range r)
                                  {
                                      return 1;
                                  }

                                  void M(int[] a, bool b)
                                  {
                                      var c = a[{|RH6007: |}..2];
                                      var d = a[1..{|RH6008: |}];
                                      var e = N({|RH6006: |}..2);
                                      var f = N(1.. );
                                      var g = (1.. {|RH6002:,|} 2);
                                      var h = b ? 1.. : ..2;
                                      var i = a[{|RH6007: |}{|RH6027:..|} 2];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       static int N(Range r)
                                       {
                                           return 1;
                                       }

                                       void M(int[] a, bool b)
                                       {
                                           var c = a[..2];
                                           var d = a[1..];
                                           var e = N(..2);
                                           var f = N(1.. );
                                           var g = (1.., 2);
                                           var h = b ? 1.. : ..2;
                                           var i = a[..2];
                                       }
                                   }
                                   """;

        await VerifyFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the change: the fixes of RH6001 and RH6026 together write one space on each side of a <c>when</c>
    /// that is glued on both sides
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6001-004")]
    [Requirement("RH6026-004")]
    public async Task FixesOfBothRulesSpaceAWhenGluedOnBothSides(string endOfLine)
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
                                      var a = i  {|RH6026:switch|}
                                              {
                                                  1 {|RH6001:when|}(b) => 2,
                                                  2 when!b => 3,
                                                  _ => 4
                                              };

                                      return arr[0]{|RH6026:switch|}
                                             {
                                                 (1){|RH6026:when|} b => p.X,
                                                 (2){|RH6001:{|RH6026:when|}|}(b) => 1,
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
                                           var a = i switch
                                                   {
                                                       1 when (b) => 2,
                                                       2 when!b => 3,
                                                       _ => 4
                                                   };

                                           return arr[0] switch
                                                  {
                                                      (1) when b => p.X,
                                                      (2) when (b) => 1,
                                                      _ => a
                                                  };
                                       }
                                   }
                                   """;

        await VerifyFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fixes of RH6003 and RH6009 do not undo each other for a semicolon directly behind an opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6009-004")]
    [Requirement("RH6009-005")]
    [Requirement("SHARED-FIX-004")]
    public async Task FixesKeepASemicolonNextToItsOpeningBrace(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(int a)
                                  {
                                      if (a > 0) {; }

                                      if (a > 1) {{|RH6003: |}; }

                                      Action f = () => {;{|RH6010:}|};
                                      Action g = () =>{|RH6009:{|}{|RH6003: |}; };
                                      Action h = () => {|RH6009:{|}a++; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(int a)
                                       {
                                           if (a > 0) {; }

                                           if (a > 1) {; }

                                           Action f = () => {; };
                                           Action g = () => {; };
                                           Action h = () => { a++; };
                                       }
                                   }
                                   """;

        await VerifyFixes(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a gap between two bracket, member-access, and type symbols is reported once only, by the rule of one of them
    /// </summary>
    /// <param name="code">The code, with markup for every expected diagnostic of a spacing rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { int? M(int[] n) => n{|RH6016:?|} [0]; }", DisplayName = "Question mark and bracket of a conditional access")]
    [DataRow("class C { int? M(int[][] n) => n?[0]{|RH6007: |}[1]; }", DisplayName = "Two brackets")]
    [DataRow("class C { object M() => new{|RH6022: |}[] { 1 }; }", DisplayName = "new and bracket")]
    [DataRow("class C { object M() => new System.Collections.Generic.List<int>{|RH6006: |}(); }", DisplayName = "Angle bracket and parenthesis")]
    [DataRow("class C { int?{|RH6007: |}[] F; }", DisplayName = "Nullable type and bracket")]
    [DataRow("class C { public static C operator +{|RH6006: |}(C a, C b) => a; }", DisplayName = "Operator symbol and parenthesis")]
    [DataRow("class C { int M(int a) => a++  {|RH6026:switch|} { _ => 1 }; }", DisplayName = "Increment and switch")]
    [DataRow("class C { object M(int a) => new int[] { 1 }{|RH6026:switch|} { _ => 1 }; }", DisplayName = "Closing brace and switch")]
    [Requirement("RH6006-004")]
    [Requirement("RH6007-004")]
    [Requirement("RH6007-005")]
    [Requirement("RH6016-001")]
    public async Task GapBetweenTwoSymbolsIsReportedByOneRule(string code)
    {
        await VerifyReports(code);
    }

    /// <summary>
    /// Verifies that a base-list colon and the constraint colons on its line are each reported by their own rule only, and that
    /// the fixes of both rules together write one space on each side of every colon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6021-001")]
    [Requirement("RH6021-004")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-002")]
    [Requirement("RH6028-004")]
    public async Task FixesOfBothRulesSpaceABaseListColonAndConstraintColonsOnOneLine(string endOfLine)
    {
        const string source = """
                              class B;

                              class C<@class, T, U>{|RH6021::|}B where @class{|RH6028::|}class where T{|RH6028::|}@class where U  {|RH6028::|}  global::System.IDisposable;
                              """;
        const string fixedSource = """
                                   class B;

                                   class C<@class, T, U> : B where @class : class where T : @class where U : global::System.IDisposable;
                                   """;

        await VerifyFixes(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the spacing rules together report exactly the diagnostics marked in the source
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyReports(string source)
    {
        var test = new SpacingRulesVerifierTest
                   {
                       TestCode = source,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>
    /// Verifies that the spacing rules together report exactly the diagnostics marked in the source, and that their code
    /// fixes, applied one after another until no diagnostic is left, give the expected text
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixes(string source, string fixedSource, string endOfLine)
    {
        var test = new SpacingRulesVerifierTest
                   {
                       TestCode = source.ReplaceLineEndings(endOfLine),
                       FixedCode = fixedSource.ReplaceLineEndings(endOfLine),
                       ReferenceAssemblies = TestReferenceAssemblies.Value,
                       CodeFixTestBehaviors = CodeFixTestBehaviors.SkipFixAllCheck
                   };

        await test.RunAsync(CancellationToken.None);
    }

    #endregion // Methods
}