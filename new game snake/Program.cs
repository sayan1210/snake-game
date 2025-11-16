using System;
using System.Windows.Forms;

namespace SnakeGame
{
    /// <summary>
    /// Entry point for the Snake Game application
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Enable visual styles for better UI appearance
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Run the main form
            Application.Run(new Form1());
        }
    }
}

