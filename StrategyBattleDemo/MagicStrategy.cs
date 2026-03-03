using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MagicStrategy : IWeaponStrategy
{
    public string Attack()
    {
        return "Воїн використовує магію! 🔥 Нанесено 40 шкоди.";
    }
}