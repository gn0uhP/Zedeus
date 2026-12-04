using UnityEngine;
using FMODUnity;
public class LvCompleteFlag : MonoBehaviour
{
    [SerializeField] private EventReference levelCompleteAudio;
    private Collider2D coll;
    private GameFader fade;
    private GameplayUI gameplayUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameplayUI = FindAnyObjectByType<GameplayUI>();
        coll = GetComponent<Collider2D>();
        fade = FindFirstObjectByType<GameFader>();
        fade.start();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            gameplayUI.ShowLevelComplete();
            RuntimeManager.PlayOneShot(levelCompleteAudio);

        }
    }

    // Update is called once per frame
}
