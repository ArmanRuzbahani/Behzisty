using Microsoft.EntityFrameworkCore;
using Participation.Domain.DbContext;
using static System.Net.Mime.MediaTypeNames;
using Participation.Application.Contracts;
using Participation.Infrastructure.Repository;
using FluentValidation;
//using FluentValidation.AspNetCore;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Participation.Api.Services;
using Participation.Application.Feature.File.Validator;
using MediatR;
using Participation.Application.Common.Behaviors;
using Participation.Api.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Participation.Application.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()   // برای تست محلی
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var jwt = builder.Configuration.GetSection("Jwt");
var keyBytes = Encoding.UTF8.GetBytes(jwt["Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ParticipationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BehzistiDB")));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true; 

});


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies()));

builder.Services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICampaignRepository, CampaignRepository>();
builder.Services.AddScoped<IChashRepository, CashRepository>();
builder.Services.AddScoped<IContributionService,ContributionService>();
builder.Services.AddScoped<IContributionBaseRepository, ContributionBaseRepository>();
builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentCancelRepository, PaymentCancelRepository>();
builder.Services.AddScoped<ICheckeRepository, CheckRepository>();
builder.Services.AddScoped<ICashCardRepository, CashCardRepository>();
builder.Services.AddScoped<INonCashRepository, NonCashRepository>();
builder.Services.AddScoped<IShoppingCardRepository, ShoppingCardRepository>();
builder.Services.AddScoped<IContributionCancelRepository,ContributionCancelRepository>();
builder.Services.AddScoped<IUSSDRepository,USSDRepository>();
builder.Services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();
builder.Services.AddHostedService<CampaignExpirationService>();
builder.Services.AddValidatorsFromAssembly(typeof(UploadFileCommandValidator).Assembly);
builder.Services.AddScoped<IRegisterNeedRepository, RegisterNeedRepository>();

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

builder.Services.AddLogging(loggingBuilder =>
{
    loggingBuilder.AddConsole();
    loggingBuilder.AddDebug();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

