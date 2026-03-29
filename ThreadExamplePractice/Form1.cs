using System.Runtime.InteropServices;

namespace ThreadExamplePractice
{

    public partial class Form1 : Form
    {

        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblShowTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Start();
        }

        bool consoleCreated = false;

        private void btnShowConsole_Click(object sender, EventArgs e)
        {
            if (!consoleCreated)
            {
                AllocConsole();
                consoleCreated = true;
            }

            new Thread(() => ConsoleLogic.Run()).Start();
        }
    }
}
