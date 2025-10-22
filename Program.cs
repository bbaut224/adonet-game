// Program.cs
using System;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        // Optional: change connection string before running
        // DataAccess.ConnectionString = "...";

        var game = new GameLoop();
        game.Run();
    }
}
