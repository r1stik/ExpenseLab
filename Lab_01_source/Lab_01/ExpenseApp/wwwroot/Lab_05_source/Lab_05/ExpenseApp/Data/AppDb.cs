using ExpenseApp.Models; using Microsoft.EntityFrameworkCore;
namespace ExpenseApp.Data;
public class AppDb(DbContextOptions<AppDb> options):DbContext(options){
 public DbSet<Expense> Expenses=>Set<Expense>();
 protected override void OnModelCreating(ModelBuilder b)=>Configure(b);
 public static void Configure(ModelBuilder b){b.Entity<Expense>().ToTable("Expenses");b.Entity<Expense>().Property(x=>x.Amount).HasConversion<double>();b.Entity<Expense>().Property(x=>x.Budget).HasConversion<double>();}}