using System;

public class Technician
{
    // Atributos

    // 1er atributo público llamado Name con el tipo de dato string
    public string Name { get; set; }

    // 2do atributo privado llamado Experience con el tipo de dato int
    private int Experience { get; set; }

    // 3er atributo protegido llamado OnDuty con el tipo de dato bool
    protected bool OnDuty { get; set; }

    // 4to atributo privado llamado Salary con el tipo de dato double
    private double Salary { get; set; }

    // 5to atributo público llamado Specialty con el tipo de dato string
    public string Specialty { get; set; }


    // Constructor
    public Technician(string name)
    {
        Name = name;
        Experience = 3;
        OnDuty = true;
        Salary = 1800;
        Specialty = "Hardware";
    }


    // Métodos sin parámetros

    // 1er método ShowInfo, sirve para mostrar la información del técnico
    public void ShowInfo() => Console.WriteLine($"{Name}, técnico especializado en {Specialty} con {Experience} años de experiencia.");

    // 2do método StartShift, sirve para indicar que el técnico comenzó su turno
    public void StartShift() => Console.WriteLine($"{Name} comenzó su turno.");

    // 3er método EndShift, sirve para indicar que el técnico terminó su turno
    public void EndShift() => Console.WriteLine($"{Name} finalizó su turno.");

    // 4to método TakeBreak, sirve para indicar que el técnico está en descanso
    public void TakeBreak() => Console.WriteLine($"{Name} está tomando un descanso.");

    // 5to método RepairComputer, sirve para mostrar que el técnico repara un equipo
    public void RepairComputer(Computer comp) => Console.WriteLine($"{Name} está reparando {comp.Model}.");


    // Métodos con parámetros

    // 6to método ReceiveBonus, sirve para aumentar el salario del técnico
    public void ReceiveBonus(double amount) => Salary += amount;

    // 7mo método ChangeSpecialty, sirve para cambiar la especialidad técnica
    public void ChangeSpecialty(string newSpecialty) => Specialty = newSpecialty;

    // 8vo método AddExperience, sirve para sumar años de experiencia
    public void AddExperience(int years) => Experience += years;

    // 9no método EvaluateComputer, sirve para dar una opinión sobre un equipo
    public void EvaluateComputer(string feedback) => Console.WriteLine($"Evaluación técnica: {feedback}");
}
