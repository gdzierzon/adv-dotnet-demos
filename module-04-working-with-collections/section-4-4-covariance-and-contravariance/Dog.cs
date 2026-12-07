namespace CovarianceAndContravariance
{
    public class Dog : Mammal
    {
        public string Breed { get; }
        public Dog(string breed) : base("Canine") { Breed = breed; }
    }
}
