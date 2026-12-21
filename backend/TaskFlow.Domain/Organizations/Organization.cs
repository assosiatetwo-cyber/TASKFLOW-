namespace TaskFlow.Domain.Organizations;

public sealed class Organization
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;

    private Organization()
    {
    }

    public Organization(string name, string slug)
    {
        SetName(name);
        SetSlug(slug);
        Id = Guid.NewGuid();
    }

    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Organization name is required.", nameof(name));
        }

        if (name.Trim().Length > 200)
        {
            throw new ArgumentException("Organization name cannot exceed 200 characters.", nameof(name));
        }

        Name = name.Trim();
    }

    public void SetSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new ArgumentException("Organization slug is required.", nameof(slug));
        }

        var normalizedSlug = slug.Trim().ToLowerInvariant();

        if (normalizedSlug.Length > 100)
        {
            throw new ArgumentException("Organization slug cannot exceed 100 characters.", nameof(slug));
        }

        Slug = normalizedSlug;
    }
}
