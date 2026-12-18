public delegate void EventHandler();

class Lamp
{
    public event EventHandler BurnedOut;

    public int lightNumber { get; set; }
    public bool lightState { get; set; } = true;

    public Lamp(int num)
    { lightNumber = num; }

    public void LampBurnedOut()
    {
        if (!lightState) return;

        lightState = false;
        Console.WriteLine($"Лампа {lightNumber} перегорела");
        BurnedOut();
    }

    public void WhenKeyTurnedOn()
    {
        if (lightState) Console.WriteLine($"Лампа {lightNumber} загорелась");
    }
    public void WhenKeyTurnedOff()
    {
        if (lightState) Console.WriteLine($"Лампа {lightNumber} погасла");
    }
}
class Key
{
    public event EventHandler TurnedOn;
    public event EventHandler TurnedOff;

    public int keyNumber { get; set; }
    public bool keyState { get; set; }

    public Key(int num)
    { keyNumber = num; }
    public void KeyTurnedOn()
    {
        if (keyState) return;

        keyState = true;
        Console.WriteLine($"Ключ {keyNumber} замкнут");
        TurnedOn();
    }
    public void KeyTurnedOff()
    {
        if (!keyState) return;

        keyState = false;
        Console.WriteLine($"Ключ {keyNumber} разомкнут");
        TurnedOff();
    }
}
class Chain
{
    public event EventHandler PowerOn1;
    public event EventHandler PowerOff1;
    public event EventHandler PowerOn2;
    public event EventHandler PowerOff2;
    public event EventHandler PowerOn3;
    public event EventHandler PowerOff3;

    public Lamp lamp1 = new Lamp(1);
    public Lamp lamp2 = new Lamp(2);
    public Lamp lamp3 = new Lamp(3);
    public Lamp lamp4 = new Lamp(4);
    public Lamp lamp5 = new Lamp(5);
    public Key key1 = new Key(1);
    public Key key2 = new Key(2);
    public Key key3 = new Key(3);
    public Chain()
    {
        lamp1 = new Lamp(1);
        lamp2 = new Lamp(2);
        lamp3 = new Lamp(3);
        lamp4 = new Lamp(4);
        lamp5 = new Lamp(5);
        key1 = new Key(1);
        key2 = new Key(2);
        key3 = new Key(3);

        lamp1.BurnedOut += WhenLamp1BurnedOut;
        lamp2.BurnedOut += WhenLamp2BurnedOut;
        lamp3.BurnedOut += WhenLamp3BurnedOut;
        lamp4.BurnedOut += WhenLamp4BurnedOut;
        lamp5.BurnedOut += WhenLamp5BurnedOut;

        key1.TurnedOn += WhenKey1TurnedOn;
        key1.TurnedOff += WhenKey1TurnedOff;

        key2.TurnedOn += WhenKey2TurnedOn;
        key2.TurnedOff += WhenKey2TurnedOff;

        key3.TurnedOn += WhenKey3TurnedOn;
        key3.TurnedOff += WhenKey3TurnedOff;

        PowerOn1 += lamp1.WhenKeyTurnedOn;
        PowerOn1 += lamp2.WhenKeyTurnedOn;
        PowerOn1 += lamp3.WhenKeyTurnedOn;

        PowerOff1 += lamp1.WhenKeyTurnedOff;
        PowerOff1 += lamp2.WhenKeyTurnedOff;
        PowerOff1 += lamp3.WhenKeyTurnedOff;

        PowerOn2 += lamp5.WhenKeyTurnedOn;
        PowerOff2 += lamp5.WhenKeyTurnedOff;

        PowerOn3 += lamp4.WhenKeyTurnedOn;
        PowerOff3 += lamp4.WhenKeyTurnedOff;
    }

