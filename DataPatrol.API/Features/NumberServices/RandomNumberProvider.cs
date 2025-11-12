using System.Security.Cryptography;

namespace DataPatrol.API.Features.NumberServices
{
    public class RandomNumberProvider : IRandomNumberProvider
    {
        public int Next(int minInclusive, int maxInclusive)
        {
            if (maxInclusive < minInclusive)
                throw new ArgumentOutOfRangeException(nameof(maxInclusive), "max must be >= min");

            // RandomNumberGenerator.GetInt32 upper bound is exclusive,
            // so add 1 to make our upper bound inclusive.
            return RandomNumberGenerator.GetInt32(minInclusive, checked(maxInclusive + 1));
        }
    }
}
