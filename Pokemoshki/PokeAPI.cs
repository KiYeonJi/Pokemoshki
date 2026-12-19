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
        private HttpClient _client; //хттп клиент для обращения к апи
        private List<Pokemon> cachePokemons = new List<Pokemon>();
        private string cacheFilePath = "pokemon_cache.json"; //сохраняет кэш в bin с таким названием
        public PokeAPI() // окно в базу данных типа
        {
            _client = new HttpClient(); // создаю хттп клиент новый
            _client.BaseAddress = new Uri("https://pokeapi.co/api/v2/"); //задаю базовый адрес на который все запросы будут идти
        }

        public bool CacheFileExists()
        {
            return File.Exists(cacheFilePath);
        }

        public async Task<Pokemon> LoadPokemonByIdAsync(int id) //загрузка 1го покемона по айди
        {
            string url = "pokemon/" + id; //формирую полный адрес. Если id=25 получится pokemon/25

            HttpResponseMessage response = await _client.GetAsync(url); //асинхронно отправляю GET-запрос. await = жди ответ без блокировки юай.
                                                                        //Возвращает HttpResponseMessage - объект с ответом сервера.
            response.EnsureSuccessStatusCode(); //проверка на ошибку

            string json = await response.Content.ReadAsStringAsync(); //читаю ответ как строку
            PokeDTO dto = JsonSerializer.Deserialize<PokeDTO>(json); //сериализую в дто класс

            return ConvertDtoToPokemon(dto); //конвертирую дто в покемона
        }
        public async Task<Pokemon> LoadPokemonByNameAsync(string name) //загрузка одного покемона по имени
        {
            string lowerName = name.ToLower(); //обращаю в нижний регистр

            string url = "pokemon/" + lowerName;

            HttpResponseMessage response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            PokeDTO dto = JsonSerializer.Deserialize<PokeDTO>(json);
            Pokemon pokemon = ConvertDtoToPokemon(dto);
            
            bool alreadyInCache = false;
            foreach (Pokemon cached in cachePokemons) //проверка есть ли уже покемон в кэше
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
                SaveCacheToFile(); //сохраняю кэш в файл после добавления
            }
            return pokemon;
        }
        public async Task<List<Pokemon>> LoadPokemonsRangeAsync(int startId, int endId) //загрузка диапазона покемонов(для пагинации)
        {
            List<Pokemon> result = new List<Pokemon>();

            for (int id = startId; id <= endId; id++) //для каждого айди в диапазоне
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

                    if (cached != null) //ищем в кэше
                    {
                        result.Add(cached); // уже в кэше - берём оттуда
                    }
                    else
                    {
                        Pokemon pokemon = await LoadPokemonByIdAsync(id);  // нет в кэше — грузим из API по айди
                        result.Add(pokemon);
                        
                        bool alreadyInCache = false;
                        foreach (Pokemon p in cachePokemons) //проверка есть ли уже покемон в кэше
                        {
                            if (p.Id == pokemon.Id)
                            {
                                alreadyInCache = true;
                                break;
                            }
                        }
                        if (!alreadyInCache)
                        {
                            cachePokemons.Add(pokemon);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка загрузки покемона " + id + ": " + ex.Message); //если один не пргрузился то это только его проблемы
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
        //конвертер из дто файла в покемон класс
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

        public void SaveCacheToFile() //сохранение кэша в джсон
        {
            string json = JsonSerializer.Serialize(cachePokemons);
            File.WriteAllText(cacheFilePath, json);
        }
        public void LoadCacheFromFile() //загрузка кэша из джсон
        {
            if (File.Exists(cacheFilePath))
            {
                string json = File.ReadAllText(cacheFilePath);
                cachePokemons = JsonSerializer.Deserialize<List<Pokemon>>(json);
            }
        }
        public List<Pokemon> GetCachedPokemons() //вытскаиваем всех закэшированных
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
                int randomId = cachedIds[random.Next(cachedIds.Count)]; // генерирует случайное число от 0 до cachedIds.Count-1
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
