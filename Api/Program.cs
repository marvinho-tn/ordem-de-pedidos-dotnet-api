using Api.Endpoints;
using Api.Config;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLib(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

var app = builder.Build();

app.AddOrderEndpoints();
app.AddUserEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Orders API v1");
        options.RoutePrefix = "swagger";
    });
}

app.Run();