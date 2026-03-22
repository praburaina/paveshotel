var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();




app.MapGet("/", () =>
{
   
    return "Successs";
});
app.MapControllers();

app.Run();

