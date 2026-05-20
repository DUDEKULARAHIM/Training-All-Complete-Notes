using EFPurchaseOrderLibrary.Repos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ISupplierRepository, EFSupplierRepository>();
builder.Services.AddScoped<IItemRepository, EFItemRepository>();
builder.Services.AddScoped<IPOMasterRepository, EFPOMasterRepository>();
builder.Services.AddScoped<IPODetailRepository, EFPODetailRepository>();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
