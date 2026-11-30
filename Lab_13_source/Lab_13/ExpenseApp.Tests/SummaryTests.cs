using Xunit;using ExpenseApp.Data;using ExpenseApp.Models;using ExpenseApp.Services;using Microsoft.Data.Sqlite;using Microsoft.EntityFrameworkCore;
public class SummaryTests:IDisposable {
 readonly SqliteConnection connection=new("Data Source=:memory:"); readonly AppDb db;
 public SummaryTests(){connection.Open();db=new AppDb(new DbContextOptionsBuilder<AppDb>().UseSqlite(connection).Options);db.Database.EnsureCreated();}
 async Task Seed(){db.Expenses.AddRange(new Expense{Title="A",Amount=10,CategoryId=1,AccountId=1,Date=new DateTime(2026,1,1)},new Expense{Title="B",Amount=20,CategoryId=1,AccountId=1,Date=new DateTime(2026,2,1)},new Expense{Title="C",Amount=5,CategoryId=2,AccountId=1,Date=new DateTime(2026,2,2)});await db.SaveChangesAsync();}
 [Fact]public async Task Empty(){var s=await Summary.Calculate(db.Expenses);Assert.Empty(s.Categories);Assert.Equal(0m,s.Total);}
 [Fact]public async Task Total(){await Seed();Assert.Equal(35m,(await Summary.Calculate(db.Expenses)).Total);}
 [Fact]public async Task Categories(){await Seed();Assert.Equal(2,(await Summary.Calculate(db.Expenses)).Categories.Count);}
 [Fact]public async Task Months(){await Seed();Assert.Equal(25m,(await Summary.Calculate(db.Expenses)).Months.Single(x=>x.Name=="2026-02").Total);}
 [Fact]public async Task Filter(){await Seed();Assert.Equal(30m,(await Summary.Calculate(db.Expenses.Where(x=>x.CategoryId==1))).Total);}
 public void Dispose(){db.Dispose();connection.Dispose();}
}