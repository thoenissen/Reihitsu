using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Reihitsu.Playground;

/// <summary>
/// The margin left of the output that shows the complexity notes, one row for each line of the code up to the last one that
/// has a note (PLAY-017). Its current line of notes is its one tab stop; the arrow keys move the focus to another line, and a
/// line that is tapped takes it. The page creates a new margin for new notes, which starts at their first line
/// </summary>
public partial class PlaygroundComplexityMargin
{
    #region Fields

    /// <summary>
    /// The element of each line of notes, by the index of its row
    /// </summary>
    private readonly Dictionary<int, ElementReference> _lines = [];

    /// <summary>
    /// The index of the row whose line of notes is the current one
    /// </summary>
    private int _currentRow;

    /// <summary>
    /// The current row when the margin was rendered last
    /// </summary>
    private int _renderedRow;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The notes of each line; at least one line has a note. They stay the same as long as the margin lives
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

    /// <summary>
    /// Makes the next or the previous line of notes the current one at an arrow key, and moves the focus to it, which scrolls
    /// it into view. The script of the page keeps the browser from scrolling at these keys as well
    /// </summary>
    /// <param name="args">The pressed key</param>
    /// <returns>A task that completes when the focus is moved</returns>
    private async Task MoveCurrentRowAsync(KeyboardEventArgs args)
    {
        var step = args.Key switch
                   {
                       "ArrowDown" => 1,
                       "ArrowUp" => -1,
                       _ => 0
                   };

        if (step == 0)
        {
            return;
        }

        var row = _currentRow + step;

        while (row >= 0
               && row < Rows.Count
               && Rows[row].Count == 0)
        {
            row += step;
        }

        if (row >= 0
            && row < Rows.Count)
        {
            _currentRow = row;

            await _lines[row].FocusAsync();
        }
    }

    #endregion // Methods

    #region ComponentBase

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        _currentRow = Rows.Index().First(row => row.Item.Count > 0).Index;
    }

    /// <inheritdoc/>
    protected override bool ShouldRender()
    {
        // The page renders at every change of the input, which changes neither the notes nor the current line
        return _currentRow != _renderedRow;
    }

    /// <inheritdoc/>
    protected override void OnAfterRender(bool firstRender)
    {
        _renderedRow = _currentRow;
    }

    #endregion // ComponentBase
}