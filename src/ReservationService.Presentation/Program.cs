using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ReservationService.Infrastructure.Extensions;
using ReservationService.Presentation.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

app.MapGrpcService<ReservationGrpcServiceImpl>();

app.Run();
