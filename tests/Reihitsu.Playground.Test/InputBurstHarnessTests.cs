using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests of the test harness itself: that <see cref="PlaygroundMarkup.InputBurst{TComponent}"/> dispatches every
/// event of a burst before work a handler deferred to the renderer's dispatcher runs, so a burst test cannot pass because each
/// event was processed in full before the next one arrived, and that <see cref="PlaygroundMarkup.Settle{TComponent}"/> and
/// <see cref="PlaygroundMarkup.Type{TComponent}"/> wait for that deferred work
/// </summary>
[TestClass]
public class InputBurstHarnessTests
{
    #region Methods

    /// <summary>
    /// Verifies that every event of a burst reaches the component, and is rendered, before the deferred work of the first
    /// event runs, and that the deferred work of every event runs once the page is settled
    /// </summary>
    [TestMethod]
    public void BurstDispatchesEveryEventBeforeDeferredWorkRuns()
    {
        var texts = new[] { "a", "ab", "abc" };

        using (var context = new BunitContext())
        {
            var probe = context.Render<DeferredInputProbe>();
            var processedDuringBurst = -1;

            var states = PlaygroundMarkup.InputBurst(probe, texts, () => processedDuringBurst = probe.Instance.Processed.Count);

            Assert.AreEqual(0, processedDuringBurst, "No deferred work may run while the burst is dispatched.");
            Assert.AreSequenceEqual(texts, probe.Instance.Received, "Every event of the burst must reach the component.");
            Assert.AreSequenceEqual(texts, states.ConvertAll(state => state.Value), "Each event must be rendered before the next one.");

            PlaygroundMarkup.Settle(probe);

            Assert.AreSequenceEqual(new[] { "abc", "abc", "abc" },
                                    probe.Instance.Processed,
                                    "The deferred work of every event must have run, after the last event.");
            Assert.AreEqual("3", probe.Find("#playground-output").TextContent, "The page must be rendered after the deferred work.");
        }
    }

    /// <summary>
    /// Verifies that entering a text as a single event waits for the work the event deferred
    /// </summary>
    [TestMethod]
    public void TypeWaitsForDeferredWork()
    {
        using (var context = new BunitContext())
        {
            var probe = context.Render<DeferredInputProbe>();

            PlaygroundMarkup.Type(probe, "x");

            Assert.AreSequenceEqual(new[] { "x" }, probe.Instance.Processed);
            Assert.AreEqual("1", probe.Find("#playground-output").TextContent);
        }
    }

    #endregion // Methods
}