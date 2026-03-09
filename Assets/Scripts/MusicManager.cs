using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
  
    public string mainMenuSceneName = "MainMenu";
    public string mainGameSceneName = "MainGame";
    public AudioClip menuMusic;   
    public AudioClip gameMusic;  

    [Range(0f, 1f)]
    public float volume = 0.7f;
    private AudioSource source;
    private static MusicManager instance;

    void Awake()
    {
      
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f; // 2D
        source.volume = volume;
        SceneManager.sceneLoaded += OnSceneLoaded; 
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        // Keep volume in sync
        if (source != null) source.volume = volume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        if (sceneName == mainMenuSceneName)
        {
            PlayClip(menuMusic);
        }
        else if (sceneName == mainGameSceneName)
        {
            PlayClip(gameMusic);
        }
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || source == null) return;

        // If it's already playing this clip, don't restart
        if (source.clip == clip && source.isPlaying) return;

        source.Stop();
        source.clip = clip;
        source.loop = true;
        source.Play();
    }
}