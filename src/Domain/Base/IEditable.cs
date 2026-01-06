namespace PSM.Services.Currency.Domain.Base;

public interface IEditable
{
    string? ModifiedBy { get; set; }

    DateTime? LastModifiedOn { get; set; }
}