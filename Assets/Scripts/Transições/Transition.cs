using System.Collections;
using UnityEngine;

public class Transition : MonoBehaviour
{
    public Animator animator;
    public GameObject player;
    public GameObject levelLoader;

    public ParallaxManager parallax; // referência ao script de paralaxe
    public int[] layersToActivate; // índices das camadas que devem começar a se mover

    void Start()
    {
        levelLoader.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Inicia a coroutine que vai esperar 1s antes de ativar
            StartCoroutine(ActivateParallaxWithDelay(1f));

            // Inicia a coroutine do fade
            StartCoroutine(Loader());
        }
    }

    private IEnumerator ActivateParallaxWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Ativa as camadas desejadas
        if (parallax != null && layersToActivate.Length > 0)
            parallax.SetLayersActive(layersToActivate, true);
    }

    private IEnumerator Loader()
    {
        if(levelLoader != null)
            levelLoader.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        if(animator != null)
            animator.SetTrigger("Start");

        yield return new WaitForSeconds(1f);

        if(levelLoader != null)
            levelLoader.SetActive(false);
    }
}
