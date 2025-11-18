using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hangman
{
    public partial class FormInputName : Form
    {
        public string correctWord = "проверка";
        string name;

        public FormInputName()
        {
            InitializeComponent();
        }
        void saveScoring()
        {
            StreamWriter writer = new StreamWriter("saves/scoring.txt", true);
            writer.WriteLine($"{DateTime.Now.ToString()} {name} {correctWord} ");
            writer.Close();
        }
        private void buttonInputName_Click(object sender, EventArgs e)
        {
            name = textBoxName.Text;
            saveScoring();
            this.Close();
        }
    }
}
