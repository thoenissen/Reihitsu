using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Playground.Test;

/// <summary>
/// The <c>reihitsu.json</c> that <see cref="ComplexityReference"/> gives the RH2009 analyzer
/// </summary>
internal sealed class ComplexityConfigurationText : AdditionalText
{
    #region Fields

    /// <summary>
    /// The content of the file
    /// </summary>
    private readonly string _content;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="content">The content of the file</param>
    internal ComplexityConfigurationText(string content)
    {
        _content = content;
    }

    #endregion // Constructor

    #region AdditionalText

    /// <inheritdoc/>
    public override string Path => "reihitsu.json";

    /// <inheritdoc/>
    public override SourceText GetText(CancellationToken cancellationToken = default)
    {
        return SourceText.From(_content);
    }

    #endregion // AdditionalText
}