namespace SmartHomeConfigurator;

public partial class Form3 : Form
{
    bool newOrder = false;

    public Form3(string name, List<string> items, int total)
    {
        InitializeComponent();

        label1.Text = "Фінальний кошторис проекту: " + name;

        foreach (string item in items)
        {
            listBox1.Items.Add(item);
        }

        labelTotal.Text = "Разом до оплати: " + total + " грн";
    }

    private void button1_Click(object sender, EventArgs e)
    {
        newOrder = true;
        Form1 f1 = new Form1();
        f1.Show();
        this.Close();
    }

    private void button2_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void Form3_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (!newOrder)
        {
            Application.Exit();
        }
    }
}
