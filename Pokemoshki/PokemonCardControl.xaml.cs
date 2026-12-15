using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Pokemoshki
{
    public partial class PokemonCardControl : UserControl
    {
        public PokemonCardControl()
        {
            InitializeComponent();
        }
        
        public Pokemon CurrentPokemon { get; private set; } // поле для хранения текущего покемона, чтобы добавлять его в команду
        
        public event EventHandler<Pokemon> AddButtonClicked; // событие: пользователь нажал "+ В команду"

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

            if (!string.IsNullOrEmpty(pokemon.SpriteUrl))
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(pokemon.SpriteUrl, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    PokemonImage.Source = bitmap;
                }
                catch (Exception)
                {
                    //картинка если не загрузилась то просто пустота будет
                    PokemonImage.Source = null;
                }
            }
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