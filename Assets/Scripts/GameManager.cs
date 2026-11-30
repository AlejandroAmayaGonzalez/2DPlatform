using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour {
    
    [SerializeField] private int playerLives = 3;

    [Header("Game HUD")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI livesText;

    // Singleton instance of GameManager
    public static GameManager Instance { get; private set; }
    
    private int score = 0;

    // Getters and Setters
    public int Score { get => score; set => score = value; }
    public int PlayerLives { get => playerLives; set => playerLives = value; }

    void Awake(){

        if (Instance == null){
            // Set the instance to this GameManager and make it persistent
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
        }
    }

    void Start(){ RefreshUI(); }

    public void RefreshUI(){
        scoreText.SetText(Score.ToString("00000"));
        scoreText.SetText(PlayerLives.ToString());
    }
}
