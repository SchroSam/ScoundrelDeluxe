using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;

// the top of the deck is the last element in cards
[AutoStaticsCleanup]
public partial class Deck : MonoBehaviour
{
    public static Deck instance;
    public GameObject cardPrefab;
    public List<Card> cards;
    public static List<Card> fullDeck = new List<Card>();
    public List<RectTransform> slotPositions;
    public List<bool> slotsUsed = new List<bool> {false, false, false, false};
    public List<GameObject> cardsOnBoard = new List<GameObject> {null, null, null, null};
    public Sprite smallHearts;
    public Sprite smallDiamonds;
    public Sprite potionLowPercentile;
    public Sprite potionMidPercentile;
    public Sprite potionHighPercentile;
    public Sprite weaponLowPercentile;
    public Sprite weaponMidPercentile;
    public Sprite weaponHighPercentile;

    public Sprite smallClubs;
    public Sprite midClubs;
    public Sprite jackClubs;
    public Sprite queenClubs;
    public Sprite kingClubs;
    public Sprite aceClubs;

    public Sprite smallSpades;
    public Sprite midSpades;
    public Sprite jackSpades;
    public Sprite queenSpades;
    public Sprite kingSpades;
    public Sprite aceSpades;

    public Sprite manaGem;
    public Material foilMat;
    public Sprite baseUiSprite;
    public Sprite skullStamp;

    void Awake()
    {
        // wow singleton!

        if(instance == null)
        {
            instance = this;
            // DontDestroyOnLoad(this);
        }
        else
            Destroy(this);
    }

    public Sequence FlipTop(RectTransform spot, int index)
    {
        // handle ending in game logic
        // if(cards.Count == 0)
        //     FullShuffle();

        Card cardInfo = new Card(cards[cards.Count - 1]);

        // Debug.LogWarning($"{cardInfo.suit} ; {cardInfo.value} ; {cardInfo.slotIndex} ; {cardInfo.foilType} ; {cardInfo.cardArt}");

        cards.RemoveAt(cards.Count - 1);

        // Instantiate on top of the deck, then arc over to the spot.
        // They are not interactable until they get done animating

        //GameObject cardSpawn = Instantiate(cardPrefab, spot.position, Quaternion.identity, spot.parent);
        GameObject cardSpawn = Instantiate(cardPrefab, transform.position, Quaternion.Euler(90f, 0f, 0f), spot.parent);
        Quaternion startRotation = cardSpawn.transform.localRotation;
        cardSpawn.transform.localRotation = startRotation * Quaternion.Euler(180f, 0f, 0f);

        Sequence sq = DOTween.Sequence();
        sq.TogglePause();
        float animationDuration = 0.5f * ScoundrelGame.instance.animSpeedMod;
        sq.Append(cardSpawn.transform.DOJump(spot.position, 50.0f, 1, animationDuration)
        .Join(cardSpawn.transform.DOLocalRotateQuaternion(startRotation, animationDuration))
        .OnComplete(()=> cardSpawn.GetComponent<Button>().interactable = true));
        
        cardSpawn.transform.GetComponent<CardOnObj>().card.suit = cardInfo.suit;
        cardSpawn.transform.GetComponent<CardOnObj>().card.value = cardInfo.value;
        cardSpawn.transform.GetComponent<CardOnObj>().card.slotIndex = index;
        cardSpawn.transform.GetComponent<CardOnObj>().card.foilType = cardInfo.foilType;
        cardSpawn.transform.GetComponent<CardOnObj>().card.cardArt = cardInfo.cardArt;
        cardsOnBoard[index] = cardSpawn;
        TMP_Text topLeftText = cardSpawn.transform.Find("TopLeft").GetComponent<TMP_Text>();
        TMP_Text bottomRightText = cardSpawn.transform.Find("BottomRight").GetComponent<TMP_Text>();
        topLeftText.text = $"{cardInfo.value}{cardInfo.SuitString()}";
        bottomRightText.text = $"{cardInfo.value}{cardInfo.SuitString()}";
        if(cardInfo.suit == Suit.Hearts || cardInfo.suit == Suit.Diamonds)
        {
            topLeftText.color = Color.red;
            bottomRightText.color = Color.red;
        }
        
        GiveCardVisuals(cardSpawn, cardInfo);



        cardSpawn.transform.localScale = Vector3.one * 0.9f;
        transform.GetChild(0).GetComponent<TMP_Text>().text = $"{cards.Count}";

        return sq;
    }

