using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject portal;

    private int fragmentos = 0;
    public int fragmentosNecessarios = 1; // quantos precisa por fase

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void ColetarFragmento(int valor)
    {
        fragmentos += valor;
        Debug.Log("Fragmentos: " + fragmentos);

        if (fragmentos >= fragmentosNecessarios)
        {
            Debug.Log("Objetivo completo! Portal liberado!");
            if (portal != null) portal.SetActive(true);
        }
    }
}
