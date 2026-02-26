using System;
using UnityEngine;

namespace Project.Save
{
    [Serializable]
    public struct UnitSaveData
    {
        public float PositionX;
        public float PositionY;
        public float PositionZ;
        public string SpriteName; 
    }
}