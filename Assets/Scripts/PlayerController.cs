using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
 
    public float moveSpeed = 10f;
    public float jumpForce = 12f;
    public float gravity = -30f;

    [Range(0f, 1f)]
    public float jumpCutMultiplier = 0.35f;

    [Range(0, 1)]
    public float flutterStrength = 0.4f;
    private Animator animator;

    // lives
    public int lives = 3;
    public float respawnDelay = 0.15f;
    public string mainMenuSceneName = "MainMenu";

    //sounds
    public AudioClip runClip;       
    public AudioClip jumpClip;      
    public AudioClip deathClip;     
    public AudioClip gameOverClip;  
    [Range(0f, 1f)] public float sfxVolume = 1f;
   
    public ParticleSystem deathVfxPrefab;

    public float runSoundMinInput = 0.1f;
    public float runStopGrace = 0f;
    public float invincibilityDuration = 1.5f;
    public float blinkInterval = 0.08f;


    private AudioSource runSource; // loop only
    private AudioSource sfxSource; // one-shots

    private float runStopTimer;

    private bool isInvincible;
    private Renderer[] renderers;
    private Coroutine invincibleRoutine;

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 startPosition;
    private bool isDead;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;

        runSource = GetOrCreateChildAudioSource("RunAudio");
        sfxSource = GetOrCreateChildAudioSource("SFXAudio");

        runSource.playOnAwake = false;
        runSource.loop = false;
        runSource.clip = null;

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.clip = null;

        renderers = GetComponentsInChildren<Renderer>(true);
    }

    void Update()
    {
        if (isDead) return;

        bool isGrounded = controller.isGrounded;
        if (animator != null)
            animator.SetBool("IsJumping", !isGrounded);

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;
        float horizontalInput = Input.GetAxis("Horizontal");
        // Face direction of movement along Z axis
        if (horizontalInput > 0.01f)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f); // positive Z = face right
        }
        else if (horizontalInput < -0.01f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f); // negative Z = face left
        }
        // Animator movement blend working
        if (animator != null)
        {animator.SetFloat("Blend", Mathf.Abs(horizontalInput));
        }
        if (animator != null)
        {bool isRunning = Mathf.Abs(horizontalInput) > 0.1f && isGrounded;
            animator.SetBool("IsRunning", isRunning);
            animator.SetBool("IsJumping", !isGrounded);
            animator.SetBool("IsDead", isDead);
        }
        // Run loop ONLY when the character is grounded
        HandleRunSound(horizontalInput, isGrounded);
        if (Input.GetKeyUp(KeyCode.Space) && velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
        }


        Vector3 move = new Vector3(0f, 0f, horizontalInput);
        controller.Move(move * moveSpeed * Time.deltaTime);



        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            StopRunLoop();
            velocity.y = jumpForce;
            PlaySFX(jumpClip);

            if (animator != null)
                animator.SetBool("IsJumping", true);
        }

        // flutter 
        float currentGravity = gravity;
        if (velocity.y < 0f && Input.GetKey(KeyCode.Space))
            currentGravity *= flutterStrength;

        velocity.y += currentGravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

     
        if (transform.position.x != 0f)
        {
            Vector3 pos = transform.position;
            pos.x = 0f;
            transform.position = pos;
        }
    }

    // Called by bombs
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;

        sfxSource.loop = false;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void KillPlayer()
    {
        if (isInvincible) return;
        Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        // Screen shake on death
        CameraShake shake = Camera.main != null ? Camera.main.GetComponent<CameraShake>() : null;
        if (shake != null) shake.ShakeCamera(0.25f, 0.35f);
        // death particles
        SpawnDeathVFX();
        if (animator != null)
            animator.SetBool("IsDead", true);

        // Stop invincibility
        if (invincibleRoutine != null) StopCoroutine(invincibleRoutine);
        invincibleRoutine = null;
        isInvincible = false;
        SetRenderersVisible(true);

        StopRunLoop();

        lives--;
        FindObjectOfType<LivesUI>().RemoveLife();

        if (lives > 0)
        {
            PlaySFX(deathClip);
            Invoke(nameof(Respawn), respawnDelay);
        }
        else
        {
            PlaySFX(gameOverClip);

            controller.enabled = false;
            SetRenderersVisible(false);

            Invoke(nameof(LoadMenu), 0.8f);
        }
    }

    private void SpawnDeathVFX()
    {
        if (deathVfxPrefab == null) return;

        ParticleSystem vfx = Instantiate(deathVfxPrefab, transform.position, Quaternion.identity);
        vfx.Play();
        float life = vfx.main.duration + vfx.main.startLifetime.constantMax + 0.2f;
        Destroy(vfx.gameObject, life);
    }

    private void LoadMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void Respawn()
    {
        controller.enabled = false;

        transform.position = startPosition;
        velocity = Vector3.zero;

        controller.enabled = true;
        isDead = false;

        SetRenderersVisible(true);

        if (invincibleRoutine != null) StopCoroutine(invincibleRoutine);
        invincibleRoutine = StartCoroutine(RespawnInvincibility());
    }

    private void HandleRunSound(float horizontalInput, bool isGrounded)
    {
        if (runSource == null || runClip == null) return;

        if (isDead || !isGrounded)
        {
            StopRunLoop();
            return;
        }

        bool inputHeld = Mathf.Abs(horizontalInput) > runSoundMinInput;

        if (inputHeld)
        {
            runStopTimer = runStopGrace;

            if (!runSource.isPlaying || runSource.clip != runClip)
            {
                runSource.clip = runClip;
                runSource.loop = true;
                runSource.Play();
            }
            return;
        }

        if (runStopGrace <= 0f)
        {
            StopRunLoop();
            return;
        }

        runStopTimer -= Time.deltaTime;
        if (runStopTimer <= 0f)
            StopRunLoop();
    }

    private void StopRunLoop()
    {
        if (runSource == null) return;

        if (runSource.isPlaying && runSource.clip == runClip)
            runSource.Stop();

        runSource.loop = false;
        runSource.clip = null;
        runStopTimer = 0f;
    }

    private System.Collections.IEnumerator RespawnInvincibility()
    {
        isInvincible = true;

        float t = 0f;
        bool visible = true;

        while (t < invincibilityDuration)
        {
            visible = !visible;
            SetRenderersVisible(visible);

            yield return new WaitForSeconds(blinkInterval);
            t += blinkInterval;
        }

        SetRenderersVisible(true);
        isInvincible = false;
        invincibleRoutine = null;
    }

    private void SetRenderersVisible(bool visible)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].enabled = visible;
        }
    }

    private AudioSource GetOrCreateChildAudioSource(string childName)
    {
        Transform child = transform.Find(childName);
        if (child == null)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            child = go.transform;
        }

        AudioSource a = child.GetComponent<AudioSource>();
        if (a == null) a = child.gameObject.AddComponent<AudioSource>();

        a.playOnAwake = false;
        a.loop = false;
        a.clip = null;
        a.spatialBlend = 0f;

        return a;
    }
}