using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace.MyObjectPool
{
    public class PrefabFactory<T>:IFactory<T> where T: Component
    {
        private T _obj;
        private Transform _parent;
        
        public PrefabFactory(T obj, Transform parent)
        {
            _obj = obj;
            _parent = parent;
        }

        public T Create()
        {
            T go = UnityEngine.Object.Instantiate(_obj, _parent);
            go.gameObject.SetActive(false);
            return go;
        }
    }
}