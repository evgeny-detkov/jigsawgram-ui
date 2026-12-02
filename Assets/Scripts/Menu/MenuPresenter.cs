using Jigsawgram.Core;
using UnityEngine;

namespace Jigsawgram.UI
{
    public class MenuPresenter
    {
        private readonly PuzzleCatalog<Sprite> _catalog;
        private readonly WindowManager _windowManager;
        private readonly PuzzleAccessPresenter _accessPresenter;
        private readonly CategoryPanelView _categoryView;
        private readonly PuzzlePanelView _puzzleView;
        private readonly DialogPanelView _dialogView;

        private PuzzleCategory<Sprite> _currentCategory;

        public MenuPresenter(
            PuzzleCatalog<Sprite> catalog,
            WindowManager windowManager,
            PuzzleAccessPresenter accessPresenter,
            CategoryPanelView categoryView,
            PuzzlePanelView puzzleView,
            DialogPanelView dialogView)
        {
            _catalog = catalog;
            _windowManager = windowManager;
            _accessPresenter = accessPresenter;
            _categoryView = categoryView;
            _puzzleView = puzzleView;
            _dialogView = dialogView;
        }

        public void Initialize()
        {
            if (_catalog == null || _windowManager == null ||
                _categoryView == null || _puzzleView == null || _dialogView == null)
            {
                Debug.LogError("MenuPresenter is missing dependencies. Ensure all views and services are assigned.");
                return;
            }

            _categoryView.Bind(OnCategorySelected);
            _puzzleView.Bind(ShowCategories, OnPuzzleSelected);

            ShowCategories();
        }

        private void ShowCategories()
        {
            if (_categoryView == null || _windowManager == null || _dialogView == null) return;

            _dialogView.CloseDialog();
            _windowManager.ShowWindow(_categoryView.Id);
            _categoryView.RenderCategories(_catalog.Categories);
        }

        private void OnCategorySelected(PuzzleCategory<Sprite> category)
        {
            if (category == null || _puzzleView == null || _windowManager == null || _dialogView == null) return;

            _currentCategory = category;
            _dialogView.CloseDialog();
            _windowManager.ShowWindow(_puzzleView.Id);
            _puzzleView.RenderPuzzles(category);
        }

        private void OnPuzzleSelected(Puzzle<Sprite> puzzle)
        {
            if (_currentCategory == null || puzzle == null || _dialogView == null || _windowManager == null) return;

            var accessView = _accessPresenter.Build(_currentCategory, puzzle);

            _dialogView.ShowDialog(_currentCategory, puzzle, accessView, () =>
            {
                Debug.Log($"Click puzzle {_currentCategory.Name} / {puzzle.Id}");
                _dialogView.CloseDialog();
            });

            _windowManager.ShowOverlay(_dialogView.Id);
        }
    }
}
