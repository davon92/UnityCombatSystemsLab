using System.Collections.Generic;
using UnityEngine;

namespace DavonAllen.CombatSystemsLab.Pooling
{
    public sealed class ComponentPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Stack<T> inactive = new Stack<T>();

        public ComponentPool(T prefab, int prewarmCount, Transform parent = null)
        {
            this.prefab = prefab;
            this.parent = parent;

            for (int i = 0; i < prewarmCount; i++)
            {
                Release(CreateInstance());
            }
        }

        public T Get()
        {
            T instance = inactive.Count > 0 ? inactive.Pop() : CreateInstance();
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            instance.gameObject.SetActive(false);
            inactive.Push(instance);
        }

        private T CreateInstance()
        {
            return Object.Instantiate(prefab, parent);
        }
    }
}

