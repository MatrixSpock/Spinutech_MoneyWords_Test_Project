using System.ComponentModel.DataAnnotations;

namespace MoneyWords.Web.Models;

public class AmountViewModel
{
    [Required(ErrorMessage = "Amount is required")]
    [Range(typeof(decimal), "0", "999999999999.99",
        ErrorMessage = "Enter a number between 0 and 999,999,999,999.99")]
    public decimal? Amount { get; set; }

    public string? Result { get; set; }
}
