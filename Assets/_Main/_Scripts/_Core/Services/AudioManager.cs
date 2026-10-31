using UnityEngine;

public class AudioManager : MonoBehaviour, IService
{
    public static AudioManager audioManager;

    public void Init()
    {
        audioManager = this;
    }

    public AudioSource Play(AudioData data)
    {
        if (data == null || data.clip == null) return null;

        GameObject tempAudioObject = new("TempAudio_" + data.clip.name);
        DontDestroyOnLoad(tempAudioObject);
        AudioSource audioSource = tempAudioObject.AddComponent<AudioSource>();

        audioSource.clip = data.clip;
        audioSource.volume = Mathf.Clamp01(data.volume + Random.Range(-data.volumeVariation, data.volumeVariation));
        audioSource.pitch = Mathf.Clamp(data.pitch + Random.Range(-data.pitchVariation, data.pitchVariation), -3f, 3f);
        audioSource.spatialBlend = data.spatialBlend;
        audioSource.loop = data.loop;

        if (data.spatialBlend > 0f)
        {
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 1f;
            audioSource.maxDistance = 50f;
        }

        if (data.delay > 0f)
            audioSource.PlayDelayed(data.delay);
        else
            audioSource.Play();

        if (!data.loop)
        {
            float playDuration = (data.clip.length / Mathf.Abs(audioSource.pitch)) + data.delay + 0.1f;
            Destroy(tempAudioObject, playDuration);
        }

        return audioSource;
    }
}
