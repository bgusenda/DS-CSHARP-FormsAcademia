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
    public partial class FrmStud : Form
    {
        public int idI;
        public List<student> studentsList = new List<student>();
        public FrmStud()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnGoBack_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void Label1_Click(object sender, EventArgs e)
        {
        }

        private void FrmStud_Load(object sender, EventArgs e)
        {

        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            List<string> days = new List<string>();

            foreach (var item in clTraDay.CheckedItems)
            {
                days.Add(item.ToString().Substring(0,3));
            }
            string traDays = $"{days.First()}-{days.Last()}";

            student studentObj = new student(idI, txtName.Text, int.Parse(txtAge.Text), txtEmail.Text, int.Parse(txtNum.Text), traDays, cbFee.GetItemText(cbFee.SelectedItem));
            studentsList.Add(studentObj);

            
            lblShowLast.Text = $"ID: {studentsList.Last().id}\nNome: {studentsList.Last().name}\nIdade: {studentsList.Last().age}\nEmail: {studentsList.Last().email}\nTelefone: {studentsList.Last().phoneNumber}\nDias de Treino: {studentsList.Last().trainingDays}\nPlano: {studentsList.Last().fee}";
            idI++;
        }

        private void LblID_Click(object sender, EventArgs e)
        {

        }

        private void cbLoad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnShowStuds_Click(object sender, EventArgs e)
        {
            
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblNum_Click(object sender, EventArgs e)
        {

        }
    }
    public class student
    {
        public int id { get; }
        public string name { get; }
        public int age { get; }
        public string email { get; }
        public int phoneNumber { get; }
        public string trainingDays { get; }
        public string fee { get; }

        public student(int idS, string nmS, int ageS, string emailS, int pnS, string tdS, string fS)
        {
            id = idS;
            name = nmS;
            age = ageS;
            email = emailS;
            phoneNumber = pnS;
            trainingDays = tdS;
            fee = fS;
        }
    }
}
