// Clase Laptop que hereda de Computer
class Laptop extends Computer {
    // Constructor
    constructor(model, processor, brand) {
        super(model, processor);
        this.BatteryLife = 8;        // público
        this.#Weight = 1.5;          // privado
        this._HasTouchScreen = false; // protegido
        this.#IsOpen = false;        // privado
        this._Brand = brand;         // protegido
    }

    // Atributos privados
    #Weight;
    #IsOpen;

    // Métodos sin parámetros

    // 1. Sobrescribe Start()
    Start() {
        console.log(`Encendiendo laptop ${this._Brand} ${this.Model}...`);
    }

    OpenLid() {
        this.#IsOpen = true;
        console.log(`${this.Model} ha sido abierta.`);
    }

    CloseLid() {
        this.#IsOpen = false;
        console.log(`${this.Model} ha sido cerrada.`);
    }

    PlugCharger() {
        console.log(`${this.Model} está cargando.`);
    }

    UseTouchScreen() {
        if (this._HasTouchScreen) {
            console.log("Usando pantalla táctil.");
        } else {
            console.log("Esta laptop no tiene pantalla táctil.");
        }
    }

    // Métodos con parámetros

    ChangeBatteryLife(hours) {
        this.BatteryLife = hours;
        console.log(`${this.Model} ahora tiene una batería de ${hours} horas.`);
    }

    SetTouchScreen(enabled) {
        this._HasTouchScreen = enabled;
        console.log(`Pantalla táctil: ${enabled ? "activada" : "desactivada"}.`);
    }

    ChangeWeight(newWeight) {
        this.#Weight = newWeight;
        console.log(`${this.Model} ahora pesa ${this.#Weight} kg.`);
    }

    // Sobrescritura de ShowSpecs
    ShowSpecs() {
        super.ShowSpecs();
        console.log(`Marca: ${this._Brand} | Batería: ${this.BatteryLife}h`);
    }
}
