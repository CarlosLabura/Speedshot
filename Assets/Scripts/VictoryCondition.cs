using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public enum GameState { Active, GameOver, Victory, Pause, Counting }
public class VictoryCondition : MonoBehaviour
{
    public GameState State = GameState.Counting;
    public bool SkipCounter = false;

    [Header("Objects Needed")]
    public TextMeshProUGUI Timer;
    public TextMeshProUGUI Counter;
    public TextMeshProUGUI GameOver;
    public GameObject Buttons;
    public GameObject Black;
    public OneShotSound ReadySound;
    public OneShotSound StartSound;

    [Header("Script Data")]
    [ReadOnly] public int EnemiesLeft = 0;
    [ReadOnly] public float TimerTime = 0;

    // Internal Variables
    public static VictoryCondition Instance;
    private int MaxEnemies = 0;
    //https://github.com/microsoft/Microsoft.Unity.Analyzers/blob/main/doc/UNT0038.md
    private static readonly WaitForSeconds WaitSecond = new(1f);

    // Needed Components 
    private StarterAssets.StarterAssetsInputs StarterAssetsInputs;
    private HealthSystem HealthSystem;
    
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {   
            Debug.Log($"Destoying Script on {name}");
            Destroy(gameObject);
        }

        StarterAssetsInputs = GetComponent<StarterAssets.StarterAssetsInputs>();
        HealthSystem = GetComponent<HealthSystem>();
    }
    public void Restart()
    {
        Debug.Log("Restarting Scene");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenu()
    {
        Debug.Log("Returning to Main Menu");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scenes/MainMenu");
    }
    private void StartCount()
    {
        State = GameState.Counting;
        StarterAssetsInputs.MovementLocked = true;
        Debug.Log("Starting Count");
        StartCoroutine(Count());
    }
    private IEnumerator Count()
    {
        yield return WaitSecond;
        GameOver.SetText("3");
        AudioManager.Instance.PlaySound(ReadySound);
        yield return WaitSecond;
        GameOver.SetText("2");
        AudioManager.Instance.PlaySound(ReadySound);
        yield return WaitSecond;
        GameOver.SetText("1");
        AudioManager.Instance.PlaySound(ReadySound);
        yield return WaitSecond;
        CountFinished();
    }
    private void CountFinished()
    {
        GameOver.SetText("");
        State = GameState.Active;

        StarterAssetsInputs.MovementLocked = false;
        StarterAssetsInputs.JumpInput(true);

        AudioManager.Instance.StartSong();

        AudioManager.Instance.PlaySound(StartSound);

        Debug.Log("Counting finished");
    }
    private void PlayerWin()
    {
        if (TimerTime < PlayerPrefs.GetFloat(GameData.CurrentLevel, 0f) || PlayerPrefs.GetFloat(GameData.CurrentLevel, 0f) == 0){
            PlayerPrefs.SetFloat(GameData.CurrentLevel, TimerTime);
            PlayerPrefs.Save();
        }

        State = GameState.Victory;
        GameOver.SetText("Victory!");

        StarterAssetsInputs.Locked = true;
        StarterAssetsInputs.LookInput(new Vector2(0,0));

        StarterAssetsInputs.cursorLocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        AudioManager.Instance.FadeOut();

        Black.SetActive(false);
        Buttons.SetActive(true);

        Time.timeScale = 0.5f;
        Debug.Log("Player Won");
    }
    private void PlayerDeath()
    {
        State = GameState.GameOver;
        GameOver.SetText("Game Over");

        StarterAssetsInputs.cursorLocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Black.SetActive(false);
        Buttons.SetActive(true);

        AudioManager.Instance.FadeOut();

        // Movement is already locked in HealthSystem.cs
        Time.timeScale = 0f;
    }
    private void EnemyDeath()
    {
        EnemiesLeft--;
        UpdateCounter();

        if (EnemiesLeft <= 0)
            PlayerWin();
    }
    public void UpdateCounter()
    {
        Counter.SetText(EnemiesLeft+"/"+MaxEnemies);
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        HealthSystem.OnAnyEnemyDeath += EnemyDeath; // this only runs with player health logic, so u must use the static method
        HealthSystem.OnPlayerDeath += PlayerDeath;

        MaxEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        EnemiesLeft = MaxEnemies;

        UpdateCounter();

        if (!SkipCounter)
            StartCount();
    }
    public static string ParseTime(float Time)
    {
        int m = Mathf.FloorToInt(Time / 60);
        int s = Mathf.FloorToInt(Time % 60);
        int ms = Mathf.FloorToInt((Time * 1000) % 1000);

        return $"{m:00}:{s:00}:{ms:000}";
    }
    private void Update()
    {
        if (State != GameState.Active)
            return;

        TimerTime += Time.deltaTime;
        Timer.text = ParseTime(TimerTime);
    }
    private void OnDestroy()
    {
        HealthSystem.OnAnyEnemyDeath -= EnemyDeath;
        HealthSystem.OnPlayerDeath -= PlayerDeath;
    }
}
