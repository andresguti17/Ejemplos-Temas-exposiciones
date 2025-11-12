using System;

public abstract class Computer
{
    // Atributos

    // 1er atributo público llamado Model con el tipo de dato string
    public string Model { get; set; }

    // 2do atributo protegido llamado Processor con el tipo de dato string
    protected string Processor { get; set; }

    // 3er atributo privado llamado Ram con el tipo de dato int
    private int Ram { get; set; }

    // 4to atributo privado llamado Storage con el tipo de dato int
    private int Storage { get; set; }

    // 5to atributo protegido llamado OperatingSystem con el tipo de dato string
    protected string OperatingSystem { get; set; }


    // Constructor
    public Computer(string model, string processor)
    {
        Model = model;
        Processor = processor;
        Ram = 8;
        Storage = 256;
        OperatingSystem = "Windows 11";
    }

    // Métodos sin parámetros

    // 1er método abstracto Start, sirve para indicar cómo se enciende el equipo
    public abstract void Start();

    // 2do método Restart, sirve para mostrar que el computador se está reiniciando
    public void Restart() => Console.WriteLine($"{Model} se está reiniciando...");

    // 3er método Shutdown, sirve para indicar que el computador se apaga
    public void Shutdown() => Console.WriteLine($"{Model} se está apagando...");

    // 4to método ShowSpecs, sirve para mostrar las especificaciones básicas del equipo
    public virtual void ShowSpecs()
    {
        Console.WriteLine($"Modelo: {Model} | Procesador: {Processor} | RAM: {Ram}GB | Almacenamiento: {Storage}GB | SO: {OperatingSystem}");
    }


    // Métodos con parámetros

    // 5to método UpgradeRAM, sirve para aumentar la cantidad de memoria RAM
    public void UpgradeRAM(int extraRam)
    {
        Ram += extraRam;
        Console.WriteLine($"{Model} ahora tiene {Ram}GB de RAM.");
    }

    // 6to método ChangeOS, sirve para cambiar el sistema operativo
    public void ChangeOS(string newOS)
    {
        OperatingSystem = newOS;
        Console.WriteLine($"{Model} ahora usa {OperatingSystem}.");
    }
}