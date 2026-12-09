using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoundrelGame : MonoBehaviour
{
    public static ScoundrelGame instance;    
    public int health = 20;
    public int maxHealth = 20;
    public int weaponVal = 0;
    public int elfWeaponVal = 0;
    private int weaponDamage = 14;
    private int maxDamage = 14;
    public int elfWeaponDamage = 14;
    //public bool usingWeapon = false;
    public int wizardMana = 0;
    public int wizardMaxMana = 15;
    private float displayedWizardMana;
    private Tween wizardManaTween;
    public int potionLimit = 1;
    public GameObject fireBallButton;
    public int fireballScrolls = 0;
    public int skipLimit = 1;
    public int rageRecovery = 0;
    public Archetype player;
    private List<Card> monstersSlain;
    public Deck deck;
    public TMP_Text healthText;
    public Slider healthBar;
    private TMP_Text damageText;
    private TMP_Text elfDamageText;
    private readonly Dictionary<TMP_Text, Tween> weaponDamageTweens = new Dictionary<TMP_Text, Tween>();
    private GameObject weaponButton;
    private GameObject elfWeaponButton;
    private GameObject primaryWeaponToggle;
    private GameObject skipButton;
    // private string playerName = "Scott";
    // private bool noPotThisRoom = true;
    private int potsTakenThisRoom = 0;
    private int skipsInARow = 0;
    private GameObject rageButton;
    private GameObject spellSlot;
    private TMP_Text winLoseText;
    private GameObject shopButton;
    private Tuple<bool, bool> elfWeaponsEquipped = new Tuple<bool, bool>(false, false);
    public bool elfWeaponPrimary = false;
    public string winMessage = "Dungeon Cleared - Success";
    public string loseMessage = "You have fallen";
    public int startingDeckSize = 32;
    public int floornum = 1;
    public int monstersPerFloor = 3;
    // public int attackModifier = 0;
    public ShopScreen shop;
    public int gold;
    private GameObject howToPlayCanvas;
    private bool rageUsed = false;
    private bool cardPickupAnimating = false;
    private int cardsToTake = 3;
    private GameObject endGreyOut;
    public Sprite knightCard;
    public Sprite wizardCard;
    public Sprite elfCard;
    public Sprite warriorCard;
    private GameObject classImage;
    public GameObject DiscardDestination;
    public GameObject newGameButton;

    [Range(0.25f, 1f)]
    public float animSpeedMod = 1.0f;
    void Awake()
    {
        // wow singleton!

        if(instance == null)
        {
            howToPlayCanvas = GameObject.Find("HowToPlayCanvas");
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
            Destroy(this);
    }
    void StartGame()
    {
        if(deck == null)
            deck = FindFirstObjectByType<Deck>();

        // GameObject.Find("Name").GetComponent<TMP_Text>().text = playerName;

        if(healthText == null)
            healthText = GameObject.Find("Health").GetComponent<TMP_Text>();

        healthText.text = $"Health: {health}/{maxHealth}";

        if(skipButton == null)
            skipButton = GameObject.Find("SkipButton");

        monstersSlain = new List<Card>();

        if(winLoseText == null)
            winLoseText = GameObject.Find("WinLoseText").GetComponent<TMP_Text>();

        if(shopButton == null)
            shopButton = GameObject.Find("NextFloorButton");

        if(shop == null)
            shop = FindFirstObjectByType<ShopScreen>();

        if(fireBallButton == null)
            fireBallButton = GameObject.Find("FireBall");

        if(endGreyOut == null)
            endGreyOut = GameObject.Find("GameCanvas").transform.Find("GreyOut").gameObject;

        if(healthBar == null)
            healthBar = GameObject.Find("HealthBar").GetComponent<Slider>();

        healthBar.value = (float)health/maxHealth;
        
        deck.CreateNew52();
        deck.RemoveTopN(52 - startingDeckSize);
        NewRoom();
    }

    public void ChooseArch(Archetype p)
    {
        if(damageText == null)
            damageText = GameObject.Find("Damage").GetComponent<TMP_Text>();
        if(weaponButton == null)
            weaponButton = GameObject.Find("Weapon");
        if(elfDamageText == null)
            elfDamageText = GameObject.Find("ElfDamage").GetComponent<TMP_Text>();
        if(elfWeaponButton == null)
            elfWeaponButton = GameObject.Find("ElfWeapon");
        if(classImage == null)
            classImage = GameObject.Find("ClassImage");

        player = p;

        switch (player)
        {
            // Knight is more tanky - most vanilla experience
            case Archetype.Knight:
                maxHealth += 7;
                health += 7;
                classImage.GetComponent<Image>().sprite = knightCard;
                // playerName = "Reynault - Knight";
                break;

            // For the wizard, weapons are not swords, they are mana potions.
            // Mana potions add to your mana pool, and when you fight a monster
            // with magic (using your mana pool) it just subtracts the two directly
            // with overflow of course going to the player as normal
            // gaining more mana is limited by a max mana of 15 by default
            case Archetype.Wizard:
                wizardMana = 7;
                wizardMaxMana = 15;
                displayedWizardMana = wizardMana;

                if(spellSlot == null)
                    spellSlot = GameObject.Find("SpellSlot");

                SetButtonActive(spellSlot, true);
                spellSlot.transform.GetChild(0).GetComponent<TMP_Text>().text = $"{wizardMana}M";

                SetButtonActive(weaponButton, false);
                damageText.enabled = false;

                classImage.GetComponent<Image>().sprite = wizardCard;
                // playerName = "Merlin - Wizard";
                break;

            // Elf is less healthy, but they have two weapon fighting
            case Archetype.Elf:
                maxHealth -= 5;
                health -= 5;

                SetButtonActive(elfWeaponButton, true);

                if(primaryWeaponToggle == null)
                    primaryWeaponToggle = GameObject.Find("PrimaryWeaponToggle");

                SetButtonActive(primaryWeaponToggle, true);
                primaryWeaponToggle.GetComponent<Button>().interactable = false;

                elfDamageText.enabled = true;

                classImage.GetComponent<Image>().sprite = elfCard;
                // playerName = "Questor - Elf";
                break;

            // Warrior can once per game go into a rage and destroy everything in the room without taking any damage
            case Archetype.Warrior:

                if(rageButton == null)
                    rageButton = GameObject.Find("Rage");

                SetButtonActive(rageButton, true);

                classImage.GetComponent<Image>().sprite = warriorCard;
                // playerName = "Dwalin - Warrior";
                break;

        }

        StartGame();
    }

    void DisableArchSpec()
    {
        if(rageButton == null)
            rageButton = GameObject.Find("Rage");

        SetButtonActive(rageButton, false);

        if(elfWeaponButton == null)
            elfWeaponButton = GameObject.Find("ElfWeapon");

        SetButtonActive(elfWeaponButton, false);
        SetButtonImagesEnabled(elfWeaponButton, false);
        elfWeaponDamage = 14;
        elfWeaponVal = 0;

        SetButtonCornerText(elfWeaponButton, "");
        elfWeaponButton.GetComponent<Button>().interactable = false;
        elfWeaponButton.GetComponent<Image>().color = Color.grey;
        elfWeaponButton.GetComponent<WeaponButton>().isReadied = false;
        elfWeaponsEquipped = new Tuple<bool, bool>(false, false);

        if(primaryWeaponToggle == null)
            primaryWeaponToggle = GameObject.Find("PrimaryWeaponToggle");
        if(elfDamageText == null)
            elfDamageText = GameObject.Find("ElfDamage").GetComponent<TMP_Text>();
        if(elfWeaponButton == null)
            elfWeaponButton = GameObject.Find("ElfWeapon");


        SetButtonActive(primaryWeaponToggle, false);
        primaryWeaponToggle.transform.GetChild(0).GetComponent<TMP_Text>().text = "Left is offhand";
        elfWeaponPrimary = false;
        AnimateWeaponDamageUI(elfDamageText, 0);
        elfDamageText.enabled = false;

        if(spellSlot == null)
            spellSlot = GameObject.Find("SpellSlot");

        SetButtonActive(spellSlot, false);

        SetButtonActive(weaponButton, true);

        damageText.enabled = true;
    }

    public void CardSelected(CardOnObj cardO)
    {
        if(cardPickupAnimating)
            return;

        if(player == Archetype.Warrior)
            rageButton.GetComponent<Button>().interactable = false;

        GameObject pickupSlot = null;
        Action onPickupComplete = null;

        // healing potions
        if(cardO.card.suit == Suit.Hearts)
        {
            // Take health potion
            if(potionLimit > potsTakenThisRoom)
            {
                potsTakenThisRoom++;

                // Debug.LogWarning("Potion taken!");

                if(potsTakenThisRoom >= potionLimit)
                {
                
                    GameObject[] cardsObj = GameObject.FindGameObjectsWithTag("Card");

                    foreach(GameObject obj in cardsObj)
                    {
                        if(obj.GetComponent<CardOnObj>().card.suit == Suit.Hearts)
                        {
                            Button potionButton = obj.GetComponent<Button>();
                            potionButton.transition = Selectable.Transition.None;
                            obj.GetComponent<Animator>().enabled = false;
                            obj.transform.localScale = Vector3.one;
                            obj.GetComponent<Image>().color = Color.grey;
                        }

                    }
                
                }

                //noPotThisRoom = false;
                health += cardO.card.value;
                AudioPlayer.instance.PlaySFX("Healing", true);


                //Debug.Log($"halth > maxHealth is: {health > maxHealth}");
                if(health > maxHealth)
                    health = maxHealth;

                //healthText.text = $"Health: {health}/{maxHealth}";
                AnimateHealthUI(health);
                healthBar.value = (float)health/maxHealth;

                cardPickupAnimating = true;
                AnimatePotionUse(cardO, () =>
                {
                    cardPickupAnimating = false;
                    CompleteCardSelection(cardO);
                });
                return;
            }

            // Discard health potion
            else
            {
                cardPickupAnimating = true;
                AnimatePotionDiscard(cardO, () =>
                {
                    cardPickupAnimating = false;
                    AudioPlayer.instance.PlaySFX("PotBreak");
                    CompleteCardSelection(cardO);
                });
                return;
            }
        }

        // weapons
        else if (cardO.card.suit == Suit.Diamonds)
        {
            if(player != Archetype.Wizard)
            {

                if(player == Archetype.Elf)
                {
                    // equipping two initial weapons
                    if(elfWeaponsEquipped.Item2 == false)
                    {
                        pickupSlot = weaponButton;
                        onPickupComplete = () =>
                        {
                            elfWeaponsEquipped = new Tuple<bool, bool>(false, true);
                            EquipPrimary(cardO);
                        };
                    }

                    else if(elfWeaponsEquipped.Item1 == false)
                    {
                        pickupSlot = elfWeaponButton;
                        onPickupComplete = () =>
                        {
                            elfWeaponsEquipped = new Tuple<bool, bool>(true, true);
                            EquipSecondary(cardO);
                        };
                    }

                    // selecting which to throw away based on which one is not the primary
                    else if (elfWeaponPrimary) // if the elf weapon is the primary
                    {
                        pickupSlot = weaponButton;
                        onPickupComplete = () => EquipPrimary(cardO);
                    }

                    else if (!elfWeaponPrimary) // if the elf weapon is not the primary
                    {
                        pickupSlot = elfWeaponButton;
                        onPickupComplete = () => EquipSecondary(cardO);
                    }
                }
                else
                {
                    pickupSlot = weaponButton;
                    onPickupComplete = () => EquipPrimary(cardO);
                }

            }
            else // mana for the wizard
            {
                pickupSlot = spellSlot;
                onPickupComplete = () =>
                {
                    wizardMana += cardO.card.value;
                    if(wizardMana > wizardMaxMana)
                        wizardMana = wizardMaxMana;

                    AnimateWizardManaUI(wizardMana);
                };
            }
        }

        // monster fighting
        else if (cardO.card.suit == Suit.Clubs || cardO.card.suit == Suit.Spades)
        {

            // Monster animation
            cardPickupAnimating = true;
            bool usingFireball = fireBallButton.GetComponent<WeaponButton>().isReadied;
            TweenCallback onAttackComplete = () =>
            {
                ResolveMonsterAttack(cardO);
                cardPickupAnimating = false;
                AudioPlayer.instance.PlaySFX("HitSound", true);
                CompleteCardSelection(cardO);

                if(!usingFireball)
                {
                    GameObject attackTarget = weaponButton.GetComponent<WeaponButton>().isReadied ? weaponButton : classImage;

                    attackTarget.transform.DOPunchRotation(new Vector3(0f, 0f, 10f), 0.5f * animSpeedMod);
                }
            };

            if(usingFireball)
            {
                AudioPlayer.instance.PlaySFX("Fireball");
                onAttackComplete();
            }
            else
                AnimateMonsterAttack(cardO, onAttackComplete);
            return;
        }


        // Weapon / Mana animation
        if(onPickupComplete != null)
        {
            cardPickupAnimating = true;
            AnimateCardPickup(cardO.gameObject, pickupSlot, () =>
            {
                if(player != Archetype.Wizard)
                    AudioPlayer.instance.PlaySFX("SwordSound", true);

                onPickupComplete();
                cardPickupAnimating = false;
                CompleteCardSelection(cardO);
            });
            return;
        }

        CompleteCardSelection(cardO);
    }

    private void ResolveMonsterAttack(CardOnObj cardO)
    {
        if(fireBallButton.GetComponent<WeaponButton>().isReadied)
        {
            FightMonsterFireball(cardO.card);

            if(--fireballScrolls <= 0)
            {
                SetButtonActive(fireBallButton, false);
                SetButtonImagesEnabled(fireBallButton, false);
                fireBallButton.transform.Find("BottomRight").GetComponent<TMP_Text>().enabled = false;
                fireBallButton.transform.Find("TopLeft").GetComponent<TMP_Text>().enabled = false;
            }

            SetButtonCornerText(fireBallButton, $"{fireballScrolls}");
        }
        else if(player != Archetype.Wizard)
        {
            if(weaponButton.GetComponent<WeaponButton>().isReadied)
                FightMonster(cardO.card, ref weaponDamage, ref weaponVal, ref damageText);
            else if(elfWeaponButton.GetComponent<WeaponButton>().isReadied)
                FightMonster(cardO.card, ref elfWeaponDamage, ref elfWeaponVal, ref elfDamageText);
            else
                FightMonster(cardO.card);
        }
        else
            FightMonsterWizard(cardO.card);
    }

    private void CompleteCardSelection(CardOnObj cardO)
    {
        // removing card once done with it
        deck.slotsUsed[cardO.card.slotIndex] = false;
        deck.cardsOnBoard[cardO.card.slotIndex] = null;

        cardO.DOKill();
        Destroy(cardO.gameObject);
        GameObject.Find("CardsTaken").GetComponent<TMP_Text>().text = $"Cards to take: {--cardsToTake}";

        // if we're still alive, procede as normal
        if(health > 0){
            // determine if the room has been cleared
            int numSpotsFilled = 4;

            foreach(bool spotFilled in deck.slotsUsed)
            {
                if(spotFilled == false)
                    numSpotsFilled--;
            }

            if(numSpotsFilled <= 1)
            {
                skipButton.GetComponent<Button>().interactable = true;
                NewRoom();
            }
        }
        // disable all buttons on death
        else
            PlayerDeath();
    }

    public void EquipPrimary(CardOnObj cardO)
    {
        weaponVal = cardO.card.value;
        weaponDamage = maxDamage;
        weaponButton.GetComponent<WeaponButton>().SetCardArt(cardO);
        SetButtonImagesEnabled(weaponButton, true);

        //monstersSlainWithWeapon = new List<Card>();

        SetButtonCornerText(weaponButton, $"{weaponVal}D");
        weaponButton.GetComponent<Button>().interactable = true;

        AnimateWeaponDamageUI(damageText, maxDamage);
    }

    public void EquipSecondary(CardOnObj cardO)
    {
        elfWeaponVal = cardO.card.value;
        elfWeaponDamage = maxDamage;
        elfWeaponButton.GetComponent<WeaponButton>().SetCardArt(cardO);
        SetButtonImagesEnabled(elfWeaponButton, true);

        //monstersSlainWithWeapon = new List<Card>();

        SetButtonCornerText(elfWeaponButton, $"{elfWeaponVal}D");
        elfWeaponButton.GetComponent<Button>().interactable = true;

        AnimateWeaponDamageUI(elfDamageText, maxDamage);


        primaryWeaponToggle.GetComponent<Button>().interactable = true;
    }

    public void ChangePrimaryWeap()
    {
        elfWeaponPrimary = !elfWeaponPrimary;

        if (elfWeaponPrimary)
            primaryWeaponToggle.transform.GetChild(0).GetComponent<TMP_Text>().text = "Right is offhand";
        else
            primaryWeaponToggle.transform.GetChild(0).GetComponent<TMP_Text>().text = "Left is offhand";
    }

    public void SetButtonCornerText(GameObject button, string text)
    {
        button.transform.Find("TopLeft").GetComponent<TMP_Text>().text = text;
        button.transform.Find("BottomRight").GetComponent<TMP_Text>().text = text;
    }

    public void NewRoom(bool skipped = false)
    {
        cardsToTake = 3;
        GameObject.Find("CardsTaken").GetComponent<TMP_Text>().text = $"Cards to take: {cardsToTake}";

        if(weaponVal == 0)
            weaponButton.GetComponent<Button>().interactable = false;

        if(!skipped)
            skipsInARow = 0;

        if(!rageUsed && player == Archetype.Warrior)
            rageButton.GetComponent<Button>().interactable = true;

        int numSpotsFilled = 4;

        foreach(bool spotFilled in deck.slotsUsed)
        {
            if(spotFilled == false)
                numSpotsFilled--;
        }

        // win!
        if(deck.cards.Count + numSpotsFilled < 4)
        {
            WinRound();
        }

        else{
            //noPotThisRoom = true;
            potsTakenThisRoom = 0;

            GameObject[] cardsObj = GameObject.FindGameObjectsWithTag("Card");

            foreach(GameObject obj in cardsObj)
            {
                if(obj.GetComponent<CardOnObj>().card.suit == Suit.Hearts)
                {
                    obj.GetComponent<Animator>().enabled = true;
                    obj.GetComponent<Button>().transition = Selectable.Transition.Animation;
                    obj.GetComponent<Image>().color = Color.white;
                }

            }

            deck.FillSpots();
        }
    }

    public void SkipRoom()
    {
        skipsInARow++;

        if(skipsInARow >= skipLimit)
            skipButton.GetComponent<Button>().interactable = false;

        //I HAVE NO IDEA WHAT'S MESSING UP SKIP ON FIRST ROUND
        //deck.done = false;

        deck.TuckCards();
        //Debug.Log($"Cards in deck after tuck: {deck.cards.Count}");

        //while(!deck.done);

        

        NewRoom(true);
    }

    public void SelectWeaponToggle(WeaponButton weaponSelected)
    {
        Color onColor;

        if(weaponSelected.isFireBall)
        {
            onColor = Color.red;
            AudioPlayer.instance.PlaySFX("Fireball");
        }
        else if(player != Archetype.Wizard)
            onColor = Color.green;
        else
            onColor = Color.cyan;


        weaponSelected.isReadied = !weaponSelected.isReadied;
        // Debug.Log(weaponSelected.name);
        // Debug.Log(weaponSelected.isReadied);

        if(weaponSelected.isReadied)
            weaponSelected.GetComponent<Image>().color = onColor;
        else
            weaponSelected.GetComponent<Image>().color = Color.grey;

        // handles the case where we just clicked the elf weapon to ready it, but the main weapon is also readied
        if(weaponSelected.isElfWeapon && weaponSelected.isReadied) //&& weaponButton.GetComponent<WeaponButton>().isReadied)
        {
            weaponButton.GetComponent<WeaponButton>().isReadied = false;
            weaponButton.GetComponent<Image>().color = Color.grey;
        }
        // handles the case where we just clicked the main weapon to ready it, but the elf weapon is also readied
        else if(!weaponSelected.isElfWeapon && weaponSelected.isReadied) //&& elfWeaponButton.GetComponent<WeaponButton>().isReadied)
        {
            elfWeaponButton.GetComponent<WeaponButton>().isReadied = false;
            elfWeaponButton.GetComponent<Image>().color = Color.grey;
        }
    }

    void FightMonster(Card card)
    {
        int startingHealth = health;

        if(card.value > 0)
            health -= card.value;

        //healthText.text = $"Health: {health}/{maxHealth}";
        AnimateHealthUI(health);
        healthBar.value = (float)health/maxHealth;

        if(player == Archetype.Warrior && startingHealth > rageRecovery && health <= rageRecovery)
        {
            rageUsed = false;
            rageButton.GetComponent<Button>().interactable = true;
        }
    }

    void FightMonster(Card card, ref int weaponDamage, ref int weaponVal, ref TMP_Text damageText)
    {
        int startingHealth = health;

        if(weaponDamage < card.value && weaponDamage != maxDamage)
        {
            if(card.value > 0)
                health -= card.value;
        }
        else
        {
            if(card.value - weaponVal > 0)
                health -= card.value - weaponVal;

            weaponDamage = card.value - 1;
            AnimateWeaponDamageUI(damageText, weaponDamage);

            monstersSlain.Add(card);
        }

        AnimateHealthUI(health);
        healthBar.value = (float)health/maxHealth;

        if(player == Archetype.Warrior && startingHealth > rageRecovery && health <= rageRecovery)
        {
            rageUsed = false;
            rageButton.GetComponent<Button>().interactable = true;
        }
    }

    void FightMonsterWizard(Card card)
    {
        if(spellSlot.GetComponent<WeaponButton>().isReadied)
        {
            int difference = card.value - wizardMana;

            if(difference > 0)
                health -= difference;

            wizardMana -= card.value;

            if(wizardMana < 0)
                wizardMana = 0;

            AnimateWizardManaUI(wizardMana);
        }
        else
            health -= card.value;

        monstersSlain.Add(card);
        AnimateHealthUI(health);
        healthBar.value = (float)health/maxHealth;
    }

    void FightMonsterFireball(Card card)
    {
        bool leftMonster = false;
        bool rightMonster = false;

        int startingHealth = health;

        if(card.slotIndex - 1 != -1 && deck.cardsOnBoard[card.slotIndex - 1] != null && (deck.cardsOnBoard[card.slotIndex - 1].GetComponent<CardOnObj>().card.suit == Suit.Clubs || deck.cardsOnBoard[card.slotIndex - 1].GetComponent<CardOnObj>().card.suit == Suit.Spades))
            leftMonster = true;
        if(card.slotIndex + 1 != 4 && deck.cardsOnBoard[card.slotIndex + 1] != null && (deck.cardsOnBoard[card.slotIndex + 1].GetComponent<CardOnObj>().card.suit == Suit.Clubs || deck.cardsOnBoard[card.slotIndex + 1].GetComponent<CardOnObj>().card.suit == Suit.Spades))
            rightMonster = true;

        // Card biggestMonster = card;

        // if(leftMonster)
        // {
        //     if(deck.cardsOnBoard[card.slotIndex - 1].GetComponent<CardOnObj>().card.value > biggestMonster.value)
        //         biggestMonster = deck.cardsOnBoard[card.slotIndex - 1].GetComponent<CardOnObj>().card;
        // }
        // if(rightMonster)
        // {
        //     if(deck.cardsOnBoard[card.slotIndex + 1].GetComponent<CardOnObj>().card.value > biggestMonster.value)
        //         biggestMonster = deck.cardsOnBoard[card.slotIndex + 1].GetComponent<CardOnObj>().card;
        // }

        // int difference = biggestMonster.value - wizardMana;

        // if(difference > 0)
        //     health -= difference;

        health -= card.value;

        // wizardMana -= card.value;

        // if(wizardMana < 0)
        //     wizardMana = 0;

        // spellSlot.transform.GetChild(0).GetComponent<TMP_Text>().text = $"{wizardMana}M";

        AnimateHealthUI(health);
        healthBar.value = (float)health/maxHealth;

        if (leftMonster)
        {
            monstersSlain.Add(deck.cardsOnBoard[card.slotIndex - 1].GetComponent<CardOnObj>().card);
            deck.slotsUsed[card.slotIndex - 1] = false;
            Destroy(deck.cardsOnBoard[card.slotIndex - 1]);
            deck.cardsOnBoard[card.slotIndex - 1] = null;
        }
        if (rightMonster)
        {
            monstersSlain.Add(deck.cardsOnBoard[card.slotIndex + 1].GetComponent<CardOnObj>().card);
            deck.slotsUsed[card.slotIndex + 1] = false;
            Destroy(deck.cardsOnBoard[card.slotIndex + 1]);
            deck.cardsOnBoard[card.slotIndex + 1] = null;
        }

        monstersSlain.Add(card);

        SelectWeaponToggle(fireBallButton.GetComponent<WeaponButton>());

        if(player == Archetype.Warrior && startingHealth > rageRecovery && health <= rageRecovery)
        {
            rageUsed = false;
            rageButton.GetComponent<Button>().interactable = true;
        }
    }

    public void Rage()
    {
        AudioPlayer.instance.PlaySFX("Rage");

        int numSpotsFilled = 4;
        rageUsed = true;

        foreach(bool spotFilled in deck.slotsUsed)
        {
            if(spotFilled == false)
                numSpotsFilled--;
        }

        if(numSpotsFilled == 4){

            GameObject[] cardsObj = GameObject.FindGameObjectsWithTag("Card");

            foreach(GameObject obj in cardsObj)
            {
                if(obj.GetComponent<CardOnObj>().card.suit == Suit.Spades || obj.GetComponent<CardOnObj>().card.suit == Suit.Clubs)
                    monstersSlain.Add(obj.GetComponent<CardOnObj>().card);

                Destroy(obj);
            }

            deck.slotsUsed = new List<bool> {false, false, false, false};
            deck.cardsOnBoard = new List<GameObject>{null, null,  null, null};

            rageButton.GetComponent<Button>().interactable = false;

            NewRoom();

        }
    }

    

    void WinRound()
    {
        endGreyOut.GetComponent<Image>().enabled = true;
        winLoseText.text = winMessage;
        winLoseText.enabled = true;
        
        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if(button.transform.parent.name == "GameCanvas" || button.transform.parent.name == "Deck")
                button.interactable = false;
        }

        shopButton.GetComponent<Button>().interactable = true;

        SetButtonActive(shopButton, true);

        for(int i = 0; i < monstersSlain.Count; i++)
        {
            gold += monstersSlain[i].value / 6;
        }

        monstersSlain.Clear();
    }

    public void NextShop()
    {
        CleanupNewRound();
        AddRandMonsters();
        deck.FullShuffle();
        // NewRoom();
        SetButtonActive(shopButton, false);
        floornum++;

        if(player == Archetype.Warrior)
        {
            rageButton.GetComponent<Button>().interactable = true;
            rageUsed = false;
        }

        StartShop();
    }

    public void AddRandMonsters()
    {
        Card monster;

        for(int i = 0; i < monstersPerFloor; i++)
        {
            Suit generatedSuit = UnityEngine.Random.Range(0, 2) == 0 ? Suit.Clubs : Suit.Spades;
            int value = UnityEngine.Random.Range(5, 11) + floornum;

            monster = new Card
            {
                suit = generatedSuit,

                value = value,

                foilType = Deck.instance.RandFoilType(generatedSuit),

                cardArt = Deck.instance.GiveCardArt(generatedSuit, value)
            };

            if(monster.value >= maxDamage)
                maxDamage = monster.value;

            Deck.fullDeck.Add(monster);
        }

        Deck.fullDeck.Sort();
    }

    public void StartShop()
    {
        AudioPlayer.instance.StopMusic();
        GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = false;
        shop.GenerateItems();
        GameObject.Find("ShopCanvas").GetComponent<Canvas>().enabled = true;
        
    }

    void PlayerDeath()
    {
        endGreyOut.GetComponent<Image>().enabled = true;
        winLoseText.text = loseMessage;
        winLoseText.enabled = true;
        SetButtonActive(newGameButton, true);
        newGameButton.transform.GetChild(0).GetComponent<TMP_Text>().enabled = true;

        Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

        foreach (Button button in buttons)
        {
            if(button.transform.parent.name == "GameCanvas" || button.transform.parent.name == "Deck")
                button.interactable = false;
        }
    }

    public void CleanupNewRound(bool fullReset = false)
    {
        if(GameObject.Find("StartCanvas").GetComponent<Canvas>().enabled == false)
        {
            endGreyOut.GetComponent<Image>().enabled = false;
            SetButtonActive(newGameButton, false);
            newGameButton.transform.GetChild(0).GetComponent<TMP_Text>().enabled = false;

            Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);

            foreach (Button button in buttons)
            {
                button.interactable = true;

                if(button.CompareTag("Card"))
                    Destroy(button.gameObject);
            }

            deck.slotsUsed = new List<bool> {false, false, false, false};
            deck.cardsOnBoard = new List<GameObject> {null, null, null, null};

            
            winLoseText.enabled = false;

            if(fullReset)
            {
                GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = false;
                GameObject.Find("StartCanvas").GetComponent<Canvas>().enabled = true;
                GameObject.Find("PauseCanvas").GetComponent<Canvas>().enabled = false;
                GameObject.Find("ShopCanvas").GetComponent<Canvas>().enabled = false;
                health = 20;
                maxHealth = 20;
                wizardMaxMana = 15;
                DisableArchSpec();
                monstersSlain.Clear();
                AnimateWeaponDamageUI(damageText, 0);
                SetButtonCornerText(weaponButton, "");
                weaponButton.GetComponent<WeaponButton>().isReadied = false;
                weaponButton.GetComponent<Button>().interactable = false;
                weaponButton.GetComponent<Image>().color = Color.grey;
                SetButtonImagesEnabled(weaponButton, false);
                AudioPlayer.instance.StopMusic();
                AudioPlayer.instance.PlayMusic("14 - Tales of Firelight Town");
                gold = 0;
                potionLimit = 1;
                SetButtonActive(fireBallButton, false);
                SetButtonImagesEnabled(fireBallButton, false);
                fireBallButton.GetComponent<WeaponButton>().isReadied = false;
                skipLimit = 1;
                rageRecovery = 0;
                fireballScrolls = 0;
            }
            
        }

    }

    public void SetButtonActive(GameObject button, bool active)
    {
        button.GetComponent<Button>().enabled = active;
        button.GetComponent<Image>().enabled = active;

        if (button.transform.GetChild(0).GetComponent<TMP_Text>() != null)
            button.transform.GetChild(0).GetComponent<TMP_Text>().enabled = active;
    }

    public void SetButtonImagesEnabled(GameObject button, bool enabled)
    {
        button.GetComponent<Image>().enabled = enabled;

        Transform art = button.transform.Find("Art");
        if(art != null)
            art.GetComponent<Image>().enabled = enabled;
    }

    public void HowToPlay()
    {
        GetComponent<Canvas>().enabled = false;
        howToPlayCanvas.GetComponent<Canvas>().enabled = true;
        //howToPlayCanvas.GetComponent<HowToPlayMenu>().ResetSlides();
        AudioPlayer.instance.PlayMusic("08 - Shop");
    }

    private Tween healthTween;

    private void AnimateHealthUI(int targetHealth)
    {
        if (healthTween != null)
            healthTween.Kill();

        float displayedHealth = healthBar.value * maxHealth;

        healthTween = DOTween.To(
            () => displayedHealth,
            value =>
            {
                displayedHealth = value;
                healthText.text = $"Health: {Mathf.RoundToInt(value)}/{maxHealth}";
                healthBar.value = value / maxHealth;
            },
            targetHealth,
            0.4f * animSpeedMod
        );
    }

    private void AnimateWeaponDamageUI(TMP_Text damageLabel, int targetDamage)
    {
        if (weaponDamageTweens.TryGetValue(damageLabel, out Tween currentTween))
            currentTween.Kill();

        float displayedDamage = int.Parse(damageLabel.text);
        weaponDamageTweens[damageLabel] = DOTween.To(
            () => displayedDamage,
            value =>
            {
                displayedDamage = value;
                damageLabel.text = $"{Mathf.RoundToInt(value)}";
            },
            targetDamage,
            0.4f * animSpeedMod
        );
    }

    private void AnimateWizardManaUI(int targetMana)
    {
        if (wizardManaTween != null)
            wizardManaTween.Kill();

        TMP_Text manaLabel = spellSlot.transform.GetChild(0).GetComponent<TMP_Text>();
        wizardManaTween = DOTween.To(
            () => displayedWizardMana,
            value =>
            {
                displayedWizardMana = value;
                manaLabel.text = $"{Mathf.RoundToInt(value)}M";
            },
            targetMana,
            0.4f * animSpeedMod
        );
    }

    private void AnimateCardPickup(GameObject card, GameObject pickupSlot, TweenCallback onComplete)
    {
        card.GetComponent<Button>().interactable = false;
        card.GetComponent<Animator>().enabled = false;

        card.transform.SetAsLastSibling();

        Sequence sq = DOTween.Sequence();

        sq.Append(card.transform.DOJump(pickupSlot.transform.position, 50f, 1, 0.45f * animSpeedMod)
            .SetEase(Ease.OutQuad));
        sq.Join(card.transform.DOScale(0.6f, 0.45f * animSpeedMod)
            .SetEase(Ease.OutQuad));
        sq.Join(card.GetComponent<Image>().DOColor(pickupSlot.GetComponent<WeaponButton>().isReadied == false ? Color.grey : Color.green, 0.45f * animSpeedMod))
            .SetEase(Ease.OutQuad);
        sq.OnComplete(onComplete);
    }

    private void AnimatePotionDiscard(CardOnObj cardO, TweenCallback onComplete)
    {
        Transform cardTransform = cardO.transform;
        Transform canvasTransform = cardO.GetComponentInParent<Canvas>().transform;

        cardO.GetComponent<Button>().interactable = false;
        cardO.GetComponent<Animator>().enabled = false;
        cardTransform.SetAsLastSibling();
        cardO.ResetRotation();
        cardO.enabled = false;

        DOVirtual.DelayedCall(0.15f * animSpeedMod, () =>
        {
            Vector3 start = cardTransform.position;
            Vector3 end = DiscardDestination.transform.position;
            Vector3 control = (start + end) / 2f +
                canvasTransform.up * Vector3.Distance(start, end) * 0.25f;
            Vector3 endRotation = cardTransform.localEulerAngles + new Vector3(0f, 0f, 720f);
            float duration = 0.35f * animSpeedMod;

            Sequence toss = DOTween.Sequence();
            toss.Join(DOVirtual.Float(0f, 1f, duration, progress =>
            {
                float inverseProgress = 1f - progress;
                cardTransform.position =
                    inverseProgress * inverseProgress * start +
                    2f * inverseProgress * progress * control +
                    progress * progress * end;
            }).SetEase(Ease.InQuad));
            toss.Join(cardTransform.DOLocalRotate(endRotation, duration, RotateMode.FastBeyond360)
                .SetEase(Ease.InQuad));
            toss.JoinCallback(() => AudioPlayer.instance.PlaySFX("Whoosh"));
            toss.OnComplete(onComplete);
        });
    }

    private void AnimatePotionUse(CardOnObj cardO, TweenCallback onComplete)
    {
        Transform cardTransform = cardO.transform;
        RectTransform cardRect = cardO.GetComponent<RectTransform>();
        Transform canvasTransform = cardO.GetComponentInParent<Canvas>().transform;
        Image cardImage = cardO.GetComponent<Image>();


        cardImage.color = Color.white;
        cardO.GetComponent<Button>().interactable = false;
        cardO.GetComponent<Animator>().enabled = false;
        cardTransform.localScale = Vector3.one;
        cardTransform.SetAsLastSibling();
        cardO.ResetRotation();
        cardO.enabled = false;

        Vector3 originalScale = cardTransform.localScale;
        Sequence useTween = DOTween.Sequence();
        float riseDistance = cardRect.rect.height * cardTransform.lossyScale.y;
        useTween.Join(cardTransform.DOBlendableScaleBy(
            new Vector3(-originalScale.x * 0.5f, -originalScale.y * 0.5f, 0f),
            0.25f * animSpeedMod).SetEase(Ease.InQuad));
        useTween.Append(cardTransform.DOBlendableScaleBy(
            new Vector3(-originalScale.x * 0.5f, 0f, 0f),
            0.5f * animSpeedMod).SetEase(Ease.InQuad));
        useTween.Join(cardTransform.DOMove(
            cardTransform.position + canvasTransform.up * riseDistance,
            0.5f * animSpeedMod).SetEase(Ease.OutCubic));
        useTween.Join(cardImage.DOFade(0f, 0.5f * animSpeedMod));
        useTween.OnComplete(onComplete);
    }

    private void AnimateMonsterAttack(CardOnObj cardO, TweenCallback onComplete)
    {
        Transform attackTarget = classImage.transform;

        if(fireBallButton.GetComponent<WeaponButton>().isReadied)
            attackTarget = fireBallButton.transform;
        else if(player == Archetype.Wizard && spellSlot.GetComponent<WeaponButton>().isReadied)
            attackTarget = spellSlot.transform;
        else if(player != Archetype.Wizard)
        {
            if(weaponButton.GetComponent<WeaponButton>().isReadied)
                attackTarget = weaponButton.transform;
            else if(elfWeaponButton.GetComponent<WeaponButton>().isReadied)
                attackTarget = elfWeaponButton.transform;
        }

        Transform cardTransform = cardO.transform;
        RectTransform cardRect = cardO.GetComponent<RectTransform>();
        Canvas canvas = cardO.GetComponentInParent<Canvas>();
        Vector3 rotationAxis = canvas.transform.forward;

        cardO.GetComponent<Button>().interactable = false;
        cardO.GetComponent<Animator>().enabled = false;
        cardO.ResetRotation();
        cardO.enabled = false;

        DOVirtual.DelayedCall(0.15f * animSpeedMod, () =>
        {
            Vector3 startPosition = cardTransform.position;
            Vector3 toTarget = Vector3.ProjectOnPlane(attackTarget.position - startPosition, rotationAxis).normalized;
            Vector3 bottomDirection = Vector3.ProjectOnPlane(-cardTransform.up, rotationAxis);
            float facingAngle = Vector3.SignedAngle(bottomDirection, toTarget, rotationAxis);
            Quaternion startRotation = cardTransform.rotation;
            Quaternion targetRotation = Quaternion.AngleAxis(facingAngle, rotationAxis) * startRotation;
            Vector3 originalScale = cardTransform.localScale;
            float windUpDistance = cardRect.rect.height * cardTransform.lossyScale.y * 0.15f;
            Vector3 windUpPosition = startPosition - toTarget * windUpDistance;

            Sequence attack = DOTween.Sequence();
            attack.Append(cardTransform.DOMove(windUpPosition, 0.22f * 0.65f * animSpeedMod).SetEase(Ease.OutBack));
            attack.Join(cardTransform.DOScale(originalScale * 1.1f, 0.22f * 0.65f * animSpeedMod).SetEase(Ease.OutElastic, 1f, 0.15f));
            attack.Join(cardTransform.DORotateQuaternion(
                Quaternion.Slerp(startRotation, targetRotation, 0.75f), 0.22f * 0.65f * animSpeedMod).SetEase(Ease.OutBack));
            attack.Append(cardTransform.DOMove(attackTarget.position, 0.32f * 0.65f * animSpeedMod).SetEase(Ease.InCubic));
            attack.Join(cardTransform.DOScale(originalScale * 0.35f, 0.32f * 0.65f * animSpeedMod).SetEase(Ease.InQuad));
            attack.Join(cardTransform.DORotateQuaternion(targetRotation, 0.32f * 0.65f * animSpeedMod).SetEase(Ease.InQuad));
            attack.OnComplete(onComplete);
        });
    }

    #if UNITY_EDITOR
    // DEBUG BUTTONS
    public void Update()
    {

        if (Input.GetKeyDown(KeyCode.LeftBracket))
        {
            gold += 1000;
            WinRound();
        }
    }

    #endif

}
