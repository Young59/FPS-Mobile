using UnityEngine;

public class Gun : MonoBehaviour
{
    public int speed = 15;                    // 총알 이동 속도

    GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        // 게임 오버 시 이동 중지
        if (gameManager.isGameOver) return;

        // 전방으로 이동
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider coll)
    {
        // 적과 충돌 시 적에게 피해 전달
        if (coll.CompareTag("ENEMY"))
        {
            coll.SendMessage("DecreseHP", SendMessageOptions.DontRequireReceiver);
        }

        // 총알 제거
        Destroy(gameObject);
    }
}
