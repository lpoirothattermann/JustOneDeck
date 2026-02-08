namespace JustOneDeck.Models;

public class CardWord
{
    public string Word { get; private set; }

    public CardWord(string word)
    {
        Word = word;
    }
}