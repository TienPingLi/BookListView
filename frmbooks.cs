using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookListView
{
    public partial class frmBooks : Form
    {
        string[] b_name =
        {
            "三國演義", "西遊記", "唐詩三百首", "楚辭",
            "西廂記", "水滸傳", "紅樓夢", "牡丹亭"
        };

        string[] author =
        {
            "羅貫中", "吳承恩", "孫洙", "劉向",
            "王實甫", "施耐庵", "曹雪芹", "湯顯祖"
        };

        string[] kind =
        {
            "章回小說", "章回小說", "詩選", "詩歌",
            "戲曲", "章回小說", "章回小說", "戲曲"
        };

        public frmBooks()
        {
            InitializeComponent();
        }

        private void frmBooks_Load(object sender, EventArgs e)
        {
            cmbView.Items.Add("大圖示");
            cmbView.Items.Add("詳細資料");
            cmbView.Items.Add("小圖示");
            cmbView.Items.Add("清單");
            cmbView.Items.Add("大圖示加詳細資料");

            cmbView.SelectedIndex = 0;

            lvwBooks.View = View.LargeIcon;
            lvwBooks.FullRowSelect = true;
            lvwBooks.GridLines = true;
            lvwBooks.MultiSelect = false;
            lvwBooks.Activation = ItemActivation.TwoClick;

            lvwBooks.Columns.Add("書名", 100);
            lvwBooks.Columns.Add("作者", 80);
            lvwBooks.Columns.Add("類別", 80);

            lvwBooks.LargeImageList = imgL;
            lvwBooks.SmallImageList = imgS;

            LoadBookImages();

            lvwBooks.BeginUpdate();

            for (int i = 0; i < b_name.Length; i++)
            {
                ListViewItem lvi = new ListViewItem(b_name[i]);

                lvi.SubItems.Add(author[i]);
                lvi.SubItems.Add(kind[i]);
                lvi.ImageIndex = i;

                lvwBooks.Items.Add(lvi);
            }

            lvwBooks.EndUpdate();
        }

        private void cmbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbView.SelectedIndex)
            {
                case 0:
                    lvwBooks.View = View.LargeIcon;
                    break;

                case 1:
                    lvwBooks.View = View.Details;
                    break;

                case 2:
                    lvwBooks.View = View.SmallIcon;
                    break;

                case 3:
                    lvwBooks.View = View.List;
                    break;

                case 4:
                    lvwBooks.View = View.Tile;
                    break;
            }
        }

        private void lvwBooks_ItemActivate(object sender, EventArgs e)
        {
            if (lvwBooks.SelectedIndices.Count == 0)
                return;

            int index = lvwBooks.SelectedIndices[0];
            string strBookname = b_name[index];

            bool exist = lstBorrow.Items.Contains(strBookname);

            if (!exist)
            {
                DialogResult dr = MessageBox.Show(
                    "確定要借閱嗎?",
                    strBookname,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (dr == DialogResult.Yes)
                {
                    lstBorrow.Items.Add(strBookname);
                }
            }
            else
            {
                MessageBox.Show(
                    "這本書已經在借書清單中。",
                    "提醒",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void LoadBookImages()
        {
            imgL.Images.Clear();
            imgS.Images.Clear();

            for (int i = 1; i <= 8; i++)
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images", "Book" + i + ".bmp");

                if (File.Exists(imagePath))
                {
                    Image img = Image.FromFile(imagePath);
                    imgL.Images.Add(img);
                    imgS.Images.Add(img);
                }
                else
                {
                    Bitmap bmp = new Bitmap(90, 120);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.Gray);
                        g.DrawString(
                            "Book" + i,
                            new Font("Arial", 12),
                            Brushes.Yellow,
                            10,
                            40
                        );
                    }

                    imgL.Images.Add(bmp);
                    imgS.Images.Add(bmp);
                }
            }
        }
    }
}