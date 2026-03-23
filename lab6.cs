using System;
using System.Collections.Generic;

namespace ArmyComposite
{
    // Базовий компонент
    abstract class MilitaryUnit
    {
        public string Name { get; set; }

        public MilitaryUnit(string name)
        {
            Name = name;
        }

        public abstract void ExecuteCommand(string command);

        public virtual void Add(MilitaryUnit unit) { }
        public virtual void Remove(MilitaryUnit unit) { }
    }

    // Лист (один солдат)
    class Soldier : MilitaryUnit
    {
        public Soldier(string name) : base(name) { }

        public override void ExecuteCommand(string command)
        {
            Console.WriteLine($"Солдат {Name} виконує команду: {command}");
        }
    }

    // Композит (підрозділ)
    class Squad : MilitaryUnit
    {
        private List<MilitaryUnit> units = new List<MilitaryUnit>();

        public Squad(string name) : base(name) { }

        public override void Add(MilitaryUnit unit)
        {
            units.Add(unit);
        }

        public override void Remove(MilitaryUnit unit)
        {
            units.Remove(unit);
        }

        public override void ExecuteCommand(string command)
        {
            Console.WriteLine($"\nПідрозділ {Name} отримав команду: {command}");

            foreach (var unit in units)
            {
                unit.ExecuteCommand(command);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Солдати
            Soldier s1 = new Soldier("Іван");
            Soldier s2 = new Soldier("Петро");
            Soldier s3 = new Soldier("Олег");

            // Взвод
            Squad squad = new Squad("1-й взвод");

            squad.Add(s1);
            squad.Add(s2);
            squad.Add(s3);

            // Команда одному солдату
            s1.ExecuteCommand("Кроком руш");

            // Команда всьому взводу
            squad.ExecuteCommand("Кроком руш");

            Console.ReadKey();
        }
    }
}