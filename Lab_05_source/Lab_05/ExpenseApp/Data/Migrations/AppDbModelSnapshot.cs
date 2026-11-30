using Microsoft.EntityFrameworkCore;using Microsoft.EntityFrameworkCore.Infrastructure;using Microsoft.EntityFrameworkCore.Migrations;
namespace ExpenseApp.Data.Migrations;
[DbContext(typeof(AppDb))] public class AppDbModelSnapshot:ModelSnapshot {protected override void BuildModel(ModelBuilder b)=>AppDb.Configure(b);}