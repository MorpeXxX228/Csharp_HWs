using System;

class GameTimer
{
    private int seconds;

    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
            return;

        seconds--;

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

class Program
{
    static void Main()
    {
        GameTimer timer = new GameTimer(3);

        timer.TimeUp += () =>
        {
            Console.WriteLine("Время вышло!");
        };

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}