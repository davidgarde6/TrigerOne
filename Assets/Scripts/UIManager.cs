using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    private bool selected;
    private int charactedSelected;
    private float waitTime = 2f;

    [Header("Interfaces:")]
    [SerializeField] private GameObject mainMenuUI;
    [SerializeField] private GameObject playerSelectUI;
    [SerializeField] private GameObject settingsUI;
    [SerializeField] private GameObject creditsUI;
    [SerializeField] private GameObject exitUI;
    [SerializeField] private GameObject mapUI;
    [SerializeField] private GameObject inGameUI;
    [SerializeField] private GameObject gameOverUI;

    [Header("Settings Info:")]
    [SerializeField] private TextMeshProUGUI musicVolume;
    [SerializeField] private TextMeshProUGUI soundFXVolume;

    [Header("Player Health Info:")]
    [SerializeField] private Image playerHealthBar;
    [SerializeField] private TextMeshProUGUI playerHealthText;


    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(this);
        }
    }

    void Update()
    {
        if (selected)
        {
            if(waitTime <= 0)
            {
                ShowMapUI();
            }
            else
            {
                waitTime -= Time.deltaTime;
            }
        }
    }

    public bool GetSelected() { return selected; }

    public void CharacterSelected(int factionIndex)
    {
        charactedSelected = factionIndex;
        selected = true;
    }

    public void UpdatePlayerHealthBar(float playerHealth, float playerMaxHealth)
    {
        playerHealthBar.fillAmount = playerHealth / playerMaxHealth;
        playerHealthText.text = playerHealth.ToString();
    }

    public void ShowSettingsMenu()
    {
        settingsUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void ShowCreditsMenu()
    {
        creditsUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void ShowExitMenu()
    {
        exitUI.SetActive(true);
    }

    public void ShowPlayerSelect()
    {
        playerSelectUI.SetActive(true);
        mainMenuUI.SetActive(false);
    }

    public void ShowMapUI()
    {
        playerSelectUI.SetActive(false);
        selected = false;
        waitTime = 2f;
        mapUI.SetActive(true);
    }

    public void ShowInGameUI()
    {
        mapUI.SetActive(false);
        inGameUI.SetActive(true);
    }

    public void ShowGameOverScreen()
    {
        gameOverUI.SetActive(true);
    }

    public void BackToMainMenu()
    {
        SceneHandler.Instance.StartScene(0);
        Destroy(gameObject);
    }

    public void StartGame(int sceneIndex)
    {
        SceneHandler.Instance.StartScene(sceneIndex);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void CloseWarning()
    {
        exitUI.SetActive(false);
    }

    public void CloseSettings()
    {
        SoundManager.Instance.ReturnValues();
        settingsUI.SetActive(false);
        creditsUI.SetActive(false);
        mainMenuUI.SetActive(true);
    }

    public void SaveSettings()
    {
        SoundManager.Instance.ConfirmChanges();
        CloseSettings();
    }

    public void ResetSettings()
    {
        SoundManager.Instance.ResetSliders();
    }

    public void StartMainMenuAnimation()
    {
        for(int i = 1; i < mainMenuUI.transform.childCount; i++)
        {
            mainMenuUI.transform.GetChild(i).GetComponent<Animator>().Play("Show");
        }

        SoundManager.Instance.PlayMusic(0);
    }

    public void UpdateSoundFXText()
    {
        soundFXVolume.text = SoundManager.Instance.GetSoundValue().ToString();
    }
    
    public void UpdateMusicText()
    {
        musicVolume.text = SoundManager.Instance.GetMusicValue().ToString();
    }

    public int GetSelectedCharacter()
    {
        return charactedSelected;
    }
}
