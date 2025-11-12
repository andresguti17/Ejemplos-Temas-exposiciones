public class Desktop extends Computer {

    // Atributos

    // 1er atributo privado llamado HasRGB con el tipo de dato boolean
    private boolean HasRGB;

    // 2do atributo protegido llamado GPU con el tipo de dato String
    protected String GPU;

    // 3er atributo público llamado IsOnDesk con el tipo de dato boolean
    public boolean IsOnDesk;

    // 4to atributo privado llamado CaseColor con el tipo de dato String
    private String CaseColor;

    // 5to atributo protegido llamado WaterCooling con el tipo de dato boolean
    protected boolean WaterCooling;


    // Constructor
    public Desktop(String model, String processor) {
        super(model, processor);
        this.HasRGB = true;
        this.GPU = "RTX 4070";
        this.IsOnDesk = true;
        this.CaseColor = "Negro";
        this.WaterCooling = false;
    }

    // Métodos sin parámetros

    @Override
    public void Start() {
        System.out.println("Encendiendo PC de escritorio " + Model + " con " + GPU + "...");
    }

    public void TurnOnRGB() {
        System.out.println("Luces RGB encendidas.");
    }

    public void TurnOffRGB() {
        System.out.println("Luces RGB apagadas.");
    }

    public void CleanCase() {
        System.out.println("Limpiando el gabinete del PC.");
    }

    public void InstallDrivers() {
        System.out.println("Instalando drivers...");
    }

    // Métodos con parámetros

    public void ChangeGPU(String newGPU) {
        this.GPU = newGPU;
    }

    public void SetWaterCooling(boolean enabled) {
        this.WaterCooling = enabled;
    }

    public void PaintCase(String color) {
        this.CaseColor = color;
    }

    @Override
    public void ShowSpecs() {
        super.ShowSpecs();
        System.out.println("GPU: " + GPU + " | RGB: " + HasRGB + " | En escritorio: " + IsOnDesk);
    }
}
