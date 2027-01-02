using System.Collections.Generic;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// The heads of a property or an indexer that RH5401, RH5408, and RH5419 judge alike (SHARED-JOIN-003). Each head is written from
/// its first modifier, or its type, through the name, for which <c>N</c> stands at its end
/// </summary>
internal static class WrappedHeadRows
{
    #region Methods

    /// <summary>
    /// Writes the name of a member into a head
    /// </summary>
    /// <param name="head">The head, with <c>N</c> at its end</param>
    /// <param name="name">The name of the member</param>
    /// <returns>The head with the name</returns>
    public static string WithName(string head, string name)
    {
        return $"{head[..^1]}{name}";
    }

    /// <summary>
    /// Gets heads with a line break in every kind of gap, each with the head the formatter gives
    /// </summary>
    /// <returns>The rows</returns>
    public static IEnumerable<TestDataRow<(string Head, string JoinedHead)>> JoinedHeads()
    {
        yield return CreateRow(("public\n        int N", "public int N"), "Behind the modifier");
        yield return CreateRow(("public\n        virtual int N", "public virtual int N"), "Between two modifiers");
        yield return CreateRow(("int\n        N", "int N"), "Between the type and the name");
        yield return CreateRow(("int\n\n        N", "int N"), "Blank line between the type and the name");
        yield return CreateRow(("public\n        virtual\n        int\n        N", "public virtual int N"), "Several line breaks");
        yield return CreateRow(("int\n        I<int>.N", "int I<int>.N"), "In front of an explicit interface specifier");
        yield return CreateRow(("int I<int>\n        .N", "int I<int>.N"), "In front of the dot of an explicit interface specifier");
        yield return CreateRow(("int I<int>.\n        N", "int I<int>.N"), "Behind the dot of an explicit interface specifier");
        yield return CreateRow(("int I<int\n        >.N", "int I<int>.N"), "Inside the type arguments of an explicit interface specifier");
        yield return CreateRow(("System\n        .Int32 N", "System.Int32 N"), "Inside a qualified name");
        yield return CreateRow(("List\n        <int> N", "List<int> N"), "In front of a type argument list");
        yield return CreateRow(("List<int\n        > N", "List<int> N"), "In front of the end of a type argument list");
        yield return CreateRow(("Dictionary<int,\n               int> N", "Dictionary<int, int> N"), "Between two type arguments");
        yield return CreateRow(("int\n        ? N", "int? N"), "In front of the question mark of a nullable type");
        yield return CreateRow(("int\n        * N", "int* N"), "In front of the asterisk of a pointer type");
        yield return CreateRow(("int\n        [] N", "int[] N"), "In front of the brackets of an array type");
        yield return CreateRow(("int[\n        ] N", "int[] N"), "Between the brackets of an array type");
        yield return CreateRow(("int[\n        ,\n        ] N", "int[,] N"), "On either side of the comma of a rank specifier");
        yield return CreateRow(("(\n        int X, int Y) N", "(int X, int Y) N"), "Behind the opening parenthesis of a tuple type");
        yield return CreateRow(("(int\n        X, int Y) N", "(int X, int Y) N"), "Between the type and the name of a tuple element");
        yield return CreateRow(("(int X\n        , int Y) N", "(int X, int Y) N"), "In front of the comma of a tuple type");
        yield return CreateRow(("(int X,\n     int Y) N", "(int X, int Y) N"), "Behind the comma of a tuple type");
        yield return CreateRow(("(int X, int Y\n        ) N", "(int X, int Y) N"), "In front of the closing parenthesis of a tuple type");
        yield return CreateRow(("(int X, (int,\n             int) Y) N", "(int X, (int, int) Y) N"), "Inside a nested tuple type");
        yield return CreateRow(("delegate\n        *<int, void> N", "delegate*<int, void> N"), "In front of the asterisk of a function-pointer type");
        yield return CreateRow(("delegate*\n        <int, void> N", "delegate*<int, void> N"),
                               "In front of the parameter list of a function-pointer type");
        yield return CreateRow(("delegate*<int,\n              void> N", "delegate*<int, void> N"),
                               "Inside the parameter list of a function-pointer type");
        yield return CreateRow(("delegate* unmanaged\n        [Cdecl, SuppressGCTransition]<int, void> N", "delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> N"),
                               "In front of the calling conventions");
        yield return CreateRow(("delegate* unmanaged[Cdecl,\n                        SuppressGCTransition]<int, void> N", "delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> N"),
                               "Between two calling conventions");
        yield return CreateRow(("Func<int[\n         ],\n         string> N", "Func<int[], string> N"), "Inside and behind a type argument");
    }

