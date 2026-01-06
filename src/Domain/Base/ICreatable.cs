namespace PSM.Services.Currency.Domain.Base;

public interface ICreatable
{
    string CreatedBy { get; set; }

    DateTime CreatedOn { get; set; }
}