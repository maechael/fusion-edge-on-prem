using BlazorDesktop.Hosting;
using BlazorDesktopApp.Components;
using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Components.Web;
using System.Net.Http;
using System.Drawing;

var builder = BlazorDesktopHostBuilder.CreateDefault(args);

// 🧩 Root Components
builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 🧰 Dev Tools
if (builder.HostEnvironment.IsDevelopment())
{
    builder.UseDeveloperTools();
}

// 🌐 API Connection
builder.Services.AddSingleton(new HttpClient
{
    BaseAddress = new Uri("https://localhost:5001/")
});
builder.Services.AddScoped<UserSessionService>();

// 🟢 Start backend API server
await WebApiHost.StartAsync();

// 🪟 Build and configure the desktop app
var app = builder.Build();

// ✅ Configure the WebView
app.Configuration["window:title"] = "Fusion Edge";
app.Configuration["window:width"] = "1000";
app.Configuration["window:height"] = "600";
app.Configuration["window:resizable"] = "false";
app.Configuration["window:backgroundColor"] = "#0f172a"; // dark blue-gray
app.Configuration["window:centerOnScreen"] = "true";

// 🚀 Run app
await app.RunAsync();
