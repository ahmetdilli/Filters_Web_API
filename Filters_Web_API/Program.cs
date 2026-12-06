using Filters_Web_API.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Add Filters services to the container
builder.Services.AddScoped<AuthorizationAPIFilter>();
builder.Services.AddScoped<ResourceAPIFilter>();
builder.Services.AddScoped<ActionAPIFilter>();
builder.Services.AddScoped<WrapResultAPIFilter>();


builder.Services.AddControllers(opt =>
{
    opt.Filters.Add<GlobalExceptionAPIFilter>();  //Tüm controller ve action'lara uygulanacak global exception filter ekleniyor
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
