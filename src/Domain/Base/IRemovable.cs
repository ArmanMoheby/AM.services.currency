namespace PSM.Services.Currency.Domain.Base;

public interface IRemovable
{
    bool IsRemoved { get; set; }

    string? RemovedBy { get; set; }

    DateTime? RemovedOn { get; set; }
}