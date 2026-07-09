using UnityEngine;
using UnityEngine.SceneManagement;

public class Flag : MonoBehaviour
{
    // Nome da próxima cena (deve ser igual ao nome do arquivo da cena)
    public string nextlevel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(nextlevel);
        }
    }
}