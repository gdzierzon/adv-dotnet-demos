using System;

namespace DelegatesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 5, Section 5-1: Delegates (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Single-Cast Delegates: Static and Instance Target Methods (SG p. 5-6 to 5-7)
            Console.WriteLine("\n--- 1. Single-Cast Delegates (Static & Instance Targets) ---");
            MathOp multiplyOp = new MathOp(Calculator.Multiply); // Explicit syntax (SG)
            Console.WriteLine("  Static Multiply(6, 7)       = {0}", multiplyOp(6, 7));

            Calculator calc = new Calculator(offset: 100);
            MathOp instanceOp = calc.AddWithOffset;              // Method group conversion syntax
            Console.WriteLine("  Instance AddWithOffset(6,7) = {0}", instanceOp(6, 7));

            // 2. Multicast Delegates: +=, -=, GetInvocationList() (SG p. 5-8 to 5-10)
            Console.WriteLine("\n--- 2. Multicast Delegates (Dispatcher, SG p. 5-10) ---");
            int logLocation = 1; // 1 = File, otherwise Database
            LogInvoker? logger = (logLocation == 1)
                ? new LogInvoker(Dispatcher.LogToFile)
                : new LogInvoker(Dispatcher.LogToDatabase);

            // Add a second target method
            logger += Dispatcher.SendEmail;
            Console.WriteLine("  Invocation list count: {0}", logger.GetInvocationList().Length);
            Console.WriteLine("  Invoking logger(\"App started\"):");
            logger("App started");

            // Remove a target method
            logger -= Dispatcher.SendEmail;
            Console.WriteLine("  After removing SendEmail (count={0}), invoking logger(\"App ending\"):",
                logger?.GetInvocationList().Length ?? 0);
            logger?.Invoke("App ending");

            // Return value behavior on a multicast delegate (SG p. 5-8)
            Console.WriteLine("\n--- 2b. Multicast Delegate Return Values (Last Target Wins) ---");
            MathOp multiMath = Calculator.Multiply;
            multiMath += calc.AddWithOffset;
            int lastResult = multiMath(6, 7); // Calls Multiply (42), then AddWithOffset (113) -> returns 113
            Console.WriteLine("  Direct multicast call returned last result: {0}", lastResult);
            Console.WriteLine("  Iterating GetInvocationList() to capture every return value:");
            foreach (MathOp target in multiMath.GetInvocationList())
            {
                Console.WriteLine("    {0} -> {1}", target.Method.Name, target(6, 7));
            }

            // 3. Delegate Covariance (Return Type More Derived) (SG p. 5-12)
            Console.WriteLine("\n--- 3. Delegate Covariance (Method Returns Derived 'House' for 'Asset') ---");
            AssetFactory factory1 = GetBaseAsset;
            AssetFactory factory2 = GetHouse; // Covariance: House is more derived than Asset
            Console.WriteLine("  factory1() -> {0}", factory1().Describe());
            Console.WriteLine("  factory2() -> {0}", factory2().Describe());

            // 4. Delegate Contravariance (Parameter Type Less Derived) (SG p. 5-14)
            Console.WriteLine("\n--- 4. Delegate Contravariance (Handler Takes Base 'EventArgs') ---");
            // Handler accepts EventArgs, yet binds to delegate expecting PointerDetailArgs
            PointerActionHandler onPointerMove = HandleAnyEvent;
            onPointerMove("Canvas1", new PointerDetailArgs(120, 45));

            // 5. Modern Built-In Generic Delegates (Action / Func)
            Console.WriteLine("\n--- 5. [NET 10 NOTE] Built-In Func<...> and Action<...> Delegates ---");
            // [NET 10 NOTE]: In modern .NET, most custom delegates can be replaced by
            // Action<T...> (void return) and Func<T..., TResult> (non-void return).
            Func<int, int, int> modernMath = (x, y) => x * y;
            Action<string> modernLog = msg => Console.WriteLine("  [Action<string>] {0}", msg);
            modernLog($"Func<int,int,int>(8, 9) = {modernMath(8, 9)}");
        }

        static Asset GetBaseAsset() => new Asset();
        static House GetHouse() => new House();

        static void HandleAnyEvent(object sender, EventArgs e)
        {
            Console.WriteLine("  HandleAnyEvent(object, EventArgs) invoked by {0} with arg type {1}",
                sender, e.GetType().Name);
        }
    }
}
