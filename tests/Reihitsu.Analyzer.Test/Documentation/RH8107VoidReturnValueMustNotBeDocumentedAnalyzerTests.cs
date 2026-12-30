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
/// Tests for <see cref="RH8107VoidReturnValueMustNotBeDocumentedAnalyzer"/> and
/// <see cref="RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests : BatchCodeFixTestsBase<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer, RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic and code fix for a void member with a returns tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-005")]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyDiagnosticAndCodeFixForVoidReturnsDocumentation()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps a summary tag which shares the line with the returns tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsSummaryTagSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>{|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the end tag of a preceding element which shares the line with the returns tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsPrecedingEndTagSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Runs the method.
                                  /// </summary>{|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Runs the method.
                                       /// </summary>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the following tag which starts on the last line of the returns tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsFollowingTagSharingTheLastLine()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<returns>
                                  /// Nothing.
                                  /// </returns>|}<param name="value">Value.</param>
                                  internal void TestMethod(int value)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       /// <param name="value">Value.</param>
                                       internal void TestMethod(int value)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix removes every line of a multi line returns tag which owns its lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesMultiLineReturnsTagCompletely()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<returns>
                                  /// Nothing.
                                  /// </returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix keeps the tags on both sides of the returns tag on a shared line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixKeepsSurroundingTagsSharingTheLine()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>{|#0:<returns>Nothing.</returns>|}<param name="value">Value.</param>
                                  internal void TestMethod(int value)
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary><param name="value">Value.</param>
                                       internal void TestMethod(int value)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the code fix removes the returns tag from a delimited documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesReturnsTagFromDelimitedDocumentationComment()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /**
                                   * <summary>Runs the method.</summary>
                                   * {|#0:<returns>Nothing.</returns>|}
                                   */
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /**
                                        * <summary>Runs the method.</summary>
                                        */
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no code fix is offered when the returns tag has no end tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    /// <remarks>
    /// Roslyn extends the element span past the trailing line break when the end tag is missing, so the following
    /// declaration would be pulled into the documentation comment
    /// </remarks>
    [TestMethod]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-005")]
    [Requirement("RH8107-007")]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyNoCodeFixWhenEndTagIsMissing()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <returns>Nothing.
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     source,
                     Diagnostic(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId).WithSpan(6, 9, 7, 1)
                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies no code fix is offered when a returns tag without an end tag swallows a following tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-007")]
    public async Task VerifyNoCodeFixWhenEndTagIsMissingAndFollowingTagIsSwallowed()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <returns>Nothing.
                                  /// <param name="value">Value.</param>
                                  internal void TestMethod(int value)
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     source,
                     Diagnostic(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId).WithSpan(5, 9, 7, 1)
                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic and code fix for a void compound-assignment operator with a returns tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-001")]
    public async Task VerifyDiagnosticAndCodeFixForVoidCompoundAssignmentOperatorReturnsDocumentation()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class Money
                              {
                                  public int Amount;

                                  /// <summary>Adds an amount in place.</summary>
                                  /// <param name="other">The amount to add.</param>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  public void operator +=(Money other)
                                  {
                                      Amount += other.Amount;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class Money
                                   {
                                       public int Amount;

                                       /// <summary>Adds an amount in place.</summary>
                                       /// <param name="other">The amount to add.</param>
                                       public void operator +=(Money other)
                                       {
                                           Amount += other.Amount;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-004")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a returns tag nested in a remarks element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-003")]
    public async Task VerifyDiagnosticForReturnsTagNestedInRemarks()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <remarks>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  /// </remarks>
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       /// <remarks>
                                       /// </remarks>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for a returns tag which only appears inside a code sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-003")]
    public async Task VerifyNoDiagnosticForReturnsTagInsideCodeSample()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Saves the customer.
                                  /// <code>
                                  /// <returns>Sample tag inside a code block.</returns>
                                  /// </code>
                                  /// </summary>
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies no diagnostic is reported for a returns tag which only appears inside an example sample
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-003")]
    public async Task VerifyNoDiagnosticForReturnsTagInsideExampleSample()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Saves the customer.</summary>
                                  /// <example>
                                  /// <returns>Sample tag inside an example.</returns>
                                  /// </example>
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies a top level returns tag is still detected when a code sample also contains one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-003")]
    public async Task VerifyTopLevelReturnsTagIsDetectedBesideCodeSample()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Saves the customer.
                                  /// <code>
                                  /// <returns>Sample tag inside a code block.</returns>
                                  /// </code>
                                  /// </summary>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Saves the customer.
                                       /// <code>
                                       /// <returns>Sample tag inside a code block.</returns>
                                       /// </code>
                                       /// </summary>
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostic is reported for a returns tag on a member whose return type is a task, not void
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-002")]
    public async Task VerifyNoDiagnosticForReturnsTagOnTaskReturningMember()
    {
        const string source = """
                              using System.Threading.Tasks;

                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// <returns>A task</returns>
                                  internal Task RunAsync()
                                  {
                                      return Task.CompletedTask;
                                  }

                                  /// <summary>Runs the method.</summary>
                                  /// <returns>A task</returns>
                                  internal async ValueTask RunValueAsync()
                                  {
                                      await Task.CompletedTask;
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the code fix changes the words of the documentation comment only in the element its diagnostic
    /// reports, and removes the space in front of that element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyCodeFixChangesOnlyTheReportedElementOfTheDocumentationComment()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>Runs</summary> {|RH8107:<returns>Nothing</returns>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       /// <summary>Runs</summary>
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of an empty <c>returns</c> element: it needs no end tag, so the code fix is
    /// offered and removes its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesEmptyReturnsElement()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#0:<returns/>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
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
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered for a <c>returns</c> element that the end tag of the
    /// enclosing <c>remarks</c> element closes, so that end tag is kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8107-007")]
    public async Task VerifyNoCodeFixForReturnsElementClosedByEndTagOfTheEnclosingElement()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <remarks>{|RH8107:<returns>Nothing</remarks>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example: end-tag names are compared exactly, so no code fix is offered for a
    /// <c>returns</c> element that <c>&lt;/Returns&gt;</c> closes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8107-007")]
    public async Task VerifyNoCodeFixForReturnsElementClosedByEndTagDifferingOnlyInCase()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</Returns>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered for a <c>returns</c> element without an end tag,
    /// which is reported through the line break at the end of its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-007")]
    public async Task VerifySpecificationExampleWithholdsFixForReturnsElementWithoutEndTag()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing
                              |}    public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the code fix is still offered for a <c>returns</c> element closed by its own end tag when another
    /// element of the comment has no end tag of its own, and that the other element is kept as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8107-006")]
    [Requirement("SHARED-DOC-018")]
    public async Task VerifyCodeFixRemovesReturnsElementBesideElementWithoutEndTagOfItsOwn()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs <see>x</y>
                                  /// </summary>
                                  /// {|#0:<returns>Nothing</returns>|}
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs <see>x</y>
                                       /// </summary>
                                       public void Run()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document removes the <c>returns</c> element closed by its own end tag
    /// and leaves the one closed by another element's end tag reported and unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-017")]
    public async Task VerifyFixAllLeavesReturnsElementWithoutEndTagOfItsOwnUnchanged()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// <remarks>{|RH8107:<returns>Nothing</remarks>|}
                                  public void Stop()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       public void Run()
                                       {
                                       }

                                       /// <summary>
                                       /// Stops
                                       /// </summary>
                                       /// <remarks>{|RH8107:<returns>Nothing</remarks>|}
                                       public void Stop()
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
    /// Verifies the specification example of the shared element removal: an element on lines of its own is removed with
    /// those lines, and an element sharing its line with a summary is removed with the white space before it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-018")]
    [Requirement("RH8107-006")]
    public async Task VerifySpecificationExampleRemovesReturnsElementWithTheLinesItOwns()
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|#0:<returns>
                                  /// Nothing
                                  /// </returns>|}
                                  /// <param name="a">A</param>
                                  public void Run(int a)
                                  {
                                  }

                                  /// <summary>Runs</summary> {|#1:<returns>Nothing</returns>|}
                                  public void Run2()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   public class C
                                   {
                                       /// <summary>
                                       /// Runs
                                       /// </summary>
                                       /// <param name="a">A</param>
                                       public void Run(int a)
                                       {
                                       }

                                       /// <summary>Runs</summary>
                                       public void Run2()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that each of several returns elements of a <c>void</c> member is reported, with or without text, and that one
    /// Fix All application removes them all
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-005")]
    [Requirement("RH8107-006")]
    public async Task VerifyEveryOneOfSeveralReturnsElementsIsReported(string endOfLine)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// First
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  /// {|RH8107:<returns/>|}
                                  public void F()
                                  {
                                  }

                                  /// <summary>
                                  /// Second
                                  /// </summary>
                                  /// {|RH8107:<returns></returns>|}
                                  /// {|RH8107:<returns/>|}
                                  public void G()
                                  {
                                  }

                                  /// <summary>
                                  /// Third
                                  /// </summary>
                                  /// {|RH8107:<returns/>|}
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  /// {|RH8107:<returns></returns>|}
                                  public void H()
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
                                       /// First
                                       /// </summary>
                                       public void F()
                                       {
                                       }

                                       /// <summary>
                                       /// Second
                                       /// </summary>
                                       public void G()
                                       {
                                       }

                                       /// <summary>
                                       /// Third
                                       /// </summary>
                                       public void H()
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested <c>returns</c> element is reported next to top-level ones and inside another <c>returns</c>
    /// element, that a sample is not, and that one Fix All application removes every reported one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-003")]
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
                                  /// {|RH8107:<returns>First</returns>|}
                                  /// {|RH8107:<returns/>|}
                                  /// <remarks>{|RH8107:<returns>Nested</returns>|}</remarks>
                                  /// <example><code><returns>Sample</returns></code></example>
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// {|RH8107:<returns>Outer {|RH8107:<returns>Inner</returns>|}</returns>|}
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
                                       /// <example><code><returns>Sample</returns></code></example>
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
    /// Verifies that the fix of the first, the middle, and the last of three <c>returns</c> elements removes only its own element
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-006")]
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
                                  /// <returns>First</returns>
                                  /// <returns>Second</returns>
                                  /// <returns>Third</returns>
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
                                        /// <returns>Second</returns>
                                        /// <returns>Third</returns>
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
                                         /// <returns>First</returns>
                                         /// <returns>Third</returns>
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
                                        /// <returns>First</returns>
                                        /// <returns>Second</returns>
                                        public void Run()
                                        {
                                        }
                                    }
                                    """;

        var plainSource = ConvertEndOfLine(source, endOfLine);

        Assert.AreEqual(ConvertEndOfLine(withoutFirst, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>First</returns>")));
        Assert.AreEqual(ConvertEndOfLine(withoutSecond, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>Second</returns>")));
        Assert.AreEqual(ConvertEndOfLine(withoutThird, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>Third</returns>")));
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
    [Requirement("RH8107-006")]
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
                                  /// {|RH8107:<returns>First</returns>|} {|RH8107:<returns>Second</returns>|}
                                  public void Run()
                                  {
                                  }

                                  /// <summary>Stops</summary> {|RH8107:<returns>First</returns>|} {|RH8107:<returns>Second</returns>|}
                                  public void Stop()
                                  {
                                  }

                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  /// {|RH8107:<returns>Outer {|RH8107:<returns>Inner</returns>|}</returns>|}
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
    [Requirement("RH8107-006")]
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
                                     /// <returns>First</returns> <returns>Second</returns>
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
                                    /// <returns>Second</returns>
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
                                      /// <summary>Stops</summary> <returns>First</returns> <returns>Second</returns>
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
                                     /// <summary>Stops</summary> <returns>Second</returns>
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
                                       /// <returns>Outer <returns>Inner</returns></returns>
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
                                      /// <returns>Outer</returns>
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
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>First</returns>")));
        Assert.AreEqual(ConvertEndOfLine(stopFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(stopSource, endOfLine),
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>First</returns>")));
        Assert.AreEqual(ConvertEndOfLine(innerFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(pauseSource, endOfLine),
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>Inner</returns>")));
        Assert.AreEqual(ConvertEndOfLine(outerFixed, endOfLine),
                        await TryApplyCodeFixAtAsync(ConvertEndOfLine(pauseSource, endOfLine),
                                                     RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                     static root => GetElementLocation(root, "<returns>Outer <returns>Inner</returns></returns>")));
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
    [DataRow("/// {|RH8107:<returns>A</returns>|}{|RH8107:<returns>B</returns>|}", "", 2)]
    [DataRow("/// {|RH8107:<returns>A</returns>|} {|RH8107:<returns>B</returns>|} {|RH8107:<returns>C</returns>|}", "", 3)]
    [DataRow("/// {|RH8107:<returns>\n/// A\n/// </returns>|} {|RH8107:<returns>B</returns>|}", "", 2)]
    [DataRow("/// Text {|RH8107:<returns>A\n/// </returns>|} {|RH8107:<returns>B\n/// </returns>|} tail", "/// Text tail", 2)]
    [DataRow("/// {|RH8107:<returns>O {|RH8107:<returns>I</returns>|}</returns>|} {|RH8107:<returns>B</returns>|}", "", 2)]
    [DataRow("/// {|RH8107:<returns>O {|RH8107:<returns>I</returns>|} {|RH8107:<returns>J</returns>|}</returns>|}", "", 1)]
    [DataRow("/// {|RH8107:<returns>O {|RH8107:<returns>M {|RH8107:<returns>I</returns>|}</returns>|}</returns>|}", "", 1)]
    [DataRow("/// {|RH8107:<returns>\n/// O\n/// {|RH8107:<returns>I</returns>|}\n/// </returns>|}\n/// <remarks>R</remarks>", "/// <remarks>R</remarks>", 1)]
    [DataRow("/// {|RH8107:<returns>O <code><returns>S</returns></code> {|RH8107:<returns>I</returns>|}</returns>|}", "", 1)]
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
    [DataRow("/** <summary>S</summary> {|RH8107:<returns>A</returns>|} {|RH8107:<returns>B</returns>|} */", "/** <summary>S</summary> */", 2)]
    [DataRow("/**\n * <summary>S</summary>\n * {|RH8107:<returns>A</returns>|}\n * {|RH8107:<returns>B</returns>|}\n */", "/**\n * <summary>S</summary>\n */", 2)]
    [DataRow("/** {|RH8107:<returns>A</returns>|}\n * {|RH8107:<returns>B</returns>|}\n * <summary>S</summary>\n */", "/**\n * <summary>S</summary>\n */", 2)]
    [Requirement("SHARED-DOC-018")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllRemovesSeveralElementsOfOneDelimitedComment(string comment, string fixedComment, int singleFixCount)
    {
        await VerifyFixAllMatchesTheSingleFixes(comment, fixedComment, singleFixCount);
    }

    /// <summary>
    /// Verifies the specification example: a closed <c>returns</c> element inside one without an end tag is reported next to it
    /// and keeps its fix, which removes only the closed element, while no fix is offered for the other one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-007")]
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
                                  /// {|RH8107:<returns>First
                                  /// {|RH8107:<returns>Second</returns>|}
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
                                       /// {|RH8107:<returns>First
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
                                                   RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                   static root => GetUnclosedElementLocation(root, "<returns>First"));

        Assert.IsEmpty(actions, "No code fix may be offered for the element without an end tag of its own.");
    }

    /// <summary>
    /// Verifies that a closed <c>returns</c> element inside two without an end tag keeps its fix, and that the two are
    /// reported without one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-001")]
    [Requirement("RH8107-007")]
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
                                  /// {|RH8107:<returns>First
                                  /// {|RH8107:<returns>Second
                                  /// {|RH8107:<returns>Third</returns>|}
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
                                       /// {|RH8107:<returns>First
                                       /// {|RH8107:<returns>Second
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
                                                   RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                   static root => GetUnclosedElementLocation(root, "<returns>Second"));

        Assert.IsEmpty(actions, "No code fix may be offered for the element without an end tag of its own.");
    }

    /// <summary>
    /// Verifies that an empty <c>returns</c> element keeps its fix behind two elements that lost their end tags to each
    /// other, and that each of these two is reported without a fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-003")]
    [Requirement("RH8107-007")]
    public async Task VerifyCodeFixForEmptyElementBehindElementsWithoutEndTagsOfTheirOwn(string endOfLine)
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
                                  /// {|RH8107:<returns>O <remarks>{|RH8107:<returns>I</remarks>|}</returns>
                                  /// {|RH8107:<returns/>|}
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
                                       /// {|RH8107:<returns>O <remarks>{|RH8107:<returns>I</remarks>|}</returns>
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
                                                   RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                   static root => GetElementLocation(root, "<returns>I</remarks>"));

        Assert.IsEmpty(actions, "No code fix may be offered for the element without an end tag of its own.");
    }

    /// <summary>
    /// Verifies that an inner <c>returns</c> element closed by an end tag that differs in case is reported without a fix, and
    /// that the fix of the element around it removes both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-003")]
    [Requirement("RH8107-007")]
    public async Task VerifyCodeFixOfOuterElementRemovesInnerOneWithoutFix(string endOfLine)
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
                                  /// {|RH8107:<returns>O {|RH8107:<returns>I</Returns>|}</returns>|}
                                  public void Run()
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
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 1);

        var actions = await GetCodeFixActionsAsync(ConvertEndOfLine(RemoveMarkup(source), endOfLine),
                                                   RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId,
                                                   static root => GetElementLocation(root, "<returns>I</Returns>"));

        Assert.IsEmpty(actions, "No code fix may be offered for the inner element, whose end tag differs in case.");
    }

    /// <summary>
    /// Verifies that a <c>returns</c> element in a sample whose tag is written in upper case is not reported next to a reported
    /// element, and is kept by its fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8107-003")]
    public async Task VerifySampleTagInUpperCaseIsKeptNextToReportedElements()
    {
        var source = CreateMethodWithComment("/// {|RH8107:<returns>A</returns>|}\n/// <EXAMPLE><returns>S</returns></EXAMPLE>\n/// {|RH8107:<returns>B</returns>|}");
        var fixedSource = CreateMethodWithComment("/// <EXAMPLE><returns>S</returns></EXAMPLE>");

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, "\n");
    }

    /// <summary>
    /// Verifies the specification example: a returns element of a member that returns void is reported, and one in another
    /// letter case is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8107-001")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleReturnsElementsOfVoidMembersAreReported(string endOfLine)
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void Run()
                                  {
                                  }

                                  /// <summary>
                                  /// Adds
                                  /// </summary>
                                  /// {|RH8107:<returns/>|}
                                  public void operator +=(int value)
                                  {
                                  }
                              }

                              /// <summary>
                              /// Handler
                              /// </summary>
                              /// {|RH8107:<returns>Nothing</returns>|}
                              public delegate void Handler();

                              /// <summary>
                              /// Another handler
                              /// </summary>
                              /// <Returns>Nothing</Returns>
                              public delegate void OtherHandler();
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: no fix is offered when removing the reported elements takes every line of the
    /// documentation behind an ordinary comment, which would make the comment in front of it documentation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
    public async Task VerifyNoCodeFixWhenTheRemovalWouldPublishAnIgnoredComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Run()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>First</returns>|}
                                  /// {|RH8107:<returns>Second</returns>|}
                                  void Stop()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /**{|RH8107:<returns>Nothing</returns>|}*/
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
    [Requirement("RH8107-006")]
    public async Task VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>
                                  /**{|RH8107:<returns>Nothing</returns>|}*/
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
    [Requirement("RH8107-006")]
    public async Task VerifyNoCodeFixBehindIgnoredCommentWhenADocumentationCommentWouldBeLeft(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// <summary>Runs</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Run()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /** {|RH8107:<returns>Nothing</returns>|} */
                                  void Stop()
                                  {
                                  }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  ///
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Pause()
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered behind a directive, for reported elements that are all of two comments, and for an
    /// element over several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    public async Task VerifyNoCodeFixBehindDirectiveAndForElementsOfTwoComments(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  #pragma warning disable CS1591
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Run() { }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>First</returns>|}

                                  /// {|RH8107:<returns>Second</returns>|}
                                  void Stop() { }

                                  /** <summary>Old text</summary> */
                                  /* Ordinary comment */
                                  /// {|RH8107:<returns>
                                  /// Nothing
                                  /// </returns>|}
                                  void Pause() { }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered next to an ignored or a delimited comment, also when the removal would not change which
    /// comments document the method
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-DOC-028")]
    public async Task VerifyNoCodeFixWhenTheDocumentingCommentsWouldStayTheSame(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  /// <custom>Custom</custom>
                                  void Run() { }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// <remarks>{|RH8107:<returns>Nothing</returns>|}</remarks>
                                  void Stop() { }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>Nothing</returns>|}

                                  /// <summary>Opens</summary>
                                  void Open() { }

                                  /// <summary>Pauses</summary>
                                  /**{|RH8107:<returns>Nothing</returns>|}*/
                                  void Pause() { }

                                  /**{|RH8107:<returns>Nothing</returns>|}*/
                                  /// <summary>Resumes</summary>
                                  void Resume() { }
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
    [DataRow("/// <summary>Runs</summary>\n/**{|RH8107:<returns>Nothing</returns>|}*/\n/// {|RH8107:<returns>Again</returns>|}")]
    [DataRow("/// <summary>Runs</summary>\n\n/**{|RH8107:<returns>Nothing</returns>|}*/\n\n/// {|RH8107:<returns>Again</returns>|}")]
    [DataRow("/// <summary>Runs</summary>\n\n/// {|RH8107:<returns>Again</returns>|}\n\n/**{|RH8107:<returns>Nothing</returns>|}*/")]
    [DataRow("/// <summary>Old text</summary>\n// Ordinary comment\n/// <summary>Runs</summary>\n/**{|RH8107:<returns>Nothing</returns>|}*/\n/// {|RH8107:<returns>Again</returns>|}")]
    [DataRow("/// {|RH8107:<returns>Nothing</returns>|}\n/**{|RH8107:<returns>Again</returns>|}*/\n/// <summary>Runs</summary>")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/// <summary>Old text</summary>\n#pragma warning disable CS1591\n/// <summary>Runs</summary>\n/// {|RH8107:<returns>Nothing</returns>|}")]
    [DataRow("/** <summary>Old text</summary> */\n/* Ordinary comment */\n/// <summary>Runs</summary>\n/// {|RH8107:<returns>Nothing</returns>|}")]
    [DataRow("/// <summary>Old text</summary>\n// Ordinary comment\n/// <summary>Runs</summary>\n\n/// {|RH8107:<returns>Nothing</returns>|}")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/** <summary>Runs</summary> */\n/// <remarks>Remarks</remarks>\n\n/// {|RH8107:<returns>Nothing</returns>|}")]
    [DataRow("/// <summary>Runs</summary>\n/** <remarks>Remarks</remarks> */\n/// {|RH8107:<returns>Nothing</returns>|}")]
    [DataRow("/// {|RH8107:<returns>Nothing</returns>|}\n\n/// <remarks>Remarks</remarks>\n/** <summary>Runs</summary> */")]
    [DataRow("/// <summary>Resumes</summary>\n/// {|RH8107:<returns>Nothing</returns>|}\n\n/** <remarks>Slow</remarks> */")]
    [DataRow("/// <summary>Runs</summary>\n/** {|RH8107:<returns>Nothing</returns>|} */")]
    [DataRow("/** <summary>Runs</summary> */\n/** {|RH8107:<returns>Nothing</returns>|} */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [Requirement("RH8107-006")]
    public async Task VerifyCodeFixWithoutDelimitedOrIgnoredCommentBesideTheReportedOne(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  /// {|RH8107:<returns>Nothing</returns>|}

                                  /// <remarks>Remarks</remarks>
                                  void Run() { }

                                  /**{|RH8107:<returns>Nothing</returns>|}*/
                                  void Stop() { }

                                  /** {|RH8107:<returns>Nothing</returns>|} */
                                  void Pause() { }

                                  // Ordinary comment
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Open() { }

                                  #pragma warning disable CS1591
                                  ///
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Close() { }

                                  /// <summary>Reads</summary>

                                  /// {|RH8107:<returns>First</returns>|}
                                  /// <remarks>Slow</remarks>

                                  /// {|RH8107:<returns>Second</returns>|}
                                  /// <example>Example</example>
                                  void Read() { }

                                  // Ordinary comment
                                  /// <summary>Resumes</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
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
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|}/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|}*\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8107:<returns>Nothing</returns>|}/\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// Text {|RH8107:<returns>Nothing</returns>|}/")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8107:<returns />|}/")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|}*/")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>\n/// Nothing\n/// </returns>|}/\n\n/// <remarks>Slow</remarks>")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|} /\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|}\t/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Nothing</returns>|} \t*\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8107:<returns>Nothing</returns>|}  *")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8107:<returns>\n/// Nothing\n/// </returns>|}\t*")]
    [DataRow("/// <summary>Waits</summary>\n/// {|RH8107:<returns>Nothing</returns>|} /")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|}* <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|}/ <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|}**/")]
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|}/*/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8107:<returns>Nothing</returns>|}/\n */")]
    [DataRow("/** <summary>Pauses</summary>\n *{|RH8107:<returns>Nothing</returns>|}/ <remarks>Slow</remarks> */")]
    [DataRow("/**{|RH8107:<returns>\n * Nothing\n * </returns>|}* <summary>Runs</summary>\n */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|}\t* <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|} / <summary>Runs</summary>*/")]
    [DataRow("/**{|RH8107:<returns>Nothing</returns>|} **/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8107:<returns>Nothing</returns>|} *\n */")]
    [DataRow("/**{|RH8107:<returns>\n * Nothing\n * </returns>|} /\n * <summary>Runs</summary>\n */")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/** <summary>Runs</summary>{|RH8107:<returns>Nothing</returns>|}*/", "/** <summary>Runs</summary>*/")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8107:<returns>Nothing</returns>|}\t*/", "/**\n * <summary>Runs</summary>\n * */")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8107:<returns>\n * Nothing\n * </returns>|}*/", "/**\n * <summary>Runs</summary>\n * */")]
    [DataRow("/**\n * <summary>Runs</summary>\n * {|RH8107:<returns>Nothing</returns>|} \t\n */", "/**\n * <summary>Runs</summary>\n */")]
    [DataRow("/**\n{|RH8107:<returns>Nothing</returns>|}\n*/", "/**\n*/")]
    [DataRow("/**\n{|RH8107:<returns>\n * Nothing\n * </returns>|}\n* <summary>Runs</summary>\n*/", "/**\n* <summary>Runs</summary>\n*/")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8107:<returns>Nothing</returns>|} and/or", "/// <summary>Runs</summary>\n/// and/or")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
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
    [DataRow("/// <summary>Runs</summary>\n\n///{|RH8107:<returns>First</returns>|}{|RH8107:<returns>Second</returns>|}/\n\n/// <remarks>Slow</remarks>", "/// <summary>Runs</summary>\n\n///{|RH8107:<returns>Second</returns>|}/\n\n/// <remarks>Slow</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n///{|RH8107:<returns>First</returns>|} {|RH8107:<returns>Second</returns>|} *", "/// <summary>Runs</summary>\n///{|RH8107:<returns>Second</returns>|} *")]
    [DataRow("/**{|RH8107:<returns>First</returns>|}{|RH8107:<returns>Second</returns>|}* <summary>Runs</summary>*/", "/**{|RH8107:<returns>Second</returns>|}* <summary>Runs</summary>*/")]
    [Requirement("SHARED-DOC-028")]
    [Requirement("RH8107-006")]
    public async Task VerifyFixAllKeepsTheAdjacentElementInFrontOfSlashOrAsterisk(string comment, string fixedComment)
    {
        var source = CreateMethodWithComment(comment);
        var fixedSource = CreateMethodWithComment(fixedComment);

        await Verify(source, fixedSource, ConfigureKeptDiagnostic);
        await Verify(ConvertEndOfLine(source, "\r\n"), ConvertEndOfLine(fixedSource, "\r\n"), ConfigureKeptDiagnostic);

        static void ConfigureKeptDiagnostic(CSharpCodeFixVerifierTest<RH8107VoidReturnValueMustNotBeDocumentedAnalyzer, RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider> test)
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
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Run() { }

                                  /// <summary>Old text</summary>
                                  // Ordinary comment
                                  /// {|RH8107:<returns>Nothing</returns>|}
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
                                       /// {|RH8107:<returns>Nothing</returns>|}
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
    [Requirement("RH8107-006")]
    public async Task VerifyCodeFixRemovesTheElementOfALaterComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Runs</summary>

                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Run() { }

                                  /// <summary>Stops</summary>

                                  /// <remarks>Remarks</remarks>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  void Stop() { }

                                  /// {|RH8107:<returns>First</returns>|}
                                  /// <summary>Closes</summary>

                                  /// {|RH8107:<returns>Second</returns>|}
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
    /// Verifies that no code fix is offered for an empty returns element whose closing <c>/></c> is not written, so the
    /// text behind the tag is not removed with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoCodeFixForEmptyElementWithoutClosingToken()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment("/// {|RH8107:<returns / the file\n/// and the folder|}\n/// <remarks>Text</remarks>"));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when the closing token of a tag is not written,
    /// whether the parser ends the element in front of the next tag or at a later <c>></c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8107-006")]
    public async Task VerifySpecificationExampleWithholdsFixForElementWithRepairedTag()
    {
        const string source = """
                              class C
                              {
                                  /// {|RH8107:<returns / the file
                                  /// and the folder|}
                                  /// <remarks>Text</remarks>
                                  void Run()
                                  {
                                  }

                                  /// {|RH8107:<returns>Nothing</returns the file
                                  /// and the folder|}
                                  /// <remarks>Text</remarks>
                                  void Stop()
                                  {
                                  }

                                  /// {|RH8107:<returns>Nothing</returns the file
                                  /// where a >|} b
                                  /// <remarks>Text</remarks>
                                  void Wait()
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
    [DataRow("/// {|RH8107:<returns>Text</returns|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns / the file\n/// where a > b</returns>|} end\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns / the file\n/// and the folder/>|} end\n/// <remarks>Text</remarks>")]
    [DataRow("/// <summary>Runs</summary>\n/// {|RH8107:<returns / the file|}")]
    [DataRow("/** <summary>Runs</summary>\n * {|RH8107:<returns>Text</returns the file\n * and the folder|}\n * <remarks>Text</remarks>\n */")]
    [DataRow("/// {|RH8107:<returns id=1/>|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns>Text</returns the file>|}\n/// <remarks>Text</remarks>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8107-006")]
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
    [Requirement("RH8107-007")]
    public async Task VerifyNoCodeFixForClosedElementWithRepairedTagInsideUnclosedOne()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed("class C\n{\n    /// {|RH8107:<returns>Outer {|RH8107:<returns id=1>Inner</returns>|}\n|}    void Run()\n    {\n    }\n}");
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
    [DataRow("/// {|RH8107:<returns\n/// />|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns id=\"1\"/>|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns id=\"a<b>c\">Text</returns\n/// >|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns>Text <c / the file</returns>|}\n/// <remarks>Text</remarks>", "/// <remarks>Text</remarks>")]
    [Requirement("SHARED-DOC-029")]
    [Requirement("RH8107-006")]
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
    [DataRow("/// {|RH8107:<returns>First</returns>|}\n/// {|RH8107:<returns / the file\n/// and the folder|}\n/// {|RH8107:<returns/>|}\n/// <remarks>Text</remarks>", "/// {|RH8107:<returns / the file\n/// and the folder|}\n/// <remarks>Text</remarks>")]
    [DataRow("/// {|RH8107:<returns>Outer {|RH8107:<returns / the file|}</returns>|}\n/// {|RH8107:<returns / the folder|}\n/// <remarks>Text</remarks>", "/// {|RH8107:<returns / the folder|}\n/// <remarks>Text</remarks>")]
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
    [DataRow("/** <summary>S</summary>{|RH8107:<returns>|}*/")]
    [DataRow("/** {|RH8107:<returns>|}*/")]
    [DataRow("/** <remarks>{|RH8107:<returns>|}*/")]
    [DataRow("/**\n * <summary>S</summary>\n * {|RH8107:<returns\n * id=\"1\">|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8107:<returns>{|RH8107:<returns>|}|}*/")]
    [Requirement("SHARED-DOC-017")]
    [Requirement("RH8107-007")]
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
    [Requirement("RH8107-007")]
    public async Task VerifyNoCodeFixForStartTagWithWhiteSpaceInFrontOfCommentEnd()
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(CreateMethodWithComment("/** <summary>S</summary>{|RH8107:<returns> |}*/"));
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
            await VerifyCodeFixWithEndOfLine(CreateMethodWithComment("/** <summary>S</summary>{|RH8107:<returns/>|}*/"),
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
    [DataRow("/** <summary>S</summary> {|RH8107:<returns>A</returns>|}{|RH8107:<returns>|}*/", "/** <summary>S</summary>{|RH8107:<returns>|}*/")]
    [DataRow("/** <summary>S</summary>{|RH8107:<returns>{|RH8107:<returns/>|}|}*/", "/** <summary>S</summary>{|RH8107:<returns>|}*/")]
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

                              internal class TestClass
                              {
                                  /// <summary>Runs the method.</summary>
                                  /// {|#0:<returns>Nothing.</returns>|}
                                  internal void TestMethod()
                                  {
                                  }

                                  /// <summary>Runs the other method.</summary>{|#1:<returns>Nothing.</returns>|}
                                  internal void TestOtherMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       /// <summary>Runs the method.</summary>
                                       internal void TestMethod()
                                       {
                                       }

                                       /// <summary>Runs the other method.</summary>
                                       internal void TestOtherMethod()
                                       {
                                       }
                                   }
                                   """;

        // Verifies multiple returns tags are detected and fixed together
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8107VoidReturnValueMustNotBeDocumentedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}