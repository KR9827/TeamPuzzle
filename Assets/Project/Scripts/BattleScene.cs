using UnityEngine;

public class BattleScene : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;       // アタッチするAudioSource
    [SerializeField] private AudioClip battleBGM;           // 戦闘BGM
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayBGM(battleBGM);
    }

    void PlayBGM(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}
