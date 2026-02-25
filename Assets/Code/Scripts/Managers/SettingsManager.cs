using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer; 
    public void SetVolume(float volume)
    {
        _audioMixer.SetFloat("Volume", Mathf.Log10(volume)*20);
    }

    public void SetMouseSense(float sense)
    {

    }
}
