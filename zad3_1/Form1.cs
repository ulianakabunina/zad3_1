namespace zad3_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Демонстрация работы метода
            SayHelloTo("Tom");
            SayHelloTo("Bob");
            SayHelloTo("Alice");
        }

        // Метод приветствия
        private void SayHelloTo(string name)
        {
            listBox1.Items.Add($"Hello, {name}!");
        }

        // Кнопка приветствия пользователя
        private void buttonHello_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;

            if (!string.IsNullOrWhiteSpace(name))
            {
                SayHelloTo(name);
                textBoxName.Clear();
            }
            else
            {
                MessageBox.Show("Введите имя");
            }
        }
    }
}
