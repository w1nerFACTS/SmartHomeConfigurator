namespace SmartHomeConfigurator;

partial class Form2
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
        labelGreeting = new Label();
        groupBox1 = new GroupBox();
        radioButton3 = new RadioButton();
        radioButton2 = new RadioButton();
        radioButton1 = new RadioButton();
        groupBox2 = new GroupBox();
        checkBox4 = new CheckBox();
        checkBox3 = new CheckBox();
        checkBox2 = new CheckBox();
        checkBox1 = new CheckBox();
        groupBox3 = new GroupBox();
        numericUpDown1 = new NumericUpDown();
        label1 = new Label();
        button1 = new Button();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        groupBox3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
        SuspendLayout();
        // 
        // labelGreeting
        // 
        labelGreeting.AutoSize = true;
        labelGreeting.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelGreeting.Location = new Point(25, 20);
        labelGreeting.Name = "labelGreeting";
        labelGreeting.Size = new Size(109, 21);
        labelGreeting.TabIndex = 0;
        labelGreeting.Text = "Проект для: ";
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(radioButton3);
        groupBox1.Controls.Add(radioButton2);
        groupBox1.Controls.Add(radioButton1);
        groupBox1.Location = new Point(25, 55);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(370, 115);
        groupBox1.TabIndex = 1;
        groupBox1.TabStop = false;
        groupBox1.Text = "Тип контролера";
        // 
        // radioButton1
        // 
        radioButton1.AutoSize = true;
        radioButton1.Checked = true;
        radioButton1.Location = new Point(15, 25);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new Size(146, 19);
        radioButton1.TabIndex = 0;
        radioButton1.TabStop = true;
        radioButton1.Text = "Arduino Uno - 500 грн";
        radioButton1.UseVisualStyleBackColor = true;
        // 
        // radioButton2
        // 
        radioButton2.AutoSize = true;
        radioButton2.Location = new Point(15, 52);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new Size(122, 19);
        radioButton2.TabIndex = 1;
        radioButton2.Text = "ESP8266 - 300 грн";
        radioButton2.UseVisualStyleBackColor = true;
        // 
        // radioButton3
        // 
        radioButton3.AutoSize = true;
        radioButton3.Location = new Point(15, 79);
        radioButton3.Name = "radioButton3";
        radioButton3.Size = new Size(150, 19);
        radioButton3.TabIndex = 2;
        radioButton3.Text = "Raspberry Pi - 2500 грн";
        radioButton3.UseVisualStyleBackColor = true;
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(checkBox4);
        groupBox2.Controls.Add(checkBox3);
        groupBox2.Controls.Add(checkBox2);
        groupBox2.Controls.Add(checkBox1);
        groupBox2.Location = new Point(25, 180);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(370, 140);
        groupBox2.TabIndex = 2;
        groupBox2.TabStop = false;
        groupBox2.Text = "Датчики та модулі";
        // 
        // checkBox1
        // 
        checkBox1.AutoSize = true;
        checkBox1.Location = new Point(15, 25);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new Size(219, 19);
        checkBox1.TabIndex = 0;
        checkBox1.Text = "Датчик температури TMP36 - 150 грн";
        checkBox1.UseVisualStyleBackColor = true;
        // 
        // checkBox2
        // 
        checkBox2.AutoSize = true;
        checkBox2.Location = new Point(15, 52);
        checkBox2.Name = "checkBox2";
        checkBox2.Size = new Size(204, 19);
        checkBox2.TabIndex = 1;
        checkBox2.Text = "Сервопривід для дверей - 200 грн";
        checkBox2.UseVisualStyleBackColor = true;
        // 
        // checkBox3
        // 
        checkBox3.AutoSize = true;
        checkBox3.Location = new Point(15, 79);
        checkBox3.Name = "checkBox3";
        checkBox3.Size = new Size(147, 19);
        checkBox3.TabIndex = 2;
        checkBox3.Text = "LCD дисплей - 350 грн";
        checkBox3.UseVisualStyleBackColor = true;
        // 
        // checkBox4
        // 
        checkBox4.AutoSize = true;
        checkBox4.Location = new Point(15, 106);
        checkBox4.Name = "checkBox4";
        checkBox4.Size = new Size(192, 19);
        checkBox4.TabIndex = 3;
        checkBox4.Text = "Матрична клавіатура - 100 грн";
        checkBox4.UseVisualStyleBackColor = true;
        // 
        // groupBox3
        // 
        groupBox3.Controls.Add(numericUpDown1);
        groupBox3.Controls.Add(label1);
        groupBox3.Location = new Point(25, 330);
        groupBox3.Name = "groupBox3";
        groupBox3.Size = new Size(370, 65);
        groupBox3.TabIndex = 3;
        groupBox3.TabStop = false;
        groupBox3.Text = "Кількість кімнат";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(15, 28);
        label1.Name = "label1";
        label1.Size = new Size(227, 15);
        label1.TabIndex = 0;
        label1.Text = "Кількість кімнат (1000 грн за кімнату):";
        // 
        // numericUpDown1
        // 
        numericUpDown1.Location = new Point(265, 25);
        numericUpDown1.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
        numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numericUpDown1.Name = "numericUpDown1";
        numericUpDown1.Size = new Size(85, 23);
        numericUpDown1.TabIndex = 1;
        numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // button1
        // 
        button1.Location = new Point(25, 410);
        button1.Name = "button1";
        button1.Size = new Size(370, 38);
        button1.TabIndex = 4;
        button1.Text = "Розрахувати кошторис";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // Form2
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(425, 470);
        Controls.Add(button1);
        Controls.Add(groupBox3);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(labelGreeting);
        Name = "Form2";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Вибір обладнання";
        FormClosed += Form2_FormClosed;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        groupBox3.ResumeLayout(false);
        groupBox3.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelGreeting;
    private GroupBox groupBox1;
    private RadioButton radioButton1;
    private RadioButton radioButton2;
    private RadioButton radioButton3;
    private GroupBox groupBox2;
    private CheckBox checkBox1;
    private CheckBox checkBox2;
    private CheckBox checkBox3;
    private CheckBox checkBox4;
    private GroupBox groupBox3;
    private Label label1;
    private NumericUpDown numericUpDown1;
    private Button button1;
}
