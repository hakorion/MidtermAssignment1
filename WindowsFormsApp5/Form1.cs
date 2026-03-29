using System;
using System.Linq;
using System.Windows.Forms;

namespace GradeSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double ComputePercentage(double score, double total)
        {
            return (score / total) * 60 + 40;
        }

        private double ComputeGroup(GroupBox gb)
        {
            var txts = gb.Controls.OfType<TextBox>().ToList();
            double sum = 0;
            int count = 0;

            for (int i = 0; i < txts.Count; i += 2)
            {
                double score = double.Parse(txts[i].Text);
                double total = double.Parse(txts[i + 1].Text);

               
                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than total.");
                    return 0;
                }
                if (score < 0 || total <= 0)
                {
                    MessageBox.Show("Invalid values.");
                    return 0;
                }

                sum += ComputePercentage(score, total);
                count++;
            }

            return sum / count;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double cp = ComputeGroup(gbClass);
                double lab = ComputeGroup(gbLab);
                double quiz = ComputeGroup(gbQuiz);
                double labExam = ComputeGroup(gbLabExam);
                double written = ComputeGroup(gbWritten);

                double prelim =
                    (cp * 0.10) +
                    (lab * 0.10) +
                    (quiz * 0.20) +
                    (labExam * 0.20) +
                    (written * 0.40);

                double midterm = prelim;

                double finals =
                    (cp * 0.05) +
                    (lab * 0.10) +
                    (quiz * 0.20) +
                    (cp * 0.25) +
                    (written * 0.40);

                double finalGrade =
                    (prelim * 0.33) +
                    (midterm * 0.33) +
                    (finals * 0.33);

                txtPrelim.Text = prelim.ToString("F2");
                txtMidterm.Text = midterm.ToString("F2");
                txtFinals.Text = finals.ToString("F2");
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter valid numbers only.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll(this);
        }

        private void ClearAll(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox) c.Text = "";
                else ClearAll(c);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}