    // Percentage of the deck with a value greater than or equal to this card's value.
    float CalcTopPercentile(int value)
    {
        int cardsGreaterOrEqual = 0;
        foreach (Card deckCard in fullDeck)
        {
            if (deckCard.value >= value)
                cardsGreaterOrEqual++;
        }

        return fullDeck.Count == 0 ? 0f : cardsGreaterOrEqual * 100f / fullDeck.Count;
    }

    void GiveCardVisuals(GameObject obj, Card card)
        {

            Image image = obj.transform.Find("Art").GetComponent<Image>();
            Image rootImage = obj.GetComponent<Image>();
            image.sprite = card.cardArt;

            if(card.foilType != FoilType.None)
            {
                rootImage.sprite = baseUiSprite;
                image.material = foilMat;
                rootImage.material = foilMat;
            }

            Material instance = new Material(image.material);


            if(card.foilType != FoilType.None)
            {
                instance.SetTextureScale("_BaseTexture", Vector2.one);
                instance.SetTextureOffset("_BaseTexture", Vector2.zero);
                instance.SetFloat("_Holo_Offset", Random.Range(0.0f, 100.0f));
                instance.SetVector("_Holo_Direction", new Vector4(Random.Range(1.0f, 2.0f), Random.Range(1.0f, 2.0f)));

                //Full art
                if(card.foilType == FoilType.FullTextured)
                {
                    instance.SetFloat("_Holo_Density", 0.01f);
                    instance.SetFloat("_Holo_Noise_Scale", 42f);
                    instance.SetFloat("_Holo_Anim_Speed", 0.1f);
                    instance.SetFloat("_Holo_Offset", 100.0f);
                    instance.SetVector("_Holo_Direction", new Vector2(0.19f, -0.43f));
                }
                //Full art smooth
                else if(card.foilType == FoilType.FullSmooth)
                {
                    instance.SetFloat("_Holo_Density", 0.01f);
                    instance.SetFloat("_Holo_Noise_Scale", 0.01f);
                    instance.SetFloat("_Holo_Anim_Speed", 0.1f);
                    instance.SetFloat("_Holo_Offset", 100.0f);
                    instance.SetVector("_Holo_Direction", new Vector2(0.19f, -0.43f));
                }
                //Skull stamp
                else if(card.foilType == FoilType.SkullStamp)
                {
                    instance.SetColor("_Holo_Color",  new Color(138f, 0f, 0f));
                    instance.SetFloat("_Holo_Density", 0.01f);
                    instance.SetFloat("_Holo_Offset", 100.0f);
                    instance.SetFloat("_Holo_Anim_Speed", 0.21f);
                    instance.SetFloat("_Holo_Noise_Scale", 0.1f);
                }

                image.material = instance;
                Material rootInstance = new Material(instance);
                rootImage.material = rootInstance;
                image.type = Image.Type.Simple;

                instance.SetTexture("_BaseTexture", card.cardArt.texture);
                rootInstance.SetTexture("_BaseTexture", baseUiSprite.texture);

                if(card.foilType != FoilType.SkullStamp)
                {
                    instance.SetTexture("_Holo_Mask", card.cardArt.texture);
                    rootInstance.SetTexture("_Holo_Mask", baseUiSprite.texture);
                }
                else
                {
                    instance.SetTexture("_Holo_Mask", skullStamp.texture);
                    rootInstance.SetTexture("_Holo_Mask", skullStamp.texture);
                }
            }
            // else
            // {
            //     image.sprite = card.cardArt;
            // }
        }

    public FoilType RandFoilType(Suit suit)
    {
        FoilType foil = FoilType.None;

        if(Random.Range(0, 12) == 0)
        {

            if(suit == Suit.Clubs || suit == Suit.Spades)
                foil = (FoilType)Random.Range(1, 5);
            else
                foil = (FoilType)Random.Range(1, 4);

        }
            
        return foil;
    }

    public Sprite GiveCardArt(Suit suit, int value)
    {
        float percentile = value > 14 ? CalcTopPercentile(value) : (15f - value) / 13f * 100f;

            switch (suit)
            {
                case Suit.Hearts:
                    return GetPercentileTierArt(percentile, potionLowPercentile, potionMidPercentile, potionHighPercentile);

                case Suit.Diamonds:
                    if(ScoundrelGame.instance.player != Archetype.Wizard)
                        return GetPercentileTierArt(percentile, weaponLowPercentile, weaponMidPercentile, weaponHighPercentile);
                    else
                        return manaGem;

                case Suit.Clubs:
                    return GetMonsterArt(suit, value, percentile);

                case Suit.Spades:
                    return GetMonsterArt(suit, value, percentile);

            }

            return skullStamp;
    }

