public class Laptop extends Computer {

    // Atributos

    // 1er atributo público llamado BatteryLife con tipo de dato int
    public int BatteryLife;

    // 2do atributo privado llamado Weight con tipo de dato double
    private double Weight;

    // 3er atributo protegido llamado HasTouchScreen con tipo de dato boolean
    protected boolean HasTouchScreen;

    // 4to atributo privado llamado IsOpen con tipo de dato boolean
    private boolean IsOpen;

    // 5to atributo protegido llamado Brand con tipo de dato String
    protected String Brand;


    // Constructor
    public Laptop(String model, String processor, String brand) {
        super(model, processor);
        this.BatteryLife = 8;
        this.Weight = 1.5;
        this.HasTouchScreen = false;
        this.IsOpen = false;
        this.Brand = brand;
    }

    // Métodos sin parámetros

    @Override
    public void Start() {
        System.out.println("Encendiendo laptop " + Brand + " " + Model + "...");
    }

    public void OpenLid() {
        this.IsOpen = true;
        System.out.println(Model + " ha sido abierta.");
    }

    public void CloseLid() {
        this.IsOpen = false;
        System.out.println(Model + " ha sido cerrada.");
    }

    public void PlugCharger() {
        System.out.println(Model + " está cargando.");
    }

    public void UseTouchScreen() {
        if (HasTouchScreen)
            System.out.println("Usando pantalla táctil.");
        else
            System.out.println("Esta laptop no tiene pantalla táctil.");
    }

    // Métodos con parámetros

    public void ChangeBatteryLife(int hours) {
        this.BatteryLife = hours;
        System.out.println(Model + " ahora tiene una batería de " + hours + " horas.");
    }

    public void SetTouchScreen(boolean enabled) {
        this.HasTouchScreen = enabled;
        System.out.println("Pantalla táctil: " + (enabled ? "activada" : "desactivada") + ".");
    }

    public void ChangeWeight(double newWeight) {
        this.Weight = newWeight;
        System.out.println(Model + " ahora pesa " + Weight + " kg.");
    }

    @Override
    public void ShowSpecs() {
        super.ShowSpecs();
        System.out.println("Marca: " + Brand + " | Batería: " + BatteryLife + "h");
    }
}
