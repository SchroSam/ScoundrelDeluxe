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
    private GameObject mobileUI;
    //private float origSwooshScaleX;

    void Start()
    {
        mobileUI = GameObject.Find("MobileUI");

        #if UNITY_ANDROID
        Application.targetFrameRate = 60;

        #else
        QualitySettings.vSyncCount = 1;
        mobileUI.SetActive(false);
        #endif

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
        #if UNITY_ANDROID
        FindFirstObjectByType<ReturnArchM>().OnPointerEnter();
        #endif

        origSwooshX = swoosh.transform.position.x;
        //origSwooshScaleX = swoosh.transform.localScale.x;
        swoosh.GetComponent<Image>().enabled = true;

        AudioPlayer.instance.StopMusic();
        AudioPlayer.instance.PlaySFX("Start");

        Sequence sq = DOTween.Sequence();

        sq.Append(swoosh.transform.DOLocalMoveX(-222.0f, 1.8f));

        sq.Join(swoosh.transform.DOScaleX(2f, 1.8f).OnComplete(()=> 
        {
            // turn main menu off and game screen on
            GetComponent<Canvas>().enabled = false;
            GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = true;
            //GameObject.Find("GameCanvas").GetComponent<AudioSource>().Play();
            
            AudioPlayer.instance.PlayMusic(AudioPlayer.instance.musicClips[Random.Range(1, 5)].clip.name);

            // assign player archetype
            ScoundrelGame.instance.ChooseArch(p);
            newGameButton.GetComponent<Button>().interactable = true;

            //Reset swoosh
            swoosh.GetComponent<Image>().enabled = false;
            swoosh.transform.position = new Vector3(origSwooshX, swoosh.transform.position.y, swoosh.transform.position.z);
            swoosh.transform.localScale = new Vector3(1, 1, 1);
        }));

        
    }



}
