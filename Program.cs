using System;
using System.Collections.Generic;


namespace ConsoleApp24
{
    class Urzadzenie
    {
        public virtual void Uruchom()
        {
            Console.WriteLine("Urządzenie zostało uruchomione.");
        }
    }

    // Klasa pochodna: Komputer
    class Komputer : Urzadzenie
    {
        public override void Uruchom()
        {
            Console.WriteLine("Komputer uruchamia system operacyjny.");
        }
    }

    // Klasa pochodna: Telefon
    class Telefon : Urzadzenie
    {
        public override void Uruchom()
        {
            Console.WriteLine("Telefon włącza ekran.");
        }
    }

    // Klasa pochodna: Drukarka
    class Drukarka : Urzadzenie
    {
        public override void Uruchom()
        {
            Console.WriteLine("Drukarka przygotowuje się do drukowania.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Lista typu bazowego
            List<Urzadzenie> urzadzenia = new List<Urzadzenie>();

            // Dodanie obiektów różnych klas
            urzadzenia.Add(new Komputer());
            urzadzenia.Add(new Telefon());
            urzadzenia.Add(new Drukarka());

            // Polimorfizm - jedno wywołanie, różne zachowanie
            foreach (Urzadzenie u in urzadzenia)
            {
                u.Uruchom();
            }

            Console.ReadKey();
        }
    }
}