using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class Form1 : Form
{
public Form1() { InitializeComponent(); Theme.Login(this); }
private void btnlogin_Click(object sender, EventArgs e)
{
    err1.Text = err2.Text = "";
    if (txtuname.Text == "") err1.Text = "Please enter email!";
    if (txtPass.Text == "") err2.Text = "Please enter password!";
    if (txtuname.Text == "" || txtPass.Text == "") return;
    DataTable dt = DB.Get("SELECT ID,Name FROM Users WHERE Email=@a AND Password=@b AND Role='Accountant'", txtuname.Text, txtPass.Text);
    if (dt.Rows.Count == 0) { MessageBox.Show("Invalid email or password!"); return; }
    MessageBox.Show("Successfully logged in!");
    new Home((int)dt.Rows[0]["ID"], dt.Rows[0]["Name"].ToString()).Show();
    this.Hide();
}
private void btnreg_Click(object sender, EventArgs e) { new Register().ShowDialog(); }
}
}
