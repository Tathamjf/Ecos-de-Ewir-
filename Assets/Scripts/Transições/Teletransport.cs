using System.Collections;
using UnityEngine;

public class Teletransport : MonoBehaviour
{
    public GameObject areaTransporte;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("player");


    }

    // Update is called once per frame

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.gameObject == player)
        {
            StartCoroutine(DelTP());
            // Debug.Log("FOI");
        }
        else
        {
            // Debug.Log("NULL");
        }
    }

    private IEnumerator DelTP()
    {
        yield return new WaitForSeconds(0.35f);
        player.transform.position = areaTransporte.transform.position;

    }

}
