package main

import (
	"fmt"
)

// Technician representa a un técnico de computadoras
type Technician struct {
	Name       string
	experience int
	onDuty     bool
	salary     float64
	Specialty  string
}

// Constructor
func NewTechnician(name string) *Technician {
	return &Technician{
		Name:       name,
		experience: 3,
		onDuty:     true,
		salary:     1800,
		Specialty:  "Hardware",
	}
}

// ------------------------------
// Métodos sin parámetros
// ------------------------------

// ShowInfo: muestra la información del técnico
func (t *Technician) ShowInfo() {
	fmt.Printf("%s, técnico especializado en %s con %d años de experiencia.\n",
		t.Name, t.Specialty, t.experience)
}

// StartShift: indica que el técnico comenzó su turno
func (t *Technician) StartShift() {
	fmt.Printf("%s comenzó su turno.\n", t.Name)
}

// EndShift: indica que el técnico terminó su turno
func (t *Technician) EndShift() {
	fmt.Printf("%s finalizó su turno.\n", t.Name)
}

// TakeBreak: indica que el técnico está en descanso
func (t *Technician) TakeBreak() {
	fmt.Printf("%s está tomando un descanso.\n", t.Name)
}

// RepairComputer: muestra que el técnico repara un equipo
func (t *Technician) RepairComputer(comp *Computer) {
	fmt.Printf("%s está reparando %s.\n", t.Name, comp.Model)
}

// ------------------------------
// Métodos con parámetros
// ------------------------------

// ReceiveBonus: aumenta el salario del técnico
func (t *Technician) ReceiveBonus(amount float64) {
	t.salary += amount
}

// ChangeSpecialty: cambia la especialidad técnica
func (t *Technician) ChangeSpecialty(newSpecialty string) {
	t.Specialty = newSpecialty
}

// AddExperience: suma años de experiencia
func (t *Technician) AddExperience(years int) {
	t.experience += years
}

// EvaluateComputer: da una opinión sobre un equipo
func (t *Technician) EvaluateComputer(feedback string) {
	fmt.Printf("Evaluación técnica: %s\n", feedback)
}
