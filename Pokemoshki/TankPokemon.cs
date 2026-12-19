using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{
    public class TankPokemon : Pokemon, IBattleParticipant
    {
        public TankPokemon(int id, string name, string type1, string type2, int hp, int attack,
        int defense, int specialAttack, int specialDefense, int speed, string spriteUrl, byte[] spriteData = null) : base(id, name, type1, type2, hp, attack, defense,
            specialAttack, specialDefense, speed, spriteUrl, spriteData)
        {
        }
        public override double GetRoleMultiplier()
        {
            return 0.8; // защищается сильно(выдерживает урон), атакует слабо (defense, specialDefense, hp большие)
        }
    }
}
