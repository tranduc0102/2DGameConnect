using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ObjectPooling
{
    [CreateAssetMenu(fileName = "PoolAsset", menuName = "ScriptableObject/PoolAsset", order = 0)]
    public class PoolAsset : ScriptableObject
    {
        public List<PoolAssetItem> poolAsset;
    }

    [Serializable]
    public class PoolAssetItem
    {
        public ePrefabPool key = ePrefabPool.None;
        public List<BasePooling> ListPooling = new List<BasePooling>();
        public int amount = 10;
    }
}