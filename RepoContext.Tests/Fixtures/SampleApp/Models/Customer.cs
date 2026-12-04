namespace SampleApp.Models;

/// <summary>A customer account.</summary>
public class Customer
{
    /// <summary>Gets or sets the customer id.</summary>
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Renames the customer.</summary>
    /// <param name="newName">The new name.</param>
    public void Rename(string newName)
    {
        Name = newName;
    }

    internal void Reset()
    {
    }
}
