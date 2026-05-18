using VetCDSS.Infrastructure.Persistence;
using VetCDSS.Infrastructure.Repositories;
using VetCDSS.Infrastructure.ExternalServices;
using VetCDSS.Application.Services;
using VetCDSS.Domain.Rules;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<VetCDSSDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IDiseaseRepository, DiseaseRepository>();
builder.Services.AddScoped<IDrugRepository, DrugRepository>();
builder.Services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();

builder.Services.AddScoped<IRule<DrugSuitabilityContext>, SpeciesContraindicationRule>();
builder.Services.AddScoped<IRule<DrugSuitabilityContext>, AgeRestrictionRule>();
builder.Services.AddScoped<IRule<DrugSuitabilityContext>, OrganRiskRule>();
builder.Services.AddScoped<IRule<DrugSuitabilityContext>, DiseaseInteractionRule>();
builder.Services.AddScoped<IRule<DrugSuitabilityContext>, WeightDosageRule>();
builder.Services.AddScoped<IRule<DrugSuitabilityContext>, PregnancyRiskRule>();
builder.Services.AddScoped<RuleEngineService>();
builder.Services.AddScoped<DosageCalculationService>();
builder.Services.AddScoped<DrugSuitabilityService>();
builder.Services.AddScoped<RiskExplanationService>();

builder.Services.AddHttpClient<IAIExplanationService, AIExplanationServiceClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["AIService:BaseUrl"] ?? "http://localhost:8000"));

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
