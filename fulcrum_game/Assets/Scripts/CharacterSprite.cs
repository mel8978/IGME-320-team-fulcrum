using UnityEngine;
using DG.Tweening;

public class CharacterSprite : MonoBehaviour
{
    public enum Emotion { Default, Shocked, Annoyed, Happy}

    public Emotion currentEmotion;
    private Emotion prevEmotion = Emotion.Default;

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
        if(currentEmotion != prevEmotion)
        {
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
            transform.DOPunchPosition(Vector3.up * 0.3f, 0.5f, 1, 0);
        }

        prevEmotion = currentEmotion;
    }
}
