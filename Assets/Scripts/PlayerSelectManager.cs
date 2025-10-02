using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerSelectManager : MonoBehaviour
{ 
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private Sprite[] characters;
    private Image sprite;
    [SerializeField] private Image character;
    public bool selected;
    public bool unlocked;
    private GameObject parent;

    void Start()
    {
        sprite = this.GetComponent<Image>();
        parent = this.transform.parent.gameObject;
    }

    public void CursorHover()
    {
        if (!unlocked) return;
        if (UIManager.Instance.GetSelected()) return;
        if (selected) return;
        character.sprite = characters[0];
        character.gameObject.SetActive(true);
    }

    public void CursorExit()
    {
        if (UIManager.Instance.GetSelected()) return;
        if (selected) return;
        sprite.sprite = sprites[1];
        character.gameObject.SetActive(false);
    }

    public void Clicked(int factionIndex)
    {
        if (!unlocked) return;
        if (UIManager.Instance.GetSelected()) return;
        for (int i = 0; i < parent.transform.childCount; i++)
        {
            parent.transform.GetChild(i).GetComponent<PlayerSelectManager>().Deselect();
        }
        selected = true;
        sprite.sprite = sprites[2];
        character.sprite = characters[1];

        UIManager.Instance.CharacterSelected(factionIndex);
    }

    public void Deselect()
    {
        selected = false;
        sprite.sprite = sprites[1];
    }
}
