namespace MoneyWords.Core;

public interface IAmountToWordsConverter
{
    string Convert(decimal amount);
}
