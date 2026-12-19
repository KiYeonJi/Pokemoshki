using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Pokemoshki
{
    public static class TeamAnalyzer //не нужно новый экземпляр создавать, пользуемся прям так всеми методами(у него нет полей, а все методы тупо функции)
    {
        public class WeaknessesAnalysis
        {
            //класс хранит словари для слабостей команды, сильных сторон и нейтральной устойчивости: тип и множитель
            public Dictionary<string, double> Weaknesses { get; set; } = new Dictionary<string, double>();
            public Dictionary<string, double> Resistances { get; set; } = new Dictionary<string, double>();
            public Dictionary<string, double> Neutral { get; set; } = new Dictionary<string, double>();
        }

        public static WeaknessesAnalysis AnalyzeTeam(Team team)
        {
            WeaknessesAnalysis analysis = new WeaknessesAnalysis();
            List<Pokemon> pokemons = team.GetPokemons();
            
            //для каждого атакующего типа считаю суммарную уязвимость команды
            foreach (string attackingType in GetAllTypes())
            {
                double totalTeamVulnerability = 0.0;
                
                //для каждого покемона в команде
                foreach (Pokemon pokemon in pokemons)
                {
                    double pokemonMultiplier = 1.0;

                    //учитываю множитель атаки на первый тип покемона(он защищается)
                    if (pokemon.Type1 != null)
                    {
                        pokemonMultiplier *= MultiplierChart.GetMultiplier(attackingType, pokemon.Type1);
                    }

                    //второй тип если есть так же. множители типов покемона перемножаются
                    if (pokemon.Type2 != null)
                    {
                        pokemonMultiplier *= MultiplierChart.GetMultiplier(attackingType, pokemon.Type2);
                    }

                    // берём максимальную уязвимость среди покемонов
                    if (pokemonMultiplier > totalTeamVulnerability)
                    {
                        totalTeamVulnerability = pokemonMultiplier;
                    }
                }
                
                //далее: если суммарный множитель команды >1,5 - команда уязвима к какому-то атакующему типу, <0.5 - устойчива.
                //заполняю словари
                if (totalTeamVulnerability > 1.5)
                {
                    analysis.Weaknesses[attackingType] = totalTeamVulnerability;
                }
                else if (totalTeamVulnerability < 0.5)
                {
                    analysis.Resistances[attackingType] = totalTeamVulnerability;
                }
                else
                {
                    analysis.Neutral[attackingType] = totalTeamVulnerability;
                }
            }
            return analysis; //выдаю три словаря
        }
        //все типы тут 
        private static List<string> GetAllTypes()
        {
            return new List<string>
                {
                "normal", "fire", "water", "electric", "grass", "ice", "fighting", "poison", "ground", "flying", "psychic", "bug",
                "rock", "ghost", "dragon", "dark", "steel", "fairy"
                };
        }

        //Для рекомендаций: какие типы добавить(ищет типы, которых ещё нет в команде, но которые устойчивы к её слабостям). 2 вкладка
        public static List<string> GetRecommendations(Team team, WeaknessesAnalysis analysis)
        {
            List<string> recommendations = new List<string>();
            List<Pokemon> pokemons = team.GetPokemons();

            HashSet<string> teamTypes = new HashSet<string>(); //то же самое что и обычный список для типов команды, но без дубликатов
            foreach (Pokemon p in pokemons)
            {
                if (p.Type1 != null) teamTypes.Add(p.Type1);
                if (p.Type2 != null) teamTypes.Add(p.Type2);
            }

            var sortedWeaknesses = analysis.Weaknesses.OrderByDescending(x => x.Value).ToList(); ; //сортировка слабостей по убыванию

            //топ слабостей составляю
            int count = sortedWeaknesses.Count;
            for (int i = 0; i < count; i++)
            {
                string weakType = sortedWeaknesses[i].Key;
                double weakValue = sortedWeaknesses[i].Value;

                //ищу типы, устойчивые к этому атакующему типу(к которому команда слаба)
                List<string> resistantTypes = MultiplierChart.GetTypesResistantTo(weakType);

                List<string> newTypes = new List<string>();
                //те типы, которые уже есть в команде убираю, добавляю только те которых нет
                foreach (string type in resistantTypes)
                {
                    if (!teamTypes.Contains(type))
                    {
                        newTypes.Add(type);
                    }
                }
                //пишу текст рекомендаций тут
                if (newTypes.Count > 0)
                {
                    string typeList = string.Join(", ", newTypes);
                    recommendations.Add("Слабость к " + weakType + " (" + weakValue.ToString("F1") +"): добавьте покемона типа " + typeList);
                }
            }

            return recommendations;
        }

        // Раздел для 3й вкладки. Тут метод распределения ролей покемонов в команде(наследники по максимальному стату)
        // статический потому что можно вызвать без создания эксземпляра и он принадлежит всему классу, а не объекту
        public static List<IBattleParticipant> AssignRoles(List<Pokemon> pokemonTeam) //полиморфизм: возвращает список интерфейсов.
                                                                                        //Пофиг какой наследник, главное что они все одному
                                                                                        //интерфейсу принадлежат и могут лежать в одном списке
        {
            List<IBattleParticipant> battleTeam = new List<IBattleParticipant>();

            foreach (Pokemon pokemon in pokemonTeam)
            {//считаю среднее для каждого типа статов покемона, чтоб роли распределялись равномерно
                double attackPower = (pokemon.Attack + pokemon.SpecialAttack) / 2.0;
                double defensePower = (pokemon.HP + pokemon.Defense + pokemon.SpecialDefense) / 3.0;
                double speedPower = pokemon.Speed;

                if (attackPower >= defensePower && attackPower >= speedPower) //атакующий будет в приоритете если статы равные
                {
                    battleTeam.Add(new AttackerPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2, pokemon.HP,
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed,
                        pokemon.SpriteUrl, pokemon.SpriteData));
                }
                else if (defensePower > attackPower && defensePower > speedPower)
                {
                    battleTeam.Add(new TankPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2, pokemon.HP,
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed,
                        pokemon.SpriteUrl, pokemon.SpriteData));
                }
                else
                {
                    battleTeam.Add(new SpeedyPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2,pokemon.HP, 
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed, 
                        pokemon.SpriteUrl, pokemon.SpriteData));
                }
            }
            return battleTeam;
        }

        //метод подсчета вероятности победы моей команды(команды А)
        public static double CalculateBattleProbability(List<IBattleParticipant> teamA, List<IBattleParticipant> teamB)
        {
            double totalScoreA = 0.0;
            double totalScoreB = 0.0;

            //перебор всех пар 6×6=36 комбинаций взаимодействия покемонов двух команд
            foreach (IBattleParticipant pokemonA in teamA)
            {
                foreach (IBattleParticipant pokemonB in teamB)
                {
                    //typeEffectiveness - значение эффективности типа покемона( выбирается максимальным множителем урона)
                    double typeEffectivenessA = GetMaxTypeEffectiveness(pokemonA, pokemonB);
                    double typeEffectivenessB = GetMaxTypeEffectiveness(pokemonB, pokemonA);

                    //BST
                    double bstA = pokemonA.BST;
                    double bstB = pokemonB.BST;

                    //RoleMultiplier
                    double roleMultiplierA = pokemonA.GetRoleMultiplier();
                    double roleMultiplierB = pokemonB.GetRoleMultiplier();

                    //счет в обе стороны: когда покемонА атакует покемонаБ, и когда покемонБ атакует покемонаА
                    double scoreA = typeEffectivenessA * (bstA / bstB) * roleMultiplierA;
                    double scoreB = typeEffectivenessB * (bstB / bstA) * roleMultiplierB;

                    totalScoreA += scoreA; //прибавляю счет одного покемона к общему счету команды
                    totalScoreB += scoreB;
                }
            }

            //расчет вероятности победы моей команды A в процентах
            if (totalScoreA + totalScoreB == 0)
            {
                return 50.0; //если оба счёта нулевые — ничья
            }

            return (totalScoreA / (totalScoreA + totalScoreB)) * 100.0;
        }

        //получение максимального множителя урона между типами одного покемона атакующего второго
        public static double GetMaxTypeEffectiveness(IBattleParticipant attacker, IBattleParticipant defender)
        {
            double maxMultiplier = 1.0; //по умолчанию урон нейтральный

            //типы атакующего и защитника собираю в массивы, если второго типа нет, там будет нулл. Массив: attackertypes[0]=="fire" напр.
            //Так проще перебор делать далее
            var attackerTypes = new string[] { attacker.Type1, attacker.Type2 };

            var defenderTypes = new string[] { defender.Type1, defender.Type2 };

            //перебор всех комбинаций (тип1 атакующего против тип1 защитника, тип1 против тип2 и т.д.)
            foreach (string attackerType in attackerTypes)
            {
                if (attackerType == null) continue; //пропуск если нулл

                foreach (string defenderType in defenderTypes)
                {
                    if (defenderType == null) continue;

                    double multiplier = MultiplierChart.GetMultiplier(attackerType, defenderType);
                    if (multiplier > maxMultiplier)
                    {
                        maxMultiplier = multiplier;
                    }
                }
            }
            return maxMultiplier;
        }
    }
}
