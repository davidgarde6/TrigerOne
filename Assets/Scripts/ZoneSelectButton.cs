using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoneSelectButton : MainMenuButtons
{
    public int levelIndex;

    public override void MouseClick()
    {
        sprite.sprite = sprites[0];
        UIManager.Instance.StartGame(levelIndex);
    }
}
