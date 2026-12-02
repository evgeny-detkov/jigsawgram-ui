using Jigsawgram.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Jigsawgram.UI
{
    [CreateAssetMenu(fileName = "PuzzleImageDatabase", menuName = "Jigsawgram/Puzzle Image Database")]
    public class PuzzleImageDatabase : ScriptableObject
    {
        [SerializeField] private List<PuzzleCategoryAsset> categoryAssets = new();

        // Inline categories support databases authored before categories became standalone assets.
        [HideInInspector] public List<CategoryRes> categories = new();

        public PuzzleCatalog<Sprite> LoadCatalog()
        {
            var result = new List<PuzzleCategory<Sprite>>();
            for (var i = 0; categories != null && i < categories.Count; i++)
            {
                var category = categories[i];
                if (category != null) result.Add(category.Build(i, true));
            }
            foreach (var asset in categoryAssets)
            {
                if (asset == null)
                    throw new System.InvalidOperationException($"Missing category asset in {name} at position {result.Count + 1}.");
                result.Add(asset.Build(result.Count));
            }
            return new PuzzleCatalog<Sprite>(result);
        }

        [ContextMenu("Validate Catalog")]
        private void ValidateCatalog()
        {
            var catalog = LoadCatalog();
            Debug.Log($"Validated {catalog.Categories.Count} categories in {name}.", this);
        }

        [System.Serializable]
        public class PuzzleRes
        {
            [SerializeField] private string id;
            [SerializeField] private Sprite viewSprite;
            [SerializeField] private PuzzleAccessType accessType;
            [SerializeField] private float price;

            public string ID => id;
            public Sprite ViewSprite => viewSprite;
            public PuzzleAccessType AccessType => accessType;
            public float Price => price;
        }

        [System.Serializable]
        public class CategoryRes
        {
            public string id;
            public string name;
            public List<PuzzleRes> puzzleResList = new();

            internal PuzzleCategory<Sprite> Build(int index, bool legacy)
            {
                var categoryId = legacy && string.IsNullOrEmpty(id) ? $"category-{index}" : id;
                var title = string.IsNullOrEmpty(name) ? $"Category {index + 1}" : name;
                var puzzles = new List<Puzzle<Sprite>>();
                for (var i = 0; puzzleResList != null && i < puzzleResList.Count; i++)
                {
                    var entry = puzzleResList[i];
                    if (entry == null)
                        throw new System.InvalidOperationException($"Missing puzzle at position {i + 1} in '{categoryId}'.");
                    var puzzleId = legacy && string.IsNullOrEmpty(entry.ID) ? $"puzzle-{id}-{i}" : entry.ID;
                    puzzles.Add(new Puzzle<Sprite>(puzzleId, entry.AccessType, (decimal)entry.Price, entry.ViewSprite));
                }
                return new PuzzleCategory<Sprite>(categoryId, title, puzzles);
            }
        }
    }
}
