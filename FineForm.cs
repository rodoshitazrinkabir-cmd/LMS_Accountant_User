using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class FineForm : Form
{
public FineForm() { InitializeComponent(); Theme.Page(this); }
private void ShowData()
{
    dgv.DataSource = DB.Get("SELECT i.ID,m.Name,b.Title,i.ReturnDate,i.Fine,CASE WHEN p.ID IS NULL THEN 'Unpaid' ELSE 'Paid' END AS Status FROM Issues i JOIN Books b ON b.ID=i.BookID JOIN Members m ON m.ID=i.MemberID LEFT JOIN Payments p ON p.IssueID=i.ID WHERE i.Fine>0 AND (m.Name LIKE @a OR b.Title LIKE @a)", "%" + txtsearch.Text + "%");
}
private void FineForm_Load(object sender, EventArgs e) { ShowData(); }
private void btnsearch_Click(object sender, EventArgs e) { ShowData(); }
private void btnall_Click(object sender, EventArgs e) { txtsearch.Text = ""; ShowData(); }
private void btncollect_Click(object sender, EventArgs e)
{
    if (dgv.CurrentRow == null) { MessageBox.Show("Select a fine first"); return; }
    if (dgv.CurrentRow.Cells["Status"].Value.ToString() == "Paid") { MessageBox.Show("This fine is already paid"); return; }
    DB.Run("INSERT INTO Payments(MemberID,Type,Amount,PayDate,IssueID) SELECT MemberID,'Fine',Fine,CAST(GETDATE() AS DATE),ID FROM Issues WHERE ID=@a", dgv.CurrentRow.Cells["ID"].Value);
    MessageBox.Show("Fine collected!");
    ShowData();
}
}
}
