using AM.ApplicationCore.Interfaces;
using AM.Infrastructure;
using HiveQ.Core.Interfaces;
using HiveQ.Core.Interfaces.IAuthentication;
using HiveQ.Core.Interfaces.IProto;
using HiveQ.Core.Interfaces.IPserie;
using HiveQ.Core.Interfaces.ISerie.ICahier_de_Passasion;
using HiveQ.Core.Interfaces_Service.Serie.Cahier_de_Passasion;
using HiveQ.Core.InterfacesService;
using HiveQ.Core.InterfacesService.ISerie.ICahier_de_Passasion;
using HiveQ.Core.InterfacesService.ScoreCard;
using HiveQ.Core.IRepository;
using HiveQ.Core.IRepository.IPreserieRepo;
using HiveQ.Core.IRepository.IScoreCardRepo;
using HiveQ.Core.IRepository.ISerieRepo.Cahier;
using HiveQ.Core.Record.AuthentificationRecord;
using HiveQ.Core.Repository;
using HiveQ.Core.Services;
using HiveQ.Core.Services.preseries;
using HiveQ.Core.Services.ProtoService;
using HiveQ.Core.Services.ScoreCardService;
using HiveQ.Core.Services.Serie.Cahier_de_Passasion;
using HiveQ.Core.Services.ServiceAuthentication;
using HiveQ.Core.Services.SingInService;
using HiveQ.Infrastructure.Repository;
using HiveQ.Infrastructure;
using HiveQ.Infrastructure.Repository;
using HiveQ.Infrastructure.Repository.PreserieRepo;
using HiveQ.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion;
using HiveQ.Infrastructure.Repository.RepoSerie.ScordCard;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text;

// Load local secrets from .env (searched from the current folder upwards) before configuration is built
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Base de données
builder.Services.AddDbContext<AsteelFlash>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("conn")));

// 2️⃣ Services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITokenService, JwtService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISignUpService, SignUpService>();
builder.Services.AddScoped<ISignInService, SignInService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.AddScoped<IProtoRepository, ProtoRepository>();
builder.Services.AddScoped<IProtoService, ProtoService>();
builder.Services.AddScoped<IVppService, VppService>();
builder.Services.AddScoped<IVppRepository, VppRepository>();

builder.Services.AddScoped<ILaserService, LaserService>();
builder.Services.AddScoped<ILaserRepository, LaserRepository>();

builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

builder.Services.AddScoped<IDekService, DekService>();
builder.Services.AddScoped<IDekRepository, DekRepository>();


builder.Services.AddScoped<ISpiService, SpiService>();
builder.Services.AddScoped<ISpiRepository, SpiRepository>();

builder.Services.AddScoped<IMachineService, MachineService>();
builder.Services.AddScoped<IMachineRepository, MachineRepository>();

builder.Services.AddScoped<IPdcaService, PdcaService>();
builder.Services.AddScoped<IPdcaRepository, PdcaRepository>();

builder.Services.AddScoped<IFaiService, FaiService>();
builder.Services.AddScoped<IFaiRepository, FaiRepository>();

builder.Services.AddScoped<IAoiService, AoiService>();
builder.Services.AddScoped<IAoiRepository, AoiRepository>();

builder.Services.AddScoped<IFourService, FourService>();
builder.Services.AddScoped<IFourRepository, FourRepository>();

builder.Services.AddScoped<IEtapeSuivanteService, EtapeSuivanteService>();
builder.Services.AddScoped<IDefautAoiRepository, DefautAoiRepository>();


builder.Services.AddScoped<IRxService, RxService>();
builder.Services.AddScoped<IRxRepository, RxRepository>();


builder.Services.AddScoped<IVerificationCarteService, VerificationCarteService>();
builder.Services.AddScoped<IVerificationCarteRepository, VerificationCarteRepository>();

builder.Services.AddScoped<IPreserieService, PreserieService>();
builder.Services.AddScoped<IPreserieRepository, PreserieRepository>();


builder.Services.AddScoped<IDerogationRepository, DerogationRepository>();
builder.Services.AddScoped<IDerogationService, DerogationService>();

builder.Services.AddScoped<IDefautDetecteRepository, DefautDetecteRepository>();
builder.Services.AddScoped<IDefautService, DefautService>();


builder.Services.AddScoped<IKpiRepository, KpiRepository>();
builder.Services.AddScoped<IKpiService, KpiService>();


builder.Services.AddScoped<IEtapesCmsService, EtapesCmsService>();


builder.Services.AddScoped<ISuiviParReferenceRepository, SuiviParReferenceRepository>();
builder.Services.AddScoped<ISuiviParReferenceService, SuiviParReferenceService>();

builder.Services.AddScoped<ISuiviHoraireService, SuiviHoraireService>();
builder.Services.AddScoped<ISuiviHoraireRepository, SuiviHoraireRepository>();

