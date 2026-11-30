using Microsoft.EntityFrameworkCore.Infrastructure; using Microsoft.EntityFrameworkCore.Migrations;
namespace ExpenseApp.Data.Migrations;
[DbContext(typeof(AppDb))][Migration("202611300001_Init")]
public class Initial:Migration {
 protected override void Up(MigrationBuilder m)=>m.Sql("CREATE TABLE Expenses (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Amount REAL NOT NULL, Budget REAL NOT NULL, Date TEXT NOT NULL, Payment INTEGER NOT NULL, Note TEXT NULL)");
 protected override void Down(MigrationBuilder m)=>m.DropTable("Expenses");
}