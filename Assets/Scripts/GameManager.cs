using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Define setiap state yang ada pada game
    public enum GameState
    {
        Gameplay,
        Paused,
        GameOver,
        LevelUp
        //Reward
    }

    // Simpan State game saat ini
    public GameState currentState;
    // Simpan state gaem sebelumnya
    public GameState previousState;

    [Header("Damage Text Settings")]
    public Canvas damageTextCanvas;
    public float textFontSize = 20;
    public TMP_FontAsset textFont;
    public Camera referenceCamera;

    [Header("Gameplay UI")]
    public Image characterIcon;

    [Header("Screens")]
    public GameObject pauseScreen;
    public GameObject resultsScreen;
    public GameObject levelUpScreen;
    //public GameObject rewardScreen;
    int stackedLevelUps = 0;

    [Header("Current Stats Display")]
    public TextMeshProUGUI currentHealthDisplay;
    public TextMeshProUGUI currentRecoveryDisplay;
    public TextMeshProUGUI currentMoveSpeedDisplay;
    public TextMeshProUGUI currentMightDisplay;
    public TextMeshProUGUI currentProjectileSpeedDisplay;
    public TextMeshProUGUI currentMagnetDisplay;

    [Header("Results Screen")]
    public Image chosenCharacterImage;
    public TextMeshProUGUI chosenCharacterName;
    public TextMeshProUGUI timeSurvivedDisplay;
    public TextMeshProUGUI levelReachedDisplay;

    [Header("Stopwatch")]
    public float timeLimit;         // Time limit dalam detik
    float stopwatchTime;            // total waktu saat ini semenjak stopwatch dimulai
    public TextMeshProUGUI stopwatchDisplay;

    bool levelEnded = false;
    public GameObject bossPrefab;

    public bool isGameOver { get { return currentState == GameState.Paused; } }
    public bool choosingUpgrade { get { return currentState == GameState.LevelUp; } }

    public float GetElapsedTime() { return stopwatchTime; }

    public int totalLevel = GetCumulativeLevels();

    // Refrence ke player game object
    Player_Stats[] players;

    // Jumlahkan stat curse dari semua player dan return valuenya
    public static float GetCumulativeCurse()
    {
        if (!instance) return 1;

        float totalCurse = 0;
        foreach (Player_Stats p in instance.players)
        {
            totalCurse += p.Actual.curse;
        }
        return Mathf.Max(1, 1 + totalCurse);
    }

    // Jumlahkan level dari semua player dan return valuenya
    public static int GetCumulativeLevels()
    {
        if (!instance) return 1;

        int totalLevel = 0;
        foreach (Player_Stats p in instance.players)
        {
            totalLevel += p.level;
        }
        return Mathf.Max(1, totalLevel);
    }

    void Awake()
    {
        players = FindObjectsByType<Player_Stats>(FindObjectsSortMode.None);
        AudioManager.Instance.PlayMusic("CombatTheme");

        // Warning Check untuk melihat apakah ada singleton sejenis ini yang lain di dalam game
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Extra" + this + "DELETED");
            Destroy(gameObject);
        }
            DisableScreens();
    }

    void Update()
    {
        // Define behaviour untuk setiap state

        switch (currentState)
        {
            case GameState.Gameplay:
                // Kode ketika statenya gameplay
                CheckForPauseAndResume();
                UpdateStopwatch();
                break;
            case GameState.Paused:
                // Kode ketika statenya Paused
                CheckForPauseAndResume();
                break;
            case GameState.GameOver:
            case GameState.LevelUp:
                break;
            //case GameState.Reward:
            //    break;
            default:
                Debug.LogWarning("STATE DOES NOT EXITS");
                break;
        }
    }

    IEnumerator GenerateFloatingTextCoroutine(string text, Transform target, float duration = 1f, float speed = 50f)
    {
        // Mulai mengenerate floating text nya
        GameObject textObject = new GameObject("Damage FLoating Text");
        RectTransform rect = textObject.AddComponent<RectTransform>();
        TextMeshProUGUI tmPro = textObject.AddComponent<TextMeshProUGUI>();
        tmPro.text = text;
        tmPro.horizontalAlignment = HorizontalAlignmentOptions.Center;
        tmPro.verticalAlignment = VerticalAlignmentOptions.Middle;
        tmPro.fontSize = textFontSize;
        if (textFont) tmPro.font = textFont;
        rect.position = referenceCamera.WorldToScreenPoint(target.position);

        // Pastikan ini di destroy ketika sudah habis durasinya
        Destroy(textObject, duration);

        // Parent text object yang sudah tergenerate ke canvas
        textObject.transform.SetParent(instance.damageTextCanvas.transform);
        textObject.transform.SetSiblingIndex(0);

        // Gerakkan text nya ke atas dan menghilang seiring waktu
        WaitForEndOfFrame w = new WaitForEndOfFrame();
        float t = 0f;
        float yOffset = 0f;
        Vector3 lastKnownPosition = target.position;
        while (t < duration)
        {
            // Jika rect object hilang atau tidak ada untuk alasan apapun, terminate loop ini
            if (!rect) break;

            // Fade textnya ke value alpha yang sesuai
            tmPro.color = new Color(tmPro.color.r, tmPro.color.g, tmPro.color.b, 1 - t / duration);

            // Jika targetnya ada, simpan posisinya
            if (target)
            {
                lastKnownPosition = target.position;
            }

            // Geser textnya ke atas
            yOffset += speed * Time.deltaTime;
            rect.position = referenceCamera.WorldToScreenPoint(lastKnownPosition + new Vector3(0, yOffset));

            // Tunggu satu frame dan update waktunya
            yield return w;
            t += Time.deltaTime;
        }
    }

    public static void GenerateFloatingText(string text, Transform target, float duration = 1f, float speed = 1f)
    {
        // Jika canvasnya tidak di set, hentikan fungsinya agar kita tidak mengenerate floating text sama sekali
        if (!instance.damageTextCanvas) return;

        // Cari kamera yang relevan yang bisa kita gunakan untuk mengkonvert posisi dunia ke posisi kamera
        if(!instance.referenceCamera) instance.referenceCamera = Camera.main;

        instance.StartCoroutine(instance.GenerateFloatingTextCoroutine(text, target, duration, speed));
    }

    // Define metode untuk mengganti state dari game
    public void ChangeState(GameState newState)
    {
        previousState = currentState;
        currentState = newState;
        AudioManager.Instance.PlaySFX("ButtonClick");
    }

    public void PauseGame()
    {
        if(currentState != GameState.Paused)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;                // Stop game nya
            pauseScreen.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        if(currentState == GameState.Paused)
        {
            ChangeState(previousState);
            Time.timeScale = 1f;                // Lanjutkan game nya
            pauseScreen.SetActive(false); 
        }
    }

    public void CheckForPauseAndResume()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if(currentState == GameState.Paused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    void DisableScreens()
    {
        pauseScreen.SetActive(false);
        resultsScreen.SetActive(false);
        levelUpScreen.SetActive(false);
        //rewardScreen.SetActive(false);
    }

    public void GameOver()
    {
        timeSurvivedDisplay.text = stopwatchDisplay.text;
        ChangeState(GameState.GameOver);
        Time.timeScale = 0f;
        DisplayResults();
        AudioManager.Instance.PlayMusic("ResultScreen");
    }

    public void DisplayResults()
    {
        resultsScreen.SetActive(true);
    }

    public void AssignChosenCharacterUI(CharacterData chosenCharacterData)
    {
        characterIcon.sprite = chosenCharacterData.Icon;
        chosenCharacterImage.sprite = chosenCharacterData.Icon;
        chosenCharacterName.text = chosenCharacterData.Name;
    }

    public void AssignLevelReachedUI(int levelReachedData)
    {
        levelReachedDisplay.text = levelReachedData.ToString();
    }

    public Vector2 GetRandomPlayerLocation()
    {
        int chosenPlayer = Random.Range(0, players.Length);
        return new Vector2(players[chosenPlayer].transform.position.x, players[chosenPlayer].transform.position.y);
    }

    void UpdateStopwatch()
    {
        stopwatchTime += Time.deltaTime;

        UpdateStopwatcDisplay();

        if (stopwatchTime >= timeLimit && !levelEnded)
        {
            levelEnded = true;

            // Set the enemy/event spawner GameObject inactive to stop enemies from spawning
            FindAnyObjectByType<SpawnManager>().gameObject.SetActive(false);

            // Spawn the boss enemy of camera
            Vector2 bossOffset = Random.insideUnitCircle * 30f;
            Vector2 spawnPosition = GetRandomPlayerLocation() + bossOffset;
            Instantiate(bossPrefab, spawnPosition, Quaternion.identity);
        }
    }

    void UpdateStopwatcDisplay()
    {
        // Hitung menit dan detik yang sudah berlalu
        int minutes = Mathf.FloorToInt(stopwatchTime / 60);
        int seconds = Mathf.FloorToInt(stopwatchTime % 60);

        // Update text stopwatch untuk menampilkan waktu yang telah berlalu
        stopwatchDisplay.text = string.Format("{0:00}:{1:00}",minutes,seconds);
    }

    public void StartLevelUp()
    {
        ChangeState(GameState.LevelUp);
        
        // Jika layar level up sudah aktif, kita buat record nya
        if (levelUpScreen.activeSelf) stackedLevelUps++;
        else
        {
            levelUpScreen.SetActive(true);
            Time.timeScale = 0f;
            foreach (Player_Stats p in players)
                p.SendMessage("RemoveAndApplyUpgrades");
        }
    }

    public void EndLevelUp()
    {
        Time.timeScale = 1f;
        levelUpScreen.SetActive(false);
        ChangeState(GameState.Gameplay);

        if (stackedLevelUps > 0)
        {
            stackedLevelUps--;
            StartLevelUp();
        }
    }

    //public void RewardGetIn()
    //{
    //    ChangeState(GameState.Reward);
    //    levelUpScreen.SetActive(true);
    //    Time.timeScale = 0f;
    //}
    //public void RewardGetOut()
    //{
    //    Time.timeScale = 1f;
    //    levelUpScreen.SetActive(false);
    //    ChangeState(GameState.Gameplay);
    //}
}
