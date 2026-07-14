namespace UML_Next;

class Program
{
    static void Main(string[] args)
    {
        PC pc = new PC();
        pc.BeginWork();
        Console.WriteLine("--------------------------");
        pc.StopWork();
    }
}

class VideoCard
{
    public void PowerCard()
    {
        Console.WriteLine("Запуск відеокарти");
    }

    public void zyazokMonitor()
    {
        Console.WriteLine("Перевірка зв'язку з монітором");
    }

    public void VudidNaRam()
    {
        Console.WriteLine("Виведення даних про оперативну пам'ять.");
    }

    public void VudidNaDVD()
    {
        Console.WriteLine("Виведення інформації про пристрій для читання дисків");
    }

    public void Vuvid_Info_HDD()
    {
        Console.WriteLine("Виведення даних про вінчестер.");
    }
    public void Message()
    {
        Console.WriteLine("Виведення прощального повідомлення на монітор");
    }
    
}

class RAM
{
    public void PowerPrustriy()
    {
        Console.WriteLine("Запуск пристроїв");
    }

    public void DiagnosticRAM()
    {
        Console.WriteLine("Аналіз памяті");
    }
    public void ClearRAM()
    {
        Console.WriteLine("Очищення оперативної пам'яті");
    }
}

class HDD
{
    public void PowerOn_HDD()
    {
        Console.WriteLine("Запуск жорсткого диску");
    }

    public void DiagnosticSector()
    {
        Console.WriteLine("Перевірка завантажувального сектора");
    }
    public void StopHDD()
    {
        Console.WriteLine("Зупинка жорсткого диска");
    }
}

class DVD
{
    public void PowerOn_DVD()
    {
        Console.WriteLine("Запуск DVD-приводу");
    }

    public void DiagnosticDVD()
    {
        Console.WriteLine("Перевірка наявності диска");
    }
    public void Position_DVD()
    {
        Console.WriteLine("Повернення пристрою для читання дисків у вихідну позицію");
    }
}

class PowerSupply
{
    public void PowerOn()
    {
        Console.WriteLine("Подача живлення");
    }

    public void PowerVideokard()
    {
        Console.WriteLine("Подати живлення на відеокарту");
    }

    public void PowerRAM()
    {
        Console.WriteLine("Подати живлення на оперативну память");
    }

    public void PowerDVD()
    {
        Console.WriteLine("Подача живлення на пристрій для читання дисків");
    }

    public void PowerHDD()
    {
        Console.WriteLine("Подача живлення на жорсткий диск");
    }
    public void StopVideoCard()
    {
        Console.WriteLine("Припинення живлення відеокарти");
    }
    public void StopRAM()
    {
        Console.WriteLine("Припинення живлення оперативної пам'яті");
    }
    public void StopDVD()
    {
        Console.WriteLine("Припинення живлення пристрою для читання дисків");
    }
    public void StopPowerHDD()
    {
        Console.WriteLine("Припинення живлення жорсткого диска");
    }
    public void PowerOff()
    {
        Console.WriteLine("Вимкнення блоку живлення");
    }
}

class Sensors
{
    public void PerevirkaNapruga()
    {
        Console.WriteLine("Перевірка напруги");
    }

    public void PerevirkaPowerSupply()
    {
        Console.WriteLine("Перевірка температури в блоці живлення");
    }

    public void PerevirkaVideoCard()
    {
        Console.WriteLine("Перевірка температури відеокарти");
    }

    public void PerevirkaTempRAM()
    {
        Console.WriteLine("Перевірка температури оперативної памяті");
    }

    public void DiagnosticTemp_System()
    {
        Console.WriteLine("Перевірити температуру всіх систем");
    }
}

class PC
{
    VideoCard videoCard = new VideoCard();
    RAM ram = new RAM();
    DVD dvd = new DVD();
    HDD hdd = new HDD();
    PowerSupply powerSupply = new PowerSupply();
    Sensors sensors = new Sensors();
    
    public void BeginWork()
    {
        Console.WriteLine("=== Увімкнення комп'ютера ===");

        powerSupply.PowerOn();

        sensors.PerevirkaNapruga();
        sensors.PerevirkaPowerSupply();

        powerSupply.PowerVideokard();
        videoCard.PowerCard();
        videoCard.zyazokMonitor();

        powerSupply.PowerRAM();
        ram.PowerPrustriy();
        ram.DiagnosticRAM();

        powerSupply.PowerHDD();
        hdd.PowerOn_HDD();
        hdd.DiagnosticSector();

        powerSupply.PowerDVD();
        dvd.PowerOn_DVD();
        dvd.DiagnosticDVD();

        videoCard.VudidNaRam();
        videoCard.Vuvid_Info_HDD();
        videoCard.VudidNaDVD();

        sensors.PerevirkaVideoCard();
        sensors.PerevirkaTempRAM();
        sensors.DiagnosticTemp_System();

        Console.WriteLine("=== Комп'ютер готовий до роботи ===");
    }

    public void StopWork()
    {
        Console.WriteLine("=== Вимкнення комп'ютера ===");

        hdd.StopHDD();

        ram.ClearRAM();
        ram.DiagnosticRAM();

        videoCard.Message();

        dvd.Position_DVD();

        powerSupply.StopVideoCard();
        powerSupply.StopRAM();
        powerSupply.StopDVD();
        powerSupply.StopPowerHDD();

        sensors.PerevirkaNapruga();

        powerSupply.PowerOff();
    }
}