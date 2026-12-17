using System.Windows.Forms;

namespace level1
{
    public partial class Form1 : Form
    {
        int price = 0;// 重新計算時，把共用的總價歸零

        public Form1()
        {
            InitializeComponent();
            rdoM.Checked = false;
            rdoL.Checked = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
        private void lb1Total_Click(object sender, EventArgs e)
        {
          
        }
        private void lblChange_Click(object sender, EventArgs e)
        {
           
        }
        private void btnCalc_Click(object sender, EventArgs e)
        {
            price = 0;//避免與上面的重複
            

            if (rdoM.Checked) // 判斷是否選中杯
            {
                price = 40; //如果選中杯，顯示40元
            }
            else if (rdoL.Checked) // 判斷是否選擇大杯
            {
                price = 50; // 如果選大杯，顯示50元
            }
            else // 以上條件不成立
            {
                lb1Total.Text = "請先選擇杯型"; // 顯示提示文字
                return; // 直接結束這段程式，不往下計算加料
            }

            if (chkp.Checked) //判斷是否勾選珍珠
            {
                price = price + 10; //原本的價錢再加 10 元
            }

            if (chkC.Checked) //判斷是否勾選椰果
            {
                price = price + 10; // 原本的價錢再加 10 元
            }

            if (chkPudd.Checked) // 判斷是否勾選布丁
            {
                price = price + 15; // 原本的價錢再加 15 元
            }

            if (chkg.Checked) // 判斷是否勾選豆花
            {
                price = price + 15; // 原本的價錢再加 15 元
            }
            lb1Total.Text = "總價：" + price + " 元"; // 把顯示總價移到最後，這樣才會包含加料的錢
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalb_Click(object sender, EventArgs e)
        {
            int pay = int.Parse(txtPay.Text);

            if (pay < price) // 判斷客人給的錢是否小於總價
            {
                lblChange.Text = "錢不夠"; // 在 lblChange 直接顯示「錢不夠」
            }
            else // 否則顯示找錢結果
            {
                int change = pay - price; // 用客人給的錢減去總價，算出找零金額存進 change
                lblChange.Text = "找錢:" + change + " 元"; // 在 lblChange 顯示找錢結果
            }
        }

       

    
    }
}


