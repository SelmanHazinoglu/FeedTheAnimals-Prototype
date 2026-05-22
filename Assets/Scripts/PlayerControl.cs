using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public float horizontalInput;
    public float speed=10.0f;
    private float xRange = 23.0f; // Kullanýlan yerde ki X rotasýný 23 ile sýnýrlar(Eðer negatif deðer olucaksa baþýna '-' getirmeliyiz).Private yaptým çünkü oyun içinden deðiþtirlmesini istemiyorum

    public GameObject projectilePrefab;
    public float zMin;
    public float zMax;
    public float verticalInput;

    void Start()
    {
        
    }

    
    void Update()
    {
        //Karakterimizin Gideceði Alaný Sýnýrladým
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange ,transform.position.y,transform.position.z);
        }
        if (transform.position.x >xRange )
        {
            transform .position = new Vector3(xRange , transform.position.y,transform.position.z);
        }
        if (transform.position.z < zMin)
        {
            transform.position = new Vector3(transform.position.x,transform.position.y, zMin);
        }
        if (transform.position.z > zMax)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zMax);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(projectilePrefab,transform.position,projectilePrefab.transform.rotation);
        }
        
        //Karakterin hareketini saðladým
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);
        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * verticalInput * Time.deltaTime * speed);

    }
}
