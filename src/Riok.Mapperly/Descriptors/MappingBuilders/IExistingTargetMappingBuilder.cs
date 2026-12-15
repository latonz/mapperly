using Riok.Mapperly.Descriptors.Mappings.ExistingTarget;

namespace Riok.Mapperly.Descriptors.MappingBuilders;

/// <summary>
/// Builds mappings that update an existing target instance from a source value.
/// </summary>
public interface IExistingTargetMappingBuilder
{
    /// <summary>
    /// Tries to build an existing target mapping for the configured source and target types.
    /// </summary>
    /// <param name="ctx">The mapping builder context.</param>
    /// <returns>The mapping, or <see langword="null"/> to let the next builder try.</returns>
    IExistingTargetMapping? TryBuildExistingTargetMapping(MappingBuilderContext ctx);
}
