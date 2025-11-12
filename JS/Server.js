// Clase Server que hereda de Computer
class Server extends Computer {
    // Constructor
    constructor(model, processor, location) {
        super(model, processor);
        this.#MaxConnections = 100;    // privado
        this._IsOnline = true;         // protegido
        this.Location = location;      // público
        this.#Temperature = 30.5;      // privado
        this._BackupEnabled = true;    // protegido
    }

    // Atributos privados
    #MaxConnections;
    #Temperature;

    // Métodos sin parámetros

    // 1. Sobrescribe Start()
    Start() {
        console.log(`Servidor ${this.Model} iniciado y escuchando conexiones...`);
    }

    MonitorConnections() {
        console.log(`Monitoreando hasta ${this.#MaxConnections} conexiones activas.`);
    }

    CheckTemperature() {
        console.log(`Temperatura actual: ${this.#Temperature}°C`);
    }

    PerformBackup() {
        console.log("Realizando copia de seguridad...");
    }

    Reboot() {
        console.log("Servidor reiniciándose...");
    }

    // Métodos con parámetros

    ChangeLocation(newLocation) {
        this.Location = newLocation;
    }

    SetMaxConnections(max) {
        this.#MaxConnections = max;
    }

    AdjustTemperature(temp) {
        this.#Temperature = temp;
    }

    EnableBackup(enabled) {
        this._BackupEnabled = enabled;
    }

    // Sobrescritura de ShowSpecs
    ShowSpecs() {
        super.ShowSpecs();
        console.log(`Ubicación: ${this.Location} | Conexiones máximas: ${this.#MaxConnections} | Backup: ${this._BackupEnabled}`);
    }
}