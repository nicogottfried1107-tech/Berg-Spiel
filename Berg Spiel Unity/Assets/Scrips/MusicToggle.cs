using UnityEngine;
using UnityEngine.UI;

public class MusicToggle : MonoBehaviour
{
    public Image musicButtonImage;

    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    public AudioSource music;

    private bool musicOn = true;

    void Start()
    {
        musicOn = Var.musicOn;
        UpdateButton();
        if(musicOn)
        {
            music.Play();
        }
        else
        {
            music.Pause();
        }
    }

    public void ToggleMusic()
    {
        musicOn = !musicOn;
        Var.musicOn = musicOn;
        if (!musicOn)
        {
            music.Pause();
        }
        else
        {
            music.Play();
        }
        


        //AudioListener.pause = !musicOn;

        UpdateButton();
    }

    void UpdateButton()
    {
        musicButtonImage.sprite = musicOn
            ? musicOnSprite
            : musicOffSprite;
    }
}
