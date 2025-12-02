using System.Diagnostics;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void Convert()
        {
            string convertedString = inputTxtBox.Text;

            string[] words = convertedString.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries);

            int position = 50; //dial starts at 50
            int hitZeroCount = 0;
            int crossedZeroCount = 0;

            foreach (string word in words)
            {
                char first = word[0];//checks first character for R or L
                int steps = int.Parse(word.Substring(1));//checks the rest of the word after first character
                int stepfirst = (first == 'R') ? 1 : -1;

                
                for (int i = 0; i < steps; i++)
                {
                    position = (position + stepfirst + 100) % 100;

                    if (position == 0)
                    {
                        crossedZeroCount++;
                    }
                }

                if (position == 0)
                {
                    hitZeroCount++;
                }
            }
            resultTxtBox.Text = hitZeroCount.ToString();
            Password2Box.Text = crossedZeroCount.ToString();

        }
private void solveBtn_Click(object sender, EventArgs e)
        {
            Convert();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
