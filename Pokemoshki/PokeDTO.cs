using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{
    public class PokeDTO //класс, который точно повторяет структуру джсон. Все свойства имеют такие же названия как в джсон
                         //Нужен, чтобы JsonSerializer мог автоматически превратить текст джсон в объект C#.
    {
        public int id {  get; set; }
        public string name { get; set; }
        public List<TypeSlot> types { get; set; }
        public List<StatSlot> stats { get; set; }
        public SpritesDTO sprites { get; set; }
    }

    public class TypeSlot
    {
        public int slot { get; set; }
        public TypeInfo type { get; set; }
    }
    public class TypeInfo
    {
        public string name { get; set; }
        public string url {  get; set; }
    }

    public class StatSlot
    {
        public int base_stat { get; set; }
        public StatInfo stat { get; set; }
    }
    public class StatInfo
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    
    public class SpritesDTO
    {
        public string front_default {  get; set; }
    }

}
