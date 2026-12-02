using System;
using System.Collections.Generic;

namespace Jigsawgram.Core
{
    public enum PuzzleAccessType
    {
        Free = 0,
        Paywall = 1,
        Ads = 2
    }

    public sealed class Puzzle<TPreview>
    {
        public string Id { get; }
        public PuzzleAccessType AccessType { get; }
        public decimal Price { get; }
        public TPreview Preview { get; }

        public Puzzle(string id, PuzzleAccessType accessType, decimal price, TPreview preview)
        {
            Id = id;
            AccessType = accessType;
            Price = price;
            Preview = preview;
        }
    }

    public sealed class PuzzleCategory<TPreview>
    {
        public string Id { get; }
        public string Name { get; }
        public IReadOnlyList<Puzzle<TPreview>> Puzzles { get; }
        public TPreview Preview => Puzzles.Count == 0 ? default : Puzzles[0].Preview;

        public PuzzleCategory(string id, string name, IEnumerable<Puzzle<TPreview>> puzzles)
        {
            Id = id;
            Name = name;
            Puzzles = CatalogEntries.Snapshot(puzzles, p => p.Id, $"category '{id}'");
        }
    }

    public sealed class PuzzleCatalog<TPreview>
    {
        public IReadOnlyList<PuzzleCategory<TPreview>> Categories { get; }

        public PuzzleCatalog(IEnumerable<PuzzleCategory<TPreview>> categories)
        {
            Categories = CatalogEntries.Snapshot(categories, c => c.Id, "catalog");
        }
    }

    internal static class CatalogEntries
    {
        internal static IReadOnlyList<T> Snapshot<T>(IEnumerable<T> entries, Func<T, string> getId, string scope)
            where T : class
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var ordered = new List<T>();
            foreach (var entry in entries)
            {
                var id = entry == null ? null : getId(entry);
                if (string.IsNullOrWhiteSpace(id))
                    throw new ArgumentException($"Missing ID at position {ordered.Count + 1} in {scope}.");
                if (!ids.Add(id))
                    throw new ArgumentException($"Duplicate ID '{id}' in {scope}.");
                ordered.Add(entry);
            }
            return ordered.AsReadOnly();
        }
    }
}
