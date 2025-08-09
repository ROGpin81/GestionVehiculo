using System;
using System.Collections.Generic;
using GestionVehiculos;

Console.WriteLine("Bienvenido al sistema de gestión de vehículos\n");

var vehiculos = new List<Vehiculo>
{
    new Carro
    {
        Marca = "Toyota",
        Modelo = "Corolla",
        Anio = 2020,
        NumeroPuertas = 4,
        TipoCombustible = "Gasolina"
    },
    new Carro
    {
        Marca = "Honda",
        Modelo = "Civic",
        Anio = 2021,
        NumeroPuertas = 4,
        TipoCombustible = "Híbrido"
    },
    new Moto
    {
        Marca = "Yamaha",
        Modelo = "MT-07",
        Anio = 2022,
        Cilindraje = 689,
        TieneMaletero = false
    },
    new Moto
    {
        Marca = "Honda",
        Modelo = "CB500F",
        Anio = 2023,
        Cilindraje = 471,
        TieneMaletero = true
    }
};

foreach (var v in vehiculos)
{
    v.MostrarInformacion();
    Console.WriteLine(new string('-', 40));
}

