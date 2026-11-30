using System.ComponentModel.DataAnnotations;
namespace ExpenseApp.Models;
public enum Payment { Cash, Card, Transfer }
public class Expense : IValidatableObject {
 public int Id {get;set;}
 [Required(ErrorMessage="Введіть назву"), StringLength(100)] public string Title {get;set;}="";
 [Range(0.01,10000000,ErrorMessage="Сума має бути додатною")] public decimal Amount {get;set;}
 [Range(0.01,10000000,ErrorMessage="Ліміт має бути додатним")] public decimal Budget {get;set;}=1000;
 public DateTime Date {get;set;}=DateTime.Today;
 public Payment Payment {get;set;}
 public string? Note {get;set;}
 public int CategoryId {get;set;}
 public Category? Category {get;set;}
 public int AccountId {get;set;}
 public Account? Account {get;set;}
 public string SearchText {get;set;}="";
 public IEnumerable<ValidationResult> Validate(ValidationContext context) { if(Amount>Budget) yield return new ValidationResult("Сума перевищує ліміт",new[]{nameof(Amount)}); }
}
public class Category { public int Id {get;set;} [Required(ErrorMessage="Введіть назву")] public string Name {get;set;}=""; }
public class Account { public int Id {get;set;} [Required(ErrorMessage="Введіть назву")] public string Name {get;set;}=""; }
