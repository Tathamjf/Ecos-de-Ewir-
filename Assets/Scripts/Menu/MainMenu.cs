using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject objSemNomeAinda;
    public LevelLoader levelLoader;
    public Animator transition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            levelLoader.StartGame();
        }
    }
    // public void PlayScene()
    // {
        
    //     transition.SetTrigger("Start");
    //     StartCoroutine(LoadAfterFade());
    // }


    // IEnumerator LoadAfterFade()
    // {
    //     yield return new WaitForSeconds(1f);
    //     levelLoader.StartGame();
    // }


}
