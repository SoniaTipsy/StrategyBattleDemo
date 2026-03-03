using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class BowStrategy : IWeaponStrategy
{
    public string Attack()
    {
        return "Воїн стріляє з лука! 🏹 Нанесено 18 шкоди.";
    }
}
