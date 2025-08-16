using UnityEngine;

public class DestroytOutOfBounds : MonoBehaviour
{
    private float topBoundary = 35f;
    private float lowerBoundary = -10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //si el objeto pasa del rango es borrado, top o bottom
        if (transform.position.z > topBoundary)
        {
            Destroy(gameObject);
        }
        else if(transform.position.z < lowerBoundary) 
        {
            Debug.Log("gameover");
            Destroy(gameObject); 
        }

    }
}
