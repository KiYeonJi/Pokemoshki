using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{//пишу интерфейс для того, чтобы каждый наследник покемона(используются в бою)
 //умел возвращать свой множитель роли без лишнего дублирования кода для каждого такого наследника
 //(пришлось бы писать проверку "иф это такой-то наследник, то верни именно его множитель блабла", а так не надо).
 //Ну и типы и бст у всех должны быть
    public interface IBattleParticipant
    {
        string Type1 { get; }
        string Type2 { get; }
        int BST { get; }
        string Name { get; }
        double GetRoleMultiplier(); //полимормфизм: в зависимости от типа покемона возвращает разный множитель
    }
}
