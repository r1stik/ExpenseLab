using ExpenseApp.Components; using ExpenseApp.Data; using ExpenseApp.Services; using Microsoft.EntityFrameworkCore; using Scalar.AspNetCore;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents(); builder.Services.AddOpenApi();
builder.Services.AddDbContextFactory<AppDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("Default")).ConfigureWarnings(w=>w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
var app=builder.Build();
if(!app.Environment.IsDevelopment()) app.UseExceptionHandler("/error");
app.UseStaticFiles(); app.UseAntiforgery();
app.MapOpenApi(); app.MapScalarApiReference();
app.MapGet("/api/expenses",async(IDbContextFactory<AppDb> f)=>{await using var db=await f.CreateDbContextAsync();return await db.Expenses.Select(x=>new ExpenseDto(x.Id,x.Title,x.Amount,x.Date,x.Category!.Name,x.Account!.Name)).ToListAsync();});
app.MapGet("/api/expenses/{id:int}",async Task<Microsoft.AspNetCore.Http.HttpResults.Results<Microsoft.AspNetCore.Http.HttpResults.Ok<ExpenseDto>,Microsoft.AspNetCore.Http.HttpResults.NotFound>>(int id,IDbContextFactory<AppDb> f)=>{await using var db=await f.CreateDbContextAsync();var x=await db.Expenses.Where(x=>x.Id==id).Select(x=>new ExpenseDto(x.Id,x.Title,x.Amount,x.Date,x.Category!.Name,x.Account!.Name)).FirstOrDefaultAsync();return x is null?TypedResults.NotFound():TypedResults.Ok(x);});
app.MapGet("/api/summary",async(IDbContextFactory<AppDb> f)=>{await using var db=await f.CreateDbContextAsync();return await Summary.Calculate(db.Expenses);});
app.MapGet("/export",async(IDbContextFactory<AppDb> f)=>{await using var db=await f.CreateDbContextAsync();var rows=await db.Expenses.ToListAsync();var csv="Назва,Сума,Дата\n"+string.Join("\n",rows.Select(x=>"\""+x.Title.Replace("\"","\"\"")+"\","+x.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture)+","+x.Date.ToString("yyyy-MM-dd")));return Results.File(System.Text.Encoding.UTF8.GetBytes(csv),"text/csv","expenses.csv");});
app.MapRazorComponents<App>();
await using(var scope=app.Services.CreateAsyncScope()){var db=scope.ServiceProvider.GetRequiredService<AppDb>();await db.Database.MigrateAsync();}
app.Run();
