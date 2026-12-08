using System;
using System.Dynamic;
using Microsoft.CSharp.RuntimeBinder;

namespace TypesFundamentals
{
    class Program
    {
        static void Main(string[] args)
        {
            VarDemo();
            //int[] numbers = new int[3] { 1, 2, 3 };
            //Console.WriteLine(numbers.Length);
            //Resize(ref numbers);
            //numbers[3] = 4;

            //Console.WriteLine(numbers.Length);

            //Console.Write("Enter a number:");
            //var intput = Console.ReadLine();

            //bool success = Double.TryParse(intput, out double number);

            //if (success)
            //{
            //    Console.WriteLine("You entered: {0}", number);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input.");
            //}

            //Console.WriteLine("============================================================");
            //Console.WriteLine("Module 1, Section 1-1: .NET Type Fundamentals (.NET 10)");
            //Console.WriteLine("============================================================");

            //DemoValueAndReferenceTypes();
            //DemoPassingParameters();
            //DemoConversionsAndCasting();
            //DemoBoxingAndUnboxing();
            //DemoNullableValueTypes();
            //DemoNullableReferenceTypesNet10();
            //DemoImplicitTyping();
            //DemoDynamicTypes();

            //Console.WriteLine("\nAll Section 1-1 demos completed.");
        }

        public static void VarDemo()
        {
            var age = 15;
           // age = "fifteen"; // Compile-time error: cannot convert string to int";

           dynamic person = new ExpandoObject();
           person.Name = "John";
           person.Age = 30;
           person.Name = 50;

           Console.WriteLine("Name: {0}, Age: {1}", person.Name, person.Age);

        }

        public static void Resize(ref int[] nums)
        {
            int[] newNums = new int[nums.Length * 2];
            Array.Copy(nums, newNums, nums.Length);
            nums = newNums;
        }




        // --------------------------------------------------------------------
        // 1. CTS & Value Types vs. Reference Types (SG p. 1-4 to 1-6)
        // --------------------------------------------------------------------
        static void DemoValueAndReferenceTypes()
        {
            Console.WriteLine("\n--- 1. Value Types vs. Reference Types ---");

            // Value types: stored inline (typically on stack for locals)
            int year = 1976; // C# alias for System.Int32
            DateTime today = DateTime.Now;
            int yearCopy = year;
            yearCopy = 2026; // Does NOT affect 'year'

            Console.WriteLine("Value types: year = {0}, yearCopy = {1}, today = {2:d}", year, yearCopy, today);
            Console.WriteLine("CTS full type name for int: {0}", typeof(int).FullName);

            // Reference types: allocated on the managed heap
            int[] nums = new int[5] { 10, 20, 30, 40, 50 };
            CustomerAccount acct1 = new CustomerAccount("Ezra", 7);
            CustomerAccount acct2 = acct1; // Copies the reference, NOT the object
            acct2.YearsActive = 8;

            Console.WriteLine("Reference types: nums.Length = {0}", nums.Length);
            Console.WriteLine("acct1 = {0} | acct2 = {1} (both point to same heap object)", acct1, acct2);
        }

        // --------------------------------------------------------------------
        // 2. Passing Value & Reference Types (by value, ref, out) (SG p. 1-7 to 1-11)
        // --------------------------------------------------------------------
        static void IncrementByValue(int n)
        {
            n += 1; // Modifies local copy only
        }

        static void IncrementByRef(ref int n)
        {
            n += 1; // Modifies caller's variable directly
        }

        static void InitializeOutValue(out int n)
        {
            n = 12; // Compiler guarantees assignment before method returns
        }

        static void MutateAndReassignArray(int[] n)
        {
            n[0] = 21;                       // Caller's array element DOES change
            n = new int[] { 76, 79, 80, 95 }; // Caller's variable does NOT change
        }

        static void ReassignArrayByRef(ref int[] n)
        {
            n = new int[] { 76, 79, 80, 95 }; // Caller's variable DOES change
        }

        static void DemoPassingParameters()
        {
            Console.WriteLine("\n--- 2. Passing Parameters (by value, ref, out) ---");

            int x = 13;
            IncrementByValue(x);
            Console.WriteLine("After IncrementByValue(x):       x = {0} (unchanged)", x);

            IncrementByRef(ref x);
            Console.WriteLine("After IncrementByRef(ref x):     x = {0} (changed)", x);

            int uninitialized;
            InitializeOutValue(out uninitialized);
            Console.WriteLine("After InitializeOutValue(out):   uninitialized = {0}", uninitialized);

            int[] nums = new int[] { 5, 13, 18 };
            MutateAndReassignArray(nums);
            Console.WriteLine("After MutateAndReassignArray:    [{0}] (element 0 changed, array ref unchanged)",
                string.Join(", ", nums));

            ReassignArrayByRef(ref nums);
            Console.WriteLine("After ReassignArrayByRef(ref):   [{0}] (array ref replaced)",
                string.Join(", ", nums));
        }

