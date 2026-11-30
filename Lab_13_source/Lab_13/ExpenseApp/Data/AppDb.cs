using ExpenseApp.Models;
using Microsoft.EntityFrameworkCore;
namespace ExpenseApp.Data;
public class AppDb(DbContextOptions<AppDb> options):DbContext(options) {
 public DbSet<Expense> Expenses=>Set<Expense>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Account> Accounts=>Set<Account>();
 protected override void OnModelCreating(ModelBuilder b)=>Configure(b);
 public static void Configure(ModelBuilder b){
 b.Entity<Expense>().ToTable("Expenses"); b.Entity<Category>().ToTable("Categories"); b.Entity<Account>().ToTable("Accounts");
 b.Entity<Expense>().Property(x=>x.Amount).HasConversion<double>(); b.Entity<Expense>().Property(x=>x.Budget).HasConversion<double>();
 b.Entity<Expense>().HasIndex(x=>new{x.Title,x.Date,x.AccountId}).IsUnique();
 b.Entity<Expense>().HasOne(x=>x.Category).WithMany().HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Expense>().HasOne(x=>x.Account).WithMany().HasForeignKey(x=>x.AccountId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Category>().HasData(new Category{Id=1,Name="Їжа"},new Category{Id=2,Name="Транспорт"},new Category{Id=3,Name="Житло"},new Category{Id=4,Name="Навчання"},new Category{Id=5,Name="Дозвілля"});
 b.Entity<Account>().HasData(new Account{Id=1,Name="Готівка"},new Account{Id=2,Name="Основна картка"},new Account{Id=3,Name="Заощадження"},new Account{Id=4,Name="Кредитна картка"},new Account{Id=5,Name="Резерв"});
 }
}