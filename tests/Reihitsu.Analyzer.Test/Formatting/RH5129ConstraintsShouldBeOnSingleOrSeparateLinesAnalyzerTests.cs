using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer"/> and <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer, RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Clauses with every kind of comment and directive in front of constraints that stand on one line
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ClausesWithTriviaInFrontOfTheConstraints => [
                                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the type parameter",
                                                                                                                                            "where$T : class, IDisposable, new()",
                                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                            ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                                            ConstraintClauseSources.Directives,
                                                                                                                                            ConstraintClauseSources.Regions),
                                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the colon",
                                                                                                                                            "where T$: class, IDisposable, new()",
                                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                            ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                                            ConstraintClauseSources.Directives,
                                                                                                                                            ConstraintClauseSources.Regions),
                                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the colon",
                                                                                                                                            "where T :$class, IDisposable, new()",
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
                                                                                                                                                          "where$T : {|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                                                          "where$T : class,\n                IDisposable,\n                new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("In front of the colon",
                                                                                                                                                          "where T$: {|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                                                          "where T$: class,\n              IDisposable,\n              new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the colon",
                                                                                                                                                          "where T :${|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                                                          "where T :$class,\n                  IDisposable,\n                  new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the first comma",
                                                                                                                                                          "where T : {|RH5129:class,$IDisposable, new()|}",
                                                                                                                                                          "where T : class,$IDisposable,\n                  new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the second comma",
                                                                                                                                                          "where T : {|RH5129:class, IDisposable,$new()|}",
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
                                                                                                                               .. ConstraintClauseSources.InsertTriviaInsideAConstraint("In the last constraint",
                                                                                                                                                                                        "where T : {|RH5129:class, IDictionary<int,$string>|}",
                                                                                                                                                                                        37,
                                                                                                                                                                                        "where T : class,\n                  IDictionary<int,$string>",
                                                                                                                                                                                        30,
                                                                                                                                                                                        ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                                                        ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                                                                                        ConstraintClauseSources.Directives),
                                                                                                                               .. ConstraintClauseSources.InsertTriviaInsideAConstraint("In the first constraint",
                                                                                                                                                                                        "where T : {|RH5129:IDictionary<int,$string>, new()|}",
                                                                                                                                                                                        30,
                                                                                                                                                                                        "where T : IDictionary<int,$string>,\n                  new()",
                                                                                                                                                                                        30,
                                                                                                                                                                                        ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                                                        ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                                                        ConstraintClauseSources.Directives)
                                                                                                                           ];

    /// <summary>
    /// Clauses with every kind of comment and directive whose line the fix would change or that the formatter refuses, in
    /// every gap
    /// </summary>
    private static IEnumerable<TestDataRow<string>> ClausesWithChangedTrivia => [
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the type parameter",
                                                                                                                            "where$T : {|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the colon",
                                                                                                                            "where T$: {|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the colon",
                                                                                                                            "where T :${|RH5129:class, IDisposable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the comma",
                                                                                                                            "where T : {|RH5129:class$, IDisposable, new()|}",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.Directives,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the comma",
                                                                                                                            "where T : {|RH5129:class$, IDisposable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.OnOneLine),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the first comma",
                                                                                                                            "where T : {|RH5129:class,$IDisposable, ICloneable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the second comma",
                                                                                                                            "where T : {|RH5129:class, IDisposable,$new()|}",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In the last constraint",
                                                                                                                            "where T : {|RH5129:class, IDictionary<int,$string>|}",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In the first constraint",
                                                                                                                            "where T : {|RH5129:IDictionary<int,$string>, IDisposable,\n            new()|}",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions)
                                                                                ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification examples: constraints of which two share a line while a line break stands between two of
    /// them or inside one are reported once, from the first through the last constraint, whichever declaration owns the
    /// clause
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-003")]
    public async Task ConstraintsThatShareALineInAMultiLineListAreReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IComparable<T>,
                                            IEquatable<T>, new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|RH5129:class, IDisposable,
                                            new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T : {|RH5129:class
                                                  , IDisposable, new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : {|RH5129:IEquatable<(int, // c
                                                              string)>, new()|}
                                    {
                                    }

                                    void M5<T>()
                                        where T : {|RH5129:IEquatable<
                                                      T>, new()|}
                                    {
                                    }

                                    void M6<T>()
                                        where T : {|RH5129:class, IEquatable<
                                                             T>|}
                                    {
                                    }

                                    void M7<T>()
                                        where T
                                            : {|RH5129:class, IDisposable,
                                              new()|}
                                    {
                                    }
                                }
                                """;
        const string otherDeclarations = """
                                         using System;

                                         class A<T>
                                             where T : {|RH5129:class, IDisposable,
                                                       new()|}
                                         {
                                         }

                                         record struct R<T>(T X)
                                             where T : {|RH5129:struct, IDisposable,
                                                       ICloneable|};

                                         union U<T>(T, string)
                                             where T : {|RH5129:class, IDisposable,
                                                       new()|};

                                         delegate void D<T>()
                                             where T : {|RH5129:class, IDisposable,
                                                       new()|};

                                         static class E
                                         {
                                             extension<T>(T value)
                                                 where T : {|RH5129:class, IDisposable,
                                                           new()|}
                                             {
                                                 public int X => 1;
                                             }

                                             static void M()
                                             {
                                                 void L<T>()
                                                     where T : {|RH5129:class, IDisposable,
                                                               new()|}
                                                 {
                                                 }
                                             }
                                         }
                                         """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
        await Verify(otherDeclarations);
        await Verify(NormalizeToCarriageReturnLineFeed(otherDeclarations));
    }

    /// <summary>
    /// Verifies the specification example: constraints that all stand on one line, constraints with a line break between
    /// every two neighbours, and a single constraint are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    public async Task ConstraintsOnOneLineOrOnALineEachAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class, IDisposable, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class,
                                                  IDisposable,
                                                  new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            class, new()
                                    {
                                    }

                                    void M4<T>()
                                        where T
                                            : class, new()
                                    {
                                    }

                                    void M5<T>()
                                        where
                                            T : class, new()
                                    {
                                    }

                                    void M6<T>()
                                        where T : class
                                                  , new()
                                    {
                                    }

                                    void M7<T>()
                                        where T : IEquatable<
                                                      T>
                                    {
                                    }

                                    void M8<T>()
                                        where T : IEquatable<(int, // c
                                                              string)>,
                                                  new()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that two constraints that share a line are reported and corrected at the start, in the middle, and at the
    /// end of a clause, and with a line break on either side of a comma
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-004")]
    [DataRow("where T : {|RH5129:class, IDisposable,\n                  ICloneable,\n                  new()|}", DisplayName = "At the start")]
    [DataRow("where T : {|RH5129:class,\n                  IDisposable, ICloneable,\n                  new()|}", DisplayName = "In the middle")]
    [DataRow("where T : {|RH5129:class,\n                  IDisposable,\n                  ICloneable, new()|}", DisplayName = "At the end")]
    [DataRow("where T : {|RH5129:class,\n                  IDisposable, ICloneable, new()|}", DisplayName = "All but one")]
    [DataRow("where T : {|RH5129:class\n                  , IDisposable\n                  , ICloneable, new()|}", DisplayName = "Behind a comma that starts a line")]
    public async Task SharedLineAtEveryPositionIsReportedAndFixed(string clause)
    {
        var fixedClause = "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies the boundary of a clause with two constraints, which share a line in a multi-line list only when a line
    /// break stands inside one of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    public async Task TwoConstraintsShareALineOnlyBesideALineBreakInsideOne()
    {
        await Verify(ConstraintClauseSources.CreateClauseSource("where T : class, new()"));
        await Verify(ConstraintClauseSources.CreateClauseSource("where T : class,\n            new()"));
        await Verify(ConstraintClauseSources.CreateClauseSource("where T : IEquatable<(int,\n            int)>,\n            new()"));
        await Verify(ConstraintClauseSources.CreateClauseSource("where T : {|RH5129:IEquatable<(int,\n            int)>, new()|}"));
    }

    /// <summary>
    /// Verifies the specification example: constraints that share a line are reported next to a comment, a directive, and
    /// disabled text, and behind a comment that keeps the first constraint below the colon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-002")]
    public async Task CommentOrDirectiveDoesNotKeepTheConstraintsFromBeingReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable, // c
                                                  new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IDisposable,
                                #pragma warning disable CS0168
                                                  new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T : {|RH5129:class, IDisposable,
                                #if X
                                                  ICloneable,
                                #endif
                                                  new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : // c
                                                  {|RH5129:class, IDisposable,
                                                  new()|}
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: constraints on one line are not reported when a comment or a directive in front
    /// of them starts a new line, nor when a comment that spans lines stands between them, nor are constraints with one
    /// line each behind a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task CommentInFrontOfOrBetweenConstraintsOnOneLineIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : // c
                                                  class, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                #pragma warning disable CS0168
                                                  class, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T // c
                                            : class, new()
                                    {
                                    }

                                    void M4<T>()
                                        where // c
                                            T : class, new()
                                    {
                                    }

                                    void M5<T>()
                                        where T : class, /* c
                                                  d */ new()
                                    {
                                    }

                                    void M6<T>()
                                        where T : class, // c
                                                  new()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that no comment and no directive in front of the first constraint makes constraints on one line count as
    /// multi-line
    /// </summary>
    /// <param name="clause">The constraint clause</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-002")]
    [DynamicData(nameof(ClausesWithTriviaInFrontOfTheConstraints))]
    public async Task EveryKindOfTriviaInFrontOfConstraintsOnOneLineIsNotReported(string clause)
    {
        await Verify(ConstraintClauseSources.CreateClauseSource(clause));
        await Verify(NormalizeToCarriageReturnLineFeed(ConstraintClauseSources.CreateClauseSource(clause)));
    }

    /// <summary>
    /// Verifies that a line break in the text of a delimited comment, between two constraints or inside one, does not make
    /// the constraints multi-line, in every documentation mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("where T : class, /* c\n            d */ IDisposable, new()", DisplayName = "Behind a comma")]
    [DataRow("where T : class, /** c\n            d */ IDisposable, new()", DisplayName = "Documentation comment behind a comma")]
    [DataRow("where T : class /* c\n            d */, IDisposable, new()", DisplayName = "In front of a comma")]
    [DataRow("where T : class, /* a\n            b */ /* c\n            d */ new()", DisplayName = "Two comments")]
    [DataRow("where T : IEquatable<(int, /* c\n            d */ string)>, new()", DisplayName = "Inside a constraint")]
    [DataRow("where T : /* c\n            d */ class, new()", DisplayName = "Behind the colon")]
    public async Task LineBreakInACommentDoesNotCountInEveryDocumentationMode(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies that the line break that ends a comment and one outside the text of a comment make the constraints
    /// multi-line, in every documentation mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-BLANK-008")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("where T : {|RH5129:class, /* c\n            d */ IDisposable,\n            new()|}", DisplayName = "Comment that spans lines")]
    [DataRow("where T : {|RH5129:class, /// c\n            IDisposable, new()|}", DisplayName = "Single-line documentation comment")]
    [DataRow("where T : {|RH5129:class, IDisposable, /** c */\n            new()|}", DisplayName = "Delimited documentation comment")]
    [DataRow("where T : {|RH5129:IEquatable<(int, /// c\n            string)>, new()|}", DisplayName = "Single-line documentation comment inside a constraint")]
    [DataRow("where T : {|RH5129:IEquatable<(int, // c\n            string)>, new()|}", DisplayName = "Line comment inside a constraint")]
    public async Task LineBreakBehindACommentCountsInEveryDocumentationMode(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies that the line break that ends a documentation comment separates two constraints, in every documentation
    /// mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-BLANK-008")]
    [DataRow("where T : class, /// c\n            new()", DisplayName = "Behind a comma")]
    [DataRow("where T : class /// c\n            , new()", DisplayName = "In front of a comma")]
    public async Task EndOfADocumentationCommentSeparatesTwoConstraintsInEveryDocumentationMode(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies that constraints that share a line inside a conditional group are reported only in the build that compiles
    /// them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task ConditionalDirectiveIsJudgedInTheBuildBeingAnalyzed()
    {
        const string cleanCode = """
                                 using System;

                                 class C
                                 {
                                     void M1<T>()
                                         where T : class,
                                 #if X
                                                   ICloneable, IFormattable,
                                 #endif
                                                   new()
                                     {
                                     }
                                 }
                                 """;
        const string reportedCode = """
                                    using System;

                                    class C
                                    {
                                        void M1<T>()
                                            where T : {|RH5129:class,
                                    #if X
                                                      ICloneable, IFormattable,
                                    #endif
                                                      new()|}
                                        {
                                        }
                                    }
                                    """;

        await VerifyWithPreprocessorSymbols(cleanCode);
        await VerifyWithPreprocessorSymbols(reportedCode, "X");
    }

    /// <summary>
    /// Verifies that the fix lays out the constraints of the branch the build compiles and keeps the branch another build
    /// compiles as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-DIAG-008")]
    [Requirement("SHARED-FIX-009")]
    public async Task FixKeepsTheBranchAnotherBuildCompiles()
    {
        const string testCode = """
                                #define X
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable,
                                #if X
                                                  ICloneable, IFormattable,
                                #else
                                                  IConvertible, IComparable,
                                #endif
                                                  new()|}
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  #define X
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : class,
                                                    IDisposable,
                                  #if X
                                                    ICloneable,
                                                    IFormattable,
                                  #else
                                                    IConvertible, IComparable,
                                  #endif
                                                    new()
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
    /// Verifies the specification example: every constraint gets a line of its own under the first one, the code of each
    /// constraint and the place of the keyword stay, and a clause whose line breaks all go stands on one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-004")]
    public async Task FixLaysOutTheClause()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IEquatable< (int,int) >,
                                            new( )|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class
                                                  , IDisposable, new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T
                                            : {|RH5129:class, IDisposable,
                                              new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : {|RH5129:class, IEquatable<
                                                             T>, new
                                            ()|}
                                    {
                                    }

                                    void M5<T>() where  T:{|RH5129:class,IDisposable,
                                            new()|}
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
                                                    IEquatable< (int,int) >,
                                                    new( )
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
                                          where T : class, IEquatable<T>, new()
                                      {
                                      }

                                      void M5<T>() where T : class,
                                                             IDisposable,
                                                             new()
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
    [Requirement("RH5129-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAConstraintThatSpansLinesAsOnePiece()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:IEquatable<(int, // c
                                                              string)>, new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IEquatable<(int,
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
                                          where T : IEquatable<(int, // c
                                                                string)>,
                                                    new()
                                      {
                                      }

                                      void M2<T>()
                                          where T : class,
                                                    IEquatable<(int,
                                                                // c
                                                                IComparable< string >)>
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
    /// Verifies the specification example: a constraint whose later lines would start left of the line of the clause is
    /// formatted instead of moved
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-004")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixFormatsAConstraintThatWouldLandLeftOfTheClause()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IEquatable<(int,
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
                                          where T : class,
                                                    IEquatable<(int,

                                                                // c
                                                                IComparable<string>)>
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
    /// Verifies the specification example: a further clause behind the reported one keeps its place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheClauseBehindTheReportedOne()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T, U>()
                                        where T : {|RH5129:class, IDisposable,
                                                  new()|} where U : struct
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
                                                    IDisposable,
                                                    new() where U : struct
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
    /// Verifies that two clauses of one declaration that share a line are each reported, and that the single fixes and one
    /// Fix All lay each of them out where it ends up
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-003")]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task TwoClausesOnOneLineAreLaidOutOnTheirOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T, U>()
                                        where T : {|RH5129:class, IDisposable,
                                                  new()|} where U : {|RH5129:class, ICloneable,
                                                  new()|}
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
                                                    IDisposable,
                                                    new() where U : class,
                                                                    ICloneable,
                                                                    new()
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
    /// Verifies that every kind of constraint gets a line of its own as written, as the first, the middle, and the last one
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-004")]
    [DataRow("where T : {|RH5129:class?, global::System.IDisposable,\n            new()|}", "where T : class?,\n                  global::System.IDisposable,\n                  new()", DisplayName = "Nullable class and qualified name")]
    [DataRow("where T : {|RH5129:notnull, IEquatable<(int A, string B)>,\n            ICloneable|}", "where T : notnull,\n                  IEquatable<(int A, string B)>,\n                  ICloneable", DisplayName = "Not null and tuple")]
    [DataRow("where T : {|RH5129:unmanaged, IDictionary<int, List< string >>,\n            IDisposable|}", "where T : unmanaged,\n                  IDictionary<int, List< string >>,\n                  IDisposable", DisplayName = "Unmanaged and nested type arguments")]
    [DataRow("where T : {|RH5129:IDisposable, new(),\n            allows ref struct|}", "where T : IDisposable,\n                  new(),\n                  allows ref struct", DisplayName = "Constructor and allows clause")]
    [DataRow("where T : {|RH5129:struct, IDisposable,\n            IEquatable<T>|}", "where T : struct,\n                  IDisposable,\n                  IEquatable<T>", DisplayName = "Structure")]
    public async Task EveryKindOfConstraintIsLaidOut(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a clause whose only line breaks are ones that formatting joins inside a constraint ends up on one
    /// line, unless a comment keeps the first constraint or the colon on a line of its own
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-004")]
    [Requirement("RH5129-005")]
    [Requirement("FMT-BREAK-037")]
    [DataRow("where T : {|RH5129:IDisposable, allows\n            ref\n            struct|}", "where T : IDisposable, allows ref struct", DisplayName = "Allows clause")]
    [DataRow("where T : {|RH5129:class, new(\n            )|}", "where T : class, new()", DisplayName = "Constructor")]
    [DataRow("where T : // c\n            {|RH5129:class, IEquatable<\n            T>|}", "where T : // c\n                  class,\n                  IEquatable<T>", DisplayName = "First constraint behind a comment")]
    [DataRow("where T // c\n            : {|RH5129:class, IEquatable<\n            T>|}", "where T // c\n            : class,\n              IEquatable<T>", DisplayName = "Colon behind a comment")]
    [DataRow("where // c\n            T : {|RH5129:class, IEquatable<\n            T>|}", "where // c\n            T : class, IEquatable<T>", DisplayName = "Type parameter behind a comment")]
    public async Task LineBreaksThatFormattingJoinsInsideAConstraintLeaveTheClauseOnOneLine(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the keyword keeps its column, left and right of the one RH5110 asks for, and that the constraints are
    /// aligned to it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-004")]
    public async Task KeywordKeepsItsColumn()
    {
        const string leftCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                where T : {|RH5129:class, IDisposable,
                                            new()|}
                                    {
                                    }
                                }
                                """;
        const string fixedLeftCode = """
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
        const string rightCode = """
                                 using System;

                                 class C
                                 {
                                     void M1<T>()
                                                                         where T : {|RH5129:class, IDisposable,
                                             new()|}
                                     {
                                     }
                                 }
                                 """;
        const string fixedRightCode = """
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
            await VerifyCodeFixWithEndOfLine(leftCode, fixedLeftCode, endOfLine);
            await VerifyCodeFixWithEndOfLine(rightCode, fixedRightCode, endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered next to a comment, a directive, and disabled text whose line
    /// stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("FMT-BLANK-011")]
    public async Task CommentOrDirectiveWhoseLineStaysKeepsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            // c
                                            new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IDisposable,
                                #pragma warning disable CS0168
                                            new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T : {|RH5129:class, IDisposable,
                                #if X
                                                  ICloneable, IFormattable,
                                #endif
                                                  new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : // c
                                                  {|RH5129:class, IDisposable,
                                                  new()|}
                                    {
                                    }

                                    void M5<T>()
                                        where T // c
                                            : {|RH5129:class, IDisposable,
                                              new()|}
                                    {
                                    }

                                    void M6<T>()
                                        where T : {|RH5129:class /* c */,
                                                  IDisposable, new()|}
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

                                                    // c
                                                    new()
                                      {
                                      }

                                      void M2<T>()
                                          where T : class,
                                                    IDisposable,
                                  #pragma warning disable CS0168
                                                    new()
                                      {
                                      }

                                      void M3<T>()
                                          where T : class,
                                                    IDisposable,
                                  #if X
                                                    ICloneable, IFormattable,
                                  #endif
                                                    new()
                                      {
                                      }

                                      void M4<T>()
                                          where T : // c
                                                    class,
                                                    IDisposable,
                                                    new()
                                      {
                                      }

                                      void M5<T>()
                                          where T // c
                                              : class,
                                                IDisposable,
                                                new()
                                      {
                                      }

                                      void M6<T>()
                                          where T : class /* c */,
                                                    IDisposable,
                                                    new()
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
    /// Verifies the first three clauses of the specification example: a comment line above a constraint is aligned with the
    /// line of the constraint, whatever its column was
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("FMT-INDENT-006")]
    [Requirement("FMT-BLANK-011")]
    public async Task CommentLineIsAlignedWithTheConstraintBelowIt()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable,
                                    // c
                                                  new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IDisposable,
                                // ICloneable,
                                            new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                        // c
                                            {|RH5129:class, IDisposable,
                                            new()|}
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

                                                    // c
                                                    new()
                                      {
                                      }

                                      void M2<T>()
                                          where T : class,
                                                    IDisposable,

                                                    // ICloneable,
                                                    new()
                                      {
                                      }

                                      void M3<T>()
                                          where T :

                                                    // c
                                                    class,
                                                    IDisposable,
                                                    new()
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
    /// Verifies the last three clauses of the specification example: a directive goes to column 0 next to comment lines,
    /// whatever its column was, and disabled text keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("FMT-INDENT-006")]
    [Requirement("FMT-INDENT-009")]
    [Requirement("FMT-BLANK-011")]
    public async Task DirectiveGoesToColumnZero()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M4<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            // c
                                #pragma warning disable CS0168
                                      // d
                                            /* e */ new()|}
                                    {
                                    }

                                    void M5<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            // c
                                            #pragma warning disable CS0168
                                            new()|}
                                    {
                                    }

                                    void M6<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            #if X
                                            ICloneable,
                                            #endif
                                            new()|}
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M4<T>()
                                          where T : class,
                                                    IDisposable,

                                                    // c
                                  #pragma warning disable CS0168
                                                    // d
                                                    /* e */ new()
                                      {
                                      }

                                      void M5<T>()
                                          where T : class,
                                                    IDisposable,

                                                    // c
                                  #pragma warning disable CS0168
                                                    new()
                                      {
                                      }

                                      void M6<T>()
                                          where T : class,
                                                    IDisposable,
                                  #if X
                                              ICloneable,
                                  #endif
                                                    new()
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
    /// Verifies the specification example: a comment on a line the fix would split and a comment in front of a comma on a
    /// later line withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-003")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentWhoseLineTheFixChangesWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable, // c
                                                  new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IEquatable<(int, // c
                                                                     string)>|}
                                    {
                                    }

                                    void M3<T>()
                                        where /* c */ T : {|RH5129:class, IDisposable,
                                                          new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : {|RH5129:class, IDisposable
                                                  // c
                                                  , new()|}
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that of a comment line that spans lines only the first line is aligned with the constraint below it
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("FMT-INDENT-006")]
    [Requirement("FMT-INDENT-007")]
    [DataRow("where T : {|RH5129:class, IDisposable,\n    /* c\n            d */\n            new()|}", "where T : class,\n                  IDisposable,\n\n                  /* c\n            d */\n                  new()", DisplayName = "Block comment")]
    [DataRow("where T : {|RH5129:class, IDisposable,\n    /** c\n            d */\n            new()|}", "where T : class,\n                  IDisposable,\n\n                  /** c\n            d */\n                  new()", DisplayName = "Delimited documentation comment")]
    public async Task FirstLineOfACommentThatSpansLinesIsAlignedWithTheConstraint(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment that spans lines and starts behind a comma withholds the fix when the fix would change the
    /// line it starts on
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("where T : {|RH5129:class, IDisposable, /* c\n            d */\n            new()|}", DisplayName = "Block comment")]
    [DataRow("where T : {|RH5129:class, IDisposable, /** c\n            d */\n            new()|}", DisplayName = "Delimited documentation comment")]
    public async Task CommentThatSpansLinesBehindACommaWithholdsTheFix(string clause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ConstraintClauseSources.CreateClauseSource(clause), endOfLine));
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
    [Requirement("RH5129-002")]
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
    [Requirement("RH5129-002")]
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
    [Requirement("RH5129-002")]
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
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task CodeBehindTheClauseKeepsItsPlace()
    {
        const string testCode = """
                                using System;

                                abstract class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|} { }

                                    int M2<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|} => 1;

                                    public abstract void M3<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|};

                                    void M4<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|} // e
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
                                                    IDisposable,
                                                    new() { }

                                      int M2<T>()
                                          where T : class,
                                                    IDisposable,
                                                    new() => 1;

                                      public abstract void M3<T>()
                                          where T : class,
                                                    IDisposable,
                                                    new();

                                      void M4<T>()
                                          where T : class,
                                                    IDisposable,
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
    /// Verifies that a comment in front of the keyword withholds the fix when the fix splits their line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentInFrontOfTheKeywordWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>() /* d */ where T : {|RH5129:class, IDisposable,
                                            new()|}
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a tab elsewhere in the file, which RH5601 reports, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-015")]
    public async Task ReportedTabInTheFileWithholdsTheFix()
    {
        var testCode = ConstraintClauseSources.CreateClauseSource("where T : {|RH5129:class, IDisposable,\n            new()|}")
                                              .Replace("class C", "class\tC");

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the clause of every kind of declaration that can own one is reported and laid out, and that formatting
    /// the result changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-001")]
    [Requirement("RH5129-004")]
    public async Task FixLaysOutTheClauseOfEveryDeclaration()
    {
        const string clause = "where T : {|RH5129:IDisposable, ICloneable,\n    IFormattable|}";
        const string fixedClause = "where T : IDisposable,\n          ICloneable,\n          IFormattable";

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
    [Requirement("RH5129-004")]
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
                                                {|RH5129:class
                                                , IDisposable, new()|}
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

        await VerifyIsCleanAsync<RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer>(resultCode);
        await VerifyIsCleanAsync<RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer>(resultCode);
    }

    /// <summary>
    /// Verifies that Fix All and the single fixes correct the clauses whose fix is offered and leave the ones between them
    /// whose comment withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesTheClausesWhoseFixIsWithheld()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T : {|RH5129:class, IDisposable, // c
                                                  new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T : {|RH5129:class, IDisposable
                                                  // c
                                                  , new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T : {|RH5129:class, IDisposable,
                                            new()|}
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

                                      void M2<T>()
                                          where T : {|RH5129:class, IDisposable, // c
                                                    new()|}
                                      {
                                      }

                                      void M3<T>()
                                          where T : {|RH5129:class, IDisposable
                                                    // c
                                                    , new()|}
                                      {
                                      }

                                      void M4<T>()
                                          where T : class,
                                                    IDisposable,
                                                    new()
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
    [Requirement("RH5129-006")]
    [Requirement("SHARED-JOIN-002")]
    public async Task FileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 using System;

                                 class C
                                 {
                                     int _broken = ;

                                     void M1<T>()
                                         where T : class, IDisposable,
                                                   new()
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
                                            where T : {|RH5129:class, IDisposable,
                                                      new()|}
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
                                        where T : {|#0:class, IDisposable,
                                            new()|}
                                    {
                                    }

                                    void M2<T>()
                                        where T :
                                            {|#1:class, IDisposable,
                                            new()|}
                                    {
                                    }

                                    void M3<T>()
                                        where T : {|#2:class
                                            , IDisposable, new()|}
                                    {
                                    }

                                    void M4<T>()
                                        where T :
                                            class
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
                                         where T : class,
                                                   IDisposable,
                                                   new()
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
                                         where T :
                                             class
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
                                  Diagnostics(RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}