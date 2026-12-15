using Riok.Mapperly.Descriptors.Mappings;
using Riok.Mapperly.Descriptors.Mappings.UserMappings;
using Riok.Mapperly.Symbols;

namespace Riok.Mapperly.Descriptors.MappingBuilders;

public class MappingBuilder(MappingCollection mappings, MapperDeclaration mapperDeclaration)
{
    private readonly HashSet<string> _resolvedMappingNames = [];

    private static readonly IReadOnlyCollection<IMappingBuilder> _builders =
    [
        new UseNamedMappingBuilder(),
        new CtorMappingBuilder(nullableSourceToNonNullableTargetOnly: true),
        new NullableMappingBuilder(),
        new DerivedTypeMappingBuilder(),
        new ToObjectMappingBuilder(),
        new DirectAssignmentMappingBuilder(),
        new QueryableMappingBuilder(),
        new DictionaryMappingBuilder(),
        new SpanMappingBuilder(),
        new MemoryMappingBuilder(),
        new EnumerableMappingBuilder(),
        new ImplicitCastMappingBuilder(),
        new ParseMappingBuilder(),
        new CtorMappingBuilder(),
        new StringToEnumMappingBuilder(),
        new EnumToStringMappingBuilder(),
        new EnumToEnumMappingBuilder(),
        new ExplicitCastMappingBuilder(),
        new ToStringMappingBuilder(),
        new ConvertInstanceMethodMappingBuilder(),
        new ConvertStaticMethodMappingBuilder(),
        new NewInstanceObjectMemberMappingBuilder(),
    ];

    /// <inheritdoc cref="MappingCollection.NewInstanceMappings"/>
    public IReadOnlyDictionary<TypeMappingKey, INewInstanceMapping> NewInstanceMappings => mappings.NewInstanceMappings;

    /// <inheritdoc cref="MappingCollection.ExistingTargetUserMappings"/>
    public IEnumerable<IExistingTargetUserMapping> ExistingTargetUserMappings => mappings.ExistingTargetUserMappings;

    public INewInstanceMapping? Find(TypeMappingKey mapping, ParameterScope? scope = null) =>
        mappings.FindNewInstanceMapping(mapping, scope);

    public UserImplementedMethodMapping? FindUserImplemented(TypeMappingKey mapping, ParameterScope? scope = null) =>
        mappings.FindNewInstanceUserImplementedMapping(mapping, scope);

    public INewInstanceMapping? FindOrResolveNamed(SimpleMappingBuilderContext ctx, string name, out bool ambiguousName)
    {
        if (!ctx.Configuration.Mapper.AutoUserMappings && _resolvedMappingNames.Add(name))
        {
            // all user-defined mappings are already discovered
            // resolve user-implemented mappings which were not discovered in the initialization discovery
            // since no UserMappingAttribute was present
            var namedMappings = UserMethodMappingExtractor.ExtractNamedUserImplementedNewInstanceMappings(
                ctx,
                mapperDeclaration.Symbol,
                name
            );
            mappings.AddNamedNewInstanceUserMappings(name, namedMappings);
        }

        return mappings.FindNamedNewInstanceMapping(name, out ambiguousName);
    }

    public INewInstanceMapping? Build(MappingBuilderContext ctx, bool resultIsReusable)
    {
        foreach (var mappingBuilder in _builders)
        {
            if (mappingBuilder.TryBuildMapping(ctx) is not { } mapping)
                continue;

            if (resultIsReusable)
            {
                mappings.AddNewInstanceMapping(mapping, ctx.MappingKey.Configuration);
            }

            mappings.EnqueueToBuildBody(mapping, ctx);
            return mapping;
        }

        return null;
    }
}
