using System;
using System.Collections.Generic;

public sealed class RouletteBetCatalog
{
    private static readonly IReadOnlyList<BetDefinition> EmptyDefinitions = Array.Empty<BetDefinition>();

    private readonly BetDefinition[] _allDefinitions;
    private readonly Dictionary<string, BetDefinition> _definitionsById;
    private readonly Dictionary<BetKind, IReadOnlyList<BetDefinition>> _definitionsByKind;

    public RouletteBetCatalog(IReadOnlyList<BetDefinition> definitions)
    {
        if (definitions == null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        _allDefinitions = new BetDefinition[definitions.Count];
        _definitionsById = new Dictionary<string, BetDefinition>(definitions.Count, StringComparer.Ordinal);
        _definitionsByKind = new Dictionary<BetKind, IReadOnlyList<BetDefinition>>();
        var kindBuckets = new Dictionary<BetKind, List<BetDefinition>>();

        for (var index = 0; index < definitions.Count; index++)
        {
            var definition = definitions[index];
            if (definition == null)
            {
                throw new ArgumentException("Bet catalog definitions cannot contain null entries.", nameof(definitions));
            }

            if (!_definitionsById.TryAdd(definition.Id, definition))
            {
                throw new InvalidOperationException($"Duplicate bet id '{definition.Id}' detected while building the bet catalog.");
            }

            _allDefinitions[index] = definition;

            if (!kindBuckets.TryGetValue(definition.Kind, out var bucket))
            {
                bucket = new List<BetDefinition>();
                kindBuckets.Add(definition.Kind, bucket);
            }

            bucket.Add(definition);
        }

        foreach (var pair in kindBuckets)
        {
            _definitionsByKind[pair.Key] = pair.Value.ToArray();
        }
    }

    public bool TryGetDefinition(string betId, out BetDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(betId))
        {
            definition = null;
            return false;
        }

        return _definitionsById.TryGetValue(betId, out definition);
    }

    public IReadOnlyList<BetDefinition> GetDefinitionsByKind(BetKind kind)
    {
        return _definitionsByKind.GetValueOrDefault(kind, EmptyDefinitions);
    }
}
