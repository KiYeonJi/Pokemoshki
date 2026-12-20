using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace Pokemoshki
{
    public static class TeamSaver
    {
        public static void SaveTeam(Team team, string filePath)
        {
            var pokemons = team.GetPokemons();

            string json = JsonSerializer.Serialize(pokemons, new JsonSerializerOptions{WriteIndented = true});
            File.WriteAllText(filePath, json);
        }

        public static Team LoadTeam(string filePath)
        {
            Team newTeam = new Team();

            if (!File.Exists(filePath))
            {
                return newTeam;
            }

            string json = File.ReadAllText(filePath);
            var pokemons = JsonSerializer.Deserialize<List<Pokemon>>(json);

            if (pokemons != null)
            {
                foreach (var pokemon in pokemons)
                {
                    newTeam.Add(pokemon);
                }
            }
            return newTeam;
        }
    }
}
