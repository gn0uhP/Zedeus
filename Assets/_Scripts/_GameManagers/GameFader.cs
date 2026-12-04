using FMODUnity;
using UnityEngine;

public class GameFader : MonoBehaviour
{
    [SerializeField] private EventReference transition;
    private Animator anim;
    private LevelManager manager;
    private Player player;
    private Canvas canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = true;
        anim = GetComponent<Animator>();
        manager = FindFirstObjectByType<LevelManager>();
        player = FindFirstObjectByType<Player>();
    }


    private void loadNextLevel()
    {
        if (manager.selectedLevelIndex == 0)
        {
            manager.LoadLevel(manager.selectedLevelIndex + 2);
        }
        else
        {
            manager.LoadLevel(manager.selectedLevelIndex + 1);
        }
        player.isFacingRight = true;

    }

    public void end()
    {
        anim.SetTrigger("end");
        RuntimeManager.PlayOneShot(transition);
    }
    public void start()
    {
        anim.SetTrigger("start");
        RuntimeManager.PlayOneShot(transition);
    }

}
