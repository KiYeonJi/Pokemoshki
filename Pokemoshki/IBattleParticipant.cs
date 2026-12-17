using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokemoshki
{//пишу интерфейс для того, чтобы каждый наследник покемона(используются в бою),
 //умел возвращать свой множитель роли без лишнего дублирования кода для каждого такого наследника
 //(пришлось бы писать проверку "иф это такой-то наследник, то верни его множитель блабла", а так не надо)
    public interface IBattleParticipant
    {
        double GetRoleMultiplier(); //полимормфизм: в зависимости от типа покемона возвращает разный множитель
    }
}
