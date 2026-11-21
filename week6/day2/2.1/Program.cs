namespace _2._1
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

            //叫声
            public virtual string Speak()
            {
                return "小动物发出声音";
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

            public override string Speak()
            {
                return $"{base.Speak()}->汪汪汪";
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

            public override string Speak()
            {
                return $"{base.Speak()}->喵喵喵喵喵喵";
            }
            public void GetCatReport()
            {
                string habitat = IsIndoor ? "室内猫" : "散养猫";
                Console.WriteLine($"{base.GetStatus()}  习性:{habitat}");
            }
        }
        static void Main(string[] args)
        {
            Animal animal1 = new Animal("gzy",1,100);
            Animal animal2 = new Dog("qiqi", 1, 100,"gzy的");
            Animal animal3 = new Cat("fdh",1,100,true);

            Console.WriteLine(animal1.Speak());
            Console.WriteLine(animal2.Speak());
            Console.WriteLine(animal3.Speak());

            Dog dog = new Dog("fdh", 1, 100, "gzy的");
            Cat cat = new Cat("qiqi", 1, 100, true);

            Console.WriteLine(dog.Speak());
            Console.WriteLine(cat.Speak());
        }
    }
}

