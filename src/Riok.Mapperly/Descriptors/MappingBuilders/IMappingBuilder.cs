using Riok.Mapperly.Descriptors.Mappings;

namespace Riok.Mapperly.Descriptors.MappingBuilders;

/// <summary>
/// Builds mappings that produce a target value from a source value.
/// </summary>
public interface IMappingBuilder
{
    /// <summary>
    /// Tries to build a new instance mapping for the configured source and target types.
    /// </summary>
    /// <param name="ctx">The mapping builder context.</param>
    /// <returns>The mapping, or <see langword="null"/> to let the next builder try.</returns>
    INewInstanceMapping? TryBuildMapping(MappingBuilderContext ctx);
}
