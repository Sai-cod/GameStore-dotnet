
using System.Security.Principal;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddGameStoreDb();

builder.Services.AddValidation();

var app = builder.Build();

app.MapGamesEndpoints();


app.MigrateDb();

app.Run();