    /// <summary>
    /// Gets wrapped heads whose line break stands next to a comment, a directive, or disabled text
    /// </summary>
    /// <returns>The rows</returns>
    public static IEnumerable<TestDataRow<string>> HeadsWithTriviaAtTheLineBreak()
    {
        yield return CreateRow("int // c\n        N", "Line comment behind the type");
        yield return CreateRow("int /* c */\n        N", "Block comment behind the type");
        yield return CreateRow("int\n        /* c */ N", "Block comment in front of the name");
        yield return CreateRow("int\n        // c\n        N", "Comment on its own line");
        yield return CreateRow("int /* a\n        b */ N", "Block comment that spans the line break");
        yield return CreateRow("int /** c */\n        N", "Documentation comment behind the type");
        yield return CreateRow("int\n#pragma warning disable CS0618\n        N", "Pragma directive");
        yield return CreateRow("int\n#if X\n#endif\n        N", "Conditional directives");
        yield return CreateRow("int\n#if X\n        ?\n#endif\n        N", "Disabled text");
        yield return CreateRow("public // c\n        int N", "Comment behind the modifier");
        yield return CreateRow("int I<int>. // c\n        N", "Comment behind the dot of an explicit interface specifier");
        yield return CreateRow("(int X, // c\n     int Y) N", "Comment inside a tuple type");
        yield return CreateRow("int[ // c\n        ] N", "Comment between the brackets of an array type");
        yield return CreateRow("delegate* // c\n        <int, void> N", "Comment inside a function-pointer type");
        yield return CreateRow("List<int // c\n        > N", "Comment inside a type argument list");
        yield return CreateRow("int // c\n        [\n        ] N", "Comment in front of another line break");
    }

    /// <summary>
    /// Gets heads on one line that hold a comment
    /// </summary>
    /// <returns>The rows</returns>
    public static IEnumerable<TestDataRow<string>> HeadsWithACommentOnOneLine()
    {
        yield return CreateRow("int /* c */ N", "Comment between the type and the name");
        yield return CreateRow("public /* c */ int N", "Comment behind the modifier");
        yield return CreateRow("(int /* c */ X, int Y) N", "Comment inside a tuple type");
    }

    /// <summary>
    /// Gets heads on one line behind attribute lists, comments, and directives that are not part of the head
    /// </summary>
    /// <returns>The rows</returns>
    public static IEnumerable<TestDataRow<string>> HeadsBehindOtherLineBreaks()
    {
        yield return CreateRow("[Obsolete]\n    int N", "Attribute list on its own line");
        yield return CreateRow("[Obsolete] // c\n    int N", "Comment behind the attribute list");
        yield return CreateRow("[Obsolete]\n\n    // c\n    int N", "Comment on its own line behind the attribute list");
        yield return CreateRow("[Obsolete,\n     CLSCompliant(false)]\n    int N", "Attribute list over several lines");
        yield return CreateRow("[Obsolete]\n#if X\n    public\n#endif\n    int N", "Conditional modifier in front of the head");
        yield return CreateRow("[Obsolete]\n#pragma warning disable CS0618\n    public int N", "Pragma directive in front of the first modifier");
    }

    /// <summary>
    /// Creates a row with a display name
    /// </summary>
    /// <typeparam name="T">The type of the row's value</typeparam>
    /// <param name="value">The value</param>
    /// <param name="displayName">The display name</param>
    /// <returns>The row</returns>
    private static TestDataRow<T> CreateRow<T>(T value, string displayName)
    {
        return new TestDataRow<T>(value)
               {
                   DisplayName = displayName
               };
    }

    #endregion // Methods
}