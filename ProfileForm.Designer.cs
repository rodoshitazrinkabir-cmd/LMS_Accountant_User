namespace LMS
{
    partial class ProfileForm
    {
        private void InitializeComponent()
        {
            this.lname = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lemail = new System.Windows.Forms.Label();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.lshift = new System.Windows.Forms.Label();
            this.txtshift = new System.Windows.Forms.TextBox();
            this.laddress = new System.Windows.Forms.Label();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.btnupdate = new System.Windows.Forms.Button();
            this.lname.Name = "lname";
            this.lname.Location = new System.Drawing.Point(30, 23);
            this.lname.Size = new System.Drawing.Size(100, 20);
            this.lname.Text = "Name";
            this.Controls.Add(this.lname);
            this.txtname.Name = "txtname";
            this.txtname.Location = new System.Drawing.Point(140, 20);
            this.txtname.Size = new System.Drawing.Size(220, 23);
            this.Controls.Add(this.txtname);
            this.lemail.Name = "lemail";
            this.lemail.Location = new System.Drawing.Point(30, 63);
            this.lemail.Size = new System.Drawing.Size(100, 20);
            this.lemail.Text = "Email";
            this.Controls.Add(this.lemail);
            this.txtemail.Name = "txtemail";
            this.txtemail.Location = new System.Drawing.Point(140, 60);
            this.txtemail.Size = new System.Drawing.Size(220, 23);
            this.Controls.Add(this.txtemail);
            this.lshift.Name = "lshift";
            this.lshift.Location = new System.Drawing.Point(30, 103);
            this.lshift.Size = new System.Drawing.Size(100, 20);
            this.lshift.Text = "Shift";
            this.Controls.Add(this.lshift);
            this.txtshift.Name = "txtshift";
            this.txtshift.Location = new System.Drawing.Point(140, 100);
            this.txtshift.Size = new System.Drawing.Size(220, 23);
            this.Controls.Add(this.txtshift);
            this.laddress.Name = "laddress";
            this.laddress.Location = new System.Drawing.Point(30, 143);
            this.laddress.Size = new System.Drawing.Size(100, 20);
            this.laddress.Text = "Address";
            this.Controls.Add(this.laddress);
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Location = new System.Drawing.Point(140, 140);
            this.txtaddress.Size = new System.Drawing.Size(220, 23);
            this.Controls.Add(this.txtaddress);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Location = new System.Drawing.Point(140, 185);
            this.btnupdate.Size = new System.Drawing.Size(140, 30);
            this.btnupdate.Text = "Update Profile";
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            this.Controls.Add(this.btnupdate);
            this.txtemail.ReadOnly = true;
            this.ClientSize = new System.Drawing.Size(400, 230);
            this.Name = "ProfileForm";
            this.Text = "My Profile";
        }
        private System.Windows.Forms.Label lname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lemail;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.Label lshift;
        private System.Windows.Forms.TextBox txtshift;
        private System.Windows.Forms.Label laddress;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.Button btnupdate;
    }
}
