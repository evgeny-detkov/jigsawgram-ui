using System.Collections;
using System.Linq;
using Jigsawgram.Core;
using Jigsawgram.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Zenject;

namespace Jigsawgram.Tests
{
    public class MenuCatalogTests
    {
        [UnityTest]
        public IEnumerator MenuOpensEveryCategoryAndDisplaysEachPaidPrice()
        {
            yield return SceneManager.LoadSceneAsync("Menu");
            yield return null;

            var catalog = Object.FindObjectOfType<SceneContext>().Container.Resolve<PuzzleCatalog<Sprite>>();
            var panel = Object.FindObjectOfType<CategoryPanelView>();
            Assert.That(catalog.Categories, Is.Not.Empty);
            for (var i = 0; i < catalog.Categories.Count; i++)
            {
                var categories = panel.CategoryContent.GetComponentsInChildren<CategoryItemView>();
                Assert.That(categories.Length, Is.EqualTo(catalog.Categories.Count));
                categories[i].GetComponentInChildren<Button>().onClick.Invoke();

                var puzzlesPanel = Object.FindObjectOfType<PuzzlePanelView>();
                var items = puzzlesPanel.GetComponentsInChildren<PuzzleItemView>();
                var puzzles = catalog.Categories[i].Puzzles;
                Assert.That(items.Length, Is.EqualTo(puzzles.Count));
                for (var j = 0; j < items.Length; j++)
                {
                    Assert.That(puzzles[j].Preview, Is.Not.Null);
                    if (puzzles[j].AccessType == PuzzleAccessType.Paywall)
                        Assert.That(items[j].GetComponentInChildren<TMP_Text>().text, Is.EqualTo($"{puzzles[j].Price}$"));
                    items[j].GetComponentInChildren<Button>().onClick.Invoke();
                    var dialog = Object.FindObjectOfType<DialogPanelView>();
                    Assert.That(dialog.Root.activeInHierarchy, Is.True);
                    dialog.CloseDialog();
                }
                puzzlesPanel.GetComponentsInChildren<Button>().Single(b => b.name == "BackButton").onClick.Invoke();
                Assert.That(panel.Root.activeInHierarchy, Is.True);
            }
        }
    }
}
