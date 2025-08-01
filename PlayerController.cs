using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody playerRigidbody;
    public float speed = 5f;                  // 이동 속도
    public float rotateSpeed = 15f;           // 회전 속도
    public float HP = 100f;                   // 체력

    public AudioClip MedpackSound;            // 회복 아이템 사운드
    public AudioClip EnemyHitSound;           // 적 충돌 시 사운드

    public bool isDead = false;               // 사망 여부
    public FixedJoystick joystick;            // 모바일 조이스틱 입력

    GameManager gameManager;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (isDead) return;

        // 체력 0이면 게임 오버 처리
        if (gameManager.HP <= 0 && !isDead)
        {
            isDead = true;
            gameManager.GameOver();
        }

        // 체력 자연 회복
        gameManager.HP = Mathf.Clamp(gameManager.HP + 2 * Time.deltaTime, 0, 100);
    }

    void FixedUpdate()
    {
        float h = joystick.Vertical;
        float v = -joystick.Horizontal;
        Vector3 movement = new Vector3(h, 0.0f, v);

        // 물리 이동
        rb.AddForce(movement * speed);

        // 이동 중일 때만 위치와 방향 갱신
        if (movement != Vector3.zero)
        {
            transform.position += movement * speed * Time.deltaTime;

            // 부드럽게 이동 방향으로 회전
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.LookRotation(movement),
                Time.deltaTime * rotateSpeed
            );
        }
    }

    void OnCollisionEnter(Collision coll)
    {
        if (isDead) return;

        // 적과 충돌 시 체력 감소 및 사운드 재생
        if (coll.transform.CompareTag("ENEMY"))
        {
            gameManager.HP -= 5;
            AudioSource.PlayClipAtPoint(EnemyHitSound, transform.position);
        }

        // 체력 회복 아이템 획득
        if (coll.transform.CompareTag("MEDPACK"))
        {
            gameManager.HP = Mathf.Clamp(gameManager.HP + 20, 0, 100);
            AudioSource.PlayClipAtPoint(MedpackSound, transform.position);
            Destroy(coll.gameObject);
        }
    }

    void OnCollisionStay(Collision coll)
    {
        if (isDead) return;

        // 적과 지속 접촉 시 체력 지속 감소
        if (coll.transform.CompareTag("ENEMY"))
        {
            gameManager.HP -= 0.1f;
        }
    }
}
