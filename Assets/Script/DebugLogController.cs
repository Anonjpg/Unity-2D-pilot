using UnityEngine;
using UnityEngine.UI;

public class DebugMenuController : MonoBehaviour
{
    [Header("Debug menu")]
    public GameObject debugMenu;

    [Header("Debug actions")]
    [SerializeField] private Button giveHandgunButton;
    [SerializeField] private Button giveAmmoButton;
    [SerializeField] private Button resetPuzzleButton;
    [SerializeField] private Button unlockPuzzleButton;
    [SerializeField] private SafeUIController safePuzzle;
    [SerializeField, Min(1)] private int handgunItemID = 3;
    [SerializeField, Min(1)] private int ammoAmount = 10;

    private bool isOpen = false;

    private void Awake()
    {
        BindButton(giveHandgunButton, GiveHandgun);
        BindButton(giveAmmoButton, GiveAmmo);
        BindButton(resetPuzzleButton, ResetPuzzle);
        BindButton(unlockPuzzleButton, UnlockPuzzle);
    }

    void Start()
    {
        if (debugMenu != null)
            debugMenu.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            ToggleDebugMenu();
        }
    }

    public void ToggleDebugMenu()
    {
        if (debugMenu == null)
            return;

        isOpen = !isOpen;

        debugMenu.SetActive(isOpen);

        if (isOpen)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = true;

        }
    }

    public void GiveHandgun()
    {
        InventoryController inventory = FindInventoryController();
        ItemDictionary dictionary = FindObjectOfType<ItemDictionary>();

        if (inventory == null || dictionary == null)
        {
            Debug.LogWarning("Debug Give Handgun gagal: InventoryController atau ItemDictionary tidak ditemukan.");
            return;
        }

        bool alreadyOwned = inventory.GetInventoryItems()
            .Exists(item => item != null && item.itemID == handgunItemID);

        if (!alreadyOwned)
        {
            GameObject handgunPrefab = dictionary.GetItemPrefab(handgunItemID);
            if (handgunPrefab == null || !inventory.AddItem(handgunPrefab))
            {
                Debug.LogWarning("Debug Give Handgun gagal: prefab tidak ditemukan atau inventory penuh.");
                return;
            }
        }

        PlayerEquipment equipment = FindObjectOfType<PlayerEquipment>();
        if (equipment != null)
            equipment.EquipPistol();
        else
            Debug.LogWarning("Handgun masuk inventory, tetapi PlayerEquipment tidak ditemukan untuk equip.");
    }

    public void GiveAmmo()
    {
        AimController aimController = FindObjectOfType<AimController>();
        if (aimController == null)
        {
            Debug.LogWarning("Debug Give Ammo gagal: AimController tidak ditemukan.");
            return;
        }

        aimController.reserveAmmo += Mathf.Max(1, ammoAmount);
        aimController.UpdateAmmoUI();
    }

    public void ResetPuzzle()
    {
        SafeUIController safe = safePuzzle != null ? safePuzzle : FindObjectOfType<SafeUIController>();
        if (safe == null)
        {
            Debug.LogWarning("Debug Reset Puzzle gagal: SafeUIController tidak ada di scene ini.");
            return;
        }

        InventoryTransition inventoryTransition = FindObjectOfType<InventoryTransition>();
        if (inventoryTransition != null)
            inventoryTransition.CloseInventory();

        safe.DebugResetPuzzle();
    }

    public void UnlockPuzzle()
    {
        SafeUIController safe = safePuzzle != null ? safePuzzle : FindObjectOfType<SafeUIController>();
        if (safe == null)
        {
            Debug.LogWarning("Debug Unlock Puzzle gagal: SafeUIController tidak ada di scene ini.");
            return;
        }

        InventoryTransition inventoryTransition = FindObjectOfType<InventoryTransition>();
        if (inventoryTransition != null)
            inventoryTransition.CloseInventory();

        safe.DebugUnlockPuzzle();
    }

    private InventoryController FindInventoryController()
    {
        InventoryController[] controllers = FindObjectsOfType<InventoryController>();
        foreach (InventoryController controller in controllers)
        {
            if (controller != null && controller.inventoryPanel != null && controller.slotPrefab != null)
                return controller;
        }

        return null;
    }

    private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null)
            return;

        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }

    private void OnDestroy()
    {
        UnbindButton(giveHandgunButton, GiveHandgun);
        UnbindButton(giveAmmoButton, GiveAmmo);
        UnbindButton(resetPuzzleButton, ResetPuzzle);
        UnbindButton(unlockPuzzleButton, UnlockPuzzle);
    }

    private static void UnbindButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.RemoveListener(action);
    }
}
