using UnityEngine;
using static LookAtCamera;

public class LookAtCamera : MonoBehaviour
{
    public enum Emotion { Default, Shocked, Annoyed, Happy}

    public Emotion currentEmotion;

    public Sprite defaultSprite;
    public Sprite shockedSprite;
    public Sprite annoyedSprite;
    public Sprite happySprite;

    private SpriteRenderer spriteRenderer;

    public Transform cameraTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTransform = Camera.main.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookAtPos = cameraTransform.position;
        lookAtPos.y = transform.position.y;
        transform.LookAt(lookAtPos);

        switch (currentEmotion)
        {
            case Emotion.Default:
                spriteRenderer.sprite = defaultSprite;
                break;

            case Emotion.Shocked:
                spriteRenderer.sprite = shockedSprite;
                break;

            case Emotion.Annoyed:
                spriteRenderer.sprite = annoyedSprite;
                break;

            case Emotion.Happy:
                spriteRenderer.sprite = happySprite;
                break;
        }
    }
}
