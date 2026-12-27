using System.Drawing;
using System.Windows.Forms;

namespace ARMSWinDesktopClient;
partial class mainWelcomeForm
{
    private Label titleLabel = null!;
    private Button posButton = null!;
    private Button erpButton = null!;
    private Button exitButton = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        titleLabel = new Label();
        titleLabel.Name = "titleLabel";
        titleLabel.Location = new Point(20, 15);
        titleLabel.Size = new Size(610, 36);
        titleLabel.Text = "EZRental POS System";
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        posButton = new Button();
        posButton.Name = "posButton";
        posButton.Location = new Point(45, 64);
        posButton.Size = new Size(560, 39);
        posButton.Text = "Point-of-Sales & Rentals";
        posButton.TabIndex = 1;
        posButton.TabStop = true;
        posButton.BackColor = Color.PeachPuff;
        posButton.UseVisualStyleBackColor = false;
        posButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        erpButton = new Button();
        erpButton.Name = "erpButton";
        erpButton.Location = new Point(45, 112);
        erpButton.Size = new Size(560, 39);
        erpButton.Text = "Enterprise Resource Planning (ERP) System Portal";
        erpButton.TabIndex = 2;
        erpButton.TabStop = true;
        erpButton.BackColor = Color.PeachPuff;
        erpButton.UseVisualStyleBackColor = false;
        erpButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        erpButton.Click += erpButton_Click;
        exitButton = new Button();
        exitButton.Name = "exitButton";
        exitButton.Location = new Point(45, 160);
        exitButton.Size = new Size(560, 39);
        exitButton.Text = "Exit Application";
        exitButton.TabIndex = 3;
        exitButton.TabStop = true;
        exitButton.BackColor = Color.PeachPuff;
        exitButton.UseVisualStyleBackColor = false;
        exitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        exitButton.Click += exitButton_Click;
        this.Controls.Add(titleLabel);
        this.Controls.Add(posButton);
        this.Controls.Add(erpButton);
        this.Controls.Add(exitButton);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        BackColor = Color.PeachPuff;
        ClientSize = new Size(650, 238);
        Name = "mainWelcomeForm";
        Text = "EZRental POS System";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        ResumeLayout(false);
        PerformLayout();
    }
}
