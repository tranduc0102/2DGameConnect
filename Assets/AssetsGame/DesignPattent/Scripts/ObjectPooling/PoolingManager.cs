using System;
using System.Collections.Generic;
using Connect.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ObjectPooling
{
    public class PoolingManager : SingletonBehaviour<PoolingManager>
    {
        [Header("Pool Config")]
        public PoolAsset Serializers;

        private readonly Dictionary<ePrefabPool, List<BasePooling>> _dictPoolItem = new();
        private readonly Dictionary<ePrefabPool, List<Queue<BasePooling>>> _poolQueues = new();
        private readonly Dictionary<ePrefabPool, List<BasePooling>> _listObjects = new();
        private readonly Dictionary<ePrefabPool, GameObject> _poolParents = new();

        protected override void Awake()
        {
            base.Awake();
            UpdateKey();
            Setup();
        }

        private void Setup()
        {
            foreach (var kv in _dictPoolItem)
            {
                var queues = new List<Queue<BasePooling>>();
                for (int i = 0; i < kv.Value.Count; i++)
                    queues.Add(new Queue<BasePooling>());
                _poolQueues[kv.Key] = queues;
                _listObjects[kv.Key] = new List<BasePooling>();

                var parent = new GameObject(kv.Key + "Parent");
                parent.transform.SetParent(transform);
                parent.transform.position = Vector3.zero;
                _poolParents[kv.Key] = parent;
            }

            // Preload objects
            if (Serializers)
            {
                foreach (var asset in Serializers.poolAsset)
                {
                    for (int i = 0; i < asset.ListPooling.Count; i++)
                    {
                        for (int j = 0; j < asset.amount; j++)
                        {
                            GetObject(asset.key, index: i);
                        }
                    }
                }
            }

            DisableAllObjects();
        }

        public void DisableAllObjects()
        {
            foreach (var list in _listObjects.Values)
            {
                foreach (var obj in list)
                {
                    if (obj)
                    {
                        obj.ResetToParent();
                        obj.Disable();
                    }
                }
            }
        }

        public BasePooling GetObject(
            ePrefabPool poolKey,
            Transform parent = null,
            Vector3 position = default,
            Vector3 scale = default,
            Quaternion rotation = default,
            int index = -1,
            Action<BasePooling> actionBeforeOnEnable = null)
        {
            UpdatePoolAsset(poolKey);

            if (!_dictPoolItem.TryGetValue(poolKey, out var prefabList) || prefabList.Count == 0)
            {
#if UNITY_EDITOR
                Debug.LogError($"Prefab list for {poolKey} is empty!");
#endif
                return null;
            }

            int idx = index >= 0 ? index : Random.Range(0, prefabList.Count);

            BasePooling item = null;
            var queue = _poolQueues[poolKey][idx];

            // Lấy từ pool nếu có, nếu không tạo mới
            if (queue.Count > 0)
            {
                item = queue.Dequeue();
            }
            else
            {
                item = Instantiate(prefabList[idx], _poolParents[poolKey].transform);
                item.poolName = poolKey;
                item.poolNameString = poolKey.ToString();
                item.index = idx;
                item.SetParent(_poolParents[poolKey].transform);
                _listObjects[poolKey].Add(item);
            }

            actionBeforeOnEnable?.Invoke(item);

            item.IsInPool = false;
            item.gameObject.SetActive(true);

            // Set transform
            if (parent != null)
                item.transform.SetParent(parent);
            item.transform.position = position;
            item.transform.localScale = scale == default ? Vector3.one : scale;
            item.transform.rotation = rotation == default ? prefabList[idx].transform.rotation : rotation;

            item.Init();
            return item;
        }

        public void PushToPooler(BasePooling item)
        {
            if (item == null) return;

            item.CheckEnum();

            if (!_poolQueues.TryGetValue(item.poolName, out var queues)) return;

            queues[item.index].Enqueue(item);
            item.IsInPool = true;
        }

        public void OutThePooler(BasePooling item)
        {
            if (item == null) return;

            item.CheckEnum();

            if (!_poolQueues.TryGetValue(item.poolName, out var queues)) return;

            var queue = queues[item.index];
            var tempQueue = new Queue<BasePooling>();

            while (queue.Count > 0)
            {
                var obj = queue.Dequeue();
                if (obj != item)
                    tempQueue.Enqueue(obj);
                else
                    item.IsInPool = false;
            }

            queues[item.index] = tempQueue;
        }

        public void UpdateKey()
        {
            _dictPoolItem.Clear();

            if (Serializers == null) return;

            foreach (var asset in Serializers.poolAsset)
            {
                if (!_dictPoolItem.ContainsKey(asset.key))
                    _dictPoolItem.Add(asset.key, asset.ListPooling);
            }
        }

        public void UpdatePoolAsset(ePrefabPool poolKey)
        {
            if (!_dictPoolItem.ContainsKey(poolKey))
            {
#if UNITY_EDITOR
                Debug.LogWarning($"Pool {poolKey} missing. Consider adding it to Serializers.");
#endif
                _dictPoolItem[poolKey] = new List<BasePooling>();
                _poolQueues[poolKey] = new List<Queue<BasePooling>>();
                _listObjects[poolKey] = new List<BasePooling>();
                var parent = new GameObject(poolKey + "Parent");
                parent.transform.SetParent(transform);
                parent.transform.position = Vector3.zero;
                _poolParents[poolKey] = parent;
            }
        }
    }
}
