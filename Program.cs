using System;
using System.Windows.Forms;

namespace LMS
{
static class Program
{
    [STAThread]
    static void Main() { Application.EnableVisualStyles(); Application.Run(new Form1()); }
}
}
