using System;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
public partial class creditCardMSForm : Form
{
    public creditCardMSForm()
    {
        InitializeComponent();
    }

    private void searchButton_Click(object? sender, EventArgs e)
    {
        using searchForm nextForm = new searchForm();
        Hide();
        try { nextForm.ShowDialog(); }
        finally { Show(); }
    }

    private void exitButton_Click(object? sender, EventArgs e) => Close();
}
