using UnityEngine;

public class AsteroidSpawnListener : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Listening for asteroids");
    }

    private void OnEnable()
    {
        //Asteroid.onAsteroidDeath += SplitAsteroids;
    }

    private void OnDisable()
    {
        //Asteroid.onAsteroidDeath -= SplitAsteroids;
    }

    void SplitAsteroids(GameObject asteroid)
    {
        //asteroid.GetComponent<Asteroid>().SplitAsteroid(asteroidContainer);
    }
}
