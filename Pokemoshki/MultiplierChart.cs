using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{ 
    //табличка в которой хранятся все взаимодействия типов с множителями урона(это есть в джсон файлах для каждого типа).
    //Не учитываю тут звездный тип, у него никаких взаимодействий нет и в игре использовать не буду.
    //Лучше захардкодить так, чем каждый раз для каждого типа по апи искать его характеристики урона, потому что слишком много запросов будет
    public static class MultiplierChart
    {
        private static Dictionary<string, Dictionary<string, double>> chart;

        static MultiplierChart()
        {
            chart = new Dictionary<string, Dictionary<string, double>>();
            //нормальный атакует след типы: камень(модификатор урона:0.5), призрак(0), железо(0.5)
            chart["normal"] = new Dictionary<string, double>
            {
                { "rock", 0.5 }, { "ghost", 0 }, { "steel", 0.5 }
            };
            //огонь атакует
            chart["fire"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "water", 0.5 }, { "grass", 2 }, { "ice", 2 },
                { "bug", 2 }, { "rock", 0.5 }, { "dragon", 0.5 }, { "steel", 2 }
            };
            //вода атакует
                chart["water"] = new Dictionary<string, double>
            {
                { "fire", 2 }, { "water", 0.5 }, { "grass", 0.5 }, { "ground", 2 },
                { "rock", 2 }, { "dragon", 0.5 }
            };
            //электрич атакует
                chart["electric"] = new Dictionary<string, double>
            {
                { "water", 2 }, { "electric", 0.5 }, { "grass", 0.5 },
                { "ground", 0 }, { "flying", 2 }, { "dragon", 0.5 }
            };
            //травяной атакует
                chart["grass"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "water", 2 }, { "grass", 0.5 }, { "poison", 0.5 },
                { "ground", 2 }, { "flying", 0.5 }, { "bug", 0.5 }, { "rock", 2 },
                { "dragon", 0.5 }, { "steel", 0.5 }
            };
            //ледяной атакует
                chart["ice"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "water", 0.5 }, { "grass", 2 }, { "ice", 0.5 },
                { "ground", 2 }, { "flying", 2 }, { "dragon", 2 }, { "steel", 0.5 }
            };
            //борящийся/боевой хз атакует
                chart["fighting"] = new Dictionary<string, double>
            {
                { "normal", 2 }, { "ice", 2 }, { "poison", 0.5 }, { "flying", 0.5 },
                { "psychic", 0.5 }, { "bug", 0.5 }, { "rock", 2 }, { "ghost", 0 },
                { "dark", 2 }, { "steel", 2 }, { "fairy", 0.5 }
            };
            //яд атакует
                chart["poison"] = new Dictionary<string, double>
            {
                { "grass", 2 }, { "poison", 0.5 }, { "ground", 0.5 }, { "rock", 0.5 },
                { "ghost", 0.5 }, { "steel", 0 }, { "fairy", 2 }
            };
            //земляной атакует
                chart["ground"] = new Dictionary<string, double>
            {
                { "fire", 2 }, { "electric", 2 }, { "grass", 0.5 }, { "poison", 2 },
                { "flying", 0 }, { "bug", 0.5 }, { "rock", 2 }, { "steel", 2 }
            };
            //летающий
                chart["flying"] = new Dictionary<string, double>
            {
                { "electric", 0.5 }, { "grass", 2 }, { "fighting", 2 },
                { "bug", 2 }, { "rock", 0.5 }, { "steel", 0.5 }
            };
            //психический
                chart["psychic"] = new Dictionary<string, double>
            {
                { "fighting", 2 }, { "poison", 2 }, { "psychic", 0.5 }, { "dark", 0 },
                { "steel", 0.5 }
            };
            //насекомое
                chart["bug"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "grass", 2 }, { "fighting", 0.5 }, { "poison", 0.5 },
                { "flying", 0.5 }, { "psychic", 2 }, { "ghost", 0.5 }, { "dark", 2 },
                { "steel", 0.5 }, { "fairy", 0.5 }
            };
            //каменный
                chart["rock"] = new Dictionary<string, double>
            {
                { "fire", 2 }, { "ice", 2 }, { "fighting", 0.5 }, { "ground", 0.5 },
                { "flying", 2 }, { "bug", 2 }, { "steel", 0.5 }
            };
            //призрак
                chart["ghost"] = new Dictionary<string, double>
            {
                { "normal", 0 }, { "psychic", 2 }, { "ghost", 2 }, { "dark", 0.5 }
            };
            //дракон
                chart["dragon"] = new Dictionary<string, double>
            {
                { "dragon", 2 }, { "steel", 0.5 }, { "fairy", 0 }
            };
            //темный
                chart["dark"] = new Dictionary<string, double>
            {
                { "fighting", 0.5 }, { "psychic", 2 }, { "ghost", 2 },
                { "dark", 0.5 }, { "fairy", 0.5 }
            };
            //стальной
                chart["steel"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "water", 0.5 }, { "electric", 0.5 }, { "ice", 2 },
                { "rock", 2 }, { "steel", 0.5 }, { "fairy", 2 }
            };
            //фея
            chart["fairy"] = new Dictionary<string, double>
            {
                { "fire", 0.5 }, { "fighting", 2 }, { "poison", 0.5 },
                { "dragon", 2 }, { "dark", 2 }, { "steel", 0.5 }
            };
        }
        
        //достать множитель урона
        public static double GetMultiplier(string attackingType, string defendingType)
        {
            if (chart.ContainsKey(attackingType))
            {
                if (chart[attackingType].ContainsKey(defendingType))
                {
                    return chart[attackingType][defendingType]; //выдаст множитель
                }
            }
            return 1.0; //по умолчанию выдаст нейтральный урон
        }

        
        //ДЛЯ РЕКОМЕНДАЦИЙ: метод с перебором защитников и фиксацией атакующего
        //можно получить все защитные типы, которые устойчивы к такому-то атакующему типу (>0 и <1)
        public static List<string> GetTypesResistantTo(string attackingType)
        {
            List<string> result = new List<string>();

            //перебираем все типы в роли защитника (chart.Keys содержит все 18 типов)
            foreach (string defendingType in chart.Keys)
            {
                double multiplier = GetMultiplier(attackingType, defendingType);
                if (multiplier < 1.0 && multiplier > 0)
                {
                    result.Add(defendingType);
                }
            }
            return result;
        }
    }
}
