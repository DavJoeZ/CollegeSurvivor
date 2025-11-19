using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Main Menu")]
    [SerializeField] private GameObject MainMenu;
    [SerializeField] private GameObject ShopMenu;
    [SerializeField] private GameObject SettingMenu;
    [SerializeField] private GameObject Credit;
    [SerializeField] private GameObject ExitMenu;

    [Header("Starting Game")]
    [SerializeField] private GameObject CharacterSelection;
    [SerializeField] private GameObject AreaSelection;

    [Header("Setting")]
    [SerializeField] private GameObject soundSetting;
    [SerializeField] private GameObject instruction;

    private void Awake()
    {
        CharacterSelection.SetActive(false);
        AreaSelection.SetActive(false);
        ShopMenu.SetActive(false);
        SettingMenu.SetActive(false);
        soundSetting.SetActive(false);
        instruction.SetActive(false);
        Credit.SetActive(false);
        ExitMenu.SetActive(false);
        if (!MainMenu.activeSelf)
        {
            MainMenu.SetActive(true);
        }
        AudioManager.Instance.PlayMusic("Theme");
    }
    public void GoToSelectCharacter()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(false);
        CharacterSelection.SetActive(true);
    }

    public void GoToSelectStage()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        CharacterSelection.SetActive(false);
        AreaSelection.SetActive(true);
    }

    public void BackToSelectCharacter()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        AreaSelection.SetActive(false);
        CharacterSelection.SetActive(true);
    }

    public void BackToMainMenu()
    {
        if (CharacterSelection.activeSelf)
        {
            CharacterSelection.SetActive(false);
        }
        if (ShopMenu.activeSelf)
        {
            ShopMenu.SetActive(false);
        }
        if (SettingMenu.activeSelf)
        {
            SettingMenu.SetActive(false);
        }
        if (ExitMenu.activeSelf)
        {
            ExitMenu.SetActive(false);
        }
        if (Credit.activeSelf)
        {
            Credit.SetActive(false);
        }
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(true);
    }

    public void GoToShop()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(false);
        ShopMenu.SetActive(true);
    }

    public void GoToSetting()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(false);
        SettingMenu.SetActive(true);
        soundSetting.SetActive(true);
        instruction.SetActive(false);
    }

    public void GoToSoundSetting()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        soundSetting.SetActive(true);
        instruction.SetActive(false);
    }

    public void GoToInstruction()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        soundSetting.SetActive(false);
        instruction.SetActive(true);
    }

    public void GoToCredit()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(false);
        Credit.SetActive(true);
    }

    public void GoToExitGame()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        MainMenu.SetActive(false);
        ExitMenu.SetActive(true);
    }

    public void TrueExitGame()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        Application.Quit();
    }
    public void SceneChange()
    {
        AudioManager.Instance.PlaySFX("ButtonClick");
        SceneManager.LoadScene(AreaSelector.currentSelection.StagePath);
        Time.timeScale = 1f;
    }
}
