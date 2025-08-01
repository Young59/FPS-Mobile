using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AudioClip DeadSound;       // 적이 사망할 때 재생될 사운드

    Transform player;                 // 플레이어 위치 참조
    int speed;                        // 이동 속도
    float HP;                         // 체력

    AudioSource audioSource;         // 오디오 소스
    GameManager gameManager;         // 게임 상태 관리
    EnemyManager enemyManager;       // 적 수 관리
    Rigidbody rb;                    // 물리 엔진 처리용 Rigidbody

    void Start()
    {
        // 초기화: 플레이어 위치, 속도 및 체력 랜덤 설정
        player = GameObject.Find("Player").transform;
        speed = Random.Range(1, 3);
        HP = Random.Range(0, 3);

        // 매니저 및 컴포넌트 참조
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        enemyManager = GameObject.Find("EnemyManager").GetComponent<EnemyManager>();
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 게임 오버 시 동작 중지
        if (gameManager.isGameOver) return;

        // 플레이어를 바라보고 이동
        transform.LookAt(player);
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > 0.5f)
        {
            float deltaMove = speed * Time.smoothDeltaTime;
            transform.Translate(Vector3.forward * deltaMove);
        }
    }

    void OnCollisionEnter(Collision coll)
    {
        // 벽에 닿으면 멈춤
        if (coll.transform.CompareTag("WALL"))
        {
            rb.velocity = Vector3.zero;
        }

        // 총알에 맞으면 체력 감소
        if (coll.transform.CompareTag("GUN"))
        {
            DecreaseHP();
        }         
    }

    // 체력 감소 및 사망 처리
    void DecreaseHP()
    {
        HP--;

        if (HP <= 0)
        {
            // 사운드 재생 및 오브젝트 제거
            AudioSource.PlayClipAtPoint(DeadSound, transform.position);
            Destroy(gameObject);

            // 점수 증가 및 적 수 감소
            GameManager.Instance.Score += 1;
            EnemyManager.Instance.remainEnemy -= 1;
        }
    }
}
