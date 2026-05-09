using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookListView
{
    public partial class frmBooks : Form
    {
        string[] b_name = { "三國演義", "西遊記","唐詩三百首","楚辭",
                            "西廂記","水滸傳","紅樓夢", "牡丹亭"}; //書名
        string[] author = {"羅貫中", "吳承恩", "孫洙", "劉向",
                            "王實甫","施耐庵", "曹雪芹", "湯顯祖"}; //作者
        string[] kind = { "章回小說", "章回小說", "詩選", "詩歌", "戲曲",
                            "章回小說","章回小說", "戲曲"}; //類別

        // 新增書本介紹陣列
        string[] info = {
                            "描述東漢末年三國鼎立的歷史小說。",
                            "唐僧師徒四人西天取經的神話故事。",
                            "收錄唐代著名的詩歌作品。",
                            "以屈原為代表的戰國時期詩歌總集。",
                            "元代王實甫創作的著名雜劇。",
                            "描寫北宋末年宋江等豪傑起義的故事。",
                            "清代曹雪芹創作，中國古典小說巔峰之作。",
                            "明代湯顯祖創作的著名戲曲作品。"
                        };

        public frmBooks()
        {
            InitializeComponent();
        }

        private void frmBooks_Load(object sender, EventArgs e)
        {
            lvwBooks.LargeImageList = imgL;
            lvwBooks.SmallImageList = imgS;
            lvwBooks.GridLines = true;       // 顯示格線
            lvwBooks.FullRowSelect = true;   // 點擊任一欄位都會選取整列

            // 初始化下拉選單
            cmbView.Items.AddRange(new string[] { "大圖示", "詳細資料", "小圖示", "清單", "大圖示加詳細資料" });
            cmbView.SelectedIndex = 0;

            // 初始化欄位
            lvwBooks.Columns.Add("書名", 130);
            lvwBooks.Columns.Add("作者", 80);
            lvwBooks.Columns.Add("類別", 100);

            // 第一次載入，傳入空字串顯示全部資料
            UpdateBookList("");
        }

        private void UpdateBookList(string keyword)
        {
            lvwBooks.Items.Clear();
            lvwBooks.BeginUpdate();

            // 開啟工具提示功能
            lvwBooks.ShowItemToolTips = true;

            for (int i = 0; i < b_name.Length; i++)
            {
                if (b_name[i].Contains(keyword) || author[i].Contains(keyword))
                {
                    ListViewItem lvi = new ListViewItem(b_name[i]);
                    lvi.SubItems.Add(author[i]);
                    lvi.SubItems.Add(kind[i]);
                    lvi.ImageIndex = i;

                    // 【新增】設定該項目的提示文字（介紹）
                    lvi.ToolTipText = $"【書名簡介】\n{info[i]}";

                    lvwBooks.Items.Add(lvi);
                }
            }
            lvwBooks.EndUpdate();
        }

        private void cmbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            //根據cmbView的SelectedIndex屬性值，設定檢視方式
            switch (cmbView.SelectedIndex)
            {
                case 0: //大圖示
                    lvwBooks.View = View.LargeIcon;
                    break;
                case 1: //詳細資料
                    lvwBooks.View = View.Details;
                    break;
                case 2: //小圖示
                    lvwBooks.View = View.SmallIcon;
                    break;
                case 3: //清單
                    lvwBooks.View = View.List;
                    break;
                case 4: //大圖示加詳細資料
                    lvwBooks.View = View.Tile;
                    break;
            }
        }

        private void lvwBooks_ItemActivate(object sender, EventArgs e)
        {
            // 改用當前選中項目的 Text (書名)，這樣搜尋後點擊也絕對不會出錯
            string strBookname = lvwBooks.SelectedItems[0].Text;

            bool exist = lstBorrow.Items.Contains(strBookname);
            if (!exist)
            {
                DialogResult dr = MessageBox.Show($"確定要借閱《{strBookname}》嗎?", "借閱確認", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    lstBorrow.Items.Add(strBookname);
                }
            }
            else
            {
                MessageBox.Show("這本書已經在借閱清單中囉！", "提示");
            }
        }

        private void lstBorrow_DoubleClick(object sender, EventArgs e)
        {
            if (lstBorrow.SelectedItem != null)
            {
                string removedBook = lstBorrow.SelectedItem.ToString();
                DialogResult dr = MessageBox.Show($"確定要取消借閱《{removedBook}》嗎？", "取消借閱", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    lstBorrow.Items.RemoveAt(lstBorrow.SelectedIndex);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // 當搜尋框文字改變時，直接呼叫更新方法
            UpdateBookList(txtSearch.Text);
        }
    }
}
