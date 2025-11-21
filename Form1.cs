namespace JIRATicketTool_2070960
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.White;
            this.Size = new Size(400, 400);
            this.MinimumSize = new Size(400, 400);
            this.MaximumSize = new Size(400, 400);
            // Allow minimize and dragging
            this.MinimizeBox = true;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }
        // Remove WndProc override to allow dragging
    }
}
