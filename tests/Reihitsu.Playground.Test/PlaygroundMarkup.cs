using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using AngleSharp.Dom;

using Bunit;

using Microsoft.AspNetCore.Components;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Playground.Pages;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Reads the parts of the rendered <see cref="Home"/> page that the highlighting, the error list, and the error marks
/// show. The markup contract these tests rely on:
/// <list type="bullet">
/// <item>
/// <description>
/// The input is the text area <c>#playground-input</c>; the input's column holds exactly one subtree
/// hidden from assistive technology (<c>aria-hidden="true"</c>), the coloured copy, whose text content is the input's text.
/// </description>
/// </item>
/// <item><description>The output is the element <c>#playground-output</c>, whose text content is the output text.</description></item>
/// <item>
/// <description>
/// A coloured character is inside an element with one of the classes <c>hl-keyword</c>, <c>hl-identifier</c>,
/// <c>hl-string</c>, <c>hl-number</c>, <c>hl-comment</c>, <c>hl-directive</c>, or <c>hl-disabled</c>; the nearest such
/// element decides its category, and a character inside none has the normal text colour.
/// </description>
/// </item>
/// <item>
/// <description>
/// An error mark is an element with the class <c>playground-mark</c> inside the coloured copy; its text
/// is the marked text, and a mark one character wide behind a line's or the text's last character holds no text.
/// </description>
/// </item>
/// <item><description>The message box is <c>.playground-message</c>; each of its lines is one of its child elements.</description></item>
/// <item>
/// <description>
/// The "Format" button is the first <c>button</c> of the page. It stands directly below the editors, by itself or in a row
/// with the controls next to it, and the message box follows directly below the button or that row.
/// </description>
/// </item>
/// </list>
/// </summary>
internal static class PlaygroundMarkup
{
    #region Constants

    /// <summary>
    /// The category of a character inside no category element
    /// </summary>
    internal const string Normal = "normal";

    /// <summary>
    /// The class prefix of a category element
    /// </summary>
    private const string CategoryClassPrefix = "hl-";

    /// <summary>
    /// Selects the two columns of the page
    /// </summary>
    private const string ColumnSelector = ".playground-grid > .playground-column";

    /// <summary>
    /// The number of empty work items <see cref="Settle"/> queues on the renderer's dispatcher, one behind the other
    /// </summary>
    private const int SettleRounds = 8;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The categories PLAY-010 names, each the suffix of its class behind <see cref="CategoryClassPrefix"/>
    /// </summary>
    internal static readonly string[] Categories = ["keyword", "identifier", "string", "number", "comment", "directive", "disabled"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets the coloured copy of the input from a document that holds the page's markup
    /// </summary>
    /// <param name="root">The document</param>
    /// <returns>The coloured copy</returns>
    internal static IElement GetInputCopy(IParentNode root)
    {
        return FindInputCopy(root.QuerySelectorAll(ColumnSelector).ToList());
    }

    /// <summary>
    /// Gets the coloured copy of the input of a rendered page
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <returns>The coloured copy</returns>
    internal static IElement GetInputCopy(IRenderedComponent<Home> page)
    {
        return FindInputCopy(page.FindAll(ColumnSelector).ToList());
    }

    /// <summary>
    /// Gets the output element of a rendered page
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <returns>The output element</returns>
    internal static IElement GetOutput(IRenderedComponent<Home> page)
    {
        return page.Find("#playground-output");
    }

    /// <summary>
    /// Gets the output text of a rendered page
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <returns>The output text</returns>
    internal static string GetOutputText(IRenderedComponent<Home> page)
    {
        return GetOutput(page).TextContent;
    }

    /// <summary>
    /// Gets the category of every character of an element's text content, in order
    /// </summary>
    /// <param name="root">The element that shows highlighted text</param>
    /// <returns>One category per character of <paramref name="root"/>'s text content</returns>
    internal static List<string> GetCharacterCategories(IElement root)
    {
        var categories = new List<string>();

        foreach (var text in root.GetDescendants().OfType<IText>())
        {
            var category = GetCategory(text, root);

            categories.AddRange(Enumerable.Repeat(category, text.Data.Length));
        }

        return categories;
    }

    /// <summary>
    /// Gets the highlighted segments of an element's text: each maximal run of non-whitespace characters of one category,
    /// as <c>"&lt;category&gt; &lt;text&gt;"</c>. Whitespace ends a segment and is not reported
    /// </summary>
    /// <param name="root">The element that shows highlighted text</param>
    /// <returns>The segments in text order</returns>
    internal static List<string> GetSegments(IElement root)
    {
        var text = root.TextContent;
        var categories = GetCharacterCategories(root);
        var segments = new List<string>();
        var current = new StringBuilder();
        string currentCategory = null;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];

            if (char.IsWhiteSpace(character) || categories[index] != currentCategory)
            {
                if (current.Length > 0)
                {
                    segments.Add($"{currentCategory} {current}");
                    current.Clear();
                }

                currentCategory = char.IsWhiteSpace(character) ? null : categories[index];
            }

            if (char.IsWhiteSpace(character) == false)
            {
                current.Append(character);
            }
        }

