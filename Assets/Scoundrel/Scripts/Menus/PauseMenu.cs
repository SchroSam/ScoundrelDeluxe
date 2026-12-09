using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class PauseMenu : MonoBehaviour
{
    private MixerController mixer;
    private Slider musicVolumeSlider;
    private Slider sfxVolumeSlider;
    private Slider animSpeedSlider;
    private GameObject quitButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mixer = FindFirstObjectByType<MixerController>();
        musicVolumeSlider = GameObject.Find("VolumeSlider").GetComponent<Slider>();
        sfxVolumeSlider = GameObject.Find("SFXSlider").GetComponent<Slider>();
        animSpeedSlider = GameObject.Find("AnimSpeed").GetComponent<Slider>();

        #if UNITY_EDITOR || !UNITY_WEBGL
        quitButton = GameObject.Find("QuitButton");
        quitButton.GetComponent<Button>().interactable = true;

        #endif
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Alpha1))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        GetComponent<Canvas>().enabled = !GetComponent<Canvas>().enabled;
    }

    public void QuitToDesktop()
    {
        Application.Quit();
    }

    public void ChangeMusicVolume()
    {
        mixer.SetMusicVolume(musicVolumeSlider.value);
    }

    public void ChangeSFXVolume()
    {
        mixer.SetSFXVolume(sfxVolumeSlider.value);
    }

    public void ChangeAnimationSpeed()
    {
        ScoundrelGame.instance.animSpeedMod = 1 - animSpeedSlider.value;
    }
}
