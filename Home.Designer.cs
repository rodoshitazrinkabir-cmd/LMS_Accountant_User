namespace LMS
{
    partial class Home
    {
        private void InitializeComponent()
        {
            this.lblwelcome = new System.Windows.Forms.Label();
            this.lblstat = new System.Windows.Forms.Label();
            this.btnfine = new System.Windows.Forms.Button();
            this.btnpay = new System.Windows.Forms.Button();
            this.btnmember = new System.Windows.Forms.Button();
            this.btnnotice = new System.Windows.Forms.Button();
            this.btnprofile = new System.Windows.Forms.Button();
            this.btnpass = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.lblwelcome.Name = "lblwelcome";
            this.lblwelcome.Location = new System.Drawing.Point(20, 10);
            this.lblwelcome.Size = new System.Drawing.Size(300, 20);
            this.Controls.Add(this.lblwelcome);
            this.lblstat.Name = "lblstat";
            this.lblstat.Location = new System.Drawing.Point(20, 40);
            this.lblstat.Size = new System.Drawing.Size(300, 20);
            this.Controls.Add(this.lblstat);
            this.btnfine.Name = "btnfine";
            this.btnfine.Location = new System.Drawing.Point(20, 70);
            this.btnfine.Size = new System.Drawing.Size(160, 30);
            this.btnfine.Text = "Fines";
            this.btnfine.Click += new System.EventHandler(this.btnfine_Click);
            this.Controls.Add(this.btnfine);
            this.btnpay.Name = "btnpay";
            this.btnpay.Location = new System.Drawing.Point(20, 105);
            this.btnpay.Size = new System.Drawing.Size(160, 30);
            this.btnpay.Text = "Payments / Income";
            this.btnpay.Click += new System.EventHandler(this.btnpay_Click);
            this.Controls.Add(this.btnpay);
            this.btnmember.Name = "btnmember";
            this.btnmember.Location = new System.Drawing.Point(20, 140);
            this.btnmember.Size = new System.Drawing.Size(160, 30);
            this.btnmember.Text = "View Member";
            this.btnmember.Click += new System.EventHandler(this.btnmember_Click);
            this.Controls.Add(this.btnmember);
            this.btnnotice.Name = "btnnotice";
            this.btnnotice.Location = new System.Drawing.Point(20, 175);
            this.btnnotice.Size = new System.Drawing.Size(160, 30);
            this.btnnotice.Text = "View Notice";
            this.btnnotice.Click += new System.EventHandler(this.btnnotice_Click);
            this.Controls.Add(this.btnnotice);
            this.btnprofile.Name = "btnprofile";
            this.btnprofile.Location = new System.Drawing.Point(20, 210);
            this.btnprofile.Size = new System.Drawing.Size(160, 30);
            this.btnprofile.Text = "My Profile";
            this.btnprofile.Click += new System.EventHandler(this.btnprofile_Click);
            this.Controls.Add(this.btnprofile);
            this.btnpass.Name = "btnpass";
            this.btnpass.Location = new System.Drawing.Point(20, 245);
            this.btnpass.Size = new System.Drawing.Size(160, 30);
            this.btnpass.Text = "Change Password";
            this.btnpass.Click += new System.EventHandler(this.btnpass_Click);
            this.Controls.Add(this.btnpass);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Location = new System.Drawing.Point(20, 280);
            this.btnlogout.Size = new System.Drawing.Size(160, 30);
            this.btnlogout.Text = "Logout";
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            this.Controls.Add(this.btnlogout);
            this.Load += new System.EventHandler(this.Home_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Home_FormClosed);
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Name = "Home";
            this.Text = "Accountant Dashboard";
        }
        private System.Windows.Forms.Label lblwelcome;
        private System.Windows.Forms.Label lblstat;
        private System.Windows.Forms.Button btnfine;
        private System.Windows.Forms.Button btnpay;
        private System.Windows.Forms.Button btnmember;
        private System.Windows.Forms.Button btnnotice;
        private System.Windows.Forms.Button btnprofile;
        private System.Windows.Forms.Button btnpass;
        private System.Windows.Forms.Button btnlogout;
    }
}
