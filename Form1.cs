// Smart Student Profile Processor - Windows Forms Application
// Module: SDT621 - Software Design and Testing C#

using System;
using System.Windows.Forms;

namespace StudentFormsApp
{
    public partial class Form1 : Form
    {
        // Global variable
        private int profilesProcessed = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            rtbOutput.Clear();

            string name    = txtName.Text.Trim();
            string ageText = txtAge.Text.Trim();
            string email   = txtEmail.Text.Trim();
            string course  = txtCourse.Text.Trim();
            string mathTxt = txtMath.Text.Trim();
            string engTxt  = txtEnglish.Text.Trim();
            string itTxt   = txtIT.Text.Trim();

            if (!ValidateInputs(name, ageText, email, course, mathTxt, engTxt, itTxt,
                                out int age, out double math, out double english, out double it))
                return;

            double average   = CalculateAverage(math, english, it);
            string grade     = DetermineGrade(average);
            string readiness = DetermineReadiness(average, age);
            int    yob       = DateTime.Now.Year - age;

            profilesProcessed++;
            lblCounter.Text = $"Profiles processed: {profilesProcessed}";

            rtbOutput.AppendText("--- Student Report ---\r\n");
            rtbOutput.AppendText($"Name          : {name}\r\n");
            rtbOutput.AppendText($"Age           : {age}\r\n");
            rtbOutput.AppendText($"Year of Birth : {yob}\r\n");
            rtbOutput.AppendText($"Email         : {email}\r\n");
            rtbOutput.AppendText($"Course        : {course}\r\n");
            rtbOutput.AppendText($"Mathematics   : {math:F1}%\r\n");
            rtbOutput.AppendText($"English       : {english:F1}%\r\n");
            rtbOutput.AppendText($"IT            : {it:F1}%\r\n");
            rtbOutput.AppendText($"Average       : {average:F2}%\r\n");
            rtbOutput.AppendText($"Grade         : {grade}\r\n");
            rtbOutput.AppendText($"Readiness     : {readiness}\r\n");
            rtbOutput.AppendText("----------------------\r\n");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtAge.Clear();
            txtEmail.Clear();
            txtCourse.Clear();
            txtMath.Clear();
            txtEnglish.Clear();
            txtIT.Clear();
            rtbOutput.Clear();
        }

        // Validation
        private bool ValidateInputs(
            string name, string ageText, string email, string course,
            string mathTxt, string engTxt, string itTxt,
            out int age, out double math, out double english, out double it)
        {
            age = 0; math = 0; english = 0; it = 0;

            if (string.IsNullOrWhiteSpace(name))
            { MessageBox.Show("Name cannot be empty."); return false; }

            if (!int.TryParse(ageText, out age) || age < 15 || age > 60)
            { MessageBox.Show("Age must be between 15 and 60."); return false; }

            if (!email.Contains("@") || !email.Contains(".") || email.Length < 6)
            { MessageBox.Show("Please enter a valid email address."); return false; }

            if (string.IsNullOrWhiteSpace(course))
            { MessageBox.Show("Course cannot be empty."); return false; }

            if (!double.TryParse(mathTxt, out math) || math < 0 || math > 100)
            { MessageBox.Show("Mathematics score must be between 0 and 100."); return false; }

            if (!double.TryParse(engTxt, out english) || english < 0 || english > 100)
            { MessageBox.Show("English score must be between 0 and 100."); return false; }

            if (!double.TryParse(itTxt, out it) || it < 0 || it > 100)
            { MessageBox.Show("IT score must be between 0 and 100."); return false; }

            return true;
        }

        // Calculate average of three scores
        private double CalculateAverage(double s1, double s2, double s3)
            => (s1 + s2 + s3) / 3.0;

        // Overload: calculate average of two scores
        private double CalculateAverage(double s1, double s2)
            => (s1 + s2) / 2.0;

        private string DetermineGrade(double average)
        {
            if (average >= 80) return "Distinction";
            if (average >= 70) return "Merit";
            if (average >= 60) return "Pass";
            if (average >= 50) return "Satisfactory";
            return "Needs Improvement";
        }

        private string DetermineReadiness(double average, int age)
        {
            // Type casting
            int band = (int)(average / 10);

            if (average >= 70 && age >= 18) return "Ready";
            if (average >= 50 && age >= 16) return "Partially Ready";
            return "Not Ready";
        }
    }
}
