using System.Collections.Generic;

namespace Reihitsu.Playground;

/// <summary>
/// The cognitive complexity of a code, as <see cref="PlaygroundComplexityCounter"/> counted it
/// </summary>
/// <param name="Rows">The notes of each line, from the first line of the code to the last one that has a note; empty when no member is judged</param>
/// <param name="CanDiffer">Whether a name the page does not know can change one of the totals (PLAY-024)</param>
internal sealed record PlaygroundComplexity(IReadOnlyList<IReadOnlyList<PlaygroundComplexityNote>> Rows, bool CanDiffer);