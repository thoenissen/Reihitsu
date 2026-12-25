using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4115LocalVariableCasingAnalyzer"/> and <see cref="RH4115LocalVariableCasingCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH4115LocalVariableCasingAnalyzerTests : BatchCodeFixTestsBase<RH4115LocalVariableCasingAnalyzer, RH4115LocalVariableCasingCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported for local variables that are not camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticsForLocalVariableAndReferenceAreFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load()
                                        {
                                            int {|#0:ResultCount|} = 42;

                                            return ResultCount;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public int Load()
                                         {
                                             int resultCount = 42;

                                             return resultCount;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported for camelCase local variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    public async Task VerifyNoDiagnosticsForCamelCaseLocalVariable()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load()
                                        {
                                            int resultCount = 42;

                                            return resultCount;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies multiple local variables in a single declaration can produce multiple diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    public async Task VerifyDiagnosticsForMultipleLocalVariables()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public void Load()
                                        {
                                            int {|#0:ResultCount|} = 42, {|#1:RetryCount|} = 2;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a foreach variable that is not camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForForEachVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load(int[] values)
                                        {
                                            var result = 0;

                                            foreach (var {|#0:CurrentValue|} in values)
                                            {
                                                result += CurrentValue;
                                            }

                                            return result;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public int Load(int[] values)
                                         {
                                             var result = 0;

                                             foreach (var currentValue in values)
                                             {
                                                 result += currentValue;
                                             }

                                             return result;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a for-initializer variable that is not camelCase and that references are
    /// renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForForInitializerVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public void Load()
                                        {
                                            for (var {|#0:CurrentIndex|} = 0; CurrentIndex < 2; CurrentIndex++)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public void Load()
                                         {
                                             for (var currentIndex = 0; currentIndex < 2; currentIndex++)
                                             {
                                             }
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a using-statement variable that is not camelCase and that references are
    /// renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForUsingStatementVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                using System.IO;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public long Load()
                                        {
                                            using (var {|#0:DataStream|} = new MemoryStream())
                                            {
                                                return DataStream.Length;
                                            }
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.IO;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public long Load()
                                         {
                                             using (var dataStream = new MemoryStream())
                                             {
                                                 return dataStream.Length;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a fixed-statement variable that is not camelCase and that references are
    /// renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForFixedStatementVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public unsafe char Load(string value)
                                        {
                                            fixed (char* {|#0:ValuePointer|} = value)
                                            {
                                                return *ValuePointer;
                                            }
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public unsafe char Load(string value)
                                         {
                                             fixed (char* valuePointer = value)
                                             {
                                                 return *valuePointer;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     AllowUnsafe,
                     Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for an out variable that is not camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForOutVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load()
                                        {
                                            int.TryParse("42", out var {|#0:ResultCount|});

                                            return ResultCount;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public int Load()
                                         {
                                             int.TryParse("42", out var resultCount);

                                             return resultCount;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a pattern variable that is not camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForPatternVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load(object value)
                                        {
                                            if (value is int {|#0:ResultCount|})
                                            {
                                                return ResultCount;
                                            }

                                            return 0;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public int Load(object value)
                                         {
                                             if (value is int resultCount)
                                             {
                                                 return resultCount;
                                             }

                                             return 0;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported for a catch variable that is not camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-003")]
    public async Task VerifyDiagnosticForCatchVariableAndReferenceIsFixed()
    {
        const string testCode = """
                                using System;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public string Load()
                                        {
                                            try
                                            {
                                                throw new InvalidOperationException();
                                            }
                                            catch (InvalidOperationException {|#0:CaughtException|})
                                            {
                                                return CaughtException.Message;
                                            }
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public string Load()
                                         {
                                             try
                                             {
                                                 throw new InvalidOperationException();
                                             }
                                             catch (InvalidOperationException caughtException)
                                             {
                                                 return caughtException.Message;
                                             }
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies deconstruction variables remain the responsibility of RH4117
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-002")]
    public async Task VerifyNoDiagnosticsForDeconstructionVariables()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public void Load()
                                        {
                                            var (ResultCount, RetryCount) = (42, 2);
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a local variable named <c>_</c> is not reported in a declaration statement, a foreach statement, a catch
    /// declaration, and a using declaration, while a name that only starts with <c>_</c> is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-004")]
    public async Task LocalNamedDiscardIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        int _ = 42;
                                        int {|RH4115:_count|} = 0;
                                    }

                                    void N(int[] values)
                                    {
                                        foreach (var _ in values)
                                        {
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception _)
                                        {
                                        }
                                    }

                                    void O()
                                    {
                                        using var _ = (IDisposable)null;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a local variable named <c>_</c> is not reported in the initializer of a for statement, a using statement,
    /// and a fixed statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-004")]
    public async Task LocalNamedDiscardIsNotReportedInForUsingAndFixedStatements()
    {
        const string testCode = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(int[] values)
                                    {
                                        for (int _ = 0; ;)
                                        {
                                            break;
                                        }

                                        using (var _ = new StringReader(""))
                                        {
                                        }

                                        fixed (int* _ = values)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies an unrelated compiler error elsewhere in the document does not suppress a safe rename
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UnrelatedDocumentCompilerErrorDoesNotSuppressSafeRename()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    MissingType ExistingError;

                                    void Method()
                                    {
                                        int BadName = 1;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<VariableDeclaratorSyntax>()
                                                               .Single(declarator => declarator.Identifier.ValueText == "BadName")
                                                               .Identifier
                                                               .GetLocation());

        Assert.HasCount(1, actions);
    }

    /// <summary>
    /// Verifies an existing target in the same declaration space refuses an ordinary action regardless of source order or line ending
    /// </summary>
    /// <param name="targetBefore">Whether the existing target precedes the diagnosed declaration</param>
    /// <param name="carriageReturnLineFeed">Whether the source uses carriage-return/line-feed endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public async Task SameScopeExistingTargetRefusesOrdinaryActionInEitherOrder(bool targetBefore, bool carriageReturnLineFeed)
    {
        var testCode = CreateSameScopeExistingTargetSource(targetBefore);

        if (carriageReturnLineFeed)
        {
            testCode = NormalizeToCarriageReturnLineFeed(testCode);
        }

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<VariableDeclaratorSyntax>()
                                                               .Single(declarator => declarator.Identifier.ValueText == "BadName")
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies an existing target in the same declaration space remains unchanged under Fix All regardless of source order or line ending
    /// </summary>
    /// <param name="targetBefore">Whether the existing target precedes the diagnosed declaration</param>
    /// <param name="carriageReturnLineFeed">Whether the source uses carriage-return/line-feed endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public async Task SameScopeExistingTargetRemainsUnchangedUnderFixAll(bool targetBefore, bool carriageReturnLineFeed)
    {
        var testCode = CreateSameScopeExistingTargetSource(targetBefore);

        if (carriageReturnLineFeed)
        {
            testCode = NormalizeToCarriageReturnLineFeed(testCode);
        }

        var (fixedSource, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAsync(testCode);

        Assert.HasCount(1, initialAnalyzerDiagnostics);
        Assert.AreEqual(testCode, fixedSource);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies the custom provider retains the three scopes supported by the prior batch provider
    /// </summary>
    [TestMethod]
    public void FixAllProviderSupportsDocumentProjectAndSolutionScopes()
    {
        var provider = new RH4115LocalVariableCasingCodeFixProvider();
        var scopes = provider.GetFixAllProvider().GetSupportedFixAllScopes().ToArray();

        Assert.AreSequenceEqual(new[] { FixAllScope.Document, FixAllScope.Project, FixAllScope.Solution }, scopes);
    }

    /// <summary>
    /// Verifies Project Fix All retrieves and applies diagnostics from every document in the project
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task ProjectFixAllAppliesUniqueRenamesAcrossDocuments()
    {
        const string firstSource = """
                                   internal class FirstClass
                                   {
                                       int Method()
                                       {
                                           int BadName = 1;

                                           return BadName;
                                       }
                                   }
                                   """;
        const string secondSource = """
                                    internal class SecondClass
                                    {
                                        int Method()
                                        {
                                            int OTHER_NAME = 2;

                                            return OTHER_NAME;
                                        }
                                    }
                                    """;
        const string firstFixedSource = """
                                        internal class FirstClass
                                        {
                                            int Method()
                                            {
                                                int badName = 1;

                                                return badName;
                                            }
                                        }
                                        """;
        const string secondFixedSource = """
                                         internal class SecondClass
                                         {
                                             int Method()
                                             {
                                                 int otherName = 2;

                                                 return otherName;
                                             }
                                         }
                                         """;

        var (fixedSources, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAcrossSolutionAsync(FixAllScope.Project,
                                                                                                                                          [
                                                                                                                                              firstSource,
                                                                                                                                              secondSource
                                                                                                                                          ]);

        Assert.HasCount(2, initialAnalyzerDiagnostics);
        Assert.AreSequenceEqual(new[] { firstFixedSource, secondFixedSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies Solution Fix All retrieves and applies diagnostics from every project in the solution
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task SolutionFixAllAppliesUniqueRenamesAcrossProjects()
    {
        const string firstSource = """
                                   internal class FirstClass
                                   {
                                       int Method()
                                       {
                                           int BadName = 1;

                                           return BadName;
                                       }
                                   }
                                   """;
        const string secondSource = """
                                    internal class SecondClass
                                    {
                                        int Method()
                                        {
                                            int OTHER_NAME = 2;

                                            return OTHER_NAME;
                                        }
                                    }
                                    """;
        const string firstFixedSource = """
                                        internal class FirstClass
                                        {
                                            int Method()
                                            {
                                                int badName = 1;

                                                return badName;
                                            }
                                        }
                                        """;
        const string secondFixedSource = """
                                         internal class SecondClass
                                         {
                                             int Method()
                                             {
                                                 int otherName = 2;

                                                 return otherName;
                                             }
                                         }
                                         """;

        var (fixedSources, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAcrossSolutionAsync(FixAllScope.Solution,
                                                                                                                                          [firstSource],
                                                                                                                                          [secondSource]);

        Assert.HasCount(2, initialAnalyzerDiagnostics);
        Assert.AreSequenceEqual(new[] { firstFixedSource, secondFixedSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a top-level type rename is refused when the normalized target exists in another document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeCollisionAcrossDocumentsIsRefused()
    {
        const string source = "internal class badName { }";
        const string conflictingSource = "internal class BadName { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 conflictingSource);

        Assert.AreEqual(0, actionCount);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies an unrelated compiler error in another document does not suppress a safe top-level type rename
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeRenameIgnoresUnrelatedDocumentError()
    {
        const string source = "internal class badName { }";
        const string unrelatedErrorSource = "internal class Broken { MissingType Value; }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 unrelatedErrorSource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "internal class BadName { }", unrelatedErrorSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.HasCount(1, compilerErrors);
        Assert.AreEqual("CS0246", compilerErrors[0].Id);
    }

    /// <summary>
    /// Verifies top-level types with the same normalized name but different arity can coexist
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeRenameAllowsDifferentArity()
    {
        const string source = "internal class badName<T> { }";
        const string differentAritySource = "internal class BadName<TFirst, TSecond> { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 differentAritySource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "internal class BadName<T> { }", differentAritySource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a file-local type with the normalized target in another document does not create a collision
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeRenameAllowsFileLocalTargetInAnotherDocument()
    {
        const string source = "internal class badName { }";
        const string fileLocalSource = "file class BadName { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 fileLocalSource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "internal class BadName { }", fileLocalSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a top-level type rename is refused when its normalized target is an existing namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeRenameToNamespaceAcrossDocumentsIsRefused()
    {
        const string source = "internal class badName { }";
        const string conflictingSource = "namespace BadName { internal class SecondClass { } }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 conflictingSource);

        Assert.AreEqual(0, actionCount);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies Project Fix All refuses a cross-document top-level type collision
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task TopLevelTypeCollisionAcrossDocumentsIsRefusedByProjectFixAll()
    {
        const string source = "internal class badName { }";
        const string conflictingSource = "internal class BadName { }";

        var (fixedSources, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                           new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                           source,
                                                                                                                                           conflictingSource);

        Assert.HasCount(1, initialAnalyzerDiagnostics);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a named-namespace type rename is refused when the normalized target exists in another document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeCollisionAcrossDocumentsIsRefused()
    {
        const string source = "namespace Common;\ninternal class badName { }";
        const string conflictingSource = "namespace Common;\ninternal class BadName { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 conflictingSource);

        Assert.AreEqual(0, actionCount);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies Project Fix All refuses a cross-document type collision within a named namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeCollisionAcrossDocumentsIsRefusedByProjectFixAll()
    {
        const string source = "namespace Common;\ninternal class badName { }";
        const string conflictingSource = "namespace Common;\ninternal class BadName { }";

        var (fixedSources, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                           new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                           source,
                                                                                                                                           conflictingSource);

        Assert.HasCount(1, initialAnalyzerDiagnostics);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies an error in another declaration of the same namespace does not suppress a safe type rename
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeRenameIgnoresUnrelatedDocumentError()
    {
        const string source = "namespace Common;\ninternal class badName { }";
        const string unrelatedErrorSource = "namespace Common;\ninternal class Broken { MissingType Value; }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 unrelatedErrorSource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "namespace Common;\ninternal class BadName { }", unrelatedErrorSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.HasCount(1, compilerErrors);
        Assert.AreEqual("CS0246", compilerErrors[0].Id);
    }

    /// <summary>
    /// Verifies named-namespace types with the same normalized name but different arity can coexist
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeRenameAllowsDifferentArity()
    {
        const string source = "namespace Common;\ninternal class badName<T> { }";
        const string differentAritySource = "namespace Common;\ninternal class BadName<TFirst, TSecond> { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 differentAritySource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "namespace Common;\ninternal class BadName<T> { }", differentAritySource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a file-local normalized target in another declaration of a named namespace does not collide
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeRenameAllowsFileLocalTargetInAnotherDocument()
    {
        const string source = "namespace Common;\ninternal class badName { }";
        const string fileLocalSource = "namespace Common;\nfile class BadName { }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 fileLocalSource);

        Assert.AreEqual(1, actionCount);
        Assert.AreSequenceEqual(new[] { "namespace Common;\ninternal class BadName { }", fileLocalSource }, fixedSources);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a named-namespace type rename is refused when its normalized target is a nested source namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NamedNamespaceTypeRenameToNamespaceAcrossDocumentsIsRefused()
    {
        const string source = "namespace Common;\ninternal class badName { }";
        const string conflictingSource = "namespace Common.BadName { internal class SecondClass { } }";

        var (actionCount, fixedSources, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyOrdinaryFixAcrossDocumentsAsync(new RH4002ClassNameCasingAnalyzer(),
                                                                                                                                 new RH4002ClassNameCasingCodeFixProvider(),
                                                                                                                                 source,
                                                                                                                                 conflictingSource);

        Assert.AreEqual(0, actionCount);
        Assert.AreSequenceEqual(new[] { source, conflictingSource }, fixedSources);
        Assert.HasCount(1, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies a local-variable casing fix does not introduce a duplicate declaration in a nested block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LocalRenameDoesNotProduceDuplicateDeclaration()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public void Load()
                                        {
                                            int badName = 0;

                                            {
                                                int BadName = 1;
                                            }
                                        }
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<VariableDeclaratorSyntax>()
                                                               .Single(declarator => declarator.Identifier.ValueText == "BadName")
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies collisions are refused for each declaration-node form supported by RH4115
    /// </summary>
    /// <param name="declaration">Declaration that would collide with the enclosing local</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("foreach (var BadName in new int[0]) { }")]
    [DataRow("if (new object() is int BadName) { }")]
    [DataRow("try { } catch (System.Exception BadName) { }")]
    public async Task CollisionIsRefusedForSupportedLocalDeclarationForms(string declaration)
    {
        var testCode = $$"""
                         internal class TestClass
                         {
                             void Method()
                             {
                                 int badName = 0;
                                 {{declaration}}
                             }
                         }
                         """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                   root => root.DescendantTokens()
                                                               .Single(token => token.ValueText == "BadName")
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies multiple colliding diagnostics are refused independently
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MultipleCollidingDiagnosticsAreRefusedIndependently()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int firstName = 0;
                                        int secondName = 0;

                                        {
                                            int FirstName = 1;
                                            int SecondName = 2;
                                        }
                                    }
                                }
                                """;

        foreach (var identifier in new[] { "FirstName", "SecondName" })
        {
            var actions = await GetCodeFixActionsAsync(testCode,
                                                       RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                       root => root.DescendantTokens()
                                                                   .Single(token => token.ValueText == identifier)
                                                                   .GetLocation());

            Assert.IsEmpty(actions);
        }
    }

    /// <summary>
    /// Verifies diagnostics that normalize to one shared target are refused as a group by Fix All
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DuplicateNormalizedTargetGroupIsRefusedBeforeFixAll()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int BadName = 1;
                                        int BAD_NAME = 2;
                                    }
                                }
                                """;

        var (fixedSource, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAsync(testCode);

        Assert.HasCount(2, initialAnalyzerDiagnostics);
        Assert.AreEqual(testCode, fixedSource);
        Assert.HasCount(2, postFixAnalyzerDiagnostics);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies equal normalized targets in independent sibling declaration spaces remain fixable together
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    public async Task DuplicateNormalizedTargetsInSiblingScopesRemainFixableTogether()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    void Method(bool condition)
                                    {
                                        if (condition)
                                        {
                                            int BadName = 1;
                                        }

                                        if (!condition)
                                        {
                                            int BAD_NAME = 2;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     void Method(bool condition)
                                     {
                                         if (condition)
                                         {
                                             int badName = 1;
                                         }

                                         if (!condition)
                                         {
                                             int badName = 2;
                                         }
                                     }
                                 }
                                 """;

        var (fixedSource, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAsync(testCode);

        Assert.HasCount(2, initialAnalyzerDiagnostics);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.AreEqual(fixedCode, fixedSource);
        Assert.IsEmpty(compilerErrors);
    }

    /// <summary>
    /// Verifies distinct normalized targets remain fixable together in one Fix All iteration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task UniqueNormalizedTargetsRemainFixableTogether()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                    int Method()
                                    {
                                        int {|#0:BadName|} = 1;
                                        int {|#1:OTHER_NAME|} = 2;

                                        return BadName + OTHER_NAME;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class TestClass
                                 {
                                     int Method()
                                     {
                                         int badName = 1;
                                         int otherName = 2;

                                         return badName + otherName;
                                     }
                                 }
                                 """;

        var plainTestCode = testCode.Replace("{|#0:", string.Empty)
                                    .Replace("{|#1:", string.Empty)
                                    .Replace("|}", string.Empty);
        var (fixedSource, initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors) = await ApplyFixAllAsync(plainTestCode);

        Assert.HasCount(2, initialAnalyzerDiagnostics);
        Assert.IsEmpty(postFixAnalyzerDiagnostics);
        Assert.AreEqual(fixedCode, fixedSource);
        Assert.IsEmpty(compilerErrors, string.Join(Environment.NewLine, compilerErrors));

        await Verify(testCode,
                     fixedCode,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies every local declaration form of the rule is reported once per variable, while camelCase names and a catch clause without a variable are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    public async Task LocalVariablesOfEveryDeclarationFormAreChecked()
    {
        const string testCode = """
                                using System;
                                using System.IO;

                                class C
                                {
                                    unsafe void M(object input, int[] values, (int, int) pair)
                                    {
                                        int {|RH4115:Count|} = 1, total = 2;
                                        using var {|RH4115:Stream|} = new MemoryStream();

                                        for (int {|RH4115:Index|} = 0; Index < 1; Index++)
                                        {
                                        }

                                        foreach (var {|RH4115:Item|} in values)
                                        {
                                        }

                                        using (var {|RH4115:Reader|} = new StringReader(""))
                                        {
                                        }

                                        fixed (int* {|RH4115:Pointer|} = values)
                                        {
                                        }

                                        int.TryParse("1", out var {|RH4115:Parsed|});

                                        if (input is int {|RH4115:Number|})
                                        {
                                        }

                                        if (input is string { Length: var {|RH4115:Size|} })
                                        {
                                        }

                                        if (input is string { Length: > 0 } {|RH4115:Text|})
                                        {
                                        }

                                        if (pair is (1, 2) {|RH4115:Both|})
                                        {
                                        }

                                        if (values is [_, _] {|RH4115:Items|})
                                        {
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception {|RH4115:Error|})
                                        {
                                        }
                                        catch
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies designations in switch cases, switch expression arms, slice patterns, await foreach, and field and constructor initializers are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    public async Task DesignationsInSwitchesInitializersAndSlicePatternsAreChecked()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class Base
                                {
                                    public Base(int value)
                                    {
                                    }
                                }

                                class C : Base
                                {
                                    private static bool _parsed = int.TryParse("1", out var {|RH4115:Parsed|});

                                    C()
                                        : base(int.TryParse("2", out var {|RH4115:Initial|}) ? Initial : 0)
                                    {
                                    }

                                    async Task M(object input, int[] values, IAsyncEnumerable<int> stream)
                                    {
                                        switch (input)
                                        {
                                            case long {|RH4115:Big|}:
                                                break;
                                        }

                                        var text = input switch
                                                   {
                                                       int {|RH4115:Number|} => Number.ToString(),
                                                       _ => string.Empty,
                                                   };

                                        await foreach (var {|RH4115:Element|} in stream)
                                        {
                                        }

                                        if (values is [_, .. var {|RH4115:Rest|}])
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the variables of a var deconstruction are not reported, both as the target of an assignment and in a foreach statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-002")]
    public async Task VariablesOfVarDeconstructionsAreNotChecked()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M((int, int) pair, List<(int, int)> pairs)
                                    {
                                        var (First, Second) = pair;

                                        foreach (var (Key, Value) in pairs)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix renames local variables and every reference to them to the derived camelCase name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-003")]
    public async Task FixRenamesLocalVariablesAndTheirReferencesToCamelCase()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int[] values)
                                    {
                                        var {|RH4115:Total|} = 0;

                                        foreach (var {|RH4115:Current_Value|} in values)
                                        {
                                            Total += Current_Value;
                                        }

                                        return Total;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int[] values)
                                     {
                                         var total = 0;

                                         foreach (var currentValue in values)
                                         {
                                             total += currentValue;
                                         }

                                         return total;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a local variable keeps its diagnostic but gets no fix when an excluded <c>#if</c> branch references it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenAnExcludedBranchReferencesTheLocalVariable()
    {
        const string testCode = """
                                public class C
                                {
                                    public int M()
                                    {
                                        var {|RH4115:Total|} = 1;

                                #if NEVER
                                        Total++;
                                #endif

                                        return Total;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a local variable keeps its diagnostic but gets no fix when its new name would hide a field that an unqualified
    /// reference in the method binds to today
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenTheNewNameWouldHideAFieldUsedUnqualified()
    {
        const string testCode = """
                                public class Counter
                                {
                                    private int total;

                                    public int Add(int amount)
                                    {
                                        int {|RH4115:Total|} = amount;

                                        total = total + Total;

                                        return total;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that the fix writes a leading acronym of the variable name in lowercase
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-006")]
    [Requirement("RH4115-003")]
    public async Task FixWritesALeadingAcronymInLowercase()
    {
        const string testCode = """
                                class C
                                {
                                    int M()
                                    {
                                        var {|RH4115:HTTPClient|} = 1;
                                        var {|RH4115:URLs|} = 2;

                                        return HTTPClient + URLs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M()
                                     {
                                         var httpClient = 1;
                                         var urLs = 2;

                                         return httpClient + urLs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no fix is offered when the derived name is a reserved keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-013")]
    [Requirement("RH4115-003")]
    public async Task NoFixIsOfferedWhenTheDerivedNameIsAReservedKeyword()
    {
        const string testCode = """
                                class C
                                {
                                    string M()
                                    {
                                        var {|RH4115:String|} = "a";

                                        return String;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered when the derived name is <c>await</c> inside an async lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-013")]
    public async Task NoFixIsOfferedWhenTheDerivedNameIsAwaitInsideAnAsyncLambda()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    Func<Task<int>> M()
                                    {
                                        return async () =>
                                               {
                                                   var {|RH4115:Await|} = 1;
                                                   await Task.Yield();

                                                   return Await;
                                               };
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that no fix is offered when a reference inside a query expression would need the verbatim prefix, although the
    /// declaration would not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-013")]
    public async Task NoFixIsOfferedWhenAReferenceInsideAQueryExpressionWouldNeedTheVerbatimPrefix()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    IEnumerable<int> M(int[] xs)
                                    {
                                        var {|RH4115:Select|} = 1;

                                        return from x in xs select Select;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that the fix renames a variable to a contextual keyword that is written without the verbatim prefix at the
    /// declaration and at every reference
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-013")]
    [Requirement("RH4115-003")]
    public async Task FixRenamesToAContextualKeywordThatNeedsNoVerbatimPrefix()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M()
                                    {
                                        var {|RH4115:Yield|} = 1;
                                        var {|RH4115:Dynamic|} = 2;
                                        var {|RH4115:Async|} = 3;

                                        yield return Yield + Dynamic + Async;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     IEnumerable<int> M()
                                     {
                                         var yield = 1;
                                         var dynamic = 2;
                                         var async = 3;

                                         yield return yield + dynamic + async;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies local constants are not reported, whatever their name, while a local variable without <c>const</c> next to
    /// them is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-005")]
    public async Task LocalConstantsAreNotChecked()
    {
        const string testCode = """
                                class C
                                {
                                    int M()
                                    {
                                        const int MaxValue = 3, Max_Count = 4;
                                        int {|RH4115:Total|} = MaxValue + Max_Count;

                                        return Total;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies local constants in a constructor, a local function, a lambda, an anonymous method, and a switch section are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-005")]
    public async Task LocalConstantsAreNotCheckedInAnyContainer()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    C()
                                    {
                                        const int Initial = 0;
                                        Action a = delegate { const int Delay = Initial; };
                                    }

                                    int M(int value)
                                    {
                                        int Local()
                                        {
                                            const int Limit = 1;

                                            return Limit;
                                        }

                                        Func<int> f = () =>
                                        {
                                            const int Step = 2;

                                            return Step;
                                        };

                                        switch (value)
                                        {
                                            case 1:
                                                const int Offset = 3;

                                                return Offset;
                                        }

                                        return Local() + f();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no variable of a deconstruction is reported, whether it is declared by a parenthesized designation, inside a
    /// tuple on the left of a deconstruction or of a foreach statement, or by a deconstruction pattern
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-002")]
    public async Task VariablesOfEveryDeconstructionFormAreNotChecked()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M((int, int) pair, (object, object) objects, List<(int, int)> pairs)
                                    {
                                        var (First, Second) = pair;
                                        (var Third, var Fourth) = pair;
                                        (int Fifth, var (Sixth, Seventh)) = (1, pair);

                                        foreach (var (Key, Value) in pairs)
                                        {
                                        }

                                        foreach ((var Name, var Count) in pairs)
                                        {
                                        }

                                        if (pair is var (Left, Right))
                                        {
                                        }

                                        if (objects is (var Item, int Number))
                                        {
                                        }

                                        if (objects is (int Positive and > 0, _))
                                        {
                                        }

                                        if (objects is (string { Length: > 0 } Text, { } Any))
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies pattern variables outside a deconstruction stay reported: the variable that names a whole pattern, a property
    /// pattern variable inside a positional pattern, and a simple pattern variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-002")]
    public async Task PatternVariablesOutsideADeconstructionAreReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(object input, (int, int) pair, (string, int) named)
                                    {
                                        if (pair is (1, 2) {|RH4115:Both|})
                                        {
                                        }

                                        if (named is ({ Length: var {|RH4115:Size|} }, _))
                                        {
                                        }

                                        if (input is int {|RH4115:Number|})
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the deconstruction variables of nested tuples, nested designations, typed, named, nested, and wrapped
    /// positional subpatterns, positional patterns inside property and list patterns, and switch statements and switch
    /// expressions are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-002")]
    public async Task DeconstructionVariablesInNestedAndSwitchPositionsAreNotChecked()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                record Point(int X, int Y);

                                class Holder
                                {
                                    public (int, int) Pair { get; set; }
                                }

                                class C
                                {
                                    int M((int, int) pair, (object, object) objects, ((int, int), int) nested, (int[], int) withList, Point point, Holder holder, (int, int)[] pairs, int existing)
                                    {
                                        ((var First, var Second), var Third) = nested;
                                        (existing, var Fourth) = pair;

                                        foreach ((var Name, (var Low, var High)) in new List<(int, (int, int))>())
                                        {
                                        }

                                        if (nested is var ((Left, Right), Last))
                                        {
                                        }

                                        if (nested is ((var Inner, var Outer), var Tail))
                                        {
                                        }

                                        if (point is Point(var PointX, var PointY))
                                        {
                                        }

                                        if (holder is { Pair: (var Key, _) })
                                        {
                                        }

                                        if (pairs is [(var Head, _), ..])
                                        {
                                        }

                                        if (objects is (Item1: var Named, _))
                                        {
                                        }

                                        if (objects is (> 0 and int Positive, _))
                                        {
                                        }

                                        if (objects is ((var Wrapped), (int Typed)))
                                        {
                                        }

                                        if (withList is ([_, _] Items, _))
                                        {
                                        }

                                        if (nested is ((1, 2) Matched, _))
                                        {
                                        }

                                        switch (objects)
                                        {
                                            case (var Start, var End):
                                                break;
                                        }

                                        return pair switch
                                        {
                                            var (Lower, Upper) => Lower + Upper,
                                        };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies pattern variables that receive no whole element of a positional pattern stay reported: a parenthesized
    /// top-level pattern, a list pattern element and slice, also inside a positional pattern, a property pattern variable,
    /// a whole-pattern variable, a var pattern, and an out variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4115-001")]
    [Requirement("RH4115-002")]
    public async Task PatternVariablesThatReceiveNoWholeElementAreReported()
    {
        const string testCode = """
                                class Holder
                                {
                                    public (int, int) Pair { get; set; }
                                }

                                class C
                                {
                                    void M(object input, (object, object) objects, (int[], int) withList, int[] values, Holder holder)
                                    {
                                        if (input is (var {|RH4115:Paren|}))
                                        {
                                        }

                                        if (values is [var {|RH4115:First|}, .. var {|RH4115:Rest|}])
                                        {
                                        }

                                        if (withList is ([var {|RH4115:Element|}, ..], _))
                                        {
                                        }

                                        if (holder is { Pair: var {|RH4115:Whole|} })
                                        {
                                        }

                                        if (objects is (var item, _) {|RH4115:Outer|})
                                        {
                                        }

                                        if (input is var {|RH4115:Value|})
                                        {
                                        }

                                        int.TryParse("1", out var {|RH4115:Parsed|});
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix keeps the name of an anonymous object member whose whole expression is the renamed local, while a
    /// member with a name of its own is only renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    [Requirement("RH4115-003")]
    public async Task FixKeepsTheNameOfAnAnonymousObjectMemberNamedAfterTheLocal()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    object M(int[] values)
                                    {
                                        var {|RH4115:Total|} = values.Sum();

                                        return values.Select(Value => new { Value, Total, Doubled = Value * 2 }).First();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     object M(int[] values)
                                     {
                                         var total = values.Sum();

                                         return values.Select(Value => new { Value, Total = total, Doubled = Value * 2 }).First();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix keeps the member name when the anonymous object's <c>ToString</c> result is the only observer of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheNameOfAnAnonymousObjectMemberThatToStringReads()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int[] values)
                                    {
                                        var {|RH4115:Total|} = values.Length;
                                        var o = new { Total };

                                        return o.ToString();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     string M(int[] values)
                                     {
                                         var total = values.Length;
                                         var o = new { Total = total };

                                         return o.ToString();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix keeps the name of an anonymous object member that is read by its name afterwards, so the read still
    /// compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheNameOfAnAnonymousObjectMemberReadByItsName()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int[] values)
                                    {
                                        var {|RH4115:Total|} = values.Length;
                                        var o = new { Total };

                                        return o.Total;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int[] values)
                                     {
                                         var total = values.Length;
                                         var o = new { Total = total };

                                         return o.Total;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix writes the member name and keeps the layout and the comments of a multi-line anonymous object, with
    /// both line endings, for the single fix of each local and for the fix of both
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheLayoutAndCommentsOfAMultiLineAnonymousObjectMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    object M(int[] values)
                                    {
                                        var {|RH4115:Total|} = values.Length;
                                        var {|RH4115:Count|} = 1;

                                        return new
                                               {
                                                   // The sum
                                                   Total,
                                                   // trailing
                                                   Count
                                                   /* last */
                                               };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     object M(int[] values)
                                     {
                                         var total = values.Length;
                                         var count = 1;

                                         return new
                                                {
                                                    // The sum
                                                    Total = total,
                                                    // trailing
                                                    Count = count
                                                    /* last */
                                                };
                                     }
                                 }
                                 """;

        const string totalFixedCode = """
                                      class C
                                      {
                                          object M(int[] values)
                                          {
                                              var total = values.Length;
                                              var Count = 1;

                                              return new
                                                     {
                                                         // The sum
                                                         Total = total,
                                                         // trailing
                                                         Count
                                                         /* last */
                                                     };
                                          }
                                      }
                                      """;

        const string countFixedCode = """
                                      class C
                                      {
                                          object M(int[] values)
                                          {
                                              var Total = values.Length;
                                              var count = 1;

                                              return new
                                                     {
                                                         // The sum
                                                         Total,
                                                         // trailing
                                                         Count = count
                                                         /* last */
                                                     };
                                          }
                                      }
                                      """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));

        // The source holds two diagnostics, so each single action is checked on its own, line endings included
        var plainSource = ConvertEndOfLine(RemoveMarkup(testCode), endOfLine);

        Assert.AreEqual(ConvertEndOfLine(totalFixedCode, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                     static root => GetLocalIdentifierLocation(root, "Total")));
        Assert.AreEqual(ConvertEndOfLine(countFixedCode, endOfLine),
                        await TryApplyCodeFixAtAsync(plainSource,
                                                     RH4115LocalVariableCasingAnalyzer.DiagnosticId,
                                                     static root => GetLocalIdentifierLocation(root, "Count")));
    }

    /// <summary>
    /// Verifies the fix keeps the member name in a nested anonymous object and in every anonymous object that names a
    /// member after the local
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheNameOfEveryAnonymousObjectMemberNamedAfterTheLocal()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int[] values)
                                    {
                                        var {|RH4115:Total|} = values.Length;
                                        var first = new { Outer = new { Total } };
                                        var second = new { Total, Text = Total.ToString() };

                                        return first.ToString() + second;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     string M(int[] values)
                                     {
                                         var total = values.Length;
                                         var first = new { Outer = new { Total = total } };
                                         var second = new { Total = total, Text = total.ToString() };

                                         return first.ToString() + second;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous object member whose name the compiler takes from another identifier than the renamed local
    /// gets no name written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixWritesNoNameForAMemberNamedAfterAnotherIdentifier()
    {
        const string testCode = """
                                class C
                                {
                                    string M()
                                    {
                                        var {|RH4115:Text|} = "abc";

                                        return new { Text.Length, Copy = Text }.ToString();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     string M()
                                     {
                                         var text = "abc";

                                         return new { text.Length, Copy = text }.ToString();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a tab in the document withholds the rename, although it lays out nothing, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabWithholdsTheRename(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                              →→int {|RH4115:Local|} = a;

                                      return Local;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the declaration of a local withholds the rename of the local
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfTheLocalWithholdsTheRename(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      int {|RH4115:Local|}=1; // one

                                      return Local;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Enables unsafe code for the verifier so fixed statements compile
    /// </summary>
    /// <param name="test">Test</param>
    private static void AllowUnsafe(CSharpCodeFixVerifierTest<RH4115LocalVariableCasingAnalyzer, RH4115LocalVariableCasingCodeFixProvider> test)
    {
        test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
    }

    /// <summary>
    /// Creates a same-scope local declaration pair whose diagnosed name normalizes to the existing target
    /// </summary>
    /// <param name="targetBefore">Whether the existing target precedes the diagnosed declaration</param>
    /// <returns>Source containing the declaration pair</returns>
    private static string CreateSameScopeExistingTargetSource(bool targetBefore)
    {
        var declarations = targetBefore
                               ? """
                                     int badName = 2;
                                     int BadName = 1;
                                 """
                               : """
                                     int BadName = 1;
                                     int badName = 2;
                                 """;

        return $$"""
                 internal class TestClass
                 {
                     void Method()
                     {
                 {{declarations}}
                     }
                 }
                 """;
    }

    /// <summary>
    /// Applies the provider's requested Fix All action to every supplied analyzer diagnostic
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="scope">Fix All scope</param>
    /// <returns>The fixed source, initial and post-fix analyzer diagnostics, and compiler errors after Fix All</returns>
    private static async Task<(string FixedSource, ImmutableArray<Diagnostic> InitialAnalyzerDiagnostics, ImmutableArray<Diagnostic> PostFixAnalyzerDiagnostics, ImmutableArray<Diagnostic> CompilerErrors)> ApplyFixAllAsync(string source,
                                                                                                                                                                                                                              FixAllScope scope = FixAllScope.Document)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var projectId = ProjectId.CreateNewId();
            var documentId = DocumentId.CreateNewId(projectId);
            var solution = workspace.CurrentSolution
                                    .AddProject(projectId, "TestProject", "TestProject", LanguageNames.CSharp)
                                    .WithProjectCompilationOptions(projectId, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                                    .AddMetadataReferences(projectId, HostMetadataReferences.Create())
                                    .AddDocument(documentId, "Test.cs", SourceText.From(source));
            var document = solution.GetDocument(documentId)
                               ?? throw new InvalidOperationException("Failed to create test document.");
            var compilation = await document.Project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test document.");
            var analyzerDiagnostics = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new RH4115LocalVariableCasingAnalyzer()))
                                                       .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                       .ConfigureAwait(false);
            var provider = new RH4115LocalVariableCasingCodeFixProvider();
            var context = new FixAllContext(document,
                                            provider,
                                            scope,
                                            provider.GetType().Name,
                                            provider.FixableDiagnosticIds,
                                            new TestFixAllDiagnosticProvider(solution, analyzerDiagnostics),
                                            CancellationToken.None);
            var action = await provider.GetFixAllProvider()
                                       .GetFixAsync(context)
                                       .ConfigureAwait(false)
                             ?? throw new InvalidOperationException("Failed to create the Fix All action.");

            Assert.AreEqual(provider.GetType().Name, action.EquivalenceKey);

            var operation = (await action.GetOperationsAsync(CancellationToken.None).ConfigureAwait(false)).OfType<ApplyChangesOperation>()
                                                                                                           .Single();
            var fixedDocument = operation.ChangedSolution.GetDocument(documentId)
                                    ?? throw new InvalidOperationException("Failed to get the fixed document.");
            var fixedCompilation = await fixedDocument.Project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                       ?? throw new InvalidOperationException("Failed to compile the fixed document.");
            var compilerErrors = fixedCompilation.GetDiagnostics(CancellationToken.None)
                                                 .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                                 .ToImmutableArray();
            var postFixAnalyzerDiagnostics = await fixedCompilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new RH4115LocalVariableCasingAnalyzer()))
                                                                   .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                                   .ConfigureAwait(false);
            var fixedSource = await fixedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

            return (fixedSource.ToString(), analyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors);
        }
    }

    /// <summary>
    /// Applies Project or Solution Fix All to a solution containing the supplied project/document matrix
    /// </summary>
    /// <param name="scope">Fix All scope</param>
    /// <param name="projectSources">Source documents grouped by project</param>
    /// <returns>Fixed sources plus initial/post-fix analyzer diagnostics and post-fix compiler errors</returns>
    private static async Task<(ImmutableArray<string> FixedSources, ImmutableArray<Diagnostic> InitialAnalyzerDiagnostics, ImmutableArray<Diagnostic> PostFixAnalyzerDiagnostics, ImmutableArray<Diagnostic> CompilerErrors)> ApplyFixAllAcrossSolutionAsync(FixAllScope scope,
                                                                                                                                                                                                                                                             params string[][] projectSources)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var solution = workspace.CurrentSolution;
            var projectIds = ImmutableArray.CreateBuilder<ProjectId>();
            var documentIds = ImmutableArray.CreateBuilder<DocumentId>();

            for (var projectIndex = 0; projectIndex < projectSources.Length; projectIndex++)
            {
                var projectId = ProjectId.CreateNewId();

                projectIds.Add(projectId);
                solution = solution.AddProject(projectId, $"TestProject{projectIndex}", $"TestProject{projectIndex}", LanguageNames.CSharp)
                                   .WithProjectCompilationOptions(projectId, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                                   .AddMetadataReferences(projectId, HostMetadataReferences.Create());

                for (var documentIndex = 0; documentIndex < projectSources[projectIndex].Length; documentIndex++)
                {
                    var documentId = DocumentId.CreateNewId(projectId);

                    documentIds.Add(documentId);
                    solution = solution.AddDocument(documentId,
                                                    $"Test{projectIndex}_{documentIndex}.cs",
                                                    SourceText.From(projectSources[projectIndex][documentIndex]));
                }
            }

            var initialAnalyzerDiagnostics = ImmutableArray.CreateBuilder<Diagnostic>();

            foreach (var projectId in projectIds)
            {
                var project = solution.GetProject(projectId)
                                  ?? throw new InvalidOperationException("Failed to create test project.");
                var compilation = await project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                      ?? throw new InvalidOperationException("Failed to compile test project.");

                initialAnalyzerDiagnostics.AddRange(await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new RH4115LocalVariableCasingAnalyzer()))
                                                                     .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                                     .ConfigureAwait(false));
            }

            var initiatingDocument = solution.GetDocument(documentIds[0])
                                         ?? throw new InvalidOperationException("Failed to get initiating document.");
            var provider = new RH4115LocalVariableCasingCodeFixProvider();
            var context = new FixAllContext(initiatingDocument,
                                            provider,
                                            scope,
                                            provider.GetType().Name,
                                            provider.FixableDiagnosticIds,
                                            new TestFixAllDiagnosticProvider(solution, initialAnalyzerDiagnostics.ToImmutable()),
                                            CancellationToken.None);
            var action = await provider.GetFixAllProvider()
                                       .GetFixAsync(context)
                                       .ConfigureAwait(false)
                             ?? throw new InvalidOperationException("Failed to create the Fix All action.");

            Assert.AreEqual(provider.GetType().Name, action.EquivalenceKey);

            var operation = (await action.GetOperationsAsync(CancellationToken.None).ConfigureAwait(false)).OfType<ApplyChangesOperation>()
                                                                                                           .Single();
            var fixedSources = ImmutableArray.CreateBuilder<string>();

            foreach (var documentId in documentIds)
            {
                var fixedDocument = operation.ChangedSolution.GetDocument(documentId)
                                        ?? throw new InvalidOperationException("Failed to get fixed document.");

                fixedSources.Add((await fixedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false)).ToString());
            }

            var postFixAnalyzerDiagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
            var compilerErrors = ImmutableArray.CreateBuilder<Diagnostic>();

            foreach (var projectId in projectIds)
            {
                var fixedProject = operation.ChangedSolution.GetProject(projectId)
                                       ?? throw new InvalidOperationException("Failed to get fixed project.");
                var fixedCompilation = await fixedProject.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                           ?? throw new InvalidOperationException("Failed to compile fixed project.");

                compilerErrors.AddRange(fixedCompilation.GetDiagnostics(CancellationToken.None)
                                                        .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
                postFixAnalyzerDiagnostics.AddRange(await fixedCompilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new RH4115LocalVariableCasingAnalyzer()))
                                                                          .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                                          .ConfigureAwait(false));
            }

            return (fixedSources.ToImmutable(), initialAnalyzerDiagnostics.ToImmutable(), postFixAnalyzerDiagnostics.ToImmutable(), compilerErrors.ToImmutable());
        }
    }

    /// <summary>
    /// Applies an ordinary code fix to the first diagnostic in a multi-document project
    /// </summary>
    /// <param name="analyzer">Analyzer that reports the target diagnostic</param>
    /// <param name="provider">Code fix provider</param>
    /// <param name="sources">Project source documents</param>
    /// <returns>The action count, resulting sources, post-fix analyzer diagnostics, and compiler errors</returns>
    private static async Task<(int ActionCount, ImmutableArray<string> FixedSources, ImmutableArray<Diagnostic> PostFixAnalyzerDiagnostics, ImmutableArray<Diagnostic> CompilerErrors)> ApplyOrdinaryFixAcrossDocumentsAsync(DiagnosticAnalyzer analyzer,
                                                                                                                                                                                                                             RH4002ClassNameCasingCodeFixProvider provider,
                                                                                                                                                                                                                             params string[] sources)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var projectId = ProjectId.CreateNewId();
            var documentIds = ImmutableArray.CreateBuilder<DocumentId>();
            var solution = workspace.CurrentSolution
                                    .AddProject(projectId, "TestProject", "TestProject", LanguageNames.CSharp)
                                    .WithProjectCompilationOptions(projectId, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                                    .AddMetadataReferences(projectId, HostMetadataReferences.Create());

            for (var index = 0; index < sources.Length; index++)
            {
                var documentId = DocumentId.CreateNewId(projectId);

                documentIds.Add(documentId);
                solution = solution.AddDocument(documentId, $"Test{index}.cs", SourceText.From(sources[index]));
            }

            var project = solution.GetProject(projectId)
                              ?? throw new InvalidOperationException("Failed to create test project.");
            var compilation = await project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test project.");
            var analyzerDiagnostics = await compilation.WithAnalyzers(ImmutableArray.Create(analyzer))
                                                       .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                       .ConfigureAwait(false);
            var diagnostic = analyzerDiagnostics.Single(item => item.Location.SourceTree != null
                                                                && solution.GetDocument(item.Location.SourceTree)?.Id == documentIds[0]);
            var initiatingDocument = solution.GetDocument(documentIds[0])
                                         ?? throw new InvalidOperationException("Failed to get initiating document.");
            var actions = new List<CodeAction>();
            var context = new CodeFixContext(initiatingDocument,
                                             diagnostic,
                                             (action, _) => actions.Add(action),
                                             CancellationToken.None);

            await provider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

            var fixedSolution = solution;

            if (actions.Count > 0)
            {
                var operation = (await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false)).OfType<ApplyChangesOperation>()
                                                                                                                   .Single();

                fixedSolution = operation.ChangedSolution;
            }

            var fixedProject = fixedSolution.GetProject(projectId)
                                   ?? throw new InvalidOperationException("Failed to get fixed project.");
            var fixedCompilation = await fixedProject.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                       ?? throw new InvalidOperationException("Failed to compile fixed project.");
            var fixedSources = ImmutableArray.CreateBuilder<string>();

            foreach (var documentId in documentIds)
            {
                var fixedDocument = fixedSolution.GetDocument(documentId)
                                        ?? throw new InvalidOperationException("Failed to get fixed document.");

                fixedSources.Add((await fixedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false)).ToString());
            }

            var postFixAnalyzerDiagnostics = await fixedCompilation.WithAnalyzers(ImmutableArray.Create(analyzer))
                                                                   .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                                   .ConfigureAwait(false);
            var compilerErrors = fixedCompilation.GetDiagnostics(CancellationToken.None)
                                                 .Where(static item => item.Severity == DiagnosticSeverity.Error)
                                                 .ToImmutableArray();

            return (actions.Count, fixedSources.ToImmutable(), postFixAnalyzerDiagnostics, compilerErrors);
        }
    }

    /// <summary>
    /// Applies Project Fix All to every diagnostic in a multi-document project
    /// </summary>
    /// <param name="analyzer">Analyzer that reports the target diagnostics</param>
    /// <param name="provider">Code fix provider</param>
    /// <param name="sources">Project source documents</param>
    /// <returns>The resulting sources plus initial/post-fix analyzer diagnostics and compiler errors</returns>
    private static async Task<(ImmutableArray<string> FixedSources, ImmutableArray<Diagnostic> InitialAnalyzerDiagnostics, ImmutableArray<Diagnostic> PostFixAnalyzerDiagnostics, ImmutableArray<Diagnostic> CompilerErrors)> ApplyFixAllAcrossDocumentsAsync(DiagnosticAnalyzer analyzer,
                                                                                                                                                                                                                                                              RH4002ClassNameCasingCodeFixProvider provider,
                                                                                                                                                                                                                                                              params string[] sources)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var projectId = ProjectId.CreateNewId();
            var documentIds = ImmutableArray.CreateBuilder<DocumentId>();
            var solution = workspace.CurrentSolution
                                    .AddProject(projectId, "TestProject", "TestProject", LanguageNames.CSharp)
                                    .WithProjectCompilationOptions(projectId, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                                    .AddMetadataReferences(projectId, HostMetadataReferences.Create());

            for (var index = 0; index < sources.Length; index++)
            {
                var documentId = DocumentId.CreateNewId(projectId);

                documentIds.Add(documentId);
                solution = solution.AddDocument(documentId, $"Test{index}.cs", SourceText.From(sources[index]));
            }

            var project = solution.GetProject(projectId)
                              ?? throw new InvalidOperationException("Failed to create test project.");
            var compilation = await project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test project.");
            var initialAnalyzerDiagnostics = await compilation.WithAnalyzers(ImmutableArray.Create(analyzer))
                                                              .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                              .ConfigureAwait(false);
            var initiatingDocument = solution.GetDocument(documentIds[0])
                                         ?? throw new InvalidOperationException("Failed to get initiating document.");
            var context = new FixAllContext(initiatingDocument,
                                            provider,
                                            FixAllScope.Project,
                                            provider.GetType().Name,
                                            provider.FixableDiagnosticIds,
                                            new TestFixAllDiagnosticProvider(solution, initialAnalyzerDiagnostics),
                                            CancellationToken.None);
            var action = await provider.GetFixAllProvider()
                                       .GetFixAsync(context)
                                       .ConfigureAwait(false)
                             ?? throw new InvalidOperationException("Failed to create the Fix All action.");
            var operation = (await action.GetOperationsAsync(CancellationToken.None).ConfigureAwait(false)).OfType<ApplyChangesOperation>()
                                                                                                           .Single();
            var fixedProject = operation.ChangedSolution.GetProject(projectId)
                                   ?? throw new InvalidOperationException("Failed to get fixed project.");
            var fixedCompilation = await fixedProject.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                       ?? throw new InvalidOperationException("Failed to compile fixed project.");
            var fixedSources = ImmutableArray.CreateBuilder<string>();

            foreach (var documentId in documentIds)
            {
                var fixedDocument = operation.ChangedSolution.GetDocument(documentId)
                                        ?? throw new InvalidOperationException("Failed to get fixed document.");

                fixedSources.Add((await fixedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false)).ToString());
            }

            var postFixAnalyzerDiagnostics = await fixedCompilation.WithAnalyzers(ImmutableArray.Create(analyzer))
                                                                   .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                                                   .ConfigureAwait(false);
            var compilerErrors = fixedCompilation.GetDiagnostics(CancellationToken.None)
                                                 .Where(static item => item.Severity == DiagnosticSeverity.Error)
                                                 .ToImmutableArray();

            return (fixedSources.ToImmutable(), initialAnalyzerDiagnostics, postFixAnalyzerDiagnostics, compilerErrors);
        }
    }

    /// <summary>
    /// Gets the location of the identifier of the local variable declarator with the provided name
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="name">Name of the local</param>
    /// <returns>The location of the declarator's identifier</returns>
    private static Location GetLocalIdentifierLocation(SyntaxNode root, string name)
    {
        return root.DescendantNodes()
                   .OfType<VariableDeclaratorSyntax>()
                   .Single(declarator => declarator.Identifier.ValueText == name)
                   .Identifier
                   .GetLocation();
    }

    #endregion // Methods

    #region Types

#pragma warning disable RH2101 // The provider is a focused test adapter owned by this fixture

    /// <summary>
    /// Supplies the document diagnostics used by the focused Fix All tests
    /// </summary>
    private sealed class TestFixAllDiagnosticProvider : FixAllContext.DiagnosticProvider
    {
        #region Fields

        /// <summary>
        /// Diagnostics
        /// </summary>
        private readonly ImmutableArray<Diagnostic> _diagnostics;

        /// <summary>
        /// Solution containing the diagnostics
        /// </summary>
        private readonly Solution _solution;

        #endregion // Fields

        #region Constructor

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="solution">Solution containing the diagnostics</param>
        /// <param name="diagnostics">Diagnostics</param>
        public TestFixAllDiagnosticProvider(Solution solution, ImmutableArray<Diagnostic> diagnostics)
        {
            _solution = solution;
            _diagnostics = diagnostics;
        }

        #endregion // Constructor

        #region DiagnosticProvider

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
        {
            var diagnostics = _diagnostics.Where(diagnostic => diagnostic.Location.SourceTree != null
                                                               && _solution.GetDocument(diagnostic.Location.SourceTree)?.Id == document.Id);

            return Task.FromResult<IEnumerable<Diagnostic>>(diagnostics);
        }

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
        {
            return Task.FromResult<IEnumerable<Diagnostic>>([]);
        }

        /// <inheritdoc/>
        public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken)
        {
            var diagnostics = _diagnostics.Where(diagnostic => diagnostic.Location.SourceTree != null
                                                               && _solution.GetDocument(diagnostic.Location.SourceTree)?.Project.Id == project.Id);

            return Task.FromResult<IEnumerable<Diagnostic>>(diagnostics);
        }

        #endregion // DiagnosticProvider
    }

#pragma warning restore RH2101

    #endregion // Types

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class DataLoader
                                    {
                                        public int Load(int[] values)
                                        {
                                            var result = 0;

                                            foreach (var {|#0:CurrentValue|} in values)
                                            {
                                                result += CurrentValue;
                                            }

                                            int.TryParse("42", out var {|#1:ParsedValue|});

                                            try
                                            {
                                                throw new InvalidOperationException();
                                            }
                                            catch (InvalidOperationException {|#2:CaughtException|})
                                            {
                                                result += CaughtException.Message.Length;
                                            }

                                            return result + ParsedValue;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class DataLoader
                                     {
                                         public int Load(int[] values)
                                         {
                                             var result = 0;

                                             foreach (var currentValue in values)
                                             {
                                                 result += currentValue;
                                             }

                                             int.TryParse("42", out var parsedValue);

                                             try
                                             {
                                                 throw new InvalidOperationException();
                                             }
                                             catch (InvalidOperationException caughtException)
                                             {
                                                 result += caughtException.Message.Length;
                                             }

                                             return result + parsedValue;
                                         }
                                     }
                                 }
                                 """;

        // Verifies mixed local declaration forms are renamed together by Fix All in one iteration
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4115LocalVariableCasingAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}