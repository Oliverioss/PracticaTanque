using TMPro;
using UnityEngine;

public class Victoria : MonoBehaviour
{
    public TextMeshProUGUI victoriaMensaje;
    void Start()
    {
        victoriaMensaje.enabled = false;
    }
    public void MostrarVictoria()
    {
        victoriaMensaje.enabled = true;
    }
}
