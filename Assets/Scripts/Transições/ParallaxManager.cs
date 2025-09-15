using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    public Transform layerTransform;  // a camada
    public bool active = false;       // só se move se estiver ativo
    [Range(0f, 1f)]
    public float parallaxEffect = 0.5f; // 0 = fixa, 1 = mesma velocidade da câmera
}

public class ParallaxManager : MonoBehaviour
{
    public Transform cameraTransform; // referência à câmera
    public ParallaxLayer[] layers;    // array de camadas de paralaxe

    private Vector3 lastCameraPosition;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        lastCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 delta = cameraTransform.position - lastCameraPosition;

        foreach (ParallaxLayer layer in layers)
        {
            if (layer.layerTransform != null && layer.active)
            {
                layer.layerTransform.position += new Vector3(delta.x * layer.parallaxEffect, delta.y * layer.parallaxEffect, 0);
            }
        }

        lastCameraPosition = cameraTransform.position;
    }

    // Função pública para ativar/desativar camadas
    public void SetLayerActive(int index, bool value)
    {
        if (index >= 0 && index < layers.Length)
        {
            layers[index].active = value;
        }
    }

    // Ativa múltiplas camadas de uma vez
    public void SetLayersActive(int[] indices, bool value)
    {
        foreach (int i in indices)
            SetLayerActive(i, value);
    }
}
