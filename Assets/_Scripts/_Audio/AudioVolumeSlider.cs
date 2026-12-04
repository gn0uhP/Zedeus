using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Slider))]
public class AudioVolumeSlider : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private string busPath = "bus:/";
    [SerializeField] private EventReference clickSound;
    private Slider slider;
    private Bus bus;

    private void OnEnable()
    {
        slider = GetComponent<Slider>();
        bus = RuntimeManager.GetBus(busPath);

        bus.getVolume(out float volume, out _);

        slider.SetValueWithoutNotify(volume);

        slider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(SetVolume);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!clickSound.IsNull)
            RuntimeManager.PlayOneShot(clickSound);
    }

    public void SetVolume(float value)
    {
        if (bus.isValid())
            bus.setVolume(value);
    }
}