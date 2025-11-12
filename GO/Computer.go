package main

import (
	"fmt"
)

// Interfaz que define el método abstracto Start
type Starter interface {
	Start()
}

// Struct base que representa una "clase abstracta" Computer
type Computer struct {
	Model           string
	processor       string
	ram             int
	storage         int
	operatingSystem string
}

// Constructor (simulado) para crear un nuevo Computer
func NewComputer(model, processor string) *Computer {
	return &Computer{
		Model:           model,
		processor:       processor,
		ram:             8,
		storage:         256,
		operatingSystem: "Windows 11",
	}
}

// Método Restart: indica que el computador se está reiniciando
func (c *Computer) Restart() {
	fmt.Printf("%s se está reiniciando...\n", c.Model)
}

// Método Shutdown: indica que el computador se apaga
func (c *Computer) Shutdown() {
	fmt.Printf("%s se está apagando...\n", c.Model)
}

// Método ShowSpecs: muestra las especificaciones del equipo
func (c *Computer) ShowSpecs() {
	fmt.Printf("Modelo: %s | Procesador: %s | RAM: %dGB | Almacenamiento: %dGB | SO: %s\n",
		c.Model, c.processor, c.ram, c.storage, c.operatingSystem)
}

// Método UpgradeRAM: aumenta la cantidad de RAM
func (c *Computer) UpgradeRAM(extraRam int) {
	c.ram += extraRam
	fmt.Printf("%s ahora tiene %dGB de RAM.\n", c.Model, c.ram)
}

// Método ChangeOS: cambia el sistema operativo
func (c *Computer) ChangeOS(newOS string) {
	c.operatingSystem = newOS
	fmt.Printf("%s ahora usa %s.\n", c.Model, c.operatingSystem)
}

// Ejemplo de tipo que hereda de Computer implementando el método Start
type Laptop struct {
	*Computer // Embebemos Computer
}

// Implementación del método abstracto Start
func (l *Laptop) Start() {
	fmt.Printf("%s está encendiendo... Bienvenido a %s!\n", l.Model, l.operatingSystem)
}
