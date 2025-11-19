using UnityEngine;
using UnityEngine.UI;

public class UISiundController : MonoBehaviour
{
    public Slider _musicSlider, _sfxSldier;

    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();
    }

    public void ToggleSFX()
    {
        AudioManager.Instance.ToggleSFX();
    }

    public void MusicVolume()
    {
        AudioManager.Instance.MusicVolume(_musicSlider.value);
    }

    public void SFXVolume()
    {
        AudioManager.Instance.SFXVolume(_sfxSldier.value);
    }
}
