using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitResultsScreen : MainMenuButtons
{
    public override void MouseClick()
    {
        sprite.sprite = sprites[0];
        UIManager.Instance.BackToMainMenu();
    }
}
