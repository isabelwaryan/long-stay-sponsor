using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using TreatJar.Data;
using TreatJar.Model;

var model = PetScorer.Load(Path.Combine(AppContext.BaseDirectory, "Model", "points.json"));

// dotnet run -- check-model : does the C# version give the same answers as the Python one?
if (args.Contains("check-model"))
    return ModelCheck.Run(model, Path.Combine(AppContext.BaseDirectory, "Model", "check-pets.json"));

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, _) => "Numbers only, please.");
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Please fill this in.");
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(model);
builder.Services.AddSingleton<Suggester>();
builder.Services.AddSingleton<DemoRescues>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<SamplePages>();
builder.Services.AddSingleton<FeedbackBox>();
builder.Services.AddScoped(services => services.GetRequiredService<DemoRescues>()
    .For(services.GetRequiredService<IHttpContextAccessor>().HttpContext!));

builder.Services.AddHostedService<Forgetter>();

// Nothing here needs a big upload: photos are shrunk before they're sent
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 2_000_000);
builder.Services.Configure<IISServerOptions>(options => options.MaxRequestBodySize = 2_000_000);

// Azure takes the https request and passes it on as http, noting the visitor's address and "https" in these headers.
// Only the last entry counts: that's the one Azure adds itself.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);
builder.Services.Configure<CookieTempDataProviderOptions>(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);
builder.Services.AddHttpsRedirection(options => options.HttpsPort = 443);

// Far more than a person clicks, and enough for a room of people on one connection
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (rejected, stop) =>
    {
        rejected.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await rejected.HttpContext.Response.WriteAsync("That was a lot of clicks at once. Please wait a few minutes, then try again.", stop);
    };
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, IPAddress>(http =>
        RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress ?? IPAddress.None, _ => new()
        {
            PermitLimit = 600, Window = TimeSpan.FromMinutes(1), QueueLimit = 0
        }));
    // Sending feedback, or guessing at the key that opens it. Just looking at those pages doesn't count
    options.AddPolicy("few posts", http => HttpMethods.IsPost(http.Request.Method)
        ? RateLimitPartition.GetFixedWindowLimiter(http.Connection.RemoteIpAddress ?? IPAddress.None, _ => new()
        {
            PermitLimit = 20, Window = TimeSpan.FromMinutes(10), QueueLimit = 0
        })
        : RateLimitPartition.GetNoLimiter(IPAddress.None));
});

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseForwardedHeaders();
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
    app.Use((http, next) =>
    {
        http.Response.OnStarting(() =>
        {
            var headers = http.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            // Pages may only use the app's own scripts, styles and pictures (blob: is the photo just chosen)
            if (http.Response.ContentType?.StartsWith("text/html") == true)
                headers.ContentSecurityPolicy = "default-src 'self'; img-src 'self' blob:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
            return Task.CompletedTask;
        });
        return next();
    });
}
app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseRateLimiter();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
return 0;
