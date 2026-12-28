using TreatJar.Data;
using TreatJar.Model;

var model = PetScorer.Load(Path.Combine(AppContext.BaseDirectory, "Model", "points.json"));

// dotnet run -- check-model : does the C# version give the same answers as the Python one?
if (args.Contains("check-model"))
    return ModelCheck.Run(model, Path.Combine(AppContext.BaseDirectory, "Model", "check-pets.json"));

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages().AddMvcOptions(options =>
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, _) => "Numbers only, please."));
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(model);
builder.Services.AddSingleton<Suggester>();
builder.Services.AddSingleton<DemoRescues>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<SamplePages>();
builder.Services.AddScoped(services => services.GetRequiredService<DemoRescues>()
    .For(services.GetRequiredService<IHttpContextAccessor>().HttpContext!));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
return 0;
