using System.Windows.Forms;

namespace GradeSystem
{
    partial class Form1
    {
        private GroupBox gbClass, gbLab, gbQuiz, gbLabExam, gbWritten;
        private TextBox txtPrelim, txtMidterm, txtFinals, txtFinalGrade;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Grade Computation System";
            this.Size = new System.Drawing.Size(900, 700);
            this.AutoScroll = true;

            int y = 20;

            Label title = new Label();
            title.Text = "PRELIM";
            title.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            title.Location = new System.Drawing.Point(20, y);
            this.Controls.Add(title);

            y += 40;

            gbClass = CreateGroup("Class Performance (10%)",
                new string[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" },
                20, y);

            gbLab = CreateGroup("Laboratory (10%)",
                new string[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" },
                450, y);

            y += 200;

            gbQuiz = CreateGroup("Quizzes (20%)",
                new string[] { "Quiz 1", "Quiz 2", "Quiz 3" },
                20, y);

            gbLabExam = CreateGroup("Lab Exam (20%)",
                new string[] { "Lab Exam 1", "Lab Exam 2" },
                450, y);

            y += 150;

            gbWritten = CreateGroup("Written Exam (40%)",
                new string[] { "Midterm Exam" },
                20, y);

            this.Controls.Add(gbClass);
            this.Controls.Add(gbLab);
            this.Controls.Add(gbQuiz);
            this.Controls.Add(gbLabExam);
            this.Controls.Add(gbWritten);

        
            Button btnCompute = new Button() { Text = "Compute", Location = new System.Drawing.Point(50, y + 120) };
            Button btnClear = new Button() { Text = "Clear", Location = new System.Drawing.Point(150, y + 120) };
            Button btnExit = new Button() { Text = "Exit", Location = new System.Drawing.Point(250, y + 120) };

            btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            btnClear.Click += new System.EventHandler(this.btnClear_Click);
            btnExit.Click += new System.EventHandler(this.btnExit_Click);

            this.Controls.Add(btnCompute);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnExit);

        
            txtPrelim = new TextBox() { Location = new System.Drawing.Point(50, y + 170), Width = 100 };
            txtMidterm = new TextBox() { Location = new System.Drawing.Point(180, y + 170), Width = 100 };
            txtFinals = new TextBox() { Location = new System.Drawing.Point(310, y + 170), Width = 100 };
            txtFinalGrade = new TextBox() { Location = new System.Drawing.Point(440, y + 170), Width = 120 };

            this.Controls.Add(txtPrelim);
            this.Controls.Add(txtMidterm);
            this.Controls.Add(txtFinals);
            this.Controls.Add(txtFinalGrade);

            this.ResumeLayout(false);
        }

        private GroupBox CreateGroup(string title, string[] items, int x, int y)
        {
            GroupBox gb = new GroupBox();
            gb.Text = title;
            gb.Location = new System.Drawing.Point(x, y);
            gb.Size = new System.Drawing.Size(350, items.Length * 30 + 40);

            for (int i = 0; i < items.Length; i++)
            {
                Label lbl = new Label()
                {
                    Text = items[i],
                    Location = new System.Drawing.Point(10, 25 + i * 25),
                    Width = 120
                };

                TextBox score = new TextBox()
                {
                    Location = new System.Drawing.Point(140, 20 + i * 25),
                    Width = 60
                };

                TextBox total = new TextBox()
                {
                    Location = new System.Drawing.Point(210, 20 + i * 25),
                    Width = 60
                };

                gb.Controls.Add(lbl);
                gb.Controls.Add(score);
                gb.Controls.Add(total);
            }

            this.Controls.Add(gb);
            return gb;
        }
    }
}