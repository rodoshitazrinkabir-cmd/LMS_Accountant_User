namespace LMS
{
    partial class Form1
    {
        private void InitializeComponent()
        {
            this.lbltxtuname = new System.Windows.Forms.Label();
            this.txtuname = new System.Windows.Forms.TextBox();
            this.lbltxtPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.err1 = new System.Windows.Forms.Label();
            this.err2 = new System.Windows.Forms.Label();
            this.btnlogin = new System.Windows.Forms.Button();
            this.btnreg = new System.Windows.Forms.Button();
            this.lbltxtuname.Name = "lbltxtuname";
            this.lbltxtuname.Location = new System.Drawing.Point(20, 33);
            this.lbltxtuname.Size = new System.Drawing.Size(100, 20);
            this.lbltxtuname.Text = "Email";
            this.Controls.Add(this.lbltxtuname);
            this.txtuname.Name = "txtuname";
            this.txtuname.Location = new System.Drawing.Point(130, 30);
            this.txtuname.Size = new System.Drawing.Size(200, 23);
            this.Controls.Add(this.txtuname);
            this.lbltxtPass.Name = "lbltxtPass";
            this.lbltxtPass.Location = new System.Drawing.Point(20, 88);
            this.lbltxtPass.Size = new System.Drawing.Size(100, 20);
            this.lbltxtPass.Text = "Password";
            this.Controls.Add(this.lbltxtPass);
            this.txtPass.Name = "txtPass";
            this.txtPass.Location = new System.Drawing.Point(130, 85);
            this.txtPass.Size = new System.Drawing.Size(200, 23);
            this.txtPass.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtPass);
            this.err1.Name = "err1";
            this.err1.Location = new System.Drawing.Point(130, 57);
            this.err1.Size = new System.Drawing.Size(220, 20);
            this.err1.ForeColor = System.Drawing.Color.Red;
            this.Controls.Add(this.err1);
            this.err2.Name = "err2";
            this.err2.Location = new System.Drawing.Point(130, 112);
            this.err2.Size = new System.Drawing.Size(220, 20);
            this.err2.ForeColor = System.Drawing.Color.Red;
            this.Controls.Add(this.err2);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Location = new System.Drawing.Point(130, 145);
            this.btnlogin.Size = new System.Drawing.Size(90, 30);
            this.btnlogin.Text = "Login";
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            this.Controls.Add(this.btnlogin);
            this.btnreg.Name = "btnreg";
            this.btnreg.Location = new System.Drawing.Point(230, 145);
            this.btnreg.Size = new System.Drawing.Size(100, 30);
            this.btnreg.Text = "Registration";
            this.btnreg.Click += new System.EventHandler(this.btnreg_Click);
            this.Controls.Add(this.btnreg);
            this.ClientSize = new System.Drawing.Size(380, 230);
            this.Name = "Form1";
            this.Text = "Accountant Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
        private System.Windows.Forms.Label lbltxtuname;
private System.Windows.Forms.TextBox txtuname;
private System.Windows.Forms.Label lbltxtPass;
private System.Windows.Forms.TextBox txtPass;
private System.Windows.Forms.Label err1;
private System.Windows.Forms.Label err2;
private System.Windows.Forms.Button btnlogin;
private System.Windows.Forms.Button btnreg;
    }
}
