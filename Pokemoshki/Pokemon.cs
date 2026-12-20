using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{
    public class Pokemon
    { 
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Type1 { get; private set; }
        public string Type2 { get; private set;}
        public int HP { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int SpecialAttack { get; private set; }
        public int SpecialDefense { get; private set; }
        public int Speed { get; private set; }
        public string SpriteUrl { get; private set; }
        public byte[] SpriteData { get; private set; } //для оптимизации загрузки картинок добавляю свойство - массив байтов,
                                                       //которое будет картинку покемона хранить (кэшируем типа, чтобы оттуда подгружала программа,
                                                       //а не каждый раз по урл обращаться)

        public virtual double GetRoleMultiplier()
        {
            return 1.0;
        }

        public int BST
        {
            get
            {
                return HP + Attack + Defense + SpecialAttack + SpecialDefense + Speed;
            }
        }

        public Pokemon(int id, string name, string type1, string type2, int hp, int attack, 
            int defense, int specialAttack, int specialDefense, int speed, string spriteUrl, byte[] spriteData = null)
        {
            Id = id;
            Name = name;
            Type1 = type1;
            Type2 = type2;
            HP = hp;
            Attack = attack;
            Defense = defense;
            SpecialAttack = specialAttack;
            SpecialDefense = specialDefense;
            Speed = speed;
            SpriteUrl = spriteUrl;
            SpriteData = spriteData;
        }
    }
}
