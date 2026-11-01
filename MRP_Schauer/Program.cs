using MRP_Schauer.Presentation;

namespace MRP_Schauer
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            API api = new API("http://localhost:8080/");
            api.Start();

            
        }
    }
}
