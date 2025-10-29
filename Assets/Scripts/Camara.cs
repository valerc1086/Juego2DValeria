using UnityEngine;

public class Camara : MonoBehaviour
{
    //posición del jugador
    public Transform jugador;

    private void LateUpdate()
    {
        transform.position = new Vector3(jugador.position.x, jugador.position.y, -10);
    }

}
