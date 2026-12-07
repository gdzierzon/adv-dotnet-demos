namespace GenericCollections
{
    public class MachineManager<T> where T : IPowerable
    {
        private readonly T _machine;

        public MachineManager(T machine)
        {
            _machine = machine;
        }

        public void Start() => _machine.On();
        public void Stop() => _machine.Off(0);
    }
}
