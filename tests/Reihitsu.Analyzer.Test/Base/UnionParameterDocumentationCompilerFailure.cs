using Microsoft.CodeAnalysis.Testing;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Under the default documentation mode, the compiler's documentation comment writer fails on a union whose
/// documentation comment holds a <c>&lt;param&gt;</c> or <c>&lt;paramref&gt;</c> element: it reports CS1569, "Error
/// writing to XML documentation file", with the message of a <see cref="System.NullReferenceException"/> thrown inside
/// the compiler. The failure is a compiler defect, not an outcome of the analyzer under test, and CS1569 has no location
/// and a message the compiler does not own, so a test cannot expect it reliably
/// </summary>
internal static class UnionParameterDocumentationCompilerFailure
{
    #region Methods

    /// <summary>
    /// Turns off the verification of compiler diagnostics for a test whose union documentation holds a parameter element
    /// under the default documentation mode, where CS1569 would fail the test. A test that applies
    /// <see cref="Microsoft.CodeAnalysis.DocumentationMode.Parse"/> does not hit the failure and keeps verifying them
    /// </summary>
    /// <param name="test">The test to configure</param>
    internal static void IgnoreCompilerDiagnostics(AnalyzerTest<DefaultVerifier> test)
    {
        test.CompilerDiagnostics = CompilerDiagnostics.None;
    }

    #endregion // Methods
}