using UnityEngine;

public sealed class BackgroundMusic : MonoBehaviour {
  [SerializeField] private AudioClip musicClip;

  private static BackgroundMusic instance;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void ResetInstance() {
    instance = null;
  }

  private void Awake() {
    if (instance != null && instance != this) {
      Destroy(gameObject);
      return;
    }

    instance = this;
    DontDestroyOnLoad(gameObject);

    if (musicClip == null) {
      Debug.LogError("BackgroundMusic requires a music clip.", this);
      return;
    }

    AudioSource audioSource = GetComponent<AudioSource>();
    if (audioSource == null) {
      audioSource = gameObject.AddComponent<AudioSource>();
    }

    audioSource.clip = musicClip;
    audioSource.loop = true;
    audioSource.volume = 0.25f;
    audioSource.playOnAwake = false;
    audioSource.spatialBlend = 0f;
    audioSource.Play();
  }
}
