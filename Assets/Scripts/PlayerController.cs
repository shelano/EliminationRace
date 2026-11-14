
using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public AudioSource playerAudio;
    public AudioClip jumpSound;
    public AudioClip speedBoostSound;
    public AudioClip energyBlastSound;
    public AudioClip shieldSound;
    public float moveSpeed = 3f;
    public float jumpForce = 7f;

    public KeyCode jumpKey = KeyCode.W;
    public KeyCode boosterKey = KeyCode.D;

    public LayerMask groundLayer;

    public Transform opponent;
    public GameObject energyBlastPrefab;
    public float attackDirection = 1f;

    public float boosterMultiplier = 1.7f;
    public float boosterDuration = 3f;

    public float shieldDuration = 5f;
    public float slowDuration = 1.5f;
    public float slowMultiplier = 0.5f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private bool isGrounded;
    private bool canJump = true;
    private bool hasLeftGround = false;
    private bool jumpRequested = false;

    private bool hasBooster = false;
    private bool boosterActive = false;
    private bool shieldActive = false;
    private bool isSlowed = false;

    private float hurdleSlowUntil;

    // 0 = Speed, 1 = Shield, 2 = Energy Blast
    private int boosterType;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        
        if (Input.GetKeyDown(jumpKey))
        {
            jumpRequested = true;
        }

        if (Input.GetKeyDown(boosterKey)
            && hasBooster)
        {
            ActivateBooster();
        }
    }

    void FixedUpdate()
    {
        Bounds bounds = playerCollider.bounds;

        Vector2 groundCheckPosition = new Vector2(
            bounds.center.x,
            bounds.min.y - 0.05f
        );

        Vector2 groundCheckSize = new Vector2(
            bounds.size.x * 0.8f,
            0.08f
        );

        isGrounded = Physics2D.OverlapBox(
            groundCheckPosition,
            groundCheckSize,
            0f,
            groundLayer
        ) != null;

        if (!isGrounded && !canJump)
        {
            hasLeftGround = true;
        }

        if (isGrounded && hasLeftGround)
        {
            canJump = true;
            hasLeftGround = false;
        }

        float currentSpeed = moveSpeed;

        if (RaceManager.Instance != null)
{
    currentSpeed = RaceManager.Instance.GetRaceSpeed();
}

        if (boosterActive)
        {
            currentSpeed *= boosterMultiplier;
        }

        if (isSlowed)
        {
            currentSpeed *= slowMultiplier;
        }

        if (Time.time < hurdleSlowUntil)
        {
            currentSpeed *= 0.6f;
        }

        rb.linearVelocity = new Vector2(
            currentSpeed,
            rb.linearVelocity.y
        );

        if (jumpRequested && isGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                0f
            );

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            PlaySound(jumpSound);

            canJump = false;
            hasLeftGround = false;
        }

        jumpRequested = false;
    }

    public bool CanCollectMysteryItem()
    {
        return !hasBooster;
    }

    public void CollectMysteryItem()
    {
        if (hasBooster) return;

        boosterType = Random.Range(0, 3);
        hasBooster = true;

        if (boosterType == 0)
            Debug.Log(gameObject.name + " hat Speed Boost gesammelt!");

        else if (boosterType == 1)
            Debug.Log(gameObject.name + " hat ein Shield gesammelt!");

        else if (boosterType == 2)
            Debug.Log(gameObject.name + " hat Energy Blast gesammelt!");
    }

    void ActivateBooster()
    {
        hasBooster = false;

        if (boosterType == 0)
        {
            StartCoroutine(ActivateSpeedBoost());
        }
        else if (boosterType == 1)
        {
            StartCoroutine(ActivateShield());
        }
        else if (boosterType == 2)
        {
            ShootEnergyBlast();
        }
    }

    IEnumerator ActivateSpeedBoost()
    {
        boosterActive = true;

        PlaySound(speedBoostSound);

        Debug.Log(gameObject.name + " ist schneller!");

        yield return new WaitForSeconds(boosterDuration);

        boosterActive = false;

        Debug.Log("Speed Boost beendet!");
    }

    IEnumerator ActivateShield()
    {
        shieldActive = true;

        PlaySound(shieldSound, 2.5f);

        Debug.Log(gameObject.name + " hat ein Schutzschild!");

        yield return new WaitForSeconds(shieldDuration);

        shieldActive = false;

        Debug.Log("Schutzschild abgelaufen!");
    }



void ShootEnergyBlast()
{
    if (energyBlastPrefab == null)
    {
        Debug.LogWarning("Energy Blast Prefab fehlt!");
        return;
    }

    // Beide Spieler schießen immer nach rechts
    float direction = 1f;

    Vector3 spawnPosition = transform.position
        + Vector3.right * 0.7f;

    GameObject blast = Instantiate(
        energyBlastPrefab,
        spawnPosition,
        Quaternion.identity
    );

    EnergyBlast attack = blast.GetComponent<EnergyBlast>();

    attack.Initialize(this, direction);

    PlaySound(energyBlastSound, 1.5f);

    Debug.Log(gameObject.name + " schießt nach rechts!");
}



    public void ReceiveAttack()
    {
        if (shieldActive)
        {
            shieldActive = false;

            Debug.Log(gameObject.name + " hat den Angriff abgewehrt!");
        }
        else
        {
            StartCoroutine(ReceiveSlowAttack());
        }
    }

    public void HitHurdle()
{
    hurdleSlowUntil = Time.time + 1f;
}

    IEnumerator ReceiveSlowAttack()
    {
        isSlowed = true;

        Debug.Log(gameObject.name + " wurde verlangsamt!");

        yield return new WaitForSeconds(slowDuration);

        isSlowed = false;

        Debug.Log("Verlangsamung beendet!");
    }

    void PlaySound(AudioClip clip, float volume = 1f)
    {
    if (playerAudio != null && clip != null)
    {
        playerAudio.PlayOneShot(clip, volume);
    }
}
}


