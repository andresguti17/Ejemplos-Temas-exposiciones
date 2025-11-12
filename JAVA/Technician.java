public class Technician {

    // Atributos

    // 1er atributo público llamado Name con el tipo de dato String
    public String Name;

    // 2do atributo privado llamado Experience con el tipo de dato int
    private int Experience;

    // 3er atributo protegido llamado OnDuty con el tipo de dato boolean
    protected boolean OnDuty;

    // 4to atributo privado llamado Salary con el tipo de dato double
    private double Salary;

    // 5to atributo público llamado Specialty con el tipo de dato String
    public String Specialty;


    // Constructor
    public Technician(String name) {
        this.Name = name;
        this.Experience = 3;
        this.OnDuty = true;
        this.Salary = 1800;
        this.Specialty = "Hardware";
    }

    // Métodos sin parámetros

    public void ShowInfo() {
        System.out.println(Name + ", técnico especializado en " + Specialty + " con " + Experience + " años de experiencia.");
    }

    public void StartShift() {
        System.out.println(Name + " comenzó su turno.");
    }

    public void EndShift() {
        System.out.println(Name + " finalizó su turno.");
    }

    public void TakeBreak() {
        System.out.println(Name + " está tomando un descanso.");
    }

    public void RepairComputer(Computer comp) {
        System.out.println(Name + " está reparando " + comp.Model + ".");
    }

    // Métodos con parámetros

    public void ReceiveBonus(double amount) {
        this.Salary += amount;
    }

    public void ChangeSpecialty(String newSpecialty) {
        this.Specialty = newSpecialty;
    }

    public void AddExperience(int years) {
        this.Experience += years;
    }

    public void EvaluateComputer(String feedback) {
        System.out.println("Evaluación técnica: " + feedback);
    }
}
