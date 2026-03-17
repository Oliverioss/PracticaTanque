using UnityEngine;

public class Balas : MonoBehaviour
{
    public float speed;
    public GameObject balaPrefab;
    public GameObject balaInicio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject balaTemporal = Instantiate(balaPrefab, balaInicio.transform.position, balaInicio.transform.rotation);
            Rigidbody rb = balaTemporal.GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * speed);
            Destroy(balaTemporal, 3.0f);
        }
    }
}
