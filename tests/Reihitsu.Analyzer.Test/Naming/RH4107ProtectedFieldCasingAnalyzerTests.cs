using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4107ProtectedFieldCasingAnalyzer"/> and <see cref="RH4107ProtectedFieldCasingCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH4107ProtectedFieldCasingAnalyzerTests : BatchCodeFixTestsBase<RH4107ProtectedFieldCasingAnalyzer, RH4107ProtectedFieldCasingCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported for protected fields that do not use _camelCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    [Requirement("RH4107-002")]
    public async Task VerifyDiagnosticsForProtectedFieldAndReferenceAreFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceBase
                                    {
                                        protected int {|#0:CacheCount|};

                                        public int GetCount()
                                        {
                                            return CacheCount;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class ResourceBase
                                     {
                                         protected int _cacheCount;

                                         public int GetCount()
                                         {
                                             return _cacheCount;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4107ProtectedFieldCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported for protected fields that already use _camelCase
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    public async Task VerifyNoDiagnosticsForUnderlineCamelCaseProtectedField()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceBase
                                    {
                                        protected int _cacheCount;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies protected internal fields are not claimed by the protected field rule because they are handled by the internal field rule (RH4108)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    [Requirement("SHARED-CASING-004")]
    public async Task VerifyNoDiagnosticsForProtectedInternalField()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceBase
                                    {
                                        protected internal int CacheLimit;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies private protected fields are covered by the protected field rule and renamed to _camelCase
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    [Requirement("RH4107-002")]
    [Requirement("SHARED-CASING-004")]
    public async Task VerifyDiagnosticsForPrivateProtectedFieldWithoutUnderlinePrefix()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceBase
                                    {
                                        private protected int {|#0:CacheLimit|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class ResourceBase
                                     {
                                         private protected int _cacheLimit;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4107ProtectedFieldCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an implicitly private field is not claimed by the protected field rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    [Requirement("SHARED-CASING-004")]
    public async Task VerifyNoDiagnosticsForImplicitlyPrivateField()
    {
        const string testCode = """
                                internal class ResourceCache
                                {
                                    int cacheCount;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that every declarator of protected, private protected, and static readonly fields is checked, while protected internal fields, constants, and implicitly private fields are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-001")]
    public async Task FieldsOfTheProtectedGroupThatAreNotConstantsAreChecked()
    {
        const string testCode = """
                                public class C
                                {
                                    protected int _cacheCount;
                                    protected int {|RH4107:CacheCount|}, {|RH4107:retryOffset|};
                                    private protected int {|RH4107:CacheLimit|};
                                    protected static readonly int {|RH4107:MaxSize|} = 1;
                                    protected internal int RetryLimit;
                                    protected const int Limit = 2;
                                    int cacheValue;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix renames both declarators of one protected field declaration to _camelCase together with their uses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4107-002")]
    public async Task FixRenamesEveryDeclaratorOfAProtectedFieldAndEveryReference()
    {
        const string testCode = """
                                public class BaseService
                                {
                                    protected int {|RH4107:CacheCount|}, {|RH4107:RetryOffset|};

                                    public int Sum => CacheCount + RetryOffset;
                                }
                                """;

        const string fixedCode = """
                                 public class BaseService
                                 {
                                     protected int _cacheCount, _retryOffset;

                                     public int Sum => _cacheCount + _retryOffset;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that Fix All skips two fields that would both be renamed to the same name and renames the other field, while the single fixes rename the first of the two and are then withheld for the second
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("RH4107-002")]
    public async Task FixAllSkipsFieldsThatWouldReceiveTheSameNameAndRenamesTheOthers()
    {
        const string testCode = """
                                public class C
                                {
                                    protected int {|RH4107:Total|};

                                    protected int {|RH4107:total|};

                                    protected int {|RH4107:Limit|};

                                    public int Sum => Total + total + Limit;
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     protected int _total;

                                     protected int {|RH4107:total|};

                                     protected int _limit;

                                     public int Sum => _total + total + _limit;
                                 }
                                 """;

        const string batchFixedCode = """
                                      public class C
                                      {
                                          protected int {|RH4107:Total|};

                                          protected int {|RH4107:total|};

                                          protected int _limit;

                                          public int Sum => Total + total + _limit;
                                      }
                                      """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedCode;

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    /// <summary>
    /// Verifies the specification example of declarators in several positions: each declarator that does not use
    /// _camelCase is reported on its own identifier, whether it follows or precedes a declarator that does, and the fix
    /// renames only those declarators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-006")]
    [Requirement("RH4107-001")]
    [Requirement("RH4107-002")]
    public async Task EveryDeclaratorIsCheckedWhereverItStandsInItsDeclaration()
    {
        const string testCode = """
                                public class C
                                {
                                    protected int _a, {|#0:B|};
                                    protected int {|#1:D|}, _e;
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     protected int _a, _b;
                                     protected int _d, _e;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4107ProtectedFieldCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix writes a leading acronym of the protected field name in lowercase
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-006")]
    [Requirement("RH4107-002")]
    public async Task FixWritesALeadingAcronymInLowercase()
    {
        const string testCode = """
                                public class C
                                {
                                    protected int {|RH4107:HTTPClient|};

                                    public int Get() => HTTPClient;
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     protected int _httpClient;

                                     public int Get() => _httpClient;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix of a protected field keeps the name of an anonymous object member that the compiler takes from a renamed reference
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheNameOfAnAnonymousObjectMemberNamedAfterTheRenamedName()
    {
        const string testCode = """
                                class C
                                {
                                    protected int {|RH4107:Value|};

                                    string M()
                                    {
                                        return new { Value }.ToString();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     protected int _value;

                                     string M()
                                     {
                                         return new { Value = _value }.ToString();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a Fix All skips both members of a group that would receive the same name when the document of one of them
    /// holds a tab RH5601 reports, although no fix is offered there, and renames the field outside the group. The single
    /// fixes rename the member in the other document
    /// </summary>
    /// <param name="otherPath">Path of the document that lets no fix be offered, which sorts in front of or behind the other document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("/0/Other.cs", DisplayName = "Withheld document first")]
    [DataRow("/0/Test1.cs", DisplayName = "Withheld document last")]
    public async Task FixAllSkipsAGroupWhoseMemberStandsInADocumentWithATab(string otherPath)
    {
        const string source = """
                              public partial class C
                              {
                                  protected int {|RH4107:Total|};

                                  protected int {|RH4107:Limit|};

                                  public int Sum => Total + Limit;
                              }
                              """;
        const string fixedSource = """
                                   public partial class C
                                   {
                                       protected int _total;

                                       protected int _limit;

                                       public int Sum => _total + _limit;
                                   }
                                   """;
        const string batchFixedSource = """
                                        public partial class C
                                        {
                                            protected int {|RH4107:Total|};

                                            protected int _limit;

                                            public int Sum => Total + _limit;
                                        }
                                        """;
        const string otherSource = """
                                   public partial class C
                                   {
                                   →protected int {|RH4107:total|};
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedSource;
                         test.TestState.Sources.Add((otherPath, ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add((otherPath, ExpandWhitespaceMarkers(otherSource)));
                         test.BatchFixedState.Sources.Add((otherPath, ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                         test.NumberOfFixAllInProjectIterations = -2;

                         // A Fix All in one document does not see the member of the group in the other document
                         test.CodeFixTestBehaviors |= CodeFixTestBehaviors.SkipFixAllInDocumentCheck;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All skips both members of a group that would receive the same name when the document of one of them
    /// holds a hiding carrier, although no fix is offered there, and renames the field outside the group. The single
    /// fixes rename the member in the other document
    /// </summary>
    /// <param name="otherPath">Path of the document that lets no fix be offered, which sorts in front of or behind the other document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-012")]
    [DataRow("/0/Other.cs", DisplayName = "Withheld document first")]
    [DataRow("/0/Test1.cs", DisplayName = "Withheld document last")]
    public async Task FixAllSkipsAGroupWhoseMemberStandsInADocumentWithAHidingCarrier(string otherPath)
    {
        const string source = """
                              public partial class C
                              {
                                  protected int {|RH4107:Total|};

                                  protected int {|RH4107:Limit|};

                                  public int Sum => Total + Limit;
                              }
                              """;
        const string fixedSource = """
                                   public partial class C
                                   {
                                       protected int _total;

                                       protected int _limit;

                                       public int Sum => _total + _limit;
                                   }
                                   """;
        const string batchFixedSource = """
                                        public partial class C
                                        {
                                            protected int {|RH4107:Total|};

                                            protected int _limit;

                                            public int Sum => Total + _limit;
                                        }
                                        """;
        const string otherSource = """
                                   public partial class C
                                   {
                                       protected int {|RH4107:total|};

                                       private int M(int value)
                                       {
                                   #if !X
                                           /*
                                   #else
                                           var s = @"
                                           */
                                           int c = 1; //";
                                   #endif
                                           return value;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedSource;
                         test.TestState.Sources.Add((otherPath, otherSource));
                         test.FixedState.Sources.Add((otherPath, otherSource));
                         test.BatchFixedState.Sources.Add((otherPath, otherSource));

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                         test.NumberOfFixAllInProjectIterations = -2;

                         // A Fix All in one document does not see the member of the group in the other document
                         test.CodeFixTestBehaviors |= CodeFixTestBehaviors.SkipFixAllInDocumentCheck;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All skips both members of a group that would receive the same name when a comment on the line of
    /// one of them withholds its own fix, and renames the field outside the group. The single fixes rename the member
    /// without a comment
    /// </summary>
    /// <param name="firstComment">Text behind the first member of the group</param>
    /// <param name="secondComment">Text behind the second member of the group</param>
    /// <param name="firstName">Name of the first member of the group after the single fixes</param>
    /// <param name="secondName">Name of the second member of the group after the single fixes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-017")]
    [DataRow(" // items", "", "{|RH4107:Total|}", "_total", DisplayName = "Comment behind the first member")]
    [DataRow("", " // items", "_total", "{|RH4107:total|}", DisplayName = "Comment behind the second member")]
    public async Task FixAllSkipsAGroupWhoseMemberSharesItsLineWithAComment(string firstComment,
                                                                            string secondComment,
                                                                            string firstName,
                                                                            string secondName)
    {
        var source = $$"""
                       public class C
                       {
                           protected int {|RH4107:Total|};{{firstComment}}

                           protected int {|RH4107:total|};{{secondComment}}

                           protected int {|RH4107:Limit|};

                           public int Sum => Limit;
                       }
                       """;
        var fixedSource = $$"""
                            public class C
                            {
                                protected int {{firstName}};{{firstComment}}

                                protected int {{secondName}};{{secondComment}}

                                protected int _limit;

                                public int Sum => _limit;
                            }
                            """;
        var batchFixedSource = $$"""
                                 public class C
                                 {
                                     protected int {|RH4107:Total|};{{firstComment}}

                                     protected int {|RH4107:total|};{{secondComment}}

                                     protected int _limit;

                                     public int Sum => _limit;
                                 }
                                 """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedSource;

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All skips both members of a group that would receive the same name when a comment on the line of a
    /// use of one of them withholds its own fix, and renames the field outside the group. The single fixes rename the
    /// member that is not used next to the comment
    /// </summary>
    /// <param name="usedName">Name of the group that is used on the line of the comment</param>
    /// <param name="firstName">Name of the first member of the group after the single fixes</param>
    /// <param name="secondName">Name of the second member of the group after the single fixes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("Total", "{|RH4107:Total|}", "_total", DisplayName = "First member used next to the comment")]
    [DataRow("total", "_total", "{|RH4107:total|}", DisplayName = "Second member used next to the comment")]
    public async Task FixAllSkipsAGroupWhoseMemberIsUsedOnALineWithAComment(string usedName, string firstName, string secondName)
    {
        var source = $$"""
                       public class C
                       {
                           protected int {|RH4107:Total|};

                           protected int {|RH4107:total|};

                           protected int {|RH4107:Limit|};

                           public int Get()
                           {
                               return {{usedName}}; // current
                           }
                       }
                       """;
        var fixedSource = $$"""
                            public class C
                            {
                                protected int {{firstName}};

                                protected int {{secondName}};

                                protected int _limit;

                                public int Get()
                                {
                                    return {{usedName}}; // current
                                }
                            }
                            """;
        var batchFixedSource = $$"""
                                 public class C
                                 {
                                     protected int {|RH4107:Total|};

                                     protected int {|RH4107:total|};

                                     protected int _limit;

                                     public int Get()
                                     {
                                         return {{usedName}}; // current
                                     }
                                 }
                                 """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedSource;

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All skips both members of a group that would receive the same name when a third document that
    /// uses one of them holds a hiding carrier, and renames the field outside the group. The single fixes rename the
    /// member that the third document does not use
    /// </summary>
    /// <param name="usedName">Name of the group that the document with the hiding carrier uses</param>
    /// <param name="firstName">Name of the first member of the group after the single fixes</param>
    /// <param name="secondName">Name of the second member of the group after the single fixes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-012")]
    [DataRow("Total", "{|RH4107:Total|}", "_total", DisplayName = "First member used next to the carrier")]
    [DataRow("total", "_total", "{|RH4107:total|}", DisplayName = "Second member used next to the carrier")]
    public async Task FixAllSkipsAGroupWhoseMemberIsUsedInADocumentWithAHidingCarrier(string usedName, string firstName, string secondName)
    {
        const string source = """
                              public partial class C
                              {
                                  protected int {|RH4107:Total|};

                                  protected int {|RH4107:Limit|};
                              }
                              """;
        var fixedSource = $$"""
                            public partial class C
                            {
                                protected int {{firstName}};

                                protected int _limit;
                            }
                            """;
        const string batchFixedSource = """
                                        public partial class C
                                        {
                                            protected int {|RH4107:Total|};

                                            protected int _limit;
                                        }
                                        """;
        const string secondSource = """
                                    public partial class C
                                    {
                                        protected int {|RH4107:total|};
                                    }
                                    """;
        var fixedSecondSource = $$"""
                                  public partial class C
                                  {
                                      protected int {{secondName}};
                                  }
                                  """;
        var otherSource = $$"""
                            public partial class C
                            {
                                private int M()
                                {
                            #if !X
                                    /*
                            #else
                                    var s = @"
                                    */
                                    int c = 1; //";
                            #endif
                                    return {{usedName}};
                                }
                            }
                            """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.BatchFixedCode = batchFixedSource;
                         test.TestState.Sources.Add(secondSource);
                         test.TestState.Sources.Add(otherSource);
                         test.FixedState.Sources.Add(fixedSecondSource);
                         test.FixedState.Sources.Add(otherSource);
                         test.BatchFixedState.Sources.Add(secondSource);
                         test.BatchFixedState.Sources.Add(otherSource);

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                         test.NumberOfFixAllInProjectIterations = -2;

                         // A Fix All in one document does not see the member of the group in the other document
                         test.CodeFixTestBehaviors |= CodeFixTestBehaviors.SkipFixAllInDocumentCheck;
                     });
    }

    /// <summary>
    /// Verifies that no fix is offered where the new name alone would refer to the parameter there, so the renamer qualifies the
    /// reference and lays out the directive lines above it, which can be text of a string in another build
    /// </summary>
    /// <param name="lines">Lines inside the string of the uncompiled branch</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("··#pragma warning disable X", "\n", DisplayName = "Pragma, LF")]
    [DataRow("··#pragma warning disable X", "\r\n", DisplayName = "Pragma, CRLF")]
    [DataRow("→#region→A···\n#endregion", "\n", DisplayName = "Region with tabs, LF")]
    [DataRow("→#region→A···\n#endregion", "\r\n", DisplayName = "Region with tabs, CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToAnOpeningOfAString(string lines, string endOfLine)
    {
        var source = $$"""
                       class C
                       {
                           protected int {|RH4107:Value|};

                           void Use(int _value)
                           {
                       #if NEVER
                           var s = @"
                       {{lines}}
                       ";
                       #endif
                               Value = 1;
                           }
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All skips two fields that would get the same name when the rename of one of them would change a directive
    /// line that can be text of a string in another build, whichever of the two that is, although a single fix of the other one is
    /// offered
    /// </summary>
    /// <param name="usedName">Name of the member that is used below the directive line</param>
    /// <param name="firstName">Name of the first member behind the single fixes, with markup where it is still reported</param>
    /// <param name="secondName">Name of the second member behind the single fixes, with markup where it is still reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-018")]
    [DataRow("Total", "{|RH4107:Total|}", "_total", DisplayName = "First member used below the directive line")]
    [DataRow("total", "_total", "{|RH4107:total|}", DisplayName = "Second member used below the directive line")]
    public async Task FixAllSkipsAGroupWhoseMemberIsUsedBelowADirectiveLineNextToAnOpeningOfAString(string usedName,
                                                                                                    string firstName,
                                                                                                    string secondName)
    {
        var source = $$"""
                       public class C
                       {
                           protected int {|RH4107:Total|};

                           protected int {|RH4107:total|};

                           protected int {|RH4107:Limit|};

                           void Use(int _total)
                           {
                       #if NEVER
                           var s = @"
                       ··#pragma warning disable X
                       ";
                       #endif
                               {{usedName}} = 1;
                           }
                       }
                       """;
        var fixedSource = $$"""
                            public class C
                            {
                                protected int {{firstName}};

                                protected int {{secondName}};

                                protected int _limit;

                                void Use(int _total)
                                {
                            #if NEVER
                                var s = @"
                            ··#pragma warning disable X
                            ";
                            #endif
                                    {{usedName}} = 1;
                                }
                            }
                            """;
        var batchFixedSource = $$"""
                                 public class C
                                 {
                                     protected int {|RH4107:Total|};

                                     protected int {|RH4107:total|};

                                     protected int _limit;

                                     void Use(int _total)
                                     {
                                 #if NEVER
                                     var s = @"
                                 ··#pragma warning disable X
                                 ";
                                 #endif
                                         {{usedName}} = 1;
                                     }
                                 }
                                 """;

        await Verify(ExpandWhitespaceMarkers(source),
                     ExpandWhitespaceMarkers(fixedSource),
                     test =>
                     {
                         test.BatchFixedCode = ExpandWhitespaceMarkers(batchFixedSource);

                         // The diagnostics that keep no fix are marked in the expected sources
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;

                         // The skipped group keeps the Fix All loop running for a second pass that changes nothing
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class BaseService
                                    {
                                        protected int {|#0:CacheCount|}, {|#1:RetryOffset|};

                                        public int Sum => CacheCount + RetryOffset;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class BaseService
                                     {
                                         protected int _cacheCount, _retryOffset;

                                         public int Sum => _cacheCount + _retryOffset;
                                     }
                                 }
                                 """;

        // Both fields are declarators of one field declaration, so the two renames are applied to the same
        // variable list
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4107ProtectedFieldCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}