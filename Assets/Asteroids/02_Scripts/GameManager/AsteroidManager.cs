using UnityEngine;

public class AsteroidManager : MonoBehaviour /// Handles spawning asteroids
{
    [SerializeField] private GameObject asteroid;
    [SerializeField] private Transform objParent;
    [SerializeField] private int initialSpawn = 3; /// Initial asteroid spawning
    [SerializeField] private float spawnDelay = 10f; /// Delay before another asteroid is spawned
    private float posX, posY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < initialSpawn; i++)
        {
            SpawnAsteroid();
        }

        InvokeRepeating("SpawnAsteroid", spawnDelay, spawnDelay); /// Spawn an Asteroid every 10 seconds or per spawn delay time
    }

    private void SpawnAsteroid()
    {
        posX = UnityEngine.Random.Range(0, CameraUtil.width);
        posY = UnityEngine.Random.Range(0, CameraUtil.height);

        GameObject asteroidObj = Instantiate(asteroid, new Vector3(posX, posY, 0), Quaternion.identity);
        if (objParent != null) /// Set parent to target if one is set
        {
            asteroidObj.transform.parent = objParent;
        }
    }
}
