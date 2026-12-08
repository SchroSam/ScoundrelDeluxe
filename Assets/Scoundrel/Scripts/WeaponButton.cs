using UnityEngine;
using UnityEngine.UI;

public class WeaponButton : WigglyButton
{
    public bool isElfWeapon = false;
    public bool isReadied = false;
    public bool isFireBall = false;
    private Material cardMaterial;
    private Material rootCardMaterial;

    public void SetCardArt(CardOnObj card)
    {
        Image cardArtImage = card.transform.Find("Art").GetComponent<Image>();
        Image buttonArtImage = transform.Find("Art").GetComponent<Image>();
        Image rootImage = GetComponent<Image>();

        buttonArtImage.sprite = cardArtImage.sprite;
        if(cardMaterial != null)
            Destroy(cardMaterial);
        if(rootCardMaterial != null)
            Destroy(rootCardMaterial);

        cardMaterial = null;
        rootCardMaterial = null;
        buttonArtImage.material = cardMaterial;
        rootImage.sprite = Deck.instance.baseUiSprite;
        rootImage.material = null;

        if(card.card.foilType != FoilType.None)
        {
            cardMaterial = new Material(cardArtImage.material);
            buttonArtImage.material = cardMaterial;

            rootCardMaterial = new Material(cardMaterial);
            rootCardMaterial.SetTexture("_BaseTexture", Deck.instance.baseUiSprite.texture);
            rootCardMaterial.SetTexture(
                "_Holo_Mask",
                card.card.foilType == FoilType.SkullStamp
                    ? Deck.instance.skullStamp.texture
                    : Deck.instance.baseUiSprite.texture
            );
            rootImage.material = rootCardMaterial;
        }
    }

    void OnDestroy()
    {
        if(cardMaterial != null)
            Destroy(cardMaterial);
        if(rootCardMaterial != null)
            Destroy(rootCardMaterial);
    }

    public void WeaponSelected()
    {
        ScoundrelGame.instance.SelectWeaponToggle(this);
    }
}
