public class Server extends Computer {

    // Atributos

    // 1er atributo privado llamado MaxConnections con tipo de dato int
    private int MaxConnections;

    // 2do atributo protegido llamado IsOnline con tipo de dato boolean
    protected boolean IsOnline;

    // 3er atributo público llamado Location con tipo de dato String
    public String Location;

    // 4to atributo privado llamado Temperature con tipo de dato double
    private double Temperature;

    // 5to atributo protegido llamado BackupEnabled con tipo de dato boolean
    protected boolean BackupEnabled;


    // Constructor
    public Server(String model, String processor, String location) {
        super(model, processor);
        this.MaxConnections = 100;
        this.IsOnline = true;
        this.Location = location;
        this.Temperature = 30.5;
        this.BackupEnabled = true;
    }

    // Métodos sin parámetros

    @Override
    public void Start() {
        System.out.println("Servidor " + Model + " iniciado y escuchando conexiones...");
    }

    public void MonitorConnections() {
        System.out.println("Monitoreando hasta " + MaxConnections + " conexiones activas.");
    }

    public void CheckTemperature() {
        System.out.println("Temperatura actual: " + Temperature + "°C");
    }

    public void PerformBackup() {
        System.out.println("Realizando copia de seguridad...");
    }

    public void Reboot() {
        System.out.println("Servidor reiniciándose...");
    }

    // Métodos con parámetros

    public void ChangeLocation(String newLocation) {
        this.Location = newLocation;
    }

    public void SetMaxConnections(int max) {
        this.MaxConnections = max;
    }

    public void AdjustTemperature(double temp) {
        this.Temperature = temp;
    }

    public void EnableBackup(boolean enabled) {
        this.BackupEnabled = enabled;
    }

    @Override
    public void ShowSpecs() {
        super.ShowSpecs();
        System.out.println("Ubicación: " + Location + " | Conexiones máximas: " + MaxConnections + " | Backup: " + BackupEnabled);
    }
}
