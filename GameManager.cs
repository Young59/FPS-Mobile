using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public AudioClip GameoverSound;
    public AudioClip GameSound;

    public Transform Medpack;                      // 체력 아이템 프리팹

    public Transform target;                       // 카메라가 따라갈 타겟
    public float height = 14.9f;                   // 카메라 높이
    public float followSpeed = 5.0f;               // 카메라 추적 속도
    Transform tr;

    public float HP = 100;                         // 플레이어 체력
    public bool isDead = false;                    // 사망 여부
    public bool isGameOver = false;                // 게임 오버 여부

    public GameObject gameOverUI;                  // 게임 오버 UI
    public Button restartButton;                   // 재시작 버튼
    public Button quitButton;                      // 종료 버튼
    public Text currentTimeText;                   // 생존 시간 UI

    float currentTime = 0f;                        // 생존 시간
    float bestTime;                                // 최고 시간 (사용 X)

    public Text currentScoreUI;                    // 현재 점수 UI
    int currentScore;
    public Text bestScoreUI;                       // 최고 점수 UI
    int bestScore;

    PlayerController playerController;

    public static GameManager Instance = null;

    // 점수 관리 (setter에서 UI 업데이트 + 최고 점수 갱신)
    public int Score
    {
        get { return currentScore; }
        set
        {
            currentScore = value;
            currentScoreUI.text = "Score: " + currentScore;

            if (currentScore > bestScore)
            {
                bestScore = currentScore;
                bestScoreUI.text = "Best: " + bestScore;
                PlayerPrefs.SetInt("Best Score", bestScore);
            }
        }
    }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Start()
    {
        tr = GetComponent<Transform>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();

        // 버튼 이벤트 연결
        restartButton.onClick.AddListener(RestartGame);
        quitButton.onClick.AddListener(ExitGame);

        gameOverUI.SetActive(false);
        StartCoroutine(SpawnMedpackRoutine());
    }

    void Update()
    {
        if (isGameOver) return;

        // 체력 0일 때 게임 오버 처리
        if (HP <= 0 && !isGameOver)
        {
            isGameOver = true;
            GameOver();
        }

        // 생존 시간 업데이트
        currentTime += Time.deltaTime;
        currentTimeText.text = "Time: " + (int)currentTime;
    }

    void LateUpdate()
    {
        // 카메라 추적
        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y + height, target.position.z);
        tr.position = Vector3.Lerp(tr.position, desiredPosition, followSpeed * Time.deltaTime);
        tr.rotation = Quaternion.Euler(90, 0, 0); // 위에서 내려다보는 시점
    }

    // 일정 시간마다 체력 아이템 생성
    IEnumerator SpawnMedpackRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(30f);
            SpawnMedpack();
        }
    }

    // 체력 게이지 렌더링
    void OnGUI()
    {
        DrawProgress();
    }

    void DrawProgress()
    {
        int w = Screen.width;
        float x = w * 0.81f;
        float bw = x * 0.22f;
        float pw = bw * HP / 100;

        GUI.DrawTexture(new Rect(x, 5, bw, 20), Resources.Load("progress_back") as Texture2D);
        GUI.DrawTexture(new Rect(x, 5, pw, 20), Resources.Load("progress_bar") as Texture2D);
    }

    // 게임 오버 처리
    public void GameOver()
    {
        if (!isDead)
        {
            isDead = true;
            playerController.isDead = true;
            gameOverUI.SetActive(true);
        }
    }

    // 체력 아이템 랜덤 생성
    void SpawnMedpack()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(-10f, 10f),
            0.5f,
            Random.Range(-10f, 10f)
        );

        Instantiate(Medpack, spawnPosition, Quaternion.identity);
    }

    // 게임 재시작
    public void RestartGame()
    {
        SceneManager.LoadScene("MyProject");
    }

    // 게임 종료
    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
