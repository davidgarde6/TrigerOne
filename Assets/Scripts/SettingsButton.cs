using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsButton : MainMenuButtons
{
    public override void MouseClick()
    {
        sprite.sprite = sprites[0];
        UIManager.Instance.ShowSettingsMenu();
    }
}
