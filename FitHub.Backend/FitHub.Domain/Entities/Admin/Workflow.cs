using FitHub.Domain.Common;

namespace FitHub.Domain.Entities.Admin;

/// <summary>
/// An automated business process an admin can configure and activate.
/// A workflow may optionally be linked to a background system process
/// (<see cref="TriggerKey"/>) that performs the actual work.
/// </summary>
public sealed class Workflow : BaseEntity
{
    /// <summary>Stable, unique slug used by the UI and by trigger requests.</summary>
    public string Key { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    /// <summary>Short line describing when the workflow runs.</summary>
    public string Subtitle { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Material icon name shown on the card.</summary>
    public string Icon { get; set; } = "schema";

    /// <summary>Whether the workflow is currently active or paused.</summary>
    public bool IsActive { get; set; }

    /// <summary>Key of the system process this workflow runs, or null for a draft.</summary>
    public string? TriggerKey { get; set; }
}
