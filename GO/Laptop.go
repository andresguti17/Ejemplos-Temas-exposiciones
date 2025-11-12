package main

import (
	"fmt"
)

// Laptop "hereda" de Computer mediante embedding
type Laptop struct {
	*Computer          // Embebemos Computer
	BatteryLife   int  // Público
	weight        float64
	hasTouchScreen bool
	isOpen        bool
	brand         string
}

// Constructor
func NewLaptop(model, processor, brand string) *Laptop {
	return &Laptop{
		Computer:        NewComputer(model, processor),
		BatteryLife:     8,
		weight:          1.5,
		hasTouchScreen:  false,
		isOpen:          false,
		brand:           brand,
	}
}

// 1️⃣ Método override Start
func (l *Laptop) Start() {
	fmt.Printf("Encendiendo laptop %s %s...\n", l.brand, l.Model)
}

// 2️⃣ OpenLid: abre la tapa
func (l *Laptop) OpenLid() {
	l.isOpen = true
	fmt.Println("La tapa de la laptop se ha abierto.")
}

// 3️⃣ CloseLid: cierra la tapa
func (l *Laptop) CloseLid() {
	l.isOpen = false
	fmt.Println("La tapa de la laptop se ha cerrado.")
}

// 4️⃣ PlugCharger: muestra que está cargando
func (l *Laptop) PlugCharger() {
	fmt.Printf("%s está cargando.\n", l.Model)
}

// 5️⃣ UseTouchScreen: muestra si tiene pantalla táctil
func (l *Laptop) UseTouchScreen() {
	if l.hasTouchScreen {
		fmt.Println("Usando pantalla táctil.")
	} else {
		fmt.Println("Esta laptop no tiene pantalla táctil.")
	}
}

// Métodos con parámetros

// 6️⃣ ChangeBatteryLife: cambia la duración de batería
func (l *Laptop) ChangeBatteryLife(hours int) {
	l.BatteryLife = hours
}

// 7️⃣ SetTouchScreen: activa o desactiva la pantalla táctil
func (l *Laptop) SetTouchScreen(enabled bool) {
	l.hasTouchScreen = enabled
}

// 8️⃣ ChangeWeight: modifica el peso
func (l *Laptop) ChangeWeight(newWeight float64) {
	l.weight = newWeight
}

// 9️⃣ ShowSpecs: muestra las especificaciones (override)
func (l *Laptop) ShowSpecs() {
	l.Computer.ShowSpecs()
	fmt.Printf("Marca: %s | Batería: %dh\n", l.brand, l.BatteryLife)
}
