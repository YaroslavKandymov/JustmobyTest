using System;
using System.Collections.Generic;

namespace Project.Save
{
    [Serializable]
    public class TowerSaveData
    {
        public List<UnitSaveData> Units = new();
    }
}