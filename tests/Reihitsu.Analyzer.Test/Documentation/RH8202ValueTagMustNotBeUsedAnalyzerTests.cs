using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8202ValueTagMustNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH8202ValueTagMustNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH8202ValueTagMustNotBeUsedAnalyzer, RH8202ValueTagMustNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic is reported and fixed for a value tag on a property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyDiagnosticForValueTagOnProperty()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// {|#0:<value>The current value.</value>|}
                                  internal int Value { get; }
                              }
                              """;
        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps a summary tag which shares the line with the value tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsSummaryTagSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>{|#0:<value>The current value.</value>|}
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the end tag of a preceding element which shares the line with the value tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsPrecedingEndTagSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Gets the current value.
                                  /// </summary>{|#0:<value>The current value.</value>|}
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Gets the current value.
                                       /// </summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the following tag which starts on the last line of the value tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsFollowingTagSharingTheLastLine()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// {|#0:<value>
                                  /// The current value.
                                  /// </value>|}<remarks>Never negative.</remarks>
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       /// <remarks>Never negative.</remarks>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix removes every line of a multi line value tag which owns its lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesMultiLineValueTagCompletely()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// {|#0:<value>
                                  /// The current value.
                                  /// </value>|}
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the tags on both sides of the value tag on a shared line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsSurroundingTagsSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>{|#0:<value>The current value.</value>|}<remarks>Never negative.</remarks>
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary><remarks>Never negative.</remarks>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix removes the value tag from a delimited documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesValueTagFromDelimitedDocumentationComment()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /**
                                   * <summary>Gets the current value.</summary>
                                   * {|#0:<value>The current value.</value>|}
                                   */
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /**
                                        * <summary>Gets the current value.</summary>
                                        */
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no code fix is offered when the value tag has no end tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    /// <remarks>
    /// Roslyn extends the element span past the trailing line break when the end tag is missing, so the following
    /// declaration would be pulled into the documentation comment
    /// </remarks>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-004")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixWhenEndTagIsMissing()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// <value>The current value.
                                  internal int Value { get; }
                              }
                              """;

        await Verify(source,
                     source,
                     Diagnostic(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId).WithSpan(7, 9, 8, 1)
                                                                                 .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies no code fix is offered when a value tag without an end tag swallows a following tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixWhenEndTagIsMissingAndFollowingTagIsSwallowed()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <value>The current value.
                                  /// <remarks>Never negative.</remarks>
                                  internal int Value { get; }
                              }
                              """;

        await Verify(source,
                     source,
                     Diagnostic(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId).WithSpan(6, 9, 8, 1)
                                                                                 .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// {|#0:<value>The current value.</value>|}
                                  internal int Value { get; }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a value tag nested in a remarks element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyDiagnosticForValueTagNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// <remarks>
                                  /// {|#0:<value>The current value.</value>|}
                                  /// </remarks>
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       /// <remarks>
                                       /// </remarks>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a value tag nested in summary text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyDiagnosticForValueTagNestedInSummaryText()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the {|#0:<value>current</value>|} value.</summary>
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the value.</summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for a value tag which only appears inside a code sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    public async Task VerifyNoDiagnosticForValueTagInsideCodeSample()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Gets the current value.
                                  /// <code>
                                  /// <value>Sample tag inside a code block.</value>
                                  /// </code>
                                  /// </summary>
                                  internal int Value { get; }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for a value tag which only appears inside an example sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    public async Task VerifyNoDiagnosticForValueTagInsideExampleSample()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// <example>
                                  /// <value>Sample tag inside an example.</value>
                                  /// </example>
                                  internal int Value { get; }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a top level value tag is still detected when a code sample also contains one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyTopLevelValueTagIsDetectedBesideCodeSample()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Gets the current value.
                                  /// <code>
                                  /// <value>Sample tag inside a code block.</value>
                                  /// </code>
                                  /// </summary>
                                  /// {|#0:<value>The current value.</value>|}
                                  internal int Value { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Gets the current value.
                                       /// <code>
                                       /// <value>Sample tag inside a code block.</value>
                                       /// </code>
                                       /// </summary>
                                       internal int Value { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a top-level or nested value element on a property or indexer is reported on the element, while one inside a sample is neither reported nor hides a nested one after it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-002")]
    public async Task VerifySpecificationExampleReportsValueElementsOnPropertiesAndIndexers()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|#0:<value>The size</value>|}
                                  public int Size { get; }

                                  /// <summary>
                                  /// Gets the item
                                  /// </summary>
                                  /// <remarks>{|#1:<value>The item</value>|}</remarks>
                                  private int this[int index] => 0;

                                  /// <summary>
                                  /// Gets the name
                                  /// </summary>
                                  /// <example><code><value>Sample</value></code></example>
                                  public string Name => "";

                                  /// <summary>
                                  /// Gets the weight
                                  /// </summary>
                                  /// <example><code><value>Sample</value></code></example>
                                  /// <remarks>{|#2:<value>Nested</value>|}</remarks>
                                  public int Weight { get; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example: the fix removes a value element with the lines it owns, with the white space before it on a shared line, and from the remarks element that contains it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleRemovesValueElement()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|#0:<value>
                                  /// The size
                                  /// </value>|}
                                  public int Size { get; }

                                  /// <summary>Gets the count</summary> {|#1:<value>The count</value>|}
                                  public int Count { get; }

                                  /// <summary>
                                  /// Gets the item
                                  /// </summary>
                                  /// <remarks>{|#2:<value>The item</value>|}</remarks>
                                  public int this[int index] => 0;
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size
                                       /// </summary>
                                       public int Size { get; }

                                       /// <summary>Gets the count</summary>
                                       public int Count { get; }

                                       /// <summary>
                                       /// Gets the item
                                       /// </summary>
                                       /// <remarks></remarks>
                                       public int this[int index] => 0;
                                   }
                                   """;

        await Verify(source, fixedSource, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example: a value element without an end tag is reported through the line break at the end of its line, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-002")]
    [Requirement("RH8202-004")]
    public async Task VerifySpecificationExampleWithholdsFixForValueElementWithoutEndTag()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|RH8202:<value>The size
                              |}    public int Size { get; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies a value element on an indexer with a set accessor and on a private property is reported, whatever the accessibility
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-002")]
    public async Task VerifyDiagnosticForValueElementWhateverTheAccessibilityAndAccessors()
    {
        const string source = """
                              internal class C
                              {
                                  /// <summary>Gets or sets the item</summary>
                                  /// {|#0:<value>The item</value>|}
                                  public int this[int index]
                                  {
                                      get => 0;
                                      set
                                      {
                                      }
                                  }

                                  /// <summary>Gets the size</summary>
                                  /// {|#1:<value/>|}
                                  private int Size { get; set; }
                              }
                              """;

        await Verify(source, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example of the fix in a document whose line breaks are CRLF: the removed lines and the kept content leave every remaining line break as CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleRemovesValueElementInCarriageReturnLineFeedDocument()
    {
        var source = NormalizeToCarriageReturnLineFeed("""
                                                       /// <summary>
                                                       /// Service
                                                       /// </summary>
                                                       public class C
                                                       {
                                                           /// <summary>
                                                           /// Gets the size
                                                           /// </summary>
                                                           /// {|#0:<value>
                                                           /// The size
                                                           /// </value>|}
                                                           public int Size { get; }

                                                           /// <summary>Gets the count</summary> {|#1:<value>The count</value>|}
                                                           public int Count { get; }

                                                           /// <summary>
                                                           /// Gets the item
                                                           /// </summary>
                                                           /// <remarks>{|#2:<value>The item</value>|}</remarks>
                                                           public int this[int index] => 0;
                                                       }
                                                       """);

        var fixedSource = NormalizeToCarriageReturnLineFeed("""
                                                            /// <summary>
                                                            /// Service
                                                            /// </summary>
                                                            public class C
                                                            {
                                                                /// <summary>
                                                                /// Gets the size
                                                                /// </summary>
                                                                public int Size { get; }

                                                                /// <summary>Gets the count</summary>
                                                                public int Count { get; }

                                                                /// <summary>
                                                                /// Gets the item
                                                                /// </summary>
                                                                /// <remarks></remarks>
                                                                public int this[int index] => 0;
                                                            }
                                                            """);

        await Verify(source, fixedSource, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies an empty <c>value</c> element needs no end tag, so the code fix is offered and removes its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesEmptyValueElement()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|#0:<value/>|}
                                  public int Size { get; }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size
                                       /// </summary>
                                       public int Size { get; }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a <c>value</c> element without an end tag: it has no end tag of its own, so
    /// it is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForValueElementWithoutEndTagOfItsOwn()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// <value>The size
                                  public int Size { get; }
                              }
                              """;

        await Verify(source,
                     source,
                     Diagnostic(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId).WithSpan(6, 9, 7, 1)
                                                                                 .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a <c>value</c> element that the end tag of the enclosing
    /// <c>remarks</c> element closes, so that end tag is kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForValueElementClosedByEndTagOfTheEnclosingElement()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// <remarks>{|RH8202:<value>The size</remarks>|}
                                  public int Size { get; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that end-tag names are compared exactly, so no code fix is offered for a <c>value</c> element that
    /// <c>&lt;/Value&gt;</c> closes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForValueElementClosedByEndTagDifferingOnlyInCase()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|RH8202:<value>The size</Value>|}
                                  public int Size { get; }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example with several elements: each element is reported, top-level and nested,
    /// and one Fix All application removes them all and keeps the one in a code sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    public async Task VerifySpecificationExampleFixAllRemovesSeveralValueElementsInOneApplication()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size {|RH8202:<value>First</value>|}
                                  /// </summary>
                                  /// <remarks>{|RH8202:<value>Second</value>|}</remarks>
                                  /// {|RH8202:<value>Third</value>|}
                                  /// <example><code><value>Sample</value></code></example>
                                  public int Size { get; }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size
                                       /// </summary>
                                       /// <remarks></remarks>
                                       /// <example><code><value>Sample</value></code></example>
                                       public int Size { get; }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies the specification example with several elements in a document whose line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    public async Task VerifySpecificationExampleFixAllRemovesSeveralValueElementsInCarriageReturnLineFeedDocument()
    {
        var source = NormalizeToCarriageReturnLineFeed("""
                                                       /// <summary>
                                                       /// Service
                                                       /// </summary>
                                                       public class C
                                                       {
                                                           /// <summary>
                                                           /// Gets the size {|RH8202:<value>First</value>|}
                                                           /// </summary>
                                                           /// <remarks>{|RH8202:<value>Second</value>|}</remarks>
                                                           /// {|RH8202:<value>Third</value>|}
                                                           /// <example><code><value>Sample</value></code></example>
                                                           public int Size { get; }
                                                       }
                                                       """);
        var fixedSource = NormalizeToCarriageReturnLineFeed("""
                                                            /// <summary>
                                                            /// Service
                                                            /// </summary>
                                                            public class C
                                                            {
                                                                /// <summary>
                                                                /// Gets the size
                                                                /// </summary>
                                                                /// <remarks></remarks>
                                                                /// <example><code><value>Sample</value></code></example>
                                                                public int Size { get; }
                                                            }
                                                            """);

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that two top-level elements are each reported and that one Fix All application removes both
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    public async Task VerifyFixAllRemovesTwoTopLevelValueElementsInOneApplication()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// {|RH8202:<value>First</value>|}
                                  /// {|RH8202:<value>Second</value>|}
                                  public int Size { get; }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size
                                       /// </summary>
                                       public int Size { get; }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies that two elements nested in different elements are each reported when none stands at the top level, and that
    /// one Fix All application removes both
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    public async Task VerifyFixAllRemovesValueElementsNestedInDifferentElementsInOneApplication()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>S {|RH8202:<value>First</value>|}</summary>
                                  /// <remarks>{|RH8202:<value>Second</value>|}</remarks>
                                  public int Size { get; }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>S</summary>
                                       /// <remarks></remarks>
                                       public int Size { get; }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies that a top-level element and an element nested in another element that stands before it are each reported,
    /// and that one Fix All application removes both
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    public async Task VerifyFixAllRemovesNestedAndTopLevelValueElementsInOneApplication()
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size
                                  /// </summary>
                                  /// <remarks>{|RH8202:<value>Nested</value>|}</remarks>
                                  /// {|RH8202:<value>Top</value>|}
                                  public int Size { get; }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size
                                       /// </summary>
                                       /// <remarks></remarks>
                                       public int Size { get; }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies the specification example: a value element is reported on declarations of further kinds and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("RH8202-002")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsValueElementsOnFurtherDeclarations()
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              /// {|#0:<value>Contract</value>|}
                              public interface INotifier
                              {
                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  int Count { get; }
                              }

                              /// <summary>
                              /// Notifier
                              /// </summary>
                              public class Notifier : INotifier
                              {
                                  /// <summary>
                                  /// Limit
                                  /// </summary>
                                  /// {|#1:<value>Limit</value>|}
                                  private const int Limit = 1;

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// {|#2:<value>Count</value>|}
                                  int INotifier.Count => Limit;

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#3:<value>Not a property</value>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Contract
                                   /// </summary>
                                   public interface INotifier
                                   {
                                       /// <summary>
                                       /// Count
                                       /// </summary>
                                       int Count { get; }
                                   }

                                   /// <summary>
                                   /// Notifier
                                   /// </summary>
                                   public class Notifier : INotifier
                                   {
                                       /// <summary>
                                       /// Limit
                                       /// </summary>
                                       private const int Limit = 1;

                                       /// <summary>
                                       /// Count
                                       /// </summary>
                                       int INotifier.Count => Limit;

                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the shared specification example: a value element is reported on types, members, enum members, and explicit interface implementations alike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsElementsOnEveryDocumentableDeclaration()
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Contract
                              /// </summary>
                              /// <param>Unnamed</param>
                              /// {|#0:<value>Contract</value>|}
                              public interface IContract
                              {
                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// <param name="count">Count</param>
                                  /// <typeparam>Unnamed</typeparam>
                                  int Count { get; }
                              }

                              /// <summary>
                              /// Color
                              /// </summary>
                              /// <param name="shade">Shade</param>
                              public enum Color
                              {
                                  /// <summary>
                                  /// Red
                                  /// </summary>
                                  /// <param name="shade">Shade</param>
                                  /// <param>Unnamed</param>
                                  /// <typeparam name="T">Type</typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// {|#1:<value>Red</value>|}
                                  Red
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public class Service : IContract
                              {
                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// <typeparam name="T">Type</typeparam>
                                  private int _size;

                                  /// <summary>
                                  /// Creates the service
                                  /// </summary>
                                  /// <typeparam>Unnamed</typeparam>
                                  public Service()
                                  {
                                      _size = 1;
                                  }

                                  /// <summary>
                                  /// Releases the service
                                  /// </summary>
                                  /// <param>Unnamed</param>
                                  ~Service()
                                  {
                                  }

                                  /// <summary>
                                  /// Changed
                                  /// </summary>
                                  /// <param name="handler">Handler</param>
                                  public event EventHandler Changed;

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  /// {|#2:<value>Count</value>|}
                                  int IContract.Count => _size;

                                  /// <summary>
                                  /// Raises the event
                                  /// </summary>
                                  public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
                              }
                              """;

        await Verify(source, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the shared specification example: a value element that does not belong there is reported on an extension block and removed by the code fix, and correct elements are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleReportsElementsOnExtensionBlocks()
    {
        const string source = """
                              using System.Collections.Generic;

                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// <summary>
                                  /// Lists
                                  /// </summary>
                                  /// <typeparam name="TItem">Element</typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// <param name="list">List</param>
                                  /// <param>Unnamed</param>
                                  /// {|#0:<value>Lists</value>|}
                                  extension<T>(List<T> values)
                                  {
                                  }

                                  /// <summary>
                                  /// Sets
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="values">Values</param>
                                  extension<T>(HashSet<T> values)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System.Collections.Generic;

                                   /// <summary>
                                   /// Extensions
                                   /// </summary>
                                   public static class Extensions
                                   {
                                       /// <summary>
                                       /// Lists
                                       /// </summary>
                                       /// <typeparam name="TItem">Element</typeparam>
                                       /// <typeparam>Unnamed</typeparam>
                                       /// <param name="list">List</param>
                                       /// <param>Unnamed</param>
                                       extension<T>(List<T> values)
                                       {
                                       }

                                       /// <summary>
                                       /// Sets
                                       /// </summary>
                                       /// <typeparam name="T">Element</typeparam>
                                       /// <param name="values">Values</param>
                                       extension<T>(HashSet<T> values)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the shared specification example: documentation comments on a namespace, an accessor, a parameter, and a local function are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleIgnoresCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <param name="a">On a namespace</param>
                              /// <value>On a namespace</value>
                              namespace N
                              {
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <param name="b">On an accessor</param>
                                          /// <value>On an accessor</value>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <typeparam name="T">On a parameter</typeparam>
                                          int a)
                                      {
                                          /// <param>On a local function</param>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a value element is reported on a class, but not in front of a namespace, an accessor, a parameter, or a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyValueElementIsNotReportedInCommentsWithoutDocumentationEntry()
    {
        const string source = """
                              /// <value>Value</value>
                              namespace N
                              {
                                  /// {|#0:<value>Value</value>|}
                                  public class C
                                  {
                                      public int Size
                                      {
                                          /// <value>Value</value>
                                          get => 0;
                                      }

                                      public void Run(
                                          /// <value>Value</value>
                                          int a)
                                      {
                                          /// <value>Value</value>
                                          void Local()
                                          {
                                          }

                                          Local();
                                      }
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a value element is reported once on every kind of type, nested and file-local types included, and is removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnEveryKindOfType()
    {
        const string source = """
                              /// <summary>Class</summary>
                              /// {|#0:<value>Value</value>|}
                              public class PlainClass
                              {
                                  /// <summary>Nested class</summary>
                                  /// {|#1:<value>Value</value>|}
                                  private class NestedClass
                                  {
                                  }
                              }

                              /// <summary>Class with an empty parameter list</summary>
                              /// {|#2:<value>Value</value>|}
                              public class ClassWithEmptyParameterList();

                              /// <summary>File-local class</summary>
                              /// {|#3:<value>Value</value>|}
                              file class FileLocalClass
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#4:<value>Value</value>|}
                                  public void Run()
                                  {
                                  }
                              }

                              /// <summary>Struct</summary>
                              /// {|#5:<value>Value</value>|}
                              public struct PlainStruct
                              {
                              }

                              /// <summary>Interface</summary>
                              /// {|#6:<value>Value</value>|}
                              public interface IPlainInterface
                              {
                              }

                              /// <summary>Record</summary>
                              /// {|#7:<value>Value</value>|}
                              public record PlainRecord;

                              /// <summary>Record struct</summary>
                              /// {|#8:<value>Value</value>|}
                              public record struct PlainRecordStruct;

                              /// <summary>Delegate</summary>
                              /// {|#9:<value>Value</value>|}
                              public delegate void PlainDelegate();
                              """;
        const string fixedSource = """
                                   /// <summary>Class</summary>
                                   public class PlainClass
                                   {
                                       /// <summary>Nested class</summary>
                                       private class NestedClass
                                       {
                                       }
                                   }

                                   /// <summary>Class with an empty parameter list</summary>
                                   public class ClassWithEmptyParameterList();

                                   /// <summary>File-local class</summary>
                                   file class FileLocalClass
                                   {
                                       /// <summary>Runs</summary>
                                       public void Run()
                                       {
                                       }
                                   }

                                   /// <summary>Struct</summary>
                                   public struct PlainStruct
                                   {
                                   }

                                   /// <summary>Interface</summary>
                                   public interface IPlainInterface
                                   {
                                   }

                                   /// <summary>Record</summary>
                                   public record PlainRecord;

                                   /// <summary>Record struct</summary>
                                   public record struct PlainRecordStruct;

                                   /// <summary>Delegate</summary>
                                   public delegate void PlainDelegate();
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifies a value element is reported on an enum and on each of its members and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnEveryEnumMember()
    {
        const string source = """
                              /// <summary>Enum</summary>
                              /// {|#0:<value>Value</value>|}
                              public enum PlainEnum
                              {
                                  /// <summary>Red</summary>
                                  /// {|#1:<value>Value</value>|}
                                  Red,

                                  /// <summary>Green</summary>
                                  /// {|#2:<value>Value</value>|}
                                  Green = 5,

                                  /// <summary>Blue</summary>
                                  /// {|#3:<value>Value</value>|}
                                  Blue
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>Enum</summary>
                                   public enum PlainEnum
                                   {
                                       /// <summary>Red</summary>
                                       Red,

                                       /// <summary>Green</summary>
                                       Green = 5,

                                       /// <summary>Blue</summary>
                                       Blue
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies a value element is reported once on every kind of field, constructor, destructor, and event declaration, also on a field declaration with several variables, and is removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnFieldsConstructorsAndEvents()
    {
        const string source = """
                              using System;

                              public class Service
                              {
                                  /// <summary>Limit</summary>
                                  /// {|#0:<value>Value</value>|}
                                  private const int Limit = 1;

                                  /// <summary>Fields</summary>
                                  /// {|#1:<value>Value</value>|}
                                  public static int A, B;

                                  /// <summary>Creates the static state</summary>
                                  /// {|#2:<value>Value</value>|}
                                  static Service()
                                  {
                                  }

                                  /// <summary>Creates the service</summary>
                                  /// {|#3:<value>Value</value>|}
                                  public Service()
                                  {
                                  }

                                  /// <summary>Releases the service</summary>
                                  /// {|#4:<value>Value</value>|}
                                  ~Service()
                                  {
                                  }

                                  /// <summary>Changed</summary>
                                  /// {|#5:<value>Value</value>|}
                                  public event EventHandler Changed;

                                  /// <summary>Closed</summary>
                                  /// {|#6:<value>Value</value>|}
                                  public event EventHandler Closed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  private void Raise()
                                  {
                                      Changed?.Invoke(this, EventArgs.Empty);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   public class Service
                                   {
                                       /// <summary>Limit</summary>
                                       private const int Limit = 1;

                                       /// <summary>Fields</summary>
                                       public static int A, B;

                                       /// <summary>Creates the static state</summary>
                                       static Service()
                                       {
                                       }

                                       /// <summary>Creates the service</summary>
                                       public Service()
                                       {
                                       }

                                       /// <summary>Releases the service</summary>
                                       ~Service()
                                       {
                                       }

                                       /// <summary>Changed</summary>
                                       public event EventHandler Changed;

                                       /// <summary>Closed</summary>
                                       public event EventHandler Closed
                                       {
                                           add
                                           {
                                           }
                                           remove
                                           {
                                           }
                                       }

                                       private void Raise()
                                       {
                                           Changed?.Invoke(this, EventArgs.Empty);
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies a value element is reported once on every kind of property, indexer, method, and operator declaration and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnPropertiesMethodsAndOperators()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#0:<value>Value</value>|}
                                  public int Size { get; }

                                  /// <summary>Item</summary>
                                  /// {|#1:<value>Value</value>|}
                                  public int this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#2:<value>Value</value>|}
                                  public static Service operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#3:<value>Value</value>|}
                                  public static explicit operator int(Service service) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#4:<value>Value</value>|}
                                  protected internal void Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public class Service
                                   {
                                       /// <summary>Size</summary>
                                       public int Size { get; }

                                       /// <summary>Item</summary>
                                       public int this[int index] => 0;

                                       /// <summary>Adds</summary>
                                       public static Service operator +(Service left, Service right) => left;

                                       /// <summary>Converts</summary>
                                       public static explicit operator int(Service service) => 0;

                                       /// <summary>Runs</summary>
                                       protected internal void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies a value element is reported on every kind of explicit interface implementation and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnEveryKindOfExplicitImplementation()
    {
        const string source = """
                              using System;

                              public interface IContract<T>
                                  where T : IContract<T>
                              {
                                  event EventHandler Changed;

                                  int Size { get; }

                                  int this[int index] { get; }

                                  static abstract T operator +(T left, T right);

                                  static abstract explicit operator int(T value);

                                  void Run();
                              }

                              public class Service : IContract<Service>
                              {
                                  /// <summary>Changed</summary>
                                  /// {|#0:<value>Value</value>|}
                                  event EventHandler IContract<Service>.Changed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  /// <summary>Size</summary>
                                  /// {|#1:<value>Value</value>|}
                                  int IContract<Service>.Size => 0;

                                  /// <summary>Item</summary>
                                  /// {|#2:<value>Value</value>|}
                                  int IContract<Service>.this[int index] => 0;

                                  /// <summary>Adds</summary>
                                  /// {|#3:<value>Value</value>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// <summary>Converts</summary>
                                  /// {|#4:<value>Value</value>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;

                                  /// <summary>Runs</summary>
                                  /// {|#5:<value>Value</value>|}
                                  void IContract<Service>.Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   public interface IContract<T>
                                       where T : IContract<T>
                                   {
                                       event EventHandler Changed;

                                       int Size { get; }

                                       int this[int index] { get; }

                                       static abstract T operator +(T left, T right);

                                       static abstract explicit operator int(T value);

                                       void Run();
                                   }

                                   public class Service : IContract<Service>
                                   {
                                       /// <summary>Changed</summary>
                                       event EventHandler IContract<Service>.Changed
                                       {
                                           add
                                           {
                                           }
                                           remove
                                           {
                                           }
                                       }

                                       /// <summary>Size</summary>
                                       int IContract<Service>.Size => 0;

                                       /// <summary>Item</summary>
                                       int IContract<Service>.this[int index] => 0;

                                       /// <summary>Adds</summary>
                                       static Service IContract<Service>.operator +(Service left, Service right) => left;

                                       /// <summary>Converts</summary>
                                       static explicit IContract<Service>.operator int(Service value) => 0;

                                       /// <summary>Runs</summary>
                                       void IContract<Service>.Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies a value element is reported on each part of a partial type and of partial members, and on each of two extension blocks that the compiler merges, and is removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnEachPartAndMergedExtensionBlock()
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// {|#0:<value>Value</value>|}
                              public partial class Service
                              {
                                  /// <summary>Size</summary>
                                  /// {|#1:<value>Value</value>|}
                                  public partial int Size { get; }

                                  /// <summary>Runs</summary>
                                  /// {|#2:<value>Value</value>|}
                                  public partial void Run();
                              }

                              /// <remarks>Second part</remarks>
                              /// {|#3:<value>Value</value>|}
                              public partial class Service
                              {
                                  /// <remarks>Second part</remarks>
                                  /// {|#4:<value>Value</value>|}
                                  public partial int Size => 0;

                                  /// <remarks>Second part</remarks>
                                  /// {|#5:<value>Value</value>|}
                                  public partial void Run()
                                  {
                                  }
                              }

                              public static class Extensions
                              {
                                  /// <summary>Integer values</summary>
                                  /// {|#6:<value>Value</value>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <remarks>Second block</remarks>
                                  /// {|#7:<value>Value</value>|}
                                  extension(int value)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>Service</summary>
                                   public partial class Service
                                   {
                                       /// <summary>Size</summary>
                                       public partial int Size { get; }

                                       /// <summary>Runs</summary>
                                       public partial void Run();
                                   }

                                   /// <remarks>Second part</remarks>
                                   public partial class Service
                                   {
                                       /// <remarks>Second part</remarks>
                                       public partial int Size => 0;

                                       /// <remarks>Second part</remarks>
                                       public partial void Run()
                                       {
                                       }
                                   }

                                   public static class Extensions
                                   {
                                       /// <summary>Integer values</summary>
                                       extension(int value)
                                       {
                                       }

                                       /// <remarks>Second block</remarks>
                                       extension(int value)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifies a value element is reported on each part of a partial union, also on the part without the case types, and is removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnEachPartOfPartialUnion()
    {
        const string source = """
                              /// <summary>Holder</summary>
                              /// {|#0:<value>Value</value>|}
                              public partial union Holder(int, string);

                              /// <remarks>Second part</remarks>
                              /// {|#1:<value>Value</value>|}
                              public partial union Holder;
                              """;
        const string fixedSource = """
                                   /// <summary>Holder</summary>
                                   public partial union Holder(int, string);

                                   /// <remarks>Second part</remarks>
                                   public partial union Holder;
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: the code fix removes a value element from the documentation of a method and an enum member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleRemovesValueElementOnMethodAndEnumMember()
    {
        const string source = """
                              /// <summary>
                              /// Mode
                              /// </summary>
                              public enum Mode
                              {
                                  /// <summary>
                                  /// Fast
                                  /// </summary>
                                  /// {|#0:<value>Fast</value>|}
                                  Fast
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#1:<value>Nothing</value>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Mode
                                   /// </summary>
                                   public enum Mode
                                   {
                                       /// <summary>
                                       /// Fast
                                       /// </summary>
                                       Fast
                                   }

                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: the code fix removes a value element from the documentation of a method and an enum member in a document whose line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleRemovesValueElementOnMethodAndEnumMemberInCarriageReturnLineFeedDocument()
    {
        var source = NormalizeToCarriageReturnLineFeed("""
                                                       /// <summary>
                                                       /// Mode
                                                       /// </summary>
                                                       public enum Mode
                                                       {
                                                           /// <summary>
                                                           /// Fast
                                                           /// </summary>
                                                           /// {|#0:<value>Fast</value>|}
                                                           Fast
                                                       }

                                                       /// <summary>
                                                       /// Service
                                                       /// </summary>
                                                       public class C
                                                       {
                                                           /// <summary>
                                                           /// Runs
                                                           /// </summary>
                                                           /// {|#1:<value>Nothing</value>|}
                                                           public void Run()
                                                           {
                                                           }
                                                       }
                                                       """);
        var fixedSource = NormalizeToCarriageReturnLineFeed("""
                                                            /// <summary>
                                                            /// Mode
                                                            /// </summary>
                                                            public enum Mode
                                                            {
                                                                /// <summary>
                                                                /// Fast
                                                                /// </summary>
                                                                Fast
                                                            }

                                                            /// <summary>
                                                            /// Service
                                                            /// </summary>
                                                            public class C
                                                            {
                                                                /// <summary>
                                                                /// Runs
                                                                /// </summary>
                                                                public void Run()
                                                                {
                                                                }
                                                            }
                                                            """);

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a value element on a union is reported and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDiagnosticForValueElementOnUnion()
    {
        const string source = """
                              /// <summary>Shape</summary>
                              /// {|#0:<value>Shape</value>|}
                              public union Shape(int, string);
                              """;
        const string fixedSource = """
                                   /// <summary>Shape</summary>
                                   public union Shape(int, string);
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies each top-level value element of a method and a nested one is reported, and one in a code sample is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8202-001")]
    public async Task VerifyEachValueElementOnMethodIsReportedOutsideSamples()
    {
        const string source = """
                              public class Service
                              {
                                  /// <summary>Runs</summary>
                                  /// {|#0:<value>First</value>|}
                                  /// {|#1:<value>Second</value>|}
                                  public void Run()
                                  {
                                  }

                                  /// <summary>Saves</summary>
                                  /// <remarks>{|#2:<value>Nested</value>|}</remarks>
                                  public void Save()
                                  {
                                  }

                                  /// <summary>Loads</summary>
                                  /// <example><code><value>Sample</value></code></example>
                                  public void Load()
                                  {
                                  }
                              }
                              """;

        await Verify(source, Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example with several elements for the single fix: the fix of the third element removes only
    /// that one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleSingleFixRemovesOnlyItsOwnElement(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Gets the size <value>First</value>
                                  /// </summary>
                                  /// <remarks><value>Second</value></remarks>
                                  /// <value>Third</value>
                                  /// <example><code><value>Sample</value></code></example>
                                  public int Size { get; }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Gets the size <value>First</value>
                                       /// </summary>
                                       /// <remarks><value>Second</value></remarks>
                                       /// <example><code><value>Sample</value></code></example>
                                       public int Size { get; }
                                   }
                                   """;

        Assert.AreEqual(ConvertEndOfLine(fixedSource, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(source, endOfLine),
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>Third</value>")));
    }

    /// <summary>
    /// Verifies that a nested <c>value</c> element is reported next to top-level ones and inside another <c>value</c>
    /// element, that a sample is not, and that one Fix All application removes every reported one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-002")]
    public async Task VerifySpecificationExampleReportsNestedElementsNextToTopLevelOnes(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8202:<value>First</value>|}
                                  /// {|RH8202:<value/>|}
                                  /// <remarks>{|RH8202:<value>Nested</value>|}</remarks>
                                  /// <example><code><value>Sample</value></code></example>
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// {|RH8202:<value>Outer {|RH8202:<value>Inner</value>|}</value>|}
                                  public void Stop()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       /// <remarks></remarks>
                                       /// <example><code><value>Sample</value></code></example>
                                       public void Run()
                                       {
                                       }

                                       /// <summary>
                                       /// Stops
                                       /// </summary>
                                       public void Stop()
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 4);
    }

    /// <summary>
    /// Verifies that the fix of the first, the middle, and the last of three <c>value</c> elements removes only its own element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesOnlyItsOwnOfSeveralElements(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <value>First</value>
                                  /// <value>Second</value>
                                  /// <value>Third</value>
                                  public void Run()
                                  {
                                  }
                              }
                              """;
        const string withoutFirst = """
                                    /// <summary>
                                    /// Service
                                    /// </summary>
                                    public class C
                                    {
                                        /// <summary>
                                        /// Runs
                                        /// </summary>
                                        /// <value>Second</value>
                                        /// <value>Third</value>
                                        public void Run()
                                        {
                                        }
                                    }
                                    """;
        const string withoutSecond = """
                                     /// <summary>
                                     /// Service
                                     /// </summary>
                                     public class C
                                     {
                                         /// <summary>
                                         /// Runs
                                         /// </summary>
                                         /// <value>First</value>
                                         /// <value>Third</value>
                                         public void Run()
                                         {
                                         }
                                     }
                                     """;
        const string withoutThird = """
                                    /// <summary>
                                    /// Service
                                    /// </summary>
                                    public class C
                                    {
                                        /// <summary>
                                        /// Runs
                                        /// </summary>
                                        /// <value>First</value>
                                        /// <value>Second</value>
                                        public void Run()
                                        {
                                        }
                                    }
                                    """;

        var plainSource = ConvertEndOfLine(source, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(withoutFirst, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>First</value>")));
        Assert.AreEqual(ConvertEndOfLine(withoutSecond, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>Second</value>")));
        Assert.AreEqual(ConvertEndOfLine(withoutThird, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>Third</value>")));
    }

    /// <summary>
    /// Verifies the shared example of several reported elements that share a line or lie inside each other: one Fix All
    /// application gives the result of the single fixes applied one after another
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifySpecificationExampleFixAllRemovesElementsSharingALineOrNested(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8202:<value>First</value>|} {|RH8202:<value>Second</value>|}
                                  public void Run()
                                  {
                                  }

                                  /// <summary>Stops</summary> {|RH8202:<value>First</value>|} {|RH8202:<value>Second</value>|}
                                  public void Stop()
                                  {
                                  }

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  /// {|RH8202:<value>Outer {|RH8202:<value>Inner</value>|}</value>|}
                                  public void Pause()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       public void Run()
                                       {
                                       }

                                       /// <summary>Stops</summary>
                                       public void Stop()
                                       {
                                       }

                                       /// <summary>
                                       /// Pauses
                                       /// </summary>
                                       public void Pause()
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 5);
    }

    /// <summary>
    /// Verifies the shared example of several reported elements for the single fixes: the fix of one element keeps the other
    /// one on its line and the element around it, and the fix of an outer element removes the inner one with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-003")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleSingleFixKeepsOtherElements(string endOfLine)
    {
        const string runSource = """
                                 /// <summary>
                                 /// Service
                                 /// </summary>
                                 public class C
                                 {
                                     /// <summary>
                                     /// Runs
                                     /// </summary>
                                     /// <value>First</value> <value>Second</value>
                                     public void Run()
                                     {
                                     }
                                 }
                                 """;
        const string runFixed = """
                                /// <summary>
                                /// Service
                                /// </summary>
                                public class C
                                {
                                    /// <summary>
                                    /// Runs
                                    /// </summary>
                                    /// <value>Second</value>
                                    public void Run()
                                    {
                                    }
                                }
                                """;
        const string stopSource = """
                                  /// <summary>
                                  /// Service
                                  /// </summary>
                                  public class C
                                  {
                                      /// <summary>Stops</summary> <value>First</value> <value>Second</value>
                                      public void Stop()
                                      {
                                      }
                                  }
                                  """;
        const string stopFixed = """
                                 /// <summary>
                                 /// Service
                                 /// </summary>
                                 public class C
                                 {
                                     /// <summary>Stops</summary> <value>Second</value>
                                     public void Stop()
                                     {
                                     }
                                 }
                                 """;
        const string pauseSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Pauses
                                       /// </summary>
                                       /// <value>Outer <value>Inner</value></value>
                                       public void Pause()
                                       {
                                       }
                                   }
                                   """;
        const string innerFixed = """
                                  /// <summary>
                                  /// Service
                                  /// </summary>
                                  public class C
                                  {
                                      /// <summary>
                                      /// Pauses
                                      /// </summary>
                                      /// <value>Outer</value>
                                      public void Pause()
                                      {
                                      }
                                  }
                                  """;
        const string outerFixed = """
                                  /// <summary>
                                  /// Service
                                  /// </summary>
                                  public class C
                                  {
                                      /// <summary>
                                      /// Pauses
                                      /// </summary>
                                      public void Pause()
                                      {
                                      }
                                  }
                                  """;

        Assert.AreEqual(ConvertEndOfLine(runFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(runSource, endOfLine),
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>First</value>")));
        Assert.AreEqual(ConvertEndOfLine(stopFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(stopSource, endOfLine),
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>First</value>")));
        Assert.AreEqual(ConvertEndOfLine(innerFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(pauseSource, endOfLine),
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>Inner</value>")));
        Assert.AreEqual(ConvertEndOfLine(outerFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(pauseSource, endOfLine),
                                                     RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<value>Outer <value>Inner</value></value>")));
    }

    /// <summary>
    /// Verifies, under both line endings, that one Fix All application removes every reported element of a <c>///</c>
    /// comment and gives the result of the single fixes applied one after another, whatever the elements share a line
    /// with or lie in
    /// </summary>
    /// <param name="comment">Documentation comment with markup, without its indentation</param>
    /// <param name="fixedComment">The comment once every fix is applied, empty when nothing is left</param>
    /// <param name="singleFixCount">Number of single fixes that give the same result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// {|RH8202:<value>A</value>|}{|RH8202:<value>B</value>|}", "", 2)]
    [DataRow("/// {|RH8202:<value>A</value>|} {|RH8202:<value>B</value>|}", "", 2)]
    [DataRow("/// {|RH8202:<value>A</value>|} {|RH8202:<value>B</value>|} {|RH8202:<value>C</value>|}", "", 3)]
    [DataRow("/// {|RH8202:<value>\n/// A\n/// </value>|} {|RH8202:<value>B</value>|}", "", 2)]
    [DataRow("/// Text {|RH8202:<value>A\n/// </value>|} {|RH8202:<value>B\n/// </value>|} tail", "/// Text tail", 2)]
    [DataRow("/// {|RH8202:<value>O {|RH8202:<value>I</value>|}</value>|} {|RH8202:<value>B</value>|}", "", 2)]
    [DataRow("/// {|RH8202:<value>O {|RH8202:<value>I</value>|} {|RH8202:<value>J</value>|}</value>|}", "", 1)]
    [DataRow("/// {|RH8202:<value>O {|RH8202:<value>M {|RH8202:<value>I</value>|}</value>|}</value>|}", "", 1)]
    [DataRow("/// {|RH8202:<value>\n/// O\n/// {|RH8202:<value>I</value>|}\n/// </value>|}\n/// <remarks>R</remarks>", "/// <remarks>R</remarks>", 1)]
    [DataRow("/// {|RH8202:<value>O <code><value>S</value></code> {|RH8202:<value>I</value>|}</value>|}", "", 1)]
    [Requirement("SHARED-DOC-018")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllRemovesSeveralElementsOfOneComment(string comment, string fixedComment, int singleFixCount)
    {
        await VerifyFixAllMatchesTheSingleFixes(comment, fixedComment, singleFixCount);
    }

    /// <summary>
    /// Verifies, under both line endings, that one Fix All application removes every reported element of a <c>/**
    /// */</c> comment and gives the result of the single fixes applied one after another, on one line and on several
    /// </summary>
    /// <param name="comment">Documentation comment with markup, without its indentation</param>
    /// <param name="fixedComment">The comment once every fix is applied, empty when nothing is left</param>
    /// <param name="singleFixCount">Number of single fixes that give the same result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>S</summary> {|RH8202:<value>A</value>|} {|RH8202:<value>B</value>|} */", "/** <summary>S</summary> */", 2)]
    [DataRow("/**\n * <summary>S</summary>\n * {|RH8202:<value>A</value>|}\n * {|RH8202:<value>B</value>|}\n */", "/**\n * <summary>S</summary>\n */", 2)]
    [DataRow("/** {|RH8202:<value>A</value>|}\n * {|RH8202:<value>B</value>|}\n * <summary>S</summary>\n */", "/**\n * <summary>S</summary>\n */", 2)]
    [Requirement("SHARED-DOC-018")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllRemovesSeveralElementsOfOneDelimitedComment(string comment, string fixedComment, int singleFixCount)
    {
        await VerifyFixAllMatchesTheSingleFixes(comment, fixedComment, singleFixCount);
    }

    /// <summary>
    /// Verifies the specification example: a closed <c>value</c> element inside one without an end tag is reported next to it
    /// and keeps its fix, which removes only the closed element, while no fix is offered for the other one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-004")]
    [Requirement("SHARED-DOC-017")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifySpecificationExampleFixesOnlyTheClosedElementInsideAnUnclosedOne(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8202:<value>First
                                  /// {|RH8202:<value>Second</value>|}
                              |}    public void Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       /// {|RH8202:<value>First
                                   |}    public void Run()
                                       {
                                       }
                                   }
                                   """;

        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

        await Verify(sourceWithEndOfLine,
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                // The diagnostic whose fix is withheld stays and is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(sourceWithEndOfLine),
                                                   RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                   static root => GetUnclosedElementLocation(root, "<value>First"));

        Assert.IsEmpty(actions, "No code fix may be offered for the element without an end tag of its own.");
    }

    /// <summary>
    /// Verifies that a closed <c>value</c> element inside two without an end tag keeps its fix, and that the two are
    /// reported without one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8202-001")]
    [Requirement("RH8202-004")]
    public async Task VerifyCodeFixForClosedElementInsideTwoUnclosedOnes(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8202:<value>First
                                  /// {|RH8202:<value>Second
                                  /// {|RH8202:<value>Third</value>|}
                              |}|}    public void Run()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       /// {|RH8202:<value>First
                                       /// {|RH8202:<value>Second
                                   |}|}    public void Run()
                                       {
                                       }
                                   }
                                   """;

        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

        await Verify(sourceWithEndOfLine,
                     ConvertEndOfLine(fixedSource, endOfLine),
                     static test =>
                            {
                                // The diagnostic whose fix is withheld stays and is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        var actions = await GetCodeFixActionsAsync(RemoveMarkup(sourceWithEndOfLine),
                                                   RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId,
                                                   static root => GetUnclosedElementLocation(root, "<value>Second"));

        Assert.IsEmpty(actions, "No code fix may be offered for the element without an end tag of its own.");
    }

    /// <summary>
    /// Verifies that no fix is offered when removing the reported elements takes every line of the documentation behind an
    /// ordinary comment, which would make the comment in front of it documentation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixWhenTheRemovalWouldPublishAnIgnoredComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Run()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8202:<value>First</value>|}
                                  /// {|RH8202:<value>Second</value>|}
                                  void Stop()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /**{|RH8202:<value>Nothing</value>|}*/
                                  void Pause()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when the comment left behind is an ordinary comment that would separate two
    /// documentation comments
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>
                                  /**{|RH8202:<value>Nothing</value>|}*/
                                  /// <remarks>Remarks</remarks>
                                  void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered behind an ordinary comment that takes a documentation comment out of the documentation,
    /// also when a documentation comment would be left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixBehindIgnoredCommentWhenADocumentationCommentWouldBeLeft(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// <summary>Runs</summary>
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Run()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /** {|RH8202:<value>Nothing</value>|} */
                                  void Stop()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  ///
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Pause()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when several documentation comments hold a reported element and one of them is a
    /// delimited comment, because the removal of one of the elements would leave an ordinary comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for every reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Runs</summary>\n/**{|RH8202:<value>Nothing</value>|}*/\n/// {|RH8202:<value>Again</value>|}")]
    [DataRow("/// <summary>Runs</summary>\n\n/**{|RH8202:<value>Nothing</value>|}*/\n\n/// {|RH8202:<value>Again</value>|}")]
    [DataRow("/// <summary>Runs</summary>\n\n/// {|RH8202:<value>Again</value>|}\n\n/**{|RH8202:<value>Nothing</value>|}*/")]
    [DataRow("/// <summary>Old text</summary>\n// Ordinary comment\n/// <summary>Runs</summary>\n/**{|RH8202:<value>Nothing</value>|}*/\n/// {|RH8202:<value>Again</value>|}")]
    [DataRow("/// {|RH8202:<value>Nothing</value>|}\n/**{|RH8202:<value>Again</value>|}*/\n/// <summary>Runs</summary>")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixForSeveralElementsNextToDelimitedComment(string comment)
    {
        await VerifyNoCodeFixIsOfferedWithLfAndCrlf(comment);
    }

    /// <summary>
    /// Verifies that no fix is offered when one of several documentation comments does not document the method
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for every reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Old text</summary>\n#pragma warning disable CS1591\n/// <summary>Runs</summary>\n/// {|RH8202:<value>Nothing</value>|}")]
    [DataRow("/** <summary>Old text</summary> */\n/* Ordinary comment */\n/// <summary>Runs</summary>\n/// {|RH8202:<value>Nothing</value>|}")]
    [DataRow("/// <summary>Old text</summary>\n// Ordinary comment\n/// <summary>Runs</summary>\n\n/// {|RH8202:<value>Nothing</value>|}")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixNextToIgnoredComment(string comment)
    {
        await VerifyNoCodeFixIsOfferedWithLfAndCrlf(comment);
    }

    /// <summary>
    /// Verifies that no fix is offered when one of several documentation comments is a delimited comment, whichever
    /// comment holds the reported element
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for every reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>Runs</summary> */\n/// <remarks>Remarks</remarks>\n\n/// {|RH8202:<value>Nothing</value>|}")]
    [DataRow("/// <summary>Runs</summary>\n/** <remarks>Remarks</remarks> */\n/// {|RH8202:<value>Nothing</value>|}")]
    [DataRow("/// {|RH8202:<value>Nothing</value>|}\n\n/// <remarks>Remarks</remarks>\n/** <summary>Runs</summary> */")]
    [DataRow("/// <summary>Resumes</summary>\n/// {|RH8202:<value>Nothing</value>|}\n\n/** <remarks>Slow</remarks> */")]
    [DataRow("/// <summary>Runs</summary>\n/** {|RH8202:<value>Nothing</value>|} */")]
    [DataRow("/// <summary>Runs</summary>\n/**{|RH8202:<value>Nothing</value>|}*/")]
    [DataRow("/** <summary>Runs</summary> */\n/** {|RH8202:<value>Nothing</value>|} */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixNextToDelimitedComment(string comment)
    {
        await VerifyNoCodeFixIsOfferedWithLfAndCrlf(comment);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for `///` comments that only blank lines separate, for a single
    /// delimited comment, and for a single comment below an ordinary comment or a directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyCodeFixWithoutDelimitedOrIgnoredCommentBesideTheReportedOne(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  /// {|RH8202:<value>Nothing</value>|}

                                  /// <remarks>Remarks</remarks>
                                  void Run() { }

                                  /**{|RH8202:<value>Nothing</value>|}*/
                                  void Stop() { }

                                  /** {|RH8202:<value>Nothing</value>|} */
                                  void Pause() { }

                                  // Ordinary comment
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Open() { }

                                  #pragma warning disable CS1591
                                  ///
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Close() { }

                                  /// <summary>Reads</summary>

                                  /// {|RH8202:<value>First</value>|}
                                  /// <remarks>Slow</remarks>

                                  /// {|RH8202:<value>Second</value>|}
                                  /// <example>Example</example>
                                  void Read() { }

                                  // Ordinary comment
                                  /// <summary>Resumes</summary>
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Resume() { }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Runs</summary>


                                       /// <remarks>Remarks</remarks>
                                       void Run() { }

                                       /***/
                                       void Stop() { }

                                       /** */
                                       void Pause() { }

                                       // Ordinary comment
                                       void Open() { }

                                       #pragma warning disable CS1591
                                       ///
                                       void Close() { }

                                       /// <summary>Reads</summary>

                                       /// <remarks>Slow</remarks>

                                       /// <example>Example</example>
                                       void Read() { }

                                       // Ordinary comment
                                       /// <summary>Resumes</summary>
                                       void Resume() { }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered when a `/` or a `*` stands directly behind the element in a <c>///</c> comment,
    /// because the removal could join it with the opening of the comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|}/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|}*\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8202:<value>Nothing</value>|}/\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// Text {|RH8202:<value>Nothing</value>|}/")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8202:<value />|}/")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|}*/")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>\n/// Nothing\n/// </value>|}/\n\n/// <remarks>Slow</remarks>")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixDirectlyInFrontOfSlashOrAsterisk(string comment)
    {
        await VerifyNoCodeFixIsOfferedForComment(comment);
    }

    /// <summary>
    /// Verifies that no fix is offered when only spaces and tabs stand between the element in a <c>///</c> comment and
    /// a `/` or a `*` on its line, because the removal could join it with the opening of the comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|} /\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|}\t/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>Nothing</value>|} \t*\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8202:<value>Nothing</value>|}  *")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8202:<value>\n/// Nothing\n/// </value>|}\t*")]
    [DataRow("/// <summary>Waits</summary>\n/// {|RH8202:<value>Nothing</value>|} /")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixInFrontOfWhitespaceAndSlashOrAsterisk(string comment)
    {
        await VerifyNoCodeFixIsOfferedForComment(comment);
    }

    /// <summary>
    /// Verifies that no fix is offered when a `/` or a `*` stands directly behind the element in a <c>/** */</c>
    /// comment and does not start the end of the comment, because the removal could join it with the opening of the
    /// comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/**{|RH8202:<value>Nothing</value>|}* <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8202:<value>Nothing</value>|}/ <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8202:<value>Nothing</value>|}**/")]
    [DataRow("/**{|RH8202:<value>Nothing</value>|}/*/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8202:<value>Nothing</value>|}/\n */")]
    [DataRow("/** <summary>Pauses</summary>\n *{|RH8202:<value>Nothing</value>|}/ <remarks>Slow</remarks> */")]
    [DataRow("/**{|RH8202:<value>\n * Nothing\n * </value>|}* <summary>Runs</summary>\n */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixDirectlyInFrontOfSlashOrAsteriskInDelimitedComment(string comment)
    {
        await VerifyNoCodeFixIsOfferedForComment(comment);
    }

    /// <summary>
    /// Verifies that no fix is offered when only spaces and tabs stand between the element in a <c>/** */</c> comment
    /// and a `/` or a `*` on its line that does not start the end of the comment, because the removal could join it
    /// with the opening of the comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/**{|RH8202:<value>Nothing</value>|}\t* <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8202:<value>Nothing</value>|} / <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8202:<value>Nothing</value>|} **/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8202:<value>Nothing</value>|} *\n */")]
    [DataRow("/**{|RH8202:<value>\n * Nothing\n * </value>|} /\n * <summary>Runs</summary>\n */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixInFrontOfWhitespaceAndSlashOrAsteriskInDelimitedComment(string comment)
    {
        await VerifyNoCodeFixIsOfferedForComment(comment);
    }

    /// <summary>
    /// Verifies that the fix is offered when the `*` behind the element starts the end of the comment, when a `*` or the end of
    /// the comment follows only on the next line, and when other text stands between the element and a `/`
    /// </summary>
    /// <param name="comment">Comment in front of the method, with markup for the reported element</param>
    /// <param name="fixedComment">Comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>Runs</summary>{|RH8202:<value>Nothing</value>|}*/", "/** <summary>Runs</summary>*/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8202:<value>Nothing</value>|}\t*/", "/**\n * <summary>Runs</summary>\n * */")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8202:<value>\n * Nothing\n * </value>|}*/", "/**\n * <summary>Runs</summary>\n * */")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8202:<value>Nothing</value>|} \t\n */", "/**\n * <summary>Runs</summary>\n */")]
    [DataRow("/**\n{|RH8202:<value>Nothing</value>|}\n*/", "/**\n*/")]
    [DataRow("/**\n{|RH8202:<value>\n * Nothing\n * </value>|}\n* <summary>Runs</summary>\n*/", "/**\n* <summary>Runs</summary>\n*/")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8202:<value>Nothing</value>|} and/or", "/// <summary>Runs</summary>\n/// and/or")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyCodeFixInFrontOfCommentEndNextLineOrOtherText(string comment, string fixedComment)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        await Verify(source, fixedSource);
        await Verify(ConvertEndOfLine(source, "\r\n"), ConvertEndOfLine(fixedSource, "\r\n"));
    }

    /// <summary>
    /// Verifies that Fix All on two adjacent elements removes the first one and keeps the second one, behind which a `/` or a
    /// `*` stands, so that the comment stays a documentation comment
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for every reported element</param>
    /// <param name="fixedComment">Comments after the fix, with markup for the element that is kept</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8202:<value>First</value>|}{|RH8202:<value>Second</value>|}/\n\n/// <remarks>Slow</remarks>", "/// <summary>Runs</summary>\n\n///{|RH8202:<value>Second</value>|}/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8202:<value>First</value>|} {|RH8202:<value>Second</value>|} *", "/// <summary>Runs</summary>\n///{|RH8202:<value>Second</value>|} *")]
    [DataRow("/**{|RH8202:<value>First</value>|}{|RH8202:<value>Second</value>|}* <summary>Runs</summary>*/", "/**{|RH8202:<value>Second</value>|}* <summary>Runs</summary>*/")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8202-003")]
    public async Task VerifyFixAllKeepsTheAdjacentElementInFrontOfSlashOrAsterisk(string comment, string fixedComment)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        await Verify(source, fixedSource, ConfigureKeptDiagnostic);
        await Verify(ConvertEndOfLine(source, "\r\n"), ConvertEndOfLine(fixedSource, "\r\n"), ConfigureKeptDiagnostic);

        static void ConfigureKeptDiagnostic(CSharpCodeFixVerifierTest<RH8202ValueTagMustNotBeUsedAnalyzer, RH8202ValueTagMustNotBeUsedCodeFixProvider> test)
        {
            // The diagnostic whose fix is withheld stays and is marked in the expected source
            test.FixedState.MarkupHandling = MarkupMode.Allow;
            test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
        }
    }

    /// <summary>
    /// Verifies that Fix All removes the elements whose fix is offered and keeps a reported element whose fix is withheld
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    public async Task VerifyFixAllKeepsElementsWhoseFixWouldPublishAnIgnoredComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Run() { }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Stop() { }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Runs</summary>
                                       void Run() { }

                                       /// <summary>Old text</summary>
                                       // Ordinary comment
                                       /// {|RH8202:<value>Nothing</value>|}
                                       void Stop() { }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that the fix removes a reported element from the comment that holds it and keeps the other comment and the
    /// blank line between them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-027")]
    [Requirement("RH8202-003")]
    public async Task VerifyCodeFixRemovesTheElementOfALaterComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Run() { }

                                  /// <summary>Stops</summary>

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8202:<value>Nothing</value>|}
                                  void Stop() { }

                                  /// {|RH8202:<value>First</value>|}
                                  /// <summary>Closes</summary>

                                  /// {|RH8202:<value>Second</value>|}
                                  /// <remarks>Remarks</remarks>
                                  void Close() { }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Runs</summary>

                                       void Run() { }

                                       /// <summary>Stops</summary>

                                       /// <remarks>Remarks</remarks>
                                       void Stop() { }

                                       /// <summary>Closes</summary>

                                       /// <remarks>Remarks</remarks>
                                       void Close() { }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for an empty value element whose closing <c>/></c> is not written, so the
    /// text behind the tag is not removed with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoCodeFixForEmptyElementWithoutClosingToken()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment("/// {|RH8202:<value / the file\n/// and the folder|}\n/// <remarks>Text</remarks>"));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when the closing token of a tag is not written,
    /// whether the parser ends the element in front of the next tag or at a later <c>></c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8202-003")]
    public async Task VerifySpecificationExampleWithholdsFixForElementWithRepairedTag()
    {
        const string source = """
                              class C
                              {
                                  /// {|RH8202:<value / the file
                                  /// and the folder|}
                                  /// <remarks>Text</remarks>
                                  void Run()
                                  {
                                  }

                                  /// {|RH8202:<value>Text</value the file
                                  /// where a >|} b
                                  /// <remarks>Text</remarks>
                                  void Stop()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the parser had to repair the tag of an empty element, the start tag, or
    /// the end tag, whether or not the fix would take text along
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// {|RH8202:<value>Text</value|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value / the file\n/// where a > b</value>|} end\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value / the file\n/// and the folder/>|} end\n/// <remarks>Text</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8202:<value / the file|}")]
    [DataRow("/** <summary>Runs</summary>\n * {|RH8202:<value>Text</value the file\n * and the folder|}\n * <remarks>Text</remarks>\n */")]
    [DataRow("/// {|RH8202:<value id=1/>|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value>Text</value the file>|}\n/// <remarks>Text</remarks>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8202-003")]
    public async Task VerifyNoCodeFixForElementWithRepairedTag(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment(comment));
    }

    /// <summary>
    /// Verifies that no code fix is offered for an element that has an end tag of its own but a repaired start tag when
    /// it lies inside an element without an end tag, which has no code fix either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForClosedElementWithRepairedTagInsideUnclosedOne()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed("class C\n{\n    /// {|RH8202:<value>Outer {|RH8202:<value id=1>Inner</value>|}\n|}    void Run()\n    {\n    }\n}");
    }

    /// <summary>
    /// Verifies that the fix is offered when the parser reads the tags of the element without a repair, also when the
    /// closing token stands on the next line, a quoted attribute value holds angle brackets, or a tag inside the element
    /// is not closed
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// {|RH8202:<value\n/// />|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value id=\"1\"/>|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value id=\"a<b>c\">Text</value\n/// >|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value>Text <c / the file</value>|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8202-003")]
    public async Task VerifyCodeFixForTagsReadWithoutRepair(string comment, string fixedComment)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(CreateMethodWithComment(comment), CreateMethodWithComment(fixedComment), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the fixes, one after another and as Fix All, remove the elements with complete tags next to and
    /// around one whose tag is not closed; one that stands on its own stays with its text, and one inside a removed
    /// element goes with it
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <param name="fixedComment">Documentation comment after the fixes, with every element that stays reported marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// {|RH8202:<value>First</value>|}\n/// {|RH8202:<value / the file\n/// and the folder|}\n/// {|RH8202:<value/>|}\n/// <remarks>Text</remarks>", "/// {|RH8202:<value / the file\n/// and the folder|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8202:<value>Outer {|RH8202:<value / the file|}</value>|}\n/// {|RH8202:<value / the folder|}\n/// <remarks>Text</remarks>", "/// {|RH8202:<value / the folder|}\n/// <remarks>Text</remarks>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyFixAllLeavesElementWithRepairedTagUnchanged(string comment, string fixedComment)
    {
        await VerifyFixesKeepMarkedElements(comment, fixedComment);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a start tag without an end tag that is the last thing in a delimited comment,
    /// so that the tag stands directly in front of the end of the comment
    /// </summary>
    /// <param name="comment">Documentation comment that holds the marked element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** <summary>S</summary>{|RH8202:<value>|}*/")]
    [DataRow("/** {|RH8202:<value>|}*/")]
    [DataRow("/** <remarks>{|RH8202:<value>|}*/")]
    [DataRow("/**\n * <summary>S</summary>\n * {|RH8202:<value\n * id=\"1\">|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8202:<value>{|RH8202:<value>|}|}*/")]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForStartTagDirectlyInFrontOfCommentEnd(string comment)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment(comment));
    }

    /// <summary>
    /// Verifies that no code fix is offered for an element without an end tag when only white space stands between its start
    /// tag and the end of the delimited comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8202-004")]
    public async Task VerifyNoCodeFixForStartTagWithWhiteSpaceInFrontOfCommentEnd()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment("/** <summary>S</summary>{|RH8202:<value> |}*/"));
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
            await VerifyCodeFixWithEndOfLine(CreateMethodWithComment("/** <summary>S</summary>{|RH8202:<value/>|}*/"),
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
    [DataRow("/** <summary>S</summary> {|RH8202:<value>A</value>|}{|RH8202:<value>|}*/", "/** <summary>S</summary>{|RH8202:<value>|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8202:<value>{|RH8202:<value/>|}|}*/", "/** <summary>S</summary>{|RH8202:<value>|}*/")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyFixAllLeavesStartTagDirectlyInFrontOfCommentEnd(string comment, string fixedComment)
    {
        await VerifyFixesKeepMarkedElements(comment, fixedComment);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a class with one method behind a documentation comment
    /// </summary>
    /// <param name="comment">Documentation comment without its indentation, or an empty text for no comment</param>
    /// <returns>The source, with LF line endings</returns>
    private static string CreateMethodWithComment(string comment)
    {
        var indentedComment = comment.Length == 0
                                  ? string.Empty
                                  : $"    {comment.Replace("\n", "\n    ")}\n";

        return $"public class C\n{{\n{indentedComment}    public void Run()\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Gets the location of the first element that is written as the given text
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="elementText">Text of the element</param>
    /// <returns>The location</returns>
    private static Location GetElementLocation(SyntaxNode root, string elementText)
    {
        return root.DescendantNodes(descendIntoTrivia: true)
                   .First(node => node is XmlElementSyntax or XmlEmptyElementSyntax
                                  && node.ToString() == elementText)
                   .GetLocation();
    }

    /// <summary>
    /// Gets the location of the first element whose text starts with the given one, which runs to the end of the comment
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="elementStart">Text the element starts with</param>
    /// <returns>The location</returns>
    private static Location GetUnclosedElementLocation(SyntaxNode root, string elementStart)
    {
        return root.DescendantNodes(descendIntoTrivia: true)
                   .OfType<XmlElementSyntax>()
                   .First(node => node.EndTag.IsMissing
                                  && node.ToString().StartsWith(elementStart, StringComparison.Ordinal))
                   .GetLocation();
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

    /// <summary>
    /// Verifies, under both line endings, that one Fix All application gives the result of the single fixes applied one
    /// after another
    /// </summary>
    /// <param name="comment">Documentation comment with markup, without its indentation</param>
    /// <param name="fixedComment">The comment once every fix is applied, empty when nothing is left</param>
    /// <param name="singleFixCount">Number of single fixes that give the same result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAllMatchesTheSingleFixes(string comment, string fixedComment, int singleFixCount)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n", singleFixCount);
        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\r\n", singleFixCount);
    }

    /// <summary>
    /// Verifies that no fix is offered for a method with the given comments, under LF and CRLF
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for every reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedWithLfAndCrlf(string comment)
    {
        var source = CreateMethodWithComment(comment);

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that no fix is offered for the reported element of a comment, under LF and CRLF
    /// </summary>
    /// <param name="comment">Comments in front of the method, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedForComment(string comment)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(CreateMethodWithComment(comment), endOfLine));
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              namespace TestNamespace;

                              /// <summary>Stores the current value.</summary>
                              internal class TestClass
                              {
                                  /// <summary>Gets the current value.</summary>
                                  /// {|#0:<value>The current value.</value>|}
                                  internal int Value { get; }

                                  /// <summary>Gets the previous value.</summary>{|#1:<value>The previous value.</value>|}
                                  internal int PreviousValue { get; }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   /// <summary>Stores the current value.</summary>
                                   internal class TestClass
                                   {
                                       /// <summary>Gets the current value.</summary>
                                       internal int Value { get; }

                                       /// <summary>Gets the previous value.</summary>
                                       internal int PreviousValue { get; }
                                   }
                                   """;

        // Verifies multiple value tags are detected and fixed together
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8202ValueTagMustNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}