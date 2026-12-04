using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsAnimList : MonoBehaviour
{
    public Sprite[] sprites;

    private int spriteIndex = 1;

    void Start()
    {
        StartCoroutine(AnimTime());
    }

    void Update()
    {
        if (spriteIndex < sprites.Length)
        {
            GetComponent<SpriteRenderer>().sprite = sprites[spriteIndex];
        }
        else if (spriteIndex >= sprites.Length)
        {
            spriteIndex = 1;
        }
    }

    IEnumerator AnimTime()
    {
        yield return new WaitForSeconds(0.05f);
        while (true)
        {
            spriteIndex++;
            yield return new WaitForSeconds(0.05f);
        }
    }
}
