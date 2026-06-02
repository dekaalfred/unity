using UnityEngine;

public class Coin : MonoBehaviour
{
    public float speed = 2f;

    private AudioSource audioSource; // 🔊 tambah ini

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // ambil audio
    }

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(audioSource.clip, transform.position, 2f);

            ScoreManager.instance.AddScore(1); // score

            Destroy(gameObject); // hapus coin
        }
    }
}   