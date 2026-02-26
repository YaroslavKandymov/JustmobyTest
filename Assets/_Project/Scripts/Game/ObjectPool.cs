using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Project.Game
{
    public abstract class ObjectPool<T> where T : MonoBehaviour
    {
        private readonly DiContainer _diContainer;
        private readonly Transform _parent;
        private readonly List<T> _pool = new();
        private readonly int _capacity = 20;

        private T _template;

        protected ObjectPool(DiContainer diContainer, Transform parent)
        {
            _diContainer = diContainer;
            _parent = parent;
        }

        public abstract void Initialize();

        public T GetObject()
        {
            foreach (var element in _pool)
            {
                if (element.gameObject.activeSelf == false)
                {
                    return element;
                }
            }

            return CreateObject();
        }

        protected void Initialize(T template)
        {
            _template = template;

            for (int i = 0; i < _capacity; i++)
            {
                CreateObject();
            }
        }

        private T CreateObject()
        {
            var instance = _diContainer.InstantiatePrefabForComponent<T>(_template, _parent);

            instance.gameObject.SetActive(false);
            _pool.Add(instance);

            instance.name += _pool.IndexOf(instance);

            return instance;
        }
    }
}