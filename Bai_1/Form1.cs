using S7.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bai_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // PLC Parameter setting
        Plc PLC = new Plc(CpuType.S71200, "192.168.10.10", 0, 0);
        private class_Tag_List Tag_List = new class_Tag_List(); // Call class read tag list

        private void Form1_Load(object sender, EventArgs e)
        {
            // Enable scan timer if PLC connect is OK
            if (PLC.Open() == ErrorCode.NoError)
            {
                PLC_tagScan.Enabled = true; // enable timer scan
                PLC_tagScan_1.Enabled = true;
            }
        }

        #region Read data from PLC
        // PLC timer scan read
        private void PLC_tagScan_Tick(object sender, EventArgs e)
        {
            // Read PLC Datablock
            var PLC_DB = 1;
            PLC.ReadClass(Tag_List, PLC_DB); // DB1 tag read
                                             // Show tag value
            txtBool.Text = Tag_List.tag_bool.ToString();
            txtInt.Text = Tag_List.tag_int.ToString();
            txtReal.Text = Tag_List.tag_real.ToString("0.00");
            txtByte.Text = Tag_List.tag_byte.ToString();
        }
        #endregion

        #region Label
        private void label5_Click(object sender, EventArgs e)
        {
        }
        #endregion

        #region Write data to PLC
        // PLC timer scan write
        bool Command_Data_Write = false;
        private void PLC_tagScan_1_Tick(object sender, EventArgs e)
        {
            if (Command_Data_Write == false)
            {
                // Read PLC Datablock
                var PLC_DB = 1;
                PLC.ReadClass(Tag_List, PLC_DB); // DB1 tag read
                                                 // Show tag value
                Wbool.Text =  Tag_List.Tag_bool_1.ToString();
                WInt.Text =  Tag_List.Tag_int_1.ToString();
                WReal.Text =  Tag_List.Tag_real_1.ToString("0.00");
                WByte.Text =  Tag_List.Tag_byte_1.ToString();
            }
        }
        // Data write function
        private void fn_dataWrite(bool cmd)
        {
            Command_Data_Write = cmd;
            Wbool.Enabled = cmd;
            WInt.Enabled = cmd;
            WReal.Enabled = cmd;
            WByte.Enabled = cmd;
        }

        private void bt_edit_Click(object sender, EventArgs e)
        {
            fn_dataWrite(true);
        }

        private void bt_WtP_Click(object sender, EventArgs e)
        {
             Tag_List.Tag_bool_1 = bool.Parse(Wbool.Text);
             Tag_List.Tag_int_1 = short.Parse(WInt.Text);
             Tag_List.Tag_real_1 = double.Parse(WReal.Text);
             Tag_List.Tag_byte_1 = byte.Parse(WByte.Text);
            // Write data to PLC Datablock
            var PLC_DB = 1;
            PLC.WriteClass(Tag_List, PLC_DB);
            fn_dataWrite(false);
            MessageBox.Show("Data write success!");
        }
        #endregion

        #region Khong cho viet kieu String trong o INT
        private void WInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
                e.Handled = true;
        }
        #endregion

        #region Khong cho viet kieu String trong ô real
        private void WReal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            { if (this.Text.IndexOf(".") >= 0 || this.Text.Length == 0) { e.Handled = true; } }
            else if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '\b') { e.Handled = true; }
        }
        #endregion
    }
}
