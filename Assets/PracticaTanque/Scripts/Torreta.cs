using UnityEngine;

public class Torreta : MonoBehaviour
{
    public float speed = 10f;
    public Transform puntoDeRotacion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            transform.RotateAround(puntoDeRotacion.position, Vector3.up, speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.RotateAround(puntoDeRotacion.position, Vector3.down, speed * Time.deltaTime);
        }
    }
}
