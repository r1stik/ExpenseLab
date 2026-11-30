using ExpenseApp.Models; using Microsoft.EntityFrameworkCore;
namespace ExpenseApp.Services;
public record SummaryRow(string Name,int Count,decimal Total);
public record SummaryResult(List<SummaryRow> Categories,List<SummaryRow> Months,decimal Total);
public static class Summary {
 public static async Task<SummaryResult> Calculate(IQueryable<Expense> q){
 var rows=await q.Select(x=>new{x.Amount,x.Date,Category=x.Category!.Name}).ToListAsync();
 return new(rows.GroupBy(x=>x.Category).OrderBy(x=>x.Key).Select(g=>new SummaryRow(g.Key,g.Count(),g.Sum(x=>x.Amount))).ToList(),rows.GroupBy(x=>x.Date.ToString("yyyy-MM")).OrderBy(x=>x.Key).Select(g=>new SummaryRow(g.Key,g.Count(),g.Sum(x=>x.Amount))).ToList(),rows.Sum(x=>x.Amount));
 }
}