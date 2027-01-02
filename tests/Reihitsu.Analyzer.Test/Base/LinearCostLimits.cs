namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// The bound and the sampling of one measurement of <see cref="LinearCostVerifier"/>
/// </summary>
/// <param name="MaximumCostRatio">
/// The largest accepted ratio between the cost of one run on the large input and the cost
/// of one run on the base input
/// </param>
/// <param name="MaximumRounds">The largest number of rounds</param>
/// <param name="LargeRepetitions">The number of runs on the large input in one sample</param>
/// <param name="WarmUp">Whether one untimed sample of the base input runs before the rounds</param>
internal sealed record LinearCostLimits(double MaximumCostRatio, int MaximumRounds, int LargeRepetitions, bool WarmUp);