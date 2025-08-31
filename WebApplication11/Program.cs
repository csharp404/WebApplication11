using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using WebApplication11.Data;
using WebApplication11.DTOs;
using WebApplication11.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(op =>
    op.UseSqlServer(builder.Configuration.GetConnectionString("DBCS")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/GetStudentWithCourse/{id:int}", (ApplicationDbContext db,int id) =>
{
    Student? stds = db.Students.FirstOrDefault(x=>x.Id==id);
    //.Include(x=>x.Course).Select(x=>new GetStudentDto
    //{
    //    Course = x.Course.Name,
    //    Name = x.Name
    //}).OrderByDescending(x=>x.Name).ToList();

    return Results.Ok(stds);
});

app.MapGet("/GetStudent", (ApplicationDbContext db) =>
    {
        List<Student> students = db.Students.ToList();
        return Results.Ok(students);
    })
.WithOpenApi();
app.MapPost("/CreateCourse", (ApplicationDbContext db, [FromBody] CourseDto model) =>
{
    Course course = new Course()
    {
        Name = model.Name
    };
    db.Courses.Add(course);
    db.SaveChanges();
    return Results.Created();
}).WithOpenApi();
//ToDo : Dto: Data Transfer Object
app.MapPost("/CreateStudent", (ApplicationDbContext db ,[FromBody]StudentDto model) =>
{
    Student std = new Student()
    {
        Name = model.Name
        ,CourseId = model.CourseId
    };
    db.Students.Add(std);
    db.SaveChanges();
    return Results.Created();
}).WithOpenApi();
app.MapDelete("/DeleteStudent/{id:int}", (ApplicationDbContext db ,int id) =>
{
    var std = db.Students.FirstOrDefault(x => x.Id == id);
    if (std is not null)
    {
        db.Students.Remove(std);
        db.SaveChanges();
        return Results.Ok("Deleted has been successfully..!");
    }
    else
    {
        return Results.NotFound("Not Found Student");
    }
   
}).WithOpenApi();

app.MapPut("/UpdateStudent/{id:int}", (ApplicationDbContext db,int id,string Name) =>
{
    var std = db.Students.FirstOrDefault(x => x.Id == id);
    std.Name = Name;
    db.SaveChanges();
    return Results.Ok();
});
app.Run();


