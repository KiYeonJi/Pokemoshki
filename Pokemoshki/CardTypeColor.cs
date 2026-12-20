using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pokemoshki
{
    public static class CardTypeColor
    {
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
            { "bug", Color.FromRgb(168, 184, 32) }, // оливковый
            { "rock", Color.FromRgb(184, 160, 56) }, // коричневый
            { "ghost", Color.FromRgb(112, 88, 152) }, // тёмно-фиолетовый
            { "dragon", Color.FromRgb(112, 56, 248) }, // индиго
            { "dark", Color.FromRgb(112, 88, 72) }, // тёмно-коричневый
            { "steel", Color.FromRgb(184, 184, 208) }, // стальной
            { "fairy", Color.FromRgb(238, 153, 172) } // светло-розовый
        };
        public static void ApplyTypeColor(Border innerBorder, Border imageBorder, Border borderLine, string type)
        {
            if (string.IsNullOrEmpty(type) || !TypeColors.ContainsKey(type)) return;

            Color color = TypeColors[type];
            //для пастельного оттенка смешиваю цвет типа с белым(50/50)
            byte r = (byte)((color.R + 255) / 2);
            byte g = (byte)((color.G + 255) / 2);
            byte b = (byte)((color.B + 255) / 2);
            Color pastel = Color.FromRgb(r, g, b);

            //фон пастельный, рамки насыщенного цвета типа
            innerBorder.Background = new SolidColorBrush(pastel);
            
            innerBorder.BorderBrush = new SolidColorBrush(color);
            if (imageBorder!=null) imageBorder.BorderBrush = new SolidColorBrush(color);
            if (borderLine != null) borderLine.Background = new SolidColorBrush(color);
        }

    }
}
