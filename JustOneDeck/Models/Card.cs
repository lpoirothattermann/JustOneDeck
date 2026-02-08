namespace JustOneDeck.Models;

public class Card
{
    public CardWord FirstWord { get; private set; }
    public CardWord SecondWord { get; private set; }
    public CardWord ThirdWord { get; private set; }
    public CardWord FourthWord { get; private set; }
    public CardWord FifthWord { get; private set; }

    public Card(
        CardWord firstWord,
        CardWord secondWord,
        CardWord thirdWord,
        CardWord fourthWord,
        CardWord fifthWord)
    {
        FirstWord = firstWord;
        SecondWord = secondWord;
        ThirdWord = thirdWord;
        FourthWord = fourthWord;
        FifthWord = fifthWord;
    }
}