using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Reihitsu.Playground.Test;

/// <summary>
/// A component that defers the work of each <c>input</c> event behind <see cref="Task.Yield"/>, the way a page defers work
/// to the renderer's dispatcher, so the tests of <see cref="PlaygroundMarkup.InputBurst{TComponent}"/> and
/// <see cref="PlaygroundMarkup.Settle{TComponent}"/> can see when each event reached it and when its deferred work ran. It
/// shows the same ids as the page: <c>#playground-input</c> and <c>#playground-output</c>
/// </summary>
internal sealed class DeferredInputProbe : ComponentBase
{
    #region Fields

    /// <summary>
    /// The text the text area holds
    /// </summary>
    private string _value = string.Empty;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The text of each event, in the order the events reached the component
    /// </summary>
    internal List<string> Received { get; } = [];

    /// <summary>
    /// The text the component held when the deferred work of each event ran, in the order it ran
    /// </summary>
    internal List<string> Processed { get; } = [];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Takes the text of an event at once, and records the text it holds once the deferred work runs
    /// </summary>
    /// <param name="arguments">The event's arguments</param>
    /// <returns>A task that completes when the deferred work has run</returns>
    private async Task OnInput(ChangeEventArgs arguments)
    {
        _value = (string)arguments.Value;

        Received.Add(_value);

        await Task.Yield();

        Processed.Add(_value);
    }

    #endregion // Methods

    #region ComponentBase

    /// <inheritdoc/>
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "textarea");
        builder.AddAttribute(1, "id", "playground-input");
        builder.AddAttribute(2, "value", _value);
        builder.AddAttribute(3, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, OnInput));
        builder.CloseElement();
        builder.OpenElement(4, "pre");
        builder.AddAttribute(5, "id", "playground-output");
        builder.AddContent(6, Processed.Count);
        builder.CloseElement();
    }

    #endregion // ComponentBase
}