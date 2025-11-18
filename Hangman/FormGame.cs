using System;
using System.IO;
using System.Windows.Forms;

namespace Hangman
{
    public partial class FormGame : Form
    {
        string[] words = {"чукча", "крокодил", "облако", "карта", "коллоквиум", "каникулы", "стул", "морг"};
        string secretWord = null;
        Random rnd = new Random();

        //string secretWord = "чукча";
        string templateWord = "";

        int countError = 0;

        string[] getWordsFromFile(string fileName)
        { 
            StreamReader reader = new StreamReader(fileName);
            int n = Convert.ToInt32(reader.ReadLine());
            string[] words = new string[n];
            for (int i = 0; i < n; i++)
            {
                words[i] = reader.ReadLine();
            }
            reader.Close();
            return words;
        }
        string getRandomWord()
        { 
            
            int ind = rnd.Next(words.Length);
            return words[ind];
        }
        string createTemplate(string word)
        { 
            int lengthWord = word.Length;
            string template = string.Empty;
            for (int i = 0; i < lengthWord; i++)
            {
                template += "*";
            }
            return template;
        }

        public FormGame()
        {
            InitializeComponent();
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
            NewGame("dicts/fruits.txt");
        }

        void NewGame(string fileName)
        {
            words = getWordsFromFile(fileName);
            secretWord = getRandomWord();
            MessageBox.Show(secretWord);
            templateWord = createTemplate(secretWord);
            labelSecretWord.Text = templateWord;
            this.Text = $"Висилица ({fileName})";
        }

        string checkLetter(char letter, string word, string template)
        {
            string newTemplate = "";
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == letter)
                {
                    newTemplate += letter;
                }
                else 
                {
                    newTemplate += template[i];
                }
              }
            return newTemplate;
        }

        private void buttonCheckLetter_Click(object sender, EventArgs e)
        {
            string newTemplateWord = checkLetter(textBoxLetter.Text[0], secretWord, templateWord);
            if (templateWord == newTemplateWord)
            {
                countError++;
                if (countError > 9)
                {
                    MessageBox.Show("Вы проиграли");
                }
                else
                {
                    string fileName = "images/p" + countError.ToString() + ".png";
                    pictureBoxgallows.Load(fileName);
                    MessageBox.Show("Нет такой буквы");
                }
            }
            else
            { 
                templateWord = newTemplateWord;
               
                labelSecretWord.Text = templateWord;
                if (templateWord == secretWord)
                {
                    FormInputName formResult = new FormInputName();
                    formResult.correctWord = secretWord;
                    formResult.ShowDialog();
                }
            }
        }

        private void toolStripMenuIGetTheme_Click(object sender, EventArgs e)
        {
            if (openFileDialogTheme.ShowDialog(this) == DialogResult.OK)
            {
                NewGame(openFileDialogTheme.FileName);
            }
        }

       
        private void FormGame_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void toolStripMenuItemAbout_Click(object sender, EventArgs e)
        {
            FormAbout form = new FormAbout();
            form.ShowDialog();
        }

        private void ToolStripMenuItemShowScoring_Click(object sender, EventArgs e)
        {
            FormScoring form = new FormScoring();  
            form.ShowDialog();
        }
    }
}
