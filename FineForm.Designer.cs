namespace LMS
{
    partial class FineForm
    {
        private void InitializeComponent()
        {
            this.l1 = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnall = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btncollect = new System.Windows.Forms.Button();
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
            this.btncollect.Name = "btncollect";
            this.btncollect.Location = new System.Drawing.Point(20, 378);
            this.btncollect.Size = new System.Drawing.Size(140, 30);
            this.btncollect.Text = "Collect Fine";
            this.btncollect.Click += new System.EventHandler(this.btncollect_Click);
            this.Controls.Add(this.btncollect);
            this.Load += new System.EventHandler(this.FineForm_Load);
            this.ClientSize = new System.Drawing.Size(740, 420);
            this.Name = "FineForm";
            this.Text = "Fines";
        }
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnall;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btncollect;
    }
}
