using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public Sprite[] sprites;
    public Image sprite;

    public void MouseHover()
    {
        sprite.sprite = sprites[1];
    }

    public void MouseExit()
    {
        sprite.sprite = sprites[0];
    }

    public virtual void MouseClick()
    {
        Debug.Log("Método por defecto.");
    }
}
