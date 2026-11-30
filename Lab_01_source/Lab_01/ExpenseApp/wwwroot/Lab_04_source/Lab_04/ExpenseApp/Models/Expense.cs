using System.ComponentModel.DataAnnotations;
namespace ExpenseApp.Models;
public enum Payment { Cash, Card, Transfer }
public class Expense  {
 public int Id {get;set;}
 [Required(ErrorMessage="Введіть назву"), StringLength(100)] public string Title {get;set;}="";
 public decimal Amount {get;set;}
 public decimal Budget {get;set;}=1000;
 public DateTime Date {get;set;}=DateTime.Today;
 public Payment Payment {get;set;}
 public string? Note {get;set;}
}
