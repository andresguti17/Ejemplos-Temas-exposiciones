class Technician {
    // Constructor
    constructor(name) {
        this.Name = name;          // público
        this.#Experience = 3;      // privado
        this._OnDuty = true;       // protegido
        this.#Salary = 1800;       // privado
        this.Specialty = "Hardware"; // público
    }

    // Atributos privados
    #Experience;
    #Salary;

    // Métodos sin parámetros

    ShowInfo() {
        console.log(`${this.Name}, técnico especializado en ${this.Specialty} con ${this.#Experience} años de experiencia.`);
    }

    StartShift() {
        console.log(`${this.Name} comenzó su turno.`);
    }

    EndShift() {
        console.log(`${this.Name} finalizó su turno.`);
    }

    TakeBreak() {
        console.log(`${this.Name} está tomando un descanso.`);
    }

    RepairComputer(comp) {
        console.log(`${this.Name} está reparando ${comp.Model}.`);
    }

    // Métodos con parámetros

    ReceiveBonus(amount) {
        this.#Salary += amount;
    }

    ChangeSpecialty(newSpecialty) {
        this.Specialty = newSpecialty;
    }

    AddExperience(years) {
        this.#Experience += years;
    }

    EvaluateComputer(feedback) {
        console.log(`Evaluación técnica: ${feedback}`);
    }
}