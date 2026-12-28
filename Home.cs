using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class Home : Form
{
private int userid;
public Home(int id, string name) { InitializeComponent(); userid = id; Theme.Dashboard(this, lblwelcome, lblstat, "btnfine","btnpay","btnmember","btnnotice","btnprofile","btnpass","btnlogout"); lblwelcome.Text = "Welcome, " + name; }
private void Stats()
{
    DataRow r = DB.Get("SELECT (SELECT ISNULL(SUM(Amount),0) FROM Payments),(SELECT ISNULL(SUM(Fine),0) FROM Issues WHERE ID NOT IN (SELECT IssueID FROM Payments WHERE IssueID IS NOT NULL)),(SELECT COUNT(*) FROM Members),(SELECT COUNT(*) FROM Notices)").Rows[0];
    Theme.Card(this, 0, "Total Income (Tk)", r[0]); Theme.Card(this, 1, "Unpaid Fine (Tk)", r[1]); Theme.Card(this, 2, "Members", r[2]); Theme.Card(this, 3, "Notices", r[3]);
}
private void Home_Load(object sender, EventArgs e) { Stats(); }
private void Home_FormClosed(object sender, FormClosedEventArgs e) { Application.Exit(); }
private void btnlogout_Click(object sender, EventArgs e) { new Form1().Show(); this.Hide(); }
private void btnfine_Click(object sender, EventArgs e) { new FineForm().ShowDialog(); Stats(); }
private void btnpay_Click(object sender, EventArgs e) { new PaymentForm().ShowDialog(); Stats(); }
private void btnmember_Click(object sender, EventArgs e) { new ListForm("Members", "SELECT * FROM Members").ShowDialog(); }
private void btnnotice_Click(object sender, EventArgs e) { new ListForm("Notices", "SELECT * FROM Notices ORDER BY NoticeDate DESC").ShowDialog(); }
private void btnprofile_Click(object sender, EventArgs e) { new ProfileForm(userid).ShowDialog(); }
private void btnpass_Click(object sender, EventArgs e) { new PasswordForm(userid).ShowDialog(); }
}
}
