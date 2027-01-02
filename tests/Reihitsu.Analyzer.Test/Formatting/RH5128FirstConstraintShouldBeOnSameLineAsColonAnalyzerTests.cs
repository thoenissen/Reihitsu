using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer"/> and <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzerTests : BatchCodeFixTestsBase<RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer, RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Clauses with every kind of comment and directive between the colon and a first constraint that starts a line or not
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ClausesWithTriviaBehindTheColon => [
                                                                                           .. ConstraintClauseSources.InsertTrivia("Behind the colon",
                                                                                                                                   "where T :$class, IDisposable,\n            new()",
                                                                                                                                   ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                   ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                   ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                   ConstraintClauseSources.OnOneLine,
                                                                                                                                   ConstraintClauseSources.Directives,
                                                                                                                                   ConstraintClauseSources.Regions)
                                                                                       ];

    /// <summary>
    /// Clauses with every kind of comment and directive whose line the fix keeps, in every gap next to a constraint, the
    /// colon, and the type parameter
    /// </summary>
    private static IEnumerable<TestDataRow<(string Clause, string FixedClause)>> ClausesWithKeptTrivia => [
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("In front of the type parameter",
                                                                                                                                                          "where$T :\n            {|RH5128:class|}, IDisposable,\n            new()",
                                                                                                                                                          "where$T : class,\n                IDisposable,\n                new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("In front of the colon",
                                                                                                                                                          "where T$:\n            {|RH5128:class|}, IDisposable,\n            new()",
                                                                                                                                                          "where T$: class,\n              IDisposable,\n              new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the first comma",
                                                                                                                                                          "where T :\n            {|RH5128:class|},$IDisposable, new()",
                                                                                                                                                          "where T : class,$IDisposable,\n                  new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the second comma",
                                                                                                                                                          "where T :\n            {|RH5128:class|}, IDisposable,$new()",
                                                                                                                                                          "where T : class,\n                  IDisposable,$new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                                          ConstraintClauseSources.Directives)
                                                                                                          ];

    /// <summary>
    /// Clauses with every kind of comment and directive whose line the fix keeps, inside a constraint
    /// </summary>
    private static IEnumerable<TestDataRow<(string Clause, string FixedClause)>> ClausesWithKeptTriviaInsideAConstraint => [
                                                                                                                               .. ConstraintClauseSources.InsertTriviaInsideAConstraint("In the only constraint",
                                                                                                                                                                                        "where T :\n            {|RH5128:IDictionary<int,$string>|}",
                                                                                                                                                                                        24,
                                                                                                                                                                                        "where T : IDictionary<int,$string>",
                                                                                                                                                                                        30,
                                                                                                                                                                                        ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                                                        ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                                                                        ConstraintClauseSources.Directives)
                                                                                                                           ];

    /// <summary>
    /// Clauses with every kind of comment and directive whose line the fix would change or that the formatter refuses, in
    /// every gap
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ClausesWithChangedTrivia => [
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the type parameter",
                                                                                                                            "where$T :\n            {|RH5128:class|}, IDisposable,\n            new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the colon",
                                                                                                                            "where T$:\n            {|RH5128:class|}, IDisposable,\n            new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the comma",
                                                                                                                            "where T :\n            {|RH5128:class|}$, IDisposable, new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Directives,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the first comma",
                                                                                                                            "where T :\n            {|RH5128:class|},$IDisposable, new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the second comma",
                                                                                                                            "where T :\n            {|RH5128:class|}, IDisposable,$new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In the only constraint",
                                                                                                                            "where T :\n            {|RH5128:IDictionary<int,$string>|}",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions)
                                                                                ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification examples: the first constraint is reported when only whitespace and line breaks separate
    /// it from the colon, whichever declaration owns the clause
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-001")]
    [Requirement("RH5128-003")]
    public async Task FirstConstraintBelowTheColonIsReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|RH5128:IDisposable|}
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            {|RH5128:class|}, new()
                                    {
                                    }

                                    void M4<T>()
                                        where T :

                                            {|RH5128:class|}
                                    {
                                    }
                                }
                                """;
        const string otherDeclarations = """
                                         using System;

                                         class A<T>
                                             where T :
                                                 {|RH5128:class|}
                                         {
                                         }

                                         record struct R<T>(T X)
                                             where T :
                                                 {|RH5128:struct|};

                                         union U<T>(T, string)
                                             where T :
                                                 {|RH5128:class|};

                                         delegate void D<T>()
                                             where T :
                                                 {|RH5128:IDisposable|};

                                         static class E
                                         {
                                             extension<T>(T value)
                                                 where T :
                                                     {|RH5128:class|}
                                             {
                                                 public int X => 1;
                                             }
                                         }
                                         """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
        await Verify(otherDeclarations);
        await Verify(NormalizeToCarriageReturnLineFeed(otherDeclarations));
    }

    /// <summary>
    /// Verifies the specification example: a first constraint on the line of the colon is not reported, also when the colon
    /// or the type parameter starts a line or a later constraint does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-001")]
    public async Task FirstConstraintOnTheLineOfTheColonIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class,
                                                  new()
                                    {
                                    }

                                    void M3<T>()
                                        where T
                                            : class, new()
                                    {
                                    }

                                    void M4<T>()
                                        where
                                            T : class, new()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a first constraint is not reported behind a comment or a directive that stands
    /// between the colon and the constraint
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-002")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-JOIN-001")]
    public async Task CommentOrDirectiveBehindTheColonPreventsTheReport()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : // c
                                                  class
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                                  // c
                                                  class
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                                  /* c */ class
                                    {
                                    }

                                    void M4<T>()
                                        where T :
                                #pragma warning disable CS0168
                                                  class
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that every kind of comment and directive between the colon and the first constraint prevents the report
    /// </summary>
    /// <param name="clause">The constraint clause</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-002")]
    [Requirement("SHARED-JOIN-001")]
    [DynamicData(nameof(ClausesWithTriviaBehindTheColon))]
    public async Task EveryKindOfTriviaBehindTheColonPreventsTheReport(string clause)
    {
        await Verify(ConstraintClauseSources.CreateClauseSource(clause));
        await Verify(NormalizeToCarriageReturnLineFeed(ConstraintClauseSources.CreateClauseSource(clause)));
    }

    /// <summary>
    /// Verifies that a comment between the colon and the first constraint prevents the report in every documentation mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-002")]
    [Requirement("SHARED-JOIN-001")]
    [DataRow("where T : /// c\n            class", DisplayName = "Single-line documentation comment")]
    [DataRow("where T :\n            /** c */\n            class", DisplayName = "Delimited documentation comment")]
    [DataRow("where T : /* c\n            d */ class", DisplayName = "Comment that spans lines")]
    [DataRow("where T :\n            /** c\n            d */ class", DisplayName = "Delimited documentation comment that spans lines on a later line")]
    public async Task CommentBehindTheColonPreventsTheReportInEveryDocumentationMode(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies that a comment in front of the colon or behind the first constraint does not prevent the report, in every
    /// documentation mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-001")]
    [Requirement("RH5128-002")]
    [DataRow("where T /* c */ :\n            {|RH5128:class|}", DisplayName = "In front of the colon")]
    [DataRow("where T\n            /// c\n            :\n            {|RH5128:class|}", DisplayName = "Above the colon")]
    [DataRow("where T :\n            {|RH5128:class|} /** c */,\n            new()", DisplayName = "Behind the constraint")]
    public async Task CommentOutsideTheGapDoesNotPreventTheReport(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies the specification example: the first constraint moves to the colon, every further constraint gets a line of
    /// its own, and the code of each constraint and the place of the keyword stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-004")]
    public async Task FixLaysOutTheClause()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|RH5128:IEquatable< int >|}
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            {|RH5128:class|}, new()
                                    {
                                    }

                                    void M4<T>()
                                        where T :
                                            {|RH5128:class|}, IDisposable,
                                            new()
                                    {
                                    }

                                    void M5<T>() where T :
                                            {|RH5128:class|}
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : IEquatable< int >
                                      {
                                      }

                                      void M2<T>()
                                          where T : class,
                                                    new()
                                      {
                                      }

                                      void M3<T>()
                                          where T : class,
                                                    new()
                                      {
                                      }

                                      void M4<T>()
                                          where T : class,
                                                    IDisposable,
                                                    new()
                                      {
                                      }

                                      void M5<T>() where T : class
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: a constraint that spans lines keeps its code and moves as one piece with its
    /// first token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-004")]
    public async Task FixMovesAConstraintThatSpansLinesAsOnePiece()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                                      {|RH5128:IEquatable<(int,
                                                                  // c
                                                                  IComparable< string >)>|}
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : IEquatable<(int,
                                                                // c
                                                                IComparable< string >)>
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: a comment behind a comma stands on a line the fix would change, so no fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindACommaOnALineTheFixChangesWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|RH5128:class|}, // c
                                            new()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that every kind of constraint is reported on its whole text and moves to the colon as written
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-001")]
    [Requirement("RH5128-003")]
    [Requirement("RH5128-004")]
    [DataRow("where T :\n            {|RH5128:class?|},\n            new()", "where T : class?,\n                  new()", DisplayName = "Nullable class")]
    [DataRow("where T :\n            {|RH5128:unmanaged|}", "where T : unmanaged", DisplayName = "Unmanaged")]
    [DataRow("where T :\n            {|RH5128:notnull|},\n            new()", "where T : notnull,\n                  new()", DisplayName = "Not null")]
    [DataRow("where T :\n            {|RH5128:new()|}", "where T : new()", DisplayName = "Constructor")]
    [DataRow("where T :\n            {|RH5128:allows ref struct|}", "where T : allows ref struct", DisplayName = "Allows clause")]
    [DataRow("where T :\n            {|RH5128:Dictionary<int, List< string >>|}", "where T : Dictionary<int, List< string >>", DisplayName = "Nested type arguments")]
    [DataRow("where T :\n            {|RH5128:global::System.IEquatable<(int A, string B)>|},\n            new()", "where T : global::System.IEquatable<(int A, string B)>,\n                  new()", DisplayName = "Tuple and qualified name")]
    [DataRow("where T :\n\n            {|RH5128:class|},\n            new()", "where T : class,\n                  new()", DisplayName = "Behind a blank line")]
    [DataRow("where T :\n            {|RH5128:allows\n            ref\n            struct|}", "where T : allows ref struct", DisplayName = "Spread over lines")]
    public async Task EveryKindOfConstraintIsReportedAndMoved(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the fix joins a line break behind the keyword and in front of the colon and aligns the constraints to
    /// a colon or a type parameter that a comment or a directive keeps on a line of its own
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-004")]
    [Requirement("RH5129-005")]
    [Requirement("FMT-INDENT-032")]
    [DataRow("where\n            T\n            :\n            {|RH5128:class|}, new()", "where T : class,\n                  new()", DisplayName = "Line breaks without a comment")]
    [DataRow("where T // c\n            :\n            {|RH5128:class|}, new()", "where T // c\n            : class,\n              new()", DisplayName = "Colon behind a comment")]
    [DataRow("where T\n#pragma warning disable CS0168\n            :\n            {|RH5128:class|}", "where T\n#pragma warning disable CS0168\n            : class", DisplayName = "Colon behind a directive")]
    [DataRow("where // c\n            T :\n            {|RH5128:class|}, new()", "where // c\n            T : class,\n                new()", DisplayName = "Type parameter behind a comment")]
    public async Task FixJoinsOrKeepsTheGapsInFrontOfTheColon(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that two clauses of one declaration that share a line are each reported, and that the single fixes and one
    /// Fix All lay each of them out where it ends up
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-003")]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task TwoClausesOnOneLineAreLaidOutOnTheirOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T, U>()
                                        where T :
                                            {|RH5128:class|}, new() where U :
                                            {|RH5128:class|}, IDisposable
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T, U>()
                                          where T : class,
                                                    new() where U : class,
                                                                    IDisposable
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment or a directive in a gap of the clause keeps its line while the clause is laid out around it,
    /// that a comment on a line of its own is aligned with the line below it behind a blank line, that a directive ends up
    /// in column 0 and disabled text keeps its column, and that formatting the result changes nothing
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [DynamicData(nameof(ClausesWithKeptTrivia))]
    public async Task FixKeepsTheLineOfEveryKindOfTriviaInEveryGap(string clause, string fixedClause)
    {
        AssertFormattingChangesNothing(ConstraintClauseSources.CreateClauseSource(fixedClause));

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment inside a constraint moves with the constraint as written and that a directive and disabled
    /// text there keep their column
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("FMT-PIPE-035")]
    [DynamicData(nameof(ClausesWithKeptTriviaInsideAConstraint))]
    public async Task FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the clause is reported without a fix when the fix would change the line of a comment or when the
    /// formatter refuses the clause
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    [DynamicData(nameof(ClausesWithChangedTrivia))]
    public async Task FixIsWithheldWhereTheLineOfACommentWouldChange(string clause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ConstraintClauseSources.CreateClauseSource(clause), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a body, an expression body, a semicolon, and a comment behind the last constraint stay behind it on
    /// its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task CodeBehindTheClauseKeepsItsPlace()
    {
        const string testCode = """
                                using System;

                                abstract class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new() { }

                                    int M2<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new() => 1;

                                    public abstract void M3<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new();

                                    void M4<T>()
                                        where T :
                                            {|RH5128:class|},
                                            new() // e
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  abstract class C
                                  {
                                      void M1<T>()
                                          where T : class,
                                                    new() { }

                                      int M2<T>()
                                          where T : class,
                                                    new() => 1;

                                      public abstract void M3<T>()
                                          where T : class,
                                                    new();

                                      void M4<T>()
                                          where T : class,
                                                    new() // e
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment in front of the keyword withholds the fix when the fix changes their line, and so does a
    /// comment behind a constraint that moves to another line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnAChangedLineAroundTheClauseWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>() /* d */ where T :
                                            {|RH5128:class|},
                                            new()
                                    {
                                    }
                                }
                                """;
        const string otherClause = """
                                   using System;

                                   class C
                                   {
                                       void M1<T>()
                                           where T :
                                               {|RH5128:class|}, new() // e
                                       {
                                       }
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
        await VerifyNoCodeFixIsOffered(otherClause);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(otherClause));
    }

    /// <summary>
    /// Verifies that a tab elsewhere in the file, which RH5601 reports, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-015")]
    public async Task ReportedTabInTheFileWithholdsTheFix()
    {
        var testCode = ConstraintClauseSources.CreateClauseSource("where T :\n            {|RH5128:class|}, new()").Replace("class C", "class\tC");

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the clause of every kind of declaration that can own one is reported and laid out, and that formatting
    /// the result changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-001")]
    [Requirement("RH5128-004")]
    public async Task FixLaysOutTheClauseOfEveryDeclaration()
    {
        const string clause = "where T :\n    {|RH5128:IDisposable|}, ICloneable";
        const string fixedClause = "where T : IDisposable,\n          ICloneable";

        AssertFormattingChangesNothing(ConstraintClauseSources.CreateOwnersSource(fixedClause));

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(ConstraintClauseSources.CreateOwnersSource(clause),
                                                          ConstraintClauseSources.CreateOwnersSource(fixedClause),
                                                          endOfLine);
        }
    }

    /// <summary>
    /// Verifies that one application corrects every mistake of a clause, also those the two other rules for constraints
    /// report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("SHARED-FIX-004")]
    public async Task FixLeavesNothingForTheOtherConstraintRules()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where
                                            T
                                            :
                                                {|RH5128:class|}
                                                , IDisposable, new()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : class,
                                                    IDisposable,
                                                    new()
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
        }

        await VerifyIsCleanAsync<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer>(resultCode);
    }

    /// <summary>
    /// Verifies that Fix All and the single fixes correct the clauses whose fix is offered and leave the ones between them
    /// whose comment withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesTheClausesWhoseFixIsWithheld()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|RH5128:class|}, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|RH5128:class|}, // c
                                            new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            {|RH5128:class|} // d
                                    {
                                    }

                                    void M4<T>()
                                        where T :
                                            {|RH5128:class|}
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : class,
                                                    new()
                                      {
                                      }

                                      void M2<T>()
                                          where T :
                                              {|RH5128:class|}, // c
                                              new()
                                      {
                                      }

                                      void M3<T>()
                                          where T :
                                              {|RH5128:class|} // d
                                      {
                                      }

                                      void M4<T>()
                                          where T : class
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testCode, endOfLine),
                         ConvertEndOfLine(resultCode, endOfLine),
                         test =>
                         {
                             test.FixedState.MarkupHandling = MarkupMode.Allow;
                             test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                             test.NumberOfIncrementalIterations = 2;
                             test.NumberOfFixAllIterations = 1;
                         });
        }
    }

    /// <summary>
    /// Verifies the specification example: nothing is reported in a file with a syntax error, also when the error stands
    /// outside the clause, and the same clause is reported once the error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5128-005")]
    [Requirement("SHARED-JOIN-002")]
    public async Task FileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 using System;

                                 class C
                                 {
                                     int _broken = ;

                                     void M1<T>()
                                         where T :
                                             class
                                     {
                                     }
                                 }
                                 """;
        const string withoutError = """
                                    using System;

                                    class C
                                    {
                                        int _broken = 1;

                                        void M1<T>()
                                            where T :
                                                {|RH5128:class|}
                                        {
                                        }
                                    }
                                    """;

        await Verify(withError, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(NormalizeToCarriageReturnLineFeed(withError), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        await Verify(withoutError);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T :
                                            {|#0:class|}
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|#1:class|}, IDisposable, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            {|#2:class|}
                                            , IDisposable, new()
                                    {
                                    }

                                    void M4<T>()
                                        where T : class, IDisposable,
                                            new()
                                    {
                                    }

                                    void M5<T>()
                                        where T : class
                                            , new()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M1<T>()
                                         where T : class
                                     {
                                     }

                                     void M2<T>()
                                         where T : class,
                                                   IDisposable,
                                                   new()
                                     {
                                     }

                                     void M3<T>()
                                         where T : class,
                                                   IDisposable,
                                                   new()
                                     {
                                     }

                                     void M4<T>()
                                         where T : class, IDisposable,
                                             new()
                                     {
                                     }

                                     void M5<T>()
                                         where T : class
                                             , new()
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}