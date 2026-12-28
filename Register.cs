using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class Register : Form
{
public Register() { InitializeComponent(); Theme.Page(this); }
private void btnsignup_Click(object sender, EventArgs e)
{
    string msg = "", gender = rbmale.Checked ? "Male" : rbfemale.Checked ? "Female" : "", degree = "";
    if (cbhsc.Checked) degree += "HSC ";
    if (cbbsc.Checked) degree += "BSc ";
    if (cbmsc.Checked) degree += "MSc ";
    if (txtname.Text == "") msg += "Please enter name\n";
    if (!txtemail.Text.Contains("@")) msg += "Please enter valid email\n";
    if (txtPass.Text.Length < 4) msg += "Password must be at least 4 characters\n";
    if (dtp.Value.Date >= DateTime.Today) msg += "Please enter date of birth\n";
    if (gender == "" || degree == "") msg += "Please select gender and degree\n";
    if (cmbshift.Text == "" || txtaddress.Text == "") msg += "Please select shift and enter address";
    err.Text = msg;
    if (msg != "") return;
    if (DB.Get("SELECT ID FROM Users WHERE Email=@a", txtemail.Text).Rows.Count > 0) { err.Text = "Email already registered"; return; }
    DB.Run("INSERT INTO Users(Name,Email,Password,DOB,Gender,Degree,Shift,Address,Role) VALUES(@a,@b,@c,@d,@e,@f,@g,@h,'Accountant')",
        txtname.Text, txtemail.Text, txtPass.Text, dtp.Value.Date, gender, degree, cmbshift.Text, txtaddress.Text);
    MessageBox.Show("Registration successful!");
    this.Close();
}
}
}
