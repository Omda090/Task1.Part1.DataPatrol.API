namespace DataPatrol.API.Features.NumberServices
{
    public interface IRandomNumberProvider
    {
        /// <summary>
        /// Inclusive range: [minInclusive, maxInclusive]
        /// </summary>
        int Next(int minInclusive, int maxInclusive);
    }
}