        // --------------------------------------------------------------------
        // 3. Type Conversions & Casting (SG p. 1-12 to 1-14)
        // --------------------------------------------------------------------
        static void DemoConversionsAndCasting()
        {
            Console.WriteLine("\n--- 3. Type Conversions & Casting ---");

            string input = "121.34";
            float num1 = Convert.ToSingle(input);
            float num2 = Single.Parse(input);
            float num3 = float.Parse(input);
            bool isOk = float.TryParse(input, out float parsedNum);
            bool badOk = float.TryParse("not-a-number", out float failedNum);

            Console.WriteLine("Convert/Parse results: {0}, {1}, {2}", num1, num2, num3);
            Console.WriteLine("TryParse valid: {0} ({1}) | invalid: {2} ({3})", isOk, parsedNum, badOk, failedNum);

            // Numeric casting: narrowing requires explicit cast; widening is implicit
            float fVal = 121.34F;
            int iVal = (int)fVal; // Explicit narrowing cast (truncates fractional part)
            float widened = iVal; // Implicit widening conversion
            Console.WriteLine("Numeric cast: float {0} -> (int) {1} -> widened float {2}", fVal, iVal, widened);

            // Class hierarchy casting (SG p. 1-14)
            DropdownList lst = new DropdownList("ddlState", 2);
            TextInput txt = new TextInput("txtCity", "Dallas");

            UIElement elem = lst; // Implicit up-cast
            Console.WriteLine("Implicit up-cast: elem.Id = {0} (runtime type: {1})", elem.Id, elem.GetType().Name);

            // Safe downcast using 'as' (returns null instead of throwing)
            TextInput? maybeTxt = elem as TextInput;
            if (maybeTxt == null)
            {
                Console.WriteLine("'elem as TextInput' returned null (elem holds a DropdownList).");
            }

            // Explicit downcast when wrong type throws InvalidCastException
            try
            {
                TextInput forced = (TextInput)elem;
                Console.WriteLine(forced.Text);
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine("Caught expected InvalidCastException: {0}", ex.Message);
            }

            // Reassign to TextInput and downcast safely
            elem = txt;
            // [NET 10 NOTE]: Modern C# pattern matching ('is TextInput matched') combines
            // the type check and safe cast in a single expression without nullable warnings.
            if (elem is TextInput matched)
            {
                Console.WriteLine("Pattern-matched TextInput: Id = {0}, Text = \"{1}\"", matched.Id, matched.Text);
            }
        }

        // --------------------------------------------------------------------
        // 4. Value Type Boxing & Unboxing (SG p. 1-15 to 1-17)
        // --------------------------------------------------------------------
        static void PrintAsObject(object obj)
        {
            Console.WriteLine("  PrintAsObject received ({0}): {1}", obj.GetType().Name, obj.ToString());
        }

        static void DemoBoxingAndUnboxing()
        {
            Console.WriteLine("\n--- 4. Boxing and Unboxing ---");

            int n1 = 101;
            object boxed = n1;        // Boxing: allocates copy of value type on managed heap
            int n2 = (int)boxed;      // Unboxing: explicit cast copies value back to stack

            Console.WriteLine("Original: {0}, Boxed: {1}, Unboxed: {2}", n1, boxed, n2);

            int x = 13;
            PrintAsObject(x);                         // Implicit boxing occurs here
            PrintAsObject(new TextInput("t1", "Hi")); // Reference type: NO boxing occurs
        }

        // --------------------------------------------------------------------
        // 5. Nullable Value Types (SG p. 1-18 to 1-21)
        // --------------------------------------------------------------------
        static void DemoNullableValueTypes()
        {
            Console.WriteLine("\n--- 5. Nullable Value Types (Nullable<T> / T?) ---");

            Object age1 = null;
            if (age1 != null)
            {
                Console.WriteLine((int)age1);
            }
            int? age = null;
            if (age.HasValue)
            {
                Console.WriteLine(age.Value);
            }
            DateTime? shipDate = null;
            Nullable<DateTime> altShipDate = new DateTime(2026, 4, 15);

            Console.WriteLine("shipDate.HasValue    = {0}", shipDate.HasValue);
            Console.WriteLine("altShipDate.HasValue = {0} (Value = {1:d})",
                altShipDate.HasValue, altShipDate.Value);


            // Arithmetic with nullable value types propagates null (SG p. 1-20)
            decimal? octSales = 3423.54M;
            decimal? novSales = null;
            decimal? rawTotal = octSales + novSales; // null!
            Console.WriteLine("octSales + novSales (nullable arithmetic) = {0}",
                rawTotal.HasValue ? rawTotal.Value.ToString("C") : "<null>");

            // Null-coalescing operator ?? (SG p. 1-21)
            // Note: parentheses are required around each '??' because '+' has higher precedence than '??'!
            decimal totalSales = (octSales ?? 0M) + (novSales ?? 0M);
            Console.WriteLine("Total using ?? coalesce = {0:C}", totalSales);
        }

