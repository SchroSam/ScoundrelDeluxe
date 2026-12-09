using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine;

public class ReturnArchM : MonoBehaviour, IPointerEnterHandler
{
    public List<ArchToolTip> archToolTips;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void OnPointerEnter(PointerEventData eventData)
    {
        #if UNITY_ANDROID
        archToolTips[ArchToolTip.whoIndex].GetComponent<ArchToolTip>().OnPointerExit(eventData);
        #endif
    }
}
