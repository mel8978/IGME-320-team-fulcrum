using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    [SerializeField]
    private string itemName;
    [SerializeField]
    private int quantity;
    [SerializeField]
    private Sprite sprite;
    [TextArea]
    [SerializeField]
    private string itemDescription;
    [SerializeField]
    LayerMask itemLayer;
    [SerializeField]
    LayerMask npcLayer;
    [SerializeField]
    Camera thisCamera;

    public string ItemName { get => itemName; }
    public int Quantity { get => quantity; }
    public Sprite Sprite { get => sprite; set => sprite = value; }
    public string ItemDescription { get => itemDescription; set => itemDescription = value; }

    private InventoryManager inventoryManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Canceled)
        {
            Ray raycast = thisCamera.ScreenPointToRay(Mouse.current.position.value);
            RaycastHit hit;

            //transform.position, transform.forward
            if (Physics.Raycast(raycast, out hit, 20, itemLayer))
            {
                GameObject obj = hit.collider.gameObject;
                Debug.Log("Hit Item " + obj.name);
                //
                // For some reason using this item's itemName, Sprite, and ItemDescription gives you
                // those values from Cheese only.
                //
                // So instead we get those values from the raycast hit object itself, which is
                // always right.
                //
                Item targetItem = obj.GetComponent<Item>();
                inventoryManager.AddItem(targetItem.ItemName, 1, targetItem.Sprite, targetItem.ItemDescription);
                obj.SetActive(false);
            }
        }

    }
}
