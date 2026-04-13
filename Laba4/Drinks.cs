using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba4
{
    public class Drinks
    {
        public int Volume = 0;
        public static Random rnd = new Random();

        public virtual String GetInfo()
        {
            var str = string.Format("\nОбъем: {0}мл", Volume);
            return str;
        }
    }

    public enum FruitType {apple, orange, grape, tomate, garnet};

    public class Juice : Drinks
    {
        public FruitType Type = FruitType.apple;
        public bool HasPulp = false;

        public override String GetInfo()
        {
            var str = "Я сок";
            str += base.GetInfo();
            str += String.Format("\nФрукт: {0}", this.Type);
            str += String.Format("\nНаличие мякоти: {0}", this.HasPulp);
            return str;
        
        }

        public static Juice Generate()
        {
            return new Juice
            {
                Volume = 500 + rnd.Next(301),
                Type = (FruitType)rnd.Next(5),
                HasPulp = rnd.Next() % 2 == 0 
            };
        }
    }

    public enum SodaType {cola, lemonade, tonic, sprite, fanta};

    public class Soda : Drinks
    {
        public SodaType Type = SodaType.cola;
        public int BubblesCount = 0;

        public override String GetInfo()
        {
            var str = "Я газировка";
            str += base.GetInfo();
            str += String.Format("\nВид: {0}", Type);
            str += String.Format("\nКоличество пузырьков: {0}", BubblesCount);
            return str;
        }

        public static Soda Generate()
        {
            return new Soda
            {
                Volume = 500 + rnd.Next(201),
                Type = (SodaType)rnd.Next(5),
                BubblesCount = 30 + rnd.Next() % 70
            };
        }
    }

    public enum AlcoholType {beer, wine, whiskey, cocktail, cider };

    public class Alcohol : Drinks 
    {
        public float Strength = 0.0f;
        public AlcoholType Type = AlcoholType.beer;

        public override String GetInfo()
        {
            var str = "Я алкоголь";
            str += base.GetInfo();
            str += String.Format("\nКрепость: {0}%", Strength);
            str += String.Format("\nТип: {0}", Type);
            return str;
        }

        public static Alcohol Generate() {
            return new Alcohol
            {
                Volume = 100 + rnd.Next(151),
                Strength = 4.0f + rnd.Next(361) / 10f,
                Type = (AlcoholType)rnd.Next(5)
            };
        }
    }
}