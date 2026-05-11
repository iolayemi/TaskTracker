using Bogus;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.UnitTests.TestFixtures;

public static class TaskItemFaker
{
    public static Faker<TaskCreationData> CreationData(int? seed = 1234) =>
        new Faker<TaskCreationData>()
            .UseSeed(seed ?? 1234)
            .RuleFor(x => x.Title, f => f.Lorem.Sentence(wordCount: 4).TrimEnd('.'))
            .RuleFor(x => x.Description, f => f.Lorem.Paragraph())
            .RuleFor(x => x.DueDate, f => f.Date.FutureOffset());

    public static TaskItem ValidTask(string? title = null)
    {
        var data = CreationData().Generate();
        var result = TaskItem.Create(title ?? data.Title, data.Description, data.DueDate);
        return result.Value;
    }
}

public sealed record TaskCreationData
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset? DueDate { get; set; }
}
