using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class ArchToolTip : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public static bool animStarted;
    public int whoAmI;
    public static int whoIndex;
    public GameObject toolTipObj;
    private Image GreyOut;
    private float origPosX;
    public float endPosX;
    public float duration = 0.5f;
    public bool primary = true;
    public Button revealButton;

    void Awake()
    {
        if(primary)
        {
            origPosX = toolTipObj.transform.position.x;

            if(endPosX == 0)
                endPosX = transform.position.x;
        }
    }

    void Start()
    {
        GreyOut = GameObject.Find("StartCanvas").transform.Find("GreyOut").GetComponent<Image>();

        if(!primary)
            origPosX = transform.position.x;

        #if UNITY_ANDROID
        if(revealButton != null)
            revealButton.enabled = true;
        #endif
    }

    public void RevealTip()
    {
        if(primary && !animStarted)
        {
            whoIndex = whoAmI;
            animStarted = true;
            GreyOut.enabled = true;
            GreyOut.DOFade(0.8f, duration);
            toolTipObj.transform.DOMoveX(endPosX, duration);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        #if !UNITY_ANDROID
        // Debug.LogWarning("pointEnter");
        RevealTip();
        #endif
    }
    
    
    public void OnPointerExit(PointerEventData eventData)
    {
        #if !UNITY_ANDROID
        // Debug.LogWarning("pointExit");
        ReturnTip();
        #endif
    }

    public void ReturnTip()
    {
        if(!primary)
        {
            GreyOut.DOFade(0, duration).OnComplete(() => GreyOut.enabled = false);
            transform.DOMoveX(origPosX, duration).OnComplete(() => animStarted = false);
        }
    }
}
