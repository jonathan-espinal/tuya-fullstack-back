namespace CreditApp.Common.Dtos;


[Serializable]
public class GenericResponse<T>
{
    public T Data { get; set; } = default!;
}
