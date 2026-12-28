namespace LMS
{
    partial class PasswordForm
    {
        private void InitializeComponent()
        {
            this.lbltxtoldPass = new System.Windows.Forms.Label();
            this.txtoldPass = new System.Windows.Forms.TextBox();
            this.lbltxtnewPass = new System.Windows.Forms.Label();
            this.txtnewPass = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.lbltxtoldPass.Name = "lbltxtoldPass";
            this.lbltxtoldPass.Location = new System.Drawing.Point(20, 23);
            this.lbltxtoldPass.Size = new System.Drawing.Size(100, 20);
            this.lbltxtoldPass.Text = "Old Password";
            this.Controls.Add(this.lbltxtoldPass);
            this.txtoldPass.Name = "txtoldPass";
            this.txtoldPass.Location = new System.Drawing.Point(130, 20);
            this.txtoldPass.Size = new System.Drawing.Size(200, 23);
            this.txtoldPass.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtoldPass);
            this.lbltxtnewPass.Name = "lbltxtnewPass";
            this.lbltxtnewPass.Location = new System.Drawing.Point(20, 58);
            this.lbltxtnewPass.Size = new System.Drawing.Size(100, 20);
            this.lbltxtnewPass.Text = "New Password";
            this.Controls.Add(this.lbltxtnewPass);
            this.txtnewPass.Name = "txtnewPass";
            this.txtnewPass.Location = new System.Drawing.Point(130, 55);
            this.txtnewPass.Size = new System.Drawing.Size(200, 23);
            this.txtnewPass.UseSystemPasswordChar = true;
            this.Controls.Add(this.txtnewPass);
            this.btnsave.Name = "btnsave";
            this.btnsave.Location = new System.Drawing.Point(130, 100);
            this.btnsave.Size = new System.Drawing.Size(100, 30);
            this.btnsave.Text = "Save";
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            this.Controls.Add(this.btnsave);
            this.ClientSize = new System.Drawing.Size(380, 160);
            this.Name = "PasswordForm";
            this.Text = "Change Password";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
        private System.Windows.Forms.Label lbltxtoldPass;
private System.Windows.Forms.TextBox txtoldPass;
private System.Windows.Forms.Label lbltxtnewPass;
private System.Windows.Forms.TextBox txtnewPass;
private System.Windows.Forms.Button btnsave;
    }
}
