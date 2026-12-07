using System.Threading;

namespace AsyncDelegatesDemo
{
    class PrimeEngine
    {
        public int CountPrimesUpTo(int upperLimit)
        {
            int count = 0;
            for (int n = 2; n <= upperLimit; n++)
            {
                bool isPrime = true;
                for (int d = 2; d * d <= n; d++)
                {
                    if (n % d == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime) count++;
            }

            // Simulate noticeable work so async progress is visible
            Thread.Sleep(250);
            return count;
        }
    }
}
