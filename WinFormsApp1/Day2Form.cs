using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Day2Form : Form
    {

        public Day2Form()
        {
            InitializeComponent();
            
        }
        public void Solver()
        {
            long totalpt1 = 0;
            long totalpt2 = 0;
            string[] ids = inputTxtBox.Text.Split(',');
            foreach (string range in ids) {
                string[] halves = range.Split("-");
                long start = long.Parse(halves[0]);
                long end = long.Parse(halves[1]);

                for (long id = start; id <= end; id++) {
                    if (IsInvalidpt2(id))
                    {
                        System.Diagnostics.Debug.WriteLine(id);
                        totalpt2 += id;
                    }
                    if (IsInvalidpt1(id)) {
                        totalpt1 += id;
                    }

                }
                part1TxtBox.Text = totalpt1.ToString();
                part2TxtBox.Text = totalpt2.ToString();

            }
            
        }
        public bool IsInvalidpt2(long n)
        {
            string s = n.ToString();
            int L = s.Length;

            
            for (int lenX = 1; lenX <= L / 2; lenX++)
            {
                if (L % lenX != 0)
                    continue; 

                string chunk = s.Substring(0, lenX);

                int repeats = L / lenX;
                StringBuilder sb = new StringBuilder(L);
                for (int i = 0; i < repeats; i++)
                    sb.Append(chunk);

                if (sb.ToString() == s)
                    return true;  
            }

            return false;
        }
        public bool IsInvalidpt1(long n)
        {
            string s = n.ToString();
            if (s.Length % 2 == 1)
                return false;
            int half = s.Length / 2;

            string left = s.Substring(0, half);
            string right = s.Substring(half);

            return left == right;
        }


        private void submitBtn_Click(object sender, EventArgs e)
        {
            Solver();
        }

        private void Day2Form_Load(object sender, EventArgs e)
        {

        }
    }
}
