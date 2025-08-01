using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public AudioClip GunSound;       // 총알 발사 사운드
    public GameObject GunPrefab;     // 생성할 총알 프리팹
    public float spawnRateMin = 1f;  // 최소 발사 간격

    float spawnRate;                 // 현재 발사 간격
    float timeAfterSpawn;           // 마지막 발사 이후 경과 시간

    AudioSource audioSource;
    GameManager gameManager;

    void Start()
    {
        timeAfterSpawn = 0f;
        spawnRate = spawnRateMin; // 현재는 고정 간격 사용
        audioSource = GetComponent<AudioSource>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (gameManager.isGameOver) return;

        timeAfterSpawn += Time.deltaTime;

        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;

            // 총알 생성 및 발사 방향 설정
            GameObject gun = Instantiate(GunPrefab, transform.position, Quaternion.identity);
            gun.transform.forward = transform.forward;

            audioSource.PlayOneShot(GunSound);

            spawnRate = spawnRateMin; // 이후 간격도 동일하게 유지
        }
    }
}
