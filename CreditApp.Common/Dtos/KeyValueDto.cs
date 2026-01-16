namespace CreditApp.Common.Dtos;


public class KeyValueDto<TKey, TValue>
{
    public TKey Key { get; set; } = default!;
    public TValue Value { get; set; } = default!;
}
