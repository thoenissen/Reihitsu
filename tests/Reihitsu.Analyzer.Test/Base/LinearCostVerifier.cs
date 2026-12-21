using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// The measuring policy of the analyzer cost tests. A cost test builds an input of a base size and one
/// <see cref="GrowthFactor"/> times as large, under each of <see cref="LineEndings"/>, asserts their output, and passes an
/// operation on each to <see cref="AssertGrowsLinearlyAsync"/>, which compares the time the operation takes on both. The
/// comparison is a ratio, never an absolute budget, and each time is the cheapest of several alternating samples, measured
/// both as processor time and as wall-clock time, so a loaded machine slows both sizes alike. A cost in proportion to the size
/// gives a ratio of about eight, a cost with its square about sixty-four, and the bound each test passes lies between them
/// </summary>
internal static class LinearCostVerifier
{
    #region Constants

    /// <summary>
    /// The factor between the size of the large input and the size of the base input
    /// </summary>
    internal const int GrowthFactor = 8;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each size
    /// </summary>
    internal const int MinimumRounds = 3;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The line endings each input is measured with
    /// </summary>
    internal static IReadOnlyList<string> LineEndings { get; } = ["\n", "\r\n"];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Returns the name of a line ending of <see cref="LineEndings"/>, for the messages
    /// </summary>
    /// <param name="endOfLine">Line ending</param>
    /// <returns><c>LF</c> or <c>CRLF</c></returns>
    internal static string GetLineEndingName(string endOfLine)
    {
        return endOfLine == "\n" ? "LF" : "CRLF";
    }

    /// <summary>
    /// Asserts that one run of the operation on the large input costs no more than <paramref name="maximumCostRatio"/> times
    /// as much as one run on the base input. A sample of the base input runs the operation <see cref="GrowthFactor"/> times
    /// as often as a sample of the large input, so both samples cover about the same size. The samples alternate in rounds;
    /// after <see cref="MinimumRounds"/>, the rounds stop once the cheaper of the two ratios is within the bound, and after
    /// <paramref name="maximumRounds"/> at the latest. The times are written to the test context
    /// </summary>
    /// <param name="testContext">Test context the times are written to</param>
    /// <param name="label">Label of the times line, such as the name of the line ending</param>
    /// <param name="description">Description of the scenario, which the failure message starts with</param>
    /// <param name="unitName">Name of one run of the operation, for the ratios in the times line</param>
    /// <param name="maximumCostRatio">
    /// The largest accepted ratio between the cost of one run on the large input and the cost
    /// of one run on the base input
    /// </param>
    /// <param name="maximumRounds">The largest number of rounds</param>
    /// <param name="largeRepetitions">The number of runs on the large input in one sample</param>
    /// <param name="warmUp">Whether one untimed sample of the base input runs before the rounds</param>
    /// <param name="runOnBase">Runs the operation once on the base input</param>
    /// <param name="runOnLarge">Runs the operation once on the large input</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task AssertGrowsLinearlyAsync(TestContext testContext,
                                                        string label,
                                                        string description,
                                                        string unitName,
                                                        double maximumCostRatio,
                                                        int maximumRounds,
                                                        int largeRepetitions,
                                                        bool warmUp,
                                                        Func<Task> runOnBase,
                                                        Func<Task> runOnLarge)
    {
        if (warmUp)
        {
            await MeasureAsync(runOnBase, largeRepetitions * GrowthFactor).ConfigureAwait(false);
        }

        var baseProcessorTime = TimeSpan.MaxValue;
        var largeProcessorTime = TimeSpan.MaxValue;
        var baseElapsed = TimeSpan.MaxValue;
        var largeElapsed = TimeSpan.MaxValue;
        var processorTimeRatio = double.MaxValue;
        var elapsedRatio = double.MaxValue;

        for (var round = 1; round <= maximumRounds; round++)
        {
            var baseCost = await MeasureAsync(runOnBase, largeRepetitions * GrowthFactor).ConfigureAwait(false);
            var largeCost = await MeasureAsync(runOnLarge, largeRepetitions).ConfigureAwait(false);

            baseProcessorTime = Min(baseProcessorTime, baseCost.ProcessorTime);
            largeProcessorTime = Min(largeProcessorTime, largeCost.ProcessorTime);
            baseElapsed = Min(baseElapsed, baseCost.Elapsed);
            largeElapsed = Min(largeElapsed, largeCost.Elapsed);

            // A sample of the base input runs the operation GrowthFactor times as often as a sample of the large input, so the
            // ratio of the cost of one run is the ratio of the samples times GrowthFactor
            processorTimeRatio = (double)largeProcessorTime.Ticks * GrowthFactor / Math.Max(1, baseProcessorTime.Ticks);
            elapsedRatio = (double)largeElapsed.Ticks * GrowthFactor / Math.Max(1, baseElapsed.Ticks);

            if (round >= MinimumRounds
                && Math.Min(processorTimeRatio, elapsedRatio) <= maximumCostRatio)
            {
                break;
            }
        }

        var times = $"processor time {baseProcessorTime.TotalMilliseconds:F1} ms and {largeProcessorTime.TotalMilliseconds:F1} ms (ratio per {unitName} {processorTimeRatio:F1}), wall-clock time {baseElapsed.TotalMilliseconds:F1} ms and {largeElapsed.TotalMilliseconds:F1} ms (ratio per {unitName} {elapsedRatio:F1})";

        testContext.WriteLine($"{label}: {times}");

        Assert.IsLessThanOrEqualTo(maximumCostRatio, Math.Min(processorTimeRatio, elapsedRatio), $"{description}: {times}.");
    }

    /// <summary>
    /// Runs the operation the given number of times and measures the processor time and the wall-clock time
    /// </summary>
    /// <param name="run">Runs the operation once</param>
    /// <param name="repetitions">The number of runs</param>
    /// <returns>The processor time and the wall-clock time of all runs</returns>
    private static async Task<(TimeSpan ProcessorTime, TimeSpan Elapsed)> MeasureAsync(Func<Task> run, int repetitions)
    {
        var processorTimeBefore = Environment.CpuUsage.TotalTime;
        var stopwatch = Stopwatch.StartNew();

        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            await run().ConfigureAwait(false);
        }

        stopwatch.Stop();

        return (Environment.CpuUsage.TotalTime - processorTimeBefore, stopwatch.Elapsed);
    }

    /// <summary>
    /// Returns the shorter of two durations
    /// </summary>
    /// <param name="first">First duration</param>
    /// <param name="second">Second duration</param>
    /// <returns>The shorter duration</returns>
    private static TimeSpan Min(TimeSpan first, TimeSpan second)
    {
        return first < second ? first : second;
    }

    #endregion // Methods
}