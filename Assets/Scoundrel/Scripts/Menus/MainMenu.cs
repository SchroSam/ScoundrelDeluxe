using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[System.Serializable]
public enum Archetype{Knight, Wizard, Elf, Warrior}

public class MainMenu : MonoBehaviour
{
    private GameObject newGameButton;
    private GameObject howToPlayCanvas;
    private GameObject swoosh;
    private float origSwooshX;

    void Start()
    {
        QualitySettings.vSyncCount = 1;
        howToPlayCanvas = GameObject.Find("HowToPlayCanvas");
        newGameButton = GameObject.Find("NewGameButton");
        swoosh = GameObject.Find("Swoosh");

        AudioPlayer.instance.PlayMusic("14 - Tales of Firelight Town");
    }

    public void HowToPlay(string menuName)
    {
        Menu menuFrom = menuName == "GameCanvas" ? Menu.GameCanvas : Menu.MainMenu;

        if(menuFrom == Menu.MainMenu)
            GetComponent<Canvas>().enabled = false;
        else if(menuFrom == Menu.GameCanvas)
            GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = false;

        howToPlayCanvas.GetComponent<Canvas>().enabled = true;
        // howToPlayCanvas.GetComponent<HowToPlayMenu>().ResetSlides();
        howToPlayCanvas.GetComponent<HowToPlayMenu>().menuFrom = menuFrom;
        AudioPlayer.instance.PlayMusic("08 - Shop");
    }

    public void Knight()
    {
        StartGame(Archetype.Knight);
    }

    public void Wizard()
    {
        StartGame(Archetype.Wizard);
    }

    public void Elf()
    {
        StartGame(Archetype.Elf);
    }

    public void Warrior()
    {
        StartGame(Archetype.Warrior);
    }

    public void StartGame(Archetype p)
    {
        origSwooshX = swoosh.transform.position.x;
        swoosh.GetComponent<Image>().enabled = true;

        AudioPlayer.instance.StopMusic();
        AudioPlayer.instance.PlaySFX("Start");
        
        swoosh.transform.DOLocalMoveX(-222.0f, 1.8f).OnComplete(()=> 
        {
            // turn main menu off and game screen on
            GetComponent<Canvas>().enabled = false;
            GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = true;
            //GameObject.Find("GameCanvas").GetComponent<AudioSource>().Play();
            
            AudioPlayer.instance.PlayMusic(AudioPlayer.instance.musicClips[Random.Range(1, 5)].clip.name);

            // assign player archetype
            ScoundrelGame.instance.ChooseArch(p);
            newGameButton.GetComponent<Button>().interactable = true;
            swoosh.GetComponent<Image>().enabled = false;
            swoosh.transform.position = new Vector3(origSwooshX, swoosh.transform.position.y, swoosh.transform.position.z);
        });

        
    }



}
