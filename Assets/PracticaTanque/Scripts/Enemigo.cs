using UnityEngine;
using System.Collections;
public class Enemigo : MonoBehaviour
{
    public Enemigos enemigosManager;
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("bala"))
        {
            enemigosManager.EnemigoMuerto();
            Destroy(gameObject);
        }
    }
}
