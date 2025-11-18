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
    public partial class FormScoring : Form
    {
        public FormScoring()
        {
            InitializeComponent();
        }

        private void FormScoring_Load(object sender, EventArgs e)
        {
            StreamReader fileScoring = new StreamReader("saves/scoring.txt");
            while (!fileScoring.EndOfStream)
            { 
                string line = fileScoring.ReadLine();   
                listBoxScoring.Items.Add(line);
            }
            fileScoring.Close();
        }
    }
}
