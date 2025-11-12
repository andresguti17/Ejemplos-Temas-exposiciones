package main

import (
	"fmt"
)

// Desktop "hereda" de Computer mediante embedding
type Desktop struct {
	*Computer      // Embebemos Computer para heredar sus campos y métodos
	hasRGB         bool
	GPU            string
	IsOnDesk       bool
	caseColor      string
	waterCooling   bool
}

// Constructor para Desktop
func NewDesktop(model, processor string) *Desktop {
	return &Desktop{
		Computer:     NewComputer(model, processor),
		hasRGB:       true,
		GPU:          "RTX 4070",
		IsOnDesk:     true,
		caseColor:    "Negro",
		waterCooling: false,
	}
}

// Implementación del método Start (override)
func (d *Desktop) Start() {
	fmt.Printf("Encendiendo PC de escritorio %s con %s...\n", d.Model, d.GPU)
}

// Métodos sin parámetros

func (d *Desktop) TurnOnRGB() {
	fmt.Println("Luces RGB encendidas.")
}

func (d *Desktop) TurnOffRGB() {
	fmt.Println("Luces RGB apagadas.")
}

func (d *Desktop) CleanCase() {
	fmt.Println("Limpiando el gabinete del PC.")
}

func (d *Desktop) InstallDrivers() {
	fmt.Println("Instalando drivers...")
}

// Métodos con parámetros

func (d *Desktop) ChangeGPU(newGPU string) {
	d.GPU = newGPU
}

func (d *Desktop) SetWaterCooling(enabled bool) {
	d.waterCooling = enabled
}

func (d *Desktop) PaintCase(color string) {
	d.caseColor = color
}

// Override de ShowSpecs
func (d *Desktop) ShowSpecs() {
	d.Computer.ShowSpecs()
	fmt.Printf("GPU: %s | RGB: %t | En escritorio: %t\n", d.GPU, d.hasRGB, d.IsOnDesk)
}