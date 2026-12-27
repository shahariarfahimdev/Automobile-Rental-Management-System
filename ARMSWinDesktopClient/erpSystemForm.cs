using System;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
public partial class erpSystemForm : Form
{
    public erpSystemForm()
    {
        InitializeComponent();
    }

    private void creditCardMSButton_Click(object? sender, EventArgs e)
    {
        using creditCardMSForm nextForm = new creditCardMSForm();
        Hide();
        try { nextForm.ShowDialog(); }
        finally { Show(); }
    }

    private void exitButton_Click(object? sender, EventArgs e) => Close();
}
