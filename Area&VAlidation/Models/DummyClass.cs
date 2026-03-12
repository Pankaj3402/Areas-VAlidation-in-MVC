namespace Area_VAlidation.Models
{
    public interface IDummyClass
    {
        int NumberOfInstances { get; }
    }

    // Created to understand DI pattern in ASP.NET Core project
    public class DummyClass : IDummyClass
    {
        private static int _counter = 0;

        public DummyClass()
        {
            _counter++;
        }

        public int NumberOfInstances
        {
            get { return _counter; }
        }
    }
}