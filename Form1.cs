namespace SmartHomeConfigurator;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        if (textBoxName.Text == "")
        {
            MessageBox.Show("Введіть ім'я замовника або назву проекту!");
            return;
        }

        Form2 f2 = new Form2(textBoxName.Text);
        f2.Show();
        this.Hide();
    }

    private void Form1_FormClosed(object sender, FormClosedEventArgs e)
    {
        Application.Exit();
    }
}
