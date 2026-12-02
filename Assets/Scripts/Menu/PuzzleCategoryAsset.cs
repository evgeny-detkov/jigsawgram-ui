using Jigsawgram.Core;
using UnityEngine;

namespace Jigsawgram.UI
{
    [CreateAssetMenu(fileName = "Category", menuName = "Jigsawgram/Puzzle Category")]
    public sealed class PuzzleCategoryAsset : ScriptableObject
    {
        [SerializeField] private PuzzleImageDatabase.CategoryRes category = new();

        internal PuzzleCategory<Sprite> Build(int index) => category.Build(index, false);
    }
}
