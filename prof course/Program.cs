using System;

namespace PrototypePattern
{
    
    // 1. Пользовательский генерик-интерфейс IMyCloneable
    
    public interface IMyCloneable<T>
    {
        T Clone();
    }

   
    // 2. Базовый класс Animal
    
    public class Animal : IMyCloneable<Animal>, ICloneable
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

       
        protected Animal(Animal other)
        {
            Name = other.Name;
            Age = other.Age;
        }

        public virtual Animal Clone()
        {
            return new Animal(this);
        }

        
        object ICloneable.Clone()
        {
            return Clone();
        }

        public override string ToString()
        {
            return $"Animal: Name={Name}, Age={Age}";
        }
    }

    
    //3. Mammal ( от Animal)
   
    public class Mammal : Animal, IMyCloneable<Mammal>
    {
        public bool HasFur { get; set; }

        public Mammal(string name, int age, bool hasFur)
            : base(name, age)
        {
            HasFur = hasFur;
        }

        protected Mammal(Mammal other)
            : base(other) 
        {
            HasFur = other.HasFur;
        }

        public override Animal Clone()
        {
            return new Mammal(this);
        }

        
        Mammal IMyCloneable<Mammal>.Clone()
        {
            return new Mammal(this);
        }

        public override string ToString()
        {
            return $"Mammal: Name={Name}, Age={Age}, HasFur={HasFur}";
        }
    }

    
    // 4. Dog (от Mammal)
    
    public class Dog : Mammal, IMyCloneable<Dog>
    {
        public string Breed { get; set; }

        public Dog(string name, int age, bool hasFur, string breed)
            : base(name, age, hasFur)
        {
            Breed = breed;
        }

        protected Dog(Dog other)
            : base(other) 
        {
            Breed = other.Breed;
        }

        public override Animal Clone()
        {
            return new Dog(this);
        }

        Dog IMyCloneable<Dog>.Clone()
        {
            return new Dog(this);
        }

        public override string ToString()
        {
            return $"Dog: Name={Name}, Age={Age}, HasFur={HasFur}, Breed={Breed}";
        }
    }

    
    // 5. Puppy (от Dog)
   
    public class Puppy : Dog, IMyCloneable<Puppy>
    {
        public int EnergyLevel { get; set; }

        public Puppy(string name, int age, bool hasFur, string breed, int energyLevel)
            : base(name, age, hasFur, breed)
        {
            EnergyLevel = energyLevel;
        }

        protected Puppy(Puppy other)
            : base(other) 
        {
            EnergyLevel = other.EnergyLevel;
        }

        public override Animal Clone()
        {
            return new Puppy(this);
        }

        Puppy IMyCloneable<Puppy>.Clone()
        {
            return new Puppy(this);
        }

        public override string ToString()
        {
            return $"Puppy: Name={Name}, Age={Age}, HasFur={HasFur}, Breed={Breed}, EnergyLevel={EnergyLevel}";
        }
    }

   
    // 6. Демонстрация и тесты
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация паттерна «Прототип» ===\n");

           
            Puppy original = new Puppy("Бобик", 1, true, "Корги", 95);
            Console.WriteLine("Оригинал:");
            Console.WriteLine(original);
            Console.WriteLine();

            // Клонирование через IMyCloneable
            Puppy cloneMy = ((IMyCloneable<Puppy>)original).Clone();
            Console.WriteLine("Клон через IMyCloneable<Puppy>:");
            Console.WriteLine(cloneMy);
            Console.WriteLine();

            // Клонирование через ICloneable
            Puppy cloneStd = (Puppy)((ICloneable)original).Clone();
            Console.WriteLine("Клон через ICloneable:");
            Console.WriteLine(cloneStd);
            Console.WriteLine();

            // Проверка на разность
            Console.WriteLine("=== Проверка независимости объектов ===");
            Console.WriteLine($"original == cloneMy ? {ReferenceEquals(original, cloneMy)}");
            Console.WriteLine($"original == cloneStd ? {ReferenceEquals(original, cloneStd)}");
            Console.WriteLine();

            // Изменяем клон и убеждаемся, что оригинал не изменился
            cloneMy.Name = "Шарик";
            cloneMy.EnergyLevel = 50;
            cloneMy.Breed = "Лабрадор";

            Console.WriteLine("После изменения клона:");
            Console.WriteLine("Оригинал: " + original);
            Console.WriteLine("Клон:     " + cloneMy);
            Console.WriteLine();

            // Тест полиморфного клонирования
            Console.WriteLine("=== Полиморфное клонирование ===");
            Animal animalRef = original;
            Animal polyClone = animalRef.Clone();
            Console.WriteLine("Клон через Animal.Clone():");
            Console.WriteLine(polyClone);
            Console.WriteLine($"Тип клона: {polyClone.GetType().Name}");
        }
    }
}