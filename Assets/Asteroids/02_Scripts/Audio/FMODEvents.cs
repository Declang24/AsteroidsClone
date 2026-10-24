using FMODUnity;
using UnityEngine;

public class FMODEvents : MonoBehaviour
{

    [Header("Player SFX")]
    [field: SerializeField] public EventReference playerShoot { get; private set; }
    [field: SerializeField] public EventReference playerHit { get; private set; }
    [field: SerializeField] public EventReference playerHitDeath { get; private set; }

    [field: Header("Asteroid SFX")]
    [field: SerializeField] public EventReference asteroidHit { get; private set; }
    [field: SerializeField] public EventReference asteroidSplit { get; private set; }
    [field: SerializeField] public EventReference asteroidBlink { get; private set; }
    [field: SerializeField] public EventReference asteroidSpawn { get; private set; }
    [field: SerializeField] public EventReference asteroidDeath { get; private set; }

    [field: SerializeField] public EventReference asteroidBump { get; private set; }

    [field: Header("UI SFX")]
    [field: SerializeField] public EventReference UIClick { get; private set; }

    public static FMODEvents instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Error: More than one instance of FMODEvents is present in scene");
        }
        instance = this;
    }
}
