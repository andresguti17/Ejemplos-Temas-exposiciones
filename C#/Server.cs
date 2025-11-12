using System;

public class Server : Computer
{
    // Atributos

    // 1er atributo privado llamado MaxConnections con el tipo de dato int
    private int MaxConnections { get; set; }

    // 2do atributo protegido llamado IsOnline con el tipo de dato bool
    protected bool IsOnline { get; set; }

    // 3er atributo público llamado Location con el tipo de dato string
    public string Location { get; set; }

    // 4to atributo privado llamado Temperature con el tipo de dato double
    private double Temperature { get; set; }

    // 5to atributo protegido llamado BackupEnabled con el tipo de dato bool
    protected bool BackupEnabled { get; set; }


    // Constructor
    public Server(string model, string processor, string location) : base(model, processor)
    {
        MaxConnections = 100;
        IsOnline = true;
        Location = location;
        Temperature = 30.5;
        BackupEnabled = true;
    }


    // Métodos sin parámetros

    // 1er método Override llamado Start, sirve para encender el servidor
    public override void Start() => Console.WriteLine($"Servidor {Model} iniciado y escuchando conexiones...");

    // 2do método MonitorConnections, sirve para monitorear las conexiones activas
    public void MonitorConnections() => Console.WriteLine($"Monitoreando hasta {MaxConnections} conexiones activas.");

    // 3er método CheckTemperature, sirve para mostrar la temperatura actual del servidor
    public void CheckTemperature() => Console.WriteLine($"Temperatura actual: {Temperature}°C");

    // 4to método PerformBackup, sirve para realizar una copia de seguridad
    public void PerformBackup() => Console.WriteLine("Realizando copia de seguridad...");

    // 5to método Reboot, sirve para reiniciar el servidor
    public void Reboot() => Console.WriteLine("Servidor reiniciándose...");


    // Métodos con parámetros

    // 6to método ChangeLocation, sirve para cambiar la ubicación del servidor
    public void ChangeLocation(string newLocation) => Location = newLocation;

    // 7mo método SetMaxConnections, sirve para definir la cantidad máxima de conexiones
    public void SetMaxConnections(int max) => MaxConnections = max;

    // 8vo método AdjustTemperature, sirve para ajustar la temperatura del servidor
    public void AdjustTemperature(double temp) => Temperature = temp;

    // 9no método EnableBackup, sirve para activar o desactivar el respaldo automático
    public void EnableBackup(bool enabled) => BackupEnabled = enabled;

    // 10mo método Override ShowSpecs, sirve para mostrar todas las especificaciones del servidor
    public override void ShowSpecs()
    {
        base.ShowSpecs();
        Console.WriteLine($"Ubicación: {Location} | Conexiones máximas: {MaxConnections} | Backup: {BackupEnabled}");
    }
}
