namespace DataPatrol.API.Features.NumberServices
{
    //public class Dto
    //{

    //}


    /// <summary>Payload wrapper to match the exact response shape.</summary>
    public sealed record ApiResponse<T>(T Data);

    /// <summary>Data object with the random number.</summary>
    public sealed record NumberDto(int Number);
}
