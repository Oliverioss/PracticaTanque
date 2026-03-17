using UnityEngine;
public class Enemigos : MonoBehaviour
{
    public int enemigos;
    public Victoria victoria;
    public void EnemigoMuerto()
    {
        enemigos--;
        if (enemigos == 0)
        {
            victoria.MostrarVictoria();
        }
    }
}
