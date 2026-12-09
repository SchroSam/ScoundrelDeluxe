using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopScreen : MonoBehaviour
{
    public TMP_Text goldText;
    public int minimumRoll = 4;
    public List<GameObject> items = new();
    private List<ShopItem> itemStats = new();
    private int randSpecial;
    private List<Specials> currentSpecials = new List<Specials>();

    public Sprite healthUp;
    public Sprite healingPot;
    public Sprite attack;
    public Sprite weapon;
    public Sprite rage;
    public Sprite magic;
    public Sprite fireball;
    public Sprite boots;
    public Sprite potLimit;


    public void GenerateItems()
    {
        itemStats = new List<ShopItem>();
        goldText.text = $"Gold: {ScoundrelGame.instance.gold}";

        currentSpecials.Clear();

        for(int i = 0; i < 4; i++)
        {
            ItemType type = ItemType.Special;

            if(i <= 1)
            {
                float temp = Random.Range(0.0f, 9.0f);

                if(temp < 3.0f)
                    type = ItemType.Health;
                else if (temp < 5.0f)
                    type = ItemType.Attack;
                else if (temp < 7.0f)
                    type = ItemType.PotionCard;
                else if (temp <= 9.0f)
                    type = ItemType.WeaponCard;

            }


            float itemRoll = Random.Range(minimumRoll, minimumRoll*2 + ScoundrelGame.instance.floornum);

            itemStats.Add(new ShopItem());

            itemStats[i].type = type;

            itemStats[i].value = (int)itemRoll;

            switch (type)
            {
                case ItemType.Health:
                    itemStats[i].strength = (int)(itemRoll / 3);
                break;

                case ItemType.Attack:
                    itemStats[i].strength = (int)(itemRoll / 4);
                    itemStats[i].value *= 2;
                break;

                case ItemType.PotionCard:
                    itemStats[i].strength = (int)(itemRoll * 1.5);
                break;

                case ItemType.WeaponCard:
                    itemStats[i].strength = (int)(itemRoll * 1.5);
                break;

                case ItemType.Special:
                    itemStats[i].value = 15;
                break;
            }

            if(itemStats[i].strength <= 0)
                itemStats[i].strength = 1;

            items[i].transform.GetChild(1).GetComponent<TMP_Text>().text = DescribeItem(itemStats[i], items[i].transform.Find("CenterFill").GetComponent<Image>());
            items[i].GetComponent<Button>().interactable = true;

            if(type == ItemType.Special)
                currentSpecials.Add((Specials)randSpecial);
        }
    }

    public string DescribeItem(ShopItem item, Image imageRef)
    {
        switch (item.type)
        {
            case ItemType.Health:
                imageRef.sprite = healthUp;
                return $"An improved armor which increases your max health by {item.strength}.\n\nWorth {item.value} gold.";

            case ItemType.Attack:
                imageRef.sprite = attack;
                return $"A ranger's notes which reduces the strength of all monsters currently in the deck by {item.strength}.\n\nWorth {item.value} gold.";

            case ItemType.PotionCard:
                imageRef.sprite = healingPot;
                return $"Adds a healing potion of value {item.strength} to the deck permanently.\n\nWorth {item.value} gold.";

            case ItemType.WeaponCard:
                imageRef.sprite = weapon;
                return $"Add a weapon card of strength {item.strength} to the deck permanently.\n\nWorth {item.value} gold.";

            case ItemType.Special:
                return GetSpecialDescription(item, imageRef);
        }

        return "ERROR DESCRIPTION";
    }

    public string GetSpecialDescription(ShopItem item, Image imageRef)
    {
        if(ScoundrelGame.instance.player == Archetype.Wizard)
        {
            randSpecial = Random.Range(0, 4);
            if(randSpecial == 3)
                randSpecial = 4;
        }
        else if(ScoundrelGame.instance.player == Archetype.Warrior)
            randSpecial = Random.Range(0, 4);
        else
            randSpecial = Random.Range(0, 3);

        switch (randSpecial)
        {
            case 0: // potionLimit
                imageRef.sprite = potLimit;
                return $"A magic charm that lets you drink one more potion per room before becoming sick. \n\nWorth {item.value} gold.";

            case 1: // fireball
                imageRef.sprite = fireball;
                return $"A disposable fireball scroll which destroys the selected and adjacent enemeis. \n\nWorth {item.value} gold.";

            case 2: // skipLimit
                imageRef.sprite = boots;
                return $"An ancient oriflamme which allow the user to skip past one additional room. \n\nWorth {item.value} gold.";

            case 3: // rageRecovery
                imageRef.sprite = rage;
                return $"A talisman which restores the warrior's rage whenever he reaches 5 or less health (or adds 2 to this limit if already taken). \n\nWorth {item.value} gold.";

            case 4: // maxMana
                imageRef.sprite = magic;
                float itemRoll = Random.Range(minimumRoll, minimumRoll * 2 + ScoundrelGame.instance.floornum);
                item.strength = (int)(itemRoll / 3);
                item.value = (int)itemRoll;
                return $"More pages for the wizard's spellbook which increases his maximum mana by {item.strength}.\n\nWorth {item.value} gold.";
        }
            
        
        return "ERROR SPECIAL";
    }

    public void ItemButton(int index)
    {
        if(ScoundrelGame.instance.gold >= itemStats[index].value)
        {
            AudioPlayer.instance.PlaySFX($"Coins-0{Random.Range(1, 6)}");
            ScoundrelGame.instance.gold -= itemStats[index].value;
            goldText.text = $"Gold: {ScoundrelGame.instance.gold}";
            GiveItem(itemStats[index], index);
            items[index].GetComponent<Button>().interactable = false;
        }
    }

    public void GiveItem(ShopItem item, int index)
    {
        switch (item.type)
        {
            case ItemType.Health:
                ScoundrelGame.instance.maxHealth += item.strength;
                ScoundrelGame.instance.health += item.strength;
            break;

            case ItemType.Attack:
                for(int i = Deck.fullDeck.Count - 1; i >= 0; i--)
                {
                    if(Deck.fullDeck[i].suit == Suit.Clubs || Deck.fullDeck[i].suit == Suit.Spades)
                        if(--Deck.fullDeck[i].value <= 0)
                            Deck.fullDeck.RemoveAt(i);
                }
            break;

            case ItemType.PotionCard:
                Deck.fullDeck.Add(new Card(Suit.Hearts, item.strength, Deck.instance.GiveCardArt(Suit.Hearts, item.strength), Deck.instance.RandFoilType(Suit.Hearts)));
            break;

            case ItemType.WeaponCard:
                Deck.fullDeck.Add(new Card(Suit.Diamonds, item.strength, Deck.instance.GiveCardArt(Suit.Diamonds, item.strength), Deck.instance.RandFoilType(Suit.Diamonds)));
            break;

            case ItemType.Special:
                Specials specialType = index == 2 ? currentSpecials[0] : currentSpecials[1];

                switch (specialType)
                {
                    case Specials.potionLimit:
                    ScoundrelGame.instance.potionLimit++;

                    break;

                    case Specials.fireball:
                    ScoundrelGame.instance.SetButtonActive(ScoundrelGame.instance.fireBallButton, true);
                    ScoundrelGame.instance.SetButtonImagesEnabled(ScoundrelGame.instance.fireBallButton, true);
                    ScoundrelGame.instance.fireballScrolls++;
                    ScoundrelGame.instance.SetButtonCornerText(ScoundrelGame.instance.fireBallButton, $"{ScoundrelGame.instance.fireballScrolls}");

                    break;

                    case Specials.skipLimit:
                    ScoundrelGame.instance.skipLimit++;

                    break;

                    case Specials.rageRecovery:
                    
                    if(ScoundrelGame.instance.rageRecovery == 0)
                        ScoundrelGame.instance.rageRecovery = 5;
                    else
                        ScoundrelGame.instance.rageRecovery += 2;

                    break;

                    case Specials.maxMana:
                    ScoundrelGame.instance.wizardMaxMana += item.strength;
                    ScoundrelGame.instance.wizardMana += item.strength;

                    break;
                }
            break;
        }
    }

    public void NextFloorButton()
    {
        GetComponent<Canvas>().enabled = false;
        ScoundrelGame.instance.NewRoom();
        AudioPlayer.instance.StopMusic();
        AudioPlayer.instance.PlayMusic(AudioPlayer.instance.musicClips[Random.Range(1, 5)].clip.name);
        ScoundrelGame.instance.healthText.text = $"Health: {ScoundrelGame.instance.health}/{ScoundrelGame.instance.maxHealth}";
        ScoundrelGame.instance.healthBar.value = (float)ScoundrelGame.instance.health/ScoundrelGame.instance.maxHealth;
        GameObject.Find("GameCanvas").GetComponent<Canvas>().enabled = true;
    }
}

/*
ideas for cool items:

Knight: can drink 1 more potion before potions are disabled

Wizard: consumable Fireball that hits adjacent enemies

Elf: Nimble boots - can skip twice in a row

Warrior: Every time you go to 7 or less health, your rage is turned back on
*/

public enum ItemType{Health, Attack, PotionCard, WeaponCard, Special}

public class ShopItem
{
    public int value;
    public int strength;
    public ItemType type;

}

public enum Specials {potionLimit, fireball, skipLimit, rageRecovery, maxMana}
