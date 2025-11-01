namespace BojogaA_tema04
{
    /// <summary>
    /// intrarea in aplicatie
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Functia Main
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // se creeaza fereastra
            using (Window3D window = new Window3D())
            {
                window.Run(30.0);
            }
        }
    }
}