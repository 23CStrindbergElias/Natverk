var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<Teacher> teachers = [
    new() {Name = "Micke", Subject = "Prog", Salary = 51000},
    new() {Name = "Martin", Subject = "Dig", Salary = 55000},
    new() {Name = "Natalie", Subject = "Sve", Salary = int.MaxValue},
];

app.MapGet("/", GimmeHello);
app.MapGet("/Micke/", TestTeacher);
app.MapGet("/teacher/", ListTeachers);
app.MapGet("/Teacher/{n}", GetTeacher);
app.MapPost("/teacher/", AddTeacher);

app.Run();

IResult AddTeacher(Teacher t)
{
    teachers.Add(t);
    return Results.Ok();
}


IResult GetTeacher(int n)
{
    if (n < 0 || n >= teachers.Count)
    {
        return Results.NotFound();
    }

    return Results.Ok(teachers[n]);
}



List<Teacher> ListTeachers()
{
    return teachers;
}

static Teacher TestTeacher()
{
    return new()
    {
        Name = "Micke",
        Subject = "Prog",
        Salary = 51000
    };
}



static string GimmeHello()
{
    return "HELLO TE23C";
}