using Microsoft.CodeAnalysis;
using Riok.Mapperly.Abstractions;
using Riok.Mapperly.Descriptors.Mappings;
using Riok.Mapperly.Helpers;

namespace Riok.Mapperly.Descriptors.MappingBuilders;

public class CtorMappingBuilder(bool nullableSourceToNonNullableTargetOnly = false) : IMappingBuilder
{
    public INewInstanceMapping? TryBuildMapping(MappingBuilderContext ctx)
    {
        if (!ctx.IsConversionEnabled(MappingConversionType.Constructor))
            return null;

        if (nullableSourceToNonNullableTargetOnly && (!ctx.Source.IsNullable() || ctx.Target.IsNullable()))
            return null;

        if (ctx.Target is not INamedTypeSymbol namedTarget)
            return null;

        // A constructor conversion would bypass explicitly configured member mappings.
        if (ctx.Configuration.Members.ExplicitMappings.Count > 0)
            return null;

        // resolve ctors which have the source as single argument
        var ctor = FindSingleArgCtor(namedTarget, ctx.Source, ctx.SymbolAccessor);
        if (ctor == null)
            return null;

        // if another constructor is explicitly marked with [MapperConstructor],
        // do not use the copy constructor and let the member mapping builder handle it
        if (HasMapperConstructorOnDifferentCtor(namedTarget, ctor, ctx.SymbolAccessor))
            return null;

        return new CtorMapping(ctx.Source, ctx.Target, ctx.InstanceConstructors.BuildForConstructor(ctor));
    }

    private static IMethodSymbol? FindSingleArgCtor(INamedTypeSymbol target, ITypeSymbol sourceType, SymbolAccessor symbolAccessor) =>
        target
            .InstanceConstructors.Where(symbolAccessor.IsConstructorAccessible)
            .FirstOrDefault(m =>
                m.Parameters.Length == 1
                && SymbolEqualityComparer.Default.Equals(m.Parameters[0].Type.NonNullable(), sourceType.NonNullable())
                && sourceType.HasSameOrStricterNullability(m.Parameters[0].Type)
            );

    private static bool HasMapperConstructorOnDifferentCtor(
        INamedTypeSymbol target,
        IMethodSymbol copyCtor,
        SymbolAccessor symbolAccessor
    ) =>
        target.InstanceConstructors.Any(ctor =>
            !SymbolEqualityComparer.Default.Equals(ctor, copyCtor) && symbolAccessor.HasAttribute<MapperConstructorAttribute>(ctor)
        );
}
