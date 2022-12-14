using _6Draw.Data;
using _6Draw.Services;
using _6Draw.Web.Server.Services;
using _6Draw.Web.Shared;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<_6DrawDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddHostedService<CounterClockService>();
builder.Services.AddHttpClient<IGridPlayedService, HttpGridPlayedService>();
builder.Services.AddHttpClient<IDrawService, HttpDrawService>();
builder.Services.AddScoped<ProcessBackgroundTaskService>();

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Using SignalR for instant communication within the Server and Client app (like push notifications...)
builder.Services.AddSignalR();
// Compress the response of an HTTP request to optimize the application
builder.Services.AddResponseCompression(options =>
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octect-stream" })
);

builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseResponseCompression();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    //app.UseSwagger();
    //app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//app.UseSwaggerUI(options =>
//{
//    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
//    options.RoutePrefix = string.Empty;
//});


app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.MapControllers();

// Adding our wanted hub to be include within the app
app.MapHub<TimerHub>("/timerHub");

app.MapFallbackToFile("index.html");

app.Run();
