using DarkKitchen.Api;
using DarkKitchen.Api.DependencyInjection;
using DarkKitchen.Api.Filters;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAngularCors();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ExceptionFilter>();
})
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddImporter();
builder.Services.AddFileService(builder.Environment);
var app = builder.Build();
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
DataSeeder.SeedAdmin(app.Services);
app.UseStaticFiles();
app.Run();
public partial class Program
{
}
