using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public int damage = 1;
    public float cooldown = 1f;
    public Transform player;
    private float lastHitTime;

    private AudioSource audioSource;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastHitTime > cooldown)
            {
                PlayerHealth p = collision.gameObject.GetComponent<PlayerHealth>();

                if (p != null)
                {
                    p.TakeDamage(damage);
                    audioSource.Play();
                    lastHitTime = Time.time;
                }
            }
        }
    }
}