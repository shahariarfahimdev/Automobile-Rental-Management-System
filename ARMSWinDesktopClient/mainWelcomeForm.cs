using System;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
public partial class mainWelcomeForm : Form
{
    public mainWelcomeForm()
    {
        InitializeComponent();
    }

    private void erpButton_Click(object? sender, EventArgs e)
    {
        using erpSystemForm nextForm = new erpSystemForm();
        Hide();
        try { nextForm.ShowDialog(); }
        finally { Show(); }
    }

    private void exitButton_Click(object? sender, EventArgs e) => Close();
}