        if (current.Length > 0)
        {
            segments.Add($"{currentCategory} {current}");
        }

        return segments;
    }

    /// <summary>
    /// Gets the categories of the characters of one occurrence of a text inside an element's text content
    /// </summary>
    /// <param name="root">The element that shows highlighted text</param>
    /// <param name="offset">Offset of the first character in <paramref name="root"/>'s text content</param>
    /// <param name="length">Number of characters</param>
    /// <returns>The distinct categories of the non-whitespace characters of the range</returns>
    internal static List<string> GetCategoriesOfRange(IElement root, int offset, int length)
    {
        var text = root.TextContent;
        var categories = GetCharacterCategories(root);

        return Enumerable.Range(offset, length)
                         .Where(index => char.IsWhiteSpace(text[index]) == false)
                         .Select(index => categories[index])
                         .Distinct()
                         .ToList();
    }

    /// <summary>
    /// Gets the error marks inside an element, each as <c>"&lt;offset&gt;:&lt;marked text&gt;"</c>, where the offset is the
    /// position of the mark in the element's text content
    /// </summary>
    /// <param name="root">The element that holds the marks</param>
    /// <returns>The marks in text order</returns>
    internal static List<string> GetMarks(IElement root)
    {
        var marks = new List<string>();
        var offset = 0;

        foreach (var node in root.GetDescendants())
        {
            if (node is IText text)
            {
                offset += text.Data.Length;
            }
            else if (node is IElement element && element.ClassList.Contains("playground-mark"))
            {
                marks.Add($"{offset}:{element.TextContent}");
            }
        }

        return marks;
    }

    /// <summary>
    /// Gets the lines of the message box
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <returns>The text of each line</returns>
    internal static List<string> GetMessageLines(IRenderedComponent<Home> page)
    {
        var box = page.Find(".playground-message");

        return box.Children.Select(line => line.TextContent.Trim()).ToList();
    }

    /// <summary>
    /// Gets the row of the "Format" button: the button itself, or the box around it that holds the controls next to it
    /// </summary>
    /// <param name="button">The button</param>
    /// <returns>The box that is a sibling of the editors</returns>
    internal static IElement GetFormatRow(IElement button)
    {
        var row = button;

        while (row.ParentElement != null
               && row.ParentElement.QuerySelector("#playground-input") == null)
        {
            row = row.ParentElement;
        }

        return row;
    }

    /// <summary>
    /// Asserts that a box stands directly below the "Format" button: it follows the button, or the row that holds the button
    /// and the controls next to it
    /// </summary>
    /// <param name="box">The box</param>
    internal static void AssertBelowFormatButton(IElement box)
    {
        var previous = box.PreviousElementSibling;

        Assert.IsTrue(previous != null
                      && (previous.TagName == "BUTTON" || previous.QuerySelector("button") != null)
                      && previous.QuerySelector("#playground-input") == null,
                      "The box must appear directly below the \"Format\" button.");
    }

    /// <summary>
    /// Gets the output pane: the box that shows the output and scrolls it up and down, the output itself or a box around it
    /// inside its column
    /// </summary>
    /// <param name="document">The styled document</param>
    /// <returns>The output pane</returns>
    internal static IElement GetOutputPane(IDocument document)
    {
        var pane = document.QuerySelector("#playground-output");

        while (PlaygroundStyles.GetComputed(document, pane, "overflow-y") is not ("auto" or "scroll"))
        {
            pane = pane.ParentElement;

            Assert.IsFalse(pane == null || pane.ClassList.Contains("playground-column"), "A box inside the output's column must scroll the output.");
        }

        return pane;
    }

    /// <summary>
    /// Checks whether an element is a stop in the keyboard's tab order: a control or an element with a <c>tabindex</c>, unless
    /// that is negative
    /// </summary>
    /// <param name="element">The element</param>
    /// <returns><see langword="true"/> when the element is a stop</returns>
    internal static bool IsTabStop(IElement element)
    {
        return int.TryParse(element.GetAttribute("tabindex"), out var index)
                   ? index >= 0
                   : element.Matches("a[href], button, input, textarea, select");
    }

    /// <summary>
    /// Gets the accessible name of an element from the attributes and labels a name is computed from: the text of the elements
    /// <c>aria-labelledby</c> names, else <c>aria-label</c>, else the text of a <c>label</c> whose <c>for</c> names the element
    /// when the element is labelable. The two ARIA attributes count only when the element's role may be named: ARIA 1.2
    /// prohibits naming the roles in <see cref="IsNamingProhibited"/>, and assistive technology may ignore such a name
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <param name="element">The element</param>
    /// <returns>The accessible name, or an empty string when it has none</returns>
    internal static string GetAccessibleName(IRenderedComponent<Home> page, IElement element)
    {
        if (IsNamingProhibited(element) == false)
        {
            var labelledBy = element.GetAttribute("aria-labelledby");

            if (string.IsNullOrWhiteSpace(labelledBy) == false)
            {
                return string.Join(" ",
                                   labelledBy.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                             .Select(id => NormalizeWhitespace(page.Find($"[id='{id}']").TextContent)));
            }

            var label = element.GetAttribute("aria-label");

            if (string.IsNullOrWhiteSpace(label) == false)
            {
                return NormalizeWhitespace(label);
            }
        }

        var labelable = element.LocalName is "button" or "input" or "meter" or "output" or "progress" or "select" or "textarea";

        if (labelable && string.IsNullOrEmpty(element.Id) == false)
        {
            var labels = page.FindAll($"label[for='{element.Id}']");

            return string.Join(" ", labels.Select(item => NormalizeWhitespace(item.TextContent)));
        }

        return string.Empty;
    }

    /// <summary>
    /// Collapses every run of whitespace to one space, so text split across markup lines compares as rendered
    /// </summary>
    /// <param name="text">The text to normalize</param>
    /// <returns>The normalized text</returns>
    internal static string NormalizeWhitespace(string text)
    {
        return Regex.Replace(text, @"\s+", " ", RegexOptions.None, Regex.InfiniteMatchTimeout).Trim();
    }

    /// <summary>
    /// Enters a text into the input and presses "Format", and waits until the page has finished the work both started
    /// </summary>
    /// <param name="page">The rendered page</param>
    /// <param name="input">The text to format</param>
    internal static void Format(IRenderedComponent<Home> page, string input)
    {
        Type(page, input);
        page.Find("button").Click();
        Settle(page);
    }

    /// <summary>
    /// Enters a text into the input as one <c>input</c> event, and waits until the page has finished the work the event
    /// started, also work the page deferred
    /// </summary>
    /// <typeparam name="TComponent">The type of the page</typeparam>
    /// <param name="page">The rendered page</param>
    /// <param name="text">The input's new text</param>
    internal static void Type<TComponent>(IRenderedComponent<TComponent> page, string text)
        where TComponent : IComponent
    {
        page.Find("#playground-input").Input(text);
        Settle(page);
    }

    /// <summary>
    /// Waits until the page has finished the work queued on its renderer's dispatcher: each round queues an empty work item
    /// behind everything queued before it and waits for it, so work a handler deferred to the dispatcher, and work that
    /// work queued in turn, has run
    /// </summary>
    /// <typeparam name="TComponent">The type of the page</typeparam>
    /// <param name="page">The rendered page</param>
    internal static void Settle<TComponent>(IRenderedComponent<TComponent> page)
        where TComponent : IComponent
    {
        for (var round = 0; round < SettleRounds; round++)
        {
            page.InvokeAsync(static () =>
                                    {
                                    })
                .GetAwaiter()
                .GetResult();
        }
    }

    /// <summary>
    /// Dispatches a burst of <c>input</c> events, one for each text, all inside one work item of the renderer's dispatcher,
    /// so every event of the burst reaches the page before any work a handler deferred to the dispatcher can run, as queued
    /// events reach the page in a browser while it is busy. After each event, the state of the page is read. The page is not
    /// settled afterwards
    /// </summary>
    /// <typeparam name="TComponent">The type of the page</typeparam>
    /// <param name="page">The rendered page</param>
    /// <param name="texts">The input's text after each event, in order</param>
    /// <param name="afterBurst">An action run in the same work item after the last event, such as pressing "Format"; or <see langword="null"/></param>
    /// <returns>For each event, the text area's <c>value</c>, the output's text, and the page's render count directly after it</returns>
    internal static List<(string Value, string Output, int Renders)> InputBurst<TComponent>(IRenderedComponent<TComponent> page,
                                                                                            IReadOnlyList<string> texts,
                                                                                            System.Action afterBurst = null)
        where TComponent : IComponent
    {
        var states = new List<(string Value, string Output, int Renders)>();

        page.InvokeAsync(() =>
                         {
                             foreach (var text in texts)
                             {
                                 page.Find("#playground-input").Input(text);

                                 states.Add((page.Find("#playground-input").GetAttribute("value"), page.Find("#playground-output").TextContent, page.RenderCount));
                             }

                             afterBurst?.Invoke();
                         })
            .GetAwaiter()
            .GetResult();

        return states;
    }

    /// <summary>
    /// Determines whether ARIA 1.2 prohibits naming the element's role by <c>aria-label</c> or <c>aria-labelledby</c>. The role
    /// is the first token of an explicit <c>role</c>; without one, HTML-AAM maps <c>div</c>, <c>pre</c>, and <c>span</c> to
    /// <c>generic</c>
    /// </summary>
    /// <param name="element">The element</param>
    /// <returns><see langword="true"/> when a name from <c>aria-label</c> or <c>aria-labelledby</c> is prohibited</returns>
    private static bool IsNamingProhibited(IElement element)
    {
        var explicitRole = element.GetAttribute("role")?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        var role = explicitRole ?? (element.LocalName is "div" or "pre" or "span" ? "generic" : null);

        return role is "caption"
                    or "code"
                    or "deletion"
                    or "emphasis"
                    or "generic"
                    or "insertion"
                    or "none"
                    or "paragraph"
                    or "presentation"
                    or "strong"
                    or "subscript"
                    or "superscript";
    }

    /// <summary>
    /// Finds the coloured copy of the input: the one subtree of the input's column hidden from assistive technology
    /// </summary>
    /// <param name="columns">The page's columns</param>
    /// <returns>The coloured copy</returns>
    private static IElement FindInputCopy(List<IElement> columns)
    {
        Assert.HasCount(2, columns, "The page must show two columns.");

        var hidden = columns[0].QuerySelectorAll("[aria-hidden='true']")
                               .Where(element => element.ParentElement?.Closest("[aria-hidden='true']") == null)
                               .ToList();

        Assert.HasCount(1, hidden, "The input's column must hold exactly one coloured copy hidden from assistive technology.");

        return hidden[0];
    }

    /// <summary>
    /// Gets the category of a text node: the nearest category element around it, up to the root
    /// </summary>
    /// <param name="text">The text node</param>
    /// <param name="root">The element that shows highlighted text</param>
    /// <returns>The category</returns>
    private static string GetCategory(INode text, IElement root)
    {
        for (var element = text.ParentElement; element != null; element = element.ParentElement)
        {
            var category = element.ClassList.Where(name => name.StartsWith(CategoryClassPrefix, System.StringComparison.Ordinal))
                                            .Select(name => name.Substring(CategoryClassPrefix.Length))
                                            .FirstOrDefault(Categories.Contains);

            if (category != null)
            {
                return category;
            }

            if (element == root)
            {
                break;
            }
        }

        return Normal;
    }

    #endregion // Methods
}