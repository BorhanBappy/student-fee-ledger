using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Catalog.Domain;

// Not called "Program", because that is the name of the application's entry class.
public sealed class TrainingProgram : Entity
{
    public const int NameMaxLength = 150;
    public const int MaxCourses = 50;

    private TrainingProgram()
    {
    }

    public TrainingProgram(string name, IEnumerable<Course> courses)
    {
        Name = name;
        Courses = courses.ToList();
    }

    public string Name { get; private set; } = "";

    public List<Course> Courses { get; private set; } = [];
}
