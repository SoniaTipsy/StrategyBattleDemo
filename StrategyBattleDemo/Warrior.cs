using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Warrior
{
    private IWeaponStrategy _weapon;

    public Warrior(IWeaponStrategy weapon)
    {
        _weapon = weapon;
    }

    public void SetWeapon(IWeaponStrategy weapon)
    {
        _weapon = weapon;
    }

    public string Fight()
    {
        return _weapon.Attack();
    }
}
