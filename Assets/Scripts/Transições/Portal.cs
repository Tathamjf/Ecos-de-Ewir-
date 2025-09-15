using UnityEngine;
using System.Collections;

public class Portal : MonoBehaviour
{
    public string proximaFase;          // Nome da cena a carregar
    public GameObject levelLoaderObj;   // Seu LevelLoader existente
    private Animator levelLoaderAnimator;

    private void Start()
    {
        if(levelLoaderObj != null)
            levelLoaderAnimator = levelLoaderObj.GetComponent<Animator>();
        else
            Debug.LogWarning("LevelLoader não atribuído no Portal!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && levelLoaderAnimator != null)
        {
            StartCoroutine(FadeAndLoad());
        }
    }

    private IEnumerator FadeAndLoad()
    {
        // Dispara a animação de fade out
        levelLoaderAnimator.SetTrigger("FadeOut"); 

        // Espera o tempo da animação
        yield return new WaitForSeconds(1f);

        // Carrega a próxima cena
        UnityEngine.SceneManagement.SceneManager.LoadScene(proximaFase);
    }
}
