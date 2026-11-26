// Модель предметной области или ViewModel для передачи данных между MVC и Razor. Сущности могут отображаться в таблицы БД.
using System.ComponentModel.DataAnnotations;
using FinanceManagement.Validation;

namespace FinanceManagement.Models;

public class CreateAccountViewModel
{
    [StringLength(20,
        ErrorMessage = "Название должно содержать не более 20 символов")]
    [RegularExpression(ValidationPatterns.Name,
        ErrorMessage =
            "Начните название с буквы или цифры. " +
            "Допустимы буквы, цифры, пробелы и знаки . , ' ( ) -")]
    [Display(Name = "Название счёта")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Укажите валюту")]
    [RegularExpression("^(KZT|USD|EUR)$",
        ErrorMessage = "Выберите KZT, USD или EUR")]
    [Display(Name = "Валюта")]
    public string CurrencyCode { get; set; } = "KZT";
}
