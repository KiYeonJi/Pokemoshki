using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Pokemoshki
{
    public partial class MainWindow : Window
    {
        private PokeAPI pokeAPI;
        private string cacheFilePath = "pokemon_cache.json";

        private int currentPage = 1; // счетчик страничек
        private int pokemonOnPage = 20; //кол-во покемонов на странице

        public MainWindow()
        {
            InitializeComponent();
            pokeAPI = new PokeAPI();

            LoadCatalog();
        }

        private void LoadCatalog()
        {
            if (File.Exists(cacheFilePath))
            {
                try
                {
                    pokeAPI.LoadCacheFromFile();
                    List<Pokemon> cachePokemons = pokeAPI.GetCachedPokemons();

                    if (cachePokemons != null && cachePokemons.Count > 0)
                    {
                        DisplayCurrentPage();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки кэша: " + ex.Message);
                }
            }

            // если кэша нет, то через кнопку вперед загружаю покемонов
            NextButton.IsEnabled = false;
            NextButton.Content = "Загрузка...";
            // подчеркивание это типа чтоб вызвать асинхрон метод без await, т.е результат не ждем, при этом юай не зависнет
            _ = LoadFirstPageAsync();
        }

        //асинхронный метод чтоб юай не зависал
        private async Task LoadFirstPageAsync()
        {
            try
            {
                await pokeAPI.LoadPokemonsRangeAsync(1, pokemonOnPage);
                DisplayCurrentPage();
                NextButton.IsEnabled = true;
                NextButton.Content = "Вперед";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                NextButton.IsEnabled = true;
                NextButton.Content = "Вперед";
            }
        }

        // метод показывает только текущую страницу из кэша (от стартового индекса до конечного)
        private void DisplayCurrentPage()
        {
            List<Pokemon> cachedPokemons = pokeAPI.GetCachedPokemons();

            if (cachedPokemons == null || cachedPokemons.Count == 0)
            {
                PokemonListBox.Items.Clear();
                return;
            }

            int startIndex = (currentPage - 1) * pokemonOnPage;

            if (startIndex >= cachedPokemons.Count)
            {
                PokemonListBox.Items.Clear();
                return;
            }

            int pokemonToShowCount = Math.Min(pokemonOnPage, cachedPokemons.Count - startIndex);
            List<Pokemon> pagePokemons = cachedPokemons.GetRange(startIndex, pokemonToShowCount);

            DisplayPokemons(pagePokemons);

            PrevButton.IsEnabled = currentPage > 1;
            NextButton.IsEnabled = cachedPokemons.Count >= currentPage * pokemonOnPage;
        }
        
        // отображение пока дурацкое простое просто строчки имен, чисто проверить работоспособность апи
        private void DisplayPokemons(List<Pokemon> pokemons)
        {
            PokemonListBox.Items.Clear();

            foreach (Pokemon pokemon in pokemons)
            {
                string displayText = pokemon.Name + " " + pokemon.Type1;
                if (pokemon.Type2 != null)
                {
                    displayText += "/" + pokemon.Type2;
                }
                displayText += " BST: " + pokemon.BST;

                PokemonListBox.Items.Add(displayText);
            }
        }

        private void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayCurrentPage();
            }
        }

        private async void NextButton_Click(object sender, RoutedEventArgs e)
        {
            List<Pokemon> cachedPokemons = pokeAPI.GetCachedPokemons();

            // eсли след cтраница по колву покемонов уже есть в кэше, то просто показываю ее
            if (cachedPokemons.Count >= (currentPage + 1) * pokemonOnPage)
            {
                currentPage++;
                DisplayCurrentPage();
                return;
            }

            NextButton.IsEnabled = false;
            NextButton.Content = "Загрузка...";

            try
            {
                int nextId = cachedPokemons.Count + 1;
                int endId = nextId + pokemonOnPage-1;

                await pokeAPI.LoadPokemonsRangeAsync(nextId, endId);

                currentPage++;
                DisplayCurrentPage();

                NextButton.Content = "Вперед";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                NextButton.Content = "Вперед";
            }
        }
        //СТРОКА ПОИСКА ТУТ: 1 метод по кэшу ищет при кажд изменении текста, 2 метод ищет по апи при нажатии энтер
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string request = SearchTextBox.Text.Trim();

            // если строка пустая, то он снова всех показывает
            if (string.IsNullOrEmpty(request))
            {
                DisplayCurrentPage();
                return;
            }

            List<Pokemon> result = pokeAPI.SearchByNameInCache(request);

            if (result.Count > 0)
            {
                DisplayPokemons(result);
            }
            else
            {//если в кэше нету, то пусто. Можно нажать энтер, чтобы поискать по апи
                PokemonListBox.Items.Clear();
                PokemonListBox.Items.Add("Нажмите Enter чтобы произвести поиск по API...");
            }
        }
        //снова асинк потому что по апи ищем без зависаний
        private async void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string request = SearchTextBox.Text.Trim();

                if (string.IsNullOrEmpty(request))
                {
                    return;
                }

                //есть ли в кэше?
                List<Pokemon> cached = pokeAPI.SearchByNameInCache(request);
                if (cached.Count > 0)
                {
                    DisplayPokemons(cached);
                    return;
                }

                //нету, просим через апи
                SearchTextBox.IsEnabled = false;
                PokemonListBox.Items.Clear();
                PokemonListBox.Items.Add("Загрузка из API...");

                try
                {
                    Pokemon pokemon = await pokeAPI.LoadPokemonByNameAsync(request);

                    if (pokemon != null)
                    {
                        List<Pokemon> result = new List<Pokemon>();
                        result.Add(pokemon);
                        DisplayPokemons(result);
                    }
                    else
                    {
                        PokemonListBox.Items.Clear();
                        PokemonListBox.Items.Add("Покемон не найден");
                    }
                }
                catch (Exception ex)
                {
                    PokemonListBox.Items.Clear();
                    PokemonListBox.Items.Add("Ошибка: " + ex.Message);
                }
                finally
                {
                    SearchTextBox.IsEnabled = true;
                }
            }
        }
    }
}