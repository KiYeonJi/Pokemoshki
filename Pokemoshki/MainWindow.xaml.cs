using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Pokemoshki
{
    public partial class MainWindow : Window
    {
        private PokeAPI pokeAPI;

        private Team team = new Team();
        private List<Pokemon> enemyTeam = new List<Pokemon>();

        private TeamSaver teamSaver = new TeamSaver();

        private int currentPage = 1; // счетчик страничек
        private int pokemonOnPage = 21; //кол-во покемонов на странице
        private bool isLoading = false; // переменная которая контролирует загружается щас страница по апи или нет,
                                        // чтобы миллиард параллельных запросов не создать
        
        
        public MainWindow()
        {
            InitializeComponent();
            
            pokeAPI = new PokeAPI();
            
            team.TeamUpdated += Team_TeamUpdated; //для вкладки 2 (слоты с кнопками)
            team.TeamUpdated += Team_BattleTeamUpdated; //для вкладки 3(при смене команды во вкладке 2, 3 тоже будет меняться)(слоты без кнопок)
            UpdateTeamSlots();

            InitializeBattlePanels(); // чтобы в 3 вкладке при запуске событие все равно срабатывало и отрисовывались пустые слоты,
                                      // даже с учетом того, что команда еще не создана

            LoadCatalog();
        }
        //1 вкладка
        private void LoadCatalog()
        {
            if (pokeAPI.CacheFileExists())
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
                ShowMessage("Ошибка загрузки: " + ex.Message);
                NextButton.IsEnabled = true;
                NextButton.Content = "Вперед";
            }
        }

        // метод показывает только текущую страницу из кэша (от стартового индекса до конечного)
        private void DisplayCurrentPage()
        {
            PrevButton.Visibility = Visibility.Visible;
            NextButton.Visibility = Visibility.Visible;
            
            PokemonCardsPanel.Children.Clear();

            List<Pokemon> cachedPokemons = pokeAPI.GetCachedPokemons();

            if (cachedPokemons == null || cachedPokemons.Count == 0)
            {
                PageNum.Text = "0/1";
                PrevButton.IsEnabled = false;
                NextButton.IsEnabled = !isLoading;
                return;
            }
            
            //счетчик страниц
            int count = cachedPokemons.Count;
            int maxPage = (count + pokemonOnPage - 1) / pokemonOnPage; //округление вверх (a + b - 1) / b
            if (maxPage < 1) maxPage = 1;

            if (currentPage > maxPage) currentPage = maxPage;
            if (currentPage < 1) currentPage = 1;

            int startIndex = (currentPage - 1) * pokemonOnPage;
            
            //подгруз покемонов на страницу
            int pokemonToShowCount = Math.Min(pokemonOnPage, count - startIndex); //зaщита от выxодa за гpaницу спискa на последнeй непoлной стpaнице
            List<Pokemon> pagePokemons = cachedPokemons.GetRange(startIndex, pokemonToShowCount);

            foreach (Pokemon pokemon in pagePokemons)
            {
                PokemonCardControl card = new PokemonCardControl();
                card.SetPokemonCard(pokemon);
                card.AddButtonClicked += Card_AddButtonClicked;
                PokemonCardsPanel.Children.Add(card);
            }
            
            PageNum.Text = currentPage.ToString() + "/" + maxPage.ToString(); //сттчик страниц
            
            PrevButton.IsEnabled = currentPage > 1;
            NextButton.IsEnabled = !isLoading;
        }
        //метод для отображения текста в месте где юзерконртолы
        private void ShowMessage(string message)
        {
            PokemonCardsPanel.Children.Clear();

            TextBlock textBlock = new TextBlock();
            textBlock.Text = message;
            textBlock.FontSize = 16;
            textBlock.Margin = new Thickness(10);

            PokemonCardsPanel.Children.Add(textBlock);
        }

        private void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLoading) return; //во время загрузки нельзя нажать кнопку
            if (currentPage > 1)
            {
                currentPage--;
                DisplayCurrentPage();
            }
        }

        private async void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (isLoading) return; //во время загрузки нельзя нажать кнопку

            List<Pokemon> cachedPokemons = pokeAPI.GetCachedPokemons();

            // eсли след cтраница по колву покемонов уже есть в кэше, то просто показываю ее
            if (cachedPokemons.Count >= (currentPage + 1) * pokemonOnPage)
            {
                currentPage++;
                DisplayCurrentPage();
                return;
            }

            isLoading = true;
            NextButton.IsEnabled = false;
            PrevButton.IsEnabled = false;
            NextButton.Content = "Загрузка...";
            TypeFilterComboBox.IsEnabled = false; //блокирую фильтр
            SearchTextBox.IsEnabled = false; //блокирую поиск

            try
            {
                int nextId = cachedPokemons.Count + 1;
                int endId = nextId + pokemonOnPage - 1;

                await pokeAPI.LoadPokemonsRangeAsync(nextId, endId);

                currentPage++;
                DisplayCurrentPage();
            }
            catch (Exception ex)
            {
                ShowMessage("Ошибка загрузки: " + ex.Message);
                NextButton.Content = "Вперед";
            }
            finally //выполняется всегда
            {
                isLoading= false; //сброс загрузки
                NextButton.Content = "Вперед";
                TypeFilterComboBox.IsEnabled = true;
                SearchTextBox.IsEnabled = true;
                DisplayCurrentPage(); //обновление страницы
            }
        }
        //СТРОКА ПОИСКА ТУТ: 1 метод по кэшу ищет при кажд изменении текста
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string request = SearchTextBox.Text.Trim();

            // если строка пустая, то он снова всех показывает
            if (string.IsNullOrEmpty(request))
            {
                PrevButton.Visibility = Visibility.Visible;
                NextButton.Visibility = Visibility.Visible;
                TypeFilterComboBox.IsEnabled = true;
                TypeFilterComboBox.Opacity = 1;
                // читаю актуальный фильтр из комбобокса
                string currentType = (TypeFilterComboBox.SelectedItem as ComboBoxItem)?.Content as string ?? "Все типы";
                ApplyTypeFilter(currentType); //применяю то что выбрано в фильтре
                return;
            }

            //в режиме поиска пагинация не работает
            TypeFilterComboBox.IsEnabled = false;
            TypeFilterComboBox.Opacity = 0.5;
            PrevButton.Visibility = Visibility.Collapsed;
            NextButton.Visibility = Visibility.Collapsed;

            PokemonCardsPanel.Children.Clear();
            List<Pokemon> result = pokeAPI.SearchByNameInCache(request);

            if (result.Count > 0)
            {
                foreach (Pokemon pokemon in result)
                {
                    PokemonCardControl card = new PokemonCardControl();
                    card.SetPokemonCard(pokemon);
                    card.AddButtonClicked += Card_AddButtonClicked;
                    PokemonCardsPanel.Children.Add(card);
                }
                PageNum.Text = "Найдено: " + result.Count;
            }
            else
            {//если в кэше нету, то пусто. Можно нажать энтер, чтобы поискать по апи
                PokemonCardsPanel.Children.Clear();
                ShowMessage("Нажмите Enter, чтобы произвести поиск по API...");
                PageNum.Text = "Найдено: 0";
            }
        }
        //2 метод ищет по апи при нажатии энтер. снова асинк потому что по апи ищем без зависаний
        private async void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string request = SearchTextBox.Text.Trim();

                if (string.IsNullOrEmpty(request))
                {
                    return;
                }
                
                //прячу пагинацию на время поиска
                PrevButton.Visibility = Visibility.Collapsed;
                NextButton.Visibility = Visibility.Collapsed;

                //есть ли в кэше?
                List<Pokemon> cached = pokeAPI.SearchByNameInCache(request);
                if (cached.Count > 0)
                {
                    PokemonCardsPanel.Children.Clear();
                    foreach (Pokemon pokemon in cached)
                    {
                        PokemonCardControl card = new PokemonCardControl();
                        card.SetPokemonCard(pokemon);
                        card.AddButtonClicked += Card_AddButtonClicked;
                        PokemonCardsPanel.Children.Add(card);
                    }
                    return;
                }

                //нету, просим через апи
                SearchTextBox.IsEnabled = false;
                TypeFilterComboBox.IsEnabled = false;
                SearchTextBox.Opacity = 0.5;
                TypeFilterComboBox.Opacity = 0.5;
                PokemonCardsPanel.Children.Clear();
                ShowMessage("Загрузка из API...");

                try
                {
                    Pokemon pokemon = await pokeAPI.LoadPokemonByNameAsync(request);

                    if (pokemon != null)
                    {
                        PokemonCardsPanel.Children.Clear();
                        PokemonCardControl card = new PokemonCardControl();
                        card.SetPokemonCard(pokemon);
                        card.AddButtonClicked += Card_AddButtonClicked;
                        PokemonCardsPanel.Children.Add(card);
                        PageNum.Text = "Найдено: 1";
                    }
                    else
                    {
                        PokemonCardsPanel.Children.Clear();
                        ShowMessage("Покемон не найден");
                        PageNum.Text = "Найдено: 0";
                    }
                }
                catch (Exception ex)
                {
                    PokemonCardsPanel.Children.Clear();
                    ShowMessage("Ошибка: " + ex.Message);
                    PageNum.Text = "Найдено: 0";
                }
                finally
                {
                    SearchTextBox.IsEnabled = true;
                    TypeFilterComboBox.IsEnabled = true;
                    SearchTextBox.Opacity = 1;
                    TypeFilterComboBox.Opacity = 1;
                }
            }
        }
        // Слоты в команде обновляются этим методом. 2 ВКЛАДКА
        public void UpdateTeamSlots()
        {
            TeamSlotsPanel.Children.Clear();
            List<Pokemon> pokemons = team.GetPokemons();

            for (int i = 0; i < 6; i++)
            {
                PokemonInTeamControl slot = new PokemonInTeamControl();

                if (i < pokemons.Count)
                {
                    slot.SetPokemonCard(pokemons[i]);
                    slot.RemoveButtonClicked += Slot_RemoveButtonClicked;
                }
                else
                {
                    slot.SetPokemonCard(null); // пустой слот
                }

                TeamSlotsPanel.Children.Add(slot);
            }

            Title.Text = "Моя команда (" + pokemons.Count + "/6)";
        }
        private void Team_TeamUpdated(object sender, EventArgs e)
        {
            UpdateTeamSlots();
        }
        private void Card_AddButtonClicked(object sender, Pokemon pokemon) //обработчик события нажатия кнопки добавления
        {
            bool result = team.Add(pokemon);
            if (!result)
            {
                MessageBox.Show("Не удалось добавить(макс. 6 покемонов)");
            }
        }
        private void Slot_RemoveButtonClicked(object sender, string pokemonName) // обработчик события нажатия кнопки удаления 
        {
            team.Remove(pokemonName);
        }

        //cохранение/загрузка в джсон. 2 ВКЛАДКА
        private void SaveTeamButton_Click(object sender, RoutedEventArgs e)
        {
            if (team.Count == 0)
            {
                MessageBox.Show("Команда пуста");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "JSON файлы|*.json|Все файлы|*.*";
            dialog.FileName = "my_team.json";
            dialog.DefaultExt = ".json";
            dialog.Title = "Сохранить команду";

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                try
                {
                    teamSaver.SaveTeam(team, dialog.FileName);
                    MessageBox.Show("Команда сохранена в файл:\n" + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }

        private void LoadTeamButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON файлы|*.json|Все файлы|*.*";
            dialog.Title = "Загрузить команду";

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                try
                {
                    Team loadedTeam = teamSaver.LoadTeam(dialog.FileName);

                    if (loadedTeam.Count == 0)
                    {
                        MessageBox.Show("Файл пуст");
                        return;
                    }

                    team.Clear();
                    foreach (Pokemon pokemon in loadedTeam.GetPokemons())
                    {
                        team.Add(pokemon);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }
        //кнопка очистки команды. 2 ВКЛАДКА
        private void ClearTeamButton_Click(object sender, RoutedEventArgs e)
        {
            if (team.Count == 0)
            {
                MessageBox.Show("Команда уже пуста");
                return;
            }

            MessageBoxResult confirm = MessageBox.Show("Очистить всю команду?", "Подтверждение", MessageBoxButton.YesNo);

            if (confirm == MessageBoxResult.Yes)
            {
                team.Clear();
            }

        }
        //анализ кнопка. 2 ВКЛАДКА
        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            if (team.Count == 0)
            {
                MessageBox.Show("Добавьте покемонов в команду");
                return;
            }

            TeamAnalyzer.WeaknessesAnalysis analysis = TeamAnalyzer.AnalyzeTeam(team);

            //текст для слабостей
            string weaknessesText = "";
            var sortedWeaknesses = analysis.Weaknesses.OrderByDescending(x => x.Value).ToList(); //сортировка слабостей по убыванию через линк
            if (sortedWeaknesses.Count > 0)
            {
                foreach (var weakness in sortedWeaknesses)
                {
                    weaknessesText += $"- {weakness.Key} ({weakness.Value:F1})\n";
                }
            }
            else
            {
                weaknessesText = "Нет выраженных слабостей";
            }
            WeaknessesText.Text = weaknessesText;
            
            //текст для нейтральных сторон
            string neutralText = "";
            var sortedNeutral = analysis.Neutral.OrderByDescending(x => x.Value).ToList();
            if (sortedNeutral.Count > 0)
            {
                foreach (var neutral in sortedNeutral)
                {
                    neutralText += $"- {neutral.Key} ({neutral.Value:F1})\n";
                }
            }
            else
            {
                neutralText = "Нет нейтральных типов";
            }
            NeutralText.Text = neutralText;
            
            //текст для устойчивостей
            string resistancesText = "";
            var sortedResistances = analysis.Resistances.OrderByDescending(x => x.Value).ToList();
            if (sortedResistances.Count > 0)
            {
                foreach (var resistance in sortedResistances)
                {
                    resistancesText += $"- {resistance.Key} ({resistance.Value:F1})\n";
                }
            }
            else
            {
                resistancesText = "Нет выраженных устойчивостей";
            }
            ResistancesText.Text = resistancesText;
            
            //рекомендации
            List<string> recommendations = TeamAnalyzer.GetRecommendations(team, analysis);
            if (recommendations.Count > 0)
            {
                string recText = "";
                foreach (string rec in recommendations)
                {
                    recText += "- " + rec + "\n";
                }
                RecommendationsText.Text = recText;
            }
            else
            {
                RecommendationsText.Text = "Рекомендаций нет";
            }
        }
        //Фильтр для 1 ВКЛАДКИ
        private void TypeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PokemonCardsPanel == null) return;
            if (TypeFilterComboBox.SelectedItem == null) return;

            ComboBoxItem selectedItem = (ComboBoxItem)TypeFilterComboBox.SelectedItem;
            string typeName = (string)selectedItem.Content;

            ApplyTypeFilter(typeName);
        }
        //метод для применения фильтра (вызывается из SelectionChanged и из очистки поиска (в SearchTextBox_TextChanged в isnullorempty))
        private void ApplyTypeFilter(string typeName)
        {
            if (typeName == "Все типы")
            {
                PrevButton.Visibility = Visibility.Visible;
                NextButton.Visibility = Visibility.Visible;
                DisplayCurrentPage();
                return;
            }

            // режим фильтра: пагинация не работает
            PrevButton.Visibility = Visibility.Collapsed;
            NextButton.Visibility = Visibility.Collapsed;

            PokemonCardsPanel.Children.Clear();
            List<Pokemon> filtered = pokeAPI.FilterByTypeInCache(typeName);

            foreach (Pokemon pokemon in filtered)
            {
                PokemonCardControl card = new PokemonCardControl();
                card.SetPokemonCard(pokemon);
                card.AddButtonClicked += Card_AddButtonClicked;
                PokemonCardsPanel.Children.Add(card);
            }

            PageNum.Text = "Найдено: " + filtered.Count;

            if (filtered.Count == 0)
            {
                ShowMessage("Покемонов типа " + typeName + " в кэше нет. Подгрузите страницы");
            }
        }

        //3 ВКЛАДКА обработчики
        private void GenerateEnemyTeamButton_Click(object sender, RoutedEventArgs e)
        {
            enemyTeam = pokeAPI.GenerateRandomTeam(6); //6 случайных покемонов из кэша именно возвращает

            if (enemyTeam.Count == 0)
            {
                MessageBox.Show("В кэше недостаточно покемонов для генерации команды. Подгрузите страницы");
                return;
            }

            EnemyTeamBattlePanel.Children.Clear();
            
            for (int i = 0; i < 6; i++)
            {
                PokemonInTeamControl card = new PokemonInTeamControl();
                if (i < enemyTeam.Count)
                    card.SetPokemonCard(enemyTeam[i], true);
                else
                    card.SetPokemonCard(null, true);
                EnemyTeamBattlePanel.Children.Add(card);
            }

            BattleResultText.Text = "Команда противника сгенерирована.";
        }
        private void BattleButton_Click(object sender, RoutedEventArgs e)
        {
            if (team.Count == 0 || enemyTeam.Count == 0)
            {
                MessageBox.Show("Соберите свою команду во 2 вкладке и сгенерируйте команду противника");
                return;
            }

            //назначаю роли обычным покемонам в командах. Теперь они крутые: танки, быстрые, атакующие
            List<IBattleParticipant> myTeamWithRoles = TeamAnalyzer.AssignRoles(team.GetPokemons());
            List<IBattleParticipant> enemyTeamWithRoles = TeamAnalyzer.AssignRoles(enemyTeam);

            //подсчет вероятности победы моей команды
            double winProbability = TeamAnalyzer.CalculateBattleProbability(myTeamWithRoles, enemyTeamWithRoles);

            string result = $"Вероятность победы вашей команды: {winProbability:F1}%\n";

            if (winProbability > 60)
            {
                result += "Ваша команда имеет преимущество.\n";
            }
            else if (winProbability < 40)
            {
                result += "Команда противника сильнее. Попробуйте изменить состав.\n";
            }
            else
            {
                result += "Команды примерно равны по силе.\n\n";
            }
            //доп. инфа о командах
            //BST команд
            int bstA = 0; 
            int bstB = 0;
            foreach (var pokemon in myTeamWithRoles)
            {
                bstA += pokemon.BST;
            }
            foreach (var pokemon in enemyTeamWithRoles)
            {
                bstB += pokemon.BST;
            }
            result += $"BST вашей команды: {bstA} | BST противника: {bstB}\n\n";

            //распределение ролей в команде
            int atkA = 0;
            int tankA = 0;
            int spdA = 0;
            
            int atkB = 0;
            int tankB = 0; 
            int spdB = 0;
            foreach (var pokemon in myTeamWithRoles)
            {
                if (pokemon is AttackerPokemon)
                {
                    atkA++;
                }
                else if (pokemon is TankPokemon)
                {
                    tankA++;
                }
                else if (pokemon is SpeedyPokemon) 
                { 
                    spdA++; 
                }
            }
            foreach (var pokemon in enemyTeamWithRoles)
            {
                if (pokemon is AttackerPokemon)
                {
                    atkB++;
                }
                else if (pokemon is TankPokemon)
                {
                    tankB++;
                }
                else if (pokemon is SpeedyPokemon)
                {
                    spdB++;
                }
            }
            result += $"Роли покемонов в вашей команде: атакующих={atkA}, танков={tankA}, быстрых={spdA}\n";
            result += $"Роли покемонов противника: атакующих={atkB}, танков={tankB}, быстрых={spdB}\n\n";

            //3 сильнейшие пары из команды(имеется в виду какой покемон из моей команды надубасил с лучшим значением какого-то там покемона)
            //Например пара: Чаризард против Бульбазавра. Вклад имеется в виду насколько чаризард сильнее чем бубазавр
            result += "3 пары с максимальным вкладом в победу:\n";
            
            var pairScores = new List<(string pair, double score)>();
            //двойной цикл 6х6 - 36 комбинаций сражения между покемонами
            foreach (var a in myTeamWithRoles)
            {
                foreach (var b in enemyTeamWithRoles)
                {
                    double effectiveness = TeamAnalyzer.GetMaxTypeEffectiveness(a, b);
                    double score = effectiveness * ((double)a.BST / b.BST) * a.GetRoleMultiplier(); //a.BST / b.BST - насколько бст моей команды мощнее бст команды чужой
                    pairScores.Add(($"{a.Name} vs {b.Name}", score));
                }
            }
            pairScores = pairScores.OrderByDescending(p => p.score).ToList(); //сортировка по убыванию 

            for (int i = 0; i < Math.Min(3, pairScores.Count); i++)
            {
                result += $"{pairScores[i].pair}: вклад {pairScores[i].score:F2}\n";
            }

            BattleResultText.Text = result;
        }
        private void Team_BattleTeamUpdated(object sender, EventArgs e) //обработчик, подписаный на то же событие TeamUpdated,
                                                                        // с помощью которого обновляется моя команда вкладки 3
        {
            var myTeamForBattle = team.GetPokemons();

            MyTeamBattlePanel.Children.Clear();
            
            for (int i = 0; i < 6; i++)
            {
                PokemonInTeamControl card = new PokemonInTeamControl();
                if (i < myTeamForBattle.Count)
                    card.SetPokemonCard(myTeamForBattle[i], true);
                else
                    card.SetPokemonCard(null, true); // пустой слот с плюсиком
                MyTeamBattlePanel.Children.Add(card);
            }
        }
        // инициализация слотов команд вкладки 3: 6 пустых слотов с плюсиками сразу при запуске программы
        private void InitializeBattlePanels()
        {
            Team_BattleTeamUpdated(null, EventArgs.Empty); //ручной вызов обработчика события, чтобы не словить нулл в панели раньше времени
            for (int i = 0; i < 6; i++)
            {
                PokemonInTeamControl slot = new PokemonInTeamControl();
                slot.SetPokemonCard(null, true);
                EnemyTeamBattlePanel.Children.Add(slot);
            }
        }
    }
}