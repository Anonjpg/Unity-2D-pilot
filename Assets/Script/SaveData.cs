using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public string sceneName;
    public Vector3 playerPosition;
    public List<InventorySaveData> inventorySaveData = new List<InventorySaveData>();
    public string saveDate;
    public float playTime;
    public ObjectiveSaveData objectiveSaveData = new ObjectiveSaveData();
}

[Serializable]
public class ObjectiveSaveData
{
    public int collectedRemnants;
    public bool checkpointCompleted;
}
