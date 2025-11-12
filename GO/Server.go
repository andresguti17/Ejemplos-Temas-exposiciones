package main

import (
	"fmt"
)

// Server "hereda" de Computer mediante embedding
type Server struct {
	*Computer
	maxConnections int
	isOnline       bool
	Location       string
	temperature    float64
	backupEnabled  bool
}

// Constructor
func NewServer(model, processor, location string) *Server {
	return &Server{
		Computer:       NewComputer(model, processor),
		maxConnections: 100,
		isOnline:       true,
		Location:       location,
		temperature:    30.5,
		backupEnabled:  true,
	}
}

// 1️⃣ Método override Start: encender el servidor
func (s *Server) Start() {
	fmt.Printf("Servidor %s iniciado y escuchando conexiones...\n", s.Model)
}

// 2️⃣ MonitorConnections: monitorea las conexiones activas
func (s *Server) MonitorConnections() {
	fmt.Printf("Monitoreando hasta %d conexiones activas.\n", s.maxConnections)
}

// 3️⃣ CheckTemperature: muestra la temperatura actual
func (s *Server) CheckTemperature() {
	fmt.Printf("Temperatura actual: %.1f°C\n", s.temperature)
}

// 4️⃣ PerformBackup: realiza una copia de seguridad
func (s *Server) PerformBackup() {
	fmt.Println("Realizando copia de seguridad...")
}

// 5️⃣ Reboot: reinicia el servidor
func (s *Server) Reboot() {
	fmt.Println("Servidor reiniciándose...")
}

// Métodos con parámetros

// 6️⃣ ChangeLocation: cambia la ubicación del servidor
func (s *Server) ChangeLocation(newLocation string) {
	s.Location = newLocation
}

// 7️⃣ SetMaxConnections: define la cantidad máxima de conexiones
func (s *Server) SetMaxConnections(max int) {
	s.maxConnections = max
}

// 8️⃣ AdjustTemperature: ajusta la temperatura
func (s *Server) AdjustTemperature(temp float64) {
	s.temperature = temp
}

// 9️⃣ EnableBackup: activa o desactiva el respaldo automático
func (s *Server) EnableBackup(enabled bool) {
	s.backupEnabled = enabled
}

// 🔟 ShowSpecs: muestra todas las especificaciones
func (s *Server) ShowSpecs() {
	s.Computer.ShowSpecs()
	fmt.Printf("Ubicación: %s | Conexiones máximas: %d | Backup: %t\n",
		s.Location, s.maxConnections, s.backupEnabled)
}
