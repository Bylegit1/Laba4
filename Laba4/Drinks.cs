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
            var str = string.Format("Объем: {0}мл", Volume);
            return str;
        }
    }

    public class Juice : Drinks
    {
        public string FruitType = "яблоко";
        public bool HasPulp = false;

        public override String GetInfo()
        {
            var str = "Я сок";
            str += String.Format("\nФрукт: {0}", this.FruitType);
            return str;
        
        } 
    }

    public enum SodaType {Cola, Lemonade, Tonic, Sprite, Fanta};

    public class Soda : Drinks
    {
        public SodaType Type = SodaType.Cola;
        public int BubblesCount = 0;

        public override String GetInfo()
        {
            var str = "Я газировка";
            str += String.Format("\nВид: {0}", this.Type);
            return str;
        }
    }

    public enum AlcoholType { Beer, Wine, Whiskey, Cocktail, Cider };

    public class Alcohol : Drinks 
    {
        public float Strength = 0.0f;
        public AlcoholType Type = AlcoholType.Beer;

        public override String GetInfo()
        {
            var str = "Я алкоголь";
            str += String.Format("\nВид: {0}", this.Type);
            return str;
        }
    }
}