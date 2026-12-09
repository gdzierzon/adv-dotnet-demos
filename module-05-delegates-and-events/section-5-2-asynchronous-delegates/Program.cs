using System;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncDelegatesDemo
{
    delegate int PrimeCountOp(int upperLimit);

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("Module 5, Section 5-2: Asynchronous Delegates -> .NET 10 Tasks");
            Console.WriteLine("=====================================================================");

            PrimeCountOp countPrimes = new PrimeCountOp(CountPrimesUpTo);

            // Comment out any line below to demo one pattern at a time
            //BeginInvokeMethodOld(countPrimes);
            //PollingPattern(countPrimes);
            //WaitingWithTimeout(countPrimes);
            await CallbackPattern(countPrimes);
            //await ModernAsyncAwait(countPrimes);
        }

        // ----------------------------------------------------------------
        // 1. CRITICAL .NET 10 BREAKING CHANGE: BeginInvoke / EndInvoke
        // ----------------------------------------------------------------
        static void BeginInvokeMethodOld(PrimeCountOp countPrimes)
        {
            Console.WriteLine("\n--- 1. [NET 10 CRITICAL CHANGE] Legacy Delegate.BeginInvoke() ---");
            // [NET 10 NOTE]: On .NET Framework 4.x (SG p. 5-16 to 5-30), calling delegate.BeginInvoke()
            // queued the delegate onto the ThreadPool. On .NET Core / .NET 5–10, BeginInvoke() and
            // EndInvoke() STILL COMPILE with 0 warnings, but ALWAYS throw PlatformNotSupportedException
            // at runtime! Always use Task.Run(...) instead.
            try
            {
                IAsyncResult ar = countPrimes.BeginInvoke(10_000, null, null);
                int answer = countPrimes.EndInvoke(ar);
                Console.WriteLine("  Unexpected success: {0}", answer);
            }
            catch (PlatformNotSupportedException ex)
            {
                Console.WriteLine("  BeginInvoke() compiled cleanly, then threw at runtime:");
                Console.WriteLine("    {0}: {1}", ex.GetType().Name, ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // 2. Polling Pattern (Replaces SG p. 5-21 ar.IsCompleted)
        // ----------------------------------------------------------------
        static void PollingPattern(PrimeCountOp countPrimes)
        {
            Console.WriteLine("\n--- 2. Polling Completion with Task.Run + task.IsCompleted ---");
            Task<int> pollingTask = Task.Run(() => countPrimes(25_000));
            Console.Write("  Working on background thread");
            while (!pollingTask.IsCompleted)
            {
                Console.Write(".");
                Thread.Sleep(60);
            }
            Console.WriteLine(" Done! Primes <= 25,000: {0:N0}", pollingTask.Result);
        }

        // ----------------------------------------------------------------
        // 3. Waiting with Timeout (Replaces SG p. 5-25 AsyncWaitHandle.WaitOne)
        // ----------------------------------------------------------------
        static void WaitingWithTimeout(PrimeCountOp countPrimes)
        {
            Console.WriteLine("\n--- 3. Waiting with Timeout (Task.Wait) ---");
            Task<int> timedTask = Task.Run(() => countPrimes(30_000));
            if (timedTask.Wait(TimeSpan.FromSeconds(5)))
            {
                Console.WriteLine("  Completed within timeout! Primes <= 30,000: {0:N0}", timedTask.Result);
            }
            else
            {
                Console.WriteLine("  Timed out!");
            }
        }

        // ----------------------------------------------------------------
        // 4. Completion Callback Pattern (Replaces SG p. 5-29 to 5-30 AsyncCallback + EndInvoke)
        //    Models the exact .NET 10 pattern used in Lab 5.2 (DisplayInts)!
        // ----------------------------------------------------------------
        static async Task CallbackPattern(PrimeCountOp countPrimes)
        {
            Console.WriteLine("\n--- 4. Callback Replacement: Task.Run(...).ContinueWith(Callback) ---");
            Console.WriteLine("  Main thread ID: {0}", Environment.CurrentManagedThreadId);

            // Launch two asynchronous delegate operations with completion callbacks
            Task<int> job1 = Task.Run(() => countPrimes(150_000));
            Task callback1 = job1.ContinueWith(completed => CalculationIsDone(completed, "Range 2..150,000"));

            Task<int> job2 = Task.Run(() => countPrimes(40_000));
            Task callback2 = job2.ContinueWith(completed => CalculationIsDone(completed, "Range 2..40,000"));

            // Wait for both callbacks to finish before moving on (avoids blocking on Console.ReadLine)
            await Task.WhenAll(callback1, callback2);
        }

        // ----------------------------------------------------------------
        // 5. Modern .NET 10 Idiomatic Pattern: async / await + Task.Run
        // ----------------------------------------------------------------
        static async Task ModernAsyncAwait(PrimeCountOp countPrimes)
        {
            Console.WriteLine("\n--- 5. Modern .NET 10 Pattern: await Task.Run(...) & Task.WhenAll ---");
            Task<int> tA = Task.Run(() => countPrimes(20_000));
            Task<int> tB = Task.Run(() => countPrimes(50_000));

            int[] results = await Task.WhenAll(tA, tB);
            Console.WriteLine("  Awaited results -> Primes <= 20,000: {0:N0} | Primes <= 50,000: {1:N0}",
                results[0], results[1]);
        }

        // [NET 10 NOTE]: Replaces 'static void CalculationIsDone(IAsyncResult ar)' from SG p. 5-30.
        // Instead of casting to System.Runtime.Remoting.Messaging.AsyncResult (which does not exist
        // in .NET 10) and calling EndInvoke(), read completed.Result directly on the Task<int>.
        static void CalculationIsDone(Task<int> completed, string label)
        {
            Console.WriteLine("  [Callback on Thread {0}] {1} -> Result: {2:N0} primes",
                Environment.CurrentManagedThreadId, label, completed.Result);
        }


        // primer counter
        public static int CountPrimesUpTo(int upperLimit)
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
