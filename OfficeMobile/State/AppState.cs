using System;
using System.Collections.Generic;
using System.Linq;

namespace OfficeMobile.State;

public sealed class AppState
{
    public const string StatusNew = "new";
    public const string StatusProposed = "proposed";
    public const string StatusPlanned = "planned";

    private readonly List<InboxItem> _inboxItems = new();
    private readonly List<PlanItem> _planItems = new();
    private readonly List<Proposal> _proposals = new();

    public IReadOnlyList<InboxItem> InboxItems => _inboxItems;
    public IReadOnlyList<PlanItem> PlanItems => _planItems;
    public IReadOnlyList<string> Categories { get; } = new[]
    {
        "Lectures",
        "Homework",
        "Consultations",
        "Admin",
        "Personal",
        "Deadlines"
    };

    public AppState()
    {
        Seed();
    }

    public InboxItem AddInboxItem(string rawText, InboxSourceType sourceType, string? transcriptText)
    {
        var item = new InboxItem(
            Guid.NewGuid(),
            rawText,
            sourceType,
            transcriptText,
            StatusNew,
            DateTime.UtcNow);
        _inboxItems.Insert(0, item);
        return item;
    }

    public InboxItem? GetInboxItem(Guid id)
    {
        return _inboxItems.FirstOrDefault(item => item.Id == id);
    }

    public Proposal? GetProposal(Guid proposalId)
    {
        return _proposals.FirstOrDefault(p => p.Id == proposalId);
    }

    public Proposal GetOrCreateProposal(Guid inboxItemId)
    {
        var existing = _proposals.FirstOrDefault(p => p.InboxItemId == inboxItemId);
        if (existing is not null)
        {
            return existing;
        }

        var item = GetInboxItem(inboxItemId);
        var proposal = Proposal.CreateSample(inboxItemId, item?.RawText ?? "New item");
        _proposals.Add(proposal);

        if (item is not null)
        {
            item.Status = StatusProposed;
        }

        return proposal;
    }

    public void ConfirmProposal(Guid proposalId)
    {
        var proposal = GetProposal(proposalId);
        if (proposal is null)
        {
            return;
        }

        _planItems.RemoveAll(item => item.InboxItemId == proposal.InboxItemId);

        var order = _planItems.Count;
        foreach (var step in proposal.Steps)
        {
            _planItems.Add(new PlanItem(
                Guid.NewGuid(),
                proposal.InboxItemId,
                step.Title,
                step.Note,
                step.Deadline,
                "todo",
                order++));
        }

        var inboxItem = GetInboxItem(proposal.InboxItemId);
        if (inboxItem is not null)
        {
            inboxItem.Status = StatusPlanned;
        }
    }

    public void RejectProposal(Guid proposalId)
    {
        var proposal = GetProposal(proposalId);
        if (proposal is null)
        {
            return;
        }

        var inboxItem = GetInboxItem(proposal.InboxItemId);
        if (inboxItem is not null)
        {
            inboxItem.Status = StatusNew;
        }
    }

    public void SplitProposal(Guid proposalId, IEnumerable<string> items)
    {
        var proposal = GetProposal(proposalId);
        if (proposal is null)
        {
            return;
        }

        foreach (var text in items.Where(text => !string.IsNullOrWhiteSpace(text)))
        {
            AddInboxItem(text.Trim(), InboxSourceType.Text, null);
        }
    }

    private void Seed()
    {
        var first = AddInboxItem("Prepare lecture for Monday", InboxSourceType.Text, null);
        var second = AddInboxItem("Homework submission due", InboxSourceType.Text, null);
        second.Status = StatusProposed;

        var proposal = Proposal.CreateSample(second.Id, second.RawText);
        _proposals.Add(proposal);

        _planItems.Add(new PlanItem(
            Guid.NewGuid(),
            first.Id,
            "Gather materials",
            "Collect references and notes",
            "this_week",
            "todo",
            0));
        _planItems.Add(new PlanItem(
            Guid.NewGuid(),
            first.Id,
            "Update slides",
            "Refresh key examples",
            "2026-02-10",
            "doing",
            1));
    }
}

public enum InboxSourceType
{
    Text,
    Voice
}

public sealed class InboxItem
{
    public InboxItem(Guid id, string rawText, InboxSourceType sourceType, string? transcriptText, string status, DateTime createdAt)
    {
        Id = id;
        RawText = rawText;
        SourceType = sourceType;
        TranscriptText = transcriptText;
        Status = status;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string RawText { get; set; }
    public InboxSourceType SourceType { get; set; }
    public string? TranscriptText { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; }
}

public sealed class Proposal
{
    public Proposal(Guid id, Guid inboxItemId)
    {
        Id = id;
        InboxItemId = inboxItemId;
    }

    public Guid Id { get; }
    public Guid InboxItemId { get; }
    public string Category { get; set; } = "Lectures";
    public List<ProposalStep> Steps { get; } = new();
    public string EmailTemplate { get; set; } = string.Empty;
    public string ChecklistText { get; set; } = string.Empty;
    public List<string> SplitSuggestion { get; } = new();
    public Guid NextStepId { get; set; }

    public static Proposal CreateSample(Guid inboxItemId, string rawText)
    {
        var proposal = new Proposal(Guid.NewGuid(), inboxItemId);
        proposal.Steps.Add(new ProposalStep("Gather materials", "Collect references and notes", "this_week"));
        proposal.Steps.Add(new ProposalStep("Update slides", "Refresh key examples", "this_week"));
        proposal.NextStepId = proposal.Steps[0].Id;
        proposal.SplitSuggestion.Add(rawText);
        proposal.SplitSuggestion.Add("Email group about schedule change");
        return proposal;
    }
}

public sealed class ProposalStep
{
    public ProposalStep(string title, string note, string deadline)
    {
        Id = Guid.NewGuid();
        Title = title;
        Note = note;
        Deadline = deadline;
    }

    public Guid Id { get; }
    public string Title { get; }
    public string Note { get; }
    public string Deadline { get; }
}

public sealed class PlanItem
{
    public PlanItem(Guid id, Guid inboxItemId, string title, string note, string deadline, string status, int sortOrder)
    {
        Id = id;
        InboxItemId = inboxItemId;
        Title = title;
        Note = note;
        Deadline = deadline;
        Status = status;
        SortOrder = sortOrder;
    }

    public Guid Id { get; }
    public Guid InboxItemId { get; }
    public string Title { get; }
    public string Note { get; }
    public string Deadline { get; }
    public string Status { get; set; }
    public int SortOrder { get; }
}
