using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests which embedded statements <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer"/> reports, and the
/// Fix All of <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzerTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the unbraced body of each of the seven statements is reported on the line of its header, and that the
    /// bodies of <c>if</c> and <c>else</c>, a body below its header, and a block are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    [Requirement("RH5120-003")]
    public async Task BodiesOfTheSevenOwnersAreReported()
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(bool a, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:c--;|}
                                        for (;;) {|RH5120:c--;|}
                                        foreach (var x in xs) {|RH5120:c += x;|}
                                        foreach (var (x, y) in new (int, int)[1]) {|RH5120:c += x;|}
                                        lock (this) {|RH5120:c--;|}
                                        using (var s = new MemoryStream()) {|RH5120:c--;|}
                                        fixed (int* p = xs) {|RH5120:c--;|}
                                        do {|RH5120:c--;|} while (a);
                                        if (a) c++; else c--;
                                        while (a)
                                            c--;
                                        while (a) { c--; }
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that the bodies of an <c>await foreach</c> and an <c>await using</c> are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    public async Task BodiesOfTheAwaitFormsAreReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(IAsyncEnumerable<int> xs, IAsyncDisposable d, int c)
                                    {
                                        await foreach (var x in xs) {|RH5120:c += x;|}
                                        await using (d) {|RH5120:c--;|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an <c>if</c> and a <c>try</c> are reported like a call, also behind a label, behind a header that spans
    /// lines, and behind a comment on the line, and that a line break inside a comment ends the header line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    public async Task KindOfTheBodyAndCodeAroundTheHeaderDoNotMatter()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while (a) {|RH5120:if (c > 0) { c--; }|}
                                        while (a) {|RH5120:try { c--; } finally { c++; }|}
                                        L: while (a) {|RH5120:c--;|}
                                        while (a
                                               && b) {|RH5120:c--;|}
                                        while (a) /* x */ {|RH5120:c--;|}
                                        while (a) /* x
                                            y */ c--;
                                        if (a) goto L;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a body that a line break separates from its header is not reported, also behind a comment at the end of
    /// the header line, across a directive, and when the <c>while</c> of a <c>do</c> stands behind the body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    public async Task BodyBelowItsHeaderIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) // x
                                            c--;
                                        while (a) /** x */
                                            c--;
                                        while (a)
                                #pragma warning disable CS0168
                                            c--;
                                #pragma warning restore CS0168
                                        while (a)
                                #if !X
                                            c--;
                                #else
                                            c++;
                                #endif
                                        do
                                            c--; while (a);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the body is reported for an owner in a switch section, in the body of a lambda, and behind another
    /// statement on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    public async Task OwnerIsReportedWhereverItStands()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        switch (c)
                                        {
                                            case 1: while (a) {|RH5120:c--;|} break;
                                        }
                                        System.Action f = () =>
                                                          {
                                                              lock (xs) {|RH5120:c--;|}
                                                          };
                                        c++; while (b) {|RH5120:c--;|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the body is reported for an owner that is a top-level statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-001")]
    public async Task OwnerAmongTopLevelStatementsIsReported()
    {
        const string testData = """
                                var c = 9;
                                while (c > 5) {|RH5120:c--;|}
                                """;

        await Verify(testData, test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a body that is only <c>;</c> is not reported, whatever stands between it and the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-002")]
    public async Task EmptyStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (c++ < 5) ;
                                        while (c++ < 9);
                                        while (c++ < 12) /* x */ ;
                                        do ; while (c++ < 15);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested owner is judged on its own and that each diagnostic covers the whole statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-003")]
    public async Task EachNestedBodyIsReportedOnItsWholeStatement()
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    void M(int c)
                                    {
                                        using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream()) {|RH5120:c--;|}|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a body in an interpolation of a non-verbatim string is not reported in C# 10, also with a verbatim string
    /// in between
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-007")]
    public async Task NonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string V(bool b, int c) => $"{$@"{F(() => { while (b) c--; return c; })}"}";

                                    string M(bool b, int c) => $"a {F(() => { while (b) c--; return c; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that a body in an interpolation of a non-verbatim string is reported in C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-007")]
    public async Task NonVerbatimInterpolationIsReportedInCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b, int c) => $"a {F(() => { while (b) {|RH5120:c--;|} return c; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that a body in an interpolation of a verbatim string is reported in C# 10 and in C# 11
    /// </summary>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(LanguageVersion.CSharp10)]
    [DataRow(LanguageVersion.CSharp11)]
    [Requirement("RH5120-007")]
    public async Task VerbatimInterpolationIsReportedInEveryLanguageVersion(LanguageVersion languageVersion)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(bool b, int c) => $@"a {F(() => { while (b) {|RH5120:c--;|} return c; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(languageVersion)));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|#0:while (b) {|#1:c--;|}|}
                                        do {|#2:c--;|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             while (b)
                                                 c--;
                                         do
                                             c--;
                                         while (a);
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}