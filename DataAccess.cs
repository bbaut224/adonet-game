// DataAccess.cs
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

public static class DataAccess
{
    // Измени здесь строку подключения под свой сервер
    // Пример Windows auth: "Server=localhost\\SQLEXPRESS;Database=GameDemo;Trusted_Connection=True;"
    // Пример SQL auth: "Server=SERVERNAME;Database=GameDemo;User Id=sa;Password=YourPassword;"
    public static string ConnectionString = @"Server=localhost;Database=GameDemo;Trusted_Connection=True;TrustServerCertificate=True;";

    public static List<Score> GetTopScores(int top = 10)
    {
        
    }

    //Добавить новый результат
    public static void AddScore(string playerName, int score)
    {

    }

    // Получить все имена игроков (если нужно)
    public static List<Player> GetAllPlayers()
    {
        
    }

    // Доп. утилиты: очистка топов (для тестов)
    public static void ClearScores()
    {
        using var conn = new SqlConnection(ConnectionString);
        using var cmd = new SqlCommand("DELETE FROM Scores", conn);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
