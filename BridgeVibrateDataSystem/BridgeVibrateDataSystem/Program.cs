using BridgeVibrateDataSystem.MiddleWares;
using BridgeVibrateDataSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// 注册服务 - 使用完整命名空间避免冲突
builder.Services.AddSingleton<BridgeVibrateDataSystem.Services.ConfigurationManager>();
builder.Services.AddSingleton<WebSocketMonitorService>();
builder.Services.AddSingleton<ISensorSimulator, SensorSimulator>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

// 使用WebSocket中间件
app.UseWebSockets(); // 启用WebSocket支持
// 使用传感器WebSocket中间件
app.UseMiddleware<SensorWebSocketMiddleware>();

app.UseAuthorization();

/*app.MapControllerRoute(
    name: "sensorControl",
    pattern: "Sensor/{action=ControlPanel}/{id?}");*/

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Sensor}/{action=ControlPanel}/{id?}");

app.Run();
