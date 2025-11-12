// Clase Instances (equivalente al Main en C#)
class Instances {
    static main() {
        // Creación de objetos
        const laptop = new Laptop("ZenBook", "Intel i7", "ASUS");
        const desktop = new Desktop("Predator", "AMD Ryzen 9");
        const server = new Server("Dell PowerEdge", "Xeon E5", "DataCenter Bogotá");
        const tech = new Technician("Carlos");

        // Uso de métodos
        laptop.Start();
        laptop.OpenLid();
        laptop.UpgradeRAM(8);
        laptop.ShowSpecs();

        desktop.Start();
        desktop.ChangeGPU("RTX 4080");
        desktop.ShowSpecs();

        server.Start();
        server.PerformBackup();
        server.ShowSpecs();

        tech.RepairComputer(laptop);
        tech.EvaluateComputer("El rendimiento es excelente.");

        // Polimorfismo
        let comp = laptop;
        comp.Start();
        comp = desktop;
        comp.Start();

        console.log("Fin del programa.");
    }
}

// Ejemplo de ejecución del programa
Instances.main();
