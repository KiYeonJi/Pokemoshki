using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{
    public class SpeedyPokemon : Pokemon, IBattleParticipant
    {
        public SpeedyPokemon(int id, string name, string type1, string type2, int hp, int attack,
        int defense, int specialAttack, int specialDefense, int speed, string spriteUrl, byte[] spriteData = null) : base(id, name, type1, type2, hp, attack, defense,
            specialAttack, specialDefense, speed, spriteUrl, spriteData)
        {
        }
        public override double GetRoleMultiplier()
        {
            return 1.1; // быстрый, бьёт типа на 10% сильнее (speed большое)
        }
    }
}
