using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;
using System.Repository;
using System.Service;
using System.Text;
using System.Text.Json.Serialization;
using BridgeVibrationDataSystem.MiddleWares;
using BridgeVibrationDataSystem.Hubs;
using BridgeVibrationDataSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 配置JSON序列化以处理循环引用 - 使用 IgnoreCycles 而不是 Preserve
        // IgnoreCycles 会忽略循环引用而不是添加元数据
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.MaxDepth = 64;
        // 使用 camelCase 命名规范，与前端保持一致
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // 添加JWT认证到Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 添加数据库上下文
builder.Services.AddDbContext<BridgeDbContext>(sp =>
{
    var connStr = builder.Configuration.GetConnectionString("StrConn");
    sp.UseSqlServer(connStr);
});

// 注册仓储层
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IBridgeRepository, BridgeRepository>();
builder.Services.AddScoped<ISensorRepository, SensorRepository>();
builder.Services.AddScoped<ISensorDataRepository, SensorDataRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAlarmRecordRepository, AlarmRecordRepository>();

// 注册服务层
builder.Services.AddScoped<IBridgeService, BridgeService>();
builder.Services.AddScoped<ISensorService, SensorService>();
builder.Services.AddScoped<ISensorDataService, SensorDataService>();
builder.Services.AddScoped<ISensorMonitoringService, SensorMonitoringService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAlarmService, AlarmService>();
builder.Services.AddScoped<IMaintenanceTaskService, MaintenanceTaskService>();
builder.Services.AddScoped<IMaintenanceRecordService, MaintenanceRecordService>();
builder.Services.AddScoped<ISystemLogService, SystemLogService>();
builder.Services.AddScoped<IHistoryDataService, HistoryDataService>();
builder.Services.AddScoped<ISensorTypeService, SensorTypeService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IBridgeAnalysisService, BridgeAnalysisService>();
builder.Services.AddScoped<IMyWorkspaceService, MyWorkspaceService>();
builder.Services.AddScoped<IHistoryAiAnalysisService, HistoryAiAnalysisService>();
builder.Services.AddSingleton<IJwtService, JwtService>();

builder.Services.AddMemoryCache();
builder.Services.Configure<HistoryAiOptions>(builder.Configuration.GetSection("AiAnalysis"));
builder.Services.AddHttpClient("HistoryAi", (sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<HistoryAiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl.EndsWith("/") ? options.BaseUrl : $"{options.BaseUrl}/");
});

// 注册实时数据服务
builder.Services.AddSingleton<RealTimeDataService>();

// 注册传感器数据文件日志服务
builder.Services.AddSingleton<SensorDataFileLogger>();

// 添加SignalR
builder.Services.AddSignalR();

// 配置JWT认证
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = System.Security.Claims.ClaimTypes.Role
    };

    // 配置SignalR使用JWT
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/sensorhub"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// 添加授权
builder.Services.AddAuthorization();

// 添加日志服务
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});

// 添加CORS（允许前端访问）
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 使用CORS
app.UseCors("AllowAll");

// WebSocket配置
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2)
});

// 使用模拟器WebSocket中间件
app.UseMiddleware<SimulatorWebSocketMiddleware>();

// 使用认证和授权
app.UseAuthentication();
app.UseAuthorization();

// 映射控制器
app.MapControllers();

// 映射SignalR Hub
app.MapHub<SensorDataHub>("/sensorhub");

app.Run();