    Sprite GetPercentileTierArt(float percentile, Sprite lowPercentileArt, Sprite midPercentileArt, Sprite highPercentileArt)
    {
        if(percentile < 100f / 3f)
            return lowPercentileArt;
        if(percentile < 200f / 3f)
            return midPercentileArt;
        return highPercentileArt;
    }

    Sprite GetMonsterArt(Suit suit, int value, float perc)
    {
        bool useValue = value <= 14;

        switch (suit)
        {
            case Suit.Clubs:
                if (useValue ? value <= 6 : perc > 61.54f)
                    return smallClubs;
                if (useValue ? value <= 10 : perc > 30.77f)
                    return midClubs;
                if (useValue ? value == 11 : perc > 23.08f)
                    return jackClubs;
                if (useValue ? value == 12 : perc > 15.38f)
                    return queenClubs;
                if (useValue ? value == 13 : perc > 7.69f)
                    return kingClubs;
                return aceClubs;

            case Suit.Spades:
                if (useValue ? value <= 6 : perc > 61.54f)
                    return smallSpades;
                if (useValue ? value <= 10 : perc > 30.77f)
                    return midSpades;
                if (useValue ? value == 11 : perc > 23.08f)
                    return jackSpades;
                if (useValue ? value == 12 : perc > 15.38f)
                    return queenSpades;
                if (useValue ? value == 13 : perc > 7.69f)
                    return kingSpades;
                return aceSpades;

            default:
                return null;
        }
    }

    public void FillSpots()
    {
        Sequence sq = DOTween.Sequence();
        sq.TogglePause();
        //Debug.Log($"FillSpots called - cards.Count: {cards.Count}, slotsUsed: {string.Join(",", slotsUsed)}");
        for (int i = 0; i < slotPositions.Count; i++)
        {
            if(!slotsUsed[i]){
                slotsUsed[i] = true;
                //Debug.Log($"Filling slot {i} - cards remaining: {cards.Count}");

                sq.Append(FlipTop(slotPositions[i], i));
                //sq.AppendInterval(0.1f);
            }                
        }

        sq.PlayForward();
    }

    //Fisher-Yattes random list scramble
    public void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1); // UnityEngine.Random
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }

    public void FullShuffle()
    {
        cards = new List<Card>(fullDeck);
        Shuffle();
    }

    public void TuckCards()
    {
        GameObject[] cardsObj = GameObject.FindGameObjectsWithTag("Card");
        List<Card> tuckedCards = new List<Card>();

        foreach(GameObject obj in cardsObj)
        {
            var cardData = obj.GetComponent<CardOnObj>().card;
            // Create a new Card with the same suit and value
            tuckedCards.Add(new Card(cardData.suit, cardData.value, cardData.cardArt, cardData.foilType));
            Destroy(obj);
        }

        // Insert all tucked cards at the bottom of the deck (beginning of list)
        cards.InsertRange(0, tuckedCards);

        slotsUsed = new List<bool> {false, false, false, false};

        //done = true;
    }


    public void CreateNew52()
    {
        fullDeck = new List<Card>();
        

        for (int i = 1; i <= 4; i++)
        {
            for(int j = 2; j <= 14; j++)
            {
                fullDeck.Add(new Card((Suit)i, j, GiveCardArt((Suit)i, j), RandFoilType((Suit)i)));
            }
        }


        transform.GetChild(0).GetComponent<TMP_Text>().text = $"{cards.Count}";
        cards = new List<Card>(fullDeck);

        fullDeck.Sort();
        Shuffle();
        
    }

    // not to be used mid floor!
    public void RemoveTopN(int n)
    {
        for(int i = 0; i < n; i++)
        {
            cards.RemoveAt(cards.Count - 1);
        }

        fullDeck = new List<Card>(cards);
        fullDeck.Sort();
    }

    public int FindGreatestMonster()
    {
        fullDeck.Sort();

        for(int i = fullDeck.Count; i >= 0; i--)
        {
            if(fullDeck[i].suit == Suit.Clubs || fullDeck[i].suit == Suit.Spades)
                return fullDeck[i].value;
        }

        return 0;
    }
}
