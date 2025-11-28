using MediatR;
using Microsoft.EntityFrameworkCore;
using Produtos.Infrastructure.Repositories;
using System.Reflection;
using Totvs.Produtos.Domain.Repositories;
using Totvs.Produtos.Infrastructure.Data;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
	{
		Title = "API de Produtos",
		Version = "v1",
		Description = "Documentação da API de Produtos para BlackFriday"
	});
});

builder.Services.AddDbContext<ProdutosDbContext>(opt =>
	opt.UseInMemoryDatabase("ProdutosDb"));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddMediatR(cfg =>
{
	cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
	cfg.RegisterServicesFromAssembly(typeof(Totvs.Produtos.Application.Handlers.CriarProdutoHandler).Assembly);
});


builder.Services.AddCors(opt =>
{
	opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

app.Run();
