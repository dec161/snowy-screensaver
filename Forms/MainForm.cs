using SnowyScreensaver.UserControls;

namespace SnowyScreensaver.Forms
{
    public partial class MainForm : Form
    {
        private Snowfall Snowfall { get; } = new()
        {
            Dock = DockStyle.Fill
        };

        public MainForm()
        {
            InitializeComponent();
            Controls.Add(Snowfall);
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            Close();
        }
    }
}
