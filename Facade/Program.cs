using System;

class Projector
{
    public void On() { Console.WriteLine("Проєктор увiмкнено"); }
    public void Off() { Console.WriteLine("Проєктор вимкнено"); }
}

class SoundSystem
{
    public void On() { Console.WriteLine("Звук увiмкнено"); }
    public void Off() { Console.WriteLine("Звук вимкнено"); }
}

class Player
{
    public void Play(string movie)
    {
        Console.WriteLine("Фiльм: " + movie);
    }
    public void Stop() { Console.WriteLine("Фiльм зупинено"); }
}

class HomeCinema
{
    private Projector projector = new Projector();
    private SoundSystem sound = new SoundSystem();
    private Player player = new Player();
    public void WatchMovie(string movie)
    {
        projector.On();
        sound.On();
        player.Play(movie);
    }
    public void EndMovie()
    {
        player.Stop();
        sound.Off();
        projector.Off();
    }
}

class Program
{
    static void Main()
    {
        HomeCinema cinema = new HomeCinema();
        cinema.WatchMovie("Iнтерстеллар");
        cinema.EndMovie();
    }
}
