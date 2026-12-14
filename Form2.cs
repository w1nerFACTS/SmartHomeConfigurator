namespace SmartHomeConfigurator;

public partial class Form2 : Form
{
    string customerName;

    public Form2(string name)
    {
        InitializeComponent();
        customerName = name;
        labelGreeting.Text = "Проект для: " + customerName;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        int sum = 0;
        List<string> list = new List<string>();

        if (radioButton1.Checked)
        {
            sum += 500;
            list.Add("Arduino Uno - 500 грн");
        }
        else if (radioButton2.Checked)
        {
            sum += 300;
            list.Add("ESP8266 - 300 грн");
        }
        else if (radioButton3.Checked)
        {
            sum += 2500;
            list.Add("Raspberry Pi - 2500 грн");
        }

        if (checkBox1.Checked)
        {
            sum += 150;
            list.Add("Датчик температури TMP36 - 150 грн");
        }
        if (checkBox2.Checked)
        {
            sum += 200;
            list.Add("Сервопривід для дверей - 200 грн");
        }
        if (checkBox3.Checked)
        {
            sum += 350;
            list.Add("LCD дисплей - 350 грн");
        }
        if (checkBox4.Checked)
        {
            sum += 100;
            list.Add("Матрична клавіатура - 100 грн");
        }

        int rooms = (int)numericUpDown1.Value;
        int roomsPrice = rooms * 1000;
        sum += roomsPrice;
        list.Add("Кількість кімнат: " + rooms + " - " + roomsPrice + " грн");

        Form3 f3 = new Form3(customerName, list, sum);
        f3.Show();
        this.Hide();
    }

    private void Form2_FormClosed(object sender, FormClosedEventArgs e)
    {
        Application.Exit();
    }
}
