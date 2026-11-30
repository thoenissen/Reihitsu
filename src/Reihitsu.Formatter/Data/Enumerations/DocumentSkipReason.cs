namespace Reihitsu.Formatter.Data.Enumerations;

/// <summary>
/// The reason whole-document formatting leaves a document unchanged before its phases run. When more than one applies, the
/// first in this order is the reason: a syntax error (FMT-PIPE-005), a generated marker in the file header (FMT-PIPE-006),
/// and a hiding carrier (FMT-PIPE-033). The unsupported-shape precheck is not a reason; it runs inside the pipeline only for a
/// document without one, and the formatting result reports it (FMT-UNSUP-001)
/// </summary>
public enum DocumentSkipReason
{
    /// <summary>
    /// No reason: whole-document formatting runs its phases on the document
    /// </summary>
    None = 0,

    /// <summary>
    /// The document has an error-level syntax diagnostic (FMT-PIPE-005)
    /// </summary>
    SyntaxErrors = 1,

    /// <summary>
    /// The document's file header marks it as generated (FMT-PIPE-006)
    /// </summary>
    Generated = 2,

    /// <summary>
    /// The document holds a hiding carrier: code that another build configuration hides (FMT-PIPE-033)
    /// </summary>
    HiddenCode = 3
}