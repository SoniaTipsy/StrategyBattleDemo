using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StrategyBattleDemo
{
    public partial class MainForm : Form
    {
        private Warrior _warrior;
        public MainForm()
        {
            InitializeComponent();
            InitializeStrategySystem();
        }
        private void InitializeStrategySystem()
        {
            _warrior = new Warrior(new SwordStrategy());

            comboWeapons.SelectedIndex = 0;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void comboWeapons_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboWeapons.SelectedItem.ToString())
            {
                case "Меч":
                    _warrior.SetWeapon(new SwordStrategy());
                    break;

                case "Лук":
                    _warrior.SetWeapon(new BowStrategy());
                    break;

                case "Магія":
                    _warrior.SetWeapon(new MagicStrategy());
                    break;
            }

            txtLog.AppendText("Зброю змінено.\r\n");
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            string result = _warrior.Fight();
            txtLog.AppendText(result + "\r\n");
        }
    }
}
