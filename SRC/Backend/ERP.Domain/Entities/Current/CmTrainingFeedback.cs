using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmTrainingFeedback
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly TrainingDate { get; set; }

    public int SatisfiedRatingPoint { get; set; }

    public int RelevantHelpfullRatingPoint { get; set; }

    public string KeyTakeawaysFromThisEvent { get; set; } = null!;

    public int Content { get; set; }

    public int Communication { get; set; }

    public int Information { get; set; }

    public int Knowledge { get; set; }

    public int OverallExperience { get; set; }

    public string RemarkSuggestion { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? Branch { get; set; }
}
