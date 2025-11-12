using System;

public class Laptop : Computer
{
    // Atributos

    // 1er atributo público llamado BatteryLife con tipo de dato int
    public int BatteryLife { get; set; }

    // 2do atributo privado llamado Weight con tipo de dato double
    private double Weight { get; set; }

    // 3er atributo protegido llamado HasTouchScreen con tipo de dato bool
    protected bool HasTouchScreen { get; set; }

    // 4to atributo privado llamado IsOpen con tipo de dato bool
    private bool IsOpen { get; set; }

    // 5to atributo protegido llamado Brand con tipo de dato string
    protected string Brand { get; set; }


    // Constructor
    public Laptop(string model, string processor, string brand) : base(model, processor)
    {
        BatteryLife = 8;
        Weight = 1.5;
        HasTouchScreen = false;
        IsOpen = false;
        Brand = brand;
    }


    // Métodos sin parámetros

    // 1er método Override llamado Start, sirve para encender la laptop
    public override void Start() => Console.WriteLine($"Encendiendo laptop {Brand} {Model}...");

    // 2do método OpenLid, sirve para abrir la tapa de la laptop
    public void OpenLid() => IsOpen = true;

    // 3er método CloseLid, sirve para cerrar la tapa de la laptop
    public void CloseLid() => IsOpen = false;

    // 4to método PlugCharger, sirve para indicar que la laptop está cargando
    public void PlugCharger() => Console.WriteLine($"{Model} está cargando.");

    // 5to método UseTouchScreen, sirve para mostrar si tiene pantalla táctil o no
    public void UseTouchScreen() => Console.WriteLine(HasTouchScreen ? "Usando pantalla táctil." : "Esta laptop no tiene pantalla táctil.");


    // Métodos con parámetros

    // 6to método ChangeBatteryLife, sirve para cambiar la duración de la batería
    public void ChangeBatteryLife(int hours) => BatteryLife = hours;

    // 7mo método SetTouchScreen, sirve para activar o desactivar la pantalla táctil
    public void SetTouchScreen(bool enabled) => HasTouchScreen = enabled;

    // 8vo método ChangeWeight, sirve para modificar el peso del equipo
    public void ChangeWeight(double newWeight) => Weight = newWeight;

    // 9no método Override ShowSpecs, sirve para mostrar todas las especificaciones de la laptop
    public override void ShowSpecs()
    {
        base.ShowSpecs();
        Console.WriteLine($"Marca: {Brand} | Batería: {BatteryLife}h");
    }
}
