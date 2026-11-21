namespace _2._2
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
                    throw new ArgumentOutOfRangeException(nameof(maxHealth), "最大生命值不能小于1");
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
                    throw new ArgumentOutOfRangeException(nameof(amount), "伤害量不能小于0");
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

        static void RunNightCheck(Animal[] animals)
        {
            Console.WriteLine("===== Day 1 初始 =====");
            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal.GetStatus());
                Console.WriteLine(animal.Speak());
            }

            Console.WriteLine("===== 中途事件 =====");
            animals[0].TakeDamage(30);   // dog1 受伤
            animals[2].Heal(20);         // cat1 治疗（注意 cat1 初始满血，治疗不会变化）
            Console.WriteLine($"{animals[0].Name} 受伤后: {animals[0].GetStatus()}");
            Console.WriteLine($"{animals[2].Name} 治疗后: {animals[2].GetStatus()}");

            Console.WriteLine("===== 复检 =====");
            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal.GetStatus());
                Console.WriteLine(animal.Speak());
            }
        }
        static void Main(string[] args)
        {
            Dog dog1 = new Dog("dog1",1,100,"1");
            Dog dog2 = new Dog("dog2",1,100,"2");

            Cat cat1 = new Cat("cat1",1,100,true);
            Cat cat2 = new Cat("cat2",2,100,false);

            Animal[] animals =
            {
                dog1 ,
                dog2 ,
                cat1 ,
                cat2
            };

            RunNightCheck(animals);
        }
    }
}

