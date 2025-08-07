using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[System.Serializable]
public class Card
{
    public enum Suit{ Hearts, Diamonds, Clubs, Spades } 
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public Suit suit;
    public Rank rank;
    public Sprite cardSprite;

    public Card(Suit s, Rank r)
    {
        suit = s;
        rank = r;
    }
    public int GetPokDengValue()
    {
        if (rank == Rank.Ace) return 1;
        if (rank >= Rank.Jack) return 0;
        return (int)rank;
    }

    public string GetDisplayName()
    {
        return rank.ToString() + " of " + suit.ToString();
    }
}

public class GamePlay : MonoBehaviour
{
    [Header("UI References")]
    public Button butDeal;
    public Image[] imgCard = new Image[4];
    public TextMeshProUGUI txtPlayScore, txtAiScore, txtResuit;

    [Header("Card Sprites")]
    public Sprite[] cardSprites = new Sprite[52];
    public Sprite cardBackSprites;

    private List<Card> deck = new List<Card>();
    private List<Card> playerHand = new List<Card>();
    private List<Card> aiHand = new List<Card>();

    int playerScore, aiScore;

    void Start()
    {
        butDeal.onClick.AddListener(DealCards);
    }

    void CreateDeck()
    {
        deck.Clear();
        for (int suit = 0; suit < 4; suit++)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                Card newCard = new Card((Card.Suit)suit, (Card.Rank)rank);
                int spriteIndex = suit * 13 + (rank - 1);
                if (spriteIndex < cardSprites.Length && cardSprites[spriteIndex] != null)
                {
                    newCard.cardSprite = cardSprites[spriteIndex];
                }
                deck.Add(newCard);
            }
        }
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Card temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    void ClearHand()
    {
        playerHand.Clear();
        aiHand.Clear();
    }

    void DealCards()
    {
        ClearHand();
        for (int i = 0; i < 2; i++)
        {
            playerHand.Add(DrawCard());
            aiHand.Add(DrawCard());
        }
        UpdateImages();
        UpdateScore();
        CheckResult();
    }

    Card DrawCard()
    {
        if (deck.Count == 0)
        {
            CreateDeck();
            ShuffleDeck();
        }

        Card drawnCard = deck[0];
        deck.RemoveAt(0);
        return drawnCard;
    }

    void UpdateImages()
    {
        for (int i = 0; i < playerHand.Count; i++)
        {
            imgCard[i].sprite = playerHand[i].cardSprite;
            imgCard[i+2].sprite = aiHand[i].cardSprite;
        }
    }

    void UpdateScore()
    {
        playerScore = playerHand[0].GetPokDengValue() + playerHand[1].GetPokDengValue();
        aiScore = aiHand[0].GetPokDengValue() + aiHand[1].GetPokDengValue();
        if (playerScore > 9) playerScore -= 10;
        if (aiScore > 9) aiScore -= 10;
        txtPlayScore.text = playerScore.ToString();
        txtAiScore.text = aiScore.ToString();
    }

    void CheckResult()
        {
        if (playerScore > aiScore)
        {
            txtResuit.text = "Player Wins!";
        }
        else if (playerScore < aiScore)
        {
            txtResuit.text = "AI Wins!";
        }
        else
        {
            txtResuit.text = "It's a Draw!";
        }
    }

    void Update()
    {
        
    }
}
