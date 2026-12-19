using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{
    public class Team
    {
        private const int MaxSize = 6; //максимальное колво покемонов в команде
        private List<Pokemon> myPokemons = new List<Pokemon>();

        public event EventHandler TeamUpdated; // событие: команда изменилась (добавили/убрали покемона)
        private void OnTeamUpdated() // метод для вызова события
        {
            if (TeamUpdated != null)
            {
                TeamUpdated(this, EventArgs.Empty);
            }
        }
        
        public int Count
        {
            get
            {
                return myPokemons.Count;
            }
        }

        //копия списка для UI (наружу не отдается ссылка на сам список, тока копия его, чтобы не могли изменить его)
        public List<Pokemon> GetPokemons()
        {
            return myPokemons.ToList(); // через LINQ возвращаю копию списка
        }
        public bool Add(Pokemon pokemon)
        {
            if (pokemon == null)
            {
                return false;
            }
            if (myPokemons.Count >= MaxSize)
            {
                return false;
            }

            myPokemons.Add(pokemon);
            OnTeamUpdated();
            return true;
        }
        public bool Remove(string name) //удаление по имени из тэга кнопки
        {
            for (int i = 0; i < myPokemons.Count; i++)
            {
                if (myPokemons[i].Name == name)
                {
                    myPokemons.RemoveAt(i);
                    OnTeamUpdated();
                    return true;
                }
            }
            return false;
        }

        public void Clear()
        {
            myPokemons.Clear();
            OnTeamUpdated();
        }

    }
}
