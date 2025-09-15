using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillZone : MonoBehaviour
{
    public GameObject levelLoader;
    public Animator animator;
    public Animator transition; // Animator do fade
    public float transitionTime = 1f;

    void Start()
    {
        levelLoader.SetActive(false);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Loader());
            // StartCoroutine(LoadGameOverScene());
            // Destroi o player
            Destroy(other.gameObject);
            

        }
    }

    public IEnumerator Loader()
    {
        levelLoader.SetActive(true);
        yield return new WaitForSeconds(1f);

        if (transition != null)
        {
            transition.SetTrigger("Start"); // FadeOut
            yield return new WaitForSeconds(transitionTime);
            levelLoader.SetActive(false);
        }

        // Debug.Log("FUNCINOUUU É COPA");
        // animator.SetTrigger("Start");
        // yield return new WaitForSeconds(1f);
        // levelLoader.SetActive(false);

        SceneManager.LoadScene("GameOver");
    }

    // private IEnumerator LoadGameOverScene()
    // {
        

    //     SceneManager.LoadScene("GameOver");
    // }

}
