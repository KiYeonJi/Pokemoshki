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

            CardTypeColor.ApplyTypeColor(InnerBorder, ImageBorder, BorderLine, pokemon.Type1); //раскрасить картинку
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (AddButtonClicked != null)
            {
                AddButtonClicked(this, CurrentPokemon);
            }
        }

        
    }

}