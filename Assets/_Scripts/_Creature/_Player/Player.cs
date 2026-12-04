using NUnit;
using System;
using System.Collections;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;
using FMODUnity;

public class Player : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private GameplayUI gameplayUI;
    private Rigidbody2D rb;
    public Vector3 spawnPos;
    private bool freeze = false;
    public bool frozen => freeze;
    private SpriteRenderer[] spriteRenderer;

    [Header("GroundChecker")]
    public bool isGrounded = true;
    public LayerMask groundLayer;
    public Vector2 boxCenterOffset;
    public Vector2 boxSize;

    [Header("Animation")]
    private Animator anim;
    private string currentAnimName = "idle";

    [Header("Movement")]
    private float jumpTime;
    private float fallTime;
    private float ignoreFallSFXUntil;
    private bool isJumping = false;

    private bool justOnAir = false;
    private float groundTime;
    private float jumpVelocity;
    //public bool airJumped = false;
    public bool isFacingRight = true;
    public float jumpForce;
    public float speed;
    public bool canWallJump = false;
    public AnimationCurve gravityCurve;

    [Header("Hook")]
    private LineRenderer lineRenderer;
    private int lastBestPosJoint = -1;
    private int lastBestPosSelected = -1;
    private int bestPos;
    private float hookDistance;
    private float hookTime;
    private bool isHookShooting = false;
    private float hookShootTime;
    private float lastDistance;
    private float recentDistance;
    private float swingVelocity;
    private float releaseSpeed;
    private float hookSign;
    private Vector3 jointPos;
    private Vector2 tiepTuyen;
    public AnimationCurve hookGravity;
    public bool sticked = false;
    public float stickedTime;
    public float hookShootDuration = 0.5f;
    public GameObject anchor;
    public float ropeGravity = 3f;
    public float airGravity = 2.5f;
    public float factorX = 1.5f;
    public float factorY = 1f;

    [Header("Dash")]
    private Vector3 dashDirection;
    private int bestBall;
    private int lastBall = -1;
    private GameObject arrowHead;
    private GameObject LineCloserPos;
    private LineRenderer lineDashCloser;
    private LineRenderer lineDashOver;
    private LightBall ball;
    private Vector2 direction;
    private Vector2 endPosition;
    public float maxVelocityHoldTime = 0.15f;
    public GameObject lightBall;
    public bool dashed;

    [Header("Particle")]
    public ParticleSystem particle;
    public ParticleSystem hemisphereParticle;
    private ParticleSystem bloodFront;
    private ParticleSystem bloodBack;
    private Vector3 pos;
    private Quaternion rotationFront;
    private Quaternion rotationBack;

    [Header("Audio")]
    [SerializeField] private EventReference fallSFX;
    [SerializeField] private EventReference hookAttachSFX;
    [SerializeField] private EventReference hookReleaseSFX;
    [SerializeField] private EventReference jumpSFX;
    [SerializeField] private EventReference dashSFX;
    [SerializeField] private EventReference deathSFX;
    [SerializeField] private EventReference respawnSFX;
    [SerializeField] private EventReference checkpointSFX;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        spriteRenderer = transform.GetComponentsInChildren<SpriteRenderer>();
        arrowHead = transform.GetChild(4).GetChild(2).gameObject;
        lineDashCloser = transform.GetChild(4).GetChild(0).GetComponent<LineRenderer>();
        LineCloserPos = transform.GetChild(4).GetChild(0).gameObject;
        lineDashOver = transform.GetChild(4).GetChild(1).GetComponent<LineRenderer>();
        anim = GetComponent<Animator>();
        ChangeAnim("idle");
        OnInit();
    }

    // Update is called once per frame
    void Update()
    {

        if (freeze)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (rb.linearVelocityX > 0.1f)
        {
            isFacingRight = true;
        }

        else if (rb.linearVelocityX < -0.1f)
        {
            isFacingRight = false;
        }
        if (isFacingRight)
        {
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }
        else if (!isFacingRight)
        {
            transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
        }

        //Jump
        isGrounded = CheckGround();

        if (MathF.Abs(rb.linearVelocityX) > 0.1f)
        {
            jumpVelocity = MathF.Abs(rb.linearVelocityX);
        }

        if (isGrounded)
        {
            StopAllCoroutines();
            //airJumped = false;
            groundTime += Time.fixedDeltaTime;

            if (justOnAir)
            {
                rb.linearVelocity = Vector2.zero;
                if (currentAnimName != "fall")
                {
                    ChangeAnim("fall");
                    if (Time.time >= ignoreFallSFXUntil)
                    {
                        RuntimeManager.PlayOneShot(fallSFX);
                    }
                    Invoke(nameof(AnimDelay), 0.23f);
                }

            }

            fallTime = 0f;
            rb.gravityScale = 1.5f;

            if (Input.GetKeyDown(KeyCode.Space))
            {

                StartJumping();


            }



            if (!justOnAir && !isJumping)
            {
                ChangeAnim("idle");
            }
        }



        if (!isGrounded)
        {
            groundTime = 0f;
        }


        if (Input.GetKeyUp(KeyCode.Space) && !sticked && isJumping && !canWallJump)
        {
            if (rb.linearVelocityY > 0.1f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);
            }
            isJumping = false;
            rb.gravityScale = airGravity;

        }

        if (rb.linearVelocityY < -0.1f && !sticked && !canWallJump)
        {
            ChangeAnim("fallOnAir");
            justOnAir = true;
        }

        if (rb.linearVelocityY < 0.1 && !canWallJump && !dashed && !sticked)
        {
            fallTime += Time.deltaTime;
            Falling();
        }

        CheckInput();

    }

    private void FixedUpdate()
    {

        //hook
        bestPos = -1;

        lastDistance = float.MaxValue;

        for (int i = 0; i < anchor.transform.childCount; i++)
        {
            recentDistance = Vector2.Distance(transform.position, anchor.transform.GetChild(i).position);
            if (recentDistance < lastDistance && recentDistance < anchor.transform.GetChild(i).GetComponent<Anchor>().jointRadius)
            {
                lastDistance = recentDistance;
                bestPos = i;
            }

        }

        if (sticked)
        {
            hookTime += Time.deltaTime;
            if (hookTime < 1f)
            {
                rb.gravityScale = hookGravity.Evaluate(hookTime);
            }
            else
            {
                rb.gravityScale = hookGravity.Evaluate(1f);
            }

            Vector2 stringVector = rb.position - (Vector2)jointPos;
            Vector2 dir = stringVector.normalized;

            tiepTuyen = new Vector2(-dir.y, dir.x);

            rb.position = (Vector2)jointPos + dir * hookDistance;

            swingVelocity = Vector2.Dot(rb.linearVelocity, tiepTuyen);

            if (Mathf.Abs(swingVelocity) > 0.1f)
            {
                hookSign = Mathf.Sign(swingVelocity);
            }

            rb.linearVelocity = tiepTuyen * swingVelocity;

        }

        lastBestPosSelected = bestPos;


        //dash
        dashDirection = Vector3.zero;
        bestBall = -1;
        for (int i = 0; i < lightBall.transform.childCount; i++)
        {
            recentDistance = Vector2.Distance(transform.position, lightBall.transform.GetChild(i).transform.position);
            if (recentDistance < lightBall.transform.GetChild(i).GetComponent<LightBall>().jointRadius)
            {
                dashDirection = (lightBall.transform.GetChild(i).transform.position - transform.position).normalized;
                bestBall = i;

            }
        }
        lastBall = bestBall;


    }

    private void LateUpdate()
    {
        if (isHookShooting)
        {
            if (!Input.GetKey(KeyCode.Space))
            {
                CancelHook();
            }
            else
            {
                hookShootTime += Time.deltaTime;

                float t = Mathf.Clamp01(
                    hookShootTime / hookShootDuration);

                lineRenderer.SetPosition(0, transform.position);

                lineRenderer.SetPosition(1,
                    Vector3.Lerp(transform.position, jointPos, t));

                if (t >= 1f)
                {
                    AttachHook();
                }
            }
        }
        else if (sticked)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, jointPos);
        }

        if (dashDirection != Vector3.zero && bestBall != -1 && dashed == false)
        {
            ball = lightBall.transform.GetChild(bestBall).GetComponent<LightBall>();
            direction = dashDirection.normalized;
            endPosition = (Vector2)ball.transform.position + direction * ball.jointRadius;

            lineDashOver.enabled = true;
            lineDashCloser.enabled = true;
            lineDashCloser.SetPosition(0, LineCloserPos.transform.position);
            lineDashCloser.SetPosition(1, ball.transform.position - new Vector3(direction.x * 1.3f, direction.y * 1.35f, 0));
            lineDashOver.SetPosition(0, ball.transform.position - new Vector3(direction.x * 0.2f, 0, 0));
            lineDashOver.SetPosition(1, endPosition);

            arrowHead.GetComponent<SpriteRenderer>().enabled = true;
            arrowHead.transform.position = ball.transform.position - new Vector3(direction.x * 1.3f, direction.y * 1.3f, 0);

            float angle = Mathf.Atan2(direction.y, direction.x)
                          * Mathf.Rad2Deg;

            arrowHead.transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            arrowHead.GetComponent<SpriteRenderer>().enabled = false;
            lineDashOver.enabled = false;
            lineDashCloser.enabled = false;
        }
    }

    private void OnInit()
    {
        isFacingRight = true;
        spawnPos = transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

    }
    private void LevelReset()
    {
        ResetFallSFX();
        CancelHook();
        isFacingRight = true;
        ChangeAnim("idle");
        transform.position = spawnPos;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 1.5f;
        RuntimeManager.PlayOneShot(respawnSFX);
        freeze = false;
    }

    public void ChangeAnim(string animName)
    {
        if (currentAnimName != animName)
        {
            anim.ResetTrigger(currentAnimName);
            currentAnimName = animName;
            anim.SetTrigger(currentAnimName);
        }
    }

    private void AnimDelay()
    {
        if (currentAnimName == "fall")
        {
            justOnAir = false;
        }
    }

    private void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            LevelReset();
        }
        //hook
        if (Input.GetKeyDown(KeyCode.Space) && bestPos != -1 && !sticked)
        {
            jointPos = anchor.transform.GetChild(bestPos).position;
            lastBestPosJoint = bestPos;

            hookShootTime = 0f;
            isHookShooting = true;

            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position);
            lineRenderer.enabled = true;
        }
        if (Input.GetKeyUp(KeyCode.Space) && sticked)
        {
            ChangeAnim("startJump");
            lineRenderer.enabled = false;

            float t = Mathf.InverseLerp(0f, 20f, swingVelocity);
            releaseSpeed = Mathf.Lerp(9f, 4f, t);
            float directionX = Mathf.Sign(tiepTuyen.x * hookSign);

            rb.linearVelocity =
                new Vector2(factorX * directionX, factorY)
                * releaseSpeed + rb.linearVelocity;

            rb.gravityScale = airGravity;
            sticked = false;

            RuntimeManager.PlayOneShot(hookReleaseSFX);

        }
        //dash
        if (Input.GetKeyDown(KeyCode.Space) && dashDirection != Vector3.zero && !isHookShooting && bestBall != -1 && dashed == false)
        {
            //arrowHead.GetComponent<SpriteRenderer>().enabled = false;
            //lineDashOver.enabled = false;
            //lineDashCloser.enabled = false;
            ChangeAnim("sticked");
            dashed = true;
            StartCoroutine(Dashing());
            RuntimeManager.PlayOneShot(dashSFX);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameplayUI.PauseGame();
        }

    }
    private bool CheckGround()
    {
        Vector2 boxCenter = (Vector2)transform.position + boxCenterOffset;
        Collider2D hit = Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
        return hit != null;
    }

    private void Falling()
    {
        if (fallTime <= 1f)
        {
            rb.gravityScale = gravityCurve.Evaluate(fallTime);
        }
        else
        {
            rb.gravityScale = gravityCurve.Evaluate(1f);
        }

    }
    public void ResetFallSFX()
    {
        justOnAir = false;
        CancelInvoke(nameof(AnimDelay));

        ignoreFallSFXUntil = Time.time + 0.5f;
    }

    private void StartJumping()
    {

        float wallJumpForce = 0f;
        if (canWallJump)
        {
            ChangeAnim("jumpStraight");
            wallJumpForce = jumpForce;
        }
        else
        {
            ChangeAnim("startJump");
        }

        justOnAir = false;
        isJumping = true;
        if (groundTime < 0.1f)
        {
            rb.linearVelocity = new Vector2(isFacingRight ? 1f * (jumpVelocity + wallJumpForce)
                : -1f * (jumpVelocity + wallJumpForce), 0.7f * (jumpForce + wallJumpForce));

        }
        else
        {

            rb.linearVelocity = new Vector2(isFacingRight ? 1f : -1f, 0.7f) * (jumpForce + wallJumpForce);
        }
        jumpTime = 0f;
        StartCoroutine(OnJumping());
        RuntimeManager.PlayOneShot(jumpSFX);
    }
    public void PlayJumpSFX()
    {
        RuntimeManager.PlayOneShot(jumpSFX);
    }

    private IEnumerator OnJumping()
    {
        while (jumpTime <= 1f && !sticked)
        {
            jumpTime += Time.fixedDeltaTime;
            rb.gravityScale = gravityCurve.Evaluate(jumpTime);
            yield return null;
        }
        if (jumpTime > 1f && !sticked)
        {
            isJumping = false;
            rb.gravityScale = airGravity;
        }

    }

    private void StartParticle()
    {
        bloodFront.Play();
        bloodBack.Play();
    }

    private IEnumerator Dashing()
    {
        Vector2 direction = dashDirection.normalized;
        float distance = Vector2.Distance(rb.position, endPosition);

        float maxSpeed = ball.dashForce;

        float originGravity = rb.gravityScale;
        float originDamping = rb.linearDamping;

        rb.gravityScale = 0f;
        rb.linearDamping = 0f;

        float holdDuration = distance * maxVelocityHoldTime / maxSpeed;

        Vector2 beginVelocity = rb.linearVelocity;
        float momentum = Mathf.Max(0f, Vector2.Dot(beginVelocity, direction)) + maxSpeed;
        float endSpeed = momentum * 0.5f;
        float time = 0f;
        while (time < holdDuration)
        {
            time += Time.fixedDeltaTime;
            rb.linearVelocity = direction * momentum;
            yield return new WaitForFixedUpdate();
        }

        float remainDistance = Mathf.Max(0f, Vector2.Dot(endPosition - rb.position, direction));
        float averageSpeed = (momentum + endSpeed) * 0.5f;
        float lerpDuration = remainDistance / averageSpeed;
        time = 0f;
        while (time < lerpDuration)
        {
            float t = Mathf.Clamp01(time / lerpDuration);
            rb.linearVelocity = (direction * Mathf.Lerp(momentum, endSpeed, t));
            time += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.gravityScale = originGravity;
        rb.linearDamping = originDamping;
        dashed = false;


    }
    private void AttachHook()
    {
        isHookShooting = false;

        ChangeAnim("sticked");

        hookTime = 0f;
        rb.gravityScale = ropeGravity;

        hookDistance = Vector2.Distance(
            transform.position, jointPos);

        rb.angularVelocity = 0f;
        isJumping = false;

        Vector2 dir = (rb.position - (Vector2)jointPos).normalized;
        tiepTuyen = new Vector2(-dir.y, dir.x);
        swingVelocity = Vector2.Dot(rb.linearVelocity, tiepTuyen);
        hookSign = Mathf.Sign(swingVelocity);

        sticked = true;

        RuntimeManager.PlayOneShot(hookAttachSFX);
    }

    private void CancelHook()
    {
        isHookShooting = false;
        sticked = false;
        hookShootTime = 0f;

        lineRenderer.enabled = false;
    }
    private void OnDrawGizmos()
    {
        Vector2 boxCenter = (Vector2)transform.position + boxCenterOffset;
        Gizmos.DrawWireCube(boxCenter, boxSize);
        Gizmos.color = Color.green;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "CheckPoint")
        {
            spawnPos = transform.position;
            RuntimeManager.PlayOneShot(checkpointSFX);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!freeze && collision.gameObject.CompareTag("Spike") || collision.gameObject.CompareTag("Border"))
        {
            RuntimeManager.PlayOneShot(deathSFX);
            CancelHook();
            freeze = true;
            Invoke(nameof(LevelReset), 1f);
            ContactPoint2D contact = collision.contacts[0];
            Vector2 normal = contact.normal;
            pos = contact.point;
            float angle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
            rotationFront = Quaternion.Euler(0, 0, angle - 90f);
            rotationBack = Quaternion.Euler(0, 0, angle - 180f);
            bloodFront = Instantiate(particle, pos, rotationFront);
            bloodBack = Instantiate(hemisphereParticle, pos, rotationBack);
            transform.rotation = rotationFront;
            ChangeAnim("die");
            Invoke(nameof(StartParticle), 0.15f);
        }

    }

}
