namespace StudentFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label       lblTitle;
        private System.Windows.Forms.Label       lblName, lblAge, lblEmail, lblCourse;
        private System.Windows.Forms.Label       lblMath, lblEnglish, lblIT;
        private System.Windows.Forms.Label       lblCounter;
        private System.Windows.Forms.TextBox     txtName, txtAge, txtEmail, txtCourse;
        private System.Windows.Forms.TextBox     txtMath, txtEnglish, txtIT;
        private System.Windows.Forms.Button      btnProcess, btnClear;
        private System.Windows.Forms.RichTextBox rtbOutput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label MakeLabel(string text, int x, int y)
        {
            return new System.Windows.Forms.Label
            {
                Text      = text,
                Location  = new System.Drawing.Point(x, y),
                Size      = new System.Drawing.Size(135, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
        }

        private System.Windows.Forms.TextBox MakeTextBox(int x, int y, int w = 160)
        {
            return new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(x, y),
                Size     = new System.Drawing.Size(w, 24)
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form
            this.Text          = "Smart Student Profile Processor";
            this.ClientSize    = new System.Drawing.Size(700, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font          = new System.Drawing.Font("Segoe UI", 9.5f);

            // Title
            lblTitle           = new System.Windows.Forms.Label();
            lblTitle.Text      = "Smart Student Profile Processor";
            lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            lblTitle.Location  = new System.Drawing.Point(10, 10);
            lblTitle.Size      = new System.Drawing.Size(680, 30);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Input fields
            int lx = 15, tx = 155;

            lblName    = MakeLabel("Full Name:",       lx, 55);
            txtName    = MakeTextBox(tx, 53, 180);

            lblAge     = MakeLabel("Age:",             lx, 95);
            txtAge     = MakeTextBox(tx, 93, 60);

            lblEmail   = MakeLabel("Email:",           lx, 135);
            txtEmail   = MakeTextBox(tx, 133, 180);

            lblCourse  = MakeLabel("Course:",          lx, 175);
            txtCourse  = MakeTextBox(tx, 173, 180);

            lblMath    = MakeLabel("Mathematics (%):", lx, 225);
            txtMath    = MakeTextBox(tx, 223, 60);

            lblEnglish = MakeLabel("English (%):",     lx, 265);
            txtEnglish = MakeTextBox(tx, 263, 60);

            lblIT      = MakeLabel("IT (%):",          lx, 305);
            txtIT      = MakeTextBox(tx, 303, 60);

            // Buttons
            btnProcess          = new System.Windows.Forms.Button();
            btnProcess.Text     = "Process Profile";
            btnProcess.Location = new System.Drawing.Point(lx, 350);
            btnProcess.Size     = new System.Drawing.Size(140, 30);
            btnProcess.Click   += new System.EventHandler(this.btnProcess_Click);

            btnClear          = new System.Windows.Forms.Button();
            btnClear.Text     = "Clear";
            btnClear.Location = new System.Drawing.Point(165, 350);
            btnClear.Size     = new System.Drawing.Size(80, 30);
            btnClear.Click   += new System.EventHandler(this.btnClear_Click);

            // Counter label
            lblCounter          = new System.Windows.Forms.Label();
            lblCounter.Text     = "Profiles processed: 0";
            lblCounter.Location = new System.Drawing.Point(lx, 470);
            lblCounter.Size     = new System.Drawing.Size(200, 22);

            // Output box
            rtbOutput             = new System.Windows.Forms.RichTextBox();
            rtbOutput.Location    = new System.Drawing.Point(360, 55);
            rtbOutput.Size        = new System.Drawing.Size(325, 440);
            rtbOutput.Font        = new System.Drawing.Font("Consolas", 9.5f);
            rtbOutput.ReadOnly    = true;
            rtbOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            rtbOutput.ScrollBars  = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle,
                lblName,    txtName,
                lblAge,     txtAge,
                lblEmail,   txtEmail,
                lblCourse,  txtCourse,
                lblMath,    txtMath,
                lblEnglish, txtEnglish,
                lblIT,      txtIT,
                btnProcess, btnClear,
                lblCounter,
                rtbOutput
            });

            this.ResumeLayout(false);
        }
    }
}
