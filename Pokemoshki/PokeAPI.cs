using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace Pokemoshki
{
    public class PokeAPI
    {
        private HttpClient _client;
        private List<Pokemon> cachePokemons = new List<Pokemon>();
        private string cacheFilePath = "pokemon_cache.json";
        public PokeAPI()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        public async Task<Pokemon> LoadPokemonByIdAsync(int id)
        {
            string url = "pokemon/" + id;

            HttpResponseMessage response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            PokeDTO dto = JsonSerializer.Deserialize<PokeDTO>(json);

            return ConvertDtoToPokemon(dto);
        }
        public async Task<Pokemon> LoadPokemonByNameAsync(string name)
        {
            string lowerName = name.ToLower();

            string url = "pokemon/" + lowerName;

            HttpResponseMessage response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            PokeDTO dto = JsonSerializer.Deserialize<PokeDTO>(json);
            Pokemon pokemon = ConvertDtoToPokemon(dto);
            
            bool alreadyInCache = false;
            foreach (Pokemon cached in cachePokemons)
            {
                if (cached.Id == pokemon.Id)
                {
                    alreadyInCache = true;
                    break;
                }
            }

            if (!alreadyInCache)
            {
                cachePokemons.Add(pokemon);
                SaveCacheToFile();
            }
            return pokemon;
        }
        public async Task<List<Pokemon>> LoadPokemonsRangeAsync(int startId, int endId)
        {
            List<Pokemon> result = new List<Pokemon>();

            for (int id = startId; id <= endId; id++)
            {
                try
                {
                    Pokemon cached = null;
                    foreach (Pokemon p in cachePokemons)
                    {
                        if (p.Id == id)
                        {
                            cached = p;
                            break;
                        }
                    }

                    if (cached != null)
                    {
                        result.Add(cached);
                    }
                    else
                    {
                        Pokemon pokemon = await LoadPokemonByIdAsync(id);
                        result.Add(pokemon);
                        cachePokemons.Add(pokemon);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка загрузки покемона " + id + ": " + ex.Message);
                }
            }
            SaveCacheToFile();
            return result;
        }
        //Ниже поиск по загруженным покемонам в закэшированном файле джсон (без запроса апи, сначала поиск будет там) 1 ВКЛАДКА
        public List<Pokemon> SearchByNameInCache(string request)
        {
            List<Pokemon> result = new List<Pokemon>();

            foreach (Pokemon pokemon in cachePokemons)
            {
                if (pokemon.Name.IndexOf(request, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result.Add(pokemon);
                }
            }

            return result;
        }
        //конвертер
        private Pokemon ConvertDtoToPokemon(PokeDTO dto)
        {
            string type1 = null;
            string type2 = null;
            int hp = 0;
            int attack = 0;
            int defense = 0;
            int spAtk = 0;
            int spDef = 0;
            int speed = 0;
            string spriteUrl = null;

            if (dto.types != null && dto.types.Count > 0)
            {
                type1 = dto.types[0].type.name;
                if (dto.types.Count > 1)
                {
                    type2 = dto.types[1].type.name;
                }
            }

            if (dto.stats != null)
            {
                foreach (StatSlot statSlot in dto.stats)
                {
                    string statName = statSlot.stat.name;
                    int value = statSlot.base_stat;

                    if (statName == "hp") hp = value;
                    else if (statName == "attack") attack = value;
                    else if (statName == "defense") defense = value;
                    else if (statName == "special-attack") spAtk = value;
                    else if (statName == "special-defense") spDef = value;
                    else if (statName == "speed") speed = value;
                }
            }

            if (dto.sprites != null)
            {
                spriteUrl = dto.sprites.front_default;
            }

            return new Pokemon(dto.id, dto.name, type1, type2, hp, attack, defense, spAtk, spDef, speed, spriteUrl);
        }

        public void SaveCacheToFile()
        {
            string json = JsonSerializer.Serialize(cachePokemons);
            File.WriteAllText(cacheFilePath, json);
        }
        public void LoadCacheFromFile()
        {
            if (File.Exists(cacheFilePath))
            {
                string json = File.ReadAllText(cacheFilePath);
                cachePokemons = JsonSerializer.Deserialize<List<Pokemon>>(json);
            }
        }
        public List<Pokemon> GetCachedPokemons()
        {
            return cachePokemons;
        }

        //метод для поиска покемонов в кэше по фильтру по типу 1 ВКЛАДКА
        public List<Pokemon> FilterByTypeInCache(string typeName)
        {
            List<Pokemon> result = new List<Pokemon>();

            foreach (Pokemon pokemon in cachePokemons)
            {
                if (pokemon.Type1 == typeName || pokemon.Type2 == typeName)
                {
                    result.Add(pokemon);
                }
            }
            return result;
        }

        //метод для генерации случайной команды из 6 покемонов(без повторов) 3 ВКЛАДКА
        public List<Pokemon> GenerateRandomTeam(int teamSize = 6)
        {
            List<Pokemon> result = new List<Pokemon>();
            Random random = new Random();

            //сначала поулчаю все айди из кэша без повторений
            List<int> cachedIds = new List<int>();
            foreach (Pokemon pokemon in cachePokemons)
            {
                if (!cachedIds.Contains(pokemon.Id))
                {
                    cachedIds.Add(pokemon.Id);
                }
            }

            if (cachedIds.Count < teamSize)
            {
                return result; // в кэше меньше покемонов, чем нужно для создания команды, верну пустой список
            }

            //выбираются случайные айди без повторов
            HashSet<int> selectedIds = new HashSet<int>(); //список без дубликатов
            while (selectedIds.Count < teamSize) //цикл крутится пока не наберем нужное колво уникальных айди
            {
                int randomId = cachedIds[random.Next(cachedIds.Count)];
                selectedIds.Add(randomId);
            }

            //нахожу покемонов по айди
            foreach (int id in selectedIds)
            {
                foreach (Pokemon pokemon in cachePokemons)
                {
                    if (pokemon.Id == id)
                    {
                        result.Add(pokemon);
                        break;
                    }
                }
            }
            return result; //список рандомных покемонов
        }
    }
}
