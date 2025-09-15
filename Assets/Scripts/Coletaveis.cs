using UnityEngine;

public class Coletaveis : MonoBehaviour
{
    [Header("Configuração de Coleta")]
    public int valor = 1; // quanto vale esse fragmento

    [Header("Efeito de Flutuação")]
    public float amplitude = 0.25f; // altura da flutuação
    public float speed = 2f;        // velocidade da flutuação

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Movimento senoidal (sobe e desce)
        float y = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = new Vector3(startPos.x, startPos.y + y, startPos.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        {
            GameManager.instance.ColetarFragmento(valor);

            // (Opcional) som ou partículas de coleta
            // AudioSource.PlayClipAtPoint(somColeta, transform.position);

            Destroy(gameObject);
        }
    }
}
