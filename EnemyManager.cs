using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public int poolSize = 10;                        // 초기 생성할 적 오브젝트 수
    public List<GameObject> enemyObjectPool;         // 오브젝트 풀 리스트
    public Transform[] spawnPoints;                  // 적 생성 위치 배열

    public int firstEnemy = 10;                      // 첫 스테이지 적 수
    public int newEnemies = 5;                       // 스테이지당 증가할 적 수

    public float minTime = 0.5f;                     // 적 생성 최소 간격
    public float maxTime = 1.5f;                     // 적 생성 최대 간격
    float currentTime = 0;                           // 시간 누적값
    float createTime = 1;                            // 다음 생성까지의 시간

    public GameObject enemyFactory;                  // 적 프리팹
    int currentStage = 1;                            // 현재 스테이지
    public int remainEnemy;                          // 남은 적 수

    public Text remainEnemyText;                     // 남은 적 UI
    public Text stageText;                           // 현재 스테이지 UI

    public static EnemyManager Instance;             // 싱글톤 인스턴스

    GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        createTime = Random.Range(minTime, maxTime);

        // 오브젝트 풀 초기화
        enemyObjectPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyFactory);
            enemy.SetActive(false);
            enemyObjectPool.Add(enemy);
        }

        remainEnemy = poolSize;

        if (Instance == null)
            Instance = this;

        currentStage = 1;
    }

    void Update()
    {
        // 일정 시간마다 오브젝트 풀에서 적 꺼내기
        currentTime += Time.deltaTime;
        if (currentTime > createTime)
        {
            if (enemyObjectPool.Count > 0)
            {
                GameObject enemy = enemyObjectPool[0];
                enemyObjectPool.RemoveAt(0);

                int index = Random.Range(0, spawnPoints.Length);
                enemy.transform.position = spawnPoints[index].position;
                enemy.SetActive(true);
            }

            currentTime = 0;
            createTime = Random.Range(minTime, maxTime);
        }

        // 남은 적 수 UI 업데이트
        remainEnemyText.text = "Enemy: " + remainEnemy;

        // 현재 스테이지 클리어 조건
        if (remainEnemy <= 0 && enemyObjectPool.Count == 0)
        {
            NextStage();
        }
    }

    // 다음 스테이지로 진행
    void NextStage()
    {
        currentStage++;

        // 마지막 스테이지 이후 게임 종료
        if (currentStage > 3)
        {
            gameManager.GameOver();
            return;
        }

        stageText.text = "Stage " + currentStage;
        int newEnemy = firstEnemy + newEnemies * (currentStage - 1);
        CreateEnemy(newEnemy);
    }

    // 새로운 적 생성 및 오브젝트 풀에 추가
    void CreateEnemy(int enemyCount)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject enemy = Instantiate(enemyFactory);
            enemy.SetActive(false);
            enemyObjectPool.Add(enemy);
        }

        remainEnemy = enemyCount;
    }

    // 남은 적 수 감소 (외부에서 호출)
    public void DecreaseRemainEnemy()
    {
        remainEnemy--;
    }
}
