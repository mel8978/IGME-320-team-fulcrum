using System.Collections;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using DG.Tweening;


enum ItemsEnum
{
    CLOTH = 0,
    BASIL = 1,
    GOGGLES = 2,
    HAMMER = 3,
    LOCKET = 4,
    YARN = 5,
    CHEESE = 6,
    PERFUME = 7,
    SPOON = 8,
    BOTTLE = 9
}

public class Dialogue : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI textComponent;
    [SerializeField]
    TextMeshProUGUI nameLabel;
    [SerializeField]
    string[] lines;
    [SerializeField]
    Item[] items;
    [SerializeField]
    float textSpeed;

    public CharacterSprite brunSprite;
    public CharacterSprite ryderSprite;
    public CharacterSprite widSprite;
    
    public bool demoOver; // for tracking demo progress

    string characterTag;
    
    int brunCount;
    bool givenCloth = false;
    bool givenHerb = false;

    int ryderCount;
    bool givenYarn = false;
    bool givenGoggles = false;

    int widowCount;
    bool givenLocket = false;
    bool givenPerfume = false;
    
    [SerializeField]
    PickUpItem itemScript;
    [SerializeField]
    InventoryManager inv;

    [SerializeField]
    LayerMask npcLayer;
    [SerializeField]
    Camera playerCamera;

    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        demoOver = false;
        brunCount = 0;
        ryderCount = 0;
        widowCount = 0;
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    public void PressDialogue(InputAction.CallbackContext context)
    {
        Ray raycast = playerCamera.ScreenPointToRay(Mouse.current.position.value);
        RaycastHit hit;

        if (context.performed && Physics.Raycast(raycast, out hit, 20, npcLayer))
        {
            if(gameObject.activeSelf)
            {
                if (textComponent.text == lines[index])
                {
                    NextLine();
                }
                else
                {
                    StopAllCoroutines();
                    textComponent.text = lines[index];
                }
            }
            else
            {
                if (demoOver) { return; } // Don't allow dialogue if demo is over

                if (hit.collider.gameObject.tag == "Brunhilde")
                {
                    characterTag = "Brunhilde";
                }
                else if(hit.collider.gameObject.tag == "DragonRider")
                {
                    characterTag = "DragonRider";
                }
                else if(hit.collider.gameObject.tag == "Widowna")
                {
                    characterTag = "Widowna";
                }
                StartDialogue();
            }
        }

    }

    void StartDialogue()
    {
        index = 0;
        textComponent.text = string.Empty;

        if (characterTag == "Brunhilde")
        {
            //First item interactions
            if (!givenCloth)
            {
                if (brunCount == 0)
                {
                    lines = new[] { "Hey, could ya help a girl out?", "I am in dire need of something for my tent!", "Perhaps someone around here has what I need, if you could find it." };
                }
                else if (inv.FindItem("Red Cloth"))
                {
                    lines = new[] { "Yes! This'll do nicely, just the size that I need too!", "You're really helping a girl out.", "Here, take this for your troubles.", "<i>Brunhilde hands you a pretty locket.</i>" };
                    givenCloth = true;
                    Item locket = items[((int)ItemsEnum.LOCKET)];
                    inv.AddItem(locket);
                    brunCount = 0;
                }
                else if(inv.FindItem("Cheese"))
                {
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "Hmm... This'll do, I guess.", "Remind me not to ask you for anything though.", "<i>This does not help Brunhilde in any way, but she thinks it is cool.</i>", "You can have this, I guess.", "<i>Brunhilde gives you a pretty (cheap) locket. It seems she just wants to get back to her work.</i>" };
                    givenCloth = true;
                    Item locket = items[((int)ItemsEnum.LOCKET)];
                    inv.AddItem(locket);
                    brunCount = 0;
                }
                else
                {
                    lines = new[] { "Wow! This is...", "Not what I asked for? I don't need this man, you can take it back.", "<i>Brunhilde seems extremely confused.</i>" };
                }
                
            }
            //Second Item Interactions
            else if (givenCloth)
            {
                if (brunCount == 0)
                {
                    //Ask for item
                    lines = new[] { "" };
                }
                if (inv.FindItem("Dried Herbs"))
                {
                    //use <i></i> to italicize text - describe item given by character
                    lines = new[] { "" };
                    givenCloth = true;
                }
                else if (inv.FindItem("Spoon"))
                {
                    //Only half satisfied - neutral trade
                    lines = new[] { "" };
                    givenCloth = true;
                }
                else
                {
                    //Wrong item
                    lines = new[] { "Wow! This is...", "Not what I asked for? I don't need this man, you can take it back.", "<i>Brunhilde seems extremely confused.</i>" };
                }
            }
            nameLabel.text = "Brunhilde";
            brunCount++;
        }
        else if (characterTag == "DragonRider")
        {
            //First item - yarn
            if(!givenYarn)
            {
                
                if (ryderCount == 0)
                {
                    lines = new[] { "Yo, I'm Ryder the Dragon!", "I need some yarn to fix my jacket. I heard one of the tents around here sells things of that sort..." };
                }
                if (inv.FindItem("Ball of Silk"))
                {
                    lines = new[] { "" };
                    givenYarn = true;
                    //I don't know what ryder gives
                    //Item yarn = items[((int)ItemsEnum.YARN)];
                    //inv.AddItem(yarn);
                    ryderCount = 0;
                }
                //Can change
                else if (inv.FindItem("Spoon"))
                {
                    lines = new[] { "" };
                    givenYarn = true;
                    //I don't know what ryder gives
                    //Item yarn = items[((int)ItemsEnum.YARN)];
                    //inv.AddItem(yarn);
                    ryderCount = 0;
                }
                else
                {
                    lines = new[] { "Not what I wanted!!!!!" };
                }
            }
            //Second Item - Goggles
            else if (givenYarn)
            {
                if (ryderCount == 0)
                {
                    lines = new[] { "Yo, I'm Ryder the Dragon!", "I need some yarn to fix my jacket. I heard one of the tents around here sells things of that sort..." };
                }
                if (inv.FindItem("Goggles"))
                {
                    lines = new[] { "" };
                    givenGoggles = true;
                    //I don't know what ryder gives
                    //Item yarn = items[((int)ItemsEnum.YARN)];
                    //inv.AddItem(yarn);
                    ryderCount = 0;
                }
                //Can change
                else if (inv.FindItem("Hammer"))
                {
                    lines = new[] { "" };
                    givenGoggles = true;
                    //I don't know what ryder gives
                    //Item yarn = items[((int)ItemsEnum.YARN)];
                    //inv.AddItem(yarn);
                    ryderCount = 0;
                }
                else
                {
                    lines = new[] { "Not what I wanted!!!!!" };
                }
            }
            ryderCount++;
            nameLabel.text = "Ryder(Dragon)";
        }
        else if (characterTag == "Widowna")
        {
            //Item 1 - Locket
            if (!givenLocket)
            {
                if (widowCount == 0)
                {
                    lines = new[] { "You look like you know what a lady wants. I知 desperate to expand my Jewelry collection, and would love a new vintage centerpiece.", "If you find one for me, I promise I値l make it worth your while. " };
                }
                if (inv.FindItem("Locket"))
                {
                    lines = new[] { "Oh my! This is perfect!", "I knew you had a good eye when I saw you, now for that reward�" };
                    givenLocket = true;
                    Item yarn = items[((int)ItemsEnum.YARN)];
                    inv.AddItem(yarn);
                    widowCount = 0;
                }
                else if (inv.FindItem("Cheese"))
                {
                    lines = new[] { "Hmm... This'll do, I guess.", "Remind me not to ask you for anything though.", "<i>This does not help Brunhilde in any way, but she thinks it is cool.</i>", "You can have this, I guess.", "<i>Brunhilde gives you a pretty (cheap) locket. It seems she just wants to get back to her work.</i>" };
                    givenLocket = true;
                    Item yarn = items[((int)ItemsEnum.YARN)];
                    inv.AddItem(yarn);
                    widowCount = 0;
                }
                else
                {
                    lines = new[] { "Take your time darling, I値l be waiting." };
                }
            }
            //Item 2 - Perfume
            else if (givenLocket)
            {
                if (widowCount == 0)
                {
                    //Ask for item
                    lines = new[] { "" };
                }
                if (inv.FindItem("Perfume"))
                {
                    //Good item dialogue
                    //If you want her to give an item just copy
                    //Item yarn = items[((int)ItemsEnum.YARN)];
                    //inv.AddItem(yarn);
                    //but change yarn to whatever item it is
                    lines = new[] { "" };
                    givenPerfume = true;
                }
                //Can change
                else if (inv.FindItem("Cheese"))
                {
                    //Alt item dialogue
                    //Change find item call to whatever the neutral item should be
                    //Also do the above code for giving an item
                    lines = new[] { "" };
                    givenLocket = true;
                }
                else
                {
                    lines = new[] { "Take your time darling, I値l be waiting." };
                }
            }
            widowCount++;
            nameLabel.text = "Widowna";
        }

        gameObject.SetActive(true);
        PopupMenu.openMenus++;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            PopupMenu.openMenus--;
            gameObject.SetActive(false);
        }
    }
}
