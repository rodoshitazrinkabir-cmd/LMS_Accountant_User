using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class PasswordForm : Form
{
private int userid;
public PasswordForm(int id) { InitializeComponent(); Theme.Page(this); userid = id; }
private void btnsave_Click(object sender, EventArgs e)
{
    if (txtnewPass.Text.Length < 4) { MessageBox.Show("New password must be at least 4 characters"); return; }
    int n = DB.Run("UPDATE Users SET Password=@a WHERE ID=@b AND Password=@c", txtnewPass.Text, userid, txtoldPass.Text);
    MessageBox.Show(n > 0 ? "Password changed!" : "Old password is wrong");
    if (n > 0) this.Close();
}
}
}
