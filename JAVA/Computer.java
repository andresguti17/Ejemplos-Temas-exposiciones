public abstract class Computer {

    // Atributos

    // 1er atributo público llamado Model con el tipo de dato String
    public String Model;

    // 2do atributo protegido llamado Processor con el tipo de dato String
    protected String Processor;

    // 3er atributo privado llamado Ram con el tipo de dato int
    private int Ram;

    // 4to atributo privado llamado Storage con el tipo de dato int
    private int Storage;

    // 5to atributo protegido llamado OperatingSystem con el tipo de dato String
    protected String OperatingSystem;


    // Constructor
    public Computer(String model, String processor) {
        this.Model = model;
        this.Processor = processor;
        this.Ram = 8;
        this.Storage = 256;
        this.OperatingSystem = "Windows 11";
    }

    // Métodos sin parámetros

    // 1er método abstracto Start, sirve para indicar cómo se enciende el equipo
    public abstract void Start();

    // 2do método Restart, sirve para mostrar que el computador se está reiniciando
    public void Restart() {
        System.out.println(Model + " se está reiniciando...");
    }

    // 3er método Shutdown, sirve para indicar que el computador se apaga
    public void Shutdown() {
        System.out.println(Model + " se está apagando...");
    }

    // 4to método ShowSpecs, sirve para mostrar las especificaciones básicas del equipo
    public void ShowSpecs() {
        System.out.println("Modelo: " + Model +
                " | Procesador: " + Processor +
                " | RAM: " + Ram + "GB" +
                " | Almacenamiento: " + Storage + "GB" +
                " | SO: " + OperatingSystem);
    }

    // Métodos con parámetros

    // 5to método UpgradeRAM, sirve para aumentar la cantidad de memoria RAM
    public void UpgradeRAM(int extraRam) {
        this.Ram += extraRam;
        System.out.println(Model + " ahora tiene " + Ram + "GB de RAM.");
    }

    // 6to método ChangeOS, sirve para cambiar el sistema operativo
    public void ChangeOS(String newOS) {
        this.OperatingSystem = newOS;
        System.out.println(Model + " ahora usa " + OperatingSystem + ".");
    }
}
