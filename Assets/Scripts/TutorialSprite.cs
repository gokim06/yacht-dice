using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSprite : MonoBehaviour
{
    [SerializeField]
    Sprite[] TutorialImages = new Sprite[9];
    SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        spriteRenderer.sprite = TutorialImages[TutorialButton.TutorialNum - 1];
    }
}
