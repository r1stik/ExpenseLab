using Microsoft.EntityFrameworkCore.Infrastructure; using Microsoft.EntityFrameworkCore.Migrations;
namespace ExpenseApp.Data.Migrations;
[DbContext(typeof(AppDb))][Migration("202611300001_Initial")]
public class Initial:Migration {
 protected override void Up(MigrationBuilder m){
 m.Sql("CREATE TABLE Categories (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)");m.Sql("CREATE TABLE Accounts (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)");
 m.Sql("CREATE TABLE Expenses (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Amount REAL NOT NULL, Budget REAL NOT NULL, Date TEXT NOT NULL, Payment INTEGER NOT NULL, Note TEXT NULL, CategoryId INTEGER NOT NULL REFERENCES Categories(Id) ON DELETE RESTRICT, AccountId INTEGER NOT NULL REFERENCES Accounts(Id) ON DELETE RESTRICT, SearchText TEXT NOT NULL)");
 m.Sql("CREATE UNIQUE INDEX IX_Expenses_Title_Date_AccountId ON Expenses(Title,Date,AccountId)");
 m.Sql("CREATE INDEX IX_Expenses_CategoryId ON Expenses(CategoryId)");m.Sql("CREATE INDEX IX_Expenses_AccountId ON Expenses(AccountId)");
 m.Sql("INSERT INTO Categories VALUES (1,'Їжа'),(2,'Транспорт'),(3,'Житло'),(4,'Навчання'),(5,'Дозвілля')");m.Sql("INSERT INTO Accounts VALUES (1,'Готівка'),(2,'Основна картка'),(3,'Заощадження'),(4,'Кредитна картка'),(5,'Резерв')");}
 protected override void Down(MigrationBuilder m){m.DropTable("Expenses");m.DropTable("Categories");m.DropTable("Accounts");}
 protected override void BuildTargetModel(Microsoft.EntityFrameworkCore.ModelBuilder b)=>AppDb.Configure(b);
}