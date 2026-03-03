using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SwordStrategy : IWeaponStrategy
{
    public string Attack()
    {
        return "Воїн атакує мечем! ⚔ Нанесено 25 шкоди.";
    }
}
