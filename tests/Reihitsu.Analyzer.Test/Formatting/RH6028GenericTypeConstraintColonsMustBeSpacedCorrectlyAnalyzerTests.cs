using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer, RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a colon without exactly one space on a side is reported once in every kind of declaration that has a
    /// constraint clause and for every kind of first constraint, and that the fix leaves one space on each side, one after the
    /// other and with Fix All
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-003")]
    [Requirement("RH6028-004")]
    public async Task SpecExampleColonsOfEveryDeclarationAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              using System;

                              class C<T>
                                  where T{|RH6028::|}class
                              {
                                  void M<TKey, TValue>()
                                      where TKey{|RH6028::|} notnull
                                      where TValue {|RH6028::|}class, new()
                                  {
                                      void L<TItem>()
                                          where TItem  {|RH6028::|}  struct
                                      {
                                      }
                                  }
                              }

                              struct S<T>
                                  where T{|RH6028::|}unmanaged
                              {
                              }

                              interface I<T>
                                  where T{|RH6028::|}IDisposable
                              {
                              }

                              record R<T>(int A)
                                  where T{|RH6028::|}allows ref struct;

                              record struct P<T>(T A)
                                  where T{|RH6028::|}struct;

                              delegate void D<T>()
                                  where T{|RH6028::|}class;
                              """;
        const string fixedSource = """
                                   using System;

                                   class C<T>
                                       where T : class
                                   {
                                       void M<TKey, TValue>()
                                           where TKey : notnull
                                           where TValue : class, new()
                                       {
                                           void L<TItem>()
                                               where TItem : struct
                                           {
                                           }
                                       }
                                   }

                                   struct S<T>
                                       where T : unmanaged
                                   {
                                   }

                                   interface I<T>
                                       where T : IDisposable
                                   {
                                   }

                                   record R<T>(int A)
                                       where T : allows ref struct;

                                   record struct P<T>(T A)
                                       where T : struct;

                                   delegate void D<T>()
                                       where T : class;
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the colon of a constraint clause of a union and of an extension block is reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-004")]
    public async Task SpecExampleColonsOfAUnionAndAnExtensionBlockAreReportedAndFixed(string endOfLine)
    {
        const string source = """
                              union U<T>(T, string)
                                  where T{|RH6028::|}class;

                              static class E
                              {
                                  extension<T>(T s)
                                      where T{|RH6028::|}class
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   union U<T>(T, string)
                                       where T : class;

                                   static class E
                                   {
                                       extension<T>(T s)
                                           where T : class
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the colon is reported and fixed in front of a constructor, a nullable, and a default constraint, and in a
    /// method without a body
    /// </summary>
    /// <param name="code">The declaration, with <c>@</c> for the colon and the gaps next to it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C<T> where T@new();", DisplayName = "Constructor constraint")]
    [DataRow("#nullable enable\nclass C<T> where T@class?;", DisplayName = "Nullable class constraint")]
    [DataRow("class B { public virtual void M<V>() { } } class C : B { public override void M<V>() where V@default { } }", DisplayName = "Default constraint of an override")]
    [DataRow("partial class C { partial void M<T>() where T@class; }", DisplayName = "Method without a body")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-004")]
    public async Task ColonInFrontOfFurtherConstraintsIsReportedAndFixed(string code)
    {
        await Verify(code.Replace("@", "{|RH6028::|}"), code.Replace("@", " : "));
    }

    /// <summary>
    /// Verifies that a gap of no whitespace or of repeated spaces on either side of the colon is reported, and that the fix
    /// writes exactly one space for the whole gap, under LF and CRLF
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon</param>
    /// <param name="gapBehind">The whitespace behind the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", " ", DisplayName = "None in front")]
    [DataRow(" ", "", DisplayName = "None behind")]
    [DataRow("  ", " ", DisplayName = "Two spaces in front")]
    [DataRow(" ", "  ", DisplayName = "Two spaces behind")]
    [DataRow("  ", "", DisplayName = "Two spaces in front and none behind")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-003")]
    [Requirement("RH6028-004")]
    public async Task AGapOfNoOrRepeatedSpacesIsReportedAndBecomesOneSpace(string gapInFront, string gapBehind)
    {
        await VerifyGapIsReportedAndBecomesOneSpace(gapInFront, gapBehind);
    }

    /// <summary>
    /// Verifies that a gap with a form feed or a no-break space on either side of the colon is reported, and that the fix writes
    /// exactly one space for the whole gap, under LF and CRLF
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon</param>
    /// <param name="gapBehind">The whitespace behind the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\f", " ", DisplayName = "Form feed in front")]
    [DataRow(" ", "\f", DisplayName = "Form feed behind")]
    [DataRow("\f ", " ", DisplayName = "Form feed and a space in front")]
    [DataRow(" \f", " ", DisplayName = "Space and a form feed in front")]
    [DataRow(" ", "\f ", DisplayName = "Form feed and a space behind")]
    [DataRow("\u00A0", " ", DisplayName = "No-break space in front")]
    [DataRow(" ", "\u00A0", DisplayName = "No-break space behind")]
    [DataRow("\u00A0 ", " ", DisplayName = "No-break space and a space in front")]
    [DataRow(" ", " \u00A0", DisplayName = "Space and a no-break space behind")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-003")]
    [Requirement("RH6028-004")]
    public async Task AGapWithOtherWhitespaceIsReportedAndBecomesOneSpace(string gapInFront, string gapBehind)
    {
        await VerifyGapIsReportedAndBecomesOneSpace(gapInFront, gapBehind);
    }

    /// <summary>
    /// Verifies that a tab anywhere in the gap on either side of the colon is reported, and that no fix is offered while it
    /// stands
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon, with <c>→</c> for each tab and <c>·</c> for each space</param>
    /// <param name="gapBehind">The whitespace behind the colon, written alike</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("→", "·", DisplayName = "Tab in front")]
    [DataRow("→·", "·", DisplayName = "Tab and a space in front")]
    [DataRow("·→", "·", DisplayName = "Space and a tab in front")]
    [DataRow("·", "→", DisplayName = "Tab behind")]
    [DataRow("·", "→·", DisplayName = "Tab and a space behind")]
    [DataRow("·", "·→", DisplayName = "Space and a tab behind")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabAnywhereInAGapIsReportedAndWithholdsTheFix(string gapInFront, string gapBehind)
    {
        var source = $$"""
                       class C<T>
                           where T{{gapInFront}}{|RH6028::|}{{gapBehind}}class;
                       """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(source));
    }

    /// <summary>
    /// Verifies that a tab next to the colon withholds the fix, and that the fix leaves one space once the tab is replaced with
    /// spaces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabWithholdsTheFixUntilItIsReplaced(string endOfLine)
    {
        const string source = """
                              class C<T>
                                  where T→{|RH6028::|} class
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C<T>
                                       where T : class
                                   {
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a colon with one space, a line break, or a comment on each side is not reported, and neither are the
    /// colons of a base list, a conditional expression, and a named argument
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-002")]
    public async Task SpecExampleOneSpaceALineBreakOrACommentOnEachSideIsNotReported(string endOfLine)
    {
        const string source = """
                              class B
                              {
                              }

                              class C<T>
                                  where T : class
                              {
                              }

                              class D<T>
                                  where T
                                      : class
                              {
                              }

                              class E<T>
                                  where T :
                                      class
                              {
                              }

                              class F<T>
                                  where T :/* c */ class
                              {
                              }

                              class G<T>
                                  where T /* c */: class
                              {
                              }

                              class H<T>
                                  where T :  /* c */ class
                              {
                              }

                              class I<T>:B
                                  where T : class
                              {
                                  void M(int a)
                                  {
                                      _ = a > 0 ? a:1;

                                      M(a:1);
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an unspaced colon of a constructor initializer, a case label, and a labeled statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6028-002")]
    public async Task ColonsOfOtherConstructsAreNotReported()
    {
        const string source = """
                              class C<T>
                                  where T : class
                              {
                                  C():this(1)
                                  {
                                  }

                                  C(int a)
                                  {
                                      switch (a)
                                      {
                                          case 1  :
                                              goto End;
                                      }

                                      End  :
                                      a++;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that whitespace that ends the line of the colon, or the line in front of it, is not reported, also where both
    /// sides have a line break
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-002")]
    public async Task WhitespaceInFrontOfALineBreakIsNotReported(string endOfLine)
    {
        const string source = """
                              class C<T>
                                  where T :··
                                      class;

                              class D<T>
                                  where T··
                                      : class;

                              class E<T>
                                  where T :→
                                      class;

                              class F<T>
                                  where T
                                      :
                                      class;
                              """;

        await Verify(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
    }

    /// <summary>
    /// Verifies that a constraint clause whose colon is not written is not reported, whatever stands around the place where the
    /// colon belongs, under LF and CRLF
    /// </summary>
    /// <param name="source">The code, which does not compile</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C<T> where T{}", DisplayName = "Glued opening brace")]
    [DataRow("class C<T> where  T  {}", DisplayName = "Opening brace behind two spaces")]
    [DataRow("class C<T> where T  class\n{\n}", DisplayName = "Constraint behind two spaces")]
    [DataRow("class C<T> where T class\n{\n}", DisplayName = "Constraint behind one space")]
    [DataRow("class C<T> where T\n{\n}", DisplayName = "Line break")]
    [DataRow("class C { void M<T>() where T; }", DisplayName = "Semicolon")]
    [DataRow("class C<T> where", DisplayName = "End of the file")]
    [DataRow("class C<T> where T::X {}", DisplayName = "Double colon")]
    [Requirement("RH6028-002")]
    public async Task AColonThatIsNotWrittenIsNotReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that a written colon is reported and fixed when no constraint stands behind it, while a clause without a colon
    /// in the same file is neither reported nor changed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-002")]
    [Requirement("RH6028-004")]
    public async Task SpecExampleAWrittenColonWithoutAConstraintIsReportedAndFixed(string endOfLine)
    {
        const string source = """
                              class C<T> where T{}

                              class D<T> where T{|RH6028::|}{}
                              """;
        const string fixedSource = """
                                   class C<T> where T{}

                                   class D<T> where T : {}
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a written colon is reported and fixed when the type parameter in front of it is missing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-004")]
    public async Task AWrittenColonWithoutATypeParameterIsReportedAndFixed()
    {
        await Verify("class C<T> where {|RH6028::|}class { }",
                     "class C<T> where : class { }",
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the side behind the colon of a constraint clause does not count when the file ends directly behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6028-002")]
    public async Task SpecExampleASpacedColonAtTheEndOfTheFileIsNotReported()
    {
        await Verify("class C<T> where T :", test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the colon of a constraint clause at the end of the file is reported for a missing space in front of it,
    /// and that the fix writes nothing behind the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6028-002")]
    [Requirement("RH6028-004")]
    public async Task SpecExampleTheFixWritesNothingBehindAColonAtTheEndOfTheFile()
    {
        await Verify("class C<T> where T{|RH6028::|}",
                     "class C<T> where T :",
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix puts one space on each reported side and leaves a side with a line break and the line the clause
    /// starts on unchanged, one after the other and with Fix All
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-003")]
    [Requirement("RH6028-004")]
    public async Task SpecExampleTheFixPutsOneSpaceOnEachReportedSide(string endOfLine)
    {
        const string source = """
                              class C<TKey, TValue>
                                  where TKey{|RH6028::|}notnull
                                  where TValue{|RH6028::|} class, new()
                              {
                                  void M<T>()
                                      where T {|RH6028::|}struct
                                  {
                                  }

                                  void N<T>()
                                      where T  {|RH6028::|}  class
                                  {
                                  }
                              }

                              class D<T>
                                  where T
                                      {|RH6028::|}class
                              {
                              }

                              class E<T>
                                  where T{|RH6028::|}
                                      class
                              {
                              }

                              class F<T> where T{|RH6028::|}class
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C<TKey, TValue>
                                       where TKey : notnull
                                       where TValue : class, new()
                                   {
                                       void M<T>()
                                           where T : struct
                                       {
                                       }

                                       void N<T>()
                                           where T : class
                                       {
                                       }
                                   }

                                   class D<T>
                                       where T
                                           : class
                                   {
                                   }

                                   class E<T>
                                       where T :
                                           class
                                   {
                                   }

                                   class F<T> where T : class
                                   {
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or directive on another line than the colon is no reason to withhold the fix, and that the fix
    /// changes the reported side only
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-005")]
    [Requirement("SHARED-SPACING-002")]
    [Requirement("SHARED-GAP-001")]
    public async Task SpecExampleACommentOrDirectiveOnAnotherLineKeepsTheFix(string endOfLine)
    {
        const string source = """
                              class C<T>
                                  where T{|RH6028::|}
                                      /* c */
                                      class
                              {
                              }

                              class D<T> // note
                                  where T
                                      /* c */
                                      {|RH6028::|}class
                              {
                              }

                              class E<T>
                                  where T
                              #pragma warning disable CS0618
                                      {|RH6028::|}class
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C<T>
                                       where T :
                                           /* c */
                                           class
                                   {
                                   }

                                   class D<T> // note
                                       where T
                                           /* c */
                                           : class
                                   {
                                   }

                                   class E<T>
                                       where T
                                   #pragma warning disable CS0618
                                           : class
                                   {
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line of a reported colon withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-005")]
    [Requirement("SHARED-SPACING-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentOnTheLineOfTheColonWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C<T>
                                  where T{|RH6028::|}/* c */ class
                              {
                              }

                              class D<T>
                                  where T /* c */{|RH6028::|}class
                              {
                              }

                              class E<T>
                                  where T{|RH6028::|}class // note
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that only the side behind the colon is reported and fixed when a comment or directive stands between the type
    /// parameter and a colon on a later line, under LF and CRLF
    /// </summary>
    /// <param name="gap">The gap in front of the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n        // c\n        ", DisplayName = "Single-line comment")]
    [DataRow(" // c\n        ", DisplayName = "Single-line comment behind the type parameter")]
    [DataRow("\n        /* c */\n        ", DisplayName = "Delimited comment")]
    [DataRow("\n        /** c */\n        ", DisplayName = "Delimited documentation comment")]
    [DataRow("\n        /// c\n        ", DisplayName = "Documentation comment")]
    [DataRow(" /* a\n        b */\n        ", DisplayName = "Delimited comment that spans lines")]
    [DataRow("\n#pragma warning disable CS0618\n        ", DisplayName = "Pragma")]
    [DataRow("\n#if NEVER\n        :  struct\n#endif\n        ", DisplayName = "Disabled text")]
    [DataRow("\n#region R\n#endregion\n        ", DisplayName = "Region")]
    [Requirement("RH6028-004")]
    [Requirement("RH6028-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task TriviaInFrontOfAColonOnALaterLineIsKept(string gap)
    {
        var source = $"class C<T>\n    where T{gap}{{|RH6028::|}}class;";
        var fixedSource = $"class C<T>\n    where T{gap}: class;";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that only the side in front of the colon is reported and fixed when a comment or directive stands on a later
    /// line between the colon and the constraint, under LF and CRLF
    /// </summary>
    /// <param name="gap">The gap behind the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n        // c\n        ", DisplayName = "Single-line comment")]
    [DataRow("\n        /* c */\n        ", DisplayName = "Delimited comment")]
    [DataRow("\n        /* c */ ", DisplayName = "Delimited comment on the line of the constraint")]
    [DataRow("\n        /** c */\n        ", DisplayName = "Delimited documentation comment")]
    [DataRow("\n        /// c\n        ", DisplayName = "Documentation comment")]
    [DataRow("\n        /* a\n        b */ ", DisplayName = "Delimited comment that spans lines")]
    [DataRow("\n#pragma warning disable CS0618\n        ", DisplayName = "Pragma")]
    [DataRow("\n#if NEVER\n        struct\n#endif\n        ", DisplayName = "Disabled text")]
    [DataRow("\n#region R\n#endregion\n        ", DisplayName = "Region")]
    [Requirement("RH6028-004")]
    [Requirement("RH6028-005")]
    [Requirement("SHARED-GAP-001")]
    public async Task TriviaOnALaterLineBehindTheColonIsKept(string gap)
    {
        var source = $"class C<T>\n    where T{{|RH6028::|}}{gap}class;";
        var fixedSource = $"class C<T>\n    where T :{gap}class;";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that a comment anywhere on the line of a reported colon withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="clause">The constraint clause, with markup for the expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("where T{|RH6028::|}/** c */ class", DisplayName = "Documentation comment behind the colon")]
    [DataRow("where T /** c */{|RH6028::|}class", DisplayName = "Documentation comment in front of the colon")]
    [DataRow("where T{|RH6028::|} // c\n        class", DisplayName = "Single-line comment behind the colon")]
    [DataRow("where T{|RH6028::|}class /* c */", DisplayName = "Behind the constraint")]
    [DataRow("/* c */ where T{|RH6028::|}class", DisplayName = "In front of the clause")]
    [DataRow("where T\n        /* a\n        b */{|RH6028::|}class", DisplayName = "Comment that ends in front of the colon")]
    [DataRow("where T{|RH6028::|}/* a\n        b */ class", DisplayName = "Comment that starts behind the colon")]
    [Requirement("RH6028-001")]
    [Requirement("RH6028-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentAnywhereOnTheLineOfTheColonWithholdsTheFix(string clause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine($"class C<T>\n    {clause};", endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a constraint clause in disabled text is neither reported nor changed next to one that is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6028-004")]
    [Requirement("RH6028-005")]
    public async Task AClauseInDisabledTextIsKept(string endOfLine)
    {
        const string source = """
                              class C<T>
                              #if true
                                  where T{|RH6028::|}class
                              #else
                                  where T:struct
                              #endif
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C<T>
                                   #if true
                                       where T : class
                                   #else
                                       where T:struct
                                   #endif
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the colon between the given gaps is reported, and that the fix writes exactly one space for each gap, under
    /// LF and CRLF
    /// </summary>
    /// <param name="gapInFront">The whitespace in front of the colon</param>
    /// <param name="gapBehind">The whitespace behind the colon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyGapIsReportedAndBecomesOneSpace(string gapInFront, string gapBehind)
    {
        var source = $$"""
                       class C<T>
                           where T{{gapInFront}}{|RH6028::|}{{gapBehind}}class;
                       """;
        const string fixedSource = """
                                   class C<T>
                                       where T : class;
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class B;

                              class C<@class, T, U>:B where @class{|#0::|}class where T{|#1::|}@class where U  {|#2::|}  global::System.IDisposable;
                              """;
        const string fixedSource = """
                                   class B;

                                   class C<@class, T, U>:B where @class : class where T : @class where U : global::System.IDisposable;
                                   """;

        // Several colons on one line: each fix changes only the gaps of its own colon, and the base-list colon stays as written
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}