    public void WhenLamp1BurnedOut()
    {
        lamp1.lightState = false;
        if (key1.keyState && (key2.keyState && lamp5.lightState || key3.keyState && lamp4.lightState) && !lamp2.lightState && lamp3.lightState)
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }
    }
    public void WhenLamp2BurnedOut()
    {
        lamp2.lightState = false;
        if (key1.keyState && (key2.keyState && lamp5.lightState || key3.keyState && lamp4.lightState) && !lamp1.lightState && lamp3.lightState)
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }
    }

    public void WhenLamp3BurnedOut()
    {
        lamp3.lightState = false;

        if (key1.keyState && (key2.keyState && lamp5.lightState || key3.keyState && lamp4.lightState) && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }

        if (key1.keyState && key2.keyState && lamp5.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток во 2 контуре исчез");
            PowerOff2();
        }

        if (key1.keyState && key3.keyState && lamp4.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток в 3 контуре исчез");
            PowerOff3();
        }
    }

    public void WhenLamp4BurnedOut()
    {
        lamp4.lightState = false;
        if (key1.keyState && !key2.keyState && key3.keyState && lamp3.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток во 1 контуре исчез");
            PowerOff1();
        }
        if (key1.keyState && key3.keyState && lamp3.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток в 3 контуре исчез");
            PowerOff3();
        }
    }
    public void WhenLamp5BurnedOut()
    {
        lamp5.lightState = false;
        if (key1.keyState && key2.keyState && !key3.keyState && lamp3.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток во 1 контуре исчез");
            PowerOff1();
        }
        if (key1.keyState && key2.keyState && lamp3.lightState && (lamp1.lightState || lamp2.lightState))
        {
            Console.WriteLine("Ток во 2 контуре исчез");
            PowerOff2();
        }
    }

    public void WhenKey1TurnedOn()
    {
        key1.keyState = true;
        if ((key2.keyState && lamp5.lightState || key3.keyState && lamp4.lightState) && (lamp1.lightState || lamp2.lightState) && lamp3.lightState)
        {
            Console.WriteLine("Ток появился в 1 контуре");
            PowerOn1();
        }
        if (key2.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp5.lightState)
        {
            Console.WriteLine("Ток появился во 2 контуре");
            PowerOn2();
        }
        if (key3.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток появился в 3 контуре");
            PowerOn3();
        }
    }
    public void WhenKey1TurnedOff()
    {
        key1.keyState = false;
        if ((key2.keyState && lamp5.lightState || key3.keyState && lamp4.lightState) && (lamp1.lightState || lamp2.lightState) && lamp3.lightState)
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }
        if (key2.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp5.lightState)
        {
            Console.WriteLine("Ток во 2 контуре исчез");
            PowerOff2();
        }
        if (key3.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток в 3 контуре исчез");
            PowerOff3();
        }
    }

    public void WhenKey2TurnedOn()
    {
        key2.keyState = true;
        if (key1.keyState && !key3.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp5.lightState)
        {
            Console.WriteLine("Ток появился в 1 контуре");
            PowerOn1();
        }
        if (key1.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp5.lightState)
        {
            Console.WriteLine("Ток появился во 2 контуре");
            PowerOn2();
        }
    }
    public void WhenKey2TurnedOff()
    {
        key2.keyState = false;
        if (key1.keyState && !(key3.keyState && lamp4.lightState) && (lamp1.lightState || lamp2.lightState) && lamp3.lightState)
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }
        if (key1.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp5.lightState)
        {
            Console.WriteLine("Ток во 2 контуре исчез");
            PowerOff2();
        }
    }

    public void WhenKey3TurnedOn()
    {
        key3.keyState = true;
        if (key1.keyState && !key2.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток появился в 1 контуре");
            PowerOn1();
        }
        if (key1.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток появился в 3 контуре");
            PowerOn3();
        }
    }
    public void WhenKey3TurnedOff()
    {
        key3.keyState = false;
        if (key1.keyState && !key2.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток в 1 контуре исчез");
            PowerOff1();
        }
        if (key1.keyState && (lamp1.lightState || lamp2.lightState) && lamp3.lightState && lamp4.lightState)
        {
            Console.WriteLine("Ток в 3 контуре исчез");
            PowerOff3();
        }
    }
}
class Program
{
    static void Main()
    {
        Chain chain = new Chain();

        while (true)
        {
            Console.WriteLine("\n1 - Включить ключ 1");
            Console.WriteLine("2 - Выключить ключ 1");
            Console.WriteLine("3 - Включить ключ 2");
            Console.WriteLine("4 - Выключить ключ 2");
            Console.WriteLine("5 - Включить ключ 3");
            Console.WriteLine("6 - Выключить ключ 3");
            Console.WriteLine("7 - Сломать Лампу 1");
            Console.WriteLine("8 - Сломать Лампу 2");
            Console.WriteLine("9 - Сломать Лампу 3");
            Console.WriteLine("10 - Сломать Лампу 4");
            Console.WriteLine("11 - Сломать Лампу 5");
            Console.WriteLine("0 - Выход\n");

            string choice = Console.ReadLine();

            if (choice == "1")
                chain.key1.KeyTurnedOn();
            else if (choice == "2")
                chain.key1.KeyTurnedOff();
            else if (choice == "3")
                chain.key2.KeyTurnedOn();
            else if (choice == "4")
                chain.key2.KeyTurnedOff();
            else if (choice == "5")
                chain.key3.KeyTurnedOn();
            else if (choice == "6")
                chain.key3.KeyTurnedOff();

            else if (choice == "7")
                chain.lamp1.LampBurnedOut();
            else if (choice == "8")
                chain.lamp2.LampBurnedOut();
            else if (choice == "9")
                chain.lamp3.LampBurnedOut();
            else if (choice == "10")
                chain.lamp4.LampBurnedOut();
            else if (choice == "11")
                chain.lamp5.LampBurnedOut();

            else if (choice == "0")
            {
                Console.WriteLine("Программа завершена.");
                break;
            }
            else
            {
                Console.WriteLine("Неверный ввод.");
            }
        }
    }
}