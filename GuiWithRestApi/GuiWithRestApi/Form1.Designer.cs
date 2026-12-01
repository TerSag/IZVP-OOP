namespace GuiWithRestApi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        private Button _btnLoad = null!;
        private ListBox _lstPosts = null!;
        private Label _lblId = null!;
        private TextBox _txtTitle = null!;
        private TextBox _txtBody = null!;
        private Label _lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 520);
            Text = "Перегляд публікацій";
        }
    }
}