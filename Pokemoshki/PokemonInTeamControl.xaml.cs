using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pokemoshki
{
    public partial class PokemonInTeamControl : UserControl
    {
        public PokemonInTeamControl()
        {
            InitializeComponent();
        }
        public bool HideRemoveButton { get; set; } // свойство-флаг для скрытия кнопки удалить с карточек в 3 вкладке

        public event EventHandler<string> RemoveButtonClicked; // событие: нажали "удалить"

        public void SetPokemonCard(Pokemon pokemon, bool hideRemoveButton = false) //по умолчанию false, чтобы кнопка была видна,
                                                                                   //если значение не передали при вызове
        {
            HideRemoveButton = hideRemoveButton;

            if (pokemon == null)
            {
                //пустой слот если покемона нет
                EmptySlotBorder.Visibility = Visibility.Visible;
                FilledSlotBorder.Visibility = Visibility.Collapsed;
            }
            else
            {
                //слот с покемоном если есть
                EmptySlotBorder.Visibility = Visibility.Collapsed;
                FilledSlotBorder.Visibility = Visibility.Visible;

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
                RemoveButton.Tag = pokemon.Name; // сохранение имени покемона в тэг кнопки для обработчика
            }
            
            if (RemoveButton != null)
            {
                if (hideRemoveButton) RemoveButton.Visibility = Visibility.Collapsed;
                else RemoveButton.Visibility = Visibility.Visible;
            }

        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string name = (string)button.Tag;

            if (RemoveButtonClicked != null)
            {
                RemoveButtonClicked(this, name);
            }
        }
    }
}
