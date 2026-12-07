namespace CovarianceAndContravariance
{
    // Base/Derived animal hierarchy (SG p. 4-37 to 4-38)
    public class Mammal
    {
        public string Species { get; }
        public Mammal(string species) { Species = species; }
    }
}
