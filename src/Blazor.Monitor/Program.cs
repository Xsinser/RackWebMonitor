using Blazor.Monitor.Components;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddControllers();

builder.Services.AddSwaggerGen();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpClient("MainHttpsClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7077");
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()æ

app.MapBlazorHub();
app.MapControllers();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseAntiforgery();


app.UseStaticFiles();
app.Run();