using System;
using System.Data;
using System.Windows.Forms;

namespace LMS
{
public partial class ListForm : Form
{
public ListForm(string title, string query)
{
    InitializeComponent();
    Text = title;
    Theme.Page(this);
    dgv.DataSource = DB.Get(query);
}
}
}
