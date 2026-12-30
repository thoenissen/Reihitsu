using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8204DoNotUsePlaceholderElementsAnalyzer"/> and
/// <see cref="RH8204DoNotUsePlaceholderElementsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8204DoNotUsePlaceholderElementsAnalyzerTests : BatchCodeFixTestsBase<RH8204DoNotUsePlaceholderElementsAnalyzer, RH8204DoNotUsePlaceholderElementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that one Fix All application removes a placeholder element and the placeholder element nested in it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllRemovesNestedPlaceholdersInOnePass()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>This method {|RH8204:<placeholder>does {|RH8204:<placeholder>work</placeholder>|}</placeholder>|}.</summary>
                              internal class TestClass
                              {
                              }
                              """;
        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>This method does work.</summary>
                                   internal class TestClass
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource, static test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies a diagnostic and code fix for a placeholder tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    [Requirement("RH8204-003")]
    public async Task VerifyDiagnosticAndCodeFixForPlaceholderElement()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>This method {|#0:<placeholder>does work</placeholder>|}.</summary>
                              internal class TestClass
                              {
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>This method does work.</summary>
                                   internal class TestClass
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              /// <summary>This method {|#0:<placeholder>does work</placeholder>|}.</summary>
                              internal class TestClass
                              {
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the code fix strips a placeholder whose content is not well-formed XML instead of throwing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixForPlaceholderWithMalformedContent()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>This method {|#0:<placeholder>handles a & b</placeholder>|}.</summary>
                              internal class TestClass
                              {
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>This method handles a & b.</summary>
                                   internal class TestClass
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a placeholder element is reported at the top level of a summary, nested in a later documentation comment, and inside a code sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifySpecificationExampleReportsPlaceholderElements()
    {
        const string source = """
                              /// <summary>
                              /// Saves the {|#0:<placeholder>current customer</placeholder>|}
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>

                                  /// <remarks>
                                  /// {|#1:<placeholder/>|}
                                  /// </remarks>
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// <example><code>{|#2:<placeholder>Sample</placeholder>|}</code></example>
                                  private int _count;
                              }
                              """;

        await Verify(source, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example: a placeholder element nested inside another one is reported as well, each on its whole element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifySpecificationExampleReportsNestedPlaceholderElements()
    {
        const string source = """
                              /// <summary>
                              /// Saves {|#0:<placeholder>the {|#1:<placeholder>current</placeholder>|} customer</placeholder>|}
                              /// </summary>
                              public class C
                              {
                              }
                              """;

        await Verify(source, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: the fix replaces a multi-line placeholder with its content, removes an empty one, and removes only the tags around content that is not well-formed XML
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-002")]
    [Requirement("RH8204-003")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifySpecificationExampleReplacesPlaceholderWithItsContent()
    {
        const string source = """
                              /// <summary>
                              /// Saves the {|#0:<placeholder>current
                              /// customer</placeholder>|} now
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs {|#1:<placeholder/>|} quickly
                                  /// </summary>
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Handles {|#2:<placeholder>a & b</placeholder>|}
                                  /// </summary>
                                  public void Stop()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>
                                   /// Saves the current
                                   /// customer now
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs  quickly
                                       /// </summary>
                                       public void Run()
                                       {
                                       }

                                       /// <summary>
                                       /// Handles a & b
                                       /// </summary>
                                       public void Stop()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies a placeholder element is reported in a delimited documentation comment and on property, enum member, and parameter documentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifyDiagnosticForPlaceholderInDelimitedCommentAndOtherDeclarations()
    {
        const string source = """
                              /// <summary>Kind</summary>
                              public enum E
                              {
                                  /// <summary>{|#0:<placeholder>First</placeholder>|}</summary>
                                  First,
                              }

                              /// <summary>Service</summary>
                              public class C
                              {
                                  /**
                                   * <summary>Gets the size {|#1:<placeholder/>|}</summary>
                                   */
                                  public int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// <param name="value">{|#2:<placeholder>Value</placeholder>|}</param>
                                  public void Run(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example: a placeholder element without an end tag is reported up to the end of the
    /// documentation comment, and no code fix is offered, so the method that follows the comment stays code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-002")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForPlaceholderWithoutEndTag()
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <remarks>Fast</remarks>
                                  /// {|RH8204:<placeholder>Later text
                              |}    public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a placeholder element closed by the end tag of the element around it,
    /// so that end tag is kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-002")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForPlaceholderClosedByEndTagOfTheEnclosingElement()
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <remarks>{|RH8204:<placeholder>Later text</remarks>|}
                                  public void Stop()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that end-tag names are compared exactly: no code fix is offered for a placeholder element whose end tag
    /// differs only in case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForPlaceholderClosedByEndTagDifferingOnlyInCase()
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <remarks>{|RH8204:<Placeholder>Later text</placeholder>|}</remarks>
                                  public void Stop()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example of the locations: a placeholder without an end tag is reported through the
    /// line break where the documentation comment ends, one closed by another element's end tag through that end tag,
    /// and no code fix is offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-002")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifySpecificationExampleLocatesPlaceholdersWithoutEndTagOfTheirOwn()
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <remarks>Fast</remarks>
                                  /// {|RH8204:<placeholder>Later text
                              |}    public void Run()
                                  {
                                  }

                                  /// <remarks>{|RH8204:<placeholder>Later text</remarks>|}
                                  public void Stop()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the code fix is still offered for a placeholder element closed by its own end tag when another
    /// element of the same comment has no end tag of its own, and that the other element is kept as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixReplacesPlaceholderBesideElementWithoutEndTagOfItsOwn()
    {
        const string source = """
                              /// <summary>{|#0:<placeholder>A</placeholder>|} <see>b</x></summary>
                              public class C
                              {
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>A <see>b</x></summary>
                                   public class C
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document replaces the placeholder closed by its own end tag and leaves
    /// the placeholder without an end tag reported and unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyFixAllLeavesPlaceholderWithoutEndTagUnchanged()
    {
        const string source = """
                              /// <summary>{|RH8204:<placeholder>C</placeholder>|}</summary>
                              public class C
                              {
                                  /// <remarks>Fast</remarks>
                                  /// {|RH8204:<placeholder>Later text
                              |}    public void Run()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>C</summary>
                                   public class C
                                   {
                                       /// <remarks>Fast</remarks>
                                       /// {|RH8204:<placeholder>Later text
                                   |}    public void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that no code fix is offered for a placeholder element without an end tag in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForPlaceholderWithoutEndTagWithCarriageReturnLineFeed()
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <remarks>Fast</remarks>
                                  /// {|RH8204:<placeholder>Later text
                              |}    public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifies the specification example of content kept as written: references, a greater-than sign, the quotes and
    /// empty-element form of a nested element, and white-space-only content stay as they are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleKeepsContentAsWritten()
    {
        const string source = """
                              /// <summary>
                              /// Saves the {|#0:<placeholder>a &#32; <see cref='C'/> b</placeholder>|}
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs if {|#1:<placeholder>a > b</placeholder>|}
                                  /// </summary>
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops the{|#2:<placeholder> </placeholder>|}customer
                                  /// </summary>
                                  public void Stop()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Saves the a &#32; <see cref='C'/> b
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs if a > b
                                       /// </summary>
                                       public void Run()
                                       {
                                       }

                                       /// <summary>
                                       /// Stops the customer
                                       /// </summary>
                                       public void Stop()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the fix keeps a character reference in the content as a reference
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsCharacterReferenceInContent()
    {
        await VerifyPlaceholderContentIsKept("a &#32; b");
    }

    /// <summary>
    /// Verifies that the fix keeps a greater-than sign in the content as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsGreaterThanSignInContent()
    {
        await VerifyPlaceholderContentIsKept("a > b");
    }

    /// <summary>
    /// Verifies that the fix keeps the single quotes and the empty-element form of a nested element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsQuotesAndEmptyElementFormOfNestedElement()
    {
        await VerifyPlaceholderContentIsKept("see <see cref='C'/>");
    }

    /// <summary>
    /// Verifies that the fix keeps content of white space only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsWhiteSpaceOnlyContent()
    {
        await VerifyPlaceholderContentIsKept("   ");
    }

    /// <summary>
    /// Verifies that the fix keeps entity references for quotes as references
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsQuoteEntityReferencesInContent()
    {
        await VerifyPlaceholderContentIsKept("&quot;a&quot; &apos;b&apos;");
    }

    /// <summary>
    /// Verifies that the fix keeps a CDATA section in the content as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsCdataSectionInContent()
    {
        await VerifyPlaceholderContentIsKept("a <![CDATA[x < y]]> b");
    }

    /// <summary>
    /// Verifies that the fix keeps an XML comment in the content as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsXmlCommentInContent()
    {
        await VerifyPlaceholderContentIsKept("a <!-- note --> b");
    }

    /// <summary>
    /// Verifies that the fix keeps the attributes of a nested element and the attribute of the placeholder does not
    /// reach the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsAttributesOfNestedElement()
    {
        const string source = """
                              /// <summary>
                              /// Saves {|#0:<placeholder hint="h">the <c  lang = 'x' >value</c></placeholder>|} now
                              /// </summary>
                              public class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Saves the <c  lang = 'x' >value</c> now
                                   /// </summary>
                                   public class C
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the first specification example of the fix in a document whose line breaks are CRLF: the line break
    /// inside the content stays CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleReplacesPlaceholderWithItsContentWithCarriageReturnLineFeed()
    {
        var source = NormalizeToCarriageReturnLineFeed("""
                                                       /// <summary>
                                                       /// Saves the {|#0:<placeholder>current
                                                       /// customer</placeholder>|} now
                                                       /// </summary>
                                                       public class C
                                                       {
                                                           /// <summary>
                                                           /// Runs {|#1:<placeholder/>|} quickly
                                                           /// </summary>
                                                           public void Run()
                                                           {
                                                           }

                                                           /// <summary>
                                                           /// Handles {|#2:<placeholder>a & b</placeholder>|}
                                                           /// </summary>
                                                           public void Stop()
                                                           {
                                                           }
                                                       }
                                                       """);
        var fixedSource = NormalizeToCarriageReturnLineFeed("""
                                                            /// <summary>
                                                            /// Saves the current
                                                            /// customer now
                                                            /// </summary>
                                                            public class C
                                                            {
                                                                /// <summary>
                                                                /// Runs  quickly
                                                                /// </summary>
                                                                public void Run()
                                                                {
                                                                }

                                                                /// <summary>
                                                                /// Handles a & b
                                                                /// </summary>
                                                                public void Stop()
                                                                {
                                                                }
                                                            }
                                                            """);

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the fix keeps the CRLF line break inside the content of a placeholder in a CRLF document, applied
    /// to that placeholder's diagnostic alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixKeepsCarriageReturnLineFeedInsideContent()
    {
        var source = "/// <summary>\r\n/// Saves the <placeholder>current\r\n/// customer</placeholder> now\r\n/// </summary>\r\npublic class C\r\n{\r\n}\r\n";
        var expected = "/// <summary>\r\n/// Saves the current\r\n/// customer now\r\n/// </summary>\r\npublic class C\r\n{\r\n}\r\n";

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a placeholder element in the documentation comment of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifyPlaceholderElementOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                /// <summary>
                                /// Customer {|#0:<placeholder>x</placeholder>|}.
                                /// </summary>
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a placeholder element in the documentation comment of a class with a primary constructor is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifyPlaceholderElementOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                /// <summary>
                                /// Service {|#0:<placeholder>x</placeholder>|}.
                                /// </summary>
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a placeholder element in a delimited documentation comment of a positional record struct is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-001")]
    [Requirement("RH8204-002")]
    public async Task VerifyPlaceholderElementInDelimitedCommentOfPositionalRecordStructIsReportedOnce()
    {
        const string testData = """
                                /** <summary>Point {|#0:<placeholder>x</placeholder>|}.</summary> */
                                public record struct P(int A);
                                """;

        await Verify(testData, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: the element is reported in another letter case, with a prefix, and in an XML
    /// namespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8204-001")]
    public async Task VerifySpecificationExampleEveryFormOfTheTagNameIsReported(string endOfLine)
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <summary>Saves the {|RH8204:<PlaceHolder>customer</PlaceHolder>|}</summary>
                                  public void Save()
                                  {
                                  }

                                  /// <summary>Loads the {|RH8204:<x:placeholder xmlns:x="urn:x">customer</x:placeholder>|}</summary>
                                  public void Load()
                                  {
                                  }

                                  /// <summary>Opens the {|RH8204:<placeholder xmlns="urn:x">customer</placeholder>|}</summary>
                                  /// <remarks xmlns="urn:x">{|RH8204:<placeholder>Text</placeholder>|}</remarks>
                                  public void Open()
                                  {
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an element in front of an ordinary comment that a later documentation comment
    /// follows, and one in a method body, are not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8204-001")]
    public async Task VerifySpecificationExampleElementsOfCommentsThatDocumentNothingAreNotReported(string endOfLine)
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <summary>Runs <placeholder>now</placeholder></summary>
                                  // Ordinary comment
                                  /// <remarks>Slow</remarks>
                                  public void Run()
                                  {
                                      /// Later: <placeholder>text</placeholder>
                                      var a = 0;
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that an element is not reported in a comment in front of a namespace, an accessor, a local function, or a
    /// parameter, behind an attribute list, among the modifiers, and behind the last member
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8204-001")]
    public async Task VerifyElementsOfMisplacedCommentsAreNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              /// <placeholder>Namespace</placeholder>
                              namespace N
                              {
                                  /// <summary>{|RH8204:<placeholder>C</placeholder>|}</summary>
                                  public class C
                                  {
                                      /// <summary>Size</summary>
                                      public int Size
                                      {
                                          /// <placeholder>Accessor</placeholder>
                                          get
                                          {
                                              /// <placeholder>Local function</placeholder>
                                              int Local() => 0;

                                              /** <placeholder>Statement</placeholder> */
                                              return Local();
                                          }
                                      }

                                      [Obsolete]
                                      /// <placeholder>Attribute list</placeholder>
                                      public void Run(
                                          /// <placeholder>Parameter</placeholder>
                                          int a)
                                      {
                                      }

                                      public
                                      /// <placeholder>Modifier</placeholder>
                                      static void Stop()
                                      {
                                      }

                                      /// <placeholder>End</placeholder>
                                  }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the element is reported and no code fix is offered for a slash that would meet
    /// the slashes of a <c>///</c> comment, on its first line, behind an empty element, and on a later line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-004")]
    public async Task VerifySpecificationExampleNoCodeFixForSlashInLineOfSingleLineComment()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  ///{|RH8204:<placeholder>/ text</placeholder>|}

                                  /// <remarks>Slow</remarks>
                                  void Run()
                                  {
                                  }

                                  /// <summary>Stops</summary>
                                  ///{|RH8204:<placeholder/>|}/ text
                                  /// <remarks>Slow</remarks>
                                  void Stop()
                                  {
                                  }

                                  /// <summary>Loads</summary>
                                  /// <remarks>{|RH8204:<placeholder>Slow
                                  ///</placeholder>|}/ text</remarks>
                                  void Load()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: the element is reported and no code fix is offered for characters that would
    /// meet the opener of a <c>/** */</c> comment or write a comment end into it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-004")]
    public async Task VerifySpecificationExampleNoCodeFixInDelimitedComment()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  /**{|RH8204:<placeholder></placeholder>|}*/

                                  /// <remarks>Slow</remarks>
                                  void Run()
                                  {
                                  }

                                  /**{|RH8204:<placeholder>* text</placeholder>|} <summary>Stops</summary> */
                                  void Stop()
                                  {
                                  }

                                  /**
                                   *{|RH8204:<placeholder>/ text</placeholder>|}
                                   * <summary>Loads</summary>
                                   */
                                  void Load()
                                  {
                                  }

                                  /** <summary>Saves a{|RH8204:<placeholder>*</placeholder>|}/ b</summary> */
                                  void Save()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: the element is reported and no code fix is offered for pairs that would be
    /// harmless
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-004")]
    public async Task VerifySpecificationExampleNoCodeFixForPairsThatWouldBeHarmless()
    {
        const string source = """
                              class C
                              {
                                  ///{|RH8204:<placeholder>* text</placeholder>|}
                                  void Run()
                                  {
                                  }

                                  /// a*{|RH8204:<placeholder>/ b</placeholder>|}
                                  void Stop()
                                  {
                                  }

                                  /** a{|RH8204:<placeholder>*</placeholder>|}*/
                                  void Load()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered when a slash or an asterisk stands on one side of a removed
    /// tag alone
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8204-004")]
    public async Task VerifySpecificationExampleCodeFixForSlashOrAsteriskOnOneSideOfTagAlone(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// {|RH8204:<placeholder>/ text</placeholder>|}
                                  void Run()
                                  {
                                  }

                                  /** {|RH8204:<placeholder></placeholder>|}*/
                                  void Stop()
                                  {
                                  }

                                  ///{|RH8204:<placeholder>text</placeholder>|}/ more
                                  void Load()
                                  {
                                  }

                                  /** a*{|RH8204:<placeholder> </placeholder>|}/ b */
                                  void Save()
                                  {
                                  }

                                  ///{|RH8204:<placeholder>
                                  /// text</placeholder>|}
                                  void Open()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// / text
                                       void Run()
                                       {
                                       }

                                       /** */
                                       void Stop()
                                       {
                                       }

                                       ///text/ more
                                       void Load()
                                       {
                                       }

                                       /** a* / b */
                                       void Save()
                                       {
                                       }

                                       ///
                                       /// text
                                       void Open()
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for any pair of a slash or an asterisk in front of the start tag and one at the
    /// start of the content
    /// </summary>
    /// <param name="front">Character in front of the removed tag</param>
    /// <param name="behind">Character behind the removed tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/", "/")]
    [DataRow("/", "*")]
    [DataRow("*", "/")]
    [DataRow("*", "*")]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixWhenStartTagKeepsSlashOrAsteriskApart(string front, string behind)
    {
        await VerifyNoCodeFixForElementIn($$"""/// <summary>a{{front}}{|RH8204:<placeholder>{{behind}} b</placeholder>|}</summary>""");
    }

    /// <summary>
    /// Verifies that no code fix is offered for any pair of a slash or an asterisk at the end of the content and one behind
    /// the end tag
    /// </summary>
    /// <param name="front">Character in front of the removed tag</param>
    /// <param name="behind">Character behind the removed tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/", "/")]
    [DataRow("/", "*")]
    [DataRow("*", "/")]
    [DataRow("*", "*")]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixWhenEndTagKeepsSlashOrAsteriskApart(string front, string behind)
    {
        await VerifyNoCodeFixForElementIn($$"""/// <summary>{|RH8204:<placeholder>a {{front}}</placeholder>|}{{behind}} b</summary>""");
    }

    /// <summary>
    /// Verifies that no code fix is offered for any pair of a slash or an asterisk in front of an empty element and one
    /// behind it
    /// </summary>
    /// <param name="front">Character in front of the removed tag</param>
    /// <param name="behind">Character behind the removed tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/", "/")]
    [DataRow("/", "*")]
    [DataRow("*", "/")]
    [DataRow("*", "*")]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixWhenEmptyElementKeepsSlashOrAsteriskApart(string front, string behind)
    {
        await VerifyNoCodeFixForElementIn($$"""/// <summary>a{{front}}{|RH8204:<placeholder/>|}{{behind}} b</summary>""");
    }

    /// <summary>
    /// Verifies that no code fix is offered for any pair of a slash or an asterisk in front of an element without content
    /// and one behind it
    /// </summary>
    /// <param name="front">Character in front of the removed tag</param>
    /// <param name="behind">Character behind the removed tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/", "/")]
    [DataRow("/", "*")]
    [DataRow("*", "/")]
    [DataRow("*", "*")]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixWhenElementWithoutContentKeepsSlashOrAsteriskApart(string front, string behind)
    {
        await VerifyNoCodeFixForElementIn($$"""/// <summary>a{{front}}{|RH8204:<placeholder></placeholder>|}{{behind}} b</summary>""");
    }

    /// <summary>
    /// Verifies that no code fix is offered when the tag that keeps the characters apart spans two lines, or is written with
    /// a prefix and in another letter case
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("///{|RH8204:<placeholder></placeholder\n    /// >|}/ text")]
    [DataRow("///{|RH8204:<placeholder\n    /// a=\"b\">/ text</placeholder>|}")]
    [DataRow("/**{|RH8204:<placeholder\n     * a=\"b\">* text</placeholder>|} */")]
    [DataRow("///{|RH8204:<x:PlaceHolder xmlns:x=\"u\">/ text</x:PlaceHolder>|}")]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixForWrappedOrPrefixedTagThatKeepsCharactersApart(string comment)
    {
        await VerifyNoCodeFixForElementIn(comment);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the comment shares its line with code, behind the opening brace of the type
    /// or in front of the method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8204-004")]
    public async Task VerifyNoCodeFixInCommentThatSharesItsLineWithCode()
    {
        const string source = """
                              class C
                              { ///{|RH8204:<placeholder>/ text</placeholder>|}
                                  void Run()
                                  {
                                  }

                                  /**{|RH8204:<placeholder>* text</placeholder>|}*/ void Stop()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that the fix is offered when a slash or an asterisk stands on one side of a removed start tag alone,
    /// for each side of the tag
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// a/{|RH8204:<placeholder>b</placeholder>|} c", "/// a/b c")]
    [DataRow("/// a*{|RH8204:<placeholder> b</placeholder>|} c", "/// a* b c")]
    [DataRow("/// a{|RH8204:<placeholder>/ b</placeholder>|} c", "/// a/ b c")]
    [DataRow("/// a{|RH8204:<placeholder>*</placeholder>|}b", "/// a*b")]
    [DataRow("///\t{|RH8204:<placeholder>/ text</placeholder>|}", "///\t/ text")]
    [Requirement("RH8204-004")]
    public async Task VerifyCodeFixForSlashOrAsteriskOnOneSideOfStartTagAlone(string comment, string fixedComment)
    {
        await VerifyCodeFixForElementIn(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that the fix is offered when a slash or an asterisk stands on one side of a removed end tag alone, for
    /// each side of the tag
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// {|RH8204:<placeholder>a /</placeholder>|} b", "/// a / b")]
    [DataRow("/// {|RH8204:<placeholder>a *</placeholder>|}b", "/// a *b")]
    [DataRow("/// Reads {|RH8204:<placeholder>text</placeholder>|} / writes", "/// Reads text / writes")]
    [DataRow("/// {|RH8204:<placeholder>a</placeholder>|}* b", "/// a* b")]
    [Requirement("RH8204-004")]
    public async Task VerifyCodeFixForSlashOrAsteriskOnOneSideOfEndTagAlone(string comment, string fixedComment)
    {
        await VerifyCodeFixForElementIn(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that the fix is offered when a slash or an asterisk stands on one side of a removed element without
    /// content alone, for each side of the element
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// a/{|RH8204:<placeholder/>|}b", "/// a/b")]
    [DataRow("/// a{|RH8204:<placeholder/>|}* b", "/// a* b")]
    [DataRow("/// a*{|RH8204:<placeholder></placeholder>|} / b", "/// a* / b")]
    [DataRow("/// a {|RH8204:<placeholder></placeholder>|}/ b", "/// a / b")]
    [Requirement("RH8204-004")]
    public async Task VerifyCodeFixForSlashOrAsteriskOnOneSideOfElementWithoutContentAlone(string comment, string fixedComment)
    {
        await VerifyCodeFixForElementIn(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that the fix is offered when slashes or asterisks stand around the tags but would not meet: other text, a line
    /// break, a nested element, or a character reference stands between them
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// a/{|RH8204:<placeholder>b/</placeholder>|} c", "/// a/b/ c")]
    [DataRow("/// {|RH8204:<placeholder>* a</placeholder>|}* b", "/// * a* b")]
    [DataRow("/// a/{|RH8204:<placeholder>b</placeholder>|}/ c", "/// a/b/ c")]
    [DataRow("///{|RH8204:<placeholder>\n    ///x</placeholder>|}/ text", "///\n    ///x/ text")]
    [DataRow("///{|RH8204:<placeholder>&#47; text</placeholder>|}", "///&#47; text")]
    [DataRow("///{|RH8204:<placeholder><c/></placeholder>|}/ text", "///<c/>/ text")]
    [Requirement("RH8204-004")]
    public async Task VerifyCodeFixForSlashesOrAsterisksThatWouldNotMeet(string comment, string fixedComment)
    {
        await VerifyCodeFixForElementIn(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that Fix All, like the single fixes one after another, stops at an element whose tags keep a slash or an
    /// asterisk apart only once the fix of an adjacent or enclosing element has run, and that this element has no fix then
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix, with the element that stays reported marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("///{|RH8204:<placeholder/>|}{|RH8204:<placeholder/>|}/ text", "///{|RH8204:<placeholder/>|}/ text")]
    [DataRow("///{|RH8204:<placeholder>{|RH8204:<placeholder>/ x</placeholder>|}</placeholder>|}", "///{|RH8204:<placeholder>/ x</placeholder>|}")]
    [DataRow("/** a{|RH8204:<placeholder>*{|RH8204:<placeholder>/ x</placeholder>|}</placeholder>|} */", "/** a*{|RH8204:<placeholder>/ x</placeholder>|} */")]
    [DataRow("/** a{|RH8204:<placeholder>*</placeholder>|}{|RH8204:<placeholder>/</placeholder>|} */", "/** a*{|RH8204:<placeholder>/</placeholder>|} */")]
    [Requirement("RH8204-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllStopsAtElementThatKeepsCharactersApartAfterEarlierFix(string comment, string fixedComment)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyEachFixAllApplicationWithEndOfLine([source, fixedSource], endOfLine);
        }

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that Fix All replaces the elements next to one whose fix is withheld and leaves that one reported and
    /// unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8204-004")]
    public async Task VerifyFixAllLeavesElementThatKeepsCharactersApartUnchanged(string endOfLine)
    {
        var source = CreateMethodWithComment("/// {|RH8204:<placeholder>a</placeholder>|} b/{|RH8204:<placeholder>/ c</placeholder>|} {|RH8204:<placeholder>d</placeholder>|}");
        var fixedSource = CreateMethodWithComment("/// a b/{|RH8204:<placeholder>/ c</placeholder>|} d");

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that no code fix is offered for an empty placeholder element whose closing <c>/></c> is not written, so
    /// the text behind the tag is not removed with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoCodeFixForEmptyElementWithoutClosingToken()
    {
        await VerifyNoCodeFixForElementIn("/// <summary>\n    /// Reads {|RH8204:<placeholder / the file\n    /// and the folder|}\n    /// </summary>");
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when the closing <c>/></c> of the tag is not written,
    /// with and without text behind the tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleWithholdsFixWhenClosingTokenIsNotWritten()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Reads {|RH8204:<placeholder / the file
                                  /// and the folder|}
                                  /// </summary>
                                  void Read()
                                  {
                                  }

                                  /// <summary>Loads {|RH8204:<placeholder the file|}</placeholder></summary>
                                  void Load()
                                  {
                                  }

                                  /// <summary>Saves {|RH8204:<placeholder /|}</summary>
                                  void Save()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when the parser closes the tag at a later <c>></c> or
    /// <c>/></c> of the text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleWithholdsFixWhenTagIsClosedByLaterGreaterThanSign()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                                  /// Reads {|RH8204:<placeholder>a</placeholder the file
                                  /// where a >|} b
                                  /// </summary>
                                  void Read()
                                  {
                                  }

                                  /// <summary>
                                  /// Loads {|RH8204:<placeholder / the file
                                  /// where a > b</placeholder>|} again
                                  /// </summary>
                                  void Load()
                                  {
                                  }

                                  /// <summary>
                                  /// Saves {|RH8204:<placeholder / the file
                                  /// and the folder/>|} again
                                  /// </summary>
                                  void Save()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when the quote of an attribute value is not closed, so
    /// the element runs to the end of the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleWithholdsFixWhenAttributeQuoteIsNotClosed()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>
                                  /// {|RH8204:<placeholder id="1 the file
                                  /// <remarks>Text</remarks>
                              |}    void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the specification example: an attribute value without quotes withholds the fix, and a quoted one, also
    /// with angle brackets in it, does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleWithholdsFixForAttributeValueWithoutQuotesAlone()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Reads {|RH8204:<placeholder id=1/>|} the file</summary>
                                  void Read()
                                  {
                                  }

                                  /// <summary>Loads {|RH8204:<placeholder id="1"/>|} the file</summary>
                                  void Load()
                                  {
                                  }

                                  /// <summary>Saves {|RH8204:<placeholder id="a<b>c">the</placeholder>|} file</summary>
                                  void Save()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Reads {|RH8204:<placeholder id=1/>|} the file</summary>
                                       void Read()
                                       {
                                       }

                                       /// <summary>Loads  the file</summary>
                                       void Load()
                                       {
                                       }

                                       /// <summary>Saves the file</summary>
                                       void Save()
                                       {
                                       }
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         static test =>
                                {
                                    // The diagnostics whose fix is withheld stay and are marked in the expected source
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                });
        }

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: an element with complete tags is fixed, also on two lines, and next to or
    /// around an element with a repaired tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifySpecificationExampleFixesCompleteTagsBesideAndAroundRepairedOnes()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Reads {|RH8204:<placeholder/>|} the file</summary>
                                  void Read()
                                  {
                                  }

                                  /// <summary>
                                  /// Loads {|RH8204:<placeholder
                                  /// />|} the file
                                  /// </summary>
                                  void Load()
                                  {
                                  }

                                  /// <summary>Saves {|RH8204:<placeholder>the</placeholder>|} file</summary>
                                  /// <remarks>Slow {|RH8204:<placeholder / text|}</remarks>
                                  void Save()
                                  {
                                  }

                                  /// <summary>Opens {|RH8204:<placeholder>a <c / the file</placeholder>|} again</summary>
                                  void Open()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Reads  the file</summary>
                                       void Read()
                                       {
                                       }

                                       /// <summary>
                                       /// Loads  the file
                                       /// </summary>
                                       void Load()
                                       {
                                       }

                                       /// <summary>Saves the file</summary>
                                       /// <remarks>Slow {|RH8204:<placeholder / text|}</remarks>
                                       void Save()
                                       {
                                       }

                                       /// <summary>Opens a <c / the file again</summary>
                                       void Open()
                                       {
                                       }
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         static test =>
                                {
                                    // The diagnostics whose fix is withheld stay and are marked in the expected source
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                });
        }

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that no code fix is offered for further start tags and empty tags whose closing <c>/></c> or <c>></c>
    /// is not written: with attributes, in front of a reference, at the end of the comment, and in a delimited comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder / a &amp; b|}</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder / <!-- c --> the file</summary>|}")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder / <![CDATA[x]]> the file</summary>|}")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder x=\"1\" the file|}</summary>")]
    [DataRow("/// <summary>{|RH8204:<placeholder|}</summary>")]
    [DataRow("/// {|RH8204:<placeholder / the file|}")]
    [DataRow("/// <summary>Reads</summary>\n    /// {|RH8204:<placeholder|}")]
    [DataRow("/** <summary>Reads</summary> {|RH8204:<placeholder / the file|} */")]
    [DataRow("/// <summary>\n    /// Reads {|RH8204:<placeholder id='1 the file\n    /// it's fine|}</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder cref=\"List|}<int>\"/> z</summary>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixWhenClosingTokenOfStartTagIsMissing(string comment)
    {
        await VerifyNoCodeFixForElementIn(comment);
    }

    /// <summary>
    /// Verifies that no code fix is offered for an element whose end tag lacks the closing <c>></c>: in front of
    /// another tag, in front of text, and in a delimited comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>{|RH8204:<placeholder>text</placeholder|}</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>text</placeholder the file|}</summary>")]
    [DataRow("/**\n     * <summary>\n     * Reads {|RH8204:<placeholder>text</placeholder the file\n     * and the folder|}\n     * </summary>\n     */")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixWhenClosingTokenOfEndTagIsMissing(string comment)
    {
        await VerifyNoCodeFixForElementIn(comment);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the closing token of each tag is written but the parser had to supply
    /// another token or to skip text in one of them, whether or not the fix would take text along
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder / the file -> folder</placeholder>|} end</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=\"1>the file <placeholder id=\"2\">a</placeholder>|} end</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder the file/>|} end</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>a</placeholder the file>|} end</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=1>the</placeholder>|} file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder cref=\"\"/>|} z</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder cref=\"foo bar\"/>|} z</summary>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixWhenTagWithWrittenClosingTokenIsRepaired(string comment)
    {
        await VerifyNoCodeFixForElementIn(comment);
    }

    /// <summary>
    /// Verifies that the fix is offered when the parser reads the tags of the element without a repair: with white space
    /// or a line break in front of the closing <c>></c>, and with quoted attribute values of every kind
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>a</placeholder\n    /// >|} the file</summary>", "/// <summary>Reads a the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>a</placeholder >|} the file</summary>", "/// <summary>Reads a the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder x='1'\n    /// y=\"a > b\">a</placeholder>|} the file</summary>", "/// <summary>Reads a the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder name=\"x\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder name=\"\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder cref=\"C\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder cref=\"System.Collections.Generic.List{int}\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder x=\"a &amp; &lt;\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=\"a<b\"/>|} the file</summary>", "/// <summary>Reads  the file</summary>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyCodeFixForTagsReadWithoutRepair(string comment, string fixedComment)
    {
        await VerifyCodeFixForElementIn(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that the fixes, one after another and as Fix All, replace the elements with complete tags next to,
    /// around, and behind one whose tag is not closed, and leave that one and its text in place
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fixes, with every element that stays reported marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>one</placeholder>|} and {|RH8204:<placeholder / the file|} {|RH8204:<placeholder/>|} end</summary>", "/// <summary>Reads one and {|RH8204:<placeholder / the file  end|}</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder>a {|RH8204:<placeholder / the file|}</placeholder>|} end</summary>", "/// <summary>Reads a {|RH8204:<placeholder / the file end|}</summary>")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder / the|} {|RH8204:<placeholder>file</placeholder>|} end</summary>", "/// <summary>Reads {|RH8204:<placeholder / the file end|}</summary>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyFixAllLeavesElementWithRepairedTagUnchanged(string comment, string fixedComment)
    {
        await VerifyFixesKeepMarkedElements(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the quote of an attribute value is not closed and the parser reads the
    /// written closing token as attribute text, so a later quote ends the value and the element runs to the end of the
    /// comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element, with its last line break</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=\"1/> the file <see cref=\"C\"/> and more</summary>\n|}")]
    [DataRow("/// <summary>\n    /// Reads {|RH8204:<placeholder id=\"1/> the file\n    /// <see cref=\"C\"/> and more\n    /// </summary>\n|}")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=\"1/> the \"big\"/> file end</summary>\n|}")]
    [DataRow("/// <summary>Reads {|RH8204:<placeholder id=\"1>the \"big\" and \"small\">file</placeholder> end</summary>\n|}")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixWhenAttributeQuoteIsClosedByLaterQuote(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($$"""
                                                                   class C
                                                                   {
                                                                       {{comment}}    void Run()
                                                                       {
                                                                       }
                                                                   }
                                                                   """);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a start tag without an end tag that is the last thing in a delimited comment,
    /// so that the tag stands directly in front of the end of the comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>S</summary>{|RH8204:<placeholder>|}*/")]
    [DataRow("/** {|RH8204:<placeholder>|}*/")]
    [DataRow("/** <remarks>{|RH8204:<placeholder>|}*/")]
    [DataRow("/**\n     * <summary>S</summary>\n     * {|RH8204:<placeholder\n     * id=\"1\">|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8204:<placeholder>{|RH8204:<placeholder>|}|}*/")]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForStartTagDirectlyInFrontOfCommentEnd(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment(comment));
    }

    /// <summary>
    /// Verifies that no code fix is offered for an element without an end tag when only white space stands between its start
    /// tag and the end of the delimited comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>S</summary>{|RH8204:<placeholder> |}*/")]
    [DataRow("/**\n     * <summary>S</summary>\n     * {|RH8204:<placeholder>\n|}     */")]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForStartTagWithWhiteSpaceInFrontOfCommentEnd(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment(comment));
    }

    /// <summary>
    /// Verifies that the fix is offered for an empty element that stands directly in front of the end of a delimited comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyCodeFixForEmptyElementDirectlyInFrontOfCommentEnd()
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(CreateMethodWithComment("/** <summary>S</summary>{|RH8204:<placeholder/>|}*/"),
                                             CreateMethodWithComment("/** <summary>S</summary>*/"),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the fixes, one after another and as Fix All, correct the closed elements in front of and inside an element
    /// without an end tag, and leave its start tag in place when it ends up directly in front of the end of the comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fixes, with every element that stays reported marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>S</summary> {|RH8204:<placeholder>A</placeholder>|}{|RH8204:<placeholder>|}*/", "/** <summary>S</summary> A{|RH8204:<placeholder>|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8204:<placeholder>{|RH8204:<placeholder/>|}|}*/", "/** <summary>S</summary>{|RH8204:<placeholder>|}*/")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyFixAllLeavesStartTagDirectlyInFrontOfCommentEnd(string comment, string fixedComment)
    {
        await VerifyFixesKeepMarkedElements(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a tag whose closing token is not written when it stands directly in front of
    /// the end of a delimited comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8204-003")]
    public async Task VerifyNoCodeFixForTagWithoutClosingTokenDirectlyInFrontOfCommentEnd()
    {
        await VerifyNoCodeFixForElementIn("/** <summary>S</summary>{|RH8204:<placeholder|}*/");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix replaces a placeholder with the given content and keeps the content character for
    /// character
    /// </summary>
    /// <param name="content">Content of the placeholder, as written in the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPlaceholderContentIsKept(string content)
    {
        var source = $$"""
                       /// <summary>
                       /// Saves {|#0:<placeholder>{{content}}</placeholder>|} now
                       /// </summary>
                       public class C
                       {
                       }
                       """;
        var fixedSource = $$"""
                            /// <summary>
                            /// Saves {{content}} now
                            /// </summary>
                            public class C
                            {
                            }
                            """;

        await Verify(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Creates a class whose only method has the given documentation comment
    /// </summary>
    /// <param name="comment">Documentation comment, its later lines indented as written</param>
    /// <returns>The source text</returns>
    private static string CreateMethodWithComment(string comment)
    {
        return $$"""
                 class C
                 {
                     {{comment}}
                     void Run()
                     {
                     }
                 }
                 """;
    }

    /// <summary>
    /// Verifies that the element marked in the documentation comment of a method is reported and that no code fix is
    /// offered for it, under LF and CRLF
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixForElementIn(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment(comment));
    }

    /// <summary>
    /// Verifies that the element marked in the documentation comment of a method is reported and that the fix gives
    /// exactly the expected comment, under LF and CRLF
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixForElementIn(string comment, string fixedComment)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(CreateMethodWithComment(comment), CreateMethodWithComment(fixedComment), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the fixes, one after another and as Fix All, give the expected documentation comment, and that no code
    /// fix is offered for the elements that stay marked in it, under LF and CRLF
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked elements</param>
    /// <param name="fixedComment">Documentation comment after the fixes, with every element that stays reported marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixesKeepMarkedElements(string comment, string fixedComment)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         static test =>
                                {
                                    // The diagnostics whose fix is withheld stay and are marked in the expected source
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                });
        }

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>This method {|#0:<placeholder>does work</placeholder>|} and {|#1:<placeholder>returns nothing</placeholder>|}.</summary>
                              internal class TestClass
                              {
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>This method does work and returns nothing.</summary>
                                   internal class TestClass
                                   {
                                   }
                                   """;

        // Two placeholders on the same summary line produce disjoint text edits, so the batch fixer can apply
        // both without either shifting the other's span
        return new FixAllScenario(source, fixedSource, Diagnostics(RH8204DoNotUsePlaceholderElementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}