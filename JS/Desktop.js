// Clase Desktop que hereda de Computer
class Desktop extends Computer {
    // Constructor
    constructor(model, processor) {
        super(model, processor);
        this.#HasRGB = true;            // privado
        this._GPU = "RTX 4070";         // protegido
        this.IsOnDesk = true;           // público
        this.#CaseColor = "Negro";      // privado
        this._WaterCooling = false;     // protegido
    }

    // Atributos privados
    #HasRGB;
    #CaseColor;

    // Métodos sin parámetros

    // Método sobrescrito Start
    Start() {
        console.log(`Encendiendo PC de escritorio ${this.Model} con ${this._GPU}...`);
    }

    TurnOnRGB() {
        console.log("Luces RGB encendidas.");
    }

    TurnOffRGB() {
        console.log("Luces RGB apagadas.");
    }

    CleanCase() {
        console.log("Limpiando el gabinete del PC.");
    }

    InstallDrivers() {
        console.log("Instalando drivers...");
    }

    // Métodos con parámetros

    ChangeGPU(newGPU) {
        this._GPU = newGPU;
    }

    SetWaterCooling(enabled) {
        this._WaterCooling = enabled;
    }

    PaintCase(color) {
        this.#CaseColor = color;
    }

    // Sobrescritura de ShowSpecs
    ShowSpecs() {
        super.ShowSpecs();
        console.log(`GPU: ${this._GPU} | RGB: ${this.#HasRGB} | En escritorio: ${this.IsOnDesk}`);
    }
}
