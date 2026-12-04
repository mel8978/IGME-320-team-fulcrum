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
    int brunTrades = 0;
    

    int ryderCount;
    int ryderTrades = 0;
    

    int widowCount;
    int widowTrades = 0;
    
    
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

        if (inv.InventoryMenu.activeSelf)
        {
            return;
        }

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
                else if (hit.collider.gameObject.tag == "Widowna")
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
            //TODO: make this a switch statement
            if (brunTrades == 0)
            {
                if (brunCount == 0)
                {
                    lines = new[] { "Hey, could ya help a girl out?", "I am in dire need of some glass! I don't have enough to make an order for my client.", "Look, I dunno if you'll find anything, but could ya let me know if you find some glass?" };
                }
                else if (inv.FindItem("Glass Bottle"))
                {
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Happy;
                    lines = new[] { "Yes! This'll do nicely, just the size that I need too!", "You're really helping a girl out.", "Here, take this for your troubles.", "<i>Brunhilde hands you a bundle of cloth.</i>" };
                    brunCount = 0;
                    brunTrades++;
                    Item cloth = items[((int)ItemsEnum.CLOTH)];
                    inv.UseItem("Glass Bottle");
                    inv.AddItem(cloth);
                }
                else if (inv.FindItem("Goggles"))
                {
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "Hmm... This'll do, I guess.", "Look, I'll give ya props for even finding these. No clue where you stumbled on 'em.", "<i>Brunhilde frowns to herself. She'll have to give her client something a bit smaller than expected.</i>", "Here, take this for your troubles.", "<i>Brunhilde hands you some yarn, then turns back to her work.</i>" };
                    brunCount = 0;
                    brunTrades++;
                    Debug.Log(brunTrades);
                    Item yarn = items[((int)ItemsEnum.YARN)];
                    inv.UseItem("Goggles");
                    inv.AddItem(yarn);
                }
                else if (inv.FindItem("") || inv.FindItem("Locket"))
                {
                    // do nothing and it will play the same thing as 0
                    Debug.Log("nothing found 1");
                    lines = new[] { "Hey, could ya help a girl out?", "I am in dire need of some glass! I don't have enough to make an order for my client.", "Look, I dunno if you'll find anything, but could ya let me know if you find some glass?" };
                }
                else
                {
                    Debug.Log("error 1");
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Shocked;
                    lines = new[] { "Wow! This is...", "I'll level with you, I've got no clue what to do with this.", "Here, you can take it back.", "<i>Brunhilde seems extremely confused.</i>" };
                }
                
            }
            //Second Item Interactions
            else if (brunTrades == 1)
            {
                if (brunCount == 0)
                {
                    //Ask for item
                    lines = new[] { "Hey, I hate to do this, but ya mind if I ask for another favor?", "See, I got another client who wants a sword.", "But not just any sword. I'm talking one that wards demons.", "Not gonna lie... it sounds pretty awesome.", "Anyways, I'm just shy of the metal I need. If you can get some, that would help a ton." };
                }
                if (inv.FindItem("Locket"))
                {
                    //use <i></i> to italicize text - describe item given by character
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Happy;
                    lines = new[] { "Hey, that's just what I needed!", "The silver in here should be perfect for fighting of demons. Think I heard something like that, anyways.", "Thanks for everything. Feel free to stop by here anythime.", "<i>Brunhilde gives you a warm smile. You've made a special connection today.</i>" };
                    inv.UseItem("Locket");
                    brunCount = 0;
                    demoOver = true;
                }
                else if (inv.FindItem("Spoon"))
                {
                    //Only half satisfied - neutral trade
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "Nice! That's a good amount of metal, right there.", "Not sure how it'll ward demons though... eh, I'm sure I can think of a lie.", "Thanls again!", "<i>Brunhilde waves, before once again turning back to her work. You want to stick around, but you'd rather not break her focus.</i>" };
                    inv.UseItem("Spoon");
                    brunCount = 0;
                    demoOver = true;
                }
                else if (inv.FindItem("") || inv.FindItem("Red Cloth"))
                {
                    // do nothing and it will play the same thing as 0
                    Debug.Log("nothing found 2");
                    lines = new[] { "Hey, I hate to do this, but ya mind if I ask for another favor?", "See, I got another client who wants a sword.", "But not just any sword. I'm talking one that wards demons.", "Not gonna lie... it sounds pretty awesome.", "Anyways, I'm just shy of the metal I need. If you can get some, that would help a ton." };

                }
                else
                {
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Shocked;
                    lines = new[] { "Wow! This is...", "I'll level with you, I've got no clue what to do with this.", "Here, you can take it back.", "<i>Brunhilde seems extremely confused.</i>" };
                }
            }
            nameLabel.text = "Brunhilde";
            brunCount++;
        }
        else if (characterTag == "DragonRider")
        {
            //First item - yarn
            if(ryderTrades == 0)
            {
                
                if (ryderCount == 0)
                {
                    lines = new[] { "Yo, I'm Ryder. Ryder the Dragon.", "But that awestruck look on your face tells me you already knew that.", "Don't worry, I get that a lot. I'm used to it. No big.", "But look, even a guy like me has problems... I've been having trouble seeing while piloting lately.", "Really wish I had something to help me. Oh well." };
                }
                if (inv.FindItem("Goggles"))
                {
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Happy;
                    lines = new[] { "Sweet! This is what I'm talkin' about.", "Yo, how did you know these goggles would totally fit my style??", "Hey, you scratch my back, I scratch yours.", "I found this thing on the ground. Seems like it could be useful to the right person.", "<i>Ryder hands you a locket.</i>" };
                    ryderTrades++;
                    Item locket = items[((int)ItemsEnum.LOCKET)];
                    inv.UseItem("Goggles");
                    inv.AddItem(locket);
                    ryderCount = 0;
                }
                //Can change
                else if (inv.FindItem("Glass Bottle"))
                {
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Shocked;
                    lines = new[] { "What's this?", "Wait, hold up. I think I see what you were thinking.", "Yeahh, the gears are turning. This bottle totally works as a lens! It could be a telescope or somethig.", "It's a bit ugly though.", "Whatever. I appreciate the thought. Here, take this spoon I found as thanks.", "<i>Ryder drops a spoon in your hands.</i>" };
                    ryderTrades++;
                    Item spoon = items[((int)ItemsEnum.SPOON)];
                    inv.UseItem("Glass Bottle");
                    inv.AddItem(spoon);
                    ryderCount = 0;
                }
                else if (inv.FindItem("") || inv.FindItem("Red Cloth"))
                {
                    // do nothing and it will play the same thing as 0
                    lines = new[] { "Yo, I'm Ryder. Ryder the Dragon.", "But that awestruck look on your face tells me you already knew that.", "Don't worry, I get that a lot. I'm used to it. No big.", "But look, even a guy like me has problems... I've been having trouble seeing while piloting lately.", "Really wish I had something to help me. Oh well." };
                }
                else
                {
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "Huh!? Don't waste my time with that." };
                }
            }
            //Second Item - Goggles
            else if (ryderTrades == 1)
            {
                if (ryderCount == 0)
                {
                    lines = new[] { "Hey, I really appreciate you doing me a solid earlier.", "Honestly, this day would be perfect, but I totally tore a hole in my coat.", "Wish I had something to patch it up here, but all my stuff is back at my place.", "Look, just because I'm a pilot doesn't mean I can fly there this instant! I've got responsibilities or whatever here." };
                }
                if (inv.FindItem("Red Cloth"))
                {
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Happy;
                    lines = new[] { "Yes!!", "See, this is why we make such a good team. I'm the ideas guy, and you're the one who gets the job done.", "I can't thank you enough, seriously. Can't have the fans seeing me all cold and chilly.", "Actually, you know what? I should treat you to lunch sometime. I gotta spend more time with cool people like you.", "Trust me, when you get this famous, chill people are rare.", "<i>Ryder gives you a grin and a shrug. Looks like you might be part of this celebrity's inner circle.</i>" };
                    inv.UseItem("Red Cloth");
                    ryderCount = 0;
                    demoOver = true;
                }
                //Can change
                else if (inv.FindItem("Ball of Yarn"))
                {
                    lines = new[] { "Oh, I bet I could fix something up with that.", "Not my coat though, not enough string. But it's still good to have on hand.", "Hey, thanks for everything you've done for me today. I appreciate it, really.", "<i>Ryder quickly turns away, as if he didn't have the time to stick around.</i>" };
                    inv.UseItem("Ball of Yarn");
                    ryderCount = 0;
                    demoOver = true;
                }
                else if (inv.FindItem("") || inv.FindItem("Locket"))
                {
                    // do nothing and it will play the same thing as 0
                    lines = new[] { "Hey, I really appreciate you doing me a solid earlier.", "Honestly, this day would be perfect, but I totally tore a hole in my coat.", "Wish I had something to patch it up here, but all my stuff is back at my place.", "Look, just because I'm a pilot doen't mean I can fly there this instant! I've got responsibilities or whatever here." };
                }
                else
                {
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "Huh!? Don't waste my time with that." };
                }
            }
            ryderCount++;
            nameLabel.text = "Ryder(Dragon)";
        }
        else if (characterTag == "Widowna")
        {
            //Item 1 - Locket
            if (widowTrades == 0)
            {
                Debug.Log(widowCount);
                if (widowCount == 0)
                {
                    lines = new[] { "You look like you know what a lady wants. Im desperate to expand my wardrobe, and would love a new vintage centerpiece.", "Do let me know if you find yourself in posession of such a piece." };
                }
                else if (inv.FindItem("Locket"))
                {
                    widSprite.currentEmotion = CharacterSprite.Emotion.Happy;
                    lines = new[] { "Oh my! This is perfect!", "I knew you had a good eye when I saw you. I'm ever so grateful.", "<i>Widowna smiles at you with a sparkle in her eyes.</i>" };
                    inv.UseItem("Locket");
                    widowCount = 0;
                    demoOver = true;
                }
                else if (inv.FindItem("Red Cloth"))
                {
                    widSprite.currentEmotion = CharacterSprite.Emotion.Annoyed;
                    lines = new[] { "This is certainly eye-catching.", "I'm rather fond of the pattern, but my seamstress will have to get to work making something werable out of this.", "Oh! Don't take that the wrong way. I'm truly thankful you found this for me.", "<i>Widowna nods politely. You get the impression it's time to leave her tent.</i>" };
                    inv.UseItem("Red Cloth");
                    widowCount = 0;
                    demoOver = true;
                }
                else if (inv.FindItem(""))
                {
                    lines = new[] { "You look like you know what a lady wants. Im desperate to expand my wardrobe, and would love a new vintage centerpiece.", "Do let me know if you find yourself in posession of such a piece." };
                }
                else
                {
                    lines = new[] { "Take your time darling, Ill be waiting." };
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
            switch (characterTag)
            {
                case "Brunhilde":
                    brunSprite.currentEmotion = CharacterSprite.Emotion.Default;
                    break;
                case "DragonRider":
                    ryderSprite.currentEmotion = CharacterSprite.Emotion.Default;
                    break;
                case "Widowna":
                    widSprite.currentEmotion = CharacterSprite.Emotion.Default;
                    break;
            }
            PopupMenu.openMenus--;
            gameObject.SetActive(false);
        }
    }
}
