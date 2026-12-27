using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3103UseShorthandForNullableTypesAnalyzer"/> and <see cref="RH3103UseShorthandForNullableTypesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3103UseShorthandForNullableTypesAnalyzerTests : BatchCodeFixTestsBase<RH3103UseShorthandForNullableTypesAnalyzer, RH3103UseShorthandForNullableTypesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying qualified Nullable generic type is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task QualifiedNullableGenericIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private {|#0:System.Nullable<int>|} _value;
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int? _value;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying unqualified Nullable generic type is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task UnqualifiedNullableGenericIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private {|#0:Nullable<int>|} _value;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     private int? _value;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic as return type is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericAsReturnTypeIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public {|#0:System.Nullable<int>|} GetValue()
                                    {
                                        return null;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public int? GetValue()
                                     {
                                         return null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic as parameter type is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericAsParameterTypeIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Method({|#0:System.Nullable<int>|} value)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Method(int? value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic in local variable is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInLocalVariableIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public void Run()
                                    {
                                        {|#0:System.Nullable<double>|} result = null;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public void Run()
                                     {
                                         double? result = null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic with struct type is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericWithStructIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private {|#0:Nullable<Guid>|} _id;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     private Guid? _id;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic with custom struct is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericWithCustomStructIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public struct Point
                                {
                                    public int X { get; set; }
                                    public int Y { get; set; }
                                }

                                public class Test
                                {
                                    private {|#0:Nullable<Point>|} _location;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public struct Point
                                 {
                                     public int X { get; set; }
                                     public int Y { get; set; }
                                 }

                                 public class Test
                                 {
                                     private Point? _location;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic in array is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInArrayIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private {|#0:Nullable<int>|}[] _values;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     private int?[] _values;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic in typeof expression is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    [Requirement("SHARED-DIAG-011")]
    public async Task NullableGenericInTypeofIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof({|#0:Nullable<int>|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public Type GetType()
                                     {
                                         return typeof(int?);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic nested in typeof expression is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericNestedInTypeofIsReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(List<{|#0:Nullable<int>|}>);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 public class Test
                                 {
                                     public Type GetType()
                                     {
                                         return typeof(List<int?>);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying comments inside a Nullable generic in typeof are preserved by the fix, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInTypeofPreservesInnerComments()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  string M() => $"""
                                      {typeof({|RH3103:Nullable</* before */ int /* after */>|})}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       string M() => $"""
                                           {typeof(/* before */ int /* after */?)}
                                           """;
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifying a fix is not offered when a Nullable generic in typeof contains an own-line block comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task NullableGenericInTypeofWithOwnLineBlockCommentDoesNotOfferFix()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(Nullable<
                                            /* keep */
                                            int>);
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<GenericNameSyntax>()
                                                               .Single()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying a fix is not offered when a Nullable generic in typeof contains directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task NullableGenericInTypeofWithDirectivesDoesNotOfferFix()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(Nullable<
                                #if DEBUG
                                            int
                                #else
                                            long
                                #endif
                                        >);
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<GenericNameSyntax>()
                                                               .Single()
                                                               .GetLocation(),
                                                   "DEBUG");

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying a fix is not offered when a qualified Nullable generic contains a wrapper comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task QualifiedNullableGenericWithWrapperCommentDoesNotOfferFix()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(System /* keep */ .Nullable<int>);
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<QualifiedNameSyntax>()
                                                               .Single()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying a fix is not offered when a qualified Nullable generic contains wrapper directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task QualifiedNullableGenericWithWrapperDirectivesDoesNotOfferFix()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(System
                                #if DEBUG
                                #endif
                                            .Nullable<int>);
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode,
                                                   RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<QualifiedNameSyntax>()
                                                               .Single()
                                                               .GetLocation(),
                                                   "DEBUG");

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying alias-qualified Nullable generic in typeof is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-004")]
    public async Task AliasQualifiedNullableGenericInTypeofIsReportedAndFixed()
    {
        const string testCode = """
                                using S = System;

                                public class Test
                                {
                                    public System.Type GetType()
                                    {
                                        return typeof(S::{|#0:Nullable<int>|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using S = System;

                                 public class Test
                                 {
                                     public System.Type GetType()
                                     {
                                         return typeof(int?);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying wrapper whitespace is normalized when a Nullable generic in typeof is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInTypeofNormalizesWrapperWhitespace()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof({|#0:Nullable< int >|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public Type GetType()
                                     {
                                         return typeof(int?);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic in nameof expression is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-002")]
    [Requirement("SHARED-DIAG-011")]
    public async Task NullableGenericInNameofIsNotReported()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public string GetName()
                                    {
                                        return nameof(Nullable<int>);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying Nullable generic nested in a nameof expression is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericNestedInNameofIsReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                public class Test
                                {
                                    public string GetName()
                                    {
                                        return nameof(List<{|#0:Nullable<int>|}>);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 public class Test
                                 {
                                     public string GetName()
                                     {
                                         return nameof(List<int?>);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable generic in an escaped nameof method call is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInEscapedNameofMethodCallIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private string @nameof(int? value)
                                    {
                                        return value.ToString();
                                    }

                                    public string GetName()
                                    {
                                        return @nameof(default({|#0:Nullable<int>|}));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     private string @nameof(int? value)
                                     {
                                         return value.ToString();
                                     }

                                     public string GetName()
                                     {
                                         return @nameof(default(int?));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Nullable shorthand is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task NullableShorthandIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int? _value;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying Nullable generic in property is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    [Requirement("RH3103-004")]
    public async Task NullableGenericInPropertyIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public {|#0:System.Nullable<long>|} Value { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public long? Value { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies unqualified <c>Nullable&lt;T&gt;</c>, and <c>Nullable&lt;T&gt;</c> qualified with dots (also behind
    /// <c>global::</c>), in every listed type position is reported over the whole name and fixed to <c>T?</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-003")]
    public async Task NullableGenericInEveryListedTypePositionIsReportedOverTheWholeName()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    {|RH3103:Nullable<int>|} _a;
                                    {|RH3103:System.Nullable<DateTime>|} _b;
                                    {|RH3103:global::System.Nullable<long>|} _c;
                                    {|RH3103:Nullable<int>|} P { get; }

                                    {|RH3103:Nullable<int>|} M({|RH3103:Nullable<int>|} p)
                                    {
                                        var t = typeof({|RH3103:Nullable<int>|});
                                        var d = default({|RH3103:Nullable<int>|});
                                        {|RH3103:Nullable<int>|}[] arr = null;
                                        var n = nameof(List<{|RH3103:Nullable<int>|}>);
                                        return p;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int? _a;
                                     DateTime? _b;
                                     long? _c;
                                     int? P { get; }

                                     int? M(int? p)
                                     {
                                         var t = typeof(int?);
                                         var d = default(int?);
                                         int?[] arr = null;
                                         var n = nameof(List<int?>);
                                         return p;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the argument of <c>nameof</c> in an expression-bodied method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-002")]
    public async Task NullableGenericAsNameofArgumentInExpressionBodyIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => nameof(Nullable<int>);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: the fix writes <c>T?</c> for unqualified and qualified names
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-004")]
    public async Task FixWritesTheShorthand()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH3103:Nullable<int>|} _a;
                                    {|RH3103:System.Nullable<DateTime>|} _b;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int? _a;
                                     DateTime? _b;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: block comments inside the angle brackets share the line that the fix would change,
    /// so the type is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentsInsideTheAngleBracketsWithholdTheFix()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  {|RH3103:Nullable</* a */ int /* b */>|} _c;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies a comment between the parts of a qualified name keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task CommentInsideTheQualifiedFieldTypeIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3103:System./* a */Nullable<int>|} _a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block comment on a line of its own inside the angle brackets keeps the diagnostic and withholds
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-005")]
    public async Task OwnLineBlockCommentInsideTheFieldTypeIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    {|RH3103:Nullable<
                                        /* a */
                                        int>|} _a;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an unbound <c>Nullable&lt;&gt;</c> in <c>typeof</c> is not reported, because <c>?</c> without a type
    /// argument is no type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task UnboundNullableGenericInTypeofIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Type M() => typeof(Nullable<>);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> that qualifies a member inside <c>nameof</c> is not reported, because the
    /// receiver of a member access takes a name, not a nullable type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task NullableGenericQualifyingAMemberInNameofIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => nameof(Nullable<int>.HasValue);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> that receives a static method call is not reported, written unqualified,
    /// with dots, or behind <c>global::</c>, because the receiver of a member access takes a name, not a nullable type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task NullableGenericReceivingAStaticCallIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    bool E() => Nullable<int>.Equals(1, 2);
                                    bool F() => System.Nullable<int>.Equals(1, 2);
                                    bool G() => global::System.Nullable<int>.Equals(1, 2);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as the target of a using alias is reported and fixed to the shorthand when
    /// the
    /// code is compiled with C# 12 or later
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-004")]
    [Requirement("RH3103-007")]
    public async Task NullableGenericInUsingAliasIsReportedAndFixedFromCSharp12()
    {
        const string testCode = """
                                using N = {|RH3103:System.Nullable<int>|};

                                class C
                                {
                                    N _a;
                                }
                                """;

        const string fixedCode = """
                                 using N = int?;

                                 class C
                                 {
                                     N _a;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp12)));
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as the target of a using alias is not reported when the code is compiled
    /// with
    /// C# 11, because a nullable type as the target of a using alias needs C# 12
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-007")]
    public async Task NullableGenericInUsingAliasIsNotReportedBeforeCSharp12()
    {
        const string testCode = """
                                using N = System.Nullable<int>;

                                class C
                                {
                                    N _a;
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as a type argument in the target of a using alias is reported and fixed when
    /// the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-007")]
    public async Task NullableGenericAsTypeArgumentInUsingAliasIsReportedAndFixedBeforeCSharp12()
    {
        const string testCode = """
                                using L = System.Collections.Generic.List<{|RH3103:System.Nullable<int>|}>;

                                class C
                                {
                                    L _a;
                                }
                                """;

        const string fixedCode = """
                                 using L = System.Collections.Generic.List<int?>;

                                 class C
                                 {
                                     L _a;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as the type of a <c>using static</c> directive is not reported, because
    /// <c>using static</c> takes a name, not a nullable type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task NullableGenericInUsingStaticIsNotReported()
    {
        const string testCode = """
                                using static System.Nullable<int>;

                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as a type argument in the type of a <c>using static</c> directive is
    /// reported
    /// and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-007")]
    public async Task NullableGenericAsTypeArgumentInUsingStaticIsReportedAndFixed()
    {
        const string testCode = """
                                using static System.Collections.Generic.List<{|RH3103:System.Nullable<int>|}>;

                                class C
                                {
                                }
                                """;

        const string fixedCode = """
                                 using static System.Collections.Generic.List<int?>;

                                 class C
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a dotted <c>Nullable&lt;T&gt;</c> as the argument of <c>nameof</c> is not reported, because
    /// <c>nameof</c> takes a name, not a nullable type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task DottedNullableGenericAsNameofArgumentIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M() => nameof(System.Nullable<int>);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a dotted <c>Nullable&lt;T&gt;</c> behind <c>global::</c> as the argument of <c>nameof</c> is not
    /// reported, because <c>nameof</c> takes a name, not a nullable type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task GlobalDottedNullableGenericAsNameofArgumentIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    string M() => nameof(global::System.Nullable<int>);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a position whose grammar does not admit the shorthand: the unqualified
    /// <c>Nullable&lt;int&gt;</c> as the argument of <c>nameof</c> is not reported, because <c>nameof(int?)</c> does not
    /// parse, while the same type inside <c>typeof</c>, where <c>typeof(int?)</c> is valid, is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-002")]
    [Requirement("SHARED-DIAG-011")]
    public async Task ShorthandIsAskedForOnlyWhereTheGrammarAdmitsIt()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string A() => nameof(Nullable<int>);
                                    Type B() => typeof({|RH3103:Nullable<int>|});
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     string A() => nameof(Nullable<int>);
                                     Type B() => typeof(int?);
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of the positions where the shorthand cannot be written is not reported when
    /// the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task PositionsWithoutTheShorthandAreNotReportedBeforeCSharp12()
    {
        const string testCode = """
                                using System;
                                using static System.Nullable<int>;
                                using N = System.Nullable<int>;

                                class C
                                {
                                    string A() => nameof(System.Nullable<int>);
                                    string B() => nameof(global::System.Nullable<int>);
                                    string D() => nameof(Nullable<int>.HasValue);
                                    bool E() => Nullable<int>.Equals(1, 2);
                                    bool F() => System.Nullable<int>.Equals(1, 2);
                                    Type G() => typeof(Nullable<>);
                                }
                                """;

        await Verify(testCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that of the specification example only the using alias is reported and fixed when the code is compiled
    /// with C# 12
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-007")]
    public async Task OnlyTheUsingAliasIsReportedFromCSharp12()
    {
        const string testCode = """
                                using System;
                                using static System.Nullable<int>;
                                using N = {|RH3103:System.Nullable<int>|};

                                class C
                                {
                                    string A() => nameof(System.Nullable<int>);
                                    string B() => nameof(global::System.Nullable<int>);
                                    string D() => nameof(Nullable<int>.HasValue);
                                    bool E() => Nullable<int>.Equals(1, 2);
                                    bool F() => System.Nullable<int>.Equals(1, 2);
                                    Type G() => typeof(Nullable<>);
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using static System.Nullable<int>;
                                 using N = int?;

                                 class C
                                 {
                                     string A() => nameof(System.Nullable<int>);
                                     string B() => nameof(global::System.Nullable<int>);
                                     string D() => nameof(Nullable<int>.HasValue);
                                     bool E() => Nullable<int>.Equals(1, 2);
                                     bool F() => System.Nullable<int>.Equals(1, 2);
                                     Type G() => typeof(Nullable<>);
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp12)));
    }

    /// <summary>
    /// Verifies a <c>Nullable&lt;T&gt;</c> as the type of an <c>is</c>, an <c>as</c>, and a cast is reported and fixed,
    /// because the shorthand is valid in each of these positions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3103-001")]
    [Requirement("RH3103-007")]
    public async Task NullableGenericInIsAsAndCastIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    bool A(object o) => o is {|RH3103:Nullable<int>|};
                                    int? B(object o) => o as {|RH3103:Nullable<int>|};
                                    int? D(object o) => ({|RH3103:Nullable<int>|})o;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     bool A(object o) => o is int?;
                                     int? B(object o) => o as int?;
                                     int? D(object o) => (int?)o;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Sets the language version of the test project
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <param name="languageVersion">Language version</param>
    /// <returns>The solution with the language version applied to the project</returns>
    private static Solution ApplyLanguageVersion(Solution solution, ProjectId projectId, LanguageVersion languageVersion)
    {
        return solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                   ? solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion))
                   : solution;
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Type GetType()
                                    {
                                        return typeof(({|#0:Nullable<int>|}, {|#1:Nullable<long>|}));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public Type GetType()
                                     {
                                         return typeof((int?, long?));
                                     }
                                 }
                                 """;

        // Verifying multiple Nullable generics in one typeof are fixed in one Fix All iteration
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}