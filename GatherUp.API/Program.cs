using GatherUp.API.Middleware;
using GatherUp.BL.Interfaces;
using GatherUp.BL.Services;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Infrastructure.Services;
using GatherUp.Infrastructure.XML;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

builder.Services.AddSingleton<IRepository<Person>>(sp => new XmlRepository<Person>(dataFolder));
builder.Services.AddSingleton<IRepository<Participant>>(sp => new XmlRepository<Participant>(dataFolder));
builder.Services.AddSingleton<IRepository<EventManager>>(sp => new XmlRepository<EventManager>(dataFolder));
builder.Services.AddSingleton<IRepository<EventHost>>(sp => new XmlRepository<EventHost>(dataFolder));
builder.Services.AddSingleton<IRepository<GatherEvent>>(sp => new XmlRepository<GatherEvent>(dataFolder));
builder.Services.AddSingleton<IRepository<Poll>>(sp => new XmlRepository<Poll>(dataFolder));
builder.Services.AddSingleton<IRepository<VendorAllocation>>(sp => new XmlRepository<VendorAllocation>(dataFolder));

builder.Services.AddScoped<IEmailService, FileEmailService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<IPollService, PollService>();
builder.Services.AddScoped<INotificationService>(sp => new NotificationService(
    sp.GetRequiredService<IRepository<GatherEvent>>(),
    sp.GetRequiredService<IRepository<Participant>>(),
    sp.GetRequiredService<IRepository<Person>>(),
    sp.GetRequiredService<IEmailService>()));
builder.Services.AddScoped<IPersonService>(sp => new PersonService(
    sp.GetRequiredService<IRepository<Person>>(),
    sp.GetRequiredService<IRepository<Participant>>(),
    sp.GetRequiredService<IRepository<GatherEvent>>()));

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
