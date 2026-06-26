using EcommerceBackgroudDemo.Background;
using EcommerceBackgroudDemo.Jobs;
using EcommerceBackgroudDemo.Services;
using Hangfire;
using Microsoft.Data.SqlClient;
using Quartz;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//backgroundService
builder.Services.AddHostedService<StockCheckerService>();

//HangFire
builder.Services.AddHangfire(config => 
config.UseSqlServerStorage(
        "Server=.;Database=HangfireDB;Trusted_Connection=True;TrustServerCertificate=True"));
builder.Services.AddHangfireServer();
builder.Services.AddTransient<EmailService>();

//Quartz
builder.Services.AddQuartz(
q =>
{
    var jobKey = new JobKey("report");

    q.AddJob<ReportJob>(
    options =>
    options.WithIdentity(jobKey)
    );


    q.AddTrigger(
    options =>
    options
    .ForJob(jobKey)
    .WithCronSchedule(
    "0/10 * * * * ?"
    )
    );
});
builder.Services.AddQuartzHostedService();


var app = builder.Build();
app.UseHangfireDashboard();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


RecurringJob.AddOrUpdate<EmailService>(
"x",
x => x.SendOrderEmail(),
Cron.Minutely
);
app.Run();
