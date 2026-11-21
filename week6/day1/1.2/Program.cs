namespace _1._2
{
    internal class Program
    {
        class Animal
        {
            public string Name { get; }
            public int Level { get; }
            public int MaxHealth { get; }
            public int Health { get; private set; }

            public Animal(string name, int level, int maxHealth)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("姓名不能为空", nameof(name));
                }

                if (level < 1 || level > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(level), "等级不能小于1或大于100");
                }

                if (maxHealth < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(maxHealth), "最大生命值不能小于0");
                }

                Name = name.Trim();
                Level = level;
                MaxHealth = maxHealth;
                Health = maxHealth;


            }

            public bool IsAlive
            {
                get
                {
                    return Health > 0;
                }
            }

            //治疗
            public void Heal(int amount)
            {
                if (amount < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount), "治疗量不能小于0");
                }

                Health = Math.Min(MaxHealth, Health + amount);
            }

            //遭受伤害
            public void TakeDamage(int amount)
            {
                if (amount < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount), "治疗量不能小于0");
                }

                Health = Math.Max(0, Health - amount);
            }

            public string GetStatus()
            {
                return $"姓名:{Name}  lv.{Level}  HP:{Health}/{MaxHealth}";
            }

        }

        //想和你养个狗狗
        class Dog : Animal
        {
            public string Breed { get; }

            public Dog(string name, int level, int maxHealth, string breed) : base(name, level, maxHealth)
            {
                if (string.IsNullOrWhiteSpace(breed))
                {
                    throw new ArgumentException("品种不能为空", nameof(breed));
                }

                Breed = breed.Trim();

            }

            public void GetDogReport()
            {
                Console.WriteLine($"{base.GetStatus()}  品种:{Breed}");
            }
        }

        //猫猫
        class Cat : Animal
        {
            public bool IsIndoor { get; }

            public Cat(string name, int level, int maxHealth, bool isIndoor) : base(name, level, maxHealth)
            {
                IsIndoor = isIndoor;
            }

            public void GetCatReport()
            {
                string habitat = IsIndoor ? "室内猫" : "散养猫";
                Console.WriteLine($"{base.GetStatus()}  习性:{habitat}");
            }
        }
        static void Main(string[] args)
        {
            Dog dog1 = new Dog("旺财", 3, 120, "柯基");
            Dog dog2 = new Dog("阿福", 2, 100, "田园犬");
            Cat cat1 = new Cat("团子", 2, 90, true);
            Cat cat2 = new Cat("黑豆", 4, 110, false);

            Animal[] animals = { dog1, dog2, cat1, cat2 };

            foreach ( Animal animal in animals )
            {
                animal.TakeDamage(10);
                Console.WriteLine(animal.GetStatus());
            }

            dog1.GetDogReport();

            cat1.GetCatReport();

            dog1.Heal(5);

            dog1.GetDogReport();
            dog2.GetDogReport();
        }
    }
}
