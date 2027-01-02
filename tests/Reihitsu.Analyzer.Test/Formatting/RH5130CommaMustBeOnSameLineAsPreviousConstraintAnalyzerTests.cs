using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer"/> and <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzerTests : BatchCodeFixTestsBase<RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer, RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider>
{
    #region Properties

    /// <summary>
    /// Clauses with every kind of comment and directive whose line the fix keeps, in every gap next to a constraint, the
    /// colon, and the type parameter
    /// </summary>
    private static IEnumerable<TestDataRow<(string Clause, string FixedClause)>> ClausesWithKeptTrivia => [
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("In front of the type parameter",
                                                                                                                                                          "where$T : class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                                                          "where$T : class,\n                IDisposable,\n                new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("In front of the colon",
                                                                                                                                                          "where T$: class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                                                          "where T$: class,\n              IDisposable,\n              new()",
                                                                                                                                                          12,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the colon",
                                                                                                                                                          "where T :$class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                                                          "where T :$class,\n                  IDisposable,\n                  new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind the reported comma",
                                                                                                                                                          "where T : class\n            {|RH5130:,|}$IDisposable, new()",
                                                                                                                                                          "where T : class,$IDisposable,\n                  new()",
                                                                                                                                                          18,
                                                                                                                                                          ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                          ConstraintClauseSources.Directives),
                                                                                                              .. ConstraintClauseSources.InsertKeptTrivia("Behind a further comma",
                                                                                                                                                          "where T : class\n            {|RH5130:,|} IDisposable,$new()",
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
                                                                                                                               .. ConstraintClauseSources.InsertTriviaInsideAConstraint("In front of the reported comma",
                                                                                                                                                                                        "where T : IDictionary<int,$string>\n            {|RH5130:,|} new()",
                                                                                                                                                                                        30,
                                                                                                                                                                                        "where T : IDictionary<int,$string>,\n                  new()",
                                                                                                                                                                                        30,
                                                                                                                                                                                        ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                                                                                        ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                                                                                        ConstraintClauseSources.Directives),
                                                                                                                               .. ConstraintClauseSources.InsertTriviaInsideAConstraint("Behind the reported comma",
                                                                                                                                                                                        "where T : class\n            {|RH5130:,|} IDictionary<int,$string>",
                                                                                                                                                                                        26,
                                                                                                                                                                                        "where T : class,\n                  IDictionary<int,$string>",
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
                                                                                                                            "where$T : class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the colon",
                                                                                                                            "where T$: class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the colon",
                                                                                                                            "where T :$class\n            {|RH5130:,|} IDisposable, new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In front of the reported comma",
                                                                                                                            "where T : class${|RH5130:,|} IDisposable, new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnTheirOwnLine,
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.Directives,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind the reported comma",
                                                                                                                            "where T : class\n            {|RH5130:,|}$IDisposable, new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("Behind a further comma",
                                                                                                                            "where T : class\n            {|RH5130:,|} IDisposable,$new()",
                                                                                                                            ConstraintClauseSources.BehindTheTokenInFront,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions),
                                                                                    .. ConstraintClauseSources.InsertTrivia("In the constraint in front of the comma",
                                                                                                                            "where T : IDictionary<int,$string>\n            {|RH5130:,|} new()",
                                                                                                                            ConstraintClauseSources.InFrontOfTheNextToken,
                                                                                                                            ConstraintClauseSources.OnOneLine,
                                                                                                                            ConstraintClauseSources.Regions)
                                                                                ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification examples: every comma that starts on a later line than the constraint in front of it ends
    /// on is reported, on the comma, whichever declaration owns the clause
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-001")]
    [Requirement("RH5130-003")]
    public async Task CommaBelowItsConstraintIsReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class
                                                  {|RH5130:,|} new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class
                                                  {|RH5130:,|} IDisposable, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T : class
                                                  {|RH5130:,|}
                                                  IDisposable
                                                  {|RH5130:,|}new()
                                    {
                                    }

                                    void M4<T>()
                                        where T : IEquatable<
                                                      T>
                                                  {|RH5130:,|} new()
                                    {
                                    }
                                }
                                """;
        const string otherDeclarations = """
                                         using System;

                                         interface I<T>
                                             where T : class
                                                       {|RH5130:,|} new()
                                         {
                                         }

                                         delegate void D<T>()
                                             where T : class
                                                       {|RH5130:,|} IDisposable;
                                         """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
        await Verify(otherDeclarations);
        await Verify(NormalizeToCarriageReturnLineFeed(otherDeclarations));
    }

    /// <summary>
    /// Verifies the specification example: a comma on the line on which the constraint in front of it ends is not reported,
    /// nor is a comma inside a constraint
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-001")]
    public async Task CommaOnTheLineOfItsConstraintIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class,
                                                  new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T : IEquatable<
                                                      T>, new()
                                    {
                                    }

                                    void M4<T>()
                                        where T : IEquatable<(int
                                                              , string)>
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that only the comma that starts a line is reported, as the first, the middle, and the last one of a clause
    /// with four constraints
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-001")]
    [Requirement("RH5130-003")]
    [Requirement("RH5130-004")]
    [DataRow("where T : class\n            {|RH5130:,|} IDisposable,\n            ICloneable,\n            new()", "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()", DisplayName = "First comma")]
    [DataRow("where T : class,\n            IDisposable\n            {|RH5130:,|} ICloneable,\n            new()", "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()", DisplayName = "Middle comma")]
    [DataRow("where T : class,\n            IDisposable,\n            ICloneable\n            {|RH5130:,|} new()", "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()", DisplayName = "Last comma")]
    [DataRow("where T : class,\n            IDisposable\n            {|RH5130:,|}\n            ICloneable,\n            new()", "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()", DisplayName = "Comma on a line of its own")]
    [DataRow("where T : class\n\n            {|RH5130:,|} IDisposable, ICloneable, new()", "where T : class,\n                  IDisposable,\n                  ICloneable,\n                  new()", DisplayName = "Behind a blank line")]
    public async Task CommaAtEveryPositionIsReportedAndFixed(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comma is reported behind every kind of constraint and moves to its end, while the constraint keeps
    /// its code
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-001")]
    [Requirement("RH5130-004")]
    [DataRow("where T : class?\n            {|RH5130:,|} new()", "where T : class?,\n                  new()", DisplayName = "Nullable class")]
    [DataRow("where T : notnull\n            {|RH5130:,|} IDisposable", "where T : notnull,\n                  IDisposable", DisplayName = "Not null")]
    [DataRow("where T : unmanaged\n            {|RH5130:,|} IDisposable", "where T : unmanaged,\n                  IDisposable", DisplayName = "Unmanaged")]
    [DataRow("where T : new()\n            {|RH5130:,|} allows ref struct", "where T : new(),\n                  allows ref struct", DisplayName = "Constructor and allows clause")]
    [DataRow("where T : IDictionary<int, List< string >>\n            {|RH5130:,|} new()", "where T : IDictionary<int, List< string >>,\n                  new()", DisplayName = "Nested type arguments")]
    [DataRow("where T : global::System.IEquatable<(int A, string B)>\n            {|RH5130:,|} new()", "where T : global::System.IEquatable<(int A, string B)>,\n                  new()", DisplayName = "Tuple and qualified name")]
    public async Task CommaBehindEveryKindOfConstraintIsReportedAndMoved(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: a comma on a later line is reported behind a comment, a directive, and a
    /// conditional directive, and no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-002")]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-010")]
    public async Task CommentOrDirectiveInFrontOfTheCommaIsReportedWithoutFix()
    {
        const string testCode = """
                                #define X
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class // c
                                                  {|RH5130:,|} new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class
                                                  /* c */ {|RH5130:,|} new()
                                    {
                                    }

                                    void M3<T>()
                                        where T : class
                                #pragma warning disable CS0168
                                                  {|RH5130:,|} new()
                                    {
                                    }

                                    void M4<T>(T value)
                                        where T : notnull
                                #if X
                                                  {|RH5130:,|} allows ref struct
                                #endif
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that a comma that the build being analyzed does not compile is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task CommaInDisabledTextIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : notnull
                                #if X
                                                  , allows ref struct
                                #endif
                                    {
                                    }
                                }
                                """;
        const string reportedCode = """
                                    using System;

                                    class C
                                    {
                                        void M1<T>()
                                            where T : notnull
                                    #if X
                                                      {|RH5130:,|} allows ref struct
                                    #endif
                                        {
                                        }
                                    }
                                    """;

        await VerifyWithPreprocessorSymbols(testCode);
        await VerifyWithPreprocessorSymbols(reportedCode, "X");
    }

    /// <summary>
    /// Verifies the specification example: a comma behind a comment on the line of its constraint and a clause written once
    /// in each branch are not reported, whether or not the build defines the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-002")]
    [Requirement("SHARED-COMMENT-012")]
    [Requirement("SHARED-DIAG-008")]
    public async Task CommaOnTheLineOnWhichACommentStartsIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class /* c */, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class /* c
                                                  d */, new()
                                    {
                                    }

                                    void M3<T>(T value)
                                #if X
                                        where T : notnull, allows ref struct
                                #else
                                        where T : notnull
                                #endif
                                    {
                                    }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testCode);
        await VerifyWithPreprocessorSymbols(testCode, "X");
        await VerifyWithPreprocessorSymbols(NormalizeToCarriageReturnLineFeed(testCode), "X");
    }

    /// <summary>
    /// Verifies that a line break that ends a comment or stands outside its text puts the comma on a later line, in every
    /// documentation mode, and that no fix is offered
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-002")]
    [Requirement("RH5130-004")]
    [Requirement("SHARED-BLANK-008")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("where T : class /// c\n            {|RH5130:,|} IDisposable,\n            new()", DisplayName = "Single-line documentation comment")]
    [DataRow("where T : class /** c */\n            {|RH5130:,|} IDisposable,\n            new()", DisplayName = "Delimited documentation comment")]
    [DataRow("where T : class\n            /* c\n            d */ {|RH5130:,|} IDisposable,\n            new()", DisplayName = "Comment that spans lines on a later line")]
    [DataRow("where T : class /* c\n            d */\n            {|RH5130:,|} IDisposable,\n            new()", DisplayName = "Line break behind a comment that spans lines")]
    public async Task CommentInFrontOfTheCommaIsReportedWithoutFixInEveryDocumentationMode(string clause)
    {
        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies that a comma belongs to the line on which a delimited comment in front of it starts, in every documentation
    /// mode
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-002")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("where T : class /* c\n            d */, IDisposable, new()", DisplayName = "Block comment")]
    [DataRow("where T : class /** c\n            d */, IDisposable, new()", DisplayName = "Delimited documentation comment")]
    [DataRow("where T : class /* a\n            b */ /* c\n            d */, new()", DisplayName = "Two comments")]
    public async Task CommaBehindACommentThatSpansLinesIsNotReportedInEveryDocumentationMode(string clause)
    {
        await VerifyInEveryDocumentationMode(ConstraintClauseSources.CreateClauseSource(clause));
    }

    /// <summary>
    /// Verifies the specification example: one application moves every comma of a clause to the end of its constraint,
    /// gives each constraint a line of its own, and keeps the code of each constraint
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixLaysOutTheClause()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : IEquatable< int >
                                                  {|RH5130:,|} new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class
                                                  {|RH5130:,|} IDisposable, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            class
                                            {|RH5130:,|}
                                            IDisposable
                                            {|RH5130:,|}new()
                                    {
                                    }

                                    void M4<T>()
                                        where T : class
                                                  {|RH5130:,|}
                                                  // c
                                                  new()
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M1<T>()
                                          where T : IEquatable< int >,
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
                                          where T : class,

                                                    // c
                                                    new()
                                      {
                                      }
                                  }
                                  """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 4);
        }
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the reported comma, on its line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindTheReportedCommaWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class
                                                  {|RH5130:,|} // c
                                                  new()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix joins the line breaks in front of the first constraint and aligns the constraints to a first
    /// constraint, a colon, or a type parameter that a comment keeps on a line of its own
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-004")]
    [Requirement("RH5129-005")]
    [Requirement("FMT-INDENT-032")]
    [DataRow("where\n            T\n            :\n            class\n            {|RH5130:,|} new()", "where T : class,\n                  new()", DisplayName = "Line breaks without a comment")]
    [DataRow("where T : // c\n            class\n            {|RH5130:,|} new()", "where T : // c\n                  class,\n                  new()", DisplayName = "First constraint behind a comment")]
    [DataRow("where T // c\n            : class\n            {|RH5130:,|} new()", "where T // c\n            : class,\n              new()", DisplayName = "Colon behind a comment")]
    [DataRow("where // c\n            T : class\n            {|RH5130:,|} new()", "where // c\n            T : class,\n                new()", DisplayName = "Type parameter behind a comment")]
    public async Task FixJoinsOrKeepsTheGapsInFrontOfTheFirstConstraint(string clause, string fixedClause)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(ConstraintClauseSources.CreateClauseSource(clause),
                                             ConstraintClauseSources.CreateClauseSource(fixedClause),
                                             endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a constraint that spans lines keeps its code and moves as one piece, in front of the reported comma
    /// and behind it, and that a line break formatting joins inside a constraint goes
    /// </summary>
    /// <param name="clause">The constraint clause, with markup</param>
    /// <param name="fixedClause">The constraint clause after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("where T : IEquatable<(int, // c\n                              List< string >)>\n                  {|RH5130:,|} new()", "where T : IEquatable<(int, // c\n                              List< string >)>,\n                  new()", DisplayName = "In front of the comma")]
    [DataRow("where T : class\n                  {|RH5130:,|} IEquatable<(int,\n                                // c\n                                List< string >)>", "where T : class,\n                  IEquatable<(int,\n                              // c\n                              List< string >)>", DisplayName = "Behind the comma")]
    [DataRow("where T : IEquatable<\n                      T>\n                  {|RH5130:,|} new()", "where T : IEquatable<T>,\n                  new()", DisplayName = "Joined line break")]
    public async Task FixMovesAConstraintThatSpansLinesAsOnePiece(string clause, string fixedClause)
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
    [Requirement("RH5130-003")]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task TwoClausesOnOneLineAreLaidOutOnTheirOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T, U>()
                                        where T : class
                                            {|RH5130:,|} new() where U : class
                                            {|RH5130:,|} IDisposable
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
    [Requirement("RH5130-004")]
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
    [Requirement("RH5130-004")]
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
    [Requirement("RH5130-004")]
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
    [Requirement("RH5130-004")]
    [Requirement("RH5129-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task CodeBehindTheClauseKeepsItsPlace()
    {
        const string testCode = """
                                using System;

                                abstract class C
                                {
                                    void M1<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable,
                                            new() { }

                                    int M2<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable,
                                            new() => 1;

                                    public abstract void M3<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable,
                                            new();

                                    void M4<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable,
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
    /// Verifies that a comment in front of the keyword withholds the fix when the fix changes their line, and so does a
    /// comment behind the constraint that follows the reported comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnAChangedLineAroundTheClauseWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>() /* d */ where T : class
                                            {|RH5130:,|} IDisposable, new()
                                    {
                                    }
                                }
                                """;
        const string otherClause = """
                                   using System;

                                   class C
                                   {
                                       void M1<T>()
                                           where T : class
                                               {|RH5130:,|} new() // e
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
    [Requirement("RH5130-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-015")]
    public async Task ReportedTabInTheFileWithholdsTheFix()
    {
        var testCode = ConstraintClauseSources.CreateClauseSource("where T : class\n            {|RH5130:,|} IDisposable, new()")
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
    [Requirement("RH5130-001")]
    [Requirement("RH5130-004")]
    public async Task FixLaysOutTheClauseOfEveryDeclaration()
    {
        const string clause = "where T : IDisposable\n    {|RH5130:,|} ICloneable";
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
    [Requirement("RH5130-004")]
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
                                                class
                                                {|RH5130:,|} IDisposable, new()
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
        await VerifyIsCleanAsync<RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer>(resultCode);
    }

    /// <summary>
    /// Verifies that Fix All and the single fixes correct the clauses whose fix is offered and leave the ones between them
    /// whose comment withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5130-004")]
    [Requirement("RH5129-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesTheClausesWhoseFixIsWithheld()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M1<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable, new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class // c
                                            {|RH5130:,|} new()
                                    {
                                    }

                                    void M3<T>()
                                        where T : class
                                            {|RH5130:,|} new() // e
                                    {
                                    }

                                    void M4<T>()
                                        where T : class
                                            {|RH5130:,|} IDisposable, new()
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
                                          where T : class // c
                                              {|RH5130:,|} new()
                                      {
                                      }

                                      void M3<T>()
                                          where T : class
                                              {|RH5130:,|} new() // e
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
    [Requirement("RH5130-005")]
    [Requirement("SHARED-JOIN-002")]
    public async Task FileWithASyntaxErrorIsNotReported()
    {
        const string withError = """
                                 using System;

                                 class C
                                 {
                                     int _broken = ;

                                     void M1<T>()
                                         where T : class
                                                   , new()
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
                                            where T : class
                                                      {|RH5130:,|} new()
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
                                        where T : class
                                            {|#0:,|} new()
                                    {
                                    }

                                    void M2<T>()
                                        where T : class
                                            {|#1:,|} IDisposable, new()
                                    {
                                    }

                                    void M3<T>()
                                        where T :
                                            class
                                            {|#2:,|} IDisposable,
                                            new()
                                    {
                                    }

                                    void M4<T>()
                                        where T :
                                            class
                                    {
                                    }

                                    void M5<T>()
                                        where T : class, IDisposable,
                                            new()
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
                                         where T : class, IDisposable,
                                             new()
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}