using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    // item data
    public string itemName;
    public int quantity;
    public Sprite itemSprite;
    public bool isFull;
    public string itemDescription;
    public Sprite emptySprite;
    // item slot
    [SerializeField]
    private Image itemImage;

    public Image ItemDescriptionImage;
    public TMP_Text ItemNameText;
    public TMP_Text ItemDescriptionText;

    public GameObject selectedShader;
    public bool thisItemSelected;

    [SerializeField]
    private InventoryManager inventoryManager;

    void Start()
    {

    }
    public void AddItem(string itemName, int quantity, Sprite itemSprite, string itemDescription)
    {
        Debug.Log("ItemSlot.AddItem");
        this.itemName = itemName;
        this.quantity = quantity;
        this.itemSprite = itemSprite;
        this.itemDescription = itemDescription;
        this.isFull = true;

        itemImage.sprite = itemSprite;

        // placeholder
        //thisItemSelected = true;  // <- this causes a bug!
        ItemNameText.text = itemName;
        ItemDescriptionText.text = itemDescription;
        ItemDescriptionImage.sprite = itemSprite;
        if (ItemDescriptionImage.sprite == null)
            ItemDescriptionImage.sprite = emptySprite;  
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }    
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    public void OnLeftClick()
    {

        inventoryManager.DeselectAllSlots();
        selectedShader.SetActive(true);
        thisItemSelected = true;
        ItemNameText.text = itemName;
        ItemDescriptionText.text = itemDescription;
        ItemDescriptionImage.sprite = itemSprite;
        if (ItemDescriptionImage.sprite == null)
            ItemDescriptionImage.sprite = emptySprite;
    }

    public void OnRightClick()
    {

    }

    /// <summary>
    /// Empties this slot's data and resets its UI.
    /// </summary>
    public void ClearSlot()
    {
        itemName = "";
        quantity = 0;
        itemSprite = null;
        itemDescription = "";
        isFull = false;

        itemImage.sprite = emptySprite;
        thisItemSelected = false;
        selectedShader.SetActive(false);
        ItemNameText.text = "";
        ItemDescriptionText.text = "";
        ItemDescriptionImage.sprite = emptySprite;
    }
}
