using UnityEngine;

// Pon este script en el Cubo (hijo del Image Target).
// Hace que el cubo gire despacio y se vea "vivo" cuando el marcador esta detectado.
public class CuboAR : MonoBehaviour
{
    [SerializeField] private float velocidadGiro = 30f;

    private void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.Self);
    }
}
