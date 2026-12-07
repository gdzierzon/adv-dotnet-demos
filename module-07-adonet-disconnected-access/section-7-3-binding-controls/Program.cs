namespace Section7_3_BindingControls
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
