public interface IRemoteControl
{
    void TurnOn();
    void TurnOff();
    void SetChannel(int channel);
}
public class TV : IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("TV is turned on.");
    }
    public void TurnOff()
    {
        Console.WriteLine("TV is turned off.");
    }
    public void SetChannel(int channel)
    {
        Console.WriteLine($"TV channel changed to {channel}.");
    }
}
public class Radio: IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("Radio is turned on.");
    }
    public void TurnOff()
    {
        Console.WriteLine("Radio is turned off.");
    }
    public void SetChannel(int channel)
    {
        Console.WriteLine($"Radio station changed to {channel}.");
    }
}
class Program
{
    static void Main()
    {
        TV tv = new TV();
        Radio radio = new Radio();
        Console.WriteLine("Using TV:");
        tv.TurnOn();
        tv.SetChannel(6);
        tv.TurnOff();
        Console.WriteLine();
        Console.WriteLine("Using Radio:");
        radio.TurnOn();
        radio.SetChannel(1053);
        radio.TurnOff();
    }
}