using System;
using System.Collections.Generic;

// Programa: Sistema de Gestión de Vacunación COVID-19 (Teoría de Conjuntos)
// Alumno: Stalin Mendieta

namespace VacunacionCOVID19
{
    class Program
    {
        static void Main(string[] args)
        {
            // Universo de 500 ciudadanos
            HashSet<string> ciudadanos = new HashSet<string>();

            for (int i = 1; i <= 500; i++)
            {
                ciudadanos.Add($"Ciudadano {i}");
            }

            // Conjunto vacunados Pfizer (75)
            HashSet<string> pfizer = new HashSet<string>();
            Random random = new Random();

            while (pfizer.Count < 75)
            {
                int numero = random.Next(1, 501);
                pfizer.Add($"Ciudadano {numero}");
            }

            // Conjunto vacunados AstraZeneca (75)
            HashSet<string> astraZeneca = new HashSet<string>();

            while (astraZeneca.Count < 75)
            {
                int numero = random.Next(1, 501);
                astraZeneca.Add($"Ciudadano {numero}");
            }

            // Operaciones de teoría de conjuntos
            
            HashSet<string> vacunados = new HashSet<string>(pfizer); // Unión (Pfizer ∪ AstraZeneca)
            vacunados.UnionWith(astraZeneca);

            HashSet<string> noVacunados = new HashSet<string>(ciudadanos); // No vacunados (U - (P ∪ A))
            noVacunados.ExceptWith(vacunados);

            HashSet<string> ambasDosis = new HashSet<string>(pfizer); // Ambas dosis (P ∩ A)
            ambasDosis.IntersectWith(astraZeneca);

            HashSet<string> soloPfizer = new HashSet<string>(pfizer); // Solo Pfizer (P - A)
            soloPfizer.ExceptWith(astraZeneca);

            HashSet<string> soloAstraZeneca = new HashSet<string>(astraZeneca); // Solo AstraZeneca (A - P)
            soloAstraZeneca.ExceptWith(pfizer);

            // Mostrar resultados de vacunación

            Console.WriteLine("==== REPORTE DE VACUNACIÓN ====");

            Console.WriteLine("==== CIUDADANOS NO VACUNADOS ====");
            foreach (var c in noVacunados)
                Console.WriteLine(c);

            Console.WriteLine("\n==== CIUDADANOS CON AMBAS DOSIS ====");
            foreach (var c in ambasDosis)
                Console.WriteLine(c);

            Console.WriteLine("\n==== CIUDADANOS SOLO PFIZER ====");
            foreach (var c in soloPfizer)
                Console.WriteLine(c);

            Console.WriteLine("\n==== CIUDADANOS SOLO ASTRAZENECA ====");
            foreach (var c in soloAstraZeneca)
                Console.WriteLine(c);

            Console.WriteLine("\nResumen de vacunación:");
            Console.WriteLine($"Total ciudadanos: {ciudadanos.Count}");
            Console.WriteLine($"Total vacunados: {vacunados.Count}");
            Console.WriteLine($"No vacunados: {noVacunados.Count}");
            Console.WriteLine($"Ambas dosis: {ambasDosis.Count}");
            Console.WriteLine($"Solo Pfizer: {soloPfizer.Count}");
            Console.WriteLine($"Solo AstraZeneca: {soloAstraZeneca.Count}");
        }
    }
}