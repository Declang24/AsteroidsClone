using UnityEngine;

public class AsteroidSpawnListener : MonoBehaviour
{
    [SerializeField] private GameObject asteroidContainer;
    private float asteroidGeneration = 4; //Multiplier for scale, also acts as level to spawn by

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Listening for asteroids");
    }

    private void OnEnable()
    {
        Asteroid.onAsteroidDeath += SplitAsteroids;
    }

    private void OnDisable()
    {
        Asteroid.onAsteroidDeath -= SplitAsteroids;
    }

    void SplitAsteroids(GameObject asteroid)
    {
       
    }
}
