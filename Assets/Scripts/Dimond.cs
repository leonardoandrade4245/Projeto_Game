using UnityEngine;

public class Dimond : MonoBehaviour
{
    private AudioSource dimondSound;

    void Start()
    {
        dimondSound = GameObject.Find("DimondSound").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.score++;

            dimondSound.Play();

            Destroy(gameObject);
        }
    }
}