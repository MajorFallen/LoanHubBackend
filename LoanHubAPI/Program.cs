using System.Security.Claims;
using System.Text.Json.Serialization;
using LoanHubAPI.Data;
using LoanHubAPI.Models.Entities;
using LoanHubAPI.Repositories.JobTypeRepositories;
using LoanHubAPI.Repositories.LoanOfferRepositories;
using LoanHubAPI.Repositories.OfferRepositories;
using LoanHubAPI.Repositories.PersonalDataUserRepositories;
using LoanHubAPI.Repositories.QuoteRepositories;
using LoanHubAPI.Repositories.UserRepositories;
using LoanHubAPI.Services.JobTypeServices;
using LoanHubAPI.Services.LecturerLoanService;
using LoanHubAPI.Services.LecturerLoanService.LecturerApi;
using LoanHubAPI.Services.LoanOfferService;
using LoanHubAPI.Services.OfferServices;
using LoanHubAPI.Services.PersonalDataUserServices;
using LoanHubAPI.Services.QuoteServices;
using LoanHubAPI.Services.UserServices;
using LoanHubAPI.Transformations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace LoanHubAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddScoped<IOfferRepository, DatabaseOfferRepository>();
        builder.Services.AddScoped<IOfferService, OfferService>();

        builder.Services.AddScoped<IQuoteRepository, DatabaseQuoteRepository>();
        builder.Services.AddScoped<IQuoteService, QuoteService>();

        builder.Services.AddScoped<IUserRepository, DatabaseUserRepository>();
        builder.Services.AddScoped<IUserService, UserService>();

        builder.Services.AddScoped<IPersonalDataUserRepository, DatabasePersonalDataUserRepository>();
        builder.Services.AddScoped<IPersonalDataUserService, PersonalDataUserService>();

        builder.Services.AddScoped<IJobTypeRepository, DatabaseJobTypeRepository>();
        builder.Services.AddScoped<IJobTypeService, JobTypeService>();
        
        builder.Services.AddScoped<ILoanOfferRepository, DatabaseLoanOfferRepository>();
        builder.Services.AddScoped<ILoanOfferService, LoanOfferService>();

        builder.Services.AddSingleton<IBlobStorageService>(sp => new BlobStorageService(builder.Configuration["BlobStorage:ConnectionString"], builder.Configuration["BlobStorage:ContainerName"]));

        builder.Services.AddSingleton<IEmailService>(sp =>
        {
            var config = builder.Configuration;
            var blobStorage = sp.GetRequiredService<IBlobStorageService>();

            return new EmailService(
                config["Email:ConnectionString"],
                config["Email:DefaultSender"],
                blobStorage
            );
        });


        builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                
                options.Cookie.SameSite = SameSiteMode.None; 
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            })
            .AddOpenIdConnect(options =>
            {
                var googleConfig = builder.Configuration.GetSection("Authentication:Google");
    
                options.Authority = googleConfig["Authority"];
                options.ClientId = googleConfig["ClientId"];
                options.ClientSecret = googleConfig["ClientSecret"];

                options.CallbackPath = "/signin-google"; 
    
                options.Scope.Add("openid");
                options.Scope.Add("email");
                options.Scope.Add("profile");

                options.SaveTokens = true;
    
                options.ResponseType = OpenIdConnectResponseType.Code;

                options.Events.OnTokenValidated += context =>
                {
                    var userService = (IUserService)context.HttpContext.RequestServices.GetService(typeof(IUserService));
                    userService.AddOrFetchUserAfterOpenIdLogin(context.Principal.FindFirst(ClaimTypes.Email).Value);
                    return Task.CompletedTask;
                };
            });

        builder.Services.AddTransient<IClaimsTransformation, ClaimsTransformation>();
        
        builder.Services.AddAuthorization();

        builder.Services.AddHttpClient<LecturerQuoteClient>(client =>
            client.BaseAddress = new Uri("https://mini.loanbank.api.snet.com.pl/swagger/index.html"));
        builder.Services.AddHttpClient<LecturerOfferClient>(client =>
            client.BaseAddress = new Uri("https://mini.loanbank.api.snet.com.pl/swagger/index.html"));

        builder.Services.AddDbContext<LoanHubDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<ILecturerLoanService, LecturerLoanService>();

        // TODO: remove on production
        builder.Services.AddCors(options =>
        {
            // options.AddPolicy("AllowAllOrigins",
            //     corsPolicyBuilder =>
            //     {
            //         corsPolicyBuilder.AllowAnyOrigin()
            //             .AllowAnyMethod()
            //             .AllowAnyHeader();
            //     });
            options.AddPolicy("AllowReact", policy =>
            {
                policy.WithOrigins("https://loanhubfrontend.z1.web.core.windows.net")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
        
        var app = builder.Build();
        
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LoanHubDbContext>();
            db.Database.Migrate(); 
        }
        


        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // TODO: remove on production
        // app.UseCors("AllowAllOrigins");
        app.UseCors("AllowReact");
        
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}