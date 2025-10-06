using Connect.Core;
using ObjectPooling;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Connect.Game
{
    public class LevelManager : SingletonBehaviour<LevelManager>
    {
      public List<Level> Levels = new List<Level>();
    }

    [CreateAssetMenu(fileName = "Level ", menuName = "ScriptableObject/ Level")]
    public class Level : ScriptableObject
    {
        string level;
        public int MovesAvailable;
        public MissonData missonData;
    }
    [Serializable]
    public class MissonData
    {
        public List<Misson> missonData;
    }
    [Serializable]
    public class Misson
    {
        public ePrefabPool _nameMission;
        public int Count;
    }
}
