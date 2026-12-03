using System;

class Computer
{
    public string Cpu { get; set; } = "";
    public int Ram { get; set; }
    public string Gpu { get; set; } = "";
    public void Show()
    {
        Console.WriteLine($"{Cpu}, {Ram} ГБ, {Gpu}");
    }
}

class ComputerBuilder
{
    private Computer computer = new Computer();
    public void SetCpu(string cpu) { computer.Cpu = cpu; }
    public void SetRam(int ram) { computer.Ram = ram; }
    public void SetGpu(string gpu) { computer.Gpu = gpu; }
    public Computer Build()
    {
        Computer result = computer;
        computer = new Computer();
        return result;
    }
}

class Program
{
    static void Main()
    {
        ComputerBuilder builder = new ComputerBuilder();
        builder.SetCpu("Intel Core i3");
        builder.SetRam(8);
        builder.SetGpu("Вбудована графiка");
        Computer office = builder.Build();
        builder.SetCpu("AMD Ryzen 7");
        builder.SetRam(32);
        builder.SetGpu("GeForce RTX 4060");
        Computer gaming = builder.Build();
        Console.Write("Офiсний ПК: ");
        office.Show();
        Console.Write("iгровий ПК: ");
        gaming.Show();
    }
}
