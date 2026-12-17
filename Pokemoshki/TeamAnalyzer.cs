using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Pokemoshki
{
    public static class TeamAnalyzer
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

        //Для рекомендаций: какие типы добавить(ищет типы, которых ещё нет в команде, но которые устойчивы к её слабостям)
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

        // Раздел для 3й вкладки. Тут метод распределения ролей покемонов в команде(наследники по макисмальному стату)
        public static List<IBattleParticipant> AssignRoles(List<Pokemon> myPokemonTeam)
        {
            List<IBattleParticipant> battleTeam = new List<IBattleParticipant>();

            foreach (Pokemon pokemon in myPokemonTeam)
            {//считаю среднее для каждого типа статов покемона
                double attackPower = (pokemon.Attack + pokemon.SpecialAttack) / 2.0;
                double defensePower = (pokemon.HP + pokemon.Defense + pokemon.SpecialDefense) / 3.0;
                double speedPower = pokemon.Speed;

                if (attackPower >= defensePower && attackPower >= speedPower) //атакующий будет в приоритете если статы равные
                {
                    battleTeam.Add(new AttackerPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2, pokemon.HP,
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed, pokemon.SpriteUrl));
                }
                else if (defensePower > attackPower && defensePower > speedPower)
                {
                    battleTeam.Add(new TankPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2, pokemon.HP,
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed, pokemon.SpriteUrl));
                }
                else
                {
                    battleTeam.Add(new SpeedyPokemon(pokemon.Id, pokemon.Name, pokemon.Type1, pokemon.Type2,pokemon.HP, 
                        pokemon.Attack, pokemon.Defense, pokemon.SpecialAttack, pokemon.SpecialDefense, pokemon.Speed, pokemon.SpriteUrl));
                }
            }

            return battleTeam;
        }
    }
}