        // --------------------------------------------------------------------
        // 6. .NET 10 Nullable Reference Types (NRT) vs. Nullable Value Types
        // --------------------------------------------------------------------
        static void DemoNullableReferenceTypesNet10()
        {
            Console.WriteLine("\n--- 6. [NET 10 NOTE] Nullable Reference Types ---");

            // [NET 10 NOTE]: New .NET 10 projects enable <Nullable>enable</Nullable> by default.
            // Unlike nullable VALUE types (int? == Nullable<int>), nullable REFERENCE types (string?)
            // are compile-time static analysis annotations that help prevent NullReferenceException:
            //   - CS8600: Converting null literal or possible null value to non-nullable type
            //   - CS8602: Dereference of a possibly null reference
            //   - CS8618: Non-nullable property/field uninitialized when exiting constructor

            string nonNullableName = "HOTT Student";
            string? optionalNickname = null; // Explicitly permits null

            // Safe access using null-coalescing and null-conditional operators
            int nicknameLen = optionalNickname?.Length ?? 0;
            Console.WriteLine("nonNullableName = \"{0}\", optionalNickname length = {1}",
                nonNullableName, nicknameLen);

            // Null-forgiving operator (!) tells the compiler "I guarantee this is not null here"
            optionalNickname = "Ace";
            string confirmedNickname = optionalNickname!;
            Console.WriteLine("Confirmed nickname via '!': {0} (Length = {1})",
                confirmedNickname, confirmedNickname.Length);
        }

        // --------------------------------------------------------------------
        // 7. Implicit Typing with 'var' (SG p. 1-22 to 1-23)
        // --------------------------------------------------------------------
        static void DemoImplicitTyping()
        {
            Console.WriteLine("\n--- 7. Implicit Typing (var) ---");

            var greeting = "Hello"; // Inferred as System.String at compile time
            var count = 42;         // Inferred as System.Int32 at compile time

            // greeting = 12; // Compile-time syntax error: 'var' is strongly typed!
            Console.WriteLine("greeting is {0} (Length={1}); count is {2}",
                greeting.GetType().Name, greeting.Length, count.GetType().Name);
        }

        // --------------------------------------------------------------------
        // 8. Dynamic Data Types (SG p. 1-24 to 1-27)
        // --------------------------------------------------------------------
        static void DemoDynamicTypes()
        {
            Console.WriteLine("\n--- 8. Dynamic Data Types (dynamic) ---");

            // Runtime method resolution (SG p. 1-24)
            string s = "Hello";
            dynamic d = s;
            d = d.ToUpper();
            Console.WriteLine("Dynamic ToUpper() result: {0}", d);

            try
            {
                // Compiles without error, but fails at runtime because string has no Foo() method
                d.Foo();
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine("Caught expected RuntimeBinderException on d.Foo(): {0}", ex.Message);
            }

            // Dynamic properties via ExpandoObject (SG p. 1-25)
            // [NET 10 NOTE]: In C#, attaching arbitrary properties at runtime requires a dynamic
            // container such as System.Dynamic.ExpandoObject.
            dynamic dogInfo = new ExpandoObject();
            dogInfo.BestDog = "Rubby";
            dogInfo.BornIn = 2000;
            dogInfo.Phrase = DateTime.Now.Hour <= 12 ? "Good morning, corgis!" : "I love corgis!";
            Console.WriteLine("ExpandoObject: {0} was born in {1} — \"{2}\"",
                dogInfo.BestDog, dogInfo.BornIn, dogInfo.Phrase);

            // Duck typing: calling Pay() on unrelated types via dynamic vs. object (SG p. 1-26 to 1-27)
            Console.WriteLine("Duck typing with 'dynamic' (SG p. 1-26):");
            dynamic[] payables = new dynamic[] { new ParkingTicket(), new RestaurantBill() };
            foreach (dynamic item in payables)
            {
                item.Pay(10.00f);
            }

            Console.WriteLine("Same operation without 'dynamic' using 'object' + type checks (SG p. 1-27):");
            object[] objPayables = new object[] { new ParkingTicket(), new RestaurantBill() };
            foreach (object obj in objPayables)
            {
                if (obj is ParkingTicket ticket)
                {
                    ticket.Pay(15.00f);
                }
                else if (obj is RestaurantBill bill)
                {
                    bill.Pay(15.00f);
                }
            }
        }
    }
}
