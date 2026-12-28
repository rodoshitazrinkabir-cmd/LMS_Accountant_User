using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class ProfileForm : Form
{
private int userid;
public ProfileForm(int id)
{
    InitializeComponent(); Theme.Page(this); userid = id;
    DataRow r = DB.Get("SELECT Name,Email,Shift,Address FROM Users WHERE ID=@a", id).Rows[0];
    txtname.Text = r["Name"].ToString(); txtemail.Text = r["Email"].ToString();
    txtshift.Text = r["Shift"].ToString(); txtaddress.Text = r["Address"].ToString();
}
private void btnupdate_Click(object sender, EventArgs e)
{
    if (txtname.Text == "" || txtshift.Text == "" || txtaddress.Text == "") { MessageBox.Show("Please fill all fields"); return; }
    DB.Run("UPDATE Users SET Name=@a,Shift=@b,Address=@c WHERE ID=@d", txtname.Text, txtshift.Text, txtaddress.Text, userid);
    MessageBox.Show("Profile updated!");
}
}
}
