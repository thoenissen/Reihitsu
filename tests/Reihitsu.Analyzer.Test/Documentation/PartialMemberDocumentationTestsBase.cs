namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Base class of the tests that verify the documentation of the parts of a partial member. It holds the texts that these tests
/// share for what stands between two documentation comments
/// </summary>
public abstract class PartialMemberDocumentationTestsBase : DocumentationRulesTestsBase
{
    #region Constants

    /// <summary>
    /// The included file of the tests with a separator between two documentation comments
    /// </summary>
    protected const string SeparatorDocumentation = """
                                                    <doc>
                                                        <members>
                                                            <member name="Full">
                                                                <summary>From the file</summary>
                                                                <typeparam name="T">Element</typeparam>
                                                                <param name="value">Value</param>
                                                                <returns>Result</returns>
                                                            </member>
                                                            <member name="Summary">
                                                                <summary>From the file</summary>
                                                            </member>
                                                            <member name="Inheritdoc">
                                                                <inheritdoc/>
                                                            </member>
                                                        </members>
                                                    </doc>
                                                    """;

    /// <summary>
    /// The line of a source that a test replaces with what stands between two documentation comments
    /// </summary>
    protected const string SeparatorPlaceholder = "// Separator";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// What makes the compiler ignore the documentation comments in front of it when another one follows
    /// </summary>
    protected static string[] Separators => [
                                                "// Note",
                                                "/* Note */",
                                                "#pragma warning disable CS1591",
                                                "#region Note\n#endregion // Note",
                                                "#if UNDEFINED\n#endif",
                                                "#if UNDEFINED\nint Removed;\n#endif"
                                            ];

    #endregion // Properties
}