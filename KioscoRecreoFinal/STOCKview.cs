using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KioscoRecreoFinal
{
    public partial class STOCKview : UserControl
    {
        private STOCKProductosView stockProductosView;
        private PROVEEDORESview proveedoresView;

        public STOCKview()
        {
            InitializeComponent();
            stockProductosView = new STOCKProductosView();
            proveedoresView = new PROVEEDORESview();
            ShowStockProductos();
        }

        private void ShowStockProductos()
        {
            contentSubPanel.Controls.Clear();
            stockProductosView.Dock = DockStyle.Fill;
            contentSubPanel.Controls.Add(stockProductosView);
            btnStockSub.ForeColor = Color.FromArgb(248, 244, 236);
            btnProveedoresSub.ForeColor = Color.Silver;
        }

        private void ShowProveedores()
        {
            contentSubPanel.Controls.Clear();
            proveedoresView.Dock = DockStyle.Fill;
            contentSubPanel.Controls.Add(proveedoresView);
            btnProveedoresSub.ForeColor = Color.FromArgb(248, 244, 236);
            btnStockSub.ForeColor = Color.Silver;
        }

        private void btnStockSub_Click(object sender, EventArgs e)
        {
            ShowStockProductos();
        }

        private void btnProveedoresSub_Click(object sender, EventArgs e)
        {
            ShowProveedores();
        }
    }
}
