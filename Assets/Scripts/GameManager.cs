using UnityEngine;
using TMPro;


public class GameManager : MonoBehaviour
{
    private int puntos;
    public TMP_Text textoPuntos;

    void Start()
    {
        puntos = 0;
        textoPuntos.text = "0";
    }

    public void SumaPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();

    }
}
