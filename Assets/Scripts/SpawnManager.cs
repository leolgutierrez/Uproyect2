using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public float spawnRangeX = 15;
    public float spawnPosZ = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandom",2,1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        //forma de agregar animales en base a la S
        //if(Input.GetKeyDown(KeyCode.S)){
        //    int animalIndex = Random.Range(0, animalPrefabs.Length);

        //    //declaring random animal position
        //    Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);

        //    Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
        //}
    }

    void SpawnRandom() {

        int animalIndex = Random.Range(0, animalPrefabs.Length);

        //declaring random animal position
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);

        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
    }
}
