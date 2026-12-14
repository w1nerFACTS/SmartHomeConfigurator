namespace SmartHomeConfigurator;

partial class Form3
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        label1 = new Label();
        listBox1 = new ListBox();
        labelTotal = new Label();
        button1 = new Button();
        button2 = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label1.Location = new Point(25, 20);
        label1.Name = "label1";
        label1.Size = new Size(254, 21);
        label1.TabIndex = 0;
        label1.Text = "Фінальний кошторис проекту:";
        // 
        // listBox1
        // 
        listBox1.FormattingEnabled = true;
        listBox1.ItemHeight = 15;
        listBox1.Location = new Point(25, 55);
        listBox1.Name = "listBox1";
        listBox1.Size = new Size(370, 154);
        listBox1.TabIndex = 1;
        // 
        // labelTotal
        // 
        labelTotal.AutoSize = true;
        labelTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelTotal.Location = new Point(25, 225);
        labelTotal.Name = "labelTotal";
        labelTotal.Size = new Size(197, 21);
        labelTotal.TabIndex = 2;
        labelTotal.Text = "Разом до оплати: 0 грн";
        // 
        // button1
        // 
        button1.Location = new Point(25, 265);
        button1.Name = "button1";
        button1.Size = new Size(200, 35);
        button1.TabIndex = 3;
        button1.Text = "Оформити нове замовлення";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new Point(240, 265);
        button2.Name = "button2";
        button2.Size = new Size(155, 35);
        button2.TabIndex = 4;
        button2.Text = "Вийти";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // Form3
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(425, 325);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(labelTotal);
        Controls.Add(listBox1);
        Controls.Add(label1);
        Name = "Form3";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Кошторис";
        FormClosed += Form3_FormClosed;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private ListBox listBox1;
    private Label labelTotal;
    private Button button1;
    private Button button2;
}
