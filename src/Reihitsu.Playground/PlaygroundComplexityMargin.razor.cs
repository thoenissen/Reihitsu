using System.Collections.Generic;

using Microsoft.AspNetCore.Components;

namespace Reihitsu.Playground;

/// <summary>
/// The margin left of the output that shows the complexity notes, one row for each line of the code up to the last one that
/// has a note (PLAY-017). The notes of a line are a focus stop, because only the browser knows which of them the margin cuts
/// off, and a cut one must be reachable by the keyboard and by a tap
/// </summary>
public partial class PlaygroundComplexityMargin
{
    #region Fields

    /// <summary>
    /// The rows the margin showed when it was rendered last
    /// </summary>
    private IReadOnlyList<IReadOnlyList<PlaygroundComplexityNote>> _renderedRows;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The notes of each line
    /// </summary>
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<IReadOnlyList<PlaygroundComplexityNote>> Rows { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets the classes of the element of a note
    /// </summary>
    /// <param name="note">The note</param>
    /// <returns>The classes</returns>
    private static string GetClass(PlaygroundComplexityNote note)
    {
        return note.IsReported ? "playground-note playground-note-reported" : "playground-note";
    }

    #endregion // Methods

    #region ComponentBase

    /// <inheritdoc/>
    protected override bool ShouldRender()
    {
        // The page renders at every change of the input, which never changes the notes
        if (ReferenceEquals(Rows, _renderedRows))
        {
            return false;
        }

        _renderedRows = Rows;

        return true;
    }

    /// <inheritdoc/>
    protected override void OnAfterRender(bool firstRender)
    {
        _renderedRows = Rows;
    }

    #endregion // ComponentBase
}