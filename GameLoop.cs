// GameLoop.cs
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;

public class GameLoop
{
    private const int ScreenW = 800;
    private const int ScreenH = 600;

    private float playerX;
    private readonly float playerY = ScreenH - 60;
    private readonly float playerW = 60;
    private readonly float playerH = 20;
    private float playerSpeed = 400f; // pixels per second

    private List<Falling> falling = new List<Falling>();
    private Random rnd = new Random();
    private double spawnTimer = 0;
    private double spawnInterval = 0.8; // seconds
    private double elapsed = 0;
    private bool isRunning = true;
    private int score = 0;

    public void Run()
    {
        Raylib.InitWindow(ScreenW, ScreenH, "Raylib Game with DB - Avoider");
        Raylib.SetTargetFPS(60);
        playerX = ScreenW / 2f - playerW / 2f;

        // main loop
        double lastTime = Raylib.GetTime();

        while (!Raylib.WindowShouldClose())
        {
            double now = Raylib.GetTime();
            double dt = now - lastTime;
            lastTime = now;

            if (isRunning)
            {
                Update((float)dt);
                Draw();
            }
            else
            {
                DrawGameOver();
                // Sleep tiny so UI is responsive, but low CPU
                Thread.Sleep(10);
            }
        }

        Raylib.CloseWindow();
    }

    private void Update(float dt)
    {
        // movement
        if (Raylib.IsKeyDown(KeyboardKey.Left)) playerX -= playerSpeed * dt;
        if (Raylib.IsKeyDown(KeyboardKey.Right)) playerX += playerSpeed * dt;
        playerX = MathF.Max(0, MathF.Min(playerX, ScreenW - playerW));

        // spawn logic
        spawnTimer += dt;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0;
            SpawnFalling();
            // gradually make it slightly harder
            spawnInterval = Math.Max(0.25, spawnInterval - 0.01f);
        }

        // update fallings
        for (int i = falling.Count - 1; i >= 0; i--)
        {
            falling[i].Y += falling[i].Speed * dt;
            if (falling[i].Y > ScreenH + 50)
            {
                falling.RemoveAt(i);
                continue;
            }
            // collision
            if (CheckCollision(playerX, playerY, playerW, playerH, falling[i].X - falling[i].Radius, falling[i].Y - falling[i].Radius, falling[i].Radius * 2, falling[i].Radius * 2))
            {
                // game over
                isRunning = false;
            }
        }

        // scoring: increase with time survived
        elapsed += dt;
        if (elapsed >= 1.0)
        {
            score += (int)elapsed * 10; // +10 per second (approx)
            elapsed = 0;
        }
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);

        // player
        Raylib.DrawRectangle((int)playerX, (int)playerY, (int)playerW, (int)playerH, Color.DarkBlue);

        // falling
        foreach (var f in falling)
        {
            Raylib.DrawCircle((int)f.X, (int)f.Y, f.Radius, Color.Maroon);
        }

        // UI
        Raylib.DrawText($"Score: {score}", 10, 10, 20, Color.DarkGray);
        Raylib.DrawText("Use ← → to move. Survive as long as possible.", 10, 35, 14, Color.Gray);
        Raylib.DrawText("Press R to restart (after game over).", 10, 55, 14, Color.Gray);

        Raylib.EndDrawing();
    }

    private void DrawGameOver()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Beige);

        Raylib.DrawText("GAME OVER", 300, 120, 40, Color.Red);
        Raylib.DrawText($"Score: {score}", 350, 180, 30, Color.DarkGray);
        Raylib.DrawText("Enter name (type and press Enter) to save score:", 160, 260, 18, Color.Black);

        // read simple text input
        string name = ReadNameInput(160, 300);

        Raylib.EndDrawing();

        if (!string.IsNullOrEmpty(name))
        {
            try
            {
                DataAccess.AddScore(name, score);
            }
            catch (Exception ex)
            {
                // на случай ошибки БД — покажем сообщение в консоли
                Console.WriteLine("DB error: " + ex.Message);
            }

            // показать топы
            ShowTopScoresOverlay();

            // ждать R для рестарта или ESC для выхода
            bool waiting = true;
            while (waiting && !Raylib.WindowShouldClose())
            {
                Raylib.BeginDrawing();
                Raylib.DrawText("Press R to restart, ESC to quit", 240, 520, 20, Color.DarkGray);
                Raylib.EndDrawing();

                if (Raylib.IsKeyPressed(KeyboardKey.R))
                {
                    Restart();
                    waiting = false;
                }
                if (Raylib.IsKeyPressed(KeyboardKey.Escape))
                {
                    Raylib.CloseWindow();
                    waiting = false;
                }
                Raylib.PollInputEvents();
            }
        }
        else
        {
            // если имя пустое, всё равно позволим рестарт
            Restart();
        }
    }

    private string ReadNameInput(int x, int y)
    {
        string current = "";
        while (!Raylib.IsKeyPressed(KeyboardKey.Enter) && !Raylib.WindowShouldClose())
        {
            // handle backspace & characters
            int key = Raylib.GetCharPressed();
            while (key != 0)
            {
                char c = (char)key;
                if (c >= 32 && c <= 126 && current.Length < 20)
                    current += c;
                key = Raylib.GetCharPressed();
            }
            if (Raylib.IsKeyPressed(KeyboardKey.Backspace) && current.Length > 0)
                current = current.Substring(0, current.Length - 1);

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Beige);
            Raylib.DrawText("GAME OVER", 300, 120, 40, Color.Red);
            Raylib.DrawText($"Score: {score}", 350, 180, 30, Color.DarkGray);
            Raylib.DrawText("Enter name (type and press Enter) to save score:", 160, 260, 18, Color.Black);
            Raylib.DrawText(current + "|", x, y, 24, Color.DarkBlue);
            Raylib.EndDrawing();

            Raylib.PollInputEvents();
        }

        return current.Trim();
    }

    private void ShowTopScoresOverlay()
    {
        List<Score> top = new List<Score>();
        try
        {
            top = DataAccess.GetTopScores(10);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching top scores: " + ex.Message);
        }

        // отрисовать список
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.LightGray);
        Raylib.DrawText("Top Scores", 320, 40, 30, Color.DarkBlue);

        int y = 100;
        int i = 1;
        foreach (var s in top)
        {
            Raylib.DrawText($"{i}. {s.PlayerName} — {s.Value} ({s.PlayedAt:yyyy-MM-dd})", 180, y, 22, Color.DarkGray);
            y += 30;
            i++;
        }
        Raylib.EndDrawing();

        // пауза 2 секунды
        Raylib.WaitTime(2000);
    }

    private void Restart()
    {
        falling.Clear();
        spawnInterval = 0.8;
        score = 0;
        elapsed = 0;
        spawnTimer = 0;
        isRunning = true;
    }

    private void SpawnFalling()
    {
        float x = (float)rnd.NextDouble() * (ScreenW - 30) + 15;
        float speed = (float)(120 + rnd.NextDouble() * 220);
        float radius = (float)(10 + rnd.NextDouble() * 18);
        falling.Add(new Falling { X = x, Y = -radius - 10, Speed = speed, Radius = radius });
    }

    private bool CheckCollision(float rx, float ry, float rw, float rh, float bx, float by, float bw, float bh)
    {
        // AABB collision for simplicity
        return !(bx > rx + rw || bx + bw < rx || by > ry + rh || by + bh < ry);
    }

    private class Falling
    {
        public float X;
        public float Y;
        public float Speed;
        public float Radius;
    }
}
