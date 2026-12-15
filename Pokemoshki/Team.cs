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
        public bool IsFull
        {
            get
            {
                if (myPokemons.Count >= MaxSize)
                {
                    return true;
                }
                return false;
            }
        }

        //копия списка для UI (наружу не отдается сам список тока копия его)
        public List<Pokemon> GetPokemons()
        {
            List<Pokemon> copy = new List<Pokemon>();
            foreach (Pokemon pokemon in myPokemons)
            {
                copy.Add(pokemon);
            }
            return copy;
        }
        public Pokemon GetPokemonAt(int index)
        {
            if (index < 0 || index >= myPokemons.Count)
            {
                return null;
            }
            return myPokemons[index];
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
        public bool Remove(string name)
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
