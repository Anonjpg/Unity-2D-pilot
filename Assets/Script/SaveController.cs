using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private const int MinimumSlot = 1;
    private const int MaximumSlot = 3;

    public static SaveController Instance { get; private set; }

    public event Action SlotsChanged;

    private SaveData pendingLoad;
    private bool waitingForSceneLoad;
    private List<InventorySaveData> transitionInventory;
    private bool hasTransitionInventory;
    private ObjectiveSaveData transitionObjectiveProgress;
    private bool hasTransitionObjectiveProgress;

    // Ensure save functions are available from MainMenu even when no scene
    // contains a SaveController component.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreatePersistentController()
    {
        if (Instance == null)
        {
            GameObject controllerObject = new GameObject(nameof(SaveController));
            controllerObject.AddComponent<SaveController>();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Keep the serialized scene component as a harmless Inspector
            // callback proxy; never destroy its GameObject or local inventory.
            enabled = false;
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    public void Create(int slotNumber)
    {
        if (Instance != null && Instance != this)
        {
            Instance.Create(slotNumber);
            return;
        }

        if (!IsValidSlot(slotNumber))
            return;

        string path = GetSlotPath(slotNumber);
        if (File.Exists(path) && Read(slotNumber) != null)
        {
            Debug.LogWarning($"Save slot {slotNumber} sudah memiliki file. Create dibatalkan.");
            return;
        }

        SaveData data = CaptureCurrentGame();
        if (data == null)
            return;

        WriteSave(path, data);
    }

    public SaveData Read(int slotNumber)
    {
        if (Instance != null && Instance != this)
            return Instance.Read(slotNumber);

        if (!IsValidSlot(slotNumber))
            return null;

        string path = GetSlotPath(slotNumber);
        if (!File.Exists(path))
            return null;

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
            if (!IsValidSaveData(data))
            {
                Debug.LogWarning($"Save slot {slotNumber} tidak berisi data yang valid.");
                return null;
            }

            if (data.inventorySaveData == null)
                data.inventorySaveData = new System.Collections.Generic.List<InventorySaveData>();
            if (data.objectiveSaveData == null)
                data.objectiveSaveData = new ObjectiveSaveData();

            return data;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Gagal membaca save slot {slotNumber}: {exception.Message}");
            return null;
        }
    }

    public void UpdateSave(int slotNumber)
    {
        if (Instance != null && Instance != this)
        {
            Instance.UpdateSave(slotNumber);
            return;
        }

        TryUpdate(slotNumber);
    }

    /// <summary>Overwrites an existing slot and reports whether the JSON write succeeded.</summary>
    public bool TryUpdate(int slotNumber)
    {
        if (Instance != null && Instance != this)
            return Instance.TryUpdate(slotNumber);

        if (!HasSave(slotNumber))
        {
            Debug.LogWarning($"Save slot {slotNumber} kosong atau tidak valid. Update dibatalkan.");
            return false;
        }

        SaveData data = CaptureCurrentGame();
        if (data == null)
            return false;

        return WriteSave(GetSlotPath(slotNumber), data);
    }

    public void Delete(int slotNumber)
    {
        if (Instance != null && Instance != this)
        {
            Instance.Delete(slotNumber);
            return;
        }

        if (!IsValidSlot(slotNumber))
            return;

        string path = GetSlotPath(slotNumber);
        if (File.Exists(path))
        {
            try
            {
                File.Delete(path);
                SlotsChanged?.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Gagal menghapus save slot {slotNumber}: {exception.Message}");
            }
        }
    }

    public bool HasSave(int slotNumber)
    {
        if (Instance != null && Instance != this)
            return Instance.HasSave(slotNumber);

        return Read(slotNumber) != null;
    }

    /// <summary>Read a slot, load its saved scene, then restore player and inventory.</summary>
    public void LoadFromSlot(int slotNumber)
    {
        if (Instance != null && Instance != this)
        {
            Instance.LoadFromSlot(slotNumber);
            return;
        }

        SaveData data = Read(slotNumber);
        if (data == null)
            return;

        ClearTransitionInventory();

        if (!Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            Debug.LogError($"Scene '{data.sceneName}' tidak tersedia dalam Build Settings.");
            return;
        }

        pendingLoad = data;
        Time.timeScale = 1f;

        if (SceneManager.GetActiveScene().name == data.sceneName)
        {
            StartCoroutine(RestoreAfterSceneReady());
            return;
        }

        waitingForSceneLoad = true;
        if (!LoadingSceneManager.LoadTargetScene(data.sceneName))
        {
            waitingForSceneLoad = false;
            pendingLoad = null;
        }
    }

    // Keep this method so old serialized Inspector callbacks remain valid,
    // but block them because they do not identify which slot was clicked.
    public void SaveGame()
    {
        Debug.LogWarning("Callback SaveGame lama tidak menentukan slot. Hubungkan tombol ke Create(1), Create(2), atau Create(3).");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // The loading scene is only an intermediate screen. Scene-local save
        // and inventory restoration must wait for the requested destination.
        if (scene.name == "LoadingScreen")
            return;

        if (waitingForSceneLoad && pendingLoad != null && scene.name == pendingLoad.sceneName)
        {
            waitingForSceneLoad = false;
            StartCoroutine(RestoreAfterSceneReady());
        }
        else if (hasTransitionInventory || hasTransitionObjectiveProgress)
        {
            StartCoroutine(RestoreTransitionStateAfterSceneReady());
        }
    }

    /// <summary>Cache scene-local inventory and objective state before a scene is replaced.</summary>
    public void CacheInventoryForSceneTransition()
    {
        if (Instance != null && Instance != this)
        {
            Instance.CacheInventoryForSceneTransition();
            return;
        }

        InventoryController inventory = FindObjectOfType<InventoryController>();
        if (inventory != null)
        {
            transitionInventory = new List<InventorySaveData>(inventory.GetInventoryItems());
            hasTransitionInventory = true;
        }

        ObjectiveManager objectiveManager = FindObjectOfType<ObjectiveManager>();
        if (objectiveManager != null)
        {
            transitionObjectiveProgress = objectiveManager.CaptureProgress();
            hasTransitionObjectiveProgress = true;
        }

        if (inventory == null && objectiveManager == null)
            Debug.LogWarning("InventoryController dan ObjectiveManager tidak ditemukan; tidak ada progress scene-local untuk dibawa.");
    }

    public void ClearTransitionInventory()
    {
        if (Instance != null && Instance != this)
        {
            Instance.ClearTransitionInventory();
            return;
        }

        transitionInventory = null;
        hasTransitionInventory = false;
        transitionObjectiveProgress = null;
        hasTransitionObjectiveProgress = false;
    }

    private IEnumerator RestoreTransitionStateAfterSceneReady()
    {
        yield return null;
        yield return null;

        if (hasTransitionInventory && transitionInventory != null)
        {
            InventoryController inventory = FindObjectOfType<InventoryController>();
            if (inventory != null)
            {
                inventory.SetInventoryItem(transitionInventory);
                transitionInventory = null;
                hasTransitionInventory = false;
            }
        }

        if (hasTransitionObjectiveProgress && transitionObjectiveProgress != null)
        {
            ObjectiveManager objectiveManager = FindObjectOfType<ObjectiveManager>();
            if (objectiveManager != null)
            {
                objectiveManager.RestoreProgress(transitionObjectiveProgress);
                transitionObjectiveProgress = null;
                hasTransitionObjectiveProgress = false;
            }
        }
    }

    private IEnumerator RestoreAfterSceneReady()
    {
        // Let scene objects run Awake/Start and initialize their scene-local
        // references before restoring data.
        yield return null;
        yield return null;

        if (pendingLoad == null)
            yield break;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Objek dengan tag Player tidak ditemukan; posisi save tidak dapat dipulihkan.");
            pendingLoad = null;
            yield break;
        }

        player.transform.position = pendingLoad.playerPosition;

        InventoryController inventory = FindObjectOfType<InventoryController>();
        if (inventory == null)
        {
            Debug.LogWarning("InventoryController aktif tidak ditemukan; item inventory tidak dipulihkan.");
        }
        else
        {
            inventory.SetInventoryItem(pendingLoad.inventorySaveData);
        }

        ObjectiveManager objectiveManager = FindObjectOfType<ObjectiveManager>();
        if (objectiveManager == null)
        {
            transitionObjectiveProgress = CopyObjectiveProgress(pendingLoad.objectiveSaveData);
            hasTransitionObjectiveProgress = true;
        }
        else
        {
            objectiveManager.RestoreProgress(pendingLoad.objectiveSaveData);
        }

        pendingLoad = null;
    }

    private SaveData CaptureCurrentGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Objek dengan tag Player tidak ditemukan. Save dibatalkan.");
            return null;
        }

        InventoryController inventory = FindObjectOfType<InventoryController>();
        if (inventory == null)
        {
            Debug.LogError("InventoryController aktif tidak ditemukan. Save dibatalkan.");
            return null;
        }

        ObjectiveManager objectiveManager = FindObjectOfType<ObjectiveManager>();
        ObjectiveSaveData objectiveProgress = objectiveManager != null
            ? objectiveManager.CaptureProgress()
            : CopyObjectiveProgress(transitionObjectiveProgress);

        return new SaveData
        {
            sceneName = SceneManager.GetActiveScene().name,
            playerPosition = player.transform.position,
            inventorySaveData = inventory.GetInventoryItems(),
            saveDate = DateTime.Now.ToString("o"),
            objectiveSaveData = objectiveProgress ?? new ObjectiveSaveData(),
            // Project currently has no playtime tracking system.
            playTime = 0f
        };
    }

    private bool WriteSave(string path, SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(path, json);
            SlotsChanged?.Invoke();
            Debug.Log($"Save berhasil ditulis: {path}");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Gagal menyimpan data: {exception.Message}");
            return false;
        }
    }

    private string GetSlotPath(int slotNumber)
    {
        return Path.Combine(Application.persistentDataPath, $"SaveSlot{slotNumber}.json");
    }

    private bool IsValidSlot(int slotNumber)
    {
        if (slotNumber >= MinimumSlot && slotNumber <= MaximumSlot)
            return true;

        Debug.LogWarning("Nomor save slot harus 1, 2, atau 3.");
        return false;
    }

    private bool IsValidSaveData(SaveData data)
    {
        return data != null && !string.IsNullOrWhiteSpace(data.sceneName);
    }

    private ObjectiveSaveData CopyObjectiveProgress(ObjectiveSaveData progress)
    {
        if (progress == null)
            return new ObjectiveSaveData();

        return new ObjectiveSaveData
        {
            collectedRemnants = progress.collectedRemnants,
            checkpointCompleted = progress.checkpointCompleted
        };
    }
}
