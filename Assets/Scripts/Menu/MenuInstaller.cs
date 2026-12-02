using Jigsawgram.Core;
using UnityEngine;
using Zenject;

namespace Jigsawgram.UI
{
    public class MenuInstaller : MonoInstaller
    {
        [Header("Images")] [SerializeField] private PuzzleImageDatabase imageDatabase;

        [Header("Views")] [SerializeField] private CategoryPanelView categoryPanelView;
        [SerializeField] private PuzzlePanelView puzzlePanelView;
        [SerializeField] private DialogPanelView dialogPanelView;

        public override void InstallBindings()
        {
            SetupViews();
            BindCatalog();
            BindAccessPolicies();
            BindPresenter();
        }

        private void SetupViews()
        {
            if (categoryPanelView == null) categoryPanelView = FindObjectOfType<CategoryPanelView>(true);

            if (puzzlePanelView == null) puzzlePanelView = FindObjectOfType<PuzzlePanelView>(true);

            if (dialogPanelView == null) dialogPanelView = FindObjectOfType<DialogPanelView>(true);

            Container.BindInstance(categoryPanelView).IfNotBound();
            Container.BindInstance(puzzlePanelView).IfNotBound();
            Container.BindInstance(dialogPanelView).IfNotBound();

            Container.Bind<WindowManager>().AsSingle().WithArguments(new IManagedWindow[]
            {
                categoryPanelView,
                puzzlePanelView,
                dialogPanelView
            });
        }

        private void BindCatalog()
        {
            MenuInstallBinding.BindResources(Container, imageDatabase);
            Container.Bind<PuzzleCatalog<Sprite>>().FromMethod(ctx =>
                ctx.Container.Resolve<PuzzleImageDatabase>().LoadCatalog()).AsSingle();
        }

        private void BindAccessPolicies()
        {
            Container.Bind<PuzzleAccessPresenter>().AsSingle().WithArguments(new IPuzzleAccessPolicy[]
            {
                new FreeAccessPolicy(),
                new AdsAccessPolicy(),
                new PaywallAccessPolicy()
            }, new DefaultAccessPolicy());
        }

        private void BindPresenter()
        {
            Container.Bind<MenuPresenter>().AsSingle();
        }
    }
}
