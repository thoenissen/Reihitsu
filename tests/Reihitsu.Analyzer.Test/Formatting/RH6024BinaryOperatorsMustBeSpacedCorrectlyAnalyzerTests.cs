using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6024BinaryOperatorsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer, RH6024BinaryOperatorsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that one Fix All application spaces every operator of a chain of binary operators, whose fixes touch adjacent operands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsAChainOfOperatorsInOnePass()
    {
        const string source = """
                              internal class TestClass
                              {
                                  bool Method(int a, int b, int c)
                                  {
                                      var d = a{|RH6024:+|}b{|RH6024:+|}c;

                                      return a{|RH6024:==|}b{|RH6024:&&|}b{|RH6024:>|}0;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       bool Method(int a, int b, int c)
                                       {
                                           var d = a + b + c;

                                           return a == b && b > 0;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies the specification example, analyzed in a build with <c>A</c> defined: the text-edit fix is withheld in a document
    /// that holds a hiding carrier, although the other build's string ends in front of its edit, and the diagnostic is still
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task SpecExampleNoFixIsOfferedInADocumentWithAHidingCarrier()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int M(int a, int b)
                                  {
                              #if A
                                      /*
                              #else
                                      var s = @"
                                      */
                                      Action c = delegate ()
                                          {
                                              Console.WriteLine(1);
                                          }; //";
                              #endif
                                      return a{|RH6024:+|}b;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse, "A");
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source), DocumentationMode.Parse, "A");
    }

    /// <summary>
    /// Verifies that the fix is withheld also where its edit lies in front of the hiding carrier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task NoFixIsOfferedForAnEditInFrontOfTheHidingCarrier()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      var c = a{|RH6024:+|}b;
                              #if !X
                                      /*
                              #else
                                      var s = @"
                                      */
                                      c = 1; //";
                              #endif
                                      return c;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that every kind of hiding carrier withholds the fix: a verbatim string, a raw string, and a delimited
    /// documentation comment, each in a group that is active in the analyzed build
    /// </summary>
    /// <param name="carrier">The carrier's lines inside the group</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    [DataRow("        var s = @\"\n#else\n        \";", DisplayName = "Verbatim string")]
    [DataRow("        var s = \"\"\"\n            #endif\n            \"\"\";", DisplayName = "Raw string")]
    [DataRow("        /**\n#elif Y\n        */", DisplayName = "Delimited documentation comment")]
    public async Task NoFixIsOfferedForEveryKindOfHidingCarrier(string carrier)
    {
        var source = $"class C\n{{\n    int M(int a, int b)\n    {{\n#if !X\n{carrier}\n#endif\n        return a{{|RH6024:+|}}b;\n    }}\n}}";

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example of the other side: the comment holds directive lines, but no conditional group encloses
    /// it, so the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task SpecExampleFixIsOfferedForACommentOutsideEveryGroup()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      /*
                              #if DEBUG
                                      Log();
                              #else
                                      Trace();
                              #endif
                                      */
                                      return a{|RH6024:+|}b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           /*
                                   #if DEBUG
                                           Log();
                                   #else
                                           Trace();
                                   #endif
                                           */
                                           return a + b;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a carrier inside a group whose only line that starts with <c>#</c> is a Markdown heading is no hiding
    /// carrier, so the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task FixIsOfferedForACarrierWithoutALineThatEndsTheGroup()
    {
        const string source = """"
                              class C
                              {
                                  int M(int a, int b)
                                  {
                              #if !X
                                      var s = """
                                          # Title
                                          """;
                              #endif
                                      return a{|RH6024:+|}b;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                   #if !X
                                           var s = """
                                               # Title
                                               """;
                                   #endif
                                           return a + b;
                                       }
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of the decided gap, analyzed in a build without <c>B</c>: the opening of the verbatim
    /// string is disabled text, so the fix is offered and writes <c>var x = a + b;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task SpecExampleFixIsOfferedForAStringThatOnlyAnExcludedBranchOpens()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                              #if B
                                      var s = @"
                              #endif
                                      var x = a{|RH6024:+|}b;
                              #if B
                              ";
                              #endif
                                      return 0;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                   #if B
                                           var s = @"
                                   #endif
                                           var x = a + b;
                                   #if B
                                   ";
                                   #endif
                                           return 0;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a Fix All in the project, started from a document without a hiding carrier, corrects that document and
    /// leaves a second document that holds one as it is, with its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task FixAllLeavesADocumentWithAHidingCarrierUnchanged()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      return a{|RH6024:+|}b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           return a + b;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                       int M(int a, int b)
                                       {
                                   #if !X
                                           /*
                                   #else
                                           var s = @"
                                           */
                                           a = 1; //";
                                   #endif
                                           return a{|RH6024:-|}b;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));

                         // The diagnostic in the carrier document stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that padding around a binary operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyPaddingAroundBinaryOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a, int b)
                                    {
                                        return a  {|#0:+|}  b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a missing space around a binary operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyMissingSpaceAroundBinaryOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a, int b)
                                    {
                                        return a{|#0:+|}b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Method(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comparison operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyComparisonOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    bool Method(int a, int b)
                                    {
                                        return a{|#0:==|}b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     bool Method(int a, int b)
                                     {
                                         return a == b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a logical operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyLogicalOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    bool Method(bool a, bool b)
                                    {
                                        return a  {|#0:&&|}  b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     bool Method(bool a, bool b)
                                     {
                                         return a && b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a binary operator that wraps to a new line does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyWrappedBinaryOperatorIsIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Method(int a, int b)
                                    {
                                        return a
                                               + b;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that extra padding around the <c>is</c> keyword operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyIsKeywordOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    bool Method(object value)
                                    {
                                        return value  {|#0:is|}  string;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     bool Method(object value)
                                     {
                                         return value is string;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that extra padding around the <c>as</c> keyword operator is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyAsKeywordOperatorIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(object value)
                                    {
                                        return value  {|#0:as|}  string;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     string Method(object value)
                                     {
                                         return value as string;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a keyword operator on a continuation line does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyWrappedKeywordOperatorIsIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    string Method(object value)
                                    {
                                        return value
                                               as string;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that generic type arguments do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    public async Task VerifyGenericTypeArgumentsAreIgnored()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class TestClass
                                {
                                    List<int> Method()
                                    {
                                        return new List<int>();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a binary operator inside a preprocessor directive condition is not flagged, because the
    /// formatter never rewrites a directive condition and node-kind dispatch reaches structured trivia that the
    /// previous tree walk never saw
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-002")]
    public async Task VerifyDirectiveConditionOperatorIsIgnored()
    {
        const string testData = """
                                #if DEBUG  &&  TRACE
                                internal class TestClass
                                {
                                }
                                #endif

                                internal class Fallback
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the analyzer registers every <see cref="SyntaxKind"/> Roslyn classifies as a binary
    /// expression, so a hand-maintained kind list can never silently drop an operator family from this rule's
    /// coverage the way the type-hierarchy check it replaced could not
    /// </summary>
    [TestMethod]
    [Requirement("RH6024-001")]
    public void VerifyRegisteredKindsCoverEveryBinaryExpressionKind()
    {
        // SyntaxFacts.IsBinaryExpression/GetBinaryExpression classify the operator TOKEN kind, not the
        // expression kind, so every recognized operator token is mapped to the expression kind it produces.
        var expectedKinds = Enum.GetValues<SyntaxKind>()
                                .Where(SyntaxFacts.IsBinaryExpression)
                                .Select(SyntaxFacts.GetBinaryExpression)
                                .OrderBy(static kind => (int)kind)
                                .ToImmutableArray();
        var registeredKinds = RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.BinaryExpressionKinds.OrderBy(static kind => (int)kind)
                                                                                                      .ToImmutableArray();

        Assert.AreSequenceEqual(expectedKinds, registeredKinds);
    }

    /// <summary>
    /// Verifies that arithmetic, shift, comparison, logical, null-coalescing, and type-test operators are reported once
    /// when a side is not exactly one space, also inside an interpolation hole, and that a wrapped side is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyEveryBinaryOperatorIsChecked()
    {
        const string testData = """
                                class C
                                {
                                    bool M(int a, int b, object o, string s)
                                    {
                                        _ = a{|RH6024:+|}b;
                                        _ = a  {|RH6024:+|}  b;
                                        _ = a→{|RH6024:*|} b;
                                        _ = a{|RH6024:==|}b && a{|RH6024:!=|}b;
                                        _ = a{|RH6024:<|}b || a{|RH6024:>=|}b;
                                        _ = a{|RH6024:<<|}1;
                                        _ = a{|RH6024:>>>|}1;
                                        _ = (o){|RH6024:is|} string;
                                        _ = o {|RH6024:as|}  string;
                                        _ = s{|RH6024:??|}"x";
                                        _ = a{|RH6024:-|} -b;
                                        _ = $"{a{|RH6024:+|}b}";
                                        _ = a +
                                            b;

                                        return a{|RH6024:>|}b;
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Repeats <see cref="VerifyEveryBinaryOperatorIsChecked"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-001")]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyEveryBinaryOperatorIsCheckedCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    bool M(int a, int b, object o, string s)
                                    {
                                        _ = a{|RH6024:+|}b;
                                        _ = a  {|RH6024:+|}  b;
                                        _ = a→{|RH6024:*|} b;
                                        _ = a{|RH6024:==|}b && a{|RH6024:!=|}b;
                                        _ = a{|RH6024:<|}b || a{|RH6024:>=|}b;
                                        _ = a{|RH6024:<<|}1;
                                        _ = a{|RH6024:>>>|}1;
                                        _ = (o){|RH6024:is|} string;
                                        _ = o {|RH6024:as|}  string;
                                        _ = s{|RH6024:??|}"x";
                                        _ = a{|RH6024:-|} -b;
                                        _ = $"{a{|RH6024:+|}b}";
                                        _ = a +
                                            b;

                                        return a{|RH6024:>|}b;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)));
    }

    /// <summary>
    /// Verifies that an operator in a directive condition and a mis-spaced <c>is</c> followed by a pattern are not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-002")]
    public async Task VerifyDirectiveConditionsAndPatternsAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    bool M(int a, object o)
                                    {
                                #if DEBUG&&TRACE
                                #endif
                                        _ = o is  null;
                                        _ = o  is string s;

                                        return a is  > 0 and < 5;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix puts one space on both sides of an arithmetic, type-test, null-coalescing, and comparison
    /// operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6024-003")]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixPutsOneSpaceOnBothSidesOfBinaryOperators()
    {
        const string testData = """
                                class C
                                {
                                    bool M(int a, int b, object o, string s)
                                    {
                                        _ = a{|RH6024:+|}b;
                                        _ = (o){|RH6024:is|} string;
                                        _ = s{|RH6024:??|}"x";
                                        _ = a{|RH6024:+|}-b;

                                        return a  {|RH6024:>|}  b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     bool M(int a, int b, object o, string s)
                                     {
                                         _ = a + b;
                                         _ = (o) is string;
                                         _ = s ?? "x";
                                         _ = a + -b;

                                         return a > b;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a gap without whitespace, with more than one space, or with a tab is reported, also when the other
    /// side holds a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyGapThatIsNotExactlyOneSpaceIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        var x = a{|RH6024:+|}b;
                                        var y = a {|RH6024:+|}b;
                                        var z = a  {|RH6024:+|}  b;
                                        var w = a→{|RH6024:*|} b;
                                        var v = a /* note */{|RH6024:+|}b;

                                        return a +
                                            b;
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Repeats <see cref="VerifyGapThatIsNotExactlyOneSpaceIsReported"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-001")]
    [Requirement("SHARED-OPSPACE-003")]
    public async Task VerifyGapThatIsNotExactlyOneSpaceIsReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        var x = a{|RH6024:+|}b;
                                        var y = a {|RH6024:+|}b;
                                        var z = a  {|RH6024:+|}  b;
                                        var w = a→{|RH6024:*|} b;
                                        var v = a /* note */{|RH6024:+|}b;

                                        return a +
                                            b;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(ExpandWhitespaceMarkers(testData)));
    }

    /// <summary>
    /// Verifies that an operator whose gaps each hold exactly one space, a line break, or a comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyGapsWithOneSpaceLineBreakOrCommentAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        var x = a + b;
                                        var y = a /* note */+ b;
                                        var z = a + /* note */b;
                                        var w = a
                                            + b;

                                        return a +
                                            b;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyGapsWithOneSpaceLineBreakOrCommentAreNotReported"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyGapsWithOneSpaceLineBreakOrCommentAreNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        var x = a + b;
                                        var y = a /* note */+ b;
                                        var z = a + /* note */b;
                                        var w = a
                                            + b;

                                        return a +
                                            b;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that an operator whose gap after it holds a line break and a directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyGapWithDirectiveIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a +
                                #if DEBUG
                                #endif
                                            b;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Repeats <see cref="VerifyGapWithDirectiveIsNotReported"/> with the source normalized to CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-002")]
    public async Task VerifyGapWithDirectiveIsNotReportedCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a +
                                #if DEBUG
                                #endif
                                            b;
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData));
    }

    /// <summary>
    /// Verifies that the fix leaves exactly one space in each gap next to the operator that holds no line break and no
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task VerifyFixLeavesOneSpaceInEachGap()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        var x = a{|RH6024:+|}b;
                                        var z = a  {|RH6024:+|}  b;
                                        var w = a··{|RH6024:*|} b;

                                        return a{|RH6024:-|} -b;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int a, int b)
                                     {
                                         var x = a + b;
                                         var z = a + b;
                                         var w = a * b;

                                         return a - -b;
                                     }
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(testData), fixedData);
    }

    /// <summary>
    /// Verifies that the fix changes only the gaps next to the reported operator and keeps the unformatted spacing of
    /// its own statement and of the statements around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-006")]
    public async Task FixChangesOnlyTheGapsNextToTheOperator()
    {
        const string testData = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        int  y=1;
                                        int  z = a{|RH6024:+|}b;
                                        return  z;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int a, int b)
                                     {
                                         int  y=1;
                                         int  z = a + b;
                                         return  z;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a comment the formatter refuses in a lambda operand does not withhold the fix: the fix changes only
    /// the gaps next to the operator and leaves the operand, with its comment, as written, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixIsOfferedWhenAnOperandHoldsACommentTheFormatterRefuses()
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    private int Get(Func<int> value)
                                    {
                                        return Get(() =>
                                                   {
                                                       int /* c */ y = 1;

                                                       return y;
                                                   }){|RH6024:+|}1;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 internal class C
                                 {
                                     private int Get(Func<int> value)
                                     {
                                         return Get(() =>
                                                    {
                                                        int /* c */ y = 1;

                                                        return y;
                                                    }) + 1;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: the fix puts one space in the gap without a line break and leaves the wrapped
    /// gap and the operator on their lines, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesAWrappedGapAndTheOperatorOnItsLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        _ = a{|RH6024:+|}
                                            b;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         _ = a +
                                             b;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix leaves a lambda in the operand's argument list as written, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesALambdaInTheOperandAsWritten()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        _ = a{|RH6024:+|}N(a, () => { return 1; });
                                    }

                                    int N(int a, Func<int> f)
                                    {
                                        return a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int a)
                                     {
                                         _ = a + N(a, () => { return 1; });
                                     }

                                     int N(int a, Func<int> f)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a gap that holds a line break and a comment stays as written and the fix puts one space only in the
    /// gap behind the operator, without inserting a blank line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixLeavesAGapWithALineBreakAndACommentAsWritten()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        _ = a
                                            /* c */
                                            {|RH6024:+|}b;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         _ = a
                                             /* c */
                                             + b;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that Fix All puts one space around every operator of a chain of additions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixAllPutsOneSpaceAroundEveryOperatorOfAChain()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b, int c)
                                    {
                                        return a{|RH6024:+|}b{|RH6024:+|}c;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a, int b, int c)
                                     {
                                         return a + b + c;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that Fix All puts one space around nested comparison and logical operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-OPSPACE-004")]
    public async Task FixAllPutsOneSpaceAroundNestedComparisonAndLogicalOperators()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, int b)
                                    {
                                        return a{|RH6024:==|}b{|RH6024:&&|}b{|RH6024:>|}0;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, int b)
                                     {
                                         return a == b && b > 0;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the SHARED-FIX-007 example: the fix changes only the gaps next to each operator, so the member behind the
    /// first field and the closing brace behind the second stay on their lines, one fix at a time and with Fix All, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixKeepsTheMemberAndTheClosingBraceOnTheLineOfTheFixedMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a = 1{|RH6024:+|}2; int _b;

                                    int _c = 3{|RH6024:+|}4; }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a = 1 + 2; int _b;

                                     int _c = 3 + 4; }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, which merges the fixes of a document, corrects the diagnostic of the document
    /// without a tab and leaves the one of the document that holds a tab, with its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesADocumentWithATabUnchanged()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      return a{|RH6024:+|}b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           return a + b;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                   →int _x;

                                       int M(int a, int b)
                                       {
                                           return a{|RH6024:+|}b;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostic in the document that holds the tab stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix stays offered for a field that only a comment on several lines separates from the next one, because
    /// it lays out no member, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedInAFieldInFrontOfACommentOnSeveralLinesAndAnotherField(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a = 1{|RH6024:+|}2; /** c
                                      d */ int _b;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _a = 1 + 2; /** c
                                           d */ int _b;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    bool Method(object value)
                                    {
                                        return value  {|#0:is|}  string && value  {|#1:as|}  string != null;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     bool Method(object value)
                                     {
                                         return value is string && value as string != null;
                                     }
                                 }
                                 """;

        // Verifies that Fix All normalizes multiple keyword-operator diagnostics in one iteration
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}