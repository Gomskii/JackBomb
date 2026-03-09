using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Bomb : MonoBehaviour
{
    public bool isLit = false;
    public Material litMaterial;
    public Material idleMaterial;
    private MeshRenderer meshRenderer;

    // Pickup sounds
    public AudioClip collectClip;
    [Range(0f, 1f)] public float collectVolume = 1f;

    void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();

        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;
    }

    public void SetLit(bool state)
    {
        isLit = state;
        if (meshRenderer != null)
        {
            if (isLit && litMaterial != null)
                meshRenderer.material = litMaterial;
            else if (!isLit && idleMaterial != null)
                meshRenderer.material = idleMaterial;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log("Bomb collected: trigger fired");

        // played through player audio source
        if (collectClip != null)
        {
            AudioSource playerAudio = other.GetComponent<AudioSource>();
            if (playerAudio == null) playerAudio = other.GetComponentInParent<AudioSource>();
            if (playerAudio == null) playerAudio = other.GetComponentInChildren<AudioSource>();

            if (playerAudio != null)
            {
                playerAudio.PlayOneShot(collectClip, collectVolume);
               
            }

         
        }

        if (BombManager.Instance != null)
        {
            BombManager.Instance.OnBombCollected(this);
        }
        Camera.main.GetComponent<CameraShake>().ShakeCamera(0.2f, 0.3f);
        Destroy(gameObject);
    }
}