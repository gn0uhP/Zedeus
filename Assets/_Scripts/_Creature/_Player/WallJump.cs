using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System.Security;
using System.Reflection;

public class WallJump : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private EventReference slideSFX;
    private EventInstance slidingInstance;
    private Rigidbody2D rb;
    public Player player;


    private void Start()
    {
        rb = player.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (player.canWallJump)
        {
            if (rb.linearVelocityY < 0.1f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, -2f);
                player.ChangeAnim("wallSlide");
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!player.isGrounded)
                {
                    rb.linearVelocity = new Vector2(player.isFacingRight ? -1 : 1, 1.5f) * player.jumpForce;
                    player.transform.rotation = Quaternion.Euler(new Vector3(0, !player.isFacingRight ? 0 : 180, 0));
                    player.isFacingRight = !player.isFacingRight;
                    player.ChangeAnim("startJump");
                    player.PlayJumpSFX();
                }
                else
                {
                    rb.linearVelocity = new Vector2(0f, player.jumpForce);
                }
            }
        }
        bool isSliding = player.canWallJump
            && !player.isGrounded
            && rb.linearVelocityY < 0.1f
            && !player.sticked
            && !player.dashed
            && !player.frozen
            && Time.timeScale > 0f;

        if (isSliding)
        {
            StartSlidingSFX();
        }
        else
        {
            StopSlidingSFX();
        }
    }

    private void StartSlidingSFX()
    {
        if (slidingInstance.isValid())
            return;

        if (slideSFX.IsNull)
            return;

        slidingInstance = RuntimeManager.CreateInstance(slideSFX);
        slidingInstance.start();
    }

    private void StopSlidingSFX()
    {
        if (!slidingInstance.isValid())
            return;

        slidingInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        slidingInstance.release();

        slidingInstance = default;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Wall")
        {
            player.canWallJump = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        player.canWallJump = false;
    }
    private void OnDisable()
    {
        StopSlidingSFX();
    }
}
