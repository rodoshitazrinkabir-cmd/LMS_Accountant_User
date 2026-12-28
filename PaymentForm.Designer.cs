namespace LMS
{
    partial class PaymentForm
    {
        private void InitializeComponent()
        {
            this.l1 = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnall = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnincome = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.l1.Name = "l1";
            this.l1.Location = new System.Drawing.Point(20, 23);
            this.l1.Size = new System.Drawing.Size(60, 20);
            this.l1.Text = "Search";
            this.Controls.Add(this.l1);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Location = new System.Drawing.Point(85, 20);
            this.txtsearch.Size = new System.Drawing.Size(220, 23);
            this.Controls.Add(this.txtsearch);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Location = new System.Drawing.Point(320, 16);
            this.btnsearch.Size = new System.Drawing.Size(110, 30);
            this.btnsearch.Text = "Search";
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            this.Controls.Add(this.btnsearch);
            this.btnall.Name = "btnall";
            this.btnall.Location = new System.Drawing.Point(440, 16);
            this.btnall.Size = new System.Drawing.Size(110, 30);
            this.btnall.Text = "View All";
            this.btnall.Click += new System.EventHandler(this.btnall_Click);
            this.Controls.Add(this.btnall);
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(20, 65);
            this.dgv.Size = new System.Drawing.Size(700, 300);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(this.dgv);
            this.btndelete.Name = "btndelete";
            this.btndelete.Location = new System.Drawing.Point(20, 378);
            this.btndelete.Size = new System.Drawing.Size(140, 30);
            this.btndelete.Text = "Delete Payment";
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            this.Controls.Add(this.btndelete);
            this.btnincome.Name = "btnincome";
            this.btnincome.Location = new System.Drawing.Point(175, 378);
            this.btnincome.Size = new System.Drawing.Size(140, 30);
            this.btnincome.Text = "Total Income";
            this.btnincome.Click += new System.EventHandler(this.btnincome_Click);
            this.Controls.Add(this.btnincome);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Location = new System.Drawing.Point(340, 385);
            this.lbltotal.Size = new System.Drawing.Size(300, 20);
            this.Controls.Add(this.lbltotal);
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            this.ClientSize = new System.Drawing.Size(740, 420);
            this.Name = "PaymentForm";
            this.Text = "Payments";
        }
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnall;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnincome;
        private System.Windows.Forms.Label lbltotal;
    }
}
