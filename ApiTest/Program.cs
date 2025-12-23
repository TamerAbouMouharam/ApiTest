var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/multiply/{num1}/{num2}", (double num1, double num2) =>
{
    return num1 * num2;
});

app.Run();
