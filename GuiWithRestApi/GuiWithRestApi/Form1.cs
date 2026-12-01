using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GuiWithRestApi
{
    public partial class Form1 : Form
    {
        private readonly ApiService _apiService = new ApiService();
        private List<Post> _loadedPosts = new List<Post>();
        private string _endpointUrl = ApiService.DefaultPostsUrl;

        public Form1()
        {
            InitializeComponent();
            SetupCustomComponents();
        }

        private void SetupCustomComponents()
        {
            Text = "Перегляд публікацій";
            Width = 760;
            Height = 520;
            StartPosition = FormStartPosition.CenterScreen;

            _btnLoad = new Button
            {
                Text = "Завантажити публікації",
                Left = 15,
                Top = 15,
                Width = 190,
                Height = 32
            };
            _btnLoad.Click += BtnLoad_Click;

            _lstPosts = new ListBox
            {
                Left = 15,
                Top = 60,
                Width = 310,
                Height = 380
            };
            _lstPosts.SelectedIndexChanged += LstPosts_SelectedIndexChanged;

            _lblId = new Label
            {
                Text = "ID: —",
                Left = 345,
                Top = 60,
                Width = 380,
                Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
            };

            var lblTitleHeader = new Label
            {
                Text = "Заголовок:",
                Left = 345,
                Top = 90,
                Width = 380
            };

            _txtTitle = new TextBox
            {
                Left = 345,
                Top = 112,
                Width = 380,
                Height = 55,
                Multiline = true,
                ReadOnly = true
            };

            var lblBodyHeader = new Label
            {
                Text = "Текст:",
                Left = 345,
                Top = 178,
                Width = 380
            };

            _txtBody = new TextBox
            {
                Left = 345,
                Top = 200,
                Width = 380,
                Height = 240,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };

            _lblStatus = new Label
            {
                Text = "Статус: Очікування завантаження.",
                Left = 15,
                Top = 452,
                Width = 710,
                AutoEllipsis = true
            };

            Controls.Add(_btnLoad);
            Controls.Add(_lstPosts);
            Controls.Add(_lblId);
            Controls.Add(lblTitleHeader);
            Controls.Add(_txtTitle);
            Controls.Add(lblBodyHeader);
            Controls.Add(_txtBody);
            Controls.Add(_lblStatus);
        }

        private async void BtnLoad_Click(object? sender, EventArgs e)
        {
            _btnLoad.Enabled = false;
            _lblStatus.ForeColor = SystemColors.ControlText;
            _lblStatus.Text = "Статус: Завантаження…";

            try
            {
                _loadedPosts = await _apiService.GetPostsAsync(_endpointUrl);

                _lstPosts.BeginUpdate();
                _lstPosts.Items.Clear();
                foreach (var post in _loadedPosts)
                {
                    _lstPosts.Items.Add($"{post.Id}. {post.Title}");
                }
                _lstPosts.EndUpdate();

                if (_loadedPosts.Count > 0)
                {
                    _lstPosts.SelectedIndex = 0;
                }
                else
                {
                    ClearPostDetails();
                }

                _lblStatus.ForeColor = Color.DarkGreen;
                _lblStatus.Text = $"Отримано публікацій: {_loadedPosts.Count} | Статус: Дані успішно завантажено.";
            }
            catch (HttpApiException ex)
            {
                _lstPosts.Items.Clear();
                ClearPostDetails();
                _lblStatus.ForeColor = Color.Firebrick;
                _lblStatus.Text = $"Статус: {ex.Message}";
                MessageBox.Show(ex.Message, "Помилка HTTP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (NetworkUnavailableException ex)
            {
                _lstPosts.Items.Clear();
                ClearPostDetails();
                _lblStatus.ForeColor = Color.Firebrick;
                _lblStatus.Text = $"Статус: {ex.Message}";
                MessageBox.Show(ex.Message, "Помилка мережі", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidApiDataException ex)
            {
                _lstPosts.Items.Clear();
                ClearPostDetails();
                _lblStatus.ForeColor = Color.Firebrick;
                _lblStatus.Text = $"Статус: {ex.Message}";
                MessageBox.Show(ex.Message, "Помилка даних", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                _lstPosts.Items.Clear();
                ClearPostDetails();
                _lblStatus.ForeColor = Color.Firebrick;
                _lblStatus.Text = "Статус: Не вдалося виконати запит.";
                MessageBox.Show(
                    "Сталася помилка під час завантаження публікацій. Спробуйте ще раз.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _btnLoad.Enabled = true;
            }
        }

        private void LstPosts_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int index = _lstPosts.SelectedIndex;
            if (index >= 0 && index < _loadedPosts.Count)
            {
                var selected = _loadedPosts[index];
                _lblId.Text = $"ID: {selected.Id}";
                _txtTitle.Text = selected.Title;
                _txtBody.Text = selected.Body;
            }
        }

        private void ClearPostDetails()
        {
            _lblId.Text = "ID: —";
            _txtTitle.Text = string.Empty;
            _txtBody.Text = string.Empty;
        }
    }
}