using System.Reflection;

namespace ShiftTally.Tests;

public class ProjectStructureTests
{
    // Quy tắc nghiệp vụ phải độc lập: Core không được phụ thuộc database hay web.
    [Fact]
    public void Core_does_not_depend_on_Data_or_Web()
    {
        var references = Assembly.Load("ShiftTally.Core")
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToList();

        Assert.DoesNotContain("ShiftTally.Data", references);
        Assert.DoesNotContain("ShiftTally.Web", references);
    }
}
