using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace Pokemoshki
{
    public partial class PokemonCardControl : UserControl
    {
        public PokemonCardControl()
        {
            InitializeComponent();
        }
        
        public Pokemon CurrentPokemon { get; private set; } // поле для хранения текущего покемона, чтобы добавлять его в команду
        
        public event EventHandler<Pokemon> AddButtonClicked; // событие: пользователь нажал "+ в команду"

        public void SetPokemonCard(Pokemon pokemon)
        {
            CurrentPokemon = pokemon; // запоминается покемон вот тут
            NameText.Text = pokemon.Name;

            string types = pokemon.Type1;
            if (pokemon.Type2 != null)
            {
                types += "/" + pokemon.Type2;
            }
            TypeText.Text = types;

            HPText.Text = pokemon.HP + " HP";
            AttackText.Text = "ATK: " + pokemon.Attack;
            DefenseText.Text = "DEF: " + pokemon.Defense;
            SpeedText.Text = "SPD: " + pokemon.Speed;

            //загрузка картинки
            if (pokemon.SpriteData != null && pokemon.SpriteData.Length > 0) //проверяю есть ли у покемона сохраненные байты картинки
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit(); //начало инициализации
                    bitmap.StreamSource = new MemoryStream(pokemon.SpriteData); //Uri читал из интернета, MemoryStream — поток в памяти из массива байт
                    bitmap.CacheOption = BitmapCacheOption.OnLoad; //грузит, копирует данные в память сразу после иниц,
                                                                   //закрывает источник после загрузки
                    bitmap.EndInit(); //конец инициализации картинки, создает ее
                    PokemonImage.Source = bitmap;
                }
                catch (Exception)
                {
                    //картинка если не загрузилась то просто пустота будет
                    PokemonImage.Source = null;
                }
            }
            else if (!string.IsNullOrEmpty(pokemon.SpriteUrl)) // если байтов нет(картинок из кэша) — гружу по URL как раньше
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(pokemon.SpriteUrl, UriKind.Absolute); //читаем из инета по url
                    bitmap.CacheOption = BitmapCacheOption.OnLoad; //грузит данные сразу после иниц, закрывает источник после загрузки
                    bitmap.EndInit();
                    PokemonImage.Source = bitmap;
                }
                catch (Exception)
                {
                    //картинка если не загрузилась то просто пустота будет
                    PokemonImage.Source = null;
                }
            }
            
            ApplyTypeColor(pokemon.Type1); //раскрасить картинку
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (AddButtonClicked != null)
            {
                AddButtonClicked(this, CurrentPokemon);
            }
        }

        private static readonly Dictionary<string, Color> TypeColors = new Dictionary<string, Color>
        {
            { "normal", Color.FromRgb(168, 168, 120) }, // серый
            { "fire", Color.FromRgb(240, 128, 48) }, // оранжевый
            { "water", Color.FromRgb(104, 144, 240) }, // синий
            { "electric", Color.FromRgb(248, 208, 48) }, // жёлтый
            { "grass", Color.FromRgb(120, 200, 80) }, // зелёный
            { "ice", Color.FromRgb(152, 216, 216) }, // голубой
            { "fighting", Color.FromRgb(192, 48, 40) }, // красный
            { "poison", Color.FromRgb(160, 64, 160) }, // фиолетовый
            { "ground", Color.FromRgb(224, 192, 104) },// песочный
            { "flying", Color.FromRgb(168, 144, 240) }, // лавандовый
            { "psychic", Color.FromRgb(248, 88, 136) }, // розовый
            { "bug", Color.FromRgb(168, 184, 32) },          // оливковый
            { "rock", Color.FromRgb(184, 160, 56) },         // коричневый
            { "ghost", Color.FromRgb(112, 88, 152) },        // тёмно-фиолетовый
            { "dragon", Color.FromRgb(112, 56, 248) },       // индиго
            { "dark", Color.FromRgb(112, 88, 72) },          // тёмно-коричневый
            { "steel", Color.FromRgb(184, 184, 208) },       // стальной
            { "fairy", Color.FromRgb(238, 153, 172) }        // светло-розовый
        };
        private void ApplyTypeColor(string type)
        {
            if (string.IsNullOrEmpty(type) || !TypeColors.ContainsKey(type)) return;

            Color color = TypeColors[type];
            //пастельный фон: смешиваю цвет типа с белым(50/50)
            byte r = (byte)((color.R + 255) / 2);
            byte g = (byte)((color.G + 255) / 2);
            byte b = (byte)((color.B + 255) / 2);
            Color pastel = Color.FromRgb(r, g, b);

            //фон пастельный, рамки насыщенного цвета типа
            InnerBorder.Background = new SolidColorBrush(pastel);

            InnerBorder.BorderBrush = new SolidColorBrush(color);
            ImageBorder.BorderBrush = new SolidColorBrush(color);
            BorderLine.Background = new SolidColorBrush(color);
        }
    }

}