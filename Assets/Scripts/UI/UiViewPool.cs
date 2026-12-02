using System.Collections.Generic;
using UnityEngine;

namespace Jigsawgram.UI
{
    public class UiViewPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly RectTransform _parent;
        private readonly List<T> _items = new();
        private int _activeCount;

        public UiViewPool(T prefab, RectTransform parent)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public T Get()
        {
            if (_activeCount == _items.Count)
                _items.Add(Object.Instantiate(_prefab, _parent));

            var item = _items[_activeCount];
            if (item == null)
                _items[_activeCount] = item = Object.Instantiate(_prefab, _parent);

            _activeCount++;
            item.gameObject.SetActive(true);
            return item;
        }

        public void ReleaseAll()
        {
            for (var i = 0; i < _activeCount; i++)
            {
                var item = _items[i];
                if (item != null) item.gameObject.SetActive(false);
            }
            _activeCount = 0;
        }
    }
}
