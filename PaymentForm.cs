using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class PaymentForm : Form
{
public PaymentForm() { InitializeComponent(); Theme.Page(this); }
private void ShowData() { dgv.DataSource = DB.Get("SELECT p.ID,m.Name,p.Type,p.Amount,p.PayDate FROM Payments p LEFT JOIN Members m ON m.ID=p.MemberID WHERE m.Name LIKE @a", "%" + txtsearch.Text + "%"); }
private void PaymentForm_Load(object sender, EventArgs e) { ShowData(); }
private void btnsearch_Click(object sender, EventArgs e) { ShowData(); }
private void btnall_Click(object sender, EventArgs e) { txtsearch.Text = ""; ShowData(); }
private void btndelete_Click(object sender, EventArgs e)
{
    if (dgv.CurrentRow == null) { MessageBox.Show("Select a payment first"); return; }
    if (MessageBox.Show("Delete this payment?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
    DB.Run("DELETE FROM Payments WHERE ID=@a", dgv.CurrentRow.Cells["ID"].Value);
    lbltotal.Text = "";
    ShowData();
}
private void btnincome_Click(object sender, EventArgs e)
{
    lbltotal.Text = "Total Income: " + DB.Get("SELECT ISNULL(SUM(Amount),0) FROM Payments").Rows[0][0] + " Tk";
}
}
}
