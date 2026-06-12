using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies; // sometimes helps resolution

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

// Register controller support (MVC pipeline for API controllers)
builder.Services.AddControllers();


// AUTHENTICATION SETUP (WHO ARE YOU?)

// "Basic" is the default authentication scheme name
//  attach a custom handler (BasicAuthHandler) that defines how users are authenticated
builder.Services
    .AddAuthentication("Basic")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthHandler>("Basic", _ => { });


builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();




// AUTHORIZATION SETUP (ARE YOU ALLOWED?)

// Enables [Authorize] / RequireAuthorization() checks in the pipeline
builder.Services.AddAuthorization();

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();
// APPLICATION PIPELINE (ORDER MATTERS)
var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler("/error");
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Minimal API endpoint protected by authorization
app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();
    return Results.Ok("processed");
});
//
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
// Placeholder response    
courseCode = "CS-101",
studentId = "S-001",
letterGrade = "A"
}))
.RequireAuthorization(); // Forces authentication before execution

app.MapControllers();
app.Run();