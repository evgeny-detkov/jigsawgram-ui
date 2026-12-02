using UnityEngine;
using Zenject;

namespace Jigsawgram.UI
{
    public static class MenuInstallBinding
    {
        public static void BindResources(DiContainer container, PuzzleImageDatabase db)
        {
            if (container.HasBinding<PuzzleImageDatabase>()) return;
            if (db == null) db = Resources.Load<PuzzleImageDatabase>("Databases/PuzzleImageDatabase");
            if (db != null) container.BindInstance(db);
        }
    }
}
