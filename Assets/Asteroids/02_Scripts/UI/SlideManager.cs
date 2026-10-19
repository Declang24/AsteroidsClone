using FMODUnity;
using UnityEngine;
using UnityEngine.UI;

public class SlideManager : MonoBehaviour
{

    [SerializeField] private Slider slider = null;
    [SerializeField] private string busPath = "";
    private FMOD.Studio.Bus bus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(busPath != "")
        {
            bus = RuntimeManager.GetBus(busPath);
        }

        bus.getVolume(out float volume);
        slider.value = volume * slider.maxValue;

        
    }

    public void UpdateSlider()
    {
        if (slider != null)
        {
            bus.setVolume(slider.value / slider.maxValue);
        }
    }
}
