using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the <c>=</c> of a using alias (FMT-BREAK-016): the <c>=</c> and the start of its target join the line
/// of the alias name, also with <c>global</c>, inside a namespace, and for every kind of target, while a comment, a directive, or
/// disabled text in front of the <c>=</c> keeps it on a continuation line, each under LF and CRLF line endings and on a second
/// pass
/// </summary>
[TestClass]
public class UsingAliasEqualsJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>=</c> of a using alias, and a target written below it, join the alias name's
    /// line, also with <c>global</c> and inside a namespace, while the directives are ordered and grouped, and a comment in front
    /// of the <c>=</c> keeps it on a continuation line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void SpecExampleEqualsOfAUsingAliasJoinsTheAliasName()
    {
        const string input = """
                             global using Number
                                 = System.Int32;
                             using Alias
                                 = System.String;
                             using Other =
                                 System.Text.StringBuilder;
                             using Kept // c
                                 = System.Uri;

                             namespace N
                             {
                                 using Inner
                                     = System.Int64;
                             }
                             """;
        const string expected = """
                                global using Number = System.Int32;

                                using Alias = System.String;
                                using Kept // c
                                    = System.Uri;
                                using Other = System.Text.StringBuilder;

                                namespace N
                                {
                                    using Inner = System.Int64;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change document's example: the <c>=</c> below the alias name, the target below the <c>=</c>, and the
    /// <c>=</c> of an alias inside a namespace each join the alias name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void ChangeExampleEqualsAndTargetJoinTheAliasName()
    {
        const string input = """
                             using Alias
                                 = System.String;
                             using Other =
                                 System.Text.StringBuilder;

                             namespace N
                             {
                                 using Inner
                                     = System.Int32;
                             }
                             """;
        const string expected = """
                                using Alias = System.String;
                                using Other = System.Text.StringBuilder;

                                namespace N
                                {
                                    using Inner = System.Int32;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies every gap one at a time: the gap in front of the <c>=</c>, the gap behind it, both, and a blank line in front of the <c>=</c>
    /// </summary>
    /// <param name="directive">The directive with the wrapped <c>=</c></param>
    /// <param name="joined">The formatted directive</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [DataRow("using Alias\n    = System.String;", "using Alias = System.String;", DisplayName = "Equals below the name")]
    [DataRow("using Alias =\n    System.String;", "using Alias = System.String;", DisplayName = "Target below the equals")]
    [DataRow("using Alias\n    =\n    System.String;", "using Alias = System.String;", DisplayName = "Both gaps")]
    [DataRow("using Alias\n\n    = System.String;", "using Alias = System.String;", DisplayName = "Blank line in front of the equals")]
    public void EqualsOfAnAliasIsJoinedInEveryGap(string directive, string joined)
    {
        AssertRuleResult(directive, joined);
    }

    /// <summary>
    /// Verifies every form of an alias: a <c>global</c> alias, an <c>unsafe</c> alias of a pointer, and the targets of every kind — a
    /// predefined type through <c>global::</c>, an array, a nullable type, a generic type, and a tuple
    /// </summary>
    /// <param name="directive">The directive with the wrapped <c>=</c></param>
    /// <param name="joined">The formatted directive</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [DataRow("global using Alias\n    = System.String;", "global using Alias = System.String;", DisplayName = "Global alias")]
    [DataRow("using unsafe Ptr\n    = int*;", "using unsafe Ptr = int*;", DisplayName = "Unsafe alias of a pointer")]
    [DataRow("using G\n    = global::System.Int32;", "using G = global::System.Int32;", DisplayName = "Target through global")]
    [DataRow("using Arr\n    = int[];", "using Arr = int[];", DisplayName = "Array")]
    [DataRow("using Nullable\n    = int?;", "using Nullable = int?;", DisplayName = "Nullable type")]
    [DataRow("using D\n    = System.Collections.Generic.Dictionary<int,\n        string>;", "using D = System.Collections.Generic.Dictionary<int, string>;", DisplayName = "Generic type over several lines")]
    [DataRow("using P\n    = (int X, int Y);", "using P = (int X, int Y);", DisplayName = "Tuple")]
    public void EqualsOfEveryFormOfAliasJoinsTheAliasName(string directive, string joined)
    {
        AssertRuleResult(directive, joined);
    }

    /// <summary>
    /// Verifies the <c>=</c> of an alias inside a file-scoped namespace and inside a nested namespace block
    /// </summary>
    /// <param name="input">The source text with the wrapped <c>=</c></param>
    /// <param name="joined">The formatted source text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [DataRow("namespace F;\n\nusing Inner\n    = System.Int64;", "namespace F;\n\nusing Inner = System.Int64;", DisplayName = "File-scoped namespace")]
    [DataRow("namespace A\n{\n    namespace B\n    {\n        using Inner =\n            System.Int64;\n    }\n}", "namespace A\n{\n    namespace B\n    {\n        using Inner = System.Int64;\n    }\n}", DisplayName = "Nested namespace block")]
    public void EqualsOfAnAliasInsideANamespaceJoinsTheAliasName(string input, string joined)
    {
        AssertRuleResult(input, joined);
    }

    /// <summary>
    /// Verifies the other side of the gap in front of the <c>=</c>: a comment, a directive, or disabled text there keeps the
    /// <c>=</c> on a line of its own, a continuation line, and the input is formatted; a comment on a line of its own gets the
    /// blank line above it, and a comment on one line with the tokens around it keeps the directive on one line
    /// </summary>
    /// <param name="directive">The directive with the trivia in front of the <c>=</c></param>
    /// <param name="formatted">The formatted directive</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [Requirement("FMT-INDENT-034")]
    [DataRow("using K // c\n    = System.Version;", "using K // c\n    = System.Version;", DisplayName = "Line comment at the end of the name's line")]
    [DataRow("using Q /* c */\n    = System.TimeSpan;", "using Q /* c */\n    = System.TimeSpan;", DisplayName = "Block comment at the end of the name's line")]
    [DataRow("using W\n    // c\n    = System.Guid;", "using W\n\n    // c\n    = System.Guid;", DisplayName = "Comment on a line of its own")]
    [DataRow("using P\n#pragma warning disable CS0105\n    = System.Int64;", "using P\n#pragma warning disable CS0105\n    = System.Int64;", DisplayName = "Pragma directive")]
    [DataRow("using Z\n#if false\n    junk\n#endif\n    = System.Int16;", "using Z\n#if false\n    junk\n#endif\n    = System.Int16;", DisplayName = "Fully inactive group with disabled text")]
    [DataRow("using A /* c */ = System.String;", "using A /* c */ = System.String;", DisplayName = "Block comment on one line")]
    public void TriviaInFrontOfTheEqualsKeepsItOnAContinuationLine(string directive, string formatted)
    {
        AssertRuleResult(directive, formatted);
    }

    #endregion // Methods
}