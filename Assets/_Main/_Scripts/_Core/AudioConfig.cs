using UnityEngine;

[CreateAssetMenu(fileName = "AudioConfig", menuName = "Audio/Audio Config")]
public class AudioConfig : ScriptableObject
{
    public static AudioConfig audioConfig;

    [Header("Игровой эмбиент")]
    public AudioData embient;

    [Header("звук шага 1")]
    public AudioData topTop;

}

[System.Serializable]
public class AudioData
{
    [Header("Клип")]
    public AudioClip clip;

    [Header("Параметры воспроизведения")]
    [Range(0f, 1f)]
    public float volume = 1f;

    [Range(-3f, 3f)]
    public float pitch = 1f;

    [Range(0f, 1f)]
    [Header("0 = 2D, 1 = 3D")]
    public float spatialBlend = 0f;

    public bool loop = false;

    [Tooltip("Задержка перед воспроизведением в секундах")]
    public float delay = 0f;

    [Tooltip("Случайный разброс высоты тона (для вариативности)")]
    [Range(0f, 0.5f)]
    public float pitchVariation = 0f;

    [Tooltip("Случайный разброс громкости")]
    [Range(0f, 0.5f)]
    public float volumeVariation = 0f;
}