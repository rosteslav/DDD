namespace Demo.Domain.Enities;

public sealed record Item(string Name)
{
    public int Id { get; set; }
}