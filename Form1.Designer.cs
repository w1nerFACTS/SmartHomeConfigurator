namespace SmartHomeConfigurator;

partial class Form1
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
        label2 = new Label();
        textBoxName = new TextBox();
        button1 = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        label1.Location = new Point(40, 30);
        label1.Name = "label1";
        label1.Size = new Size(344, 25);
        label1.TabIndex = 0;
        label1.Text = "Майстер налаштування Smart Home";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(40, 85);
        label2.Name = "label2";
        label2.Size = new Size(243, 15);
        label2.TabIndex = 1;
        label2.Text = "Введіть ім'я замовника або назву проекту:";
        // 
        // textBoxName
        // 
        textBoxName.Location = new Point(40, 110);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(340, 23);
        textBoxName.TabIndex = 2;
        // 
        // button1
        // 
        button1.Location = new Point(40, 155);
        button1.Name = "button1";
        button1.Size = new Size(340, 35);
        button1.TabIndex = 3;
        button1.Text = "Почати налаштування";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(425, 230);
        Controls.Add(button1);
        Controls.Add(textBoxName);
        Controls.Add(label2);
        Controls.Add(label1);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Вітання";
        FormClosed += Form1_FormClosed;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private Label label2;
    private TextBox textBoxName;
    private Button button1;
}
