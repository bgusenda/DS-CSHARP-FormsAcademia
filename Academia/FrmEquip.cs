using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academia
{
    public partial class FrmEquip : Form
    {
        public List<equipment> equipsList = new List<equipment>();
        public FrmEquip()
        {
            InitializeComponent();

            
        }

        private void gbEquip_Enter(object sender, EventArgs e)
        {

        }

        private void btnGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CbLoad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmEquip_Load(object sender, EventArgs e)
        {

        }

        private void cbFuncEquip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGoBack_Click_1(object sender, EventArgs e)
        {
            Close();
        }
        
        private void btnSend_Click(object sender, EventArgs e)
        {
            char size = 'a';

            if (rbSmall.Checked)
            {
                size = char.Parse(rbSmall.Text);
            }
            else if (rbMedium.Checked)
            {
                size = char.Parse(rbMedium.Text);
            }
            else if (rbLarge.Checked)
            {
                size = char.Parse(rbLarge.Text);
            }

            string load = $"{txtMinLoad.Text}-{txtMaxLoad.Text}";
        
            equipment equipObj = new equipment(txtName.Text, cbFunc.GetItemText(cbFunc.SelectedItem), size, float.Parse(txtWeight.Text), int.Parse(txtQuant.Text), load);
            equipsList.Add(equipObj);
            lblShowLast.Text = $"Nome: {equipsList.Last().name}\nFunção: {equipsList.Last().function}\nTamanho: {equipsList.Last().size}\nPeso: {equipsList.Last().weight}\nQuantidade: {equipsList.Last().quantity}\nCarga: {equipsList.Last().load}";

        }
    }
    public class equipment
    {
        public string name { get; }
        public string function { get; }
        public char size { get; }
        public float weight { get; }
        public int quantity { get; }
        public string load { get; }

        public equipment(string nmE, string funcE, char sizeE, float weightE, int quanE, string loadE)
        {
            name = nmE;
            function = funcE;
            size = sizeE;
            weight = weightE;
            quantity = quanE;
            load = loadE;
        }
    }
}
