namespace Section7_5_BindingControlsEfCore
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new CustomerOrdersForm());
        }
    }
}
