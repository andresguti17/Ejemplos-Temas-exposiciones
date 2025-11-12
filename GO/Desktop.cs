using System;

public class Desktop : Computer
{
    // Atributos

    // 1er atributo privado llamado HasRGB con el tipo de dato bool
    private bool HasRGB { get; set; }

    // 2do atributo protegido llamado GPU con el tipo de dato string
    protected string GPU { get; set; }

    // 3er atributo público llamado IsOnDesk con el tipo de dato bool
    public bool IsOnDesk { get; set; }

    // 4to atributo privado llamado CaseColor con el tipo de dato string
    private string CaseColor { get; set; }

    // 5to atributo protegido llamado WaterCooling con el tipo de dato bool
    protected bool WaterCooling { get; set; }


    // Constructor
    public Desktop(string model, string processor) : base(model, processor)
    {
        HasRGB = true;
        GPU = "RTX 4070";
        IsOnDesk = true;
        CaseColor = "Negro";
        WaterCooling = false;
    }


    // Métodos sin parámetros

    // 1er método Override llamado Start, sirve para encender el computador de escritorio
    public override void Start() => Console.WriteLine($"Encendiendo PC de escritorio {Model} con {GPU}...");

    // 2do método TurnOnRGB, sirve para encender las luces RGB
    public void TurnOnRGB() => Console.WriteLine("Luces RGB encendidas.");

    // 3er método TurnOffRGB, sirve para apagar las luces RGB
    public void TurnOffRGB() => Console.WriteLine("Luces RGB apagadas.");

    // 4to método CleanCase, sirve para indicar que se está limpiando el gabinete
    public void CleanCase() => Console.WriteLine("Limpiando el gabinete del PC.");

    // 5to método InstallDrivers, sirve para mostrar que se están instalando drivers
    public void InstallDrivers() => Console.WriteLine("Instalando drivers...");


    // Métodos con parámetros

    // 6to método ChangeGPU, sirve para cambiar la tarjeta gráfica
    public void ChangeGPU(string newGPU) => GPU = newGPU;

    // 7mo método SetWaterCooling, sirve para activar o desactivar la refrigeración líquida
    public void SetWaterCooling(bool enabled) => WaterCooling = enabled;

    // 8vo método PaintCase, sirve para cambiar el color del gabinete
    public void PaintCase(string color) => CaseColor = color;

    // 9no método Override ShowSpecs, sirve para mostrar todas las especificaciones del PC
    public override void ShowSpecs()
    {
        base.ShowSpecs();
        Console.WriteLine($"GPU: {GPU} | RGB: {HasRGB} | En escritorio: {IsOnDesk}");
    }
}
