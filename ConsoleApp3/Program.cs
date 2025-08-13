public class Auto
{
    private string marka;
    private int speed;
    private bool sostoyanie;

    public Auto(string marka, int speed, bool sostoyanie)
    {
        this.marka = marka;
        this.speed = speed;
        this.sostoyanie = sostoyanie;
    }

    public string MarkA
    {
        get { return marka; }
        set { marka = value; }
    }

    public bool SostoyaniE
    {
        get { return sostoyanie; }
    }

    public void Boost()
    {
        if (sostoyanie == true)
        {
            Console.WriteLine("На сколько хочешь ускориться");
            int booost = int.Parse(Console.ReadLine());
            speed = speed + booost;
            Console.WriteLine($"Машина {marka} ускорилась на {booost} км/ч и теперь ее скорость - {speed} км/ч");
            if (speed > 300)
            {
                Console.WriteLine($"{marka} была нахуй разбита");
                sostoyanie = false;
            }
        }
        else if (sostoyanie == false)
        {
            Console.WriteLine($"Ты разбил свою {marka} на скорости {speed} км/ч");
        }
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Введи марку авто");
        string marka = Console.ReadLine();

        Auto auto_1 = new Auto(marka, 0, true);
        while (true)
        {
            auto_1.Boost();
            if (auto_1.SostoyaniE == false)
            {
                Console.WriteLine("you die");
                string Old = auto_1.MarkA;
                auto_1.MarkA = "Разбита";
                Console.WriteLine($" Твоя бывшая {Old} теперь - {auto_1.MarkA}");
                break;



            }
        }

    }
}