builder.Services.AddScoped<IDefautDetecteSerieService, DefautDetecteSerieService>();
builder.Services.AddScoped<IDefautDetecteSerieRepository, DefautDetecteSerieRepository>();

builder.Services.AddScoped<IServiceAuditFlash, AuditFlashService>();
builder.Services.AddScoped<IRepoAuditFlash, RepoAuditFlash>();

builder.Services.AddScoped<IServiceCalculePpm, ServiceCalculePpm>();
builder.Services.AddScoped<IRepoCalculePpm, RepoCalculePpm>();

builder.Services.AddScoped<ICalculePpmGlobalRepository, CalculePpmGlobalRepository>();

builder.Services.AddScoped<IFpyMensuelRepository, FpyMensuelRepository>();

builder.Services.AddScoped<IRebutAnnuelService, RebutAnnuelService>();
builder.Services.AddScoped<IRebutAnnuelRepository, RebutAnnuelRepository>();

builder.Services.AddScoped<ITopDefautsRepository, TopDefautsRepository>();
builder.Services.AddScoped<IBilanAuditFlashRepository, BilanAuditFlashRepository>();
builder.Services.AddScoped<IAuditFlashScoreService, AuditFlashScoreService>();

builder.Services.AddScoped<IGestionProduitsRepository, GestionProduitsRepository>();
builder.Services.AddScoped<IGestionProduitsService, GestionProduitsService>();


builder.Services.AddScoped<KsmartExtractor>();


builder.Services.AddHostedService<PdcaReminderService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

// Add services
builder.Services.AddHttpContextAccessor();
builder.Services.AddRazorPages();

// 3️⃣ HTTP Client
builder.Services.AddHttpClient("WithCookies")

    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = new System.Net.CookieContainer(),
            AllowAutoRedirect = true
        };
    });

// Sessions
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// JWT Settings
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"]!;
var issuer = jwtSettings["ValidIssuer"]!;
var audience = jwtSettings["ValidAudience"]!;
var key = Encoding.ASCII.GetBytes(jwtKey);

// 🔧 AUTHENTIFICATION CORRIGÉE
builder.Services.AddAuthentication(options =>
{
    // Pour les pages Razor, utilisez Cookie par défaut
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Erreur/RoleNonAutorise";
    options.Cookie.Name = "AsteelFlashSession";
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.SlidingExpiration = true; // Important pour renouveler automatiquement
})
.AddJwtBearer("Bearer", options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.FromMinutes(5) // Un peu de marge pour l'horloge
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // Récupérer le token depuis le cookie si présent
            if (context.Request.Cookies.ContainsKey("AccessToken"))
            {
                context.Token = context.Request.Cookies["AccessToken"];
            }
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            // Log pour debug
            Console.WriteLine($"JWT Challenge: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        }
    };
});

// 🔐 AUTORISATION AMÉLIORÉE
builder.Services.AddAuthorization(options =>
{
    // Politique par défaut pour les pages Razor
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme)
        .Build();

    // Politique pour les API JWT
    options.AddPolicy("JwtPolicy", policy =>
    {
        policy.AuthenticationSchemes.Add("Bearer");
        policy.RequireAuthenticatedUser();
    });

    // Politique pour le rôle TECHNICIENNE
    options.AddPolicy("TechniciennePolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("TECHNICIENNE");
        policy.AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme);
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .WithOrigins("http://localhost:7176")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddControllers();

var app = builder.Build();

// 🔧 ORDRE DES MIDDLEWARES CORRIGÉ
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// CORS avant l'authentification
app.UseCors("AllowAll");

app.UseRouting();

// Session avant l'authentification
app.UseSession();

// 🔍 Middleware de debug amélioré
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    var tokenHeader = context.Request.Headers["Authorization"].FirstOrDefault();
    var tokenCookie = context.Request.Cookies["AccessToken"];
    var sessionCookie = context.Request.Cookies["AsteelFlashSession"];

    Console.WriteLine($"🔍 Path: {path}");
    Console.WriteLine($"🔍 Auth Header: {!string.IsNullOrEmpty(tokenHeader)}");
    Console.WriteLine($"🔍 Token Cookie: {!string.IsNullOrEmpty(tokenCookie)}");
    Console.WriteLine($"🔍 Session Cookie: {!string.IsNullOrEmpty(sessionCookie)}");

    await next();

    Console.WriteLine($"🔍 Response Status: {context.Response.StatusCode}");
    if (context.Response.StatusCode == 401)
    {
        Console.WriteLine($"❌ 401 Unauthorized for path: {path}");
    }
});

// Authentification et autorisation
app.UseAuthentication();

app.UseAuthorization();

// Routes
app.MapControllers();
app.MapRazorPages();

app.Run();
