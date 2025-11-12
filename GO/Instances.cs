using System;

public class Instances
{
    public static void Main()
    {
        // Creación de objetos
        Laptop laptop = new Laptop("ZenBook", "Intel i7", "ASUS");
        Desktop desktop = new Desktop("Predator", "AMD Ryzen 9");
        Server server = new Server("Dell PowerEdge", "Xeon E5", "DataCenter Bogotá");
        Technician tech = new Technician("Carlos");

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
        Computer comp = laptop;
        comp.Start();
        comp = desktop;
        comp.Start();

        Console.WriteLine("Fin del programa.");
    }
}
