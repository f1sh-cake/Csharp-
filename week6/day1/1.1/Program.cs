namespace _1._1
{
    //兽栏入册：定义 `Animal`（姓名、等级、最大生命、当前生命、存活状态及受伤 / 治疗方法）
    //`Dog : Animal`（品种）和 `Cat : Animal`（是否室内猫）；两个子类构造都必须用 `: base(...)`，
    //并复用第五周的属性校验、计算属性和封装规则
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

                Console.WriteLine("父类构造完成");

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

                Console.WriteLine("子类构造完成");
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
                Console.WriteLine("子类构造完成");
            }

            public void GetCatReport()
            {
                string habitat = IsIndoor ? "室内猫" : "散养猫";
                Console.WriteLine($"{base.GetStatus()}  习性:{habitat}");
            }
        }


        static void Main(string[] args)
        {
            // 1. 创建狗和猫
            Dog dog = new Dog("小白", 10, 100, "金毛");
            Cat cat = new Cat("小橘", 5, 80, true);

            Console.WriteLine("\n========== 初始状态 ==========");

            dog.GetDogReport();
            cat.GetCatReport();

            // 2. 测试受伤
            Console.WriteLine("\n========== 受到伤害 ==========");

            dog.TakeDamage(30);
            cat.TakeDamage(50);

            dog.GetDogReport();
            cat.GetCatReport();

            // 3. 测试治疗
            Console.WriteLine("\n========== 接受治疗 ==========");

            dog.Heal(20);
            cat.Heal(100);

            dog.GetDogReport();
            cat.GetCatReport();

            // 4. 测试死亡状态
            Console.WriteLine("\n========== 测试死亡 ==========");

            dog.TakeDamage(200);

            Console.WriteLine($"狗狗是否存活：{dog.IsAlive}");
            Console.WriteLine($"猫猫是否存活：{cat.IsAlive}");

            // 5. 测试死亡后治疗
            Console.WriteLine("\n========== 死亡后治疗 ==========");

            dog.Heal(50);

            Console.WriteLine($"狗狗当前生命：{dog.Health}");
            Console.WriteLine($"狗狗是否存活：{dog.IsAlive}");

            // 6. 测试属性校验
            Console.WriteLine("\n========== 测试异常 ==========");

            try
            {
                Dog badDog = new Dog("小黑", 150, 100, "哈士奇");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"创建失败：{ex.Message}");
            }

            try
            {
                cat.TakeDamage(-10);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"伤害失败：{ex.Message}");
            }
        }
    }
}

