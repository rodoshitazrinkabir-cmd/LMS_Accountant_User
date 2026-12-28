namespace LMS
{
    partial class ListForm
    {
        private void InitializeComponent()
        {
            this.dgv = new System.Windows.Forms.DataGridView();
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(20, 20);
            this.dgv.Size = new System.Drawing.Size(700, 300);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Controls.Add(this.dgv);
            this.ClientSize = new System.Drawing.Size(740, 385);
            this.Name = "ListForm";
            this.Text = "List";
        }
        private System.Windows.Forms.DataGridView dgv;
    }
}
