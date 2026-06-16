using CarExaminationProject_Repositories.Migrations;
using CarExaminationProject_Repositories.Repositories.Appointments;
using CarExaminationProject_Repositories.Repositories.Cars;
using CarExaminationProject_Repositories.Repositories.Cities;
using CarExaminationProject_Repositories.Repositories.InspectionCenters;
using CarExaminationProject_Repositories.Repositories.InspectionRecords;
using CarExaminationProject_Repositories.Repositories.Provinces;
using CarExaminationProject_Repositories.Repositories.Schedules;
using CarExaminationProject_Service.Services.Appointments;
using CarExaminationProject_Service.Services.Cities;
using CarExaminationProject_Service.Services.InspectionCenters;
using CarExaminationProject_Service.Services.Provinces;
using CarExaminationProject_Service.Services.Schedules;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IProvinceRepository, ProvinceRepository>();
builder.Services.AddScoped<IInspectionCenterRepository, InspectionCenterRepository>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
builder.Services.AddScoped<IInspectionRecordRepository, InspectionRecordRepository>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();

builder.Services.AddScoped<IInspectionCenterService, InspectionCenterService>();
builder.Services.AddScoped<IProvinceService, ProvinceService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
