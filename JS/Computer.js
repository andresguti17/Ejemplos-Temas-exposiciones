// Clase abstracta Computer
class Computer {
    // Constructor
    constructor(model, processor) {
        // Atributos
        this.Model = model;                  // público
        this._Processor = processor;         // protegido (convención con _)
        this.#Ram = 8;                       // privado (usa # en JS moderno)
        this.#Storage = 256;                 // privado
        this._OperatingSystem = "Windows 11"; // protegido (convención con _)
    }

    // Atributos privados (solo accesibles dentro de la clase)
    #Ram;
    #Storage;

    // Métodos sin parámetros

    // Método abstracto: en JS no existen como tal, pero lanzamos error si no se implementa
    Start() {
        throw new Error("El método abstracto 'Start()' debe ser implementado por una subclase.");
    }

    Restart() {
        console.log(`${this.Model} se está reiniciando...`);
    }

    Shutdown() {
        console.log(`${this.Model} se está apagando...`);
    }

    ShowSpecs() {
        console.log(
            `Modelo: ${this.Model} | Procesador: ${this._Processor} | RAM: ${this.#Ram}GB | Almacenamiento: ${this.#Storage}GB | SO: ${this._OperatingSystem}`
        );
    }

    // Métodos con parámetros

    UpgradeRAM(extraRam) {
        this.#Ram += extraRam;
        console.log(`${this.Model} ahora tiene ${this.#Ram}GB de RAM.`);
    }

    ChangeOS(newOS) {
        this._OperatingSystem = newOS;
        console.log(`${this.Model} ahora usa ${this._OperatingSystem}.`);
    }
}
