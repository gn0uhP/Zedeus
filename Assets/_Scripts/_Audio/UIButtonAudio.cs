using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using FMODUnity;

[RequireComponent(typeof(Button))]
public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private EventReference clickSound;
    [SerializeField] private EventReference hoverSound;

    private Button button;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        if (!clickSound.IsNull)
            RuntimeManager.PlayOneShot(clickSound);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.interactable && !hoverSound.IsNull)
            RuntimeManager.PlayOneShot(hoverSound);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(PlayClick);
    }